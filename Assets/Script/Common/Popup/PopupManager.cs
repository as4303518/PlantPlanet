using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using PlantPlanet.Game;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
        /// <summary>
        /// 彈窗在關閉全部時的引用
        /// 目的是要執行沒彈窗時的方法
        /// </summary>
        public event Action OnPopupAllCloseCb=null;

        /// <summary>
        /// 只要有彈窗開啟時調用的方法
        ///目的是要執行有彈窗時的方法
        /// </summary>
        public event Action OnOncePopupOpenCb = null;
        /// <summary>
        /// 開啟彈窗 設定母物件及其他設定 先設定透明
        /// </summary>
        /// <param name="popup"></param>
        /// <returns></returns>
        public void OpenPopup(BasePopup popup)
        {
            popup.gameObject.SetUICanvasGroup(0);
            popup.name= popup.GetType().Name;
            popup.transform.SetParentAndInit(popupParent);
            popup.transform.SetAsLastSibling();
            var rect = popup.GetComponent<RectTransform>();
            rect.anchoredPosition=new Vector2(0, 0);
            rect.offsetMax=new Vector2(0, 0);
            rect.offsetMin=new Vector2(0, 0);
            popup.gameObject.SetActive(true);
            PopupParams.Enqueue(popup.Param);
            EventExecute();
        }

        public  async UniTask ClosePopup( BasePopup popup=null) 
        {
            if (popup != null)
            {
                await popup.TweenOut();
                popup.gameObject.SetActive(false);
            }

            EventExecute();
            if(PopupParams.Count>0) PopupParams.Dequeue();
        }
        /// <summary>
        /// 關閉全部的彈窗
        /// </summary>
        /// <returns></returns>
        public async UniTask CloseAllPopup()
        {
            List<UniTask> list=new List<UniTask>(); 
            if (PopupParams.Count <= 0) return;
            var childs=popupParent.GetComponentsInChildren<BasePopup>();
            for (int i = 0;i<childs.Length;i++) 
            {
                var child = childs[i];
                list.Add(child.OnClickCloseBtn());
            }
            await UniTask.WhenAll(list);
            EventExecute();
            if (PopupParams.Count > 0) PopupParams.Clear();
        }
        /// <summary>
        /// 事件執行
        /// </summary>
        private void EventExecute()
        {
            bool isOpen = false;
            popupParent.EveryChild(c =>
            { 
                if(c.gameObject.activeSelf)isOpen = true;
            });

            if (isOpen)
                OnOncePopupOpenCb?.Invoke();
            else 
                OnPopupAllCloseCb?.Invoke();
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
        /// <summary>
        /// 清除事件
        /// </summary>
        private void DisposeEvent()
        {
            OnOncePopupOpenCb = null;
            OnPopupAllCloseCb = null;
        
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            DisposeEvent();
        }

    }
}
