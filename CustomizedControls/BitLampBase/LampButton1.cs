using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using PlcConnection.NetH.Core;                         // 引用 PLCBuffer / IPlcDevice

namespace CustomizedControls
{
    public partial class LampButton1 : BitLampBase
    {
        #region 
        private bool  _lampState    = false;
        private Color _lampOnColor  = Color.Red;
        private Color _lampOffColor = Color.DeepSkyBlue;
        #endregion
     

        public LampButton1()
        {
            InitializeComponent();
            UpdateLamp();

            this.AutoScaleMode = AutoScaleMode.None;
            this.Size = new Size(200, 65);
            this.Font = new Font("Microsoft JhengHei", 12, FontStyle.Bold);
            this.btnAction.UseVisualStyleBackColor = false;

        }

        protected override void UpdateLampVisuals()
        {
            // 在這裡提供 LampButton1 更新外觀的獨特方式：改變內部按鈕的背景色。
            btnAction.BackColor = this.LampState ? this.LampOnColor : this.LampOffColor;
            btnAction.ForeColor = Color.White; // 確保文字顏色可見
        }

        [Category("Appearance")]
        public string ButtonText
        {
            get { return btnAction.Text; }
            set { btnAction.Text = value; }
        }

        private void UpdateLamp()
        {
            btnAction.BackColor = _lampState ? _lampOnColor : _lampOffColor;
            btnAction.ForeColor = Color.White;
        }

        public event EventHandler ButtonClick
        {
            add    { btnAction.Click += value; }
            remove { btnAction.Click -= value; }
        }




    }

    
}

