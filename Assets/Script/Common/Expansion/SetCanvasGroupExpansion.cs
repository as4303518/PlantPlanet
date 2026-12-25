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
using System.Threading;

namespace Common.Support
{
    /// <summary>
    /// 方便gameObject設置CanvasGroup
    /// </summary>
    public static class SetCanvasGroupExpansion
    {
        #region GameObject

        /// <summary>
        /// 設置CanvasGroup組件的透明度
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        public static void SetUICanvasGroup(this GameObject obj, float value)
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
        public static  void SetUICanvasToOrder(this GameObject obj, int value,string orderName=null,MonoBehaviour mono=null)
        {

            Canvas canvas = null;

            if (!obj.TryGetComponent<Canvas>(out canvas))
            {
                canvas = obj.AddComponent<Canvas>();
            }

            ///unity bug 沒這樣寫他不會設定 canvas.overrideSorting = true; 其他都可以正常運作,推測是跟渲染的順序有關
            async UniTask AlterToTure(CancellationToken token)
            {
                const int maxAttempts = 60;
                for (int i = 0; i < maxAttempts && canvas != null && !canvas.overrideSorting; i++)
                {
                    canvas.overrideSorting = true;
                    bool canceled = await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow();
                    if (canceled)
                    {
                        return;
                    }
                }
            }

            //mono.StartCoroutine(AlterToTure());
            AlterToTure(obj.GetCancellationTokenOnDestroy()).Forget();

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
        public static void SetLayer(this GameObject obj, string layerName)
        {
            obj.layer = LayerMask.NameToLayer(layerName);

        }

        #region Coroutinue Func
        /// <summary>
        /// 調整ui透明度
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        /// <param name="cb"></param>
        /// <param name="delay"></param>
        /// <param name="duration"></param>
        /// <returns></returns>
        public static async UniTask eSetUICanvasGroup(this GameObject obj, float value, Action cb = null, float delay = 0, float duration = 0.2f,CancellationToken token=default)
        {
            //Debug.Log("進入淡出入=>"+duration);
            CanvasGroup canvasGroup = null;

            if (!obj.TryGetComponent<CanvasGroup>(out canvasGroup))
            {
                canvasGroup = obj.AddComponent<CanvasGroup>();
            }
            await UniTask.WaitForSeconds(delay,cancellationToken:token);
            canvasGroup.DOKill();
            await canvasGroup.DOFade(value, duration)
            .OnComplete(() => { cb?.Invoke(); }).WithCancellation(token);
        }

        /// <summary>
        /// 設定SpriteRenderer 透明度(包含物件自己與物件所有仔物件)
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="value"></param>
        /// <param name="cb"></param>
        /// <param name="delay"></param>
        /// <param name="duration"></param>
        /// <returns></returns>
        public static async UniTask eSetSpriteGroupRendererTransparency(this GameObject obj, float value, Action cb = null, float delay = 0, float duration = 0.2f, CancellationToken token = default)
        {
            List<UniTask>list=new List<UniTask>();
            var childs=obj.GetComponentsInChildren<SpriteRenderer>();

            for (int i = 0; i < childs.Length; i++) 
                list.Add(childs[i].DOColor(new Color(childs[i].color.r, childs[i].color.g, childs[i].color.b, value),duration).WithCancellation(token));
            
            await UniTask.WhenAll(list);
        }


        #endregion

        #endregion

        #region Transform

        /// <summary>
        /// 設置物件層級(因為物件有canvas其子物件沒有組件canvas的會參照有canvas的母物件
        /// 所以當角色設置圖層時,要另外給予layer
        /// </summary>
        /// <param name=""></param>
        public static void SetParentAndInit(this Transform trans,Transform parent,Vector3? _position= default, Vector3? _scale = null, Vector3? _rotation = null)
        {
            trans.SetParent(parent);
            trans.localPosition = _position??Vector3.zero;
            trans.localScale = _scale ?? Vector3.one;
            trans.localEulerAngles = _rotation ?? Vector3.zero;
            //   trans.localPosition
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
        public static void SetActiveChildObj(this Transform trans,bool active)
        {
            if (trans.childCount > 0)
            {
                for (int i = 0; i < trans.childCount; i++)
                {
                    var child = trans.GetChild(i);
                    child.gameObject.SetActive(active);
                }
            }
        }
        /// <summary>
        /// 遍歷子物件
        /// </summary>
        /// <param name=""></param>
        public static async UniTask eEveryChild(this Transform trans,float delay, Action<int, Transform> cb)
        {
            if (trans.childCount > 0)
            {
                for (int i = 0; i < trans.childCount; i++)
                {
                    var child = trans.GetChild(i);
                    cb(i, child);
                    await UniTask.WaitForSeconds(delay);
                }
            }
        }
        /// <summary>
        /// 遍歷 子物件
        /// </summary>
        /// <param name=""></param>
        public static void EveryChild(this Transform trans, Action<int,Transform> cb)
        {
            if (trans.childCount > 0)
            {
                for (int i = 0; i < trans.childCount; i++)
                {
                    var child = trans.GetChild(i);
                    cb(i,child);
                }
            }
        }
        /// <summary>
        /// 遍歷 子物件
        /// </summary>
        /// <param name=""></param>
        public static void EveryChild(this Transform trans, Action<Transform> cb)
        {
            trans.EveryChild((i, c) => cb(c));
        }
        /// <summary>
        /// 遍歷 子物件
        /// </summary>
        /// <param name=""></param>
        public static void EveryChild<T>(this Transform trans, Action<T> cb)
        {
            if (trans.childCount > 0)
            {
               var arr= trans.GetComponentsInChildren<T>();
                for (int i=0;i<arr.Length;i++) 
                {
                    cb(arr[i]);
                }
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

        #endregion
        #region RectTransform

        /// <summary>
        /// 擴展RectTransform的邊框對齊母物件
        /// </summary>
        /// <param name=""></param>
        public static void SetExtensionsBoundary(this RectTransform trans, Transform parent, Vector3? max = null, Vector3? min = default)
        {
            trans.SetParent(parent);
            trans.anchorMin = min??Vector3.zero;
            trans.anchorMax = max ?? Vector3.one;
            trans.offsetMax = Vector3.zero;
            trans.offsetMin = Vector3.zero;
            trans.localPosition = Vector3.zero;
            trans.localScale = Vector3.one;
            trans.localEulerAngles = Vector3.zero;
            //   trans.localPosition
        }


        #endregion


    }


}//----------spacename
