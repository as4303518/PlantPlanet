using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlantPlanet.Data;

namespace PlantPlanet.Game {


    /// <summary>
    /// 儲存星球可序列化的資料(算是世界大地圖看到的星球資訊 
    /// 包含星球在大世界的位置,介紹,編號等等
    /// </summary>
    /// 
    public class PlanetData:CanSerializableData
    {

        /// <summary>
        /// 星球編號
        /// </summary>
        public int planetNum = 0;

        public Vector2 planetPosition= Vector2.zero;

        /// <summary>
        /// 土地資訊陣列
        /// </summary>
        public List<PieceLand> landList=new List<PieceLand>();

        public void DeSerialize () 
        {
        

        }

         public void Serialize() 
        { 
        

        }




    }
}
