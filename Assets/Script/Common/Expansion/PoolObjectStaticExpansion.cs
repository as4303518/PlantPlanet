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
        /// <param name="type"></param>
        /// <param name="obj"></param>
        public static void ReturnToPool(this PoolObject obj)
        {
            string[] enumArr = Enum.GetNames(typeof(PoolObjectType));
            PoolObjectType mPoolObjectType = PoolObjectType.None;

            for (int i = 0; i < enumArr.Length; i++)
            {
                var tarEnum = enumArr[i];
                if (obj.name.Length < tarEnum.Length) continue;
                /*Debug.Log("測試1=>" + tarEnum);
                Debug.Log("測試2=>"+ obj.name.Substring(0, tarEnum.Length));*/
                if (obj.name.Substring(0, tarEnum.Length) == tarEnum)
                {
                    mPoolObjectType = (PoolObjectType)Enum.Parse(typeof(PoolObjectType), tarEnum);
                    break;
                }
            }

            if (mPoolObjectType == PoolObjectType.None)
            {
                Debug.LogError("Cant Find ObjPoolType=>" + obj.name);
                return;
            }

            Debug.Log("測試1=>"+mPoolObjectType);
            Debug.Log("測試2=>" +obj.name);

              ObjectPoolManager.Instance.ReturnToPool(mPoolObjectType, obj);


        }

        /// <summary>
        /// 返回物件池
        /// </summary>
        /// <param name="type"></param>
        /// <param name="obj"></param>
        public static void AllChildsReturnToPool(this Transform parent)
        {
            if (parent.childCount <= 0) return;

            var list=parent.GetComponentsInChildren<PoolObject>();
            for (int i=0;i<list.Length;i++) 
            {
                var obj = list[i];
                obj.ReturnToPool();
            }

        }

        /// <summary>
        /// 生成
        /// </summary>
        /// <param name="type"></param>
        /// <param name="obj"></param>
        public static PoolObject Spawn(this MonoBehaviour obj, PoolObjectType tarObjEnum)
        {
            try
            {
                return ObjectPoolManager.Instance.Spawn(tarObjEnum);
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
