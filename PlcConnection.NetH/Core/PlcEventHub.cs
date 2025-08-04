using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PlcConnection.NetH.Core
{
    public sealed class PlcEventHub
    {
        private static readonly PlcEventHub _instance = new PlcEventHub();
        //這裡用的是static Constructor,確保Thread-safe
        public static PlcEventHub Instance {get{return _instance;}}

        //單例模式，防止外部NEW
        private PlcEventHub(){}
        
        public EventHandler<PlcValueChangedEventArgs> ValueChanged;

        internal void Raise(object sender, PlcValueChangedEventArgs e)
        {
            var h = ValueChanged;
            if(h != null) h(sender,e);
        }
        
     
        public class PlcValueChangedEventArgs : EventArgs
        {
            public string Key { get; private set; }
            public int NewValue { get; private set; } 

            public PlcValueChangedEventArgs(String key, int newValue)
            {
                Key = key;
                NewValue = newValue;
            }
            
        }
    }
}
