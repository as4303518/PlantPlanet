using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace CsvConvert {
    /// <summary>
    /// 轉化csv
    /// </summary>
    public static class ConvertOfCSV
    {
        /// <summary>
        /// 將csv轉化成字典(固定識別物件馬為string,而對應的能力跟數值分別為Dictionary<string,object>
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static Dictionary<string,Dictionary<string,object>> GetConvertOfCsvToDictionary(string filePath)
        {

            Dictionary<string,Dictionary<string,object>> dic = new Dictionary<string,Dictionary<string, object>>();
            return dic;

        }
    }
}