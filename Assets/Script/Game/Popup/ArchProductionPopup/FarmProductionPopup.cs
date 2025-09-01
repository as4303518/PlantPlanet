using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static PlantPlanet.Game.FarmProductionPopup;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 農場建築
    /// (偏生產特殊)
    /// </summary>
    public class FarmProductionPopup : ArchProductionPopup<FarmProductionPopupFunc>
    {
        /// <summary>
        /// 保留生產物件按鈕
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI byProductsText;
        /// <summary>
        /// 保留生產物件按鈕
        /// </summary>
        [SerializeField]
        private CustomButton byProductsBtn;



        public override async UniTask Init(FarmProductionPopupFunc _func)
        {
            await base.Init(_func);



        }
        protected override void SetButtonSetting()
        {




        }
        protected override void OnClickCloseBtn()
        {




        }


        protected override async UniTask UpdateUI()
        {
            await UniTask.Yield();
        }

        /// <summary>
        /// data
        /// </summary>
        public struct FarmProductionPopupFunc
        {






        }

    }
}//-----namespace
