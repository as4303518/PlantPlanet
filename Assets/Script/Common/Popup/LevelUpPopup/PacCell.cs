using Common.StaticExpansion;
using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using PlantPlanet.Expansion;
using PlantPlanet.Support;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static PlantPlanet.Game.ExtraAddition;


namespace PlantPlanet.Game
{

    /// <summary>
    /// 顯示數值改變的UI
    /// </summary>
    public class PacCell : MonoBehaviour
    {
        /// <summary>
        /// 狀態文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI contentText;
        /// <summary>
        /// 材料或能力主顯示icon物件
        /// </summary>
        [SerializeField]
        private Transform ingredientIconParent;

        /// <summary>
        /// 當前值
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI curValueText;

        /// <summary>
        /// 最終值
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI finalValueText;
        /// <summary>
        /// 材料陣列母物件
        /// </summary>
        [SerializeField]
        private ScrollRect ingredientsScrollRect;
        /// <summary>
        /// 材料陣列母物件
        /// </summary>
        [SerializeField]
        private Transform ingredientsContent;

        /// <summary>
        /// 箭頭物件群組
        /// 在非改變數值而是新增時需要關閉
        /// </summary>
        [SerializeField]
        private Transform arrowUIGroup;


        #region Tween

        private PacCellFunc mFunc;

        /// <summary>
        /// 箭頭光暈Tween
        /// </summary>
        [SerializeField]
        private RectTransform arrowHaloTween;

        #endregion


        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="_func"></param>
        /// <returns></returns>
        public async UniTask Init(PacCellFunc _func) 
        { 
            mFunc = _func;
            await UpdateUI();
        
        
        }
        /// <summary>
        /// 加載UI
        /// 
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateUI()
        {
            List<UniTask> list = new List<UniTask>();
            Dictionary<byte,string> strNum = new Dictionary<byte,string>();

            Sprite tarSprite=null;
            StringBuilder content = new StringBuilder();
            bool displayCountChange = true;
            bool displayReduction = false;

            switch (mFunc.mStyle) 
            {
                case LevelUpInfoPacCell.ProductionStyle.NewProductionCondition:
                    arrowUIGroup.gameObject.SetActive(false);
                    displayCountChange = false;
                    list.Add( CreateIngredientCell());
                    list.Add(UICodeName.Production.eTranslate(str => content.Append(str)));
                    list.Add( UICodeName.Condition.eTranslate(str => content.Append(str)));
                    break;
                case LevelUpInfoPacCell.ProductionStyle.Population:
                    list.Add(LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.ArchitectureTypeIconPath, "AddPopulation"),res=>tarSprite=res));
                    list.Add(UICodeName.Increase.eTranslate(str => strNum.Add(0,str.SetColorGradientLabel(ColorGradient.LToDGreenVer))));
                    list.Add(UICodeName.Population.eTranslate(str => strNum.Add(1, str)));
                    list.Add(UICodeName.Field.eTranslate(str => strNum.Add(2, str.SetColorGradientLabel( ColorGradient.LToDBlueVer))));
                    break;
                case LevelUpInfoPacCell.ProductionStyle.AddField:
                    list.Add(LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.ArchitectureTypeIconPath, "AddPopulation"), res => tarSprite = res));
                    list.Add(UICodeName.Increase.eTranslate(str => strNum.Add(0, str.SetColorGradientLabel(ColorGradient.LToDGreenVer))));
                    list.Add(UICodeName.Farm.eTranslate(str => strNum.Add(1, str)));
                    list.Add(UICodeName.Field.eTranslate(str => strNum.Add(2, str.SetColorGradientLabel(ColorGradient.LToDBlueVer))));
                    break;
                case LevelUpInfoPacCell.ProductionStyle.ProductionAdd:
                    list.Add(mFunc.kind.GetIngredientSpr(spr => tarSprite = spr));
                    list.Add(UICodeName.Improved.eTranslate(str => strNum.Add(0, str.SetColorGradientLabel(ColorGradient.LToDGreenVer))));
                    list.Add(mFunc.kind.eTranslate(str => strNum.Add(1, str.SetColorGradientLabel(ColorGradient.YellowToOrangeVer))));
                    list.Add(UICodeName.Production.eTranslate(str => strNum.Add(2, str)));
                    break;
                case LevelUpInfoPacCell.ProductionStyle.ProductionConsumeReduce:
                    list.Add(mFunc.kind.GetIngredientSpr(spr => tarSprite = spr));
                    list.Add(UICodeName.Reduce.eTranslate(str => strNum.Add(0, str.SetColorGradientLabel(ColorGradient.LToDRedVer))));
                    list.Add(mFunc.kind.eTranslate(str => strNum.Add(1, str.SetColorGradientLabel(ColorGradient.YellowToOrangeVer))));
                    list.Add(UICodeName.Consume.eTranslate(str => strNum.Add(2, str)));
                    break;
                case LevelUpInfoPacCell.ProductionStyle.ProductionReduceOfTime:
                    list.Add(mFunc.kind.GetIngredientSpr(spr => tarSprite = spr));
                    list.Add(UICodeName.Reduce.eTranslate(str => strNum.Add(0, str.SetColorGradientLabel(ColorGradient.LToDRedVer))));
                    list.Add(mFunc.kind.eTranslate(str => strNum.Add(1, str.SetColorGradientLabel(ColorGradient.YellowToOrangeVer))));
                    list.Add(UICodeName.Production.eTranslate(str => strNum.Add(2, str)));
                    list.Add(UICodeName.Time.eTranslate(str => strNum.Add(3, str)));
                    displayReduction = true;
                    break;
                case LevelUpInfoPacCell.ProductionStyle.AddEffecience:
                    list.Add(mFunc.typeName.eTranslate(str => content.Append(str.SetColorGradientLabel(ColorGradient.LToDPurpleVer))));
                    break;
            }

            await UniTask.WhenAll(list);

            if (strNum.Count > 0)
            {
                for (byte i = 0; i < strNum.Count; i++)
                {
                    var tarStr = strNum[i];
                    content.Append(tarStr);
                }
            }

            contentText.text = content.ToString();

            if (displayCountChange)
            {
                arrowUIGroup.gameObject.SetActive(true);
                ArrowHaloTween();
                if (displayReduction) 
                {
                    curValueText.text = mFunc.curCount + "(" + mFunc.curCount / MainGameManager.Instance.aData.product + ")";

                    if (mFunc.curCount > mFunc.newCount)
                        finalValueText.text = (mFunc.newCount + "(" + mFunc.newCount / MainGameManager.Instance.aData.product + ")").ToString().SetColorGradientLabel(ColorGradient.LToDRedVer);
                    else
                        finalValueText.text = (mFunc.newCount + "(" + mFunc.newCount / MainGameManager.Instance.aData.product + ")").ToString().SetColorGradientLabel(ColorGradient.LToDGreenVer);

                }
                else
                {
                    curValueText.text = mFunc.curCount + "";
                    if (mFunc.curCount > mFunc.newCount)
                        finalValueText.text = mFunc.newCount.ToString().SetColorGradientLabel(ColorGradient.LToDRedVer);
                    else
                        finalValueText.text = mFunc.newCount.ToString().SetColorGradientLabel(ColorGradient.LToDGreenVer);
                }
            }

            if (tarSprite != null)
            {
                DisplayIngredient(tarSprite);
            }
            else
            {
                ingredientIconParent.gameObject.SetActive(false);
            }

        }

        /// <summary>
        /// 生成材料cell
        /// </summary>
        /// <returns></returns>
        private async UniTask CreateIngredientCell() 
        {
            if (mFunc.newPac == null || CommonUIPool.Instance == null) return;
            ingredientsContent.AllChildsReturnToPool();
            List<UniTask> list = new List<UniTask>();
            for (int i = 0; i < mFunc.newPac.productIngredient.Count; i++)
            {
                var proData = mFunc.newPac.productIngredient[i];
                var cell = CommonUIPool.Instance.RentIngredientBg60(ingredientsContent, active: false);
                if (cell == null) continue;
                list.Add(cell.Init(new IngredientCell.IngredientCellFunc()
                {
                    IngredKind = proData.kind,
                    count = proData.count,
                    archType = ArchitectureType.Production,
                }));

            }

            if (mFunc.newPac.consumeExchange != null)
            for (int i = 0; i < mFunc.newPac.consumeExchange.Count; i++)
            {
                var conData = mFunc.newPac.consumeExchange[i];
                var cell = CommonUIPool.Instance.RentIngredientBg60(ingredientsContent, active: false);
                if (cell == null) continue;
                list.Add(cell.Init(new IngredientCell.IngredientCellFunc()
                {
                    IngredKind = conData.kind,
                    count = conData.count,
                    archType = ArchitectureType.Consume
                }));
            }

            ingredientsScrollRect.verticalNormalizedPosition = 1;
            await UniTask.WhenAll(list);
            ingredientsContent.SetActiveChildObj(true);
        }

        private void DisplayIngredient(Sprite spr)
        {
            if (CommonUIPool.Instance == null) return;
            ingredientIconParent.AllChildsReturnToPool();
            ingredientIconParent.gameObject.SetActive(true);
            var cell = CommonUIPool.Instance.RentIngredientBg120(ingredientIconParent, active: true);
            if (cell == null) return;
            cell.Init(
                new IngredientCell.IngredientCellFunc() 
            { 
             IngredKind= IngredientKind.None,
             specifyDisplayImg=spr
            }).Forget();

        }
        /// <summary>
        /// 箭頭光暈動畫token
        /// </summary>
        private CancellationTokenSource arrowAniToken = null;
        /// <summary>
        /// 箭頭光暈動畫
        /// </summary>
        private void ArrowHaloTween() 
        {
            arrowAniToken?.Cancel();
            arrowAniToken = new CancellationTokenSource();
            arrowHaloTween.anchoredPosition = new Vector2(-250, arrowHaloTween.anchoredPosition.y);
            arrowHaloTween.DOAnchorPosX(250, 0.4f).SetLoops(-1, LoopType.Restart)
            .WithCancellation(arrowAniToken.Token).Forget();
        }
        /// <summary>
        /// 釋放物件
        /// </summary>
        public void OnDispose() 
        {
            if (arrowAniToken != null)
            {
                arrowAniToken.Cancel();
                arrowAniToken.Dispose();
                arrowAniToken = null;
            }
            if (arrowHaloTween != null)
                arrowHaloTween.DOKill();
            ingredientsContent.AllChildsReturnToPool();
            ingredientIconParent.AllChildsReturnToPool();
        }

        private void OnDestroy()
        {
            OnDispose();
        }

        public struct PacCellFunc
        {
            /// <summary>
            /// 顯示的狀態
            /// </summary>
            public LevelUpInfoPacCell.ProductionStyle mStyle;
            /// <summary>
            /// 新的消耗與生產條件
            /// </summary>
            public ProductionAndConsumption newPac;

            /// <summary>
            /// 物品種類
            /// </summary>
            public IngredientKind kind;

            /// <summary>
            /// 建築類型名稱
            /// 特別給提升類型的建築用的參數
            /// </summary>
            public ArchitectureType typeName;

            /// <summary>
            /// 加成類型
            /// </summary>
            public additionStyle addStyle;

            /// <summary>
            /// 原本數量(人口，農田，效率)
            /// </summary>
            public float curCount;
            /// <summary>
            /// 現在數量(人口，農田，效率)
            /// </summary>
            public float newCount;

        }




    }//----class



}//------------namespace
