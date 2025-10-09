using PlantPlanet.Game;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace PlantPlanet.Expansion
{
    /// <summary>
    /// 轉dictionary的擴充
    /// </summary>
    public static class DictionaryExpansion
    {
        /// <summary>
        /// 材料陣列轉dic
        /// </summary>
        /// <param name="vacList"></param>
        /// <returns></returns>
        public static Dictionary<IngredientKind,int> VacListToDic(this List<VolumeAndCount> vacList) 
        {
            return vacList.ToDictionary(v=>v.kind,v=>v.count);
        }
        /// <summary>
        /// dic轉材料陣列
        /// </summary>
        /// <param name="vacList"></param>
        /// <returns></returns>
        public static List<VolumeAndCount> DicToVacList(this Dictionary<IngredientKind, int> dic)
        {
            return dic.Select
                (
                v => new VolumeAndCount(){kind=v.Key,count=v.Value}
                ).ToList();
        }

    }
}
