using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Common.StaticExpansion
{
    /// <summary>
    /// 顏色靜態擴充
    /// </summary>
    public static class ResourcesOfColor
    {
        /// <summary>
        /// 對文字置入漸層顏色標籤
        /// </summary>
        /// <param name="str"></param>
        /// <param name="gradient"></param>
        /// <returns></returns>
        public static string SetColorGradientLabel(this string str,ColorGradient gradient)
        {
            return $"<gradient={gradient}>{str}</gradient>";
        }


    }
    /// <summary>
    /// 顏色漸層名稱
    /// 順序從上到下，左到右
    /// </summary>
    public enum ColorGradient 
    {
        BlueToPurpleVer,
        YellowToOrangeVer,

        DToLGreenVer,

        LToDPurpleVer,
        LToDBlueVer,
        LToDGreenVer,
        LToDGrayVer,
        LToDRedVer
    }

}
