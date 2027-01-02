using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace PlantPlanet._Editor.StaticData
{
    /// <summary>
    /// 靜態資料同步工具視窗（EditorWindow）：提供選取 .xlsx / .csv 來源、驗證資料、匯出 JSON、產生 C# 與註冊 Addressables 的操作介面
    /// </summary>
    public sealed class StaticDataSyncWindow : EditorWindow
    {
        private const string PrefSourcePathKey = "PlantPlanet.StaticData.SourcePath";

        private string _sourcePath;
        private Vector2 _scrollPos;
        private List<StaticDataParsedSheet> _lastSheets = new List<StaticDataParsedSheet>();
        private List<StaticDataValidationIssue> _lastIssues = new List<StaticDataValidationIssue>();
        private List<string> _lastWarnings = new List<string>();
        private string _statusMessage = "尚未執行同步。";

        [MenuItem("PlantPlanet/靜態資料/靜態資料表同步工具", priority = 10)]
        public static void OpenWindow()
        {
            var win = GetWindow<StaticDataSyncWindow>("靜態資料表同步工具");
            win.minSize = new Vector2(560, 480);
            win.Show();
        }

        [MenuItem("PlantPlanet/靜態資料/一鍵同步並匯出 (JSON + C# + Addressables)", priority = 20)]
        public static void MenuSyncAll()
        {
            string source = GetResolvedSourcePath(EditorPrefs.GetString(PrefSourcePathKey, StaticDataTableExportConfig.DefaultSourcePath));
            RunPipeline(source, exportJson: true, generateCs: true, registerAddressables: true, out _, out _, out _);
        }

        [MenuItem("PlantPlanet/靜態資料/僅匯出 JSON (不重產 C#)", priority = 21)]
        public static void MenuExportJsonOnly()
        {
            string source = GetResolvedSourcePath(EditorPrefs.GetString(PrefSourcePathKey, StaticDataTableExportConfig.DefaultSourcePath));
            RunPipeline(source, exportJson: true, generateCs: false, registerAddressables: true, out _, out _, out _);
        }

        [MenuItem("PlantPlanet/靜態資料/僅驗證來源資料", priority = 22)]
        public static void MenuValidateOnly()
        {
            string source = GetResolvedSourcePath(EditorPrefs.GetString(PrefSourcePathKey, StaticDataTableExportConfig.DefaultSourcePath));
            RunPipeline(source, exportJson: false, generateCs: false, registerAddressables: false, out _, out _, out _);
        }

        [MenuItem("PlantPlanet/靜態資料/註冊 Addressables StaticData 群組", priority = 30)]
        public static void MenuRegisterAddressables()
        {
            StaticDataAddressablesSetup.RegisterAllJsonAssets();
        }

        private void OnEnable()
        {
            _sourcePath = EditorPrefs.GetString(PrefSourcePathKey, StaticDataTableExportConfig.DefaultSourcePath);
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("殖米星球靜態資料表同步工具 (xlsx / CSV → JSON + C#)", EditorStyles.boldLabel);
            EditorGUILayout.Space(4);

            EditorGUILayout.HelpBox(
                "流程：從 Google 試算表下載 .xlsx（或匯出多個 .csv 放進同一資料夾），選擇來源後按「同步匯出」。\n" +
                "• 僅改數值或增刪列：按「僅匯出 JSON」即可，不需重新產生 C#。\n" +
                "• 增減欄位或改型別：按「完整同步 (JSON + C# + Addressables)」。",
                MessageType.Info);

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("來源路徑（支援 .xlsx 檔案或 .csv 資料夾，可填專案相對路徑）", EditorStyles.miniBoldLabel);

            EditorGUILayout.BeginHorizontal();
            string newPath = EditorGUILayout.TextField(_sourcePath);
            if (newPath != _sourcePath)
            {
                _sourcePath = newPath;
                EditorPrefs.SetString(PrefSourcePathKey, _sourcePath);
            }

            if (GUILayout.Button("選 .xlsx", GUILayout.Width(68)))
            {
                string picked = EditorUtility.OpenFilePanel("選擇靜態資料表 .xlsx", GetProjectRoot(), "xlsx");
                if (!string.IsNullOrEmpty(picked))
                {
                    _sourcePath = ToRelativeIfInsideProject(picked);
                    EditorPrefs.SetString(PrefSourcePathKey, _sourcePath);
                }
            }

            if (GUILayout.Button("選 CSV 夾", GUILayout.Width(76)))
            {
                string picked = EditorUtility.OpenFolderPanel("選擇 CSV 資料夾", GetProjectRoot(), string.Empty);
                if (!string.IsNullOrEmpty(picked))
                {
                    _sourcePath = ToRelativeIfInsideProject(picked);
                    EditorPrefs.SetString(PrefSourcePathKey, _sourcePath);
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField($"JSON 輸出：{StaticDataTableExportConfig.JsonOutputDir}", EditorStyles.miniLabel);
            EditorGUILayout.LabelField($"C# 輸出：{StaticDataTableExportConfig.GeneratedCsDir}", EditorStyles.miniLabel);
            EditorGUILayout.Space(8);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("1. 僅驗證資料", GUILayout.Height(30)))
            {
                ExecuteAndRefreshUI(exportJson: false, generateCs: false, registerAddressables: false);
            }
            if (GUILayout.Button("2. 僅匯出 JSON", GUILayout.Height(30)))
            {
                ExecuteAndRefreshUI(exportJson: true, generateCs: false, registerAddressables: true);
            }
            if (GUILayout.Button("3. 完整同步 (JSON + C# + Addressables)", GUILayout.Height(30)))
            {
                ExecuteAndRefreshUI(exportJson: true, generateCs: true, registerAddressables: true);
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(6);
            EditorGUILayout.HelpBox(_statusMessage, HasErrors() ? MessageType.Error : MessageType.None);

            _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);

            if (_lastSheets.Count > 0)
            {
                EditorGUILayout.LabelField("分頁摘要", EditorStyles.boldLabel);
                for (int i = 0; i < _lastSheets.Count; i++)
                {
                    var s = _lastSheets[i];
                    EditorGUILayout.LabelField($"• {s.Spec.TableName,-22} ({s.Spec.SheetTitle}) — {s.Rows.Count} 筆");
                }
                EditorGUILayout.Space(8);
            }

            if (_lastWarnings.Count > 0)
            {
                EditorGUILayout.LabelField($"解析提示 ({_lastWarnings.Count})", EditorStyles.boldLabel);
                for (int i = 0; i < _lastWarnings.Count; i++)
                    EditorGUILayout.HelpBox(_lastWarnings[i], MessageType.Warning);
                EditorGUILayout.Space(6);
            }

            if (_lastIssues.Count > 0)
            {
                EditorGUILayout.LabelField($"驗證結果 ({_lastIssues.Count})", EditorStyles.boldLabel);
                for (int i = 0; i < _lastIssues.Count; i++)
                {
                    var issue = _lastIssues[i];
                    EditorGUILayout.HelpBox(
                        issue.ToString(),
                        issue.Severity == StaticDataValidationSeverity.Error ? MessageType.Error : MessageType.Warning);
                }
            }

            EditorGUILayout.EndScrollView();
        }

        private void ExecuteAndRefreshUI(bool exportJson, bool generateCs, bool registerAddressables)
        {
            string resolved = GetResolvedSourcePath(_sourcePath);
            bool ok = RunPipeline(resolved, exportJson, generateCs, registerAddressables, out _lastSheets, out _lastIssues, out _lastWarnings);
            int errorCount = CountErrors(_lastIssues);
            int warnCount = _lastIssues.Count - errorCount;

            _statusMessage = ok
                ? $"完成！共解析 {_lastSheets.Count} 張表，錯誤 {errorCount} 筆，警告 {warnCount} 筆。"
                : $"執行失敗或發現 {errorCount} 筆驗證錯誤，請檢視下方訊息。";
            Repaint();
        }

        public static bool RunPipeline(
            string resolvedSourcePath,
            bool exportJson,
            bool generateCs,
            bool registerAddressables,
            out List<StaticDataParsedSheet> sheets,
            out List<StaticDataValidationIssue> issues,
            out List<string> parseWarnings)
        {
            sheets = new List<StaticDataParsedSheet>();
            issues = new List<StaticDataValidationIssue>();
            parseWarnings = new List<string>();

            try
            {
                var rawSheets = StaticDataSheetWorkbookReader.ReadSource(resolvedSourcePath);
                sheets = StaticDataSheetSchemaParser.ParseWorkbook(rawSheets, parseWarnings);
                issues = StaticDataValidator.Validate(sheets);

                int errors = CountErrors(issues);
                for (int i = 0; i < parseWarnings.Count; i++)
                    Debug.LogWarning("[StaticDataSync] " + parseWarnings[i]);
                for (int i = 0; i < issues.Count; i++)
                {
                    if (issues[i].Severity == StaticDataValidationSeverity.Error)
                        Debug.LogError("[StaticDataSync] " + issues[i]);
                    else
                        Debug.LogWarning("[StaticDataSync] " + issues[i]);
                }

                if (errors > 0)
                {
                    Debug.LogError($"[StaticDataSync] 驗證失敗（共 {errors} 個錯誤），已中止匯出。");
                    return false;
                }

                string version = DateTimeOffset.Now.ToString("yyyy-MM-ddTHH:mm:sszzz");

                if (exportJson)
                {
                    var written = StaticDataJsonExporter.ExportAll(sheets, StaticDataTableExportConfig.JsonOutputDir, version);
                    Debug.Log($"[StaticDataSync] 已匯出 {written.Count} 份 JSON 至 {StaticDataTableExportConfig.JsonOutputDir}");
                }

                if (generateCs)
                {
                    var written = StaticDataCSharpGenerator.GenerateAll(sheets, StaticDataTableExportConfig.GeneratedCsDir);
                    Debug.Log($"[StaticDataSync] 已產生 {written.Count} 份 C# 檔案至 {StaticDataTableExportConfig.GeneratedCsDir}");
                }

                if (exportJson || generateCs)
                {
                    AssetDatabase.Refresh();
                }

                if (registerAddressables)
                {
                    StaticDataAddressablesSetup.RegisterAllJsonAssets();
                }

                Debug.Log($"[StaticDataSync] 同步流程成功完成（{sheets.Count} 張表，version={version}）。");
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[StaticDataSync] 執行例外：{ex}");
                issues.Add(new StaticDataValidationIssue
                {
                    Severity = StaticDataValidationSeverity.Error,
                    TableName = "System",
                    Message = ex.Message
                });
                return false;
            }
        }

        private bool HasErrors() => CountErrors(_lastIssues) > 0;

        private static int CountErrors(List<StaticDataValidationIssue> issues)
        {
            int c = 0;
            if (issues == null) return 0;
            for (int i = 0; i < issues.Count; i++)
                if (issues[i].Severity == StaticDataValidationSeverity.Error) c++;
            return c;
        }

        private static string GetProjectRoot() => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));

        private static string GetResolvedSourcePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                path = StaticDataTableExportConfig.DefaultSourcePath;
            return Path.IsPathRooted(path) ? path : Path.GetFullPath(Path.Combine(GetProjectRoot(), path));
        }

        private static string ToRelativeIfInsideProject(string fullPath)
        {
            string root = GetProjectRoot().Replace('\\', '/').TrimEnd('/') + "/";
            string norm = Path.GetFullPath(fullPath).Replace('\\', '/');
            if (norm.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                return norm.Substring(root.Length);
            return fullPath;
        }
    }
}
