using system;
using system.collections.generic;
using system.linq;
using system.text;
using plcconnection.neth.core;
using plcconnection.neth.infrastructure;
using system.componentmodel;
using system.windows.forms;

namespace customizedcontrols
{
    public class plcinteractable : usercontrol
    {

        private readonly list<string> _subscribedkeys = new list<string>();

        [category("plc"), description("設定此元件關聯的 plc 點位 key (例如 d100, m50)。第一個 key 通常是主要控制值。")]
        // 為了能在設計器中方便地編輯字串列表，需要一個自訂的 typeconverter，
        // 為了簡化，我們先假設在程式碼中設定。
        public string[] plckeys
        {
            get { return _subscribedkeys.toarray(); }
            set
            {
                _subscribedkeys.clear();
                if (value != null)
                {
                    _subscribedkeys.addrange(value);
                }
                // 當 keys 改變時，重新註冊並觸發一次初始更新
                if (!this.designmode)
                {
                    registerwithrepository();
                    initialupdate();
                }
            }
        }

        public plcinteractable()
        {
            // 在控制項的建構函數中訂閱事件
            // 或者在 load 事件中處理，確保 handle 已創建
            // 只有在非設計模式（也就是執行階段）下，才去掛載這些事件。
            if (!this.designmode)
            {
                this.load += (s, e) => registerwithrepository();
                this.disposed += (s, e) => unregisterfromrepository();
            }
        }

        private void registerwithrepository()
        {
            // 設計模式下不執行
            if (this.designmode) return;

            // 先移除舊的處理程序，防止重複訂閱
            plcdatarepository.instance.datachanged -= onplcdatachanged;
            // 再添加新的處理程序
            plcdatarepository.instance.datachanged += onplcdatachanged;
        }

        private void unregisterfromrepository()
        {
            if (this.designmode) return;
            plcdatarepository.instance.datachanged -= onplcdatachanged;
        }

        // 接收來自 repository 的資料變更通知
        private void onplcdatachanged(object sender, plcdatachangedeventargs e)
        {
            if (this.designmode) return;
            bool needsupdate = false;
            // 檢查變更的項目中，是否有我們關心的 key
            foreach (var changeditem in e.changeditems)
            {
                if (_subscribedkeys.contains(plcbuffer.makekey(changeditem)))
                {
                    needsupdate = true;
                    break;
                }
            }

            if (needsupdate)
            {
                // 使用 safeinvoke 確保在 ui 執行緒上更新
                safeinvoke(() => updatecontrolstate());
            }
        }

        // 執行一次初始值的更新
        private void initialupdate()
        {
            if (this.designmode || !this.ishandlecreated) return;
            safeinvoke(() => updatecontrolstate());
        }

        /// <summary>
        /// 子類別必須覆寫此方法，定義如何根據 repository 中的最新資料來更新自己的外觀。
        /// </summary>
        protected virtual void updatecontrolstate()
        {
            // 子類別實現具體邏輯

        }

        // safeinvoke 保持不變
        protected void safeinvoke(action uiaction)
        {
            if (ishandlecreated && invokerequired)
            {
                try { begininvoke(uiaction); }
                catch { /* 忽略在關閉表單時可能發生的異常 */ }
            }
            else
            {
                // 避免在 handle 尚未建立時執行
                if (ishandlecreated)
                {
                    uiaction();
                }
            }
        }



    }
}
