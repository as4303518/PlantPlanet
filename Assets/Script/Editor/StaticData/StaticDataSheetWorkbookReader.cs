using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml.Linq;

namespace PlantPlanet._Editor.StaticData
{
    /// <summary>
    /// 靜態資料來源試算表讀取器：零外部套件依賴，直接解析 Google Sheets 匯出的 .xlsx 活頁簿或 .csv 資料夾為二維字串格
    /// </summary>
    public static class StaticDataSheetWorkbookReader
    {
        private static readonly XNamespace MainNs = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private static readonly XNamespace RelNs = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        private static readonly XNamespace PkgRelNs = "http://schemas.openxmlformats.org/package/2006/relationships";

        /// <summary>
        /// 讀取來源（可為 .xlsx 檔案，或包含多個 .csv 的資料夾）
        /// 回傳 Key = 分頁名稱（或檔名），Value = 該分頁的列與儲存格內容
        /// </summary>
        public static Dictionary<string, List<string[]>> ReadSource(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("來源路徑不可為空。");

            if (File.Exists(path) && path.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                return ReadXlsx(path);

            if (Directory.Exists(path))
                return ReadCsvDirectory(path);

            if (File.Exists(path) && path.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                var name = Path.GetFileNameWithoutExtension(path);
                return new Dictionary<string, List<string[]>>(StringComparer.OrdinalIgnoreCase)
                {
                    { name, ParseCsv(File.ReadAllText(path, Encoding.UTF8)) }
                };
            }

            throw new FileNotFoundException($"找不到有效的 .xlsx 檔案或 CSV 資料夾：{path}");
        }

        public static Dictionary<string, List<string[]>> ReadXlsx(string xlsxPath)
        {
            var result = new Dictionary<string, List<string[]>>(StringComparer.OrdinalIgnoreCase);

            // 使用 FileShare.ReadWrite 避免使用者在 Excel 開啟檔案時無法讀取
            using (var fs = new FileStream(xlsxPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var zip = new ZipArchive(fs, ZipArchiveMode.Read))
            {
                var sharedStrings = ReadSharedStrings(zip);
                var relTargets = ReadWorkbookRels(zip);
                var sheets = ReadWorkbookSheets(zip);

                foreach (var (sheetName, relId) in sheets)
                {
                    if (!relTargets.TryGetValue(relId, out var target))
                        continue;

                    string entryPath = NormalizeZipPath(target);
                    var entry = zip.GetEntry(entryPath);
                    if (entry == null)
                        continue;

                    using (var stream = entry.Open())
                    {
                        var doc = XDocument.Load(stream);
                        var rows = ParseWorksheet(doc, sharedStrings);
                        result[sheetName] = rows;
                    }
                }
            }

            return result;
        }

        private static List<string> ReadSharedStrings(ZipArchive zip)
        {
            var list = new List<string>();
            var entry = zip.GetEntry("xl/sharedStrings.xml");
            if (entry == null) return list;

            using (var stream = entry.Open())
            {
                var doc = XDocument.Load(stream);
                var root = doc.Root;
                if (root == null) return list;

                foreach (var si in root.Elements(MainNs + "si"))
                {
                    var directT = si.Element(MainNs + "t");
                    if (directT != null)
                    {
                        list.Add(directT.Value);
                    }
                    else
                    {
                        var sb = new StringBuilder();
                        foreach (var r in si.Elements(MainNs + "r"))
                        {
                            var rt = r.Element(MainNs + "t");
                            if (rt != null)
                                sb.Append(rt.Value);
                        }
                        list.Add(sb.ToString());
                    }
                }
            }
            return list;
        }

        private static Dictionary<string, string> ReadWorkbookRels(ZipArchive zip)
        {
            var map = new Dictionary<string, string>(StringComparer.Ordinal);
            var entry = zip.GetEntry("xl/_rels/workbook.xml.rels");
            if (entry == null) return map;

            using (var stream = entry.Open())
            {
                var doc = XDocument.Load(stream);
                if (doc.Root == null) return map;

                foreach (var rel in doc.Root.Elements(PkgRelNs + "Relationship"))
                {
                    var id = (string)rel.Attribute("Id");
                    var target = (string)rel.Attribute("Target");
                    if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(target))
                        map[id] = target;
                }
            }
            return map;
        }

        private static List<(string Name, string RelId)> ReadWorkbookSheets(ZipArchive zip)
        {
            var list = new List<(string, string)>();
            var entry = zip.GetEntry("xl/workbook.xml");
            if (entry == null) return list;

            using (var stream = entry.Open())
            {
                var doc = XDocument.Load(stream);
                var sheetsEl = doc.Root?.Element(MainNs + "sheets");
                if (sheetsEl == null) return list;

                foreach (var sheet in sheetsEl.Elements(MainNs + "sheet"))
                {
                    var name = (string)sheet.Attribute("name");
                    var relId = (string)sheet.Attribute(RelNs + "id");
                    if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(relId))
                        list.Add((name, relId));
                }
            }
            return list;
        }

