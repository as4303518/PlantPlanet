using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PlantPlanet.Common.TipPopup;


namespace PlantPlanet.Common
{

    /// <summary>
    /// 提示文字彈窗
    /// </summary>
    public class TipPopup : BasePopup<TipPopupData>
    {

        public override async UniTask Init(TipPopupData _data) 
        { 
             await UniTask.Yield();
        }








        public struct TipPopupData 
        {
            /// <summary>
            /// 顯示文字
            /// </summary>
            public string displayText ;
            /// <summary>
            /// 出現方向
            /// </summary>
            public Direction direction ;
            /// <summary>
            /// 持續秒數
            /// </summary>
            public float duration;
        
        }
        /// <summary>
        /// 方向
        /// </summary>
        public enum Direction
        {
            Up, 
            Down, 
            Left, 
            Right,
            Center

        }


    }
}