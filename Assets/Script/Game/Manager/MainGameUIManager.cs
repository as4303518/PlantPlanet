using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using PlantPlanet.User;
using Support.Expansion;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
            var sp=Instantiate(architectureListPopupPrefab);
            sp.SetCanvasGroup(0);
            await sp.GetComponent<ArchitectureListPopup>().Init(
                new ArchitectureListPopupFunc()
                {
                    unlockArchitectureList = MUser.userData.researchRoomUnlockArchitectureKind,
                    appearArchitectureList = MainGameManager.Instance.Param.canBuildingArchitecture.ToArray(),
                    gameMode = MainGameManager.Instance.Param.mode,
                    land = _land,
                    closeBtnCB =()=>  CanMove = true
                });
            await PopupManager.Instance.OpenPopup(sp.GetComponent<ArchitectureListPopup>());
        }
 
    }




}//------namespace
