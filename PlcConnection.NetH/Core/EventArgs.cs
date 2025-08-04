using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PlcConnection.NetH.Core
{
    public class PlcDataChangedEventArgs : EventArgs
    {
        public IList<PLCBuffer> ChangedItems { get; private set; }

        public PlcDataChangedEventArgs(IList<PLCBuffer> changedItems)
        {
            ChangedItems = changedItems;
        }
    }

    public class ConnectionStatusEventArgs : EventArgs
    {
        public bool IsSuccessful { get; private set; }
        public string Message { get; private set; }
        public ConnectionStatusEventArgs(bool ok, string msg)
        {
            IsSuccessful = ok;
            Message = msg;
        }
    }
}
