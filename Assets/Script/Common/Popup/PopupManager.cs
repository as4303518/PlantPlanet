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
    public partial class PopupManager : SingletonMonoBehaviour<PopupManager>
    {
        /// <summary>
        /// 彈窗母物件
        /// </summary>
        [SerializeField]
        private Transform popupParent=null;

        /// <summary>
        /// 提示彈窗母物件
        /// </summary>
        [SerializeField]
        private Transform tipParent=null;


        /// <summary>
        /// 彈窗參數
        /// </summary>

        private FixedSizeQueue<BasePopupParam> PopupParams=new FixedSizeQueue<BasePopupParam>(5);
        /// <summary>
        /// 彈窗在關閉全部時的引用
        /// 目的是要執行沒彈窗時的方法
        /// 例如 CanMove
        /// </summary>
        public event Action OnPopupAllCloseCb=null;

        /// <summary>
        /// 只要有彈窗開啟時調用的方法
        ///目的是要執行有彈窗時的方法
        ///例如 CanMove
        /// </summary>
        public event Action OnOncePopupOpenCb = null;




        /// <summary>
        /// 初始化
        /// </summary>
        protected override void Init()
        {
            base.Init();
        }


        public async UniTask OpenPopup(BasePopup popup,Func<UniTask> initCb=null,bool isTip=false)
        {
            popup.gameObject.SetUICanvasGroup(0);
            popup.gameObject.SetActive(true);
            popup.name= popup.GetType().Name;

            if (!isTip)
                popup.transform.SetParentAndInit(popupParent);
            else
                popup.transform.SetParentAndInit(tipParent);

            popup.transform.SetAsLastSibling();
            var rect = popup.GetComponent<RectTransform>();
            rect.anchoredPosition=new Vector2(0, 0);
            rect.offsetMax=new Vector2(0, 0);
            rect.offsetMin=new Vector2(0, 0);
            EventExecute();
            if (initCb!=null) await initCb.Invoke();
            PopupParams.Enqueue(popup.Param);
            await popup.TweenIn();
        }


        /// <summary>
        /// 關閉彈窗
        /// </summary>
        /// <param name="popup"></param>
        /// <returns></returns>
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
        /// 尋找彈窗是否開啟過
        /// 優化方案，不需重新生成彈窗
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public GameObject FindPopupFromPopupParent(Type type,GameObject sparePrefab) 
        {
            var tarPopup = popupParent.Find(type.Name);
             if (tarPopup == null) return Instantiate(sparePrefab);
            return tarPopup.gameObject;
        }
        /// <summary>
        /// 尋找彈窗是否開啟過
        /// 優化方案，不需重新生成彈窗
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public T FindPopupFromPopupParent<T>(GameObject sparePrefab) where T:BasePopup
        {
            var tarPopup = popupParent.Find(typeof(T).Name);
            if (tarPopup == null) return Instantiate(sparePrefab).GetComponent<T>();
            return tarPopup.GetComponent<T>();
        }
        /// <summary>
        /// 尋找彈窗是否開啟過
        /// 優化方案，不需重新生成彈窗
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public T FindPopupFromTipParent<T>(GameObject sparePrefab) where T : BasePopup
        {
            var tarPopup = tipParent.Find(typeof(T).Name);
            if (tarPopup == null) return Instantiate(sparePrefab).GetComponent<T>();
            return tarPopup.GetComponent<T>();
        }
        /// <summary>
        /// 確認是否有彈窗並且是否在休息階段
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public bool CanFindPopupFromTipParent<T>() where T : BasePopup
        {
            
            var tarPopup = tipParent.Find(typeof(T).Name);
            if (tarPopup ?? false) 
            {
                return tarPopup.gameObject.activeInHierarchy;
            }
            else
            {
                return false;
            }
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
