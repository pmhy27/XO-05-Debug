using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using PlcConnection.NetH.Core;
using PlcConnection.NetH.Infrastructure;


namespace CustomizedControls
{
    public partial class ValueBox1 : PlcInteractable
    {

        public ValueBox1()
        {
            this.AutoScaleMode = AutoScaleMode.None;

            InitializeComponent();

            this.Size = new Size(80, 35);
            this.BackColor = Color.Black;
            this.BorderStyle = BorderStyle.FixedSingle;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Font = new Font("Consolas", 12, FontStyle.Bold);
            this.label1.Text = "1234.5";

        }

        [DefaultValue("1234.5")]
        public string Value
        {
            get { return label1.Text; }
            set { label1.Text = value;}
        }

        protected override void UpdateControlState()
        {
            if (this.DesignMode) return;
            // 如果沒有設定關聯的 PLC Key，就不執行任何操作
            if (PlcKeys == null || PlcKeys.Length == 0) return;

            // 我們約定，ValueBox 只關心 PlcKeys 列表中的第一個 Key
            string mainKey = PlcKeys[0];

            // 從「單一事實來源」獲取最新的資料
            PLCBuffer buffer = PlcDataRepository.Instance.GetBuffer(mainKey);

            // 更新 UI
            this.Value = FormatWithDecimal(buffer.Value, _decimalPlaces);
        }
     

        private int _decimalPlaces = 0;
        [Category("Display"),Description("數值顯示的小數位數")]
        public int DecimalPlaces
        {
            get { return _decimalPlaces; }

            set 
            {
                if (value < 0) value = 0;
                _decimalPlaces = value;
                // 當小數位數改變時，也立即更新顯示
                UpdateControlState();
            }
        
        }


        private string FormatWithDecimal(int raw, int _decimalPlaces)
        {
            if (_decimalPlaces <= 0) return raw.ToString();

            bool neg = raw < 0;
            long abs = Math.Abs((long)raw);

            string s = abs.ToString().PadLeft(_decimalPlaces + 1, '0');
            int idx = s.Length - _decimalPlaces;
            string result = s.Substring(0, idx) + "." + s.Substring(idx);

            return neg ? "-" + result : result;
 
        }

    }
}
