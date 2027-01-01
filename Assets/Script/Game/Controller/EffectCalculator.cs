using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static PlantPlanet.Game.ExtraAddition;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 純 C# 數值加成計算器（只依賴 PlanetData / PieceLandData Model 與靜態設定，不依賴 View 或 Singleton）
    /// </summary>
    public static class EffectCalculator
    {
        /// <summary>
        /// 計算當前星球與跨星球全域加成的總和
        /// float[0] = 全域加成，float[1] = 當前星球區域加成
        /// </summary>
        public static Dictionary<ArchitectureType, float[]> CalculateEffectTotals(
            PlanetData curPlanetData,
            IReadOnlyList<PlanetData> allPlanets)
        {
            var dic = new Dictionary<ArchitectureType, float[]>()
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
        /// 收集當前星球所有加成 + 其他星球的全域加成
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
        /// 取得指定土地目前建築的加成結果
        /// </summary>
        public static EffectAdditionValue[] GetCurArchEffectValue(
            PieceLandData land,
            PlanetData curPlanetData,
            IReadOnlyList<PlanetData> allPlanets,
            bool justGlobal = false)
        {
            if (land == null || land.archKind == ArchitectureKind.None || land.archData == null)
                return null;

            bool isImprove = land.archKind.GetArchitectureType() switch
            {
                ArchitectureType.ImproveProduct => true,
                ArchitectureType.ImproveMorale => true,
                ArchitectureType.ImproveSpeed => true,
                _ => false
            };

            if (!isImprove) return null;

            var allValues = GetEffectValueArray(land, land.archKind, land.archData.Level, curPlanetData, allPlanets);
            if (allValues == null) return null;

            return justGlobal
                ? allValues.Where(v => v.global).ToArray()
                : allValues;
        }

        /// <summary>
        /// 取得指定建築在指定土地、等級下的所有加成項目（可用於建造前預覽）
        /// </summary>
        public static EffectAdditionValue[] GetEffectValueArray(
            PieceLandData land,
            ArchitectureKind kind,
            byte level,
            PlanetData curPlanetData,
            IReadOnlyList<PlanetData> allPlanets)
        {
            var effects = kind.GetInfo().extraAdditions;
            var valueList = GetEffectTotalValue(land, kind, level, curPlanetData, allPlanets);
            if (effects == null || valueList == null) return null;

            var arr = new EffectAdditionValue[effects.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = new EffectAdditionValue()
                {
                    global = effects[i].addStyle switch
                    {
                        additionStyle.Global => true,
                        additionStyle.GlobalLand => true,
                        additionStyle.GlobalArchType => true,
                        _ => false
                    },
                    addType = effects[i].addType,
                    value = valueList[i]
                };
            }

            return arr;
        }

        /// <summary>
        /// 計算指定土地建築各條額外加成的實際數值
        /// </summary>
        public static List<float> GetEffectTotalValue(
            PieceLandData land,
            ArchitectureKind kind,
            byte level,
            PlanetData curPlanetData,
            IReadOnlyList<PlanetData> allPlanets)
        {
            bool isImprove = kind.GetArchitectureType() switch
            {
                ArchitectureType.ImproveMorale => true,
                ArchitectureType.ImproveProduct => true,
                ArchitectureType.ImproveSpeed => true,
                _ => false
            };

            if (!isImprove) return null;

            var totals = new List<float>();
            var extraList = kind.GetInfo().extraAdditions;
            var effectAdditionList = kind.GetArchitectureEffectTotalFormLevelOfKind(level);

            for (int i = 0; i < extraList.Length; i++)
            {
                var extra = extraList[i];
                var effectValue = effectAdditionList[i];
                if (ExtraAdditionPass(land, extra, curPlanetData, allPlanets))
                {
                    totals.Add(extra.addStyle switch
                    {
                        additionStyle.CurrentPlanetArchType => effectValue * GetArchitectureTypeCount(extra.conditionArchTypeArr, curPlanetData, allPlanets, global: false),
                        additionStyle.GlobalArchType => effectValue * GetArchitectureTypeCount(extra.conditionArchTypeArr, curPlanetData, allPlanets, global: true),
                        additionStyle.CurrentPlanetLand => effectValue * GetTerrainTypeCount(extra.conditionTerrainKindArr, curPlanetData, allPlanets, global: false),
                        additionStyle.GlobalLand => effectValue * GetTerrainTypeCount(extra.conditionTerrainKindArr, curPlanetData, allPlanets, global: true),
                        _ => effectValue
                    });
                }
                else
                {
                    totals.Add(0);
                }
            }

            return totals;
        }

        private static bool ExtraAdditionPass(
            PieceLandData land,
            ExtraAddition extra,
            PlanetData curPlanetData,
            IReadOnlyList<PlanetData> allPlanets)
        {
            bool isArchType = extra.conditionArchTypeArr != null && extra.conditionArchTypeArr.Length > 0;
            PlanetData ownerPlanet = land?.planetData ?? curPlanetData;

            return extra.condition switch
            {
                additionCondition.CurrentPlanet => isArchType
                    ? GetArchitectureTypeCount(extra.conditionArchTypeArr, curPlanetData, allPlanets, global: false) > 0
                    : GetTerrainTypeCount(extra.conditionTerrainKindArr, curPlanetData, allPlanets, global: false) > 0,

                additionCondition.Global => isArchType
                    ? GetArchitectureTypeCount(extra.conditionArchTypeArr, curPlanetData, allPlanets, global: true) > 0
                    : GetTerrainTypeCount(extra.conditionTerrainKindArr, curPlanetData, allPlanets, global: true) > 0,

                additionCondition.Present => land != null && (isArchType
                    ? extra.conditionArchTypeArr.Contains(land.GetCurArchType)
                    : extra.conditionTerrainKindArr.Contains(land.landType)),

                additionCondition.Left => MatchesLand(GetNeighborLandData(ownerPlanet, land.angleToZ + land.radian), extra, isArchType),

                additionCondition.Right => MatchesLand(GetNeighborLandData(ownerPlanet, land.angleToZ - land.radian), extra, isArchType),

                additionCondition.BothSides =>
                    MatchesLand(GetNeighborLandData(ownerPlanet, land.angleToZ - land.radian), extra, isArchType) &&
                    MatchesLand(GetNeighborLandData(ownerPlanet, land.angleToZ + land.radian), extra, isArchType),

                additionCondition.BothSidesOfOne =>
                    MatchesLand(GetNeighborLandData(ownerPlanet, land.angleToZ - land.radian), extra, isArchType) ||
                    MatchesLand(GetNeighborLandData(ownerPlanet, land.angleToZ + land.radian), extra, isArchType),

                _ => true
            };
        }

        private static bool MatchesLand(PieceLandData targetLand, ExtraAddition extra, bool isArchType)
        {
            if (targetLand == null) return false;
            return isArchType
                ? extra.conditionArchTypeArr.Contains(targetLand.GetCurArchType)
                : extra.conditionTerrainKindArr.Contains(targetLand.landType);
        }

        /// <summary>
        /// 直接在 PlanetData Model 上依角度查詢相鄰土地，不再繞道 Planet View
        /// </summary>
        private static PieceLandData GetNeighborLandData(PlanetData planet, float targetAngle)
        {
            if (planet == null || planet.landDataList == null || planet.landDataList.Count == 0)
                return null;

            float normAngle = MathAngle.CalcAngleFor0To360(targetAngle);
            PieceLandData closest = null;
            float minDiff = float.MaxValue;

            for (int i = 0; i < planet.landDataList.Count; i++)
            {
                var piece = planet.landDataList[i];
                if (Mathf.Approximately(piece.angleToZ, normAngle))
                    return piece;

                float diff = Mathf.Abs(piece.angleToZ - normAngle);
                if (diff > 180f) diff = 360f - diff;

                if (diff < minDiff)
                {
                    minDiff = diff;
                    closest = piece;
                }
            }

            return closest;
        }

        private static int GetArchitectureTypeCount(
            ArchitectureType[] types,
            PlanetData curPlanetData,
            IReadOnlyList<PlanetData> allPlanets,
            bool global)
        {
            if (types == null || types.Length == 0) return 0;

            int total = 0;
            if (global)
            {
                if (allPlanets == null) return 0;
                for (int i = 0; i < allPlanets.Count; i++)
                {
                    var planet = allPlanets[i];
                    if (planet?.landDataList == null) continue;
                    for (int a = 0; a < planet.landDataList.Count; a++)
                    {
                        if (types.Contains(planet.landDataList[a].GetCurArchType))
                            total++;
                    }
                }
            }
            else if (curPlanetData?.landDataList != null)
            {
                for (int a = 0; a < curPlanetData.landDataList.Count; a++)
                {
                    if (types.Contains(curPlanetData.landDataList[a].GetCurArchType))
                        total++;
                }
            }

            return total;
        }

        private static int GetTerrainTypeCount(
            TerrainKind[] types,
            PlanetData curPlanetData,
            IReadOnlyList<PlanetData> allPlanets,
            bool global)
        {
            if (types == null || types.Length == 0) return 0;

            int total = 0;
            if (global)
            {
                if (allPlanets == null) return 0;
                for (int i = 0; i < allPlanets.Count; i++)
                {
                    var planet = allPlanets[i];
                    if (planet?.landDataList == null) continue;
                    for (int a = 0; a < planet.landDataList.Count; a++)
                    {
                        if (types.Contains(planet.landDataList[a].landType))
                            total++;
                    }
                }
            }
            else if (curPlanetData?.landDataList != null)
            {
                for (int a = 0; a < curPlanetData.landDataList.Count; a++)
                {
                    if (types.Contains(curPlanetData.landDataList[a].landType))
                        total++;
                }
            }

            return total;
        }
    }
}
