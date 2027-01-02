using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.StaticData
{
    /// <summary>
    /// 單一字串主鍵靜態資料表基底類別，提供 O(1) 主鍵查詢、清單列舉與重複鍵保護
    /// </summary>
    public class StaticDataTable<TRow> where TRow : class
    {
        private readonly Dictionary<string, TRow> _byId;
        private readonly List<TRow> _rows;
        private readonly List<string> _keys;

        public string TableName { get; }
        public string Version { get; }
        public int Count => _rows.Count;
        public IReadOnlyList<TRow> Rows => _rows;
        public IReadOnlyList<string> Keys => _keys;

        public StaticDataTable(string tableName, string version, IEnumerable<TRow> rows, Func<TRow, string> keySelector)
        {
            TableName = tableName ?? string.Empty;
            Version = version ?? string.Empty;
            _rows = new List<TRow>();
            _keys = new List<string>();
            _byId = new Dictionary<string, TRow>(StringComparer.Ordinal);

            if (rows == null) return;

            foreach (var row in rows)
            {
                if (row == null) continue;
                var key = keySelector(row);
                if (string.IsNullOrEmpty(key))
                {
                    Debug.LogWarning($"[StaticData:{TableName}] 略過空主鍵資料列。");
                    continue;
                }

                if (_byId.ContainsKey(key))
                {
                    Debug.LogWarning($"[StaticData:{TableName}] 重複的主鍵 \"{key}\"，後者將覆寫前者。");
                    _byId[key] = row;
                }
                else
                {
                    _byId.Add(key, row);
                    _keys.Add(key);
                }
                _rows.Add(row);
            }
        }

        public bool Contains(string id)
        {
            return !string.IsNullOrEmpty(id) && _byId.ContainsKey(id);
        }

        public bool TryGet(string id, out TRow row)
        {
            if (string.IsNullOrEmpty(id))
            {
                row = null;
                return false;
            }
            return _byId.TryGetValue(id, out row);
        }

        public TRow Get(string id)
        {
            if (TryGet(id, out var row))
                return row;

            Debug.LogError($"[StaticData:{TableName}] 找不到主鍵 \"{id}\"。");
            return null;
        }

        public TRow GetOrDefault(string id)
        {
            return TryGet(id, out var row) ? row : null;
        }
    }

    /// <summary>
    /// 複合鍵分組靜態資料表基底類別（例如 buildingId + level、storyId + stepOrder），自動依子鍵排序各分組
    /// </summary>
    public class StaticDataGroupedTable<TRow, TSubKey> where TRow : class where TSubKey : IComparable<TSubKey>
    {
        private static readonly IReadOnlyList<TRow> EmptyList = Array.Empty<TRow>();

        private readonly List<TRow> _rows;
        private readonly Dictionary<string, List<TRow>> _groups;
        private readonly Dictionary<string, Dictionary<TSubKey, TRow>> _lookup;

        public string TableName { get; }
        public string Version { get; }
        public int Count => _rows.Count;
        public IReadOnlyList<TRow> Rows => _rows;
        public IEnumerable<string> GroupKeys => _groups.Keys;

        public StaticDataGroupedTable(
            string tableName,
            string version,
            IEnumerable<TRow> rows,
            Func<TRow, string> groupKeySelector,
            Func<TRow, TSubKey> subKeySelector)
        {
            TableName = tableName ?? string.Empty;
            Version = version ?? string.Empty;
            _rows = new List<TRow>();
            _groups = new Dictionary<string, List<TRow>>(StringComparer.Ordinal);
            _lookup = new Dictionary<string, Dictionary<TSubKey, TRow>>(StringComparer.Ordinal);

            if (rows == null) return;

            foreach (var row in rows)
            {
                if (row == null) continue;
                var groupId = groupKeySelector(row);
                if (string.IsNullOrEmpty(groupId))
                {
                    Debug.LogWarning($"[StaticData:{TableName}] 略過空分組主鍵資料列。");
                    continue;
                }

                var subKey = subKeySelector(row);
                _rows.Add(row);

                if (!_groups.TryGetValue(groupId, out var groupList))
                {
                    groupList = new List<TRow>();
                    _groups.Add(groupId, groupList);
                    _lookup.Add(groupId, new Dictionary<TSubKey, TRow>());
                }

                var subMap = _lookup[groupId];
                if (subMap.ContainsKey(subKey))
                {
                    Debug.LogWarning($"[StaticData:{TableName}] 重複的複合鍵 ({groupId}, {subKey})，後者將覆寫前者。");
                    subMap[subKey] = row;
                }
                else
                {
                    subMap.Add(subKey, row);
                }

                groupList.Add(row);
            }

            foreach (var pair in _groups)
            {
                pair.Value.Sort((a, b) => subKeySelector(a).CompareTo(subKeySelector(b)));
            }
        }

        public bool HasGroup(string groupId)
        {
            return !string.IsNullOrEmpty(groupId) && _groups.ContainsKey(groupId);
        }

        public IReadOnlyList<TRow> GetGroup(string groupId)
        {
            if (!string.IsNullOrEmpty(groupId) && _groups.TryGetValue(groupId, out var list))
                return list;
            return EmptyList;
        }

        public bool TryGet(string groupId, TSubKey subKey, out TRow row)
        {
            if (!string.IsNullOrEmpty(groupId) &&
                _lookup.TryGetValue(groupId, out var subMap) &&
                subMap.TryGetValue(subKey, out row))
            {
                return true;
            }
            row = null;
            return false;
        }

        public TRow Get(string groupId, TSubKey subKey)
        {
            if (TryGet(groupId, subKey, out var row))
                return row;

            Debug.LogError($"[StaticData:{TableName}] 找不到複合鍵 ({groupId}, {subKey})。");
            return null;
        }

        public TRow GetOrDefault(string groupId, TSubKey subKey)
        {
            return TryGet(groupId, subKey, out var row) ? row : null;
        }
    }
}
