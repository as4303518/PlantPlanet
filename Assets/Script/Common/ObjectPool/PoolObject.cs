using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Common.Support
{

    public abstract class PoolObject : MonoBehaviour, IPoolObject
    {
        /// <summary>
        /// 所屬物件池類型（由 ObjectPoolManager 生成時設定）
        /// </summary>
        public PoolObjectType PoolType { get; internal set; } = PoolObjectType.None;

        /// <summary>
        /// 目前是否已在物件池內（防重複歸還）
        /// </summary>
        public bool IsInPool { get; internal set; }

        /// <summary>
        /// 歸還物件池時的清理鉤子，子類可覆寫取消訂閱事件、停掉動畫與計時器
        /// </summary>
        protected virtual void Dispose() { }

        /// <summary>
        /// 設定結束後的狀態
        /// </summary>
        public virtual void EndState()
        {
            Dispose();
            gameObject.SetActive(false);
        }

        /// <summary>
        /// 釋放
        /// </summary>
        /// <returns></returns>
        public virtual async UniTask Release()
        {
            await UniTask.Yield();
            if (this != null && gameObject != null)
                Destroy(gameObject);
        }
    }

}
