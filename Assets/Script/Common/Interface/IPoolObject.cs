using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace PlantPlanet.Common
{
    /// <summary>
    /// 物件池 物件的interface
    /// </summary>
    public interface IPoolObject<T>  
    {
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        public UniTask Init(T t) ;

        /// <summary>
        /// 結束狀態
        /// </summary>
        /// <returns></returns>
        public UniTask EndState();




    }
}