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
        /// 設定結束後的狀態
        /// </summary>
        public virtual void EndState()
        {
          //  Dispose();
            gameObject.SetActive(false);
        }

     /*   protected virtual void Dispose() 
        {
            Debug.Log("Not setting Dispose");
        }*/

        /// <summary>
        /// 釋放
        /// </summary>
        /// <returns></returns>
        public virtual async UniTask Release()
        {
            await UniTask.Yield();
            Destroy(gameObject);
        }
    }

}
