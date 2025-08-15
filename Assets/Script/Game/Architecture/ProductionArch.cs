using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Game
{
    public class ProductionArch : Architecture<ProductionArch.ProductionArchFunc>
    {
        /// <summary>
        /// 當前存貨數量
        /// (留存的資源，合成用，否則材料成功採集或合成的話，一定得放回倉庫，所有生產，
        /// 除了自己生產自己放以外,都必須放回倉庫)
        /// </summary>
        private List<VolumeAndCount> InventoryQuantity;


        public override async UniTask Init(ProductionArchFunc _func)
        {
            await base.Init(_func);
            
        }




        public struct ProductionArchFunc:IArchitectureFunc
        {

            public ArchitectureKind kind { get; }

            public ProductionArchFunc(ArchitectureKind _kind) 
            { 
                 kind = _kind;
            }

        }

    }

}
