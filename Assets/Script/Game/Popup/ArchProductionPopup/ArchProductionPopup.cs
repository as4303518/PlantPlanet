using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace PlantPlanet.Game
{
    public abstract class ArchProductionPopup<T> :BasePopup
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

        /// <summary>
        /// 關閉按鈕
        /// </summary>
        [SerializeField]
        protected CustomButton closeBtn;
        /// <summary>
        /// 升級按鈕
        /// </summary>
        [SerializeField]
        protected CustomButton levelUpBtn;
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


        protected T mFunc;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns></returns>
        public virtual async UniTask Init(T t)
        {
            mFunc = t;
            await UpdateUI();
            SetButtonSetting();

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
