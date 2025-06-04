using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlantPlanet.Data;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 材料樣本數,類型腳本
    /// </summary>
    /// 

    public class IngredientData : Data.CanSerializableData
    {

        /// <summary>
        /// 材料姓名
        /// </summary>
        public IngredientKind igKind;
        /// <summary>
        /// 材料數量
        /// </summary>
        public int count = 0;

        public IngredientData(IngredientKind _kind,int _count)
        {
            igKind = _kind;
            count = _count;
        }

    }
}//-- PlantPlanet.Game
