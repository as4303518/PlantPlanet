using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Common.Support
{
    public static class PopupExpansion
    {
        /// <summary>
        /// 生成提示視窗
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public static void CreateTipPopup(this GameObject obj,TipPopup.TipPopupFunc func)
        {
            
             PopupManager.Instance.CreateTipPopup(obj.transform, func);
            
        }
        /// <summary>
        /// 等待時間後執行
        /// </summary>
        /// <param name="mono"></param>
        /// <param name="time"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public static async UniTask WaitSecond(this MonoBehaviour mono, float time,Action cb=null)
        {
            await UniTask.WaitForSeconds(time);
            if(mono!=null) cb?.Invoke();
        }

    }
}
