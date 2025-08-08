using Cysharp.Threading.Tasks;
using Fungus;
using PlantPlanet.User;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.InputManagerEntry;

namespace Common.Support {

    /// <summary>
    /// 翻譯文字擴充方法
    /// </summary>
    public static class TranslateOfCsvExpansion
    {
        /// <summary>
        /// 翻譯文字
        /// </summary>
        /// <param name="str"></param>
        public static void Translate(this string str,Action<string> cb)
        {
            TranslateOfCsv.GetSpecifyValueOfCsvFile(str, AssetTextType.NameTable, MUser.MyLanguage, cb);
        }


        /// <summary>
        /// 翻譯文字
        /// </summary>
        /// <param name="str"></param>
        public static async UniTask eTranslate(this string str, Action<string> cb)
        {
           await TranslateOfCsv.eGetSpecifyValueOfCsvFile(str, AssetTextType.NameTable, MUser.MyLanguage, cb);
        }





    }
}
