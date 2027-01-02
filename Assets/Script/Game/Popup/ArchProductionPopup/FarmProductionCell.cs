using Common.Support;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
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

        public FarmProductionArchCellData GetData { get { return mFunc.data; } } 

        private FarmPorductionCellfunc mFunc;

        public async UniTask Init(FarmPorductionCellfunc  _func) 
        {
            mFunc = _func;
            await UpdateUI();
            SetButtonSetting();
            _func.data.StartWork();
        }

        private void SetButtonSetting() 
        {

            DisposeButton();
            removeBtn.onClick.AddListener(OnClickRemoveBtn);
            infoBtn.onClick.AddListener(()=>mFunc.infoCb());

            byProductBtn.onClick.AddListener(()=> {
                OnClickByProductionBtn(!mFunc.data.IsProductionByProductBool);
            });

        }

        private async UniTask UpdateUI() 
        {
            ingredientProgress.fillAmount = 0;
            byProductProgress.fillAmount = 0;
            OnClickByProductionBtn(mFunc.data.IsProductionByProductBool);
            var kind = mFunc.data.pac.GetMainProductionProduct();
            byProductBtn.gameObject.SetActive(PlantPlanet.StaticData.StaticDataStageQuery.HasByproducts(kind));
            await kind.GetIngredientSpr(spr => ingredientImg.sprite = spr);

        
        }

        public void Update()
        {
            if (mFunc.data != null && mFunc.data.Productcalc != null)
            {
                ingredientProgress.fillAmount = mFunc.data.Productcalc.GetLoadingPercent();
                //  Debug.Log("進度狀態=>"+ mFunc.data.Productcalc.GetLoadingPercent());

                if (mFunc.data.haveProductionByProductBool)
                    byProductProgress.fillAmount = mFunc.data.byProductCalc.GetLoadingPercent();
            }
        }
        /// <summary>
        /// 設置副產品選項
        /// </summary>
        /// <param name="_switch"></param>
        private void OnClickByProductionBtn(bool _switch)
        {
            var btnImgPath = _switch ? "GreenSquare" : "PinkSquare";
            byProductBtn.SetBtnImg(btnImgPath).Forget();
            mFunc.byProductCb(_switch);
        }
        /// <summary>
        /// 設置副產品選項
        /// </summary>
        /// <param name="_switch"></param>
        private void OnClickRemoveBtn()
        {
            mFunc.removeCb();
            Dispose();
        }
        public void Dispose() 
        {
            DisposeButton();
            mFunc = default;
            gameObject.SetActive(false);
        } 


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
            public FarmProductionArchCellData data;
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
            public Action<bool> byProductCb;

        }



    }



}
