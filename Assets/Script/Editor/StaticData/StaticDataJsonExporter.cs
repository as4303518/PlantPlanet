using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PlantPlanet._Editor.StaticData
{
    /// <summary>
    /// 靜態資料 JSON 匯出器：將解析後的各分頁資料轉為強型別 UTF-8 JSON 並輸出至 Assets/Application/Json/StaticData/
    /// </summary>
    public static class StaticDataJsonExporter
    {
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        public static List<string> ExportAll(List<StaticDataParsedSheet> sheets, string outputDir, string version)
        {
            Directory.CreateDirectory(outputDir);
            var writtenPaths = new List<string>(sheets.Count);

            for (int i = 0; i < sheets.Count; i++)
            {
                var sheet = sheets[i];
                JObject root = sheet.Spec.IsGlobalConfig
                    ? BuildGlobalConfigJson(sheet, version)
                    : BuildTableJson(sheet, version);

                string filePath = Path.Combine(outputDir, sheet.Spec.TableName + ".json");
                string json = root.ToString(Formatting.Indented);
                File.WriteAllText(filePath, json + "\n", Utf8NoBom);
                writtenPaths.Add(filePath);
            }

            return writtenPaths;
        }

        private static JObject BuildGlobalConfigJson(StaticDataParsedSheet sheet, string version)
        {
            var entries = new JObject();
            for (int r = 0; r < sheet.Rows.Count; r++)
            {
                var row = sheet.Rows[r];
                string key = row.Get("configKey");
                if (string.IsNullOrEmpty(key)) continue;

                entries[key] = new JObject
                {
                    ["valueType"] = row.Get("valueType"),
                    ["value"] = row.Get("value")
                };
            }

            return new JObject
            {
                ["table"] = sheet.Spec.TableName,
                ["version"] = version,
                ["entries"] = entries
            };
        }

        private static JObject BuildTableJson(StaticDataParsedSheet sheet, string version)
        {
            var rowsArr = new JArray();

            for (int r = 0; r < sheet.Rows.Count; r++)
            {
                var row = sheet.Rows[r];
                var rowObj = new JObject();

                for (int f = 0; f < sheet.Fields.Count; f++)
                {
                    var field = sheet.Fields[f];
                    if (field.IsExcluded) continue;

                    string raw = row.Get(field.FieldKey);
                    rowObj[field.FieldKey] = ConvertCellToToken(field, raw);
                }

                rowsArr.Add(rowObj);
            }

            return new JObject
            {
                ["table"] = sheet.Spec.TableName,
                ["version"] = version,
                ["rows"] = rowsArr
            };
        }

        private static JToken ConvertCellToToken(StaticDataFieldSchema field, string raw)
        {
            if (field.EnumType != null)
            {
                if (field.IsArray)
                {
                    var arr = new JArray();
                    foreach (var item in StaticDataSheetSchemaParser.SplitArray(raw))
                        arr.Add(item);
                    return arr;
                }
                return string.IsNullOrEmpty(raw) ? string.Empty : raw;
            }

            switch (field.RawType)
            {
                case "int":
                    if (StaticDataValidator.TryParseFlexibleInt(raw, out int iv))
                        return iv;
                    return 0;

                case "float":
                    if (float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float fv))
                        return Math.Round((double)fv, 6);
                    return 0.0;

                case "bool":
                    return raw.Equals("TRUE", StringComparison.OrdinalIgnoreCase) || raw == "1";

                case "string[]":
                {
                    var arr = new JArray();
                    foreach (var item in StaticDataSheetSchemaParser.SplitArray(raw))
                        arr.Add(item);
                    return arr;
                }

                case "int[]":
                {
                    var arr = new JArray();
                    foreach (var item in StaticDataSheetSchemaParser.SplitArray(raw))
                    {
                        if (StaticDataValidator.TryParseFlexibleInt(item, out int v))
                            arr.Add(v);
                    }
                    return arr;
                }

                case "float[]":
                {
                    var arr = new JArray();
                    foreach (var item in StaticDataSheetSchemaParser.SplitArray(raw))
                    {
                        if (float.TryParse(item, NumberStyles.Float, CultureInfo.InvariantCulture, out float v))
                            arr.Add(Math.Round((double)v, 6));
                    }
                    return arr;
                }

                default:
                    return raw ?? string.Empty;
            }
        }
    }
}
