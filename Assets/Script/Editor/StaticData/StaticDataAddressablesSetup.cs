using System.IO;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

namespace PlantPlanet._Editor.StaticData
{
    /// <summary>
    /// 靜態資料 Addressables 自動註冊工具：將 Assets/Application/Json/StaticData/*.json 納入 StaticData 群組並指派地址與標籤
    /// </summary>
    public static class StaticDataAddressablesSetup
    {
        public static int RegisterAllJsonAssets()
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null)
            {
                Debug.LogError("[StaticDataAddressablesSetup] 找不到 AddressableAssetSettings，請先建立 Addressables 設定。");
                return 0;
            }

            if (!Directory.Exists(StaticDataTableExportConfig.JsonOutputDir))
            {
                Debug.LogWarning($"[StaticDataAddressablesSetup] 找不到 JSON 目錄：{StaticDataTableExportConfig.JsonOutputDir}");
                return 0;
            }

            var group = settings.FindGroup(StaticDataTableExportConfig.AddressablesGroupName);
            if (group == null)
            {
                group = settings.CreateGroup(
                    StaticDataTableExportConfig.AddressablesGroupName,
                    setAsDefaultGroup: false,
                    readOnly: false,
                    postEvent: true,
                    schemasToCopy: null,
                    typeof(BundledAssetGroupSchema),
                    typeof(ContentUpdateGroupSchema));

                var bundledSchema = group.GetSchema<BundledAssetGroupSchema>();
                if (bundledSchema != null)
                {
                    bundledSchema.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackTogether;
                }
            }

            settings.AddLabel(StaticDataTableExportConfig.AddressablesLabel, postEvent: false);

            var files = Directory.GetFiles(StaticDataTableExportConfig.JsonOutputDir, "*.json", SearchOption.TopDirectoryOnly);
            int registeredCount = 0;

            for (int i = 0; i < files.Length; i++)
            {
                string assetPath = files[i].Replace('\\', '/');
                string guid = AssetDatabase.AssetPathToGUID(assetPath);
                if (string.IsNullOrEmpty(guid))
                {
                    Debug.LogWarning($"[StaticDataAddressablesSetup] 無法取得 GUID：{assetPath}");
                    continue;
                }

                var entry = settings.CreateOrMoveEntry(guid, group, readOnly: false, postEvent: false);
                entry.address = assetPath;
                entry.SetLabel(StaticDataTableExportConfig.AddressablesLabel, enable: true, force: true, postEvent: false);
                registeredCount++;
            }

            settings.SetDirty(AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
            AssetDatabase.SaveAssets();

            Debug.Log($"[StaticDataAddressablesSetup] 已註冊 {registeredCount} 份靜態資料 JSON 至 Addressables 群組「{StaticDataTableExportConfig.AddressablesGroupName}」（Label: {StaticDataTableExportConfig.AddressablesLabel}）。");
            return registeredCount;
        }
    }
}
