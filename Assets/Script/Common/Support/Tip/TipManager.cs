using Common.Support;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Common
{
    /// <summary>
    /// 提示視窗管理員
    /// 分為排隊提示與取代提示
    /// </summary>
    public class TipManager : SingletonMonoBehaviour<TipManager>
    {
        /// <summary>
        /// 提示視窗prefab
        /// </summary>
        [SerializeField]
        private GameObject tipPopupPrefab;
        /// <summary>
        /// 彈窗陣列
        /// </summary>
        private Queue<string> tipQueue = new Queue<string>();


        protected override void Init() 
        {
            base.Init();
            tipQueue?.Clear();
            tipQueue = new Queue<string>();
        
        }

        /// <summary>
        /// 將提示按上排程
        /// </summary>
        /// <param name="str"></param>
        public void Release(string str)
        {
            CreateTipTween(str).Forget();
        }
        /// <summary>
        /// 將提示按上排程
        /// </summary>
        /// <param name="str"></param>
        public void Release(UICodeName code)
        {
            //tipQueue.Enqueue(str);
            //CheckTipListRelease();
            code.eTranslate(str => CreateTipTween(str).Forget()).Forget();
        }
        /// <summary>
        /// 檢查是否還有
        /// </summary>
        private void CheckTipListRelease() 
        {
            if (tipQueue.Count <= 0 || PopupManager.Instance.CanFindPopupFromTipParent<TipPopup>()) return;
                var tip = tipQueue.Dequeue();
                CreateTipTween(tip).Forget();


        }

        /// <summary>
        /// 顯示提示
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private async UniTask CreateTipTween(string str)
        {
            var sp = PopupManager.Instance.FindPopupFromTipParent<TipPopup>(tipPopupPrefab);
            
           await PopupManager.Instance.OpenPopup(sp,
             async()=>
             {
                 await sp.GetComponent<TipPopup>().Init(new TipPopup.TipPopupFunc()
                 {
                     displayStr = str,
                     ease = DG.Tweening.Ease.Linear,
                     duration = 1.3f,
                 });
             },true);
            CheckTipListRelease();
        }
    }
}
