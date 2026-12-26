using System;
using System.Collections.Generic;
using System.Linq;
using PlantPlanet.Game;
using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 生產配方：消耗 inputs，經過 duration 秒後產出 outputs
    /// inputs 為空代表基礎材料，指派工人後持續生產
    /// </summary>
    [Serializable]
    public class RecipeDef
    {
        /// <summary>每輪生產需要消耗的材料清單。</summary>
        public List<ItemAmount> inputs = new List<ItemAmount>();
        /// <summary>每輪生產完成後產出的材料清單。</summary>
        public List<ItemAmount> outputs = new List<ItemAmount>();
        /// <summary>漂浮文字的顯示秒數。</summary>
        [Min(0.1f)] public float duration = 5f;

        /// <summary>配方的第一項產物種類，沒有產物時為 None。</summary>
        public IngredientKind MainOutput => outputs != null && outputs.Count > 0 ? outputs[0].item : IngredientKind.None;
        /// <summary>此配方是否需要投入材料。</summary>
        public bool HasInputs => inputs != null && inputs.Count > 0;
    }

    /// <summary>
    /// 建築單一等級的資料（Lv1 為建造資料）
    /// </summary>
    [Serializable]
    public class BuildingLevelDef
    {
        /// <summary>建造或升級至此等級所需的秒數。</summary>
        [Tooltip("建造／升級到此等級所需時間（秒）")]
        public float buildTime = 5f;
        /// <summary>建造或升級至此等級所需的材料。</summary>
        [Tooltip("建造／升級到此等級的材料（從主倉庫扣除）")]
        public List<ItemAmount> cost = new List<ItemAmount>();
        /// <summary>此等級可指派的生產工人總數。</summary>
        [Tooltip("此等級可同時工作的人數（各配方共用）")]
        public int workerSlots = 1;
        /// <summary>升到此等級時新增的工人人數。</summary>
        [Tooltip("升到此等級時立即增加的工人數（主倉庫用）")]
        public int populationGain;
        /// <summary>此等級建築提供的星球士氣。</summary>
        [Tooltip("士氣建築在此等級提供的星球士氣")]
        public float morale;
        /// <summary>此等級可執行的生產配方。</summary>
        [Tooltip("此等級可執行的完整配方清單")]
        public List<RecipeDef> recipes = new List<RecipeDef>();
    }

    /// <summary>
    /// 建築定義
    /// </summary>
    [Serializable]
    public class BuildingDef
    {
        /// <summary>建築種類。</summary>
        public ArchitectureKind kind;
        /// <summary>建築在介面上顯示的名稱。</summary>
        public string displayName;
        /// <summary>供介面顯示的說明文字。</summary>
        [TextArea] public string description;
        /// <summary>用於顯示的圖片。</summary>
        public Sprite sprite;
        /// <summary>建築在關卡中的功能分類。</summary>
        public BuildingRole role;
        /// <summary>是否為決定人口且不可拆除的主倉庫。</summary>
        [Tooltip("主倉庫（火箭）：等級決定人口，不能拆除")]
        public bool isMainWarehouse;
        /// <summary>允許建造的地形清單，包含 All 時不限制地形。</summary>
        [Tooltip("可建造地形，包含 All 代表任何地形")]
        public List<TerrainKind> buildableTerrain = new List<TerrainKind>();
        /// <summary>依等級順序排列的資料清單。</summary>
        public List<BuildingLevelDef> levels = new List<BuildingLevelDef>();

        /// <summary>建築定義中可用的最高等級。</summary>
        public int MaxLevel => levels != null ? levels.Count : 0;

        /// <summary>取得指定等級的建築設定，超出範圍時使用最接近的等級。</summary>
        /// <param name="level">欲取得的建築等級，從 1 開始。</param>
        public BuildingLevelDef GetLevel(int level)
        {
            if (levels == null || levels.Count == 0) return null;
            int index = Mathf.Clamp(level - 1, 0, levels.Count - 1);
            return levels[index];
        }

        /// <summary>判斷此建築是否可蓋在指定地形。</summary>
        /// <param name="terrain">要判斷或顯示的地形種類。</param>
        public bool CanBuildOn(TerrainKind terrain)
        {
            if (buildableTerrain == null || buildableTerrain.Count == 0) return true;
            return buildableTerrain.Contains(TerrainKind.All) || buildableTerrain.Contains(terrain);
        }

        /// <summary>
        /// 建築在任一等級可生產的材料（預設允許搬出的材料）
        /// </summary>
        public HashSet<IngredientKind> AllOutputs()
        {
            var set = new HashSet<IngredientKind>();
            if (levels == null) return set;
            foreach (var lv in levels)
                if (lv.recipes != null)
                    foreach (var r in lv.recipes)
                        if (r.outputs != null)
                            foreach (var o in r.outputs) set.Add(o.item);
            return set;
        }
    }

    /// <summary>
    /// 建築資料表
    /// </summary>
    [CreateAssetMenu(menuName = "PlantPlanet/Level/Building Catalog", fileName = "BuildingCatalog")]
    public class BuildingCatalog : ScriptableObject
    {
        /// <summary>建築定義清單。</summary>
        public List<BuildingDef> buildings = new List<BuildingDef>();

        /// <summary>依建築種類查找建築定義。</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        public BuildingDef Get(ArchitectureKind kind)
        {
            return buildings.FirstOrDefault(b => b != null && b.kind == kind);
        }
    }
}
