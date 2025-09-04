using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using System.Collections;
using System.Collections.Generic;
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
        /// 消耗文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI consumeText;
        /// <summary>
        /// 生產文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI productionText;
        /// <summary>
        /// 消耗母物件
        /// </summary>
        [SerializeField]
        private Transform consumeParent;
        /// <summary>
        /// 生產母物件
        /// </summary>
        [SerializeField]
        private Transform productionParent;

        #endregion


        #region data prefab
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

            if (data.consumeTime <= 0) 
                clockObj.SetActive(false);
            else
            { 
                clockObj.SetActive(true);
                clockText.text=data.consumeTime.ToString();
            }

            if (data.consumeExchange != null && data.consumeExchange.Count > 0)
            {
                consumeParent.gameObject.SetActive(true);
                consumeText.gameObject.SetActive(true);
                for (int i = 0; i < data.consumeExchange.Count; i++)
                {
                    var ingred = data.consumeExchange[i];
                    var sp = this.Spawn(PoolObjectType.IngredientCellBackground120);
                    sp.transform.SetParentAndInit(consumeParent);
                    list.Add(sp.GetComponent<IngredientCellBackground>().Init(new IngredientCell.IngredientCellFunc()
                    {
                        archType = ArchitectureType.Consume,
                        IngredKind = ingred.kind,
                        count = ingred.count,
                        againClickTime = 1,
                        cbKind = IngredientCell.IngredientCellFunc.IngredientCellCbKind.TipPopup
                    }));
                }
            }
            else
            {
                consumeParent.gameObject.SetActive(false);
                consumeText.gameObject.SetActive(false);
            }

          //  Debug.Log("測試=>"+);

            if (data.productIngredient != null && data.productIngredient.Count > 0)
                for (int i=0;i<data.productIngredient.Count;i++) 
                {
                    var ingred = data.productIngredient[i];
                    var sp = this.Spawn(PoolObjectType.IngredientCellBackground120);
                    sp.transform.SetParentAndInit(productionParent);
                 list.Add(sp.GetComponent<IngredientCellBackground>().Init(new IngredientCell.IngredientCellFunc()
                 {
                  archType= ArchitectureType.Production,
                   IngredKind=ingred.kind,
                   count=ingred .count,
                   againClickTime=1,
                   cbKind= IngredientCell.IngredientCellFunc.IngredientCellCbKind.TipPopup
                 }));

                }

            await UniTask.WhenAll(list);
            consumeParent.SetActiveChildObj(true);
            productionParent.SetActiveChildObj(true);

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
            Debug.Log("是否有執行!");
            productionParent.AllChildsReturnToPool();
            consumeParent.AllChildsReturnToPool();
        }


    }
}//----------namespace
