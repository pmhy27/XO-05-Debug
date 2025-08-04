using System;
using System.Threading;
using PlcConnection.NetH.Core;
using MELSECNETH_Lib;  

namespace PlcConnection.NetH.Infrastructure
{
    /// <summary>
    /// MELSECNET/H 連線實作，可熱插拔取代或模擬。
    /// </summary>
    public class NetHConnection : IPlcConnection
    {
        private short _channelNo;
        public short ChannelNo
        { 
            get {return _channelNo;}
            set { _channelNo = value; }
        }

        private short _networkNo;
        public short NetworkNo
        {
            get { return _networkNo; }
            set { _networkNo = value; }
        }

        private short _stationNo;
        public short StationNo
        {
            get { return _stationNo; }
            set { _stationNo = value; }
        }

        private int _path;
        public int Path
        {
            get { return _path; }
            set { _path = value; }
        }

        private Thread _worker;
        private volatile bool _stop;

        public bool IsConnected { get; private set;}
        public event EventHandler<ConnectionStatusEventArgs> StatusChanged;

        public NetHConnection(short networkNo, short stationNo)
        {
            _channelNo = Settings.PlcConnectionSettings.ChannelNumber;
            _networkNo = networkNo;
            _stationNo = stationNo;
        }

        public void Start()
        {
            if (_worker != null && _worker.IsAlive) return;
            _stop = false;
            _worker = new Thread(WorkLoop) { IsBackground = true };
            _worker.Start();
        }

        public void Stop()
        {
            _stop = true;
            if (_worker != null && _worker.IsAlive) _worker.Join(100);
            CloseChannel();
        }


        private void WorkLoop()
        {
            if (!IsConnected) OpenChannel();
            Thread.Sleep(2000);       
        }

        private void OpenChannel()
        {
            
            short dNo = Settings.PlcConnectionSettings.DummyNumber;
            short openResult = MDFUNC32.mdOpen(_channelNo, dNo, ref _path);


            if (openResult != 0 || _path == 0)
            {
                Raise(false, string.Format("通道開啟失敗 (RC={0})", openResult));
                return;
            }

            short _combinesStationNo = (short)((ushort)this.NetworkNo << 8 | (ushort)this.StationNo);
            short result = MDFUNC32.mdControl(_path, _combinesStationNo, 0);

            if (result != 0)
            {
                MDFUNC32.mdClose(_path);
                _path = 0;
                Raise(false, string.Format("與NetWork：{0} Station ：{1} 連線失敗1 (RC={0})",NetworkNo,StationNo, openResult));
                return;
            }


            IsConnected = true;
            Raise(true, string.Format("PLC連線成功，NetWork：{0} Station ：{1}",NetworkNo,StationNo));
        }

        private void CloseChannel()
        {
            if(_path != 0)
            {
                MDFUNC32.mdClose(_path);
            }
            if (IsConnected)
            {
                IsConnected = false;
                Raise(false, "通道已關閉");
            }
        }

        private void Raise(bool ok, string msg)
        {
            var handler = StatusChanged;
            if (handler != null)
            {
                handler(this, new ConnectionStatusEventArgs(ok, msg));
            }
        }

    }
}
