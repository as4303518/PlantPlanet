using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace PlantPlanet.StaticData
{
    /// <summary>
    /// 一般靜態資料表 JSON 根封裝格式（包含表名、版本時間戳與資料列陣列）
    /// </summary>
    [Preserve, Serializable]
    public class StaticDataTableEnvelope<TRow>
    {
        public string table;
        public string version;
        public List<TRow> rows = new List<TRow>();
    }

    /// <summary>
    /// 全域系統常數表（GlobalConfig.json）根封裝格式，以 configKey 為鍵儲存型別與數值字串
    /// </summary>
    [Preserve]
    public class StaticDataGlobalConfigEnvelope
    {
        public string table;
        public string version;
        public Dictionary<string, StaticDataGlobalConfigEntry> entries = new Dictionary<string, StaticDataGlobalConfigEntry>();
    }

    /// <summary>
    /// 全域系統常數表單筆項目的原始型別與字串數值結構
    /// </summary>
    [Preserve, Serializable]
    public class StaticDataGlobalConfigEntry
    {
        public string valueType;
        public string value;
    }
}
