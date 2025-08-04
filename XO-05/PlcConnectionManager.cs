using System;
using PlcConnection.NetH.Core;

namespace XO_05
{
    /// <summary>
    /// 單例類別，負責管理唯一的 PLC 連線。
    /// </summary>
    public sealed class PlcConnectionManager
    {
        // 提供一個公開的、靜態的 Instance 屬性來存取唯一實例。

        private static readonly Lazy<PlcConnectionManager> lazyInstance =
            new Lazy<PlcConnectionManager>(() => new PlcConnectionManager());

        public static PlcConnectionManager Instance { get { return lazyInstance.Value; } }


        public IPlcConnection Current { get; private set; }

        public bool IsConnected
        {
            get { return Current != null && Current.IsConnected; }
        }

        public event EventHandler<ConnectionStatusEventArgs> ConnectionStatusChanged;

        // 建構子為 private，防止外部用 new 來創建多個實例。
        private PlcConnectionManager() { }


        public void Initialize(IPlcConnection connection)
        {
            // 如果已經存在，先確保舊的連線被關閉
            if (Current != null)
            {
                Current.StatusChanged -= PublishStatusChanged; // 取消訂閱舊事件
                Current.Stop();
            }

            Current = connection;


            // 當前連線(Current)的狀態改變時，呼叫這個物件(this)的 PublishStatusChanged 方法。
            Current.StatusChanged += this.PublishStatusChanged;
            Current.Start();
        }


        private void PublishStatusChanged(object sender, ConnectionStatusEventArgs e)
        {
            // 觸發自身的 ConnectionStatusChanged 事件，將狀態廣播出去。
            EventHandler<ConnectionStatusEventArgs> handler = ConnectionStatusChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }
    }
}