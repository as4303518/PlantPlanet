using Cysharp.Threading.Tasks;
using PlantPlanet.User;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Common.Support {

    /// <summary>
    /// 翻譯文字擴充方法
    /// </summary>
    public static class TranslateOfCsvExpansion
    {
        /// <summary>
        /// 翻譯文字
        /// 物件  建築  材料 地形  偏單字
        /// </summary>
        /// <param name="str"></param>
        public static void Translate(this string str, Action<string> cb)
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

        public static void Translate(this UICodeName str, Action<string> cb)
        {
            TranslateOfCsv.GetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.UITable, MUser.MyLanguage, cb);
        }


        /// <summary>
        /// 翻譯文字
        /// </summary>
        /// <param name="str"></param>
        public static async UniTask eTranslate(this UICodeName str, Action<string> cb)
        {
            await TranslateOfCsv.eGetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.UITable, MUser.MyLanguage, cb);
        }

    }


    /// <summary>
    /// 按鈕代稱
    /// </summary>
    public enum UICodeName
    {
        #region 公用
        Destory,
        Cancel,
        LevelUp,
        Production,
        Consume,
        Info,

        #endregion

        #region 少數關鍵字
        ArchitectureProductionPopup,
        ProductConditionPopup,
        LevelUpPopup,
        
        ConsumeIngredients,
        ConfirmLevelUp,
        DispatchPersonnel,
        ReserveProducts,
        #endregion
    }



}
