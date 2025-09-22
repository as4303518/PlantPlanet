using PlantPlanet.Game;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Expansion
{

    public  static class EmjioOfResources
    {

        #region 文字貼圖類 

        /// <summary>
        /// 透過 kind 獲得對應的 文字表情貼圖
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public static string GetIngredientEmjio(this IngredientKind kind)
        {
            return "<sprite name=" + kind.ToString() + ">";
        }
        /// <summary>
        /// 透過 kind 獲得對應的 文字表情貼圖
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public static string GetIngredientEmjio(this TerrainKind kind)
        {
            return "<sprite name=" + kind.ToString() + ">";
        }
        /// <summary>
        /// 透過 kind 獲得對應的 文字表情貼圖
        /// </summary>
        /// <param name="type"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public static string GetIngredientEmjio(this ArchitectureType type)
        {
            return "<sprite name=" + type.ToString() + ">";
        }
        /// <summary>
        /// 透過 kind 獲得對應的 文字表情貼圖
        /// </summary>
        /// <param name="emjio"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public static string GetIngredientEmjio(this Emjio emjio)
        {
            return "<sprite name=" + emjio.ToString() + ">";
        }
        /// <summary>
        /// 透過 kind 獲得對應的 文字表情貼圖
        /// </summary>
        /// <param name="type"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public static string GetIngredientEmjio(this string str)
        {
            return "<sprite name=" + str + ">";
        }


        #endregion




        /// <summary>
        /// 額外貼圖
        /// </summary>
        public enum Emjio
        {
            /// <summary>
            /// 介紹
            /// </summary>
            Introduce,
            /// <summary>
            /// 效果
            /// </summary>
            Effect


        }

    }//---------class
}//----------namespace
