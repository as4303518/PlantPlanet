using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Common.Support
{
    public class ObjectPoolManager : SingletonMonoBehaviour<ObjectPoolManager>
    {
 
        /// <summary>
        /// 物件池
        /// </summary>
        [Header("Pool Settings")]
        private Dictionary<PoolObjectType, Queue<GameObject>> poolDictionary;
        /// <summary>
        /// 根據string來釋放poolDictionary對應的gameobject
        /// </summary>
        private Dictionary<string, PoolObjectType[]> disuseObjectPool;  

        #region prefab

        #endregion

        protected override void Init()
        {

            poolDictionary = new Dictionary<PoolObjectType, Queue<GameObject>>();

            disuseObjectPool= new Dictionary<string, PoolObjectType[]>() 
            {
                { "Game",new PoolObjectType[]{ PoolObjectType.Picec} }
            
            
            };
            //InitializePools();
        }

        void InitializePools()
        {
           /* foreach (var pool in pools)
            {
                Queue<GameObject> objectQueue = new Queue<GameObject>();

                for (int i = 0; i < pool.initialSize; i++)
                {
                    GameObject obj = Instantiate(pool.prefab);
                    obj.SetActive(false);
                    objectQueue.Enqueue(obj);
                }

                poolDictionary[pool.obj] = objectQueue;
                prefabLookup[pool.obj] = pool.prefab;
            }*/
        }

        public GameObject Spawn(PoolObjectType type, Vector3 position, Quaternion rotation)
        {
            if (!poolDictionary.ContainsKey(type))
            {
                Debug.LogWarning($"Pool of type {type} doesn't exist.");
                return null;
            }

            if (poolDictionary[type].Count == 0)
            {
                // Auto-expand pool
                GameObject newObj = Instantiate((GameObject)GetType().GetField(type.ToString()+"Prefab").GetValue(this));
                newObj.SetActive(false);
                poolDictionary[type].Enqueue(newObj);
            }

            GameObject obj = poolDictionary[type].Dequeue();
            obj.SetActive(true);
            obj.transform.position = position;
            obj.transform.rotation = rotation;

            return obj;
        }

        public void ReturnToPool(PoolObjectType type, GameObject obj)
        {
            if (!poolDictionary.ContainsKey(type))
            {
                Debug.LogWarning($"No pool for type {type}. Destroying object.");
                Destroy(obj);
                return;
            }

            obj.SetActive(false);
            poolDictionary[type].Enqueue(obj);
        }
        /// <summary>
        /// 池子分類(因為同樣的type也會有不同的material,所以打算用enum去區分比較快)
        /// </summary>
        public enum PoolObjectType
        {
            Npc,
            Picec,
            Architecture,
            /// <summary>
            /// 提示文字
            /// </summary>
            TipText
        }
    }//------class
}//----- namespace