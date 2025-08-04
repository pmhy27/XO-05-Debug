using System.ComponentModel;
using System.Drawing;
using PlcConnection.NetH.Core;
using PlcConnection.NetH.Infrastructure;


namespace CustomizedControls
{
    /// <summary>
    /// 代表一個由 PLC 單點位 (ON/OFF) 控制的燈類元件的基底類別。
    /// 這是一個抽象類別，不能直接使用，必須被繼承。
    /// </summary>
    public abstract class BitLampBase : PlcInteractable
    {
        private bool _lampState = false;
        private Color _lampOnColor = Color.Red;
        private Color _lampOffColor = Color.Gray;

        [Category("Lamp"), Description("燈號目前狀態；True=亮燈")]
        public bool LampState
        {
            get { return _lampState; }
            // 讓外部只能讀取，狀態由內部PLC訊號決定
            protected set
            {
                if (_lampState != value)
                {
                    _lampState = value;
                    UpdateLampVisuals(); // 當狀態改變時，更新外觀
                }
            }
        }

        [Category("Lamp"), Description("亮燈時的顏色")]
        public Color LampOnColor
        {
            get { return _lampOnColor; }
            set { _lampOnColor = value; UpdateLampVisuals(); }
        }

        [Category("Lamp"), Description("滅燈時的顏色")]
        public Color LampOffColor
        {
            get { return _lampOffColor; }
            set { _lampOffColor = value; UpdateLampVisuals(); }
        }

        /// <summary>
        /// 這是核心的邏輯，負責從資料倉儲拿資料並更新燈的狀態。
        /// 我們使用 sealed override，代表繼承此類別的子類別「不能」再修改這個邏輯了。
        /// </summary>
        protected sealed override void UpdateControlState()
        {
            if (PlcKeys == null || PlcKeys.Length == 0) return;

            // 燈類元件只關心第一個 Key
            string mainKey = PlcKeys[0];
            PLCBuffer buffer = PlcDataRepository.Instance.GetBuffer(mainKey);

            // 核心判斷邏輯：值大於 0 就亮燈
            this.LampState = buffer.Value > 0;
        }

        /// <summary>
        /// 這是一個「抽象方法」。它沒有實作內容，
        /// 作用是「強制」所有繼承 BitLampBase 的子類別，
        /// 都必須提供一個屬於它們自己的方法來更新視覺外觀。
        /// </summary>
        protected abstract void UpdateLampVisuals();
    }
}