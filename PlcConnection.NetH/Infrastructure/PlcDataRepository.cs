using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.Concurrent;
using PlcConnection.NetH.Core;
using System.Text.RegularExpressions;

namespace PlcConnection.NetH.Infrastructure
{
    public sealed class PlcDataRepository
    {
        //使用單例模式，確保整個應用程式只有一個資料倉儲實例
        private static readonly Lazy<PlcDataRepository> lazyInstance =
        new Lazy<PlcDataRepository>(() => new PlcDataRepository());

        public static PlcDataRepository Instance { get { return lazyInstance.Value; } }

        private readonly ConcurrentDictionary<string, PLCBuffer> _dataStore = new ConcurrentDictionary<string, PLCBuffer>();

        public event EventHandler<PlcDataChangedEventArgs> DataChanged;

        private PlcDataRepository() { }

        public void UpdateValues(Dictionary<String, short> updates)
        {
            if (updates == null || updates.Count == 0) return;

            List<PLCBuffer> changedItems = new List<PLCBuffer>();

            foreach (var entry in updates)
            {
                // GetOrAdd 是一個原子操作，如果 Key 已存在，就取得它；
                // 如果不存在，就用下面提供的方法創建一個新的 PLCBuffer。
                var buffer = GetBuffer(entry.Key);

                // 只有當值真正發生變化時，才更新並觸發事件
                if (buffer.Value != entry.Value)
                {
                    buffer.Value = entry.Value;
                    changedItems.Add(buffer);
                }
            }

            if (changedItems.Count > 0)
            {
                OnDataChanged(new PlcDataChangedEventArgs(changedItems));
            }
        }

        public PLCBuffer GetBuffer(string key)
        {
            return _dataStore.GetOrAdd(key, (k) =>
            {
                string deviceType;
                int address;
                ParseKey(key, out deviceType, out address);
                return new PLCBuffer
                {
                    DeviceType = deviceType,
                    Address = address
                };
            });
        }

        // 觸發事件的輔助方法
        private void OnDataChanged(PlcDataChangedEventArgs e)
        {
            EventHandler<PlcDataChangedEventArgs> handler = DataChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        private static void ParseKey(string key, out string deviceType, out int address)
        {
            // 確保 Key 不是空的
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentException("PLC 位址 Key 不可為空。", "key");
            }

            // 使用正則表達式來匹配 "非數字部分" 和 "數字部分"
            // ^           - 匹配字串的開頭
            // ([A-Za-z]+) - 捕獲組 1: 匹配一個或多個英文字母 (大小寫不拘)。這就是 DeviceType。
            // (\d+)       - 捕獲組 2: 匹配一個或多個數字。這就是 Address。
            // $           - 匹配字串的結尾
            var match = Regex.Match(key.Trim(), @"^([A-Za-z]+)(\d+)$");

            if (match.Success)
            {
                // 匹配成功
                deviceType = match.Groups[1].Value.ToUpper(); // 將裝置類型統一轉為大寫，方便後續處理
                address = int.Parse(match.Groups[2].Value);
            }
            else
            {
                // 如果 Key 的格式不符合 "字母+數字" 的規則，則拋出異常
                throw new FormatException(string.Format("無效的 PLC 位址 Key 格式: '{0}'。預期格式為 '裝置類型'+'數字位址' (例如 'D100' 或 'M0')。", key));
            }
        }

    }
}
