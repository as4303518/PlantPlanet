using Common.Support;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Common.Support.ObjectPoolManager;

namespace Common.Support
{
    /// <summary>
    /// 額外方便執行的擴充方法
    /// </summary>
    public static class PoolObjectStaticExpansion
    {
        /// <summary>
        /// 返回物件池
        /// </summary>
        /// <param name="obj"></param>
        public static void ReturnToPool(this PoolObject obj)
        {
            if (obj == null) return;

            if (obj.PoolType == PoolObjectType.None)
            {
                Debug.LogError("PoolObject 未設定 PoolType（可能非由物件池生成）=>" + obj.name);
                return;
            }

            if (ObjectPoolManager.Instance == null) return;

            ObjectPoolManager.Instance.ReturnToPool(obj.PoolType, obj);
        }

        /// <summary>
        /// 將直接子物件中的 PoolObject 返回物件池（包含隱藏中的子物件，不誤抓自身與多層孫物件）
        /// </summary>
        /// <param name="parent"></param>
        public static void AllChildsReturnToPool(this Transform parent)
        {
            if (parent == null || parent.childCount <= 0) return;

            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                if (parent.GetChild(i).TryGetComponent<PoolObject>(out var poolObj))
                {
                    poolObj.ReturnToPool();
                }
            }
        }

        /// <summary>
        /// 生成
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="tarObjEnum"></param>
        /// <param name="active"></param>
        public static PoolObject Spawn(this MonoBehaviour obj, PoolObjectType tarObjEnum, bool active = false)
        {
            try
            {
                return ObjectPoolManager.Instance.Spawn(tarObjEnum, active);
            }
            catch (Exception e)
            {
                //可能找不到   ObjectPoolManager.Instance 沒看到實例
                Debug.LogError(e);
                return null;
            }
        }




    }//----------class PoolObjectStaticExpansion
}//----namespace
