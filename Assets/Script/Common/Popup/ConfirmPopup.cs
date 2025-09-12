using Common.Support;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PlantPlanet.Common
{

    public class ConfirmPopup : BasePopup
    {
        /// <summary>
        /// 標題文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI titleText;
        /// <summary>
        /// 內容文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI contentText;
        /// <summary>
        /// 確認按鈕
        /// </summary>
        [SerializeField]
        private CustomButton confirmBtn;
        /// <summary>
        /// 取消按鈕
        /// </summary>
        [SerializeField]
        private CustomButton cancelBtn;

        private ConfirmPopupFunc mFunc;

        public async UniTask Init(ConfirmPopupFunc _func)
        { 
            mFunc = _func;
            await UpdateUI();
            SetButtonSetting();
        
        }
        private  async UniTask UpdateUI()
        {
            List<UniTask> list=new List<UniTask>();
            await mFunc.title.eTranslate(str => titleText.text = str);
            await mFunc.content.eTranslate(str => contentText.text = str);
            //content 說明文
            await UniTask.WhenAll(list);
        }

        private void SetButtonSetting() 
        {
            ButtonDispose();
            if (mFunc.confirmCb != null) 
            {
                confirmBtn.gameObject.SetActive(true);
                confirmBtn.onClick.AddListener(()=>mFunc.confirmCb());
            }
            else
            {
                confirmBtn.gameObject.SetActive(false);
            }
            if (mFunc.confirmCb != null)
            {
                cancelBtn.gameObject.SetActive(true);
                cancelBtn.onClick.AddListener(() => mFunc.cancelCb());
            }
            else
            {
                cancelBtn.gameObject.SetActive(false);
            }
            filterBtn.onClick.AddListener(()=>OnClickCloseBtn().Forget());
        }
        protected override void ButtonDispose() 
        {
            confirmBtn.onClick.RemoveAllListeners();
            cancelBtn.onClick.RemoveAllListeners();
            filterBtn.onClick.RemoveAllListeners(); 
        
        }
        protected override void Dispose()
        {
            mFunc.disposeCb?.Invoke();
        }

        public struct ConfirmPopupFunc 
        {
            /// <summary>
            /// 標題名稱
            /// </summary>
            public UICodeName title;
            /// <summary>
            /// 內文
            /// </summary>
            public IllustrateTableName content;

            /// <summary>
            /// 確認回調
            /// </summary>
            public Action confirmCb;
            /// <summary>
            /// 取消回調
            /// </summary>
            public Action cancelCb;
            /// <summary>
            /// 釋放回調
            /// </summary>
            public Action disposeCb;
        
        }


    }
}