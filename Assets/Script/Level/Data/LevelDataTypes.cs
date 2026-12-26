using System;
using System.Collections.Generic;
using PlantPlanet.Game;
using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 物品與數量（企劃可在 Inspector 直接編輯）
    /// </summary>
    [Serializable]
    public struct ItemAmount
    {
        /// <summary>此資料對應的材料種類。</summary>
        public IngredientKind item;
        /// <summary>此資料對應的材料數量或目標數量。</summary>
        public int amount;

        /// <summary>建立包含材料種類與數量的資料。</summary>
        /// <param name="item">材料種類。</param>
        /// <param name="amount">材料數量或數量調整值，依方法用途決定。</param>
        public ItemAmount(IngredientKind item, int amount)
        {
            this.item = item;
            this.amount = amount;
        }
    }

    /// <summary>
    /// 建築在關卡中的功能分類
    /// </summary>
    public enum BuildingRole
    {
        /// <summary>主倉庫／倉庫：存取共用庫存、指派搬運工、設定供餐</summary>
        Storage,
        /// <summary>生產或製造：指派工人執行配方</summary>
        Production,
        /// <summary>士氣建築：存在期間持續提供星球士氣</summary>
        Morale,
        /// <summary>裝飾：目前無功能</summary>
        Decoration,
    }

    /// <summary>
    /// 通關條件類型
    /// </summary>
    public enum ObjectiveType
    {
        /// <summary>累計生產（關卡開始後由建築產出的總數）</summary>
        ProduceTotal,
        /// <summary>持有數量（主倉庫目前的數量）</summary>
        HoldInStorage,
        /// <summary>任一棟指定建築達到指定等級</summary>
        BuildingLevel,
    }

    /// <summary>
    /// 通關條件組合方式
    /// </summary>
    public enum ObjectiveMode
    {
        /// <summary>全部達成</summary>
        All,
        /// <summary>達成任一項</summary>
        Any,
    }

    /// <summary>
    /// 自動供餐的選餐方式（依 Notion 02｜核心機制與工作者）
    /// </summary>
    public enum FoodSelectMode
    {
        /// <summary>預設選餐：補充量與體力缺額絕對差最小</summary>
        ClosestFit,
        /// <summary>吃飽優先：先找能補滿的食物再比差額，都補不滿選補充量最大</summary>
        FillFirst,
    }

    /// <summary>
    /// 地形對應的土地圖片
    /// </summary>
    [Serializable]
    public struct TerrainSpriteEntry
    {
        /// <summary>土地對應的地形種類。</summary>
        public TerrainKind terrain;
        /// <summary>每塊土地的角度（45/36/30/24）</summary>
        public int radian;
        /// <summary>用於顯示的圖片。</summary>
        public Sprite sprite;
    }

    /// <summary>材料與數量的顯示格式工具。</summary>
    public static class ItemAmountUtil
    {
        /// <summary>將材料與數量清單整理成介面顯示文字。</summary>
        /// <param name="list">要處理的材料與數量清單。</param>
        /// <param name="catalog">供查詢或解鎖判斷使用的資料表。</param>
        public static string Format(IList<ItemAmount> list, IngredientCatalog catalog)
        {
            if (list == null || list.Count == 0) return "-";
            var parts = new List<string>();
            foreach (var a in list) parts.Add(catalog.DisplayName(a.item) + "×" + a.amount);
            return string.Join("、", parts);
        }
    }
}
