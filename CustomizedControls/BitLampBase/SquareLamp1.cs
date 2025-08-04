using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;


namespace CustomizedControls
{
    [System.Diagnostics.DebuggerStepThrough]
    public partial class SquareLamp1 : BitLampBase 
    {
        #region 欄位
        private bool _lampState = false;
        private Color _lampOnColor = Color.Lime;
        private Color _lampOffColor = Color.LightSeaGreen;
        private int _BorderThickness = 0;
        #endregion



        public SquareLamp1()
        {
            InitializeComponent();
            UpdateLamp();         // 初始顏色
            this.AutoScaleMode = AutoScaleMode.None;
        }

        protected override void UpdateLampVisuals()
        {
            // 在這裡提供 SquareLamp1 更新外觀的獨特方式：改變自身的背景色。
            this.BackColor = this.LampState ? this.LampOnColor : this.LampOffColor;
        }


        private void UpdateLamp()
        {
            this.BackColor = _lampState ? _lampOnColor : _lampOffColor;
        }


        protected override void OnBackColorChanged(System.EventArgs e)
        {
            base.OnBackColorChanged(e);
            this.Invalidate(); // 當背景顏色改變時，也通知重繪
        }


        [Category("Appearance")]
        public int BorderThickness
        {
            get { return _BorderThickness; }
            set { _BorderThickness = value; }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // 使用 'using' 語法，當離開大括號時，borderPen 會自動被 Dispose()
            using (Pen borderPen = new Pen(Color.Black, _BorderThickness))
            {
                Rectangle borderRect = new Rectangle(0, 0, this.ClientSize.Width - 1, this.ClientSize.Height - 1);
                e.Graphics.DrawRectangle(borderPen, borderRect);
            }
        }
       
        
    }



}