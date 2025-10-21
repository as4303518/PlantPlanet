using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using PlantPlanet.Common;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace PlantPlanet.Game
{
    public abstract class ArchProductionPopup<D,T> :BasePopup
    {
        #region UI

        /// <summary>
        /// 標題名稱
        /// </summary>
        [SerializeField]
        protected TextMeshProUGUI titleText;
        /// <summary>
        /// 建築名稱
        /// </summary>
        [SerializeField]
        protected TextMeshProUGUI archNameText;
        /// <summary>
        /// 等級名稱
        /// </summary>
        [SerializeField]
        protected TextMeshProUGUI levelText;

        /// <summary>
        /// 配對人口
        /// 雇傭人口:3/2(5) 最大三人 目前2人 閒餘人口5
        /// </summary>
        [SerializeField]
        protected TextMeshProUGUI dispatchPersonnelText;
        [Header("ToggleGroup")]
        /// <summary>
        /// 開關選擇群組
        /// (是否儲存在本地，材料運回倉庫
        /// </summary>
        [SerializeField]
        protected CustomButton toggleGroupBtn;
        /// <summary>
        /// 選擇群組  (背景關閉)
        /// </summary>
        [SerializeField]
        protected CustomButton toggleGroupFilterBtn;
        /// <summary>
        /// 切換建築狀態的群組 控制 active
        /// </summary>
        [SerializeField]
        protected RectTransform toggleRectGroup;

        /// <summary>
        /// 切換建築狀態的背景圖
        /// </summary>
        [SerializeField]
        protected RectTransform toggleRectBackground;
        [Header("Top")]
        /// <summary>
        /// 保留生產物件文字
        /// 保留生產物件
        /// </summary>
        [SerializeField]
        protected TextMeshProUGUI reserveProductsText;
        /// <summary>
        /// 保留生產物件按鈕
        /// </summary>
        [SerializeField]
        protected CustomButton reserveProductsBtn;

        /// <summary>
        /// 材料運回倉庫
        /// </summary>
        [SerializeField]
        protected TextMeshProUGUI transportedProductsText;
        /// <summary>
        /// 保留生產物件按鈕
        /// </summary>
        [SerializeField]
        protected CustomButton transportedProductsBtn;
        [Header("Bottom")]
        /// <summary>
        /// 升級按鈕
        /// </summary>
        [SerializeField]
        protected ConditionCustomButton levelUpBtn;
        /// <summary>
        /// 摧毀按鈕
        /// </summary>
        [SerializeField]
        protected CustomButton destoryBtn;

        /// <summary>
        /// 方便初始化vec=1用,避免cell閃跳的效果;
        /// </summary>
        [SerializeField]
        protected ScrollRect archPorductionScrollView;

        #endregion

        protected D aData;

        protected T mFunc;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns></returns>
        public virtual async UniTask Init(D _data,T t)
        {
            aData = _data;
            mFunc = t;
            await UpdateUI();
            SetButtonSetting();

        }

        /// <summary>
        /// 開啟建築設定菜單按鈕
        /// </summary>
        /// <returns></returns>
        protected async UniTask SwitchMenuBtn()
        {
            if (toggleRectGroup.gameObject.activeSelf)
            {
                // toggleGroupFilterBtn.gameObject.SetActive(false);
                toggleRectGroup.gameObject.SetActive(false);
            }
            else
            {
                toggleRectGroup.gameObject.SetActive(true);
                await ToggleGroupTweenIn();
            }

        }

        protected async UniTask ToggleGroupTweenIn()
        {
            toggleRectBackground.localScale = new Vector3(0.7f, 0.7f, 0.7f);
            await toggleRectBackground.DOScale(1, 0.3f);
            //toggleGroupFilterBtn.gameObject.SetActive(true);
        }


        /// <summary>
        /// 設定按鈕
        /// </summary>
        protected abstract void SetButtonSetting();
        /// <summary>
        /// 更新UI顯示
        /// </summary>
        /// <returns></returns>
        protected abstract UniTask UpdateUI();

    }//---------class
}//--- namespace
