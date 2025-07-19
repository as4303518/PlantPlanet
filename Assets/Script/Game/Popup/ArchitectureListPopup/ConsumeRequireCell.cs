using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace PlantPlanet.Game
{

    public class ConsumeRequireCell : MonoBehaviour
    {
        /// <summary>
        /// 所需素材圖示
        /// </summary>
        [SerializeField]
        private Image ingredientImage;
        /// <summary>
        /// 計算數量文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI countCalcText;

        private ConsumeRequireCellData aData;

        public void Init(ConsumeRequireCellData _data)
        {
            aData = _data;
            UpdateUI();
        }
        private void UpdateUI()
        {
            ingredientImage.sprite = aData.sprite;
            countCalcText.text = aData.countCalc;
            countCalcText.color = aData.textColor;
            //字體根據完成數量不同而變色
        }


        public struct ConsumeRequireCellData 
        {
            /// <summary>
            /// 素材圖
            /// </summary>
            public Sprite sprite;
            /// <summary>
            /// 數量文字
            /// </summary>
            public string countCalc;
            /// <summary>
            /// 字體顏色
            /// </summary>
            public Color textColor;
        
        }



    }
}
