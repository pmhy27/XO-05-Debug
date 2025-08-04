using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PlcConnection.NetH.Settings
{
    /// <summary>
    /// 用來集中管理 PLC 連線的初始參數，未來也可由 UI 介面或設定檔動態改寫這些值。
    /// </summary>
    public  class PlcConnectionSettings
    {
        /// <summary>
        /// 連線Channel號碼 (mdOpen 第一個參數)，預設 51
        /// </summary>
        public static short ChannelNumber { get; set; }

        /// <summary>
        /// Dummy (mdOpen 第二個參數)，固定為 -1 
        /// </summary>
        public static short DummyNumber { get; set; }

        static PlcConnectionSettings()
        {
            ChannelNumber = 51;
            DummyNumber = -1;
        }
    }
}
