using Cysharp.Threading.Tasks;
using PlantPlanet.User;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PlantPlanet.Game
{
    public class ArchitectureInfoCell : MonoBehaviour
    {
        /// <summary>
        /// 內容文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI contentText;

        private ArchitectureInfoCellFunc mFunc;

        public void  Init(ArchitectureInfoCellFunc _func,bool isAbbreviation = false) 
        {
            mFunc = _func;
            SetDisplayText(isAbbreviation);
        }


        /// <summary>
        /// 設置顯示縮寫或者完整
        /// </summary>
        /// <param name="isAbbreviation"></param>
        public void SetDisplayText(bool isAbbreviation=false) 
        {
            var str = isAbbreviation ? mFunc.abbreviation : mFunc.content;
            contentText.text = str;
        }

        public void Dispose() 
        {
            contentText.text = "";
        
        }


        public struct ArchitectureInfoCellFunc 
        {
            /// <summary>
            /// 完整顯示
            /// </summary>
            public string content;
            /// <summary>
            /// 簡寫
            /// </summary>
            public string abbreviation;
        
        }



    }
}
