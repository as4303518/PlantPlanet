using System.Collections.Generic;
using static PlantPlanet.Game.PacCell;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 升級彈窗消耗項目顯示資料（純 C#，不依賴 UnityEngine.UI）
    /// </summary>
    public readonly struct LevelUpConsumeItemViewData
    {
        public readonly VolumeAndCount Requirement;
        public readonly int PossessCount;

        public bool IsSufficient => PossessCount >= Requirement.count;

        public LevelUpConsumeItemViewData(VolumeAndCount requirement, int possessCount)
        {
            Requirement = requirement;
            PossessCount = possessCount;
        }
    }

    /// <summary>
    /// 升級彈窗資訊卡群組顯示資料（純 C#）
    /// </summary>
    public readonly struct LevelUpInfoGroupViewData
    {
        public readonly List<PacCellFunc> StyleList;
        public readonly ProductionAndConsumption? TargetPac;

        public LevelUpInfoGroupViewData(List<PacCellFunc> styleList, ProductionAndConsumption? targetPac = null)
        {
            StyleList = styleList;
            TargetPac = targetPac;
        }
    }

    /// <summary>
    /// 升級彈窗完整渲染資料（由 Controller 組裝，交給 View 唯讀渲染）
    /// </summary>
    public sealed class LevelUpViewData
    {
        public string Kind { get; }
        public byte CurLevel { get; }
        public byte NextLevel { get; }
        public bool CanUpgradeByLevel { get; }
        public IReadOnlyList<LevelUpConsumeItemViewData> ConsumeItems { get; }
        public IReadOnlyList<LevelUpInfoGroupViewData> InfoGroups { get; }

        public LevelUpViewData(
            string buildingId,
            byte curLevel,
            byte nextLevel,
            bool canUpgradeByLevel,
            IReadOnlyList<LevelUpConsumeItemViewData> consumeItems,
            IReadOnlyList<LevelUpInfoGroupViewData> infoGroups)
        {
            Kind = buildingId ?? string.Empty;
            CurLevel = curLevel;
            NextLevel = nextLevel;
            CanUpgradeByLevel = canUpgradeByLevel;
            ConsumeItems = consumeItems;
            InfoGroups = infoGroups;
        }
    }
}
