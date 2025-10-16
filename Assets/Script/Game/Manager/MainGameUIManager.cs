using Common.Support;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using PlantPlanet.Common;
using PlantPlanet.User;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PlantPlanet.Game
{
    public class MainGameUIManager : MonoBehaviour
    {
        /// <summary>
        /// 旋轉星球的UI
        /// </summary>
        public RotateObjFromUI rotatePlanetUI = null;
        /// <summary>
        /// 放大縮小UI
        /// </summary>
        private Zoom zoom = null;
        [SerializeField]
        private Transform popupParent;

        [Header("PopupPrefab")]
        #region 彈窗Popup
        /// <summary>
        /// 建築陣列彈窗
        /// </summary>
        [SerializeField]
        private GameObject architectureListPopupPrefab = null;

        /// <summary>
        /// 生產功能建築彈窗
        /// </summary>
        [SerializeField]
        private GameObject archProductionPopupPrefab = null;
        /// <summary>
        /// 農場生產功能建築彈窗
        /// </summary>
        [SerializeField]
        private GameObject farmProductionPopupPrefab = null;
        /// <summary>
        /// 生產資訊彈窗
        /// </summary>
        [SerializeField]
        private GameObject productConditionInfoPopupPrefab = null;
        /// <summary>
        /// 建築資訊彈窗
        /// </summary>
        [SerializeField]
        private GameObject architectureInfoPopupPrefab = null;
        /// <summary>
        /// 升級建築彈窗
        /// </summary>
        [SerializeField]
        private GameObject levelUpPopupPrefab = null;

        /// <summary>
        /// 進用互動式UI
        /// (ex: 放大縮小， 旋轉視角)
        /// </summary>
        public bool CanMove
        {
            set
            {
                rotatePlanetUI.canMove = value;
                zoom.canMove = value;
            }
        }

        #endregion

        public void Init()
        {
            rotatePlanetUI = GetComponent<RotateObjFromUI>();
            zoom = GetComponent<Zoom>();
            EventSubscription();
            //zoom.Init();
        }

        #region Popup

        /// <summary>
        /// 開啟建築列表彈窗
        /// </summary>
        public async UniTask OpenArchitectureListPopup(PieceLand _land)
        {
            var spPopup = PopupManager.Instance.FindPopupFromPopupParent<ArchitectureListPopup>(architectureListPopupPrefab);

            await PopupManager.Instance.OpenPopup(
                spPopup,
                async () =>
            {
                await spPopup.Init(
               new ArchitectureListPopupFunc()
               {
                   unlockArchitectureList = MUser.mUserData.researchRoomUnlockArchitectureKind.ToArray(),
                   appearArchitectureList = MainGameManager.Instance.Param.canBuildingArchitecture.ToArray(),
                   gameMode = MUser.curMode,
                   land = _land,
               });
            }
            );
        }

        #region OpenArchitectureFuncPopup 建築功能相關彈窗

        /// <summary>
        /// 根據建築開啟對應的彈窗
        /// </summary>
        /// <param name="arch"></param>
        /// <returns></returns>
        public async UniTask OpenCorrespondArchitecturePopup(Architecture arch)
        {
            switch (arch.Kind.GetArchitectureType())
            {
                case ArchitectureType.Production:
                case ArchitectureType.Fabrication:
                    if (!ArchitectureFixedData.SpecialProductionArchitecture.Contains(arch.Kind))
                    {
                        await OpenArchProductionPopup(arch.GetComponent<ProductionArch>());
                    }
                    else
                    {
                        await OpenFarmProductionPopup(arch.GetComponent<FarmProductionArch>());
                    }
                    break;
                case ArchitectureType.Consume:
                    Debug.Log("無法點擊");
                    break;
                case ArchitectureType.ImproveProduct:
                case ArchitectureType.ImproveSpeed:
                case ArchitectureType.ImproveMorale:
                    Debug.Log("說明功能");
                    break;
                case ArchitectureType.Sale:

                    break;
                case ArchitectureType.Store:
                    Debug.Log("等worker完成才做");
                    break;
                case ArchitectureType.Decorate:

                    break;
                default:

                    break;

            }
        }

        /// <summary>
        /// 開啟生產與製造功能建築彈窗
        /// </summary>
        public async UniTask OpenArchProductionPopup(ProductionArch arch)
        {
            //檢查是否不是特殊建築

            var spPopup = PopupManager.Instance.FindPopupFromPopupParent<ArchitectureProductionPopup>(archProductionPopupPrefab);
            ProductionArch.ProductionArchData data = arch.aData;

            await PopupManager.Instance.OpenPopup(spPopup,
                async () =>
                {
                    await spPopup.Init(
            new ArchitectureProductionPopup.ArchitectureProductionPopupFunc()
            {
                kind = arch.Kind,
                level = arch.Level,
                reserveProductBool = data.saveIngredientBool,
                transportedProductBool = data.transportedIngredientBool,
                workerDataList = data.workerDataList,
                SetWorkerToJobPositions = pac => MainGameManager.Instance.workerManager.SetWorkerToWorker(arch.aData.LandData, pac),
                SetWorkerToIdle = worker => worker.SetIdleToWorker(),
                openInfoPopup = PopupManager.Instance.OpenConsumeInfoPopup,
                destoryArchitecturePopup = arch.OnClickDestoryArchitecture,
                openLevelUpPopup = () => OpenLevelPopup(arch),
                reserveProductCb = arch.SetSaveIngredient,
                transportedProductCb = arch.SetTransportedIngredient

            });
                });
        }
        /// <summary>
        /// 開啟農場生產相關彈窗
        /// </summary>
        public async UniTask OpenFarmProductionPopup(FarmProductionArch arch)
        {
            //檢查是否不是特殊建築
            var spPopup = PopupManager.Instance.FindPopupFromPopupParent<FarmProductionPopup>(farmProductionPopupPrefab);
            await PopupManager.Instance.OpenPopup(spPopup,
                async () =>
                {
                    await spPopup.Init(
                    new FarmProductionPopup.FarmProductionPopupFunc()
                    {
                        kind = arch.Kind,
                        level = arch.Level,
                        reserveProductBool = arch.aData.saveIngredientBool,
                        transportedProductBool = arch.aData.transportedIngredientBool,
                        dataList = arch.farmProductionArchDatas,
                        workerList = arch.aData.workerDataList,
                        SetWorkerToJobPositions = state => MainGameManager.Instance.workerManager.SetWorkerToWork(arch.aData.LandData, state),
                        SetWorkerToIdle = worker => worker.SetIdleToWorker(),
                        openInfoPopup = PopupManager.Instance.OpenConsumeInfoPopup,
                        destoryArchitecturePopup = arch.OnClickDestoryArchitecture,
                        openLevelUpPopup = () => OpenLevelPopup(arch),
                        reserveProductCb = arch.SetSaveIngredient,
                        transportedProductCb = arch.SetTransportedIngredient,
                        removeFarmDataCb = arch.RemoveFarmProductionData
                    }); });

        }
        /// <summary>
        /// 開啟建築資訊彈窗
        /// </summary>
        /// <param name="_land"></param>
        /// <param name="arch"></param>
        /// <returns></returns>
        public async UniTask OpenArchInfoPopup(PieceLand _land,Architecture arch)
        {
            var spPopup = PopupManager.Instance.FindPopupFromPopupParent<ArchitectureInfoPopup>(architectureInfoPopupPrefab);
            ArchitectureInfoPopup.ArchitectureInfoPopupFunc data = new ArchitectureInfoPopup.ArchitectureInfoPopupFunc() 
            {
                 landData = _land.aData,
                  arch = arch,
            };

            var workerManager = MainGameManager.Instance.workerManager;


            if (arch.Kind == ArchitectureKind.BuildingConstruction) 
            {
                BuildingUnderConstruction build = (BuildingUnderConstruction)arch;
                data.calc = build.calcTime;
                data.workerCount = () => build.workerDataList.Count;
                data.buildMaxPopulation = build.maxPopulationCount;
                data.addBuildWorkerCb = () => build.AddWorker(_land.aData);
                data.reduceBuildWorkerCb = build.DisChargeWorker;
                data.landData=_land.aData;

            }
            else
            {
                switch (arch.Kind.GetArchitectureType())
                {
                    case ArchitectureType.ImproveMorale:
                    case ArchitectureType.ImproveSpeed:
                    case ArchitectureType.ImproveProduct:
                        ImproveArch improveArch = (ImproveArch)arch;
                        data.levelUpCb = () => OpenLevelPopup(improveArch);
                        data.destoryCb = () =>improveArch.OnClickDestoryArchitecture();
                        break;
                        case ArchitectureType.Production:
                        case ArchitectureType.Fabrication:
                            ProductionArch productionArch = (ProductionArch)arch;
                            data.levelUpCb = () => OpenLevelPopup(productionArch);
                            data.destoryCb = productionArch.OnClickDestoryArchitecture;
                            break;
                    default:
                        Debug.Log("未加入實作的類別=>" + arch.Kind);
                        break;
                }
            }

            await PopupManager.Instance.OpenPopup(spPopup,
             async () =>
                {
                    await spPopup.Init(data);
                });


           }
    


        /// <summary>
        /// 開啟建築等級升級彈窗
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public async UniTask OpenLevelPopup<D,T>(Architecture<D,T> arch) where D : ArchitectureData where T : IArchitectureFunc
        {

            if (arch.Kind.MaxLevel()<= arch.Level)
            {
                Debug.Log("已經是最大等級");
                return;
            }

           var spPopup = PopupManager.Instance.FindPopupFromPopupParent<LevelUpPopup>(levelUpPopupPrefab);

            await PopupManager.Instance.OpenPopup(spPopup, async () => 
            {
                await spPopup.Init(new LevelUpPopup.LevelUpPopupFunc()
                {
                    curLevel = arch.Level,
                    kind = arch.Kind,
                    levelUpCb =()=>arch.mFunc.Land.CurArchitectureLevelUp(arch.LevelUp),
                    InfoPopupCb = PopupManager.Instance.OpenConsumeInfoPopup
                });
            });

        }

        #endregion

        #endregion



        #region Event

        /// <summary>
        /// 事件訂閱
        /// </summary>
        private void EventSubscription()
        {
            PopupManager.Instance.OnPopupAllCloseCb += OpenCanMove;
            PopupManager.Instance.OnOncePopupOpenCb += CloseCanMove;
        }
        /// <summary>
        /// 事件取消訂閱
        /// </summary>
        private void EventCancelSubscription()
        {
            if (PopupManager.Instance == null) return;
            PopupManager.Instance.OnPopupAllCloseCb -= OpenCanMove;
            PopupManager.Instance.OnOncePopupOpenCb -= CloseCanMove;
        }

        /// <summary>
        /// 可以執行遊戲內UI反應
        /// 幫訂閱事件的命名
        /// </summary>
        private void OpenCanMove()
        {
            CanMove = true;
        }
        /// <summary>
        /// 可以執行遊戲內UI反應
        /// 幫訂閱事件的命名
        /// </summary>
        private void CloseCanMove()
        {
            CanMove = false;
        }

        public void OnDisable()
        {
            EventCancelSubscription();
        }
        #endregion

    }




}//------namespace
