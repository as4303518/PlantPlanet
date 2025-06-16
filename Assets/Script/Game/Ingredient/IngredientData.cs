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

    public struct IngredientData : Data.CanSerializableData
    {

        /// <summary>
        /// 材料名稱
        /// </summary>
        public IngredientKind igKind;
        /// <summary>
        /// 材料數量
        /// </summary>
        public int count;

        public IngredientData(IngredientKind _igkind,int _count) 
        {
            igKind = _igkind;
            count = _count;
        }

        public void Serialize() 
        {
        
        }

        public void DeSerialize() 
        { 
        
        
        
        
        }

    }
}//-- PlantPlanet.Game
