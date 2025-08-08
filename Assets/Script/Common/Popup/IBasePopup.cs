using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Common
{
    public interface IBasePopup
    {
       // public  BasePopupParam  Param { get; set; }

        public  UniTask TweenIn(Action cb);


        public  UniTask TweenOut(Action cb);


    }

    public struct BasePopupParam
    {
        /// <summary>
        /// 彈窗名稱
        /// </summary>
        public PopupName popupName;
        /// <summary>
        /// 彈窗參數
        /// </summary>
        public object param;

        public BasePopupParam(PopupName _popupName,object _param=null)
        {
            popupName = _popupName;
            param = _param;

        }

    }

    public enum PopupName
    {
        #region Game
        /// <summary>
        /// 建築陣列視窗
        /// </summary>
        ArchitectureListPopup


        #endregion
    }




}//--------namespace