        private static List<string[]> ParseWorksheet(XDocument doc, List<string> sharedStrings)
        {
            var rows = new List<string[]>();
            var sheetData = doc.Root?.Element(MainNs + "sheetData");
            if (sheetData == null) return rows;

            var sparseRows = new SortedDictionary<int, Dictionary<int, string>>();
            int maxCol = 0;

            int autoRowIndex = 0;
            foreach (var rowEl in sheetData.Elements(MainNs + "row"))
            {
                autoRowIndex++;
                int rowIndex = int.TryParse((string)rowEl.Attribute("r"), out int parsedR) ? parsedR : autoRowIndex;
                var cellMap = new Dictionary<int, string>();
                int autoColIndex = 0;

                foreach (var cEl in rowEl.Elements(MainNs + "c"))
                {
                    var cellRef = (string)cEl.Attribute("r");
                    int colIndex = !string.IsNullOrEmpty(cellRef) ? ParseColumnIndex(cellRef) : autoColIndex;
                    autoColIndex = colIndex + 1;

                    string val = ExtractCellValue(cEl, sharedStrings);
                    if (!string.IsNullOrEmpty(val))
                    {
                        cellMap[colIndex] = val;
                        if (colIndex + 1 > maxCol) maxCol = colIndex + 1;
                    }
                }

                if (cellMap.Count > 0)
                    sparseRows[rowIndex] = cellMap;
            }

            if (sparseRows.Count == 0) return rows;

            int lastRowIndex = 0;
            foreach (var key in sparseRows.Keys)
                lastRowIndex = key;

            for (int r = 1; r <= lastRowIndex; r++)
            {
                var arr = new string[maxCol];
                for (int c = 0; c < maxCol; c++)
                    arr[c] = string.Empty;

                if (sparseRows.TryGetValue(r, out var cellMap))
                {
                    foreach (var pair in cellMap)
                    {
                        if (pair.Key >= 0 && pair.Key < maxCol)
                            arr[pair.Key] = pair.Value;
                    }
                }

                rows.Add(arr);
            }

            return rows;
        }

