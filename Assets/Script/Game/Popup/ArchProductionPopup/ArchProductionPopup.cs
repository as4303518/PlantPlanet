using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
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
        /// 關閉按鈕
        /// </summary>
        [SerializeField]
        protected CustomButton closeBtn;
        /// <summary>
        /// 升級按鈕
        /// </summary>
        [SerializeField]
        protected CustomButton LevelUpBtn;
        /// <summary>
        /// 摧毀按鈕
        /// </summary>
        [SerializeField]
        protected CustomButton DestoryBtn;

        /// <summary>
        /// 方便初始化vec=1用,避免cell閃跳的效果;
        /// </summary>
        [SerializeField]
        protected ScrollView archPorductionScrollView;

        /// <summary>
        /// production cell 母物件
        /// </summary>
        [SerializeField]
        protected Transform CellContentParent;

        #endregion

        #region prefab data
        /// <summary>
        /// 切換 保留生產物件
        /// </summary>
        protected bool switchReserveProductsBtn=false;
        /// <summary>
        /// Cell
        /// </summary>
        [SerializeField]
        protected GameObject Productioncell;

        #endregion
        /// <summary>
        /// 普通生產紀錄哪些人在甚麼崗位 ex: {2 4 4 }兩個人在排序4的崗位
        /// 農莊與農場 紀錄正在生產幾號商品 ex: 田地{2 4 4} 假如一個2是小麥，4是番茄，那就是一個小麥跟兩個番茄
        /// </summary>
        protected int[] taskPosArr;


        protected T mFunc;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns></returns>
        public virtual async UniTask Init(T t)
        {
            mFunc = t;
            ClearParent();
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
        /// <summary>
        /// 初始化前的物件整理
        /// </summary>
        protected abstract void  ClearParent();



    }//---------class
}//--- namespace
