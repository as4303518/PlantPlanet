using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using PlantPlanet.Support;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PlantPlanet.Expansion
{

    /// <summary>
    /// 植米星球Enum擴充
    /// </summary>
    public static class PlantPlanetExpansion
    {
        /// <summary>
        /// 獲得一個建築所會生產的所有材料(建築陣列彈窗或辭典會用到)
        /// </summary>
        /// <param name="_list"></param>
        /// <returns></returns>
        public static IEnumerable< IngredientKind> TidyUseIngredientAtAll(this List<VolumeAndCount> _list)
        {
            //Debug.Log("測試=>"+JsonConvert.SerializeObject(_list));
            HashSet<IngredientKind> ingreds = new HashSet<IngredientKind>();

            foreach (var list in _list)
            {
                if (!ingreds.Contains(list.kind)) ingreds.Add(list.kind);
            }
            return ingreds;
        }
        
        /// <summary>
        /// 透過 kind 獲得對應的 functionIcon
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public async static UniTask GetArchTypeSpr(this ArchitectureKind kind, Action<Sprite> cb)
        {
            try
            {
                var Info = ArchitectureFixedData.staticArchitectureDictionary[kind];
                await GetArchTypeSpr(Info.type, cb);
            }
            catch (Exception e)
            {
                Debug.LogError("dont happen event" + e);
            }
        }

        /// <summary>
        /// 根據建築的類型尋找對應的資訊
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public static ArchitectureType GetArchitectureType(this ArchitectureKind kind)
        {
            return ArchitectureFixedData.staticArchitectureDictionary[kind].type;
        }

        /// <summary>
        /// 透過 kind 獲得對應的 functionIcon
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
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
        /// 透過 kind 獲得對應的 functionIcon
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public async static UniTask GetArchitectureSpr(this ArchitectureKind kind, Action<Sprite> cb)
        {
            Sprite architectureSpr = null;
            await LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.ArchitectureKindPath, kind.ToString()), res => { architectureSpr = res; });
            cb(architectureSpr);

        }

        /// <summary>
        /// 透過 kind 獲得對應的 functionIcon
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public async static UniTask GetIngredientSpr(this IngredientKind kind, Action<Sprite> cb)
        {
            Sprite ingredientSpr = null;
            //await LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.IngredientPath, ((int)kind -1)), res => { ingredientSpr = res; });
            await LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.IngredientPath, kind.ToString()), res => { ingredientSpr = res; });
            cb(ingredientSpr);

        }
        /// <summary>
        /// 透過 kind 獲得對應的 functionIcon
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public async static UniTask GetTerrainSpr(this TerrainKind kind, Action<Sprite> cb)
        {
            Sprite terrainSpr = null;
            await LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.TerrainIconPath, kind.ToString()), res => { terrainSpr = res; });
            cb(terrainSpr);

        }
        /// <summary>
        /// 透過 kind 獲得對應的 functionIcon
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public async static UniTask GetTerrainLandPiece(this TerrainKind kind,int angle, Action<Sprite> cb)
        {
            Sprite terrainSpr = null;
            await LoadAssetManager.LoadAsset<Sprite>(
                ResourcesPath.LandPiecePath+kind.ToString()+angle+".png"
                , res => {
                    terrainSpr = res;
                });
            cb(terrainSpr);

        }




    }//----class
}//---------namespace