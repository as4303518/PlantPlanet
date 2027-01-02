using Common.StaticExpansion;
using Common.Support;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static PlantPlanet.Game.PacCell;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 升級視窗的生產陣列介紹卡
    /// </summary>
    public class LevelUpInfoPacCell : MonoBehaviour
    {
        /// <summary>
        /// 狀態文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI styleText;

        /// <summary>
        /// 顯示數值改變的母物件
        /// </summary>
        [SerializeField]
        private RectTransform PacCellListBackgroundParent;

        /// <summary>
        /// 資訊按鈕
        /// </summary>
        [SerializeField]
        private CustomButton infoBtn;

        #region Tween


        /// <summary>
        /// 文字移動反光
        /// </summary>
        [SerializeField]
        private RectTransform styleReflectiveTween;

        #endregion


        #region data
        /// <summary>
        /// 生產條件改變顯示UI
        /// </summary>
        [SerializeField]
        private GameObject pacCell;

        private ComponentPool<PacCell> pacCellPool;

        private LevelUpInfoPacCellFunc mFunc;

        private ComponentPool<PacCell> GetPacCellPool()
        {
            if (pacCellPool == null || pacCellPool.IsDisposed)
            {
                pacCellPool = ComponentPool<PacCell>.CreateLocal(
                    pacCell,
                    transform,
                    "PacCell",
                    defaultCapacity: 4,
                    maxSize: 16,
                    onReturn: cell => cell.OnDispose());
            }
            return pacCellPool;
        }

        #endregion

        public async UniTask Init(LevelUpInfoPacCellFunc _func)
        {
            mFunc = _func;
            await UpdateUI();
            SetButtonSetting();
        }
        private void SetButtonSetting()
        {
            ButtonDispose();
            if (mFunc.InfoPopupCb != null)
            {
                infoBtn.gameObject.SetActive(true);
                infoBtn.onClick.AddListener(() => mFunc.InfoPopupCb());
            }
            else
            {
                infoBtn.gameObject.SetActive(false);
            }
        }

        private async UniTask UpdateUI()
        {

            List<UniTask> list = new List<UniTask>();

            list.Add(SetTitleStyleText());
            list.Add(CreatePacCell());

            await UniTask.WhenAll(list);
        }
        /// <summary>
        /// 設定主行字的判斷
        /// </summary>
        /// <returns></returns>
        private async UniTask SetTitleStyleText()
        {
            //一個條件可能有多個不同的提升，以下是提升的重點順序
            ProductionStyle style = ProductionStyle.None;

            if (mFunc.mStyleList.Any(v => v.mStyle == ProductionStyle.NewProductionCondition))
                style = ProductionStyle.NewProductionCondition;
            else if (mFunc.mStyleList.Any(v => v.mStyle == ProductionStyle.AddEffecience))
                style = ProductionStyle.AddEffecience;
            else if (mFunc.mStyleList.Any(v => v.mStyle is ProductionStyle.ProductionConsumeReduce or ProductionStyle.ProductionAdd or ProductionStyle.ProductionReduceOfTime))
                style = ProductionStyle.ProductionReduceOfTime;
            else if (mFunc.mStyleList.Any(v => v.mStyle == ProductionStyle.AddField))
                style = ProductionStyle.AddField;
            else
                style = ProductionStyle.Population;

         /*   var priorityList = new[]
{
    new { Check = new Func<ProductionStyle, bool>(v => v == ProductionStyle.NewProductionCondition), Result = ProductionStyle.NewProductionCondition },
    new { Check = new Func<ProductionStyle, bool>(v => v == ProductionStyle.AddEffecience), Result = ProductionStyle.AddEffecience },
    new { Check = new Func<ProductionStyle, bool>(v =>
        v == ProductionStyle.ProductionConsumeReduce ||
        v == ProductionStyle.ProductionAdd ||
        v == ProductionStyle.ProductionReduceOfTime), Result = ProductionStyle.ProductionReduceOfTime },
    new { Check = new Func<ProductionStyle, bool>(v => v == ProductionStyle.AddField), Result = ProductionStyle.AddField },
};

            style = priorityList
                .FirstOrDefault(p => mFunc.mStyleList.Any(x => p.Check(x.mStyle)))
                ?.Result ?? ProductionStyle.Population;*/


            switch (style)
            {
                case ProductionStyle.NewProductionCondition:
                    await UICodeName.NewProductionCondition.eTranslate(
                    str => styleText.text = str.SetColorGradientLabel(ColorGradient.LToDGreenVer));
                    break;
                case ProductionStyle.AddField:
                    await UICodeName.IncreaseField.eTranslate(
                     str => styleText.text = str.SetColorGradientLabel(ColorGradient.LToDGreenVer));
                    break;
                case ProductionStyle.Population:
                    await UICodeName.IncreasePopulation.eTranslate(
                     str => styleText.text = str.SetColorGradientLabel(ColorGradient.LToDGreenVer));
                    break;
                case ProductionStyle.AddEffecience:

                    var effect=mFunc.mStyleList[0];

                    await ((UICodeName)Enum.Parse(typeof(UICodeName), effect.addStyle.ToString()))
                        .eTranslate(str => styleText.text = str);

                    /*        var  valName =effect.typeName switch //增加的值的名稱
                            { 
                              ArchitectureType.ImproveMorale=>UICodeName.ImproveMorale,
                              ArchitectureType.ImproveProduct=>UICodeName.ImproveProduct,
                               ArchitectureType.ImproveSpeed =>UICodeName.ImproveSpeed,
                               _=>UICodeName.Decorate
                            } ;*/

                  // await valName.eTranslate(str => styleText.text += str.SetColorGradientLabel(ColorGradient.LToDPurpleVer));
                    break;
                case ProductionStyle.ProductionAdd:
                case ProductionStyle.ProductionConsumeReduce:
                case ProductionStyle.ProductionReduceOfTime:
                    await UICodeName.ImprovedProductionCondition.eTranslate(
                        str => styleText.text = str.SetColorGradientLabel(ColorGradient.LToDBlueVer));
                    break;

            }
            //新增 改良    提升效果跟人口      
        }

        /// <summary>
        /// 根據條件生成pacCell
        /// </summary>
        /// <returns></returns>
        private async UniTask CreatePacCell()
        {
            var pool = GetPacCellPool();
            pool?.ReturnAllActive();

            List<UniTask> list = new List<UniTask>();
            var activeCells = new List<PacCell>(mFunc.mStyleList.Count);
            for (int i = 0; i < mFunc.mStyleList.Count; i++)
            {
                var cell = pool.Rent(PacCellListBackgroundParent, active: false, resetLocalTransform: true);
                if (cell == null) continue;

                var data = mFunc.mStyleList[i];
                activeCells.Add(cell);
                list.Add(cell.Init(data));
            }
            await UniTask.WhenAll(list);

            for (int i = 0; i < activeCells.Count; i++)
            {
                if (activeCells[i] != null)
                    activeCells[i].gameObject.SetActive(true);
            }

            await UniTask.Yield();
            LayoutRebuilder.ForceRebuildLayoutImmediate(PacCellListBackgroundParent);
            var rect = GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(rect.sizeDelta.x, PacCellListBackgroundParent.sizeDelta.y);

            mFunc.tidyContentRect();
        }


        /// <summary>
        /// 清理
        /// </summary>
        public void OnDispose()
        {
            ButtonDispose();
            pacCellPool?.ReturnAllActive();
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            pacCellPool?.Dispose();
            pacCellPool = null;
        }

        /// <summary>
        /// 清理
        /// </summary>
        public void ButtonDispose()
        {
            infoBtn.onClick.RemoveAllListeners();
        }


        /// <summary>
        /// 資料
        /// </summary>
        public struct LevelUpInfoPacCellFunc
        {
            /// <summary>
            /// cell顯示樣式
            /// </summary>
            public List<PacCellFunc> mStyleList;

            /// <summary>
            /// 資訊彈窗調用
            /// </summary>
            public Action InfoPopupCb;
            /// <summary>
            /// 重新整理cell content 以符合該有的高度
            /// </summary>
            public Action tidyContentRect;

        }
        /// <summary>
        /// 生產能力介紹
        /// </summary>
        public enum ProductionStyle
        {
            None,

            /// <summary>
            /// 人口增加
            /// </summary>
            Population,

            /// <summary>
            /// 增加欄位
            /// </summary>
            AddField,


            /// <summary>
            /// 產出增加
            /// </summary>
            ProductionAdd,
            /// <summary>
            /// 產能消耗減少
            /// </summary>
            ProductionConsumeReduce,
            /// <summary>
            /// 產能時間減少
            /// </summary>
            ProductionReduceOfTime,


            /// <summary>
            /// 新生產條件
            /// </summary>
            NewProductionCondition,


            /// <summary>
            /// 增加效果(是其，搬運，速度)
            /// </summary>
            AddEffecience

        }



    }



}
