using System.Collections.Generic;
using System.Linq;
using PlantPlanet.StaticData;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 純 C# 效果建築數值加成計算器（全面讀取新版 StaticDataStageBuildingRow / StaticDataStageBuildingLevelRow，同類效果直接疊加）
    /// </summary>
    public static class EffectCalculator
    {
        /// <summary>
        /// 計算當前星球與跨星球全域加成的總和（float[0] = 全域加成，float[1] = 當前星球區域加成）
        /// </summary>
        public static Dictionary<ArchitectureType, float[]> CalculateEffectTotals(
            PlanetData curPlanetData,
            IReadOnlyList<PlanetData> allPlanets)
        {
            var dic = new Dictionary<ArchitectureType, float[]>
            {
                { ArchitectureType.ImproveMorale, new float[2] },
                { ArchitectureType.ImproveProduct, new float[2] },
                { ArchitectureType.ImproveSpeed, new float[2] },
            };

            if (curPlanetData == null) return dic;

            List<EffectAdditionValue> list = CollectAllEffectValues(curPlanetData, allPlanets);
            for (int i = 0; i < list.Count; i++)
            {
                var eav = list[i];
                if (dic.TryGetValue(eav.addType, out var bucket))
                {
                    bucket[eav.global ? 0 : 1] += eav.value;
                }
            }

            return dic;
        }

        /// <summary>
        /// 收集當前星球所有效果建築的疊加數值
        /// </summary>
        public static List<EffectAdditionValue> CollectAllEffectValues(
            PlanetData curPlanetData,
            IReadOnlyList<PlanetData> allPlanets)
        {
            var list = new List<EffectAdditionValue>();
            if (curPlanetData == null) return list;

            for (int i = 0; i < curPlanetData.landDataList.Count; i++)
            {
                var piece = curPlanetData.landDataList[i];
                var effects = GetCurArchEffectValue(piece, curPlanetData, allPlanets, justGlobal: false);
                if (effects != null)
                    list.AddRange(effects);
            }

            if (allPlanets != null)
            {
                for (int i = 0; i < allPlanets.Count; i++)
                {
                    var planet = allPlanets[i];
                    if (planet == null || planet.num == curPlanetData.num) continue;

                    for (int a = 0; a < planet.landDataList.Count; a++)
                    {
                        var piece = planet.landDataList[a];
                        var effects = GetCurArchEffectValue(piece, curPlanetData, allPlanets, justGlobal: true);
                        if (effects != null)
                            list.AddRange(effects);
                    }
                }
            }

            return list;
        }

        /// <summary>
        /// 取得指定土地目前建築的效果加成
        /// </summary>
        public static EffectAdditionValue[] GetCurArchEffectValue(
            PieceLandData land,
            PlanetData curPlanetData,
            IReadOnlyList<PlanetData> allPlanets,
            bool justGlobal = false)
        {
            if (land == null || string.IsNullOrEmpty(land.archKind) || land.archData == null)
                return null;

            var allValues = GetEffectValueArray(land, land.archKind, land.archData.Level, curPlanetData, allPlanets);
            if (allValues == null) return null;

            return justGlobal
                ? allValues.Where(v => v.global).ToArray()
                : allValues;
        }

        /// <summary>
        /// 取得指定建築在指定等級下的效果數值陣列
        /// </summary>
        public static EffectAdditionValue[] GetEffectValueArray(
            PieceLandData land,
            string buildingId,
            byte level,
            PlanetData curPlanetData,
            IReadOnlyList<PlanetData> allPlanets)
        {
            if (StaticDataStageQuery.TryGetEffectInfo(buildingId, level, out var effectType, out var effectValue, out _))
            {
                return new[]
                {
                    new EffectAdditionValue
                    {
                        global = false,
                        addType = StaticDataStageQuery.MapEffectTypeToArchitectureType(effectType),
                        value = effectValue
                    }
                };
            }

            return null;
        }

        /// <summary>
        /// 計算指定建築於指定等級的效果數值清單
        /// </summary>
        public static List<float> GetEffectTotalValue(
            PieceLandData land,
            string buildingId,
            byte level,
            PlanetData curPlanetData,
            IReadOnlyList<PlanetData> allPlanets)
        {
            if (StaticDataStageQuery.TryGetEffectInfo(buildingId, level, out _, out var effectValue, out _))
            {
                return new List<float> { effectValue };
            }

            return null;
        }
    }
}
