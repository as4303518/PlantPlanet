using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace PlantPlanet.StaticData
{
    /// <summary>
    /// 遊戲靜態資料唯一執行期入口（純 C# static 服務）：於 MainManager.Init() 透過 Addressables 載入所有 JSON 表並建置查詢索引
    /// </summary>
    public static class StaticDataManager
    {
        public static bool IsLoaded { get; private set; }
        public static event Action OnReloaded;

        // 關卡（Stage）
        public static StaticDataStageBuildingTable StageBuildings { get; private set; } = StaticDataStageBuildingTable.Empty;
        public static StaticDataStageBuildingLevelTable StageBuildingLevels { get; private set; } = StaticDataStageBuildingLevelTable.Empty;
        public static StaticDataStageItemTable StageItems { get; private set; } = StaticDataStageItemTable.Empty;
        public static StaticDataStageRecipeTable StageRecipes { get; private set; } = StaticDataStageRecipeTable.Empty;
        public static StaticDataStageDesignTable StageDesigns { get; private set; } = StaticDataStageDesignTable.Empty;

        // 家園（Home）
        public static StaticDataHomeBuildingTable HomeBuildings { get; private set; } = StaticDataHomeBuildingTable.Empty;
        public static StaticDataHomeBuildingLevelTable HomeBuildingLevels { get; private set; } = StaticDataHomeBuildingLevelTable.Empty;
        public static StaticDataHomeItemTable HomeItems { get; private set; } = StaticDataHomeItemTable.Empty;
        public static StaticDataHomeRecipeTable HomeRecipes { get; private set; } = StaticDataHomeRecipeTable.Empty;

        // 世界與劇情（World）
        public static StaticDataNpcTable Npcs { get; private set; } = StaticDataNpcTable.Empty;
        public static StaticDataStationPlanetTable StationPlanets { get; private set; } = StaticDataStationPlanetTable.Empty;
        public static StaticDataMissionPlanetTable MissionPlanets { get; private set; } = StaticDataMissionPlanetTable.Empty;
        public static StaticDataDialogueTable Dialogues { get; private set; } = StaticDataDialogueTable.Empty;

        // 全域系統常數
        public static StaticDataGlobalConfig Config { get; private set; } = new StaticDataGlobalConfig();

        /// <summary>
        /// 透過 Addressables 並行載入所有靜態資料表 JSON
        /// </summary>
        public static async UniTask LoadAllAsync(bool forceReload = false)
        {
            if (IsLoaded && !forceReload)
                return;

            var tableNames = StaticDataTableNames.All;
            var tasks = new UniTask<string>[tableNames.Length];
            for (int i = 0; i < tableNames.Length; i++)
            {
                tasks[i] = StaticDataLoader.LoadRawJsonAsync(tableNames[i]);
            }

            string[] rawJsons = await UniTask.WhenAll(tasks);

            var map = new Dictionary<string, string>(tableNames.Length, StringComparer.Ordinal);
            for (int i = 0; i < tableNames.Length; i++)
            {
                map[tableNames[i]] = rawJsons[i];
            }

            LoadFromJsonMap(map);

            Debug.Log(
                $"[StaticDataManager] 靜態資料載入完成：" +
                $"StageBuilding={StageBuildings.Count}, " +
                $"StageBuildingLevel={StageBuildingLevels.Count}, " +
                $"StageItem={StageItems.Count}, " +
                $"StageRecipe={StageRecipes.Count}, " +
                $"StageDesign={StageDesigns.Count}, " +
                $"HomeBuilding={HomeBuildings.Count}, " +
                $"HomeBuildingLevel={HomeBuildingLevels.Count}, " +
                $"HomeItem={HomeItems.Count}, " +
                $"HomeRecipe={HomeRecipes.Count}, " +
                $"Npc={Npcs.Count}, " +
                $"StationPlanet={StationPlanets.Count}, " +
                $"MissionPlanet={MissionPlanets.Count}, " +
                $"Dialogue={Dialogues.Count}, " +
                $"GlobalConfig={Config.RawEntries.Count}");
        }

        /// <summary>
        /// 由 TableName -> JSON 字典直接建立所有記憶體表（供單元測試、編輯器預覽或未來熱更新重載使用）
        /// </summary>
        public static void LoadFromJsonMap(IReadOnlyDictionary<string, string> jsonByTable)
        {
            string GetJson(string name) =>
                jsonByTable != null && jsonByTable.TryGetValue(name, out var j) ? j : null;

            var stageBld = StaticDataLoader.DeserializeTable<StaticDataStageBuildingRow>(StaticDataTableNames.StageBuilding, GetJson(StaticDataTableNames.StageBuilding));
            var stageBldLv = StaticDataLoader.DeserializeTable<StaticDataStageBuildingLevelRow>(StaticDataTableNames.StageBuildingLevel, GetJson(StaticDataTableNames.StageBuildingLevel));
            var stageItem = StaticDataLoader.DeserializeTable<StaticDataStageItemRow>(StaticDataTableNames.StageItem, GetJson(StaticDataTableNames.StageItem));
            var stageRecipe = StaticDataLoader.DeserializeTable<StaticDataStageRecipeRow>(StaticDataTableNames.StageRecipe, GetJson(StaticDataTableNames.StageRecipe));
            var stageDesign = StaticDataLoader.DeserializeTable<StaticDataStageDesignRow>(StaticDataTableNames.StageDesign, GetJson(StaticDataTableNames.StageDesign));

            var homeBld = StaticDataLoader.DeserializeTable<StaticDataHomeBuildingRow>(StaticDataTableNames.HomeBuilding, GetJson(StaticDataTableNames.HomeBuilding));
            var homeBldLv = StaticDataLoader.DeserializeTable<StaticDataHomeBuildingLevelRow>(StaticDataTableNames.HomeBuildingLevel, GetJson(StaticDataTableNames.HomeBuildingLevel));
            var homeItem = StaticDataLoader.DeserializeTable<StaticDataHomeItemRow>(StaticDataTableNames.HomeItem, GetJson(StaticDataTableNames.HomeItem));
            var homeRecipe = StaticDataLoader.DeserializeTable<StaticDataHomeRecipeRow>(StaticDataTableNames.HomeRecipe, GetJson(StaticDataTableNames.HomeRecipe));

            var npc = StaticDataLoader.DeserializeTable<StaticDataNpcRow>(StaticDataTableNames.Npc, GetJson(StaticDataTableNames.Npc));
            var station = StaticDataLoader.DeserializeTable<StaticDataStationPlanetRow>(StaticDataTableNames.StationPlanet, GetJson(StaticDataTableNames.StationPlanet));
            var mission = StaticDataLoader.DeserializeTable<StaticDataMissionPlanetRow>(StaticDataTableNames.MissionPlanet, GetJson(StaticDataTableNames.MissionPlanet));
            var dialogue = StaticDataLoader.DeserializeTable<StaticDataDialogueRow>(StaticDataTableNames.Dialogue, GetJson(StaticDataTableNames.Dialogue));
            var configEnv = StaticDataLoader.DeserializeGlobalConfig(GetJson(StaticDataTableNames.GlobalConfig));

            StageBuildings = new StaticDataStageBuildingTable(stageBld.version, stageBld.rows);
            StageBuildingLevels = new StaticDataStageBuildingLevelTable(stageBldLv.version, stageBldLv.rows);
            StageItems = new StaticDataStageItemTable(stageItem.version, stageItem.rows);
            StageRecipes = new StaticDataStageRecipeTable(stageRecipe.version, stageRecipe.rows);
            StageDesigns = new StaticDataStageDesignTable(stageDesign.version, stageDesign.rows);

            HomeBuildings = new StaticDataHomeBuildingTable(homeBld.version, homeBld.rows);
            HomeBuildingLevels = new StaticDataHomeBuildingLevelTable(homeBldLv.version, homeBldLv.rows);
            HomeItems = new StaticDataHomeItemTable(homeItem.version, homeItem.rows);
            HomeRecipes = new StaticDataHomeRecipeTable(homeRecipe.version, homeRecipe.rows);

            Npcs = new StaticDataNpcTable(npc.version, npc.rows);
            StationPlanets = new StaticDataStationPlanetTable(station.version, station.rows);
            MissionPlanets = new StaticDataMissionPlanetTable(mission.version, mission.rows);
            Dialogues = new StaticDataDialogueTable(dialogue.version, dialogue.rows);
            Config = StaticDataGlobalConfig.FromEnvelope(configEnv);

            IsLoaded = true;
            OnReloaded?.Invoke();
        }

        /// <summary>
        /// 進入 Play Mode 時重置靜態旗標，避免 Domain Reload 關閉時殘留舊資料狀態
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            IsLoaded = false;
            OnReloaded = null;
        }
    }
}
