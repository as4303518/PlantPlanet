using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 成分,材料總資料腳本
    /// </summary>
    public  static class Ingredient
    {
        public static Dictionary<IngredientKind, IngredientFixedData> IngredientDictionary = new Dictionary<IngredientKind, IngredientFixedData>() 
        {
                   {IngredientKind.Wood,new IngredientFixedData( IngredientType.Soild,"Ingredient_001" )},
                   {IngredientKind.Cotton,new IngredientFixedData( IngredientType.Soild,"Ingredient_002" )},
                   {IngredientKind.Copper,new IngredientFixedData( IngredientType.Soild,"Ingredient_003" )},
                   {IngredientKind.Stone,new IngredientFixedData( IngredientType.Soild,"Ingredient_004" )},
                   {IngredientKind.Water,new IngredientFixedData( IngredientType.Soild,"Ingredient_005" )}
        };
        #region Public Func
        /// <summary>
        /// 查詢材料的詳細資訊(不可變的固定資料
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static IngredientFixedData GetDcitionaryData(IngredientKind name)
        {
            try
            {
                return IngredientDictionary[name];
            } 
            catch
            {
                Debug.Log("Not Register Ingredient=>" + name.ToString());
                return null;
            }
        }
        /// <summary>
        /// 查詢材料是類型狀態
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static IngredientType GetIngredientType(IngredientKind name)
        {
            try
            {
                return IngredientDictionary[name].type;
            }
            catch
            {
                Debug.Log("Not Register Ingredient=>" + name.ToString());
                return IngredientType.None;
            }
        }

        #endregion

    }

    /// <summary>
    /// 材料的固定資料樣式
    /// </summary>
    public sealed class IngredientFixedData
    {
        public IngredientType type;
        public string description;

        public IngredientFixedData(IngredientType _type, string _description)
        {
            type = _type;
            description = _description;
        }

    }


    #region Ingredient Enum 
    /// <summary>
    /// 材料名稱 ex:Wood
    /// </summary>
    public enum IngredientKind
    {
        None,
        Wood,
        Water,
        Cotton,
        Stone,
        Copper
    }

    /// <summary>
    /// 材料種類 ex固體,液體
    /// </summary>
    public enum IngredientType
    {
        None,
        Soild,
        Liquid
    }
    #endregion
}//-- PlantPlanet.Game