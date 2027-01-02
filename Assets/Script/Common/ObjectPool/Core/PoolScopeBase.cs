using System;
using System.Collections.Generic;
using UnityEngine;

namespace Common.Support
{
    /// <summary>
    /// 物件池作用域管理基底（CommonUIPool、CommonFXPool、LevelObjectPool 皆繼承此類）。
    /// 統一管理所有註冊的 ComponentPool，提供一鍵回收、閒置清理與完整釋放。
    /// </summary>
    public abstract class PoolScopeBase : MonoBehaviour
    {
        private readonly List<IManagedPool> managedPools = new List<IManagedPool>();
        private bool isInitialized;
        private bool isDisposed;

        public bool IsInitialized => isInitialized;
        public bool IsDisposed => isDisposed;
        public IReadOnlyList<IManagedPool> ManagedPools => managedPools;

        protected virtual void Awake()
        {
            EnsureInitialized();
        }

        /// <summary>
        /// 確保此作用域的物件池已完成初始化（支援延遲初始化，避免 Awake 順序依賴）
        /// </summary>
        public void EnsureInitialized()
        {
            if (isInitialized || isDisposed) return;
            isInitialized = true;
            InitializePools();
        }

        /// <summary>
        /// 子類實作：在此註冊所有需要的 ComponentPool
        /// </summary>
        protected abstract void InitializePools();

        /// <summary>
        /// 建立並註冊一個受控的 ComponentPool&lt;T&gt;（自動建立專屬子收納節點）
        /// </summary>
        protected ComponentPool<T> RegisterPool<T>(
            string poolName,
            PoolEntryConfig<T> config,
            Transform rootParent = null,
            Action<T> onRent = null,
            Action<T> onReturn = null) where T : Component
        {
            if (!config.HasPrefab)
                return null;

            Transform parent = rootParent != null ? rootParent : transform;
            string nodeName = $"Pool_{poolName}";

            GameObject subRoot = parent is RectTransform
                ? new GameObject(nodeName, typeof(RectTransform))
                : new GameObject(nodeName);
            subRoot.transform.SetParent(parent, false);

            var pool = new ComponentPool<T>(
                config,
                subRoot.transform,
                poolName,
                ownsPoolRoot: true,
                onRent: onRent,
                onReturn: onReturn);

            managedPools.Add(pool);
            pool.Prewarm();
            return pool;
        }

        /// <summary>
        /// 一鍵將此作用域內所有使用中的物件安全歸還回池（適合重開關卡或切換星球）
        /// </summary>
        public void ReturnAllActive()
        {
            for (int i = managedPools.Count - 1; i >= 0; i--)
            {
                managedPools[i]?.ReturnAllActive();
            }
        }

        /// <summary>
        /// 僅清理所有閒置中的池化物件（適合切場景或低記憶體時幫常駐池瘦身）
        /// </summary>
        public void ClearAllIdle()
        {
            for (int i = managedPools.Count - 1; i >= 0; i--)
            {
                managedPools[i]?.ClearIdle();
            }
        }

        /// <summary>
        /// 徹底釋放此作用域下的全部物件池（先收回所有 Active，再 Clear 銷毀）
        /// </summary>
        public virtual void DisposeAll()
        {
            if (isDisposed) return;
            isDisposed = true;

            for (int i = managedPools.Count - 1; i >= 0; i--)
            {
                managedPools[i]?.Dispose();
            }
            managedPools.Clear();
        }

        protected virtual void OnDestroy()
        {
            DisposeAll();
        }
    }
}
