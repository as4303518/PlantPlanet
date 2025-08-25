using Common.Support;
using Cysharp.Threading.Tasks;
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
            GameObject sp = PopupManager.Instance.FindPopupFromPopupParent(typeof(ArchitectureListPopup));
             if(sp==null)sp=Instantiate(architectureListPopupPrefab);

            sp.SetUICanvasGroup(0);
            await sp.GetComponent<ArchitectureListPopup>().Init(
                new ArchitectureListPopupFunc()
                {
                    unlockArchitectureList = MUser.mUserData.researchRoomUnlockArchitectureKind,
                    appearArchitectureList = MainGameManager.Instance.Param.canBuildingArchitecture.ToArray(),
                    gameMode = MUser.curMode,
                    land = _land,
                    closeBtnCB =()=>  CanMove = true
                });
            await PopupManager.Instance.OpenPopup(sp.GetComponent<ArchitectureListPopup>());
        }
        /// <summary>
        /// 開啟生產與製造功能建築彈窗
        /// </summary>
        public async UniTask OpenArchProductionPopup(Architecture arch)
        {
            CanMove = false;
            await UniTask.Yield();
        }


    }




}//------namespace
