using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Common
{
    /// <summary>
    /// 生產 某材料 的條件與消耗
    /// 遊戲內與遊戲外的辭典建築物介紹會用到
    /// </summary>
    public class ProductConditionInfoPopup:BasePopup
    {
        #region
        /// <summary>
        /// 是否顯示時調用
        /// </summary>
        [SerializeField]
        private GameObject clockObj;
        /// <summary>
        /// 標題文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI titleText;
        /// <summary>
        /// 時間文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI clockText;
        /// <summary>
        /// 時間文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI byProductionClockText;
        /// <summary>
        /// 生產文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI productionText;
        /// <summary>
        /// 消耗文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI consumeText;
        /// <summary>
        /// 副產品生產文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI byProductionText;

        /// <summary>
        /// 時間文字
        /// </summary>
        [SerializeField]
        private GameObject byProductionGroup;
        /// <summary>
        /// 生產母物件
        /// </summary>
        [SerializeField]
        private Transform productionParent;

        /// <summary>
        /// 消耗母物件
        /// </summary>
        [SerializeField]
        private Transform consumeParent;
        /// <summary>
        /// 副產品生產母物件
        /// </summary>
        [SerializeField]
        private Transform byProductionParent;

        #endregion


        #region data prefab
        /// <summary>
        /// 生成顯示資訊的cell
        /// </summary>
        [SerializeField]
        private GameObject productConditionCellPrefab;

        /// <summary>
        /// 資料
        /// </summary>
        ProductionAndConsumption data = default;
        #endregion


        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="pac"></param>
        /// <returns></returns>
        public async UniTask Init(ProductionAndConsumption pac) 
        {
            data = pac;
            await UpdateUI();
            SetButtonSetting();


        }

        /// <summary>
        /// 更新UI
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateUI()
        {
            List<UniTask> list=new List<UniTask>() {};
            list.Add( UICodeName.ProductConditionPopup.eTranslate(str => titleText.text = str));
            list.Add(UICodeName.Production.eTranslate(str => productionText.text = str));
            list.Add(UICodeName.Consume.eTranslate(str => consumeText.text = str));
            list.Add(UICodeName.ByProduction.eTranslate(str => byProductionText.text = str));
            list.Add(CreateProduction());
            list.Add(CreateConsumeProduction());
            list.Add(CreateByProduction());
          //  Debug.Log("測試=>"+);


            await UniTask.WhenAll(list);
            byProductionParent.SetActiveChildObj(true);
            consumeParent.SetActiveChildObj(true);
            productionParent.SetActiveChildObj(true);

        }

        /// <summary>
        /// 產品生產
        /// </summary>
        /// <returns></returns>
        private async UniTask CreateProduction() 
        {
            if (data.consumeTime <= 0)
                clockObj.SetActive(false);
            else
            {
                clockObj.SetActive(true);
                clockText.text = data.consumeTime.ToString();
            }
            List<UniTask> list = new List<UniTask>() { };
            if (data.productIngredient != null && data.productIngredient.Count > 0)
                for (int i = 0; i < data.productIngredient.Count; i++)
                {
                    var vac = data.productIngredient[i];

                    if (vac.kind.CheckIngredientIsHaveByProduction()) 
                        vac.kind = vac.kind.GetIngredientByProductionInfo().mainIngredient;

                    GameObject sp = null;

                    if (productionParent.childCount > i)
                        sp = productionParent.GetChild(i).gameObject;
                    else
                        sp = Instantiate(productConditionCellPrefab);

                    sp.transform.SetParentAndInit(productionParent);
                    sp.SetActive(true);
                    list.Add(sp.GetComponent<ProductConditionCell>().Init(vac));

                }

            await UniTask.WhenAll(list);
        }
        /// <summary>
        /// 消耗產品 生產
        /// </summary>
        /// <returns></returns>
        private async UniTask CreateConsumeProduction()
        {
            List<UniTask> list = new List<UniTask>() { };
            if (data.consumeExchange != null && data.consumeExchange.Count > 0)
            {
                consumeParent.gameObject.SetActive(true);
                consumeText.gameObject.SetActive(true);
                for (int i = 0; i < data.consumeExchange.Count; i++)
                {
                    var vac = data.consumeExchange[i];

                    GameObject sp = null;
             
                    if (consumeParent.childCount>i)
                        sp= consumeParent.GetChild(i).gameObject;
                    else
                        sp = Instantiate(productConditionCellPrefab);

                    sp.transform.SetParentAndInit(consumeParent);
                    sp.SetActive(true);
                    list.Add(sp.GetComponent<ProductConditionCell>().Init(vac));
                }
            }
            else
            {
                consumeParent.gameObject.SetActive(false);
                consumeText.gameObject.SetActive(false);
            }

            await UniTask.WhenAll(list);
        }
        /// <summary>
        /// 副產品生產
        /// </summary>
        /// <returns></returns>
        private async UniTask CreateByProduction()
        {
            var mainIngredient = data.GetMainProductionProduct();
            List<UniTask> list = new List<UniTask>() { };
            if (mainIngredient.CheckIngredientIsHaveByProduction())
            {
                byProductionGroup.SetActive(true);
                byProductionParent.gameObject.SetActive(true);

                var byPinfoList = mainIngredient.GetIngredientByProductionInfo();
                byProductionClockText.text = byPinfoList.time + "";

                for (int i = 0; i < byPinfoList.kinds.Length; i++)
                {
                    var byData = byPinfoList.kinds[i];

                    GameObject sp = null;

                    if (byProductionParent.childCount > i)
                        sp = byProductionParent.GetChild(i).gameObject;
                    else
                        sp = Instantiate(productConditionCellPrefab);


                    sp.SetActive(true);
                    sp.transform.SetParentAndInit(byProductionParent);

                    list.Add(sp.GetComponent<ProductConditionCell>().Init(new VolumeAndCount() 
                    {
                         kind= byData.kind,
                         count=1
                    }));
                }
            }
            else
            {
                byProductionGroup.SetActive(false);
                byProductionParent.gameObject.SetActive(false);
            }

            await UniTask.WhenAll(list);
        }
        /// <summary>
        /// 設定按鈕設定
        /// </summary>
        private void SetButtonSetting() 
        {
            ButtonDispose();
            filterBtn.onClick.AddListener(()=>OnClickCloseBtn().Forget());
        }

        protected override void ButtonDispose() 
        {
            filterBtn.onClick.RemoveAllListeners();
        }

        protected override void Dispose()
        {

            productionParent.EveryChild<ProductConditionCell>(c => c.Dispose());
            consumeParent.EveryChild<ProductConditionCell>(c => c.Dispose());
            byProductionParent.EveryChild<ProductConditionCell>(c => c.Dispose());

        }


    }
}//----------namespace
