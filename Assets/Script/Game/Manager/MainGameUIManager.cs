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
        /// 放大縮小
        /// </summary>
        private Zoom zoom = null;


        public void Init()
        {
            rotatePlanetUI=GetComponent<RotateObjFromUI>();
            zoom=GetComponent<Zoom>();
            zoom.Init();
        }


    }




}//------namespace
