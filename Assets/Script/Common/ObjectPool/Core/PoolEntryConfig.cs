using System;
using UnityEngine;

namespace Common.Support
{
    /// <summary>
    /// 單一 Prefab 物件池的序列化設定（供 ScriptableObject Catalog 配置容量與預熱數）
    /// </summary>
    [Serializable]
    public struct PoolEntryConfig<T> where T : Component
    {
        public T prefab;

        [Min(1)]
        public int defaultCapacity;

        [Min(1)]
        public int maxSize;

        [Min(0)]
        public int prewarmCount;

        public bool collectionCheck;

        public bool HasPrefab => prefab != null;

        public PoolEntryConfig(
            T prefab,
            int defaultCapacity = 4,
            int maxSize = 32,
            int prewarmCount = 0,
            bool collectionCheck = true)
        {
            this.prefab = prefab;
            this.defaultCapacity = Mathf.Max(1, defaultCapacity);
            this.maxSize = Mathf.Max(this.defaultCapacity, maxSize);
            this.prewarmCount = Mathf.Clamp(prewarmCount, 0, this.maxSize);
            this.collectionCheck = collectionCheck;
        }
    }
}
