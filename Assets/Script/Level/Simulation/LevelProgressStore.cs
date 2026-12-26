using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡進度紀錄（通關狀態與最佳時間，存於 PlayerPrefs）
    /// </summary>
    public static class LevelProgressStore
    {
        /// <summary>PlayerPrefs 中儲存關卡進度的鍵值。</summary>
        private const string PrefsKey = "PlantPlanet_LevelProgress_v1";

        /// <summary>單一關卡的通關狀態與最佳時間紀錄。</summary>
        [Serializable]
        private class Entry
        {
            /// <summary>識別關卡或通關紀錄的代號。</summary>
            public string levelId;
            /// <summary>是否已完成此關卡。</summary>
            public bool cleared;
            /// <summary>此關卡最佳通關時間，單位為秒。</summary>
            public float bestSeconds;
        }

        /// <summary>所有關卡通關紀錄的儲存容器。</summary>
        [Serializable]
        private class SaveBlob
        {
            /// <summary>各關卡的通關紀錄。</summary>
            public List<Entry> entries = new List<Entry>();
        }

        /// <summary>供快速查找使用的執行期快取。</summary>
        private static SaveBlob cache;

        /// <summary>讀取通關紀錄並快取，沒有有效紀錄時建立空資料。</summary>
        private static SaveBlob Load()
        {
            if (cache != null) return cache;
            var json = PlayerPrefs.GetString(PrefsKey, "");
            if (!string.IsNullOrEmpty(json))
            {
                try { cache = JsonUtility.FromJson<SaveBlob>(json); }
                catch { cache = null; }
            }
            if (cache == null) cache = new SaveBlob();
            return cache;
        }

        /// <summary>將目前的通關紀錄寫入 PlayerPrefs。</summary>
        private static void Save()
        {
            if (cache == null) return;
            PlayerPrefs.SetString(PrefsKey, JsonUtility.ToJson(cache));
            PlayerPrefs.Save();
        }

        /// <summary>判斷指定關卡是否已通關。</summary>
        /// <param name="levelId">用於識別關卡進度的關卡代號。</param>
        public static bool IsCleared(string levelId)
        {
            var e = Load().entries.Find(x => x.levelId == levelId);
            return e != null && e.cleared;
        }

        /// <summary>取得指定關卡的最佳通關秒數，沒有紀錄時回傳零。</summary>
        /// <param name="levelId">用於識別關卡進度的關卡代號。</param>
        public static float BestTime(string levelId)
        {
            var e = Load().entries.Find(x => x.levelId == levelId);
            return e != null ? e.bestSeconds : 0f;
        }

        /// <summary>記錄通關；回傳是否為首次通關</summary>
        /// <param name="levelId">用於識別關卡進度的關卡代號。</param>
        /// <param name="elapsedSeconds">本次通關所花費的秒數。</param>
        public static bool RecordClear(string levelId, float elapsedSeconds)
        {
            var blob = Load();
            var e = blob.entries.Find(x => x.levelId == levelId);
            bool firstClear = e == null || !e.cleared;
            if (e == null)
            {
                e = new Entry { levelId = levelId, cleared = true, bestSeconds = elapsedSeconds };
                blob.entries.Add(e);
            }
            else
            {
                e.cleared = true;
                if (e.bestSeconds <= 0f || elapsedSeconds < e.bestSeconds)
                    e.bestSeconds = elapsedSeconds;
            }
            Save();
            return firstClear;
        }

        /// <summary>依前一關的通關紀錄判斷指定關卡是否解鎖。</summary>
        /// <param name="catalog">供查詢或解鎖判斷使用的資料表。</param>
        /// <param name="index">關卡在清單中的索引。</param>
        public static bool IsUnlocked(LevelCatalog catalog, int index)
        {
            if (catalog == null || index < 0 || index >= catalog.levels.Count) return false;
            if (index == 0) return true;
            var prev = catalog.levels[index - 1];
            return prev == null || IsCleared(prev.levelId);
        }

        /// <summary>清除所有關卡通關紀錄與最佳時間。</summary>
        public static void ResetAll()
        {
            cache = new SaveBlob();
            PlayerPrefs.DeleteKey(PrefsKey);
            PlayerPrefs.Save();
        }
    }
}
