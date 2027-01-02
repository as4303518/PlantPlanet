using UnityEngine;

namespace Common.Support
{
    /// <summary>
    /// 池化物件生命週期介面（對應 UnityEngine.Pool.ObjectPool 的取用、歸還與銷毀事件）
    /// </summary>
    public interface IPoolable
    {
        /// <summary>
        /// 從物件池借出時呼叫
        /// </summary>
        void OnRent();

        /// <summary>
        /// 歸還回物件池時呼叫（停止動畫、取消 Token、解除事件訂閱）
        /// </summary>
        void OnReturn();

        /// <summary>
        /// 超過容量上限或物件池釋放、即將 Destroy 前呼叫
        /// </summary>
        void OnPoolDestroy();
    }

    /// <summary>
    /// 池化物件持有的歸還控制介面（讓物件直接 O(1) 歸還至所屬物件池，不依賴全域查找）
    /// </summary>
    public interface IPoolHandle
    {
        bool IsDisposed { get; }
        void Return(Component instance);
    }

    /// <summary>
    /// 供 PoolScopeBase 統一管理與釋放的抽象物件池介面
    /// </summary>
    public interface IManagedPool : System.IDisposable
    {
        string PoolName { get; }
        int CountActive { get; }
        int CountInactive { get; }
        int CountAll { get; }
        void Prewarm();
        void ReturnAllActive();
        void ClearIdle();
    }
}
