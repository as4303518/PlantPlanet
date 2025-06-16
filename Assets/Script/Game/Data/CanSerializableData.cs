using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace PlantPlanet.Data
{

    /// <summary>
    /// 可序列化的資料腳本(被繼承 代表資料非mono 是可序列化的
    /// </summary>
    public interface CanSerializableData
    {
        /// <summary>
        /// 轉成字串
        /// </summary>
         public void Serialize();

        /// <summary>
        /// 轉成class
        /// </summary>
        public void DeSerialize();

    }
}
