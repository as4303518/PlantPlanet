using Cysharp.Threading.Tasks;
using PlantPlanet.User;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 倉庫建築
    /// </summary>
    public class StoreArch : Architecture<ArchitectureData, StoreArch.StoreArchFunc>
    {



        protected override void Dispose()
        {
            base.Dispose();
        }

        public struct StoreArchFunc : IArchitectureFunc
        {
            /// <summary>
            /// 對應的土地
            /// </summary>
            private PieceLand pieceLand;
            /// <summary>
            /// 顯示土地
            /// </summary>
            public PieceLand Land { get { return pieceLand; } }

            /// <summary>
            /// 對應的土地
            /// </summary>
            private bool tweenIn;
            /// <summary>
            /// 顯示土地
            /// </summary>
            public bool TweenIn { get { return tweenIn; } }

            public StoreArchFunc(PieceLand _land, bool _tweenIn = true)
            {
                pieceLand = _land;
                tweenIn = _tweenIn;
            }


        }

    }
}
