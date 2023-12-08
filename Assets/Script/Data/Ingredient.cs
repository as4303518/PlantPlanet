using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Data
{
    /// <summary>
    /// 成分,材料總資料腳本
    /// </summary>
    public  static class Ingredient
    {
        public static Dictionary<IngredientName, IngredientFixedData> IngredientDictionary = new Dictionary<IngredientName, IngredientFixedData>() 
        {
                   {IngredientName.Wood,new IngredientFixedData( IngredientType.Soild,"Ingredient_001" )},
                   {IngredientName.Cotton,new IngredientFixedData( IngredientType.Soild,"Ingredient_002" )},
                   {IngredientName.Copper,new IngredientFixedData( IngredientType.Soild,"Ingredient_003" )},
                   {IngredientName.Stone,new IngredientFixedData( IngredientType.Soild,"Ingredient_004" )},
                   {IngredientName.Water,new IngredientFixedData( IngredientType.Soild,"Ingredient_005" )}
        };

        public static IngredientFixedData GetDcitionaryData(IngredientName name)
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

        public static IngredientType GetIngredientType(IngredientName name)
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


    /// <summary>
    /// 材料樣本數,類型腳本
    /// </summary>
    public class IngredientData
    {
        public IngredientName name;
        public int count = 0;
    }

    /// <summary>
    /// 材料名稱
    /// </summary>
    public enum IngredientName
    {
        Wood,
        Water,
        Cotton,
        Stone,
        Copper
    }

    /// <summary>
    /// 材料種類
    /// </summary>
    public enum IngredientType
    {
        None,
        Soild,
        Liquid
    }
}