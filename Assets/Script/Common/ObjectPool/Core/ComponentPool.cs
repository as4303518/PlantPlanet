using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Common.Support
{
    /// <summary>
    /// 基於 UnityEngine.Pool.ObjectPool&lt;T&gt; 的強型別元件物件池。
    /// 內建 Active 實例追蹤、安全防重複歸還、Prewarm、ReturnAllActive、ClearIdle 與 Dispose 釋放。
    /// </summary>
    public sealed class ComponentPool<T> : IManagedPool, IPoolHandle where T : Component
    {
        private readonly T prefab;
        private readonly Transform poolRoot;
        private readonly bool ownsPoolRoot;
        private readonly ObjectPool<T> pool;
        private readonly HashSet<T> activeSet = new HashSet<T>();
        private readonly List<T> returnBuffer = new List<T>();
        private readonly Action<T> onRentCallback;
        private readonly Action<T> onReturnCallback;
        private readonly int defaultPrewarmCount;

        public string PoolName { get; }
        public bool IsDisposed { get; private set; }
        public int CountActive => activeSet.Count;
        public int CountInactive => IsDisposed ? 0 : pool.CountInactive;
        public int CountAll => CountActive + CountInactive;
        public IReadOnlyCollection<T> ActiveItems => activeSet;

        public ComponentPool(
            T prefab,
            Transform poolRoot,
            string poolName = null,
            int defaultCapacity = 4,
            int maxSize = 32,
            int prewarmCount = 0,
            bool collectionCheck = true,
            bool ownsPoolRoot = false,
            Action<T> onRent = null,
            Action<T> onReturn = null)
        {
            if (prefab == null)
                throw new ArgumentNullException(nameof(prefab), $"[ComponentPool<{typeof(T).Name}>] Prefab 不可為 null");

            this.prefab = prefab;
            this.poolRoot = poolRoot;
            this.ownsPoolRoot = ownsPoolRoot;
            this.onRentCallback = onRent;
            this.onReturnCallback = onReturn;

            int safeCapacity = Mathf.Max(1, defaultCapacity);
            int safeMaxSize = Mathf.Max(safeCapacity, maxSize);
            this.defaultPrewarmCount = Mathf.Clamp(prewarmCount, 0, safeMaxSize);
            PoolName = string.IsNullOrEmpty(poolName) ? prefab.name : poolName;

            pool = new ObjectPool<T>(
                createFunc: CreatePooledItem,
                actionOnGet: OnTakeFromPool,
                actionOnRelease: OnReturnedToPool,
                actionOnDestroy: OnDestroyPoolObject,
                collectionCheck: collectionCheck,
                defaultCapacity: safeCapacity,
                maxSize: safeMaxSize);
        }

        public ComponentPool(
            PoolEntryConfig<T> config,
            Transform poolRoot,
            string poolName = null,
            bool ownsPoolRoot = false,
            Action<T> onRent = null,
            Action<T> onReturn = null)
            : this(
                config.prefab,
                poolRoot,
                poolName,
                config.defaultCapacity,
                config.maxSize,
                config.prewarmCount,
                config.collectionCheck,
                ownsPoolRoot,
                onRent,
                onReturn)
        {
        }

        /// <summary>
        /// 依設定的 prewarmCount 預先建立物件
        /// </summary>
        public void Prewarm()
        {
            if (defaultPrewarmCount > 0)
                Prewarm(defaultPrewarmCount);
        }

        /// <summary>
        /// 預先建立指定數量的閒置物件放入池中
        /// </summary>
        public void Prewarm(int count)
        {
            if (IsDisposed || count <= 0) return;

            int toCreate = Mathf.Max(0, count - pool.CountInactive);
            if (toCreate <= 0) return;

            returnBuffer.Clear();
            for (int i = 0; i < toCreate; i++)
            {
                var item = pool.Get();
                if (item != null)
                    returnBuffer.Add(item);
            }

            for (int i = 0; i < returnBuffer.Count; i++)
            {
                Return(returnBuffer[i]);
            }
            returnBuffer.Clear();
        }

        /// <summary>
        /// 從物件池借出強型別元件
        /// </summary>
        public T Rent(Transform parent = null, bool active = true, bool resetLocalTransform = false)
        {
            if (IsDisposed)
            {
                Debug.LogError($"[ComponentPool:{PoolName}] 嘗試從已釋放的物件池借出物件。");
                return null;
            }

            T item = null;
            const int maxAttempts = 64;
            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                item = pool.Get();
                if (item != null) break;
            }

            if (item == null)
            {
                item = CreatePooledItem();
                OnTakeFromPool(item);
            }

            if (parent != null)
            {
                if (resetLocalTransform)
                    item.transform.SetParentAndInit(parent);
                else
                    item.transform.SetParent(parent, false);
            }

            if (item.gameObject.activeSelf != active)
                item.gameObject.SetActive(active);

            return item;
        }

        /// <summary>
        /// 歸還指定物件回池中（自動防重複歸還）
        /// </summary>
        public void Return(T item)
        {
            if (item == null) return;

            if (IsDisposed)
            {
                activeSet.Remove(item);
                if (item is IPoolable poolable)
                    poolable.OnPoolDestroy();
                UnityEngine.Object.Destroy(item.gameObject);
                return;
            }

            if (!activeSet.Contains(item)) return;

            pool.Release(item);
        }

        void IPoolHandle.Return(Component instance)
        {
            if (instance is T typed)
                Return(typed);
        }

        /// <summary>
        /// 將所有借出使用中的物件一鍵安全歸還
        /// </summary>
        public void ReturnAllActive()
        {
            if (activeSet.Count == 0) return;

            returnBuffer.Clear();
            foreach (var item in activeSet)
            {
                returnBuffer.Add(item);
            }

            for (int i = returnBuffer.Count - 1; i >= 0; i--)
            {
                var item = returnBuffer[i];
                if (item != null)
                    Return(item);
                else
                    activeSet.Remove(item);
            }

            returnBuffer.Clear();
        }

        /// <summary>
        /// 僅銷毀池內閒置中的物件以釋放記憶體（不影響場上使用中的物件）
        /// </summary>
        public void ClearIdle()
        {
            if (IsDisposed) return;
            pool.Clear();
        }

        /// <summary>
        /// 完整釋放：先回收所有 Active 物件，再清空銷毀池內所有實例
        /// </summary>
        public void Dispose()
        {
            if (IsDisposed) return;

            ReturnAllActive();
            IsDisposed = true;
            pool.Clear();
            activeSet.Clear();
            returnBuffer.Clear();

            if (ownsPoolRoot && poolRoot != null)
            {
                UnityEngine.Object.Destroy(poolRoot.gameObject);
            }
        }

        private T CreatePooledItem()
        {
            T item = UnityEngine.Object.Instantiate(prefab, poolRoot);
            item.gameObject.SetActive(false);

            if (item is PoolObject poolObj)
            {
                poolObj.BindPoolHandle(this);
                poolObj.IsInPool = true;
            }

            return item;
        }

        private void OnTakeFromPool(T item)
        {
            if (item == null) return;

            if (item is PoolObject poolObj)
                poolObj.IsInPool = false;

            activeSet.Add(item);

            if (item is IPoolable poolable)
                poolable.OnRent();

            onRentCallback?.Invoke(item);
        }

        private void OnReturnedToPool(T item)
        {
            activeSet.Remove(item);
            if (item == null) return;

            if (item is PoolObject poolObj)
                poolObj.IsInPool = true;

            if (item is IPoolable poolable)
                poolable.OnReturn();

            onReturnCallback?.Invoke(item);

            if (item.gameObject.activeSelf)
                item.gameObject.SetActive(false);

            if (poolRoot != null && item.transform.parent != poolRoot)
                item.transform.SetParent(poolRoot, false);
        }

        private void OnDestroyPoolObject(T item)
        {
            activeSet.Remove(item);
            if (item == null) return;

            if (item is IPoolable poolable)
                poolable.OnPoolDestroy();

            UnityEngine.Object.Destroy(item.gameObject);
        }

        /// <summary>
        /// 供 Popup 等元件建立局部專用池的便捷工廠方法（會在 host 下自動建立停用的收納容器）
        /// </summary>
        public static ComponentPool<T> CreateLocal(
            GameObject prefabObj,
            Transform host,
            string poolName = null,
            int defaultCapacity = 4,
            int maxSize = 32,
            Action<T> onRent = null,
            Action<T> onReturn = null)
        {
            if (prefabObj == null)
            {
                Debug.LogError($"[ComponentPool<{typeof(T).Name}>] CreateLocal 失敗：prefabObj 為 null");
                return null;
            }

            if (!prefabObj.TryGetComponent<T>(out var prefabComp))
            {
                Debug.LogError($"[ComponentPool<{typeof(T).Name}>] Prefab '{prefabObj.name}' 缺少元件 {typeof(T).Name}");
                return null;
            }

            return CreateLocal(prefabComp, host, poolName, defaultCapacity, maxSize, onRent, onReturn);
        }

        /// <summary>
        /// 供 Popup 等元件建立局部專用池的便捷工廠方法
        /// </summary>
        public static ComponentPool<T> CreateLocal(
            T prefabComp,
            Transform host,
            string poolName = null,
            int defaultCapacity = 4,
            int maxSize = 32,
            Action<T> onRent = null,
            Action<T> onReturn = null)
        {
            if (prefabComp == null)
            {
                Debug.LogError($"[ComponentPool<{typeof(T).Name}>] CreateLocal 失敗：prefabComp 為 null");
                return null;
            }

            string name = string.IsNullOrEmpty(poolName) ? $"LocalPool_{typeof(T).Name}" : poolName;
            GameObject rootObj = host is RectTransform
                ? new GameObject(name, typeof(RectTransform))
                : new GameObject(name);

            rootObj.SetActive(false);
            if (host != null)
                rootObj.transform.SetParent(host, false);

            return new ComponentPool<T>(
                prefabComp,
                rootObj.transform,
                name,
                defaultCapacity,
                maxSize,
                prewarmCount: 0,
                collectionCheck: true,
                ownsPoolRoot: true,
                onRent: onRent,
                onReturn: onReturn);
        }
    }
}
