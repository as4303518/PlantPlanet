using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.StaticData;
using UnityEngine;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 消耗型建築（地形改造、星軌運輸等：依新版靜態資料表 becomeTerrain 自動執行地形轉換）
    /// </summary>
    public class ConsumeArch : Architecture<ConsumeArchData, ConsumeArch.ConsumeArchFunc>
    {
        public override async UniTask Init(ConsumeArchData data, ConsumeArchFunc _func)
        {
            SetButtonSetting();
            await base.Init(data, _func);
            await EnableArchitectureFunction();
        }

        private void SetButtonSetting()
        {
            archBtn.gameObject.SetActive(false);
        }

        /// <summary>
        /// 啟用消耗型建築功能（地形改造自動讀取 StageBuilding.becomeTerrain）
        /// </summary>
        private async UniTask EnableArchitectureFunction()
        {
            if (StaticDataStageQuery.TryGetBecomeTerrain(Kind, out var targetTerrain))
            {
                await mFunc.Land.SetPieceTerrain(targetTerrain, MaskObj.MaskObjStyle.Dissolve);
            }
            else
            {
                switch (Kind)
                {
                    case StaticDataStageBuildingIds.DetectionMachine:
                    case StaticDataStageBuildingIds.StarTrackSpaceShip:
                    case StaticDataStageBuildingIds.StarTrackBus:
                        break;
                }
            }

            Debug.Log("啟用建築功能=>" + Kind);
            DestoryArchitecture();
        }

        public override async UniTask OnBuildArchitectureTween()
        {
            await TweenAnimation();
        }

        protected virtual async UniTask TweenAnimation()
        {
            gameObject.SetActive(true);
            Debug.Log("建築特有動畫");
            await UniTask.Yield();
        }

        protected override void Dispose()
        {
            base.Dispose();
        }

        public struct ConsumeArchFunc : IArchitectureFunc
        {
            private PieceLand pieceLand;
            public PieceLand Land => pieceLand;

            private bool tweenIn;
            public bool TweenIn => tweenIn;

            public ConsumeArchFunc(PieceLand _land, bool _tweenIn = true)
            {
                pieceLand = _land;
                tweenIn = _tweenIn;
            }
        }
    }
}
