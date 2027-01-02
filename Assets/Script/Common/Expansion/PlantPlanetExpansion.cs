using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using PlantPlanet.StaticData;
using PlantPlanet.Support;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Expansion
{
    /// <summary>
    /// 植米星球字串 ID、建築類型與地形相關的資源載入與資料整理擴充方法
    /// </summary>
    public static class PlantPlanetExpansion
    {
        /// <summary>
        /// 整理材料清單中的所有不重複物品 ID
        /// </summary>
        public static IEnumerable<string> TidyUseIngredientAtAll(this List<VolumeAndCount> _list)
        {
            HashSet<string> ingreds = new HashSet<string>(StringComparer.Ordinal);
            if (_list == null) return ingreds;

            foreach (var item in _list)
            {
                if (!string.IsNullOrEmpty(item.kind))
                    ingreds.Add(item.kind);
            }
            return ingreds;
        }

        /// <summary>
        /// 透過建築 ID 獲得對應的功能圖示
        /// </summary>
        public async static UniTask GetArchTypeSpr(this string buildingId, Action<Sprite> cb)
        {
            try
            {
                var archType = StaticDataStageQuery.GetArchitectureType(buildingId);
                await GetArchTypeSpr(archType, cb);
            }
            catch (Exception e)
            {
                Debug.LogError("dont happen event" + e);
            }
        }

        /// <summary>
        /// 根據建築 ID 查詢對應的執行期 ArchitectureType
        /// </summary>
        public static ArchitectureType GetArchitectureType(this string buildingId)
        {
            return StaticDataStageQuery.GetArchitectureType(buildingId);
        }

        /// <summary>
        /// 透過 ArchitectureType 載入對應的功能圖示
        /// </summary>
        public async static UniTask GetArchTypeSpr(this ArchitectureType type, Action<Sprite> cb, bool consumeIsReduce = true)
        {
            Sprite functionSpr = null;
            string functionStr = "";
            try
            {
                switch (type)
                {
                    case ArchitectureType.Production:
                    case ArchitectureType.Fabrication:
                        functionStr = "Add";
                        break;
                    case ArchitectureType.Sale:
                        functionStr = "Store";
                        break;
                    case ArchitectureType.Consume:
                        functionStr = consumeIsReduce ? "Reduce" : "Consume";
                        break;
                    default:
                        functionStr = type.ToString();
                        break;
                }
                await LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.ArchitectureTypeIconPath, functionStr), res => { functionSpr = res; });
                cb(functionSpr);
            }
            catch (Exception e)
            {
                Debug.LogError("dont happen event" + e);
            }
        }

        /// <summary>
        /// 透過建築字串 ID 載入建築主視覺圖片
        /// </summary>
        public async static UniTask GetArchitectureSpr(this string buildingId, Action<Sprite> cb)
        {
            if (string.IsNullOrEmpty(buildingId))
            {
                cb?.Invoke(null);
                return;
            }
            Sprite architectureSpr = null;
            await LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.ArchitectureKindPath, buildingId), res => { architectureSpr = res; });
            cb(architectureSpr);
        }

        /// <summary>
        /// 透過物品字串 ID 載入物品圖示
        /// </summary>
        public async static UniTask GetIngredientSpr(this string itemId, Action<Sprite> cb)
        {
            if (string.IsNullOrEmpty(itemId))
            {
                cb?.Invoke(null);
                return;
            }
            Sprite ingredientSpr = null;
            await LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.IngredientPath, itemId), res => { ingredientSpr = res; });
            cb(ingredientSpr);
        }

        /// <summary>
        /// 透過地形種類載入對應的地形圖示
        /// </summary>
        public async static UniTask GetTerrainSpr(this TerrainKind kind, Action<Sprite> cb)
        {
            Sprite terrainSpr = null;
            await LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.TerrainIconPath, kind.ToString()), res => { terrainSpr = res; });
            cb(terrainSpr);
        }

        /// <summary>
        /// 透過地形種類與角度載入土地切片圖片
        /// </summary>
        public async static UniTask GetTerrainLandPiece(this TerrainKind kind, int angle, Action<Sprite> cb)
        {
            Sprite terrainSpr = null;
            await LoadAssetManager.LoadAsset<Sprite>(
                ResourcesPath.LandPiecePath + kind.ToString() + angle + ".png",
                res => { terrainSpr = res; });
            cb(terrainSpr);
        }
    }
}
