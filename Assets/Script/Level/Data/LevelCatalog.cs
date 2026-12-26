using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡列表，依序解鎖（通關前一關才開放下一關）
    /// </summary>
    [CreateAssetMenu(menuName = "PlantPlanet/Level/Level Catalog", fileName = "LevelCatalog")]
    public class LevelCatalog : ScriptableObject
    {
        /// <summary>依解鎖順序排列的關卡設定。</summary>
        public List<LevelConfig> levels = new List<LevelConfig>();
    }
}