        private static string ExtractCellValue(XElement cEl, List<string> sharedStrings)
        {
            string cellType = (string)cEl.Attribute("t");

            if (cellType == "inlineStr")
            {
                var isEl = cEl.Element(MainNs + "is");
                if (isEl == null) return string.Empty;
                var directT = isEl.Element(MainNs + "t");
                if (directT != null) return directT.Value;
                var sb = new StringBuilder();
                foreach (var r in isEl.Elements(MainNs + "r"))
                {
                    var rt = r.Element(MainNs + "t");
                    if (rt != null) sb.Append(rt.Value);
                }
                return sb.ToString();
            }

            var vEl = cEl.Element(MainNs + "v");
            if (vEl == null) return string.Empty;
            string raw = vEl.Value;

            switch (cellType)
            {
                case "s":
                    if (int.TryParse(raw, out int idx) && idx >= 0 && idx < sharedStrings.Count)
                        return sharedStrings[idx];
                    return string.Empty;
                case "b":
                    return raw == "1" ? "TRUE" : "FALSE";
                default:
                    // Google Sheets 匯出的 .xlsx 數值儲存格常帶 ".0"（如 "1.0"），整數值自動正規化為整數字串
                    if (string.IsNullOrEmpty(cellType) &&
                        double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double num) &&
                        !double.IsNaN(num) && !double.IsInfinity(num) &&
                        Math.Abs(num - Math.Round(num)) < 1e-9 &&
                        Math.Abs(num) < 9e15)
                    {
                        return ((long)Math.Round(num)).ToString(CultureInfo.InvariantCulture);
                    }
                    return raw;
            }
        }

        private static int ParseColumnIndex(string cellRef)
        {
            int col = 0;
            for (int i = 0; i < cellRef.Length; i++)
            {
                char ch = cellRef[i];
                if (ch >= 'A' && ch <= 'Z')
                    col = col * 26 + (ch - 'A' + 1);
                else if (ch >= 'a' && ch <= 'z')
                    col = col * 26 + (ch - 'a' + 1);
                else
                    break;
            }
            return Math.Max(0, col - 1);
        }

        private static string NormalizeZipPath(string target)
        {
            string clean = target.Replace('\\', '/').TrimStart('/');
            if (clean.StartsWith("xl/", StringComparison.OrdinalIgnoreCase))
                return clean;
            return "xl/" + clean;
        }

        private static Dictionary<string, List<string[]>> ReadCsvDirectory(string dirPath)
        {
            var result = new Dictionary<string, List<string[]>>(StringComparer.OrdinalIgnoreCase);
            var files = Directory.GetFiles(dirPath, "*.csv", SearchOption.TopDirectoryOnly);
            for (int i = 0; i < files.Length; i++)
            {
                var name = Path.GetFileNameWithoutExtension(files[i]);
                // 處理 Google Sheets 匯出檔名如 "殖米星球靜態資料表 - 關卡建築.csv"
                int dashIdx = name.LastIndexOf(" - ", StringComparison.Ordinal);
                if (dashIdx >= 0 && dashIdx + 3 < name.Length)
                    name = name.Substring(dashIdx + 3).Trim();

                result[name] = ParseCsv(File.ReadAllText(files[i], Encoding.UTF8));
            }
            return result;
        }

        public static List<string[]> ParseCsv(string content)
        {
            var rows = new List<string[]>();
            if (string.IsNullOrEmpty(content)) return rows;

            if (content[0] == '\uFEFF')
                content = content.Substring(1);

            var currentRow = new List<string>();
            var field = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < content.Length; i++)
            {
                char ch = content[i];
                if (inQuotes)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < content.Length && content[i + 1] == '"')
                        {
                            field.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        field.Append(ch);
                    }
                }
                else
                {
                    if (ch == '"')
                    {
                        inQuotes = true;
                    }
                    else if (ch == ',')
                    {
                        currentRow.Add(field.ToString());
                        field.Clear();
                    }
                    else if (ch == '\r' || ch == '\n')
                    {
                        if (ch == '\r' && i + 1 < content.Length && content[i + 1] == '\n')
                            i++;
                        currentRow.Add(field.ToString());
                        field.Clear();
                        rows.Add(currentRow.ToArray());
                        currentRow.Clear();
                    }
                    else
                    {
                        field.Append(ch);
                    }
                }
            }

            if (field.Length > 0 || currentRow.Count > 0)
            {
                currentRow.Add(field.ToString());
                rows.Add(currentRow.ToArray());
            }

            return rows;
        }
    }
}
