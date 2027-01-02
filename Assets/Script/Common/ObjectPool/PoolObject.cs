using UnityEngine;

namespace Common.Support
{
    /// <summary>
    /// 池化物件基底類別：實作 IPoolable 並持有自身歸屬的 IPoolHandle，
    /// 呼叫 ReturnToPool() 時可直接 O(1) 歸還至所屬的 UnityEngine.Pool 物件池。
    /// </summary>
    public abstract class PoolObject : MonoBehaviour, IPoolable
    {
        private IPoolHandle poolHandle;

        /// <summary>
        /// 目前是否已在物件池內（防重複歸還）
        /// </summary>
        public bool IsInPool { get; internal set; }

        /// <summary>
        /// 是否已由某個 ComponentPool 綁定管理
        /// </summary>
        public bool HasPoolHandle => poolHandle != null;

        internal void BindPoolHandle(IPoolHandle handle)
        {
            poolHandle = handle;
        }

        /// <summary>
        /// 將自身歸還回所屬物件池（若池已釋放則安全銷毀）
        /// </summary>
        public void ReturnToPool()
        {
            if (this == null || IsInPool) return;

            if (poolHandle != null)
            {
                poolHandle.Return(this);
            }
            else
            {
                Dispose();
                gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 從物件池借出時的重置鉤子（子類可選擇性覆寫）
        /// </summary>
        protected virtual void OnRentFromPool() { }

        /// <summary>
        /// 歸還物件池時的清理鉤子（子類覆寫：取消訂閱事件、停掉動畫與計時器）
        /// </summary>
        protected virtual void Dispose() { }

        /// <summary>
        /// 超過池上限或池釋放、即將 Destroy 前的額外清理鉤子
        /// </summary>
        protected virtual void OnDestroyedByPool() { }

        void IPoolable.OnRent() => OnRentFromPool();

        void IPoolable.OnReturn() => Dispose();

        void IPoolable.OnPoolDestroy()
        {
            if (!IsInPool)
                Dispose();
            OnDestroyedByPool();
        }
    }
}
