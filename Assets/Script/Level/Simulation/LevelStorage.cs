using System;
using System.Collections.Generic;
using PlantPlanet.Game;
using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 倉庫（共用主倉庫或建築本地倉庫）
    /// 支援預約，避免多位搬運工重複接下同一份材料
    /// </summary>
    public class LevelStorage
    {
        /// <summary>各材料的庫存總數，包含已預約數量。</summary>
        private readonly Dictionary<IngredientKind, int> counts = new Dictionary<IngredientKind, int>();
        /// <summary>各材料已被搬運工作預約的數量。</summary>
        private readonly Dictionary<IngredientKind, int> reserved = new Dictionary<IngredientKind, int>();

        /// <summary>每種材料上限</summary>
        public int Cap { get; private set; }

        /// <summary>內容變動的版本號（UI 用來判斷是否需要刷新）</summary>
        public int Version { get; private set; }

        /// <summary>庫存或預約數量變動時觸發。</summary>
        public event Action OnChanged;

        /// <summary>遞增版本號並通知庫存已變動。</summary>
        private void NotifyChanged()
        {
            Version++;
            if (OnChanged != null) OnChanged();
        }

        /// <summary>建立每種材料具有指定容量上限的倉庫。</summary>
        /// <param name="cap">每種材料的庫存容量上限。</param>
        public LevelStorage(int cap)
        {
            Cap = Mathf.Max(1, cap);
        }

        /// <summary>查詢指定材料的庫存總數，包含已預約數量。</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        public int Count(IngredientKind kind)
        {
            int v;
            return counts.TryGetValue(kind, out v) ? v : 0;
        }

        /// <summary>查詢指定材料目前已預約的數量。</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        public int Reserved(IngredientKind kind)
        {
            int v;
            return reserved.TryGetValue(kind, out v) ? v : 0;
        }

        /// <summary>扣除預約後可用數量</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        public int Available(IngredientKind kind)
        {
            return Mathf.Max(0, Count(kind) - Reserved(kind));
        }

        /// <summary>查詢指定材料距離容量上限還能存入多少。</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        public int SpaceFor(IngredientKind kind)
        {
            return Mathf.Max(0, Cap - Count(kind));
        }

        /// <summary>存入，回傳實際存入數量（超過上限的部分不存入）</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        /// <param name="amount">材料數量或數量調整值，依方法用途決定。</param>
        public int Add(IngredientKind kind, int amount)
        {
            if (amount <= 0 || kind == IngredientKind.None) return 0;
            int accepted = Mathf.Min(amount, SpaceFor(kind));
            if (accepted <= 0) return 0;
            counts[kind] = Count(kind) + accepted;
            NotifyChanged();
            return accepted;
        }

        /// <summary>從可用數量取出</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        /// <param name="amount">材料數量或數量調整值，依方法用途決定。</param>
        public bool Remove(IngredientKind kind, int amount)
        {
            if (amount <= 0) return true;
            if (Available(kind) < amount) return false;
            counts[kind] = Count(kind) - amount;
            NotifyChanged();
            return true;
        }

        /// <summary>合併重複材料後，檢查可用庫存是否足以支付清單。</summary>
        /// <param name="list">要處理的材料與數量清單。</param>
        public bool HasAll(IList<ItemAmount> list)
        {
            if (list == null) return true;
            // 同一種材料可能重複出現，先合併
            var need = new Dictionary<IngredientKind, int>();
            foreach (var a in list)
            {
                int v;
                need.TryGetValue(a.item, out v);
                need[a.item] = v + a.amount;
            }
            foreach (var pair in need)
                if (Available(pair.Key) < pair.Value) return false;
            return true;
        }

        /// <summary>材料足夠時扣除整份清單，否則不扣除。</summary>
        /// <param name="list">要處理的材料與數量清單。</param>
        public bool RemoveAll(IList<ItemAmount> list)
        {
            if (!HasAll(list)) return false;
            if (list != null)
                foreach (var a in list) Remove(a.item, a.amount);
            return true;
        }

        /// <summary>依序存入清單中的材料，超出容量的部分不會存入。</summary>
        /// <param name="list">要處理的材料與數量清單。</param>
        public void AddAll(IList<ItemAmount> list)
        {
            if (list == null) return;
            foreach (var a in list) Add(a.item, a.amount);
        }

        /// <summary>預約可用材料，數量不足時回傳失敗。</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        /// <param name="amount">材料數量或數量調整值，依方法用途決定。</param>
        public bool Reserve(IngredientKind kind, int amount)
        {
            if (amount <= 0) return true;
            if (Available(kind) < amount) return false;
            reserved[kind] = Reserved(kind) + amount;
            NotifyChanged();
            return true;
        }

        /// <summary>釋放指定材料的預約數量。</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        /// <param name="amount">材料數量或數量調整值，依方法用途決定。</param>
        public void Release(IngredientKind kind, int amount)
        {
            if (amount <= 0) return;
            reserved[kind] = Mathf.Max(0, Reserved(kind) - amount);
            NotifyChanged();
        }

        /// <summary>取走先前預約的材料</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        /// <param name="amount">材料數量或數量調整值，依方法用途決定。</param>
        public int TakeReserved(IngredientKind kind, int amount)
        {
            int take = Mathf.Min(amount, Reserved(kind), Count(kind));
            if (take <= 0) return 0;
            reserved[kind] = Reserved(kind) - take;
            counts[kind] = Count(kind) - take;
            NotifyChanged();
            return take;
        }

        /// <summary>清除所有庫存與材料預約。</summary>
        public void Clear()
        {
            if (counts.Count == 0 && reserved.Count == 0) return;
            counts.Clear();
            reserved.Clear();
            NotifyChanged();
        }

        /// <summary>目前有庫存的材料</summary>
        public List<KeyValuePair<IngredientKind, int>> NonEmptyItems()
        {
            var list = new List<KeyValuePair<IngredientKind, int>>();
            foreach (var pair in counts)
                if (pair.Value > 0) list.Add(pair);
            list.Sort((a, b) => a.Key.CompareTo(b.Key));
            return list;
        }

        /// <summary>加總倉庫內所有材料的數量。</summary>
        public int TotalCount()
        {
            int total = 0;
            foreach (var pair in counts) total += pair.Value;
            return total;
        }
    }
}
