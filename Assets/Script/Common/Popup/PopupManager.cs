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
        private FixedSizeQueue<BasePopupParam> PopupParams = new FixedSizeQueue<BasePopupParam>(5);

        /// <summary>
        /// 彈窗單例快取（取代 Transform.Find 字串查詢）
        /// </summary>
        private readonly Dictionary<Type, BasePopup> cachedPopups = new Dictionary<Type, BasePopup>();

        /// <summary>
        /// 提示彈窗單例快取
        /// </summary>
        private readonly Dictionary<Type, BasePopup> cachedTipPopups = new Dictionary<Type, BasePopup>();

        /// <summary>
        /// 共用常駐彈窗類型集合（ReleaseScenePopups 時保留，不隨關卡銷毀）
        /// </summary>
        private readonly HashSet<Type> commonPopupTypes = new HashSet<Type>();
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

            popupParent.EveryChild(c=>
            { 
                if(c.gameObject.activeSelf)isOpen = true;
            });

            if (isOpen)
                OnOncePopupOpenCb?.Invoke();
            else 
                OnPopupAllCloseCb?.Invoke();
        }

        /// <summary>
        /// 尋找彈窗是否開啟過（優先使用快取，不重複生成）
        /// </summary>
        public GameObject FindPopupFromPopupParent(Type type, GameObject sparePrefab, bool isCommon = false)
        {
            if (isCommon) commonPopupTypes.Add(type);

            if (cachedPopups.TryGetValue(type, out var cached) && cached != null)
                return cached.gameObject;

            var tarPopup = popupParent != null ? popupParent.Find(type.Name) : null;
            if (tarPopup != null)
            {
                if (tarPopup.TryGetComponent<BasePopup>(out var existing))
                    cachedPopups[type] = existing;
                return tarPopup.gameObject;
            }

            var created = Instantiate(sparePrefab);
            if (created.TryGetComponent<BasePopup>(out var basePopup))
                cachedPopups[type] = basePopup;
            return created;
        }

        /// <summary>
        /// 尋找彈窗是否開啟過（優先使用快取，不重複生成）
        /// </summary>
        public T FindPopupFromPopupParent<T>(GameObject sparePrefab, bool isCommon = false) where T : BasePopup
        {
            var type = typeof(T);
            if (isCommon) commonPopupTypes.Add(type);

            if (cachedPopups.TryGetValue(type, out var cached) && cached != null)
                return (T)cached;

            var tarPopup = popupParent != null ? popupParent.Find(type.Name) : null;
            if (tarPopup != null && tarPopup.TryGetComponent<T>(out var existing))
            {
                cachedPopups[type] = existing;
                return existing;
            }

            var created = Instantiate(sparePrefab).GetComponent<T>();
            if (created != null)
                cachedPopups[type] = created;
            return created;
        }

        /// <summary>
        /// 尋找提示彈窗是否開啟過（預設視為共用提示彈窗）
        /// </summary>
        public T FindPopupFromTipParent<T>(GameObject sparePrefab, bool isCommon = true) where T : BasePopup
        {
            var type = typeof(T);
            if (isCommon) commonPopupTypes.Add(type);

            if (cachedTipPopups.TryGetValue(type, out var cached) && cached != null)
                return (T)cached;

            var tarPopup = tipParent != null ? tipParent.Find(type.Name) : null;
            if (tarPopup != null && tarPopup.TryGetComponent<T>(out var existing))
            {
                cachedTipPopups[type] = existing;
                return existing;
            }

            var created = Instantiate(sparePrefab).GetComponent<T>();
            if (created != null)
                cachedTipPopups[type] = created;
            return created;
        }

        /// <summary>
        /// 確認是否有彈窗並且是否在顯示中
        /// </summary>
        public bool CanFindPopupFromTipParent<T>() where T : BasePopup
        {
            var type = typeof(T);
            if (cachedTipPopups.TryGetValue(type, out var cached) && cached != null)
                return cached.gameObject.activeInHierarchy;

            var tarPopup = tipParent != null ? tipParent.Find(type.Name) : null;
            return tarPopup != null && tarPopup.gameObject.activeInHierarchy;
        }

        /// <summary>
        /// 釋放所有關卡／場景專屬彈窗（保留 ConfirmPopup、ProductConditionInfoPopup、TipPopup 等共用彈窗）。
        /// 離開關卡或卸載場景時呼叫，會同步觸發各彈窗 OnDestroy 釋放其 LocalPool 並歸還共用 UI Cell。
        /// </summary>
        public void ReleaseScenePopups()
        {
            var toRemove = new List<Type>();

            foreach (var kv in cachedPopups)
            {
                if (commonPopupTypes.Contains(kv.Key)) continue;

                toRemove.Add(kv.Key);
                if (kv.Value != null)
                    Destroy(kv.Value.gameObject);
            }

            for (int i = 0; i < toRemove.Count; i++)
                cachedPopups.Remove(toRemove[i]);

            // 額外防呆：清除 popupParent 下任何未登錄快取但非共用的場景彈窗
            if (popupParent != null)
            {
                for (int i = popupParent.childCount - 1; i >= 0; i--)
                {
                    var child = popupParent.GetChild(i);
                    if (child.TryGetComponent<BasePopup>(out var popup) && !commonPopupTypes.Contains(popup.GetType()))
                    {
                        Destroy(child.gameObject);
                    }
                }
            }

            if (PopupParams.Count > 0)
                PopupParams.Clear();

            EventExecute();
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
            cachedPopups.Clear();
            cachedTipPopups.Clear();
            commonPopupTypes.Clear();
            DisposeEvent();
        }

    }
}
