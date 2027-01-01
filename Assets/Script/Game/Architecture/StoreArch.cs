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

        public class StoreArchData :InventoryArchitectureData
        {
            public override Inventory Inventory { get { return MUser.mUserData; } }

            /// <summary>
            /// 繼承指定倉庫
            /// </summary>
            public override Dictionary<IngredientKind, int> InventoryQuantity => MUser.mUserData.InventoryQuantity;


          /*  public override void PutIngredientToInventory(IngredientKind kind, int count)
            {
                MUser.mUserData.SaveIngredientToInventory(kind,count);
            }*/


        }




    }
}
