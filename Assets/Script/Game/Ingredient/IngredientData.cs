using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlantPlanet;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 材料樣本數,類型腳本,可以用這個腳本查材料類型，說明文等
    /// </summary>
    /// 
    
    public struct IngredientData 
    {

        /// <summary>
        /// 材料名稱
        /// </summary>
        public IngredientKind kind;
        /// <summary>
        /// 材料數量
        /// </summary>
        public int count;

        public IngredientData(IngredientKind _kind,int _count) 
        {
            kind = _kind;
            count = _count;
        }
        /// <summary>
        /// 從靜態資料拿說明
        /// </summary>
        /// <returns></returns>
        public string GetDescript()
        {
            return Ingredient.GetDcitionaryData(kind).description;
        }

    }//--------IngredientData 



}//-- PlantPlanet.Game
