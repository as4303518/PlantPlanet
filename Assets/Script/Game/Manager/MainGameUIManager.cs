using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Triggers;
using PlantPlanet.Common;
using PlantPlanet.User;
using System.Collections;
using System.Collections.Generic;
using PlantPlanet.User;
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

        private Transform popupParent;

        [Header("PopupPrefab")]
        #region 彈窗Popup
        /// <summary>
        /// 建築陣列彈窗
        /// </summary>
        [SerializeField]
        private GameObject architectureListPopupPrefab = null;

        

        #endregion

        public void Init()
        {
            rotatePlanetUI=GetComponent<RotateObjFromUI>();
            zoom=GetComponent<Zoom>();
            zoom.Init();
        }

        /// <summary>
        /// 開啟建築列表彈窗
        /// </summary>
        private async UniTask OpenArchitectureListPopup()
        {
            var sp=Instantiate(architectureListPopupPrefab,popupParent);
            await sp.GetComponent<ArchitectureListPopup>().Init(
                new ArchitectureListPopupFunc() 
             { 
             unlockArchitectureList=MUser.userData.researchRoomUnlockArchitectureKind,
             appearArchitectureList=MainGameManager.Instance.Param.canBuildingArchitecture.ToArray(),
             gameMode= MainGameManager.Instance.Param.mode
                });


        }




    }




}//------namespace
