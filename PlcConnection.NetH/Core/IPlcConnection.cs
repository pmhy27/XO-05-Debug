using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PlcConnection.NetH.Core
{
    public interface IPlcConnection
    {
        bool IsConnected { get; }
        void Start();
        void Stop();
        event EventHandler<ConnectionStatusEventArgs> StatusChanged;
    }
}
