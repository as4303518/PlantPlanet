using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Pool;

namespace Common.Support
{

    public class PoolObject : MonoBehaviour, IPoolObject
    {
        /// <summary>
        /// 設定結束後的狀態
        /// </summary>
        public void EndState()
        {
            gameObject.SetActive(false);
        }

        /// <summary>
        /// 釋放
        /// </summary>
        /// <returns></returns>
        public async UniTask Release()
        {
            await UniTask.Yield();
            Destroy(gameObject);
        }



    }
}
