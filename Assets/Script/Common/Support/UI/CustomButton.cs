using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Support;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Common.Support
{

    public class CustomButton : Button
    {
        /// <summary>
        /// 可再次點擊的時間
        /// </summary>
        public float againClickTime = 0;
        /// <summary>
        /// 按鈕上的字
        /// </summary>
        [SerializeField]
        protected TextMeshProUGUI btnText = null;
        /// <summary>
        /// 按鈕的圖片
        /// </summary>
        [SerializeField]
        protected Image btnImg = null;

        //後面還有點擊的統一音效設置


        public override void OnPointerClick(PointerEventData eventData)
        {
            if (!IsInteractable())
                return;
            base.OnPointerClick(eventData); 
            // 執行原本的 onClick.Invoke()
             //interactable=false的時候不會觸發OnPointerClick
            if (againClickTime > 0) interactable = false;
            WaitClickTime().Forget();
        }

        private async UniTask WaitClickTime()
        {
            await this.WaitSecond(againClickTime, () => { interactable = true; });

        }
        /// <summary>
        /// 設置按鈕上的文字
        /// </summary>
        public void SetChildBtnText(string str)
        {
            if (btnText == null)
            {
                btnText = GetComponentInChildren<TextMeshProUGUI>();
            }
            //判斷有沒有getcomonment成功
            if (btnText != null) btnText.text = str;
        }

        /// <summary>
        /// 設置按鈕圖片
        /// </summary>
        public void SetBtnImg(Sprite sprite)
        {
            if (btnImg == null)
            {
                btnImg = GetComponent<Image>();
            }
            //判斷有沒有getcomonment成功
            if (btnImg != null&&sprite!=null)
                btnImg.sprite = sprite;
            else
                Debug.LogWarning("沒抓到圖片=>" + sprite);
        }

        /// <summary>
        /// 設置按鈕圖片
        /// </summary>
        public void SetBtnImg(string path)
        {
            if (btnImg == null)
            {
                btnImg = GetComponent<Image>();
            }
            //判斷有沒有getcomonment成功
            if (btnImg != null)
                LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.BtnGroupPath, path), res => btnImg.sprite = res).Forget();
            else
                Debug.LogWarning("沒抓到圖片=>" + path);
        }
        /// <summary>
        /// 透過data設定按鈕
        /// </summary>
        /// <returns></returns>
        public async UniTask SetButtonSettingFormData(ButtonFunctionPackage data,Action cb=null) 
        {
            List<UniTask> list=new List<UniTask>();
            list.Add(data.displayStr.eTranslate(str => SetChildBtnText(str)));
            list.Add(LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.BtnGroupPath, data.btnSprPath), res => btnImg.sprite = res));
            await UniTask.WhenAll(list);
            onClick.AddListener(() => data.OnClickCb());
            cb?.Invoke();
        }
    }
    /// <summary>
    /// 按鈕功能Data
    /// </summary>
    public struct ButtonFunctionPackage
    {
        /// <summary>
        /// 按鈕顯示文字
        /// </summary>
        public UICodeName displayStr;
        /// <summary>
        /// 按鈕背景圖像
        /// </summary>
        public string btnSprPath;
        /// <summary>
        /// 按鈕點擊後的功能
        /// </summary>
        public Action OnClickCb;
    }
}
