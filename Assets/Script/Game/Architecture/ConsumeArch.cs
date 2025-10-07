using Common.Support;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 消耗型建築
    /// </summary>
    public class ConsumeArch : Architecture<ConsumeArch.ConsumeArchData,ConsumeArch.ConsumeArchFunc>
    {

        //進入專屬的建築動畫
        //開啟能力
        //返回空的土地

        public override async UniTask Init(ConsumeArchData data,ConsumeArchFunc _func)
        {
            SetButtonSetting();
            await base.Init(data,_func);
            await EnableArchitectureFunction();
        }
        private void SetButtonSetting()
        {
            archBtn.gameObject.SetActive(false);
        }
         
        #region  

        /// <summary>
        /// 啟用建築功能
        /// </summary>
        private async UniTask EnableArchitectureFunction() 
        {
            switch (Kind)
            {
                case ArchitectureKind.DetectionMachine:
                    break;
                case ArchitectureKind.StarTrackSpaceShip:
                    break;
                case ArchitectureKind.StarTrackBus:
                    break;
                case ArchitectureKind.GrassPlantFarm:
                    break;
                case ArchitectureKind.ShovelTreeFarm:
                    break;
                case ArchitectureKind.TreePlantFarm:
                    await mFunc.Land.SetPieceTerrain(TerrainKind.Forest, MaskObj.MaskObjStyle.Dissolve);
                    break;
            }

            Debug.Log("啟用建築功能");
            DestoryArchitecture();
        }

        #endregion


        /// <summary>
        /// 有個別的動畫
        /// </summary>
        /// <returns></returns>
        public override async UniTask OnBuildArchitectureTween()
        {
            await TweenAnimation();
        }

        /// <summary>
        /// 消耗建築的動畫
        /// 衛星飛射，巴士開走，地形改變等
        /// </summary>
        /// <returns></returns>
        protected virtual async UniTask TweenAnimation() 
        {
            gameObject.SetActive(true);
            Debug.Log("建築特有動畫");
            await UniTask.Yield();
        }

        protected override void Dispose()
        {
            Debug.Log("There is currently no object that needs to be disposed of");
            


        }

        public class ConsumeArchData : ArchitectureData
        {
        }

        public struct ConsumeArchFunc : IArchitectureFunc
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


            public ConsumeArchFunc(PieceLand _land,bool _tweenIn=true)
            {
                pieceLand = _land;
                tweenIn = _tweenIn;
            }

        }


    }

}//------------namespace