using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace PlantPlanet.Common
{
    /// <summary>
    /// 物件池 物件的interface
    /// </summary>
    public interface IPoolObject
    {
       /* /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        public UniTask Init(T t) ;*/

        /// <summary>
        /// 結束後的狀態
        /// </summary>
        /// <returns></returns>
        public  void EndState();


        /// <summary>
        /// 釋放
        /// 取消訂閱事件，暫停CancellationTokenSource,防止記憶體洩漏的事情
        /// </summary>
        /// <returns></returns>
        public UniTask Release();

    }
}