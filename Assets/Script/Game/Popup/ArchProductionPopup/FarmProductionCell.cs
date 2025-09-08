using Cysharp.Threading.Tasks;
using PlantPlanet.Expansion;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Game
{

    /// <summary>
    /// 農場功能的cell
    /// </summary>
    public class FarmProductionCell : MonoBehaviour
    {
        /// <summary>
        /// 材料主視圖
        /// </summary>
        [SerializeField]
        private Image ingredientImg;

        /// <summary>
        /// 移除生產按鈕
        /// </summary>
        [SerializeField]
        private CustomButton removeBtn;
        /// <summary>
        /// 生產與消耗資訊按鈕
        /// </summary>
        [SerializeField]
        private CustomButton infoBtn;
        /// <summary>
        /// 副產品按鈕
        /// </summary>
        [SerializeField]
        private CustomButton byProductBtn;
        /// <summary>
        /// 主材料進度
        /// </summary>
        [SerializeField]
        private Image ingredientProgress;

        /// <summary>
        /// 副產品進度
        /// </summary>
        [SerializeField]
        private Image byProductProgress;

        private FarmPorductionCellfunc mFunc;

        public async UniTask Init(FarmPorductionCellfunc  _func) 
        { 
            mFunc = _func;
            await UpdateUI();
            SetButtonSetting();
        }

        private void SetButtonSetting() 
        {
            DisposeButton();
            removeBtn.onClick.AddListener(()=>mFunc.removeCb());
            infoBtn.onClick.AddListener(()=>mFunc.infoCb());
            byProductBtn.onClick.AddListener(()=>mFunc.byProductCb());

        }

        private async UniTask UpdateUI() 
        {
            var kind = mFunc.data.pac.GetMainProductionProduct();
            byProductBtn.gameObject.SetActive(kind.CheckIngredientIsHaveByProduction());
            await kind.GetIngredientSpr(spr => ingredientImg.sprite = spr);

        
        }

        public void Update()
        {
            ingredientProgress.fillAmount = mFunc.data.Productcalc.GetLoadingPercent();
            byProductProgress.fillAmount=mFunc.data.byProductCalc.GetLoadingPercent();
        }


        //private 


        private void DisposeButton() 
        { 
            removeBtn.onClick.RemoveAllListeners();
            infoBtn.onClick.RemoveAllListeners();
            byProductBtn.onClick.RemoveAllListeners();
        }



        public struct FarmPorductionCellfunc 
        {
            /// <summary>
            /// 產品生產數據與狀態
            /// </summary>
            public FarmProductionArch.FarmProductionArchData data;
            /// <summary>
            /// 資訊回調
            /// </summary>
            public Action infoCb;
            /// <summary>
            ///  移除生產按鈕
            /// </summary>
            public Action removeCb;
            /// <summary>
            ///  生產副產品開關按鈕
            /// </summary>
            public Action byProductCb;

        }



    }



}
