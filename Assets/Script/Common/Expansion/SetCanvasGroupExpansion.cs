using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System;
using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using PlantPlanet.Support;
using Unity.VisualScripting;
using Newtonsoft.Json;

namespace Support.Expansion
{
    /// <summary>
    /// 方便gameObject設置CanvasGroup
    /// </summary>
    public static class SetCanvasGroupExpansion
    {
        

        /// <summary>
        /// 設置CanvasGroup組件的透明度
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetCanvasGroup(this GameObject obj, float value)
            {
                CanvasGroup canvasGroup = null;

                if (!obj.TryGetComponent<CanvasGroup>(out canvasGroup))
                {
                    canvasGroup = obj.AddComponent<CanvasGroup>();
                }
                canvasGroup.DOKill();
                canvasGroup.alpha = value;
            }
        /// <summary>
        /// 設置CanvasGroup組件的透明度
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static  void SetCanvasToOrder(this GameObject obj, int value,string orderName=null,MonoBehaviour mono=null)
        {

            Canvas canvas = null;

            if (!obj.TryGetComponent<Canvas>(out canvas))
            {
                canvas = obj.AddComponent<Canvas>();
            }

            ///unity bug 沒這樣寫他不會設定 canvas.overrideSorting = true; 其他都可以正常運作,推測是跟渲染的順序有關
            async UniTask AlterToTure()
            {
                while (!canvas.overrideSorting)
                {
                    canvas.overrideSorting = true;
                    await UniTask.Yield();
                }

            }

            //mono.StartCoroutine(AlterToTure());
            AlterToTure().Forget() ;

            if (!string.IsNullOrWhiteSpace(orderName)) 
            {
                canvas.sortingLayerName = orderName;
            }
            canvas.sortingOrder= value;

        }

        /// <summary>
        /// 設置物件層級(因為物件有canvas其子物件沒有組件canvas的會參照有canvas的母物件
        /// 所以當角色設置圖層時,要另外給予layer
        /// </summary>
        /// <param name=""></param>
        public static void ClearChildObj(this Transform trans)
        {
            if (trans.childCount>0) 
            {
                for (int i=0;i<trans.childCount;i++)
                {
                     var child = trans.GetChild(i);
                    UnityEngine.Object.Destroy(child.gameObject);
                }
            trans.DetachChildren();
            
            }

        }

        /// <summary>
        /// 關閉所有子物件的動態
        /// </summary>
        /// <param name=""></param>
        public static void CloseChildObjActiveStatus(this Transform trans)
        {
            if (trans.childCount > 0)
            {
                for (int i = 0; i < trans.childCount; i++)
                {
                    var child = trans.GetChild(i);
                    child.gameObject.SetActive(false);
                }
            }
        }


        /// <summary>
        /// 設置物件層級(因為物件有canvas其子物件沒有組件canvas的會參照有canvas的母物件
        /// 所以當角色設置圖層時,要另外給予layer
        /// </summary>
        /// <param name=""></param>
        public static void SetLayer(this GameObject obj,string layerName)
        {
            obj.layer=LayerMask.NameToLayer(layerName);

        }



        #region Coroutinue Func
        public static async UniTask eSetCanvasGroup(this GameObject obj, float value,Action cb=null,float delay=0,float duration=0.2f)
            {
                //Debug.Log("進入淡出入=>"+duration);
                CanvasGroup canvasGroup = null;

                if (!obj.TryGetComponent<CanvasGroup>(out canvasGroup))
                {
                    canvasGroup = obj.AddComponent<CanvasGroup>();
                }
                await UniTask.WaitForSeconds(delay);
                canvasGroup.DOKill();
                await canvasGroup.DOFade(value, duration)
                .OnComplete(()=> { cb(); })
                .AsyncWaitForCompletion();
            }
        #endregion
    }
    /// <summary>
    /// 植米星球Enum擴充
    /// </summary>
    public static class PlantPlanetExpansionOfEnum
    {
        /// <summary>
        /// 獲得一個建築所會生產的所有材料(建築陣列彈窗或辭典會用到)
        /// </summary>
        /// <param name="_list"></param>
        /// <returns></returns>
        public static IngredientKind[] TidyListOutPutIngredientArr(this List<VolumeAndCount> _list)
        {
            //Debug.Log("測試=>"+JsonConvert.SerializeObject(_list));
            List<IngredientKind> ingreds = new List<IngredientKind>();
            
            foreach (var list in _list)
            {
                if (!ingreds.Contains(list.ingredientKind)) ingreds.Add(list.ingredientKind); 
            }
            return ingreds.ToArray();
        }

        /// <summary>
        /// 透過 kind 獲得對應的 functionIcon
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public async static UniTask GetFunctionIcon(this ArchitectureKind kind, Action<Sprite> cb)
        {
            try
            {
                var Info = ArchitectureFixedData.staticArchitectureDictionary[kind];
                await GetFunctionIcon(Info.type,cb);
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
        public async static UniTask GetFunctionIcon(this ArchitectureType type, Action<Sprite> cb,bool  consumeIsReduce=true)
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
                        functionStr =consumeIsReduce? "Reduce" : "Consume";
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
        public async static UniTask GetTerrainSpr(this LandKind kind, Action<Sprite> cb)
        {
            Sprite terrainSpr = null;
            await LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.TerrainIconPath, kind.ToString()), res => { terrainSpr = res; });
            cb(terrainSpr);

        }
    }

}
