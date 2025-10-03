using Common.Support;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
namespace PlantPlanet.Game
{
    /// <summary>
    /// 選定土地跟判斷是否聚焦或失焦用
    /// </summary>
    public class FocusManager : MonoBehaviour
    {

        [SerializeField]
        private Camera uiCamera; // UI 對應的 Camera (通常是Canvas的Camera，若是Screen Space - Overlay可用Camera.main)

        /// <summary>
        /// 關注的土地
        /// </summary>
        public PieceLand land=null;
        /// <summary>
        /// 清空背景
        /// </summary>
        [SerializeField]
        private CustomButton clearFilterBtn;

        public void Init() 
        {

            SetButtonSetting();
        
        }

        private void SetButtonSetting()
        {
            clearFilterBtn.onClick.AddListener(ClearLand);
        }

        private void ClearLand()
        {
            if (land != null)
            {
                land.SetPieceLandUIState(false);
                land = null;
            }
        }

        public void GetFocus(PieceLand _land=null) 
        {
            if (land == _land) return;
            ClearLand();
            land = _land;
            land?.SetPieceLandUIState(_land);
        
        }



        /*
        void Update()
        {

        #if UNITY_EDITOR || UNITY_STANDALONE

            if (Input.GetMouseButtonDown(0))
            {
                PointerEventData pointerData = new PointerEventData(EventSystem.current);
                pointerData.position = Input.mousePosition; // 滑鼠點擊位置

                List<RaycastResult> results = new List<RaycastResult>();
                EventSystem.current.RaycastAll(pointerData, results);

                if (land!=null&&results.Count <= 0) 
                {
                    land.SetPieceLandUIState(false);
                    land = null; 
                }

                if (results.Count >0&& results[0].gameObject.name == "UITouchButton" && results[0].gameObject.transform.GetComponentInParent<PieceLand>())
                {
                    if (land != null) land.SetPieceLandUIState(false);

                    land = results[0].gameObject.transform.GetComponentInParent<PieceLand>();
                    land.SetPieceLandUIState(true);
                }

            }


#endif


#if UNITY_ANDROID || UNITY_IOS

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                PointerEventData pointerData = new PointerEventData(EventSystem.current);
                pointerData.position = touch.position;

                List<RaycastResult> results = new List<RaycastResult>();
                EventSystem.current.RaycastAll(pointerData, results);

                if (results.Count <= 0) land = null;

                foreach (RaycastResult result in results)
                {
                    Debug.Log("Touched UI: " + result.gameObject.name);
                }
            }
        }
#endif


        }


        */





    }
}//-------namespace
