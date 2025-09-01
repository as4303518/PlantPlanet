using Common.Support;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using PlantPlanet.Common;
using PlantPlanet.User;
using System.Collections;
using System.Collections.Generic;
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
        /// 升級建築彈窗
        /// </summary>
        [SerializeField]
        private GameObject LevelUpPopupPrefab = null;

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
            //zoom.Init();
        }

        /// <summary>
        /// 開啟建築列表彈窗
        /// </summary>
        public async UniTask OpenArchitectureListPopup(PieceLand _land)
        {
            CanMove = false;
            GameObject sp = PopupManager.Instance.FindPopupFromPopupParent(typeof(ArchitectureListPopup), architectureListPopupPrefab);

            sp.SetUICanvasGroup(0);
            var spPopup = sp.GetComponent<ArchitectureListPopup>();
            await spPopup.Init(
                new ArchitectureListPopupFunc()
                {
                    unlockArchitectureList = MUser.mUserData.researchRoomUnlockArchitectureKind,
                    appearArchitectureList = MainGameManager.Instance.Param.canBuildingArchitecture.ToArray(),
                    gameMode = MUser.curMode,
                    land = _land,
                    closeBtnCB =()=>  CanMove = true
                });
            await PopupManager.Instance.OpenPopup(spPopup);
        }
        /// <summary>
        /// 開啟生產與製造功能建築彈窗
        /// </summary>
        public async UniTask OpenArchProductionPopup(ProductionArch arch)
        {
            CanMove = false;

            switch (arch.mFunc.Kind)
            {
                case ArchitectureKind.Farm:
                case ArchitectureKind.Field:
                    Debug.Log("跑農場");
                    return;
            }


            GameObject sp = PopupManager.Instance.FindPopupFromPopupParent(typeof(ArchitectureProductionPopup), archProductionPopupPrefab);
            sp.SetUICanvasGroup(0);

            var spPopup = sp.GetComponent<ArchitectureProductionPopup>();
            await spPopup.Init(
                new ArchitectureProductionPopup.ArchitectureProductionPopupFunc() 
                { 
                     kind=arch.mFunc.Kind,
                     level=arch.mFunc.level,
                     reserveProductBool=arch.saveIngredient,
                     workerList=arch.workerList,
                    SetWorkerToJobPositions=pac=>MainGameManager.Instance.workerManager.SetWorkerToWorker(arch.mFunc.Land,pac),
                     SetWorkerToIdle= MainGameManager.Instance.workerManager.SetWorkerToIdleState,
                    openInfoPopup = OpenConsumeInfoPopup,
                    destoryArchitecturePopup =arch.OnDestoryArchitecture,
                    openLevelUpPopup = () => OpenLevelPopup(arch),
                    reserveProductCb =arch.SetSaveIngredient,
                    closeBtnCB = () => CanMove = true
                });
            await PopupManager.Instance.OpenPopup(spPopup);
            


        }

        /// <summary>
        /// 開啟建築等級升級彈窗
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public async UniTask OpenLevelPopup<T>(Architecture<T> arch) where T : IArchitectureFunc
        {
            Debug.Log("開啟升級彈窗=>" + JsonConvert.SerializeObject(arch.GetLevelUpCondition()));
            await UniTask.Yield();
        }

        /// <summary>
        /// 開啟細項消耗與生產資訊
        /// </summary>
        /// <param name="pac"></param>
        /// <returns></returns>
        public async UniTask OpenConsumeInfoPopup( ProductionAndConsumption pac) 
        {
            Debug.Log("開啟細項彈窗=>" + JsonConvert.SerializeObject(pac));
            await UniTask.Yield();
        }



    }




}//------namespace
