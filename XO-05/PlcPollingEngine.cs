using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Threading;
using PlcConnection.NetH.Infrastructure;
using PlcConnection.NetH.Core;


namespace XO_05
{
    class PlcPollingEngine
    {
        private readonly System.Windows.Forms.Timer _pollingTimer;
        private readonly BackgroundWorker _dataWorker;
        private readonly PlcDataReader_NetH _plcReader;
        private readonly PageTools _pageTools;

        private HashSet<string> _subscribedKeys = new HashSet<string>();
        private readonly object _lock = new object();

        public int Interval { get; set; }

        public PlcPollingEngine(int interval = 500)
        {
            Interval = interval;
            _plcReader = new PlcDataReader_NetH();
            _pageTools = new PageTools();

            _dataWorker = new BackgroundWorker();
            _dataWorker.WorkerSupportsCancellation = true;
            _dataWorker.DoWork += DataWorker_DoWork;
            _dataWorker.RunWorkerCompleted += DataWorker_RunWorkerCompleted;

            _pollingTimer = new System.Windows.Forms.Timer();
            _pollingTimer.Interval = Interval;
            _pollingTimer.Tick += PollingTimer_Tick;
        }


        /// <summary>
        /// 更新需要輪詢的 PLC 點位列表。
        /// 通常在切換頁面時呼叫。
        /// </summary>
        /// <param name="keys">新的點位 Key 列表。</param>
        public void UpdateSubscription(IEnumerable<string> keys)
        {
            lock (_lock)
            {
                // 直接用新的列表覆蓋舊的，簡單高效
                _subscribedKeys = new HashSet<string>(keys ?? Enumerable.Empty<string>());
            }
        }

        public void Start()
        {
            _pollingTimer.Start();
        }

        public void Stop()
        {
            _pollingTimer.Stop();
            if (_dataWorker.IsBusy)
            {
                _dataWorker.CancelAsync();
            }
        }

        private void PollingTimer_Tick(object sender, EventArgs e)
        {
            // 如果上一次的讀取還沒完成，就跳過本次，避免請求堆積
            if (_dataWorker.IsBusy) return;

            List<string> currentKeys;
            lock (_lock)
            {
                // 複製一份，避免在背景執行緒中操作時，主執行緒又修改了它
                if (_subscribedKeys.Count == 0) return; // 如果沒有訂閱任何點位，就不啟動背景任務
                currentKeys = new List<string>(_subscribedKeys);
            }

            _dataWorker.RunWorkerAsync(currentKeys);
        }

        private void DataWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            var worker = (BackgroundWorker)sender;
            var keys = (List<string>)e.Argument;

            if (!PlcConnectionManager.Instance.IsConnected) // 直接存取單例的 IsConnected 屬性，更清晰！
            {
                return;
            }

            try
            {
                // 1. 從 Key 列表創建 PLCBuffer 列表 (這是 PageTools 需要的格式)
                var buffers = keys.Select(key => PlcDataRepository.Instance.GetBuffer(key)).ToList();

                // 2. 使用 PageTools 創建優化的讀取區塊
                var readBlocks = _pageTools.CreateReadBlocks(buffers);
                if (readBlocks == null || readBlocks.Count == 0) return;

                // 3. 執行 PLC 讀取
                short[] rawData = _plcReader.ReadData(readBlocks);
                if (rawData == null) return;

                if (worker.CancellationPending) { e.Cancel = true; return; }

                // 4. 將原始資料組織成 Key-Value 字典
                var updates = new Dictionary<string, short>();
                foreach (var buffer in buffers)
                {
                    short newValue;
                    // 這段取值的邏輯需要從你原來的 OrganizePlcDataTable 方法中遷移過來
                    if (PLCBuffer.isBitType(buffer.DeviceType))
                    {
                        newValue = (short)((rawData[buffer.IndexInResultsArray] >> buffer.BitIndexInIndexInResultsArray) & 1);
                    }
                    else
                    {
                        newValue = (short)rawData[buffer.IndexInResultsArray];
                    }
                    updates[PLCBuffer.MakeKey(buffer)] = newValue;
                }

                // 5. 將結果傳遞給 RunWorkerCompleted，由主執行緒更新 Repository
                e.Result = updates;
            }
            catch (Exception ex)
            {
                // 將異常傳遞給 RunWorkerCompleted 進行處理
                e.Result = ex;
            }
        }


        private void DataWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled || e.Error != null)
            {
                // 處理錯誤或取消
                // 可以增加日誌記錄
                return;
            }

            if (e.Result is Exception)
            {
                // 處理背景執行緒中的業務異常
                // 例如：MessageBox.Show("讀取PLC時發生錯誤: " + ((Exception)e.Result).Message);
                return;
            }

            var updates = e.Result as Dictionary<string, short>;
            if (updates != null)
            {
                PlcDataRepository.Instance.UpdateValues(updates);
            }
        }

    }
}
