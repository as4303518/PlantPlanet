using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


namespace PlantPlanet.Common
{
    public abstract class BasePopup : MonoBehaviour, IBasePopup
    {
        /// <summary>
        /// 黑色背景
        /// </summary>
        [SerializeField]
        protected CustomButton filterBtn;

        private BasePopupParam param=new BasePopupParam();

        public virtual BasePopupParam Param { get { return param; } }
        //public  BasePopupParam Param { get { return param; } set { param = value; } }

        // public virtual BasePopupParam Param;

       /* /// <summary>
        /// 一開始頁面要呈現的初始化樣子，
        /// 避免位置跑掉 所以此方法是在設置母物件後執行
        /// </summary>
        public virtual void InitDisplay()
        {

        }*/


        public virtual async UniTask TweenIn(Action cb=null)
        {
           // Debug.Log("Not yet TweenIn");
            cb?.Invoke();
            await gameObject.eSetUICanvasGroup(1);
        }
        public virtual async UniTask TweenOut(Action cb=null)
        {
         //   Debug.Log("Not yet TweenOut");
            cb?.Invoke();
            await gameObject.eSetUICanvasGroup(0);
        }
        /// <summary>
        /// 按鈕訂閱釋放
        /// </summary>
        protected virtual void ButtonDispose() 
        {
            Debug.Log("Not btn subject release");

        }
        /// <summary>
        /// 按鈕訂閱釋放
        /// </summary>
        protected virtual void Dispose()
        {
            Debug.Log("Not btn subject release");

        }
        /// <summary>
        /// 按鈕訂閱釋放
        /// </summary>
        public virtual async UniTask OnClickCloseBtn()
        {
            Dispose();
            await PopupManager.Instance.ClosePopup(this);

        }

    }
}

