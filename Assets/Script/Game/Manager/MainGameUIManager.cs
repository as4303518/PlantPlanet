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
        public RotateObjFromUI rotatePlanetUI=null;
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
        /// 升級建築彈窗
        /// </summary>
        [SerializeField]
        private GameObject levelUpPopupPrefab = null;

        /// <summary>
        /// 進用互動式UI
        /// (ex: 放大縮小， 旋轉視角)
        /// </summary>
        public bool CanMove { set {
                rotatePlanetUI.canMove = value;
                zoom.canMove = value;
            } }

        #endregion

        public void Init()
        {
            rotatePlanetUI=GetComponent<RotateObjFromUI>();
            zoom=GetComponent<Zoom>();
            EventSubscription();
            //zoom.Init();
        }

        #region Popup

        /// <summary>
        /// 開啟建築列表彈窗
        /// </summary>
        public async UniTask OpenArchitectureListPopup(PieceLand _land)
        {
            CanMove = false;
            GameObject sp = PopupManager.Instance.FindPopupFromPopupParent(typeof(ArchitectureListPopup), architectureListPopupPrefab);

            var spPopup = sp.GetComponent<ArchitectureListPopup>();
            PopupManager.Instance.OpenPopup(spPopup);

            await spPopup.Init(
                new ArchitectureListPopupFunc()
                {
                    unlockArchitectureList = MUser.mUserData.researchRoomUnlockArchitectureKind,
                    appearArchitectureList = MainGameManager.Instance.Param.canBuildingArchitecture.ToArray(),
                    gameMode = MUser.curMode,
                    land = _land,
                });
            await spPopup.TweenIn();
        }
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

                    break;
                case ArchitectureType.ImproveProduct:
                case ArchitectureType.ImproveSpeed:
                case ArchitectureType.ImproveMorale:

                    break;
                case ArchitectureType.Sale:

                    break;
                case ArchitectureType.Store:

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

                GameObject sp = PopupManager.Instance.FindPopupFromPopupParent(typeof(ArchitectureProductionPopup), archProductionPopupPrefab);
                var spPopup = sp.GetComponent<ArchitectureProductionPopup>();
                PopupManager.Instance.OpenPopup(spPopup);

                await spPopup.Init(
                    new ArchitectureProductionPopup.ArchitectureProductionPopupFunc()
                    {
                        kind = arch.mFunc.Kind,
                        level = arch.mFunc.level,
                        reserveProductBool = arch.saveIngredientBool,
                        transportedProductBool = arch.transportedIngredientBool,
                        workerList = arch.workerList,
                        SetWorkerToJobPositions = pac => MainGameManager.Instance.workerManager.SetWorkerToWorker(arch.mFunc.Land, pac),
                        SetWorkerToIdle = MainGameManager.Instance.workerManager.SetWorkerToIdleState,
                        openInfoPopup = OpenConsumeInfoPopup,
                        destoryArchitecturePopup = arch.OnDestoryArchitecture,
                        openLevelUpPopup = () => OpenLevelPopup(arch),
                        reserveProductCb = arch.SetSaveIngredient,
                        transportedProductCb = arch.SetTransportedIngredient

                    });
                await spPopup.TweenIn();
        }
        /// <summary>
        /// 開啟農場生產相關彈窗
        /// </summary>
        public async UniTask OpenFarmProductionPopup(FarmProductionArch arch)
        {
            //檢查是否不是特殊建築

            GameObject sp = PopupManager.Instance.FindPopupFromPopupParent(typeof(FarmProductionPopup), farmProductionPopupPrefab);
            var spPopup = sp.GetComponent<FarmProductionPopup>();
            PopupManager.Instance.OpenPopup(spPopup);

            await spPopup.Init(
                new FarmProductionPopup.FarmProductionPopupFunc()
                {
                    kind = arch.mFunc.Kind,
                    level = arch.mFunc.level,
                    reserveProductBool = arch.saveIngredientBool,
                    transportedProductBool = arch.transportedIngredientBool,
                    dataList=arch.farmProductionArchDatas,
                    workerList = arch.workerList,
                    SetWorkerToJobPositions = state => MainGameManager.Instance.workerManager.SetWorkerToWorker(arch.mFunc.Land, state),
                    SetWorkerToIdle = MainGameManager.Instance.workerManager.SetWorkerToIdleState,
                    openInfoPopup = OpenConsumeInfoPopup,
                    destoryArchitecturePopup = arch.OnDestoryArchitecture,
                    openLevelUpPopup = () => OpenLevelPopup(arch),
                    reserveProductCb = arch.SetSaveIngredient,
                    transportedProductCb = arch.SetTransportedIngredient,
                     removeFarmDataCb=arch.RemoveFarmProductionData
                });
            await spPopup.TweenIn();
        }
        /// <summary>
        /// 開啟建築等級升級彈窗
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public async UniTask OpenLevelPopup<T>(Architecture<T> arch) where T : IArchitectureFunc
        {

            if (arch.mFunc.Kind.IsMaxLevel( arch.mFunc.Level)) 
            { 
                Debug.Log("已經是最大等級");
                return;
            }

            GameObject sp = PopupManager.Instance.FindPopupFromPopupParent(typeof(LevelUpPopup), levelUpPopupPrefab);
            var spPopup = sp.GetComponent<LevelUpPopup>();

            PopupManager.Instance.OpenPopup(spPopup);

            await spPopup.Init(new LevelUpPopup.LevelUpPopupFunc()
            {
                curLevel = arch.mFunc.Level,
                kind = arch.mFunc.Kind,
                levelUpCb =  arch.LevelUp,
                 InfoPopupCb= OpenConsumeInfoPopup
            });
            await spPopup.TweenIn();
        }

        /// <summary>
        /// 開啟細項消耗與生產資訊
        /// </summary>
        /// <param name="pac"></param>
        /// <returns></returns>
        public async UniTask OpenConsumeInfoPopup( ProductionAndConsumption pac) 
        {

            GameObject sp = PopupManager.Instance.FindPopupFromPopupParent(typeof(ProductConditionInfoPopup), productConditionInfoPopupPrefab);
            var spPopup = sp.GetComponent<ProductConditionInfoPopup>();

            PopupManager.Instance.OpenPopup(spPopup);
            await spPopup.Init(pac);
            await spPopup.TweenIn();
        }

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
