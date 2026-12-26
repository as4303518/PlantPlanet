using System;
using System.Collections.Generic;
using PlantPlanet.Game;
using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 材料／食物定義
    /// </summary>
    [Serializable]
    public class IngredientDef
    {
        /// <summary>材料種類。</summary>
        public IngredientKind kind;
        /// <summary>材料在介面上顯示的名稱。</summary>
        public string displayName;
        /// <summary>材料在介面中使用的圖示。</summary>
        public Sprite icon;

        /// <summary>是否可作為工人供餐的食物。</summary>
        [Header("食物（勾選後可在倉庫設定供餐）")]
        public bool isFood;
        /// <summary>食用後可恢復的體力值。</summary>
        [Tooltip("吃下後恢復的體力")]
        public float staminaRestore;
        /// <summary>食用後增加的個人士氣。</summary>
        [Tooltip("吃下後增加的個人士氣（會隨時間消退）")]
        public float moraleBonus;
    }

    /// <summary>
    /// 材料資料表
    /// </summary>
    [CreateAssetMenu(menuName = "PlantPlanet/Level/Ingredient Catalog", fileName = "IngredientCatalog")]
    public class IngredientCatalog : ScriptableObject
    {
        /// <summary>材料與食物定義清單。</summary>
        public List<IngredientDef> items = new List<IngredientDef>();

        /// <summary>供快速查找使用的執行期快取。</summary>
        private Dictionary<IngredientKind, IngredientDef> cache;

        /// <summary>從快取查找材料定義，必要時重建索引。</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        public IngredientDef Get(IngredientKind kind)
        {
            if (cache == null || cache.Count != items.Count)
            {
                cache = new Dictionary<IngredientKind, IngredientDef>();
                foreach (var def in items)
                    if (def != null && !cache.ContainsKey(def.kind)) cache.Add(def.kind, def);
            }
            IngredientDef result;
            return cache.TryGetValue(kind, out result) ? result : null;
        }

        /// <summary>取得材料顯示名稱，缺少名稱時使用種類名稱。</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        public string DisplayName(IngredientKind kind)
        {
            var def = Get(kind);
            return def != null && !string.IsNullOrEmpty(def.displayName) ? def.displayName : kind.ToString();
        }

        /// <summary>取得材料圖示，找不到時回傳空值。</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        public Sprite Icon(IngredientKind kind)
        {
            var def = Get(kind);
            return def != null ? def.icon : null;
        }

        /// <summary>判斷指定材料是否標記為食物。</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        public bool IsFood(IngredientKind kind)
        {
            var def = Get(kind);
            return def != null && def.isFood;
        }

        /// <summary>在編輯器修改資料後清除材料索引。</summary>
        private void OnValidate()
        {
            cache = null;
        }
    }
}
