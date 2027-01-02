using PlantPlanet.Game;
using System.Collections.Generic;
using System.Linq;

namespace PlantPlanet.Expansion
{
    /// <summary>
    /// 物品清單與字典互轉的擴充方法
    /// </summary>
    public static class DictionaryExpansion
    {
        /// <summary>
        /// 材料陣列轉字典（Key = 物品字串 ID）
        /// </summary>
        public static Dictionary<string, int> VacListToDic(this List<VolumeAndCount> vacList)
        {
            return vacList.ToDictionary(v => v.kind, v => v.count);
        }

        /// <summary>
        /// 字典轉材料陣列
        /// </summary>
        public static List<VolumeAndCount> DicToVacList(this Dictionary<string, int> dic)
        {
            return dic.Select(v => new VolumeAndCount { kind = v.Key, count = v.Value }).ToList();
        }
    }
}
