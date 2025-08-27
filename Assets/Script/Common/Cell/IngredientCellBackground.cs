using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;



namespace PlantPlanet.Game
{
    /// <summary>
    /// 道具(有背景)
    /// </summary>
    public class IngredientCellBackground : IngredientCell
    {


        /// <summary>
        /// 藍色 加的顏色
        /// </summary>
        private readonly static Color BackgorundBlueColor = new Color(0, 0.7f, 1, 1);

        /// <summary>
        /// 紅色 減的顏色
        /// </summary>
        private readonly static Color BackgorundRedColor = new Color(1, 0, 0.3f, 1);

        /// <summary>
        /// 背景圖像
        /// </summary>
        [SerializeField]
        private Image backgroundImg = null;

        protected override async UniTask UpdateUI()
        {
            await base.UpdateUI();
            if (mFunc.IngredKind == IngredientKind.None)
            {
                backgroundImg?.gameObject.SetActive(false);
            }
            else
            {
                backgroundImg?.gameObject.SetActive(true);

                if (backgroundImg != null)
                    if (mFunc.archType == ArchitectureType.Consume)
                        backgroundImg.color = BackgorundRedColor;
                    else
                        backgroundImg.color = BackgorundBlueColor;
            }
        }






    }
}
