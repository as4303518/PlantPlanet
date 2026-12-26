using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡系統的資料入口，集中引用所有可編輯資料
    /// </summary>
    [CreateAssetMenu(menuName = "PlantPlanet/Level/Level Game Database", fileName = "LevelGameDatabase")]
    public class LevelGameDatabase : ScriptableObject
    {
        /// <summary>材料與食物的資料表。</summary>
        public IngredientCatalog ingredients;
        /// <summary>所有建築定義的清單。</summary>
        public BuildingCatalog buildings;
        /// <summary>工人、體力與倉庫的共用平衡數值。</summary>
        public LevelBalance balance;
        /// <summary>關卡清單與解鎖順序的資料表。</summary>
        public LevelCatalog levels;
        /// <summary>關卡畫面使用的圖片、字型與配色。</summary>
        public LevelUISkin skin;
    }
}
