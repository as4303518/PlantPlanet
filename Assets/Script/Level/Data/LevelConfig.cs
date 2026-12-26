using System;
using System.Collections.Generic;
using PlantPlanet.Game;
using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 單塊土地的初始設定
    /// </summary>
    [Serializable]
    public class LandSetup
    {
        /// <summary>土地對應的地形種類。</summary>
        public TerrainKind terrain = TerrainKind.Grass;
        /// <summary>關卡開始時預先放置的建築種類，None 代表空地。</summary>
        [Tooltip("開局已存在的建築（None 為空地）")]
        public ArchitectureKind prebuilt = ArchitectureKind.None;
        /// <summary>預設建築的初始等級。</summary>
        [Min(1)] public int prebuiltLevel = 1;
    }

    /// <summary>
    /// 通關條件
    /// </summary>
    [Serializable]
    public class ObjectiveDef
    {
        /// <summary>通關目標的判定類型。</summary>
        public ObjectiveType type;
        /// <summary>此資料對應的材料種類。</summary>
        public IngredientKind item;
        /// <summary>此資料對應的材料數量或目標數量。</summary>
        [Min(1)] public int amount = 1;
        /// <summary>此目標指定的建築種類。</summary>
        public ArchitectureKind building;
        /// <summary>自訂的目標顯示文字，留空時自動產生。</summary>
        [Tooltip("自訂顯示文字（留空自動產生）")]
        public string customLabel;
    }

    /// <summary>
    /// 關卡設定：地形、資源、初始人口、可建建築、通關條件與獎勵
    /// </summary>
    [CreateAssetMenu(menuName = "PlantPlanet/Level/Level Config", fileName = "Level_")]
    public class LevelConfig : ScriptableObject
    {
        /// <summary>識別關卡或通關紀錄的代號。</summary>
        [Header("基本資料")]
        public string levelId = "1-1";
        /// <summary>關卡在介面上顯示的名稱。</summary>
        public string displayName = "新關卡";
        /// <summary>關卡簡報中顯示的故事文字。</summary>
        [TextArea(3, 6)] public string story;
        /// <summary>關卡難度，範圍為 1 至 5。</summary>
        [Range(1, 5)] public int difficulty = 1;

        /// <summary>星球大小，決定土地數量。</summary>
        [Header("星球")]
        public Planet.PlanetSize planetSize = Planet.PlanetSize.PieceOf8;
        /// <summary>依星球土地順序排列的初始設定。</summary>
        [Tooltip("數量需等於星球土地數，索引 0 位於星球正上方，依逆時針排列")]
        public List<LandSetup> lands = new List<LandSetup>();

        /// <summary>關卡開始時的工人人數。</summary>
        [Header("人力與資源")]
        [Min(0)] public int initialWorkers = 3;
        /// <summary>主倉庫升級時是否允許增加人口。</summary>
        [Tooltip("主倉庫升級時是否增加人口")]
        public bool canAddPopulation = true;
        /// <summary>關卡開始時放入主倉庫的材料。</summary>
        public List<ItemAmount> initialStorage = new List<ItemAmount>();
        /// <summary>關卡提供的基礎星球士氣。</summary>
        [Tooltip("星球基礎士氣")]
        public float baseMorale;

        /// <summary>此關卡允許建造的建築種類。</summary>
        [Header("可建造建築（由關卡決定，不受家園藍圖限制）")]
        public List<ArchitectureKind> allowedBuildings = new List<ArchitectureKind>();

        /// <summary>多個通關目標的組合判定方式。</summary>
        [Header("通關條件")]
        public ObjectiveMode objectiveMode = ObjectiveMode.All;
        /// <summary>此關卡的通關目標清單。</summary>
        public List<ObjectiveDef> objectives = new List<ObjectiveDef>();
        /// <summary>關卡時間限制，單位為秒，零代表不限時。</summary>
        [Tooltip("時間限制（秒），0 為不限時；超時未達成則失敗")]
        [Min(0)] public float timeLimitSeconds;

        /// <summary>首次通關時顯示的固定獎勵清單。</summary>
        [Header("獎勵（固定，重複通關不再發放）")]
        public List<string> rewards = new List<string>();

        /// <summary>此星球設定的土地數量。</summary>
        public int LandCount => (int)planetSize;
    }
}
