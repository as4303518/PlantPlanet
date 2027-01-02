using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using PlantPlanet.Support;
using UnityEngine;

namespace PlantPlanet.StaticData
{
    /// <summary>
    /// 靜態資料載入器：負責透過 Addressables 讀取 JSON TextAsset 並以 Newtonsoft.Json 反序列化為強型別資料封裝
    /// </summary>
    public static class StaticDataLoader
    {
        public static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
        {
            MissingMemberHandling = MissingMemberHandling.Ignore,
            NullValueHandling = NullValueHandling.Ignore,
            Converters = new List<JsonConverter> { new StaticDataSafeStringEnumConverter() }
        };

        /// <summary>
        /// 透過 Addressables 載入指定表名的原始 JSON 文字
        /// </summary>
        public static async UniTask<string> LoadRawJsonAsync(string tableName)
        {
            string address = string.Format(ResourcesPath.StaticDataJsonPath, tableName);
            TextAsset asset = null;

            try
            {
                await LoadAssetManager.LoadAsset<TextAsset>(address, res => asset = res);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[StaticDataLoader] Addressables 載入失敗 ({address}): {ex}");
                return null;
            }

            if (asset == null)
            {
                Debug.LogError($"[StaticDataLoader] 找不到靜態資料 TextAsset: {address}");
                return null;
            }

            return asset.text;
        }

        /// <summary>
        /// 反序列化一般靜態資料表 JSON
        /// </summary>
        public static StaticDataTableEnvelope<TRow> DeserializeTable<TRow>(string tableName, string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return new StaticDataTableEnvelope<TRow>
                {
                    table = tableName,
                    version = string.Empty,
                    rows = new List<TRow>()
                };
            }

            try
            {
                var envelope = JsonConvert.DeserializeObject<StaticDataTableEnvelope<TRow>>(json, SerializerSettings);
                if (envelope == null)
                {
                    return new StaticDataTableEnvelope<TRow> { table = tableName, rows = new List<TRow>() };
                }
                if (envelope.rows == null)
                    envelope.rows = new List<TRow>();
                if (string.IsNullOrEmpty(envelope.table))
                    envelope.table = tableName;
                return envelope;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[StaticDataLoader] 反序列化 {tableName} 失敗: {ex}");
                return new StaticDataTableEnvelope<TRow> { table = tableName, rows = new List<TRow>() };
            }
        }

        /// <summary>
        /// 反序列化全域系統常數表 JSON
        /// </summary>
        public static StaticDataGlobalConfigEnvelope DeserializeGlobalConfig(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new StaticDataGlobalConfigEnvelope { table = StaticDataTableNames.GlobalConfig };

            try
            {
                var envelope = JsonConvert.DeserializeObject<StaticDataGlobalConfigEnvelope>(json, SerializerSettings);
                if (envelope == null)
                    return new StaticDataGlobalConfigEnvelope { table = StaticDataTableNames.GlobalConfig };
                if (envelope.entries == null)
                    envelope.entries = new Dictionary<string, StaticDataGlobalConfigEntry>();
                return envelope;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[StaticDataLoader] 反序列化 GlobalConfig 失敗: {ex}");
                return new StaticDataGlobalConfigEnvelope { table = StaticDataTableNames.GlobalConfig };
            }
        }
    }

    /// <summary>
    /// 全遊戲靜態資料表的標準英文表名常數集合（與 Assets/Application/Json/StaticData/*.json 檔名一致）
    /// </summary>
    public static class StaticDataTableNames
    {
        public const string StageBuilding = "StageBuilding";
        public const string StageBuildingLevel = "StageBuildingLevel";
        public const string StageItem = "StageItem";
        public const string StageRecipe = "StageRecipe";
        public const string StageDesign = "StageDesign";
        public const string HomeBuilding = "HomeBuilding";
        public const string HomeBuildingLevel = "HomeBuildingLevel";
        public const string HomeItem = "HomeItem";
        public const string HomeRecipe = "HomeRecipe";
        public const string Npc = "Npc";
        public const string StationPlanet = "StationPlanet";
        public const string MissionPlanet = "MissionPlanet";
        public const string Dialogue = "Dialogue";
        public const string GlobalConfig = "GlobalConfig";

        public static readonly string[] All =
        {
            StageBuilding,
            StageBuildingLevel,
            StageItem,
            StageRecipe,
            StageDesign,
            HomeBuilding,
            HomeBuildingLevel,
            HomeItem,
            HomeRecipe,
            Npc,
            StationPlanet,
            MissionPlanet,
            Dialogue,
            GlobalConfig
        };
    }
}
