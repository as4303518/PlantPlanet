using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Common
{

    /// <summary>
    /// 紀錄與輔助性質的popupManager
    /// 可能會需要彈窗歷史紀錄，上一個最後彈窗的開啟樣式，轉場運鏡等
    /// </summary>
    public class PopupManager : SingletonMonoBehaviour<PopupManager>
    {
        /// <summary>
        /// 彈窗母物件
        /// </summary>
        [SerializeField]
        private Transform popupParent;

        private FixedSizeQueue<BasePopupParam> PopupParams=new FixedSizeQueue<BasePopupParam>(5);


        public async UniTask OpenPopup(BasePopup popup)
        {
            
             popup.name= popup.GetType().Name;
            popup.transform.SetParentAndInit(popupParent);
            var rect = popup.GetComponent<RectTransform>();
            rect.anchoredPosition=new Vector2(0, 0);
            rect.offsetMax=new Vector2(0, 0);
            rect.offsetMin=new Vector2(0, 0);

            popup.gameObject.SetActive(true);
            PopupParams.Enqueue(popup.Param);
            await popup.TweenIn();
        }

        /// <summary>
        /// 因為會出現在不同的parent上 有時會在PieceCanvas或popup上
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public void CreateTipPopup(Transform parent,TipPopup.TipPopupFunc func)
        {
            var sp = this.Spawn(PoolObjectType.TipPopup);
            sp.transform.SetParent(parent);
            sp.transform.localEulerAngles = Vector3.zero;
            sp.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
            sp.transform.localScale = Vector3.one;
            sp.GetComponent<TipPopup>().Init(func);
        }

        /// <summary>
        /// 生成告示(告知玩家訊息)
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public void CreateNotice(string content)
        {
            Debug.Log("create=>" + content);
        }
        /// <summary>
        /// 尋找彈窗是否開啟過
        /// 優化方案，不需重新生成彈窗
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public GameObject FindPopupFromPopupParent(Type type,GameObject sparePrefab) 
        {
            /*  var typeArr=popupParent.GetComponentsInChildren(type);

              if (typeArr.Length >0)
              {
                  for (int i=1;i<typeArr.Length-1;i++) Destroy(typeArr[i].gameObject);
                  return typeArr[1].gameObject;
              }

              else  return null;*/

            var tarPopup = popupParent.Find(type.Name);
             if (tarPopup == null) return Instantiate(sparePrefab);
            return tarPopup.gameObject;
        }


    }
}
