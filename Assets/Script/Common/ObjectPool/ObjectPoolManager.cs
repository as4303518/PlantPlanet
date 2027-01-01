using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;

namespace Common.Support
{
    public class ObjectPoolManager : SingletonMonoBehaviour<ObjectPoolManager>
    {
        public static BindingFlags DefaultBindingFlags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        /// <summary>
        /// 物件池
        /// </summary>
        [Header("Pool Settings")]
        private Dictionary<PoolObjectType, Queue<PoolObject>> poolDictionary;
        /// <summary>
        /// Prefab 快取表（啟動時建立一次，避免執行期重複反射）
        /// </summary>
        private Dictionary<PoolObjectType, PoolObject> prefabLookup;
        /// <summary>
        /// 根據string來釋放poolDictionary對應的gameobject
        /// </summary>
        private Dictionary<PoolObjectClearKind, PoolObjectType[]> disuseObjectPool;

        #region prefab
        /// <summary>
        /// 物件池的prefab
        /// </summary>
        [SerializeField]
        private PoolObjectPrefabs prefabManager;
        #endregion

        protected override void Init()
        {
            poolDictionary = new Dictionary<PoolObjectType, Queue<PoolObject>>();
            prefabLookup = new Dictionary<PoolObjectType, PoolObject>();

            disuseObjectPool = new Dictionary<PoolObjectClearKind, PoolObjectType[]>()
            {
                { PoolObjectClearKind.Game, new PoolObjectType[] { PoolObjectType.Piece_ } }
            };

            BuildPrefabLookup();
            //InitializePools();
        }

        private void BuildPrefabLookup()
        {
            if (prefabManager == null)
            {
                Debug.LogError("[ObjectPoolManager] prefabManager 未指派！");
                return;
            }

            var prefabType = prefabManager.GetType();
            foreach (PoolObjectType type in Enum.GetValues(typeof(PoolObjectType)))
            {
                if (type == PoolObjectType.None) continue;

                var field = prefabType.GetField(type.ToString() + "Prefab", DefaultBindingFlags);
                if (field == null) continue;

                if (field.GetValue(prefabManager) is PoolObject prefab && prefab != null)
                {
                    prefabLookup[type] = prefab;
                }
            }
        }
        #region public function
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

        public PoolObject Spawn(PoolObjectType type, bool active = false)
        {
            if (type == PoolObjectType.None)
            {
                Debug.LogError("[ObjectPoolManager] 無法生成 PoolObjectType.None");
                return null;
            }

            if (!poolDictionary.TryGetValue(type, out var queue))
            {
                queue = new Queue<PoolObject>();
                poolDictionary.Add(type, queue);
            }

            while (queue.Count > 0)
            {
                PoolObject pooledObj = queue.Dequeue();
                if (pooledObj == null) continue;

                pooledObj.IsInPool = false;
                pooledObj.gameObject.SetActive(active);
                return pooledObj;
            }

            if (!prefabLookup.TryGetValue(type, out var tarSp) || tarSp == null)
            {
                Debug.LogError($"[ObjectPoolManager] 找不到 {type} 對應的 Prefab（請檢查 PoolObjectPrefabsManager）");
                return null;
            }

            PoolObject newObj = Instantiate(tarSp);
            newObj.PoolType = type;
            newObj.IsInPool = false;
            newObj.gameObject.SetActive(active);
            return newObj;
        }
        /// <summary>
        /// 返回物件池
        /// </summary>
        /// <param name="type"></param>
        /// <param name="obj"></param>
        public void ReturnToPool(PoolObjectType type, PoolObject obj)
        {
            if (obj == null) return;
            if (obj.IsInPool) return;

            if (type == PoolObjectType.None)
            {
                Debug.LogError($"[ObjectPoolManager] 歸還物件失敗，PoolObjectType 為 None => {obj.name}");
                return;
            }

            if (!poolDictionary.TryGetValue(type, out var queue))
            {
                queue = new Queue<PoolObject>();
                poolDictionary.Add(type, queue);
            }

            obj.PoolType = type;
            obj.IsInPool = true;
            obj.EndState();
            obj.transform.SetParent(transform, false);
            queue.Enqueue(obj);
        }

        /// <summary>
        /// 清理部分物件池釋放
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public async UniTask ClearPool(PoolObjectClearKind kind)
        {
            if (!disuseObjectPool.TryGetValue(kind, out var objArray)) return;

            List<UniTask> tasks = new List<UniTask>();
            for (int i = 0; i < objArray.Length; i++)
            {
                var tarObjType = objArray[i];
                if (!poolDictionary.TryGetValue(tarObjType, out var tarEnumObj)) continue;

                while (tarEnumObj.Count > 0)
                {
                    var tarObj = tarEnumObj.Dequeue();
                    if (tarObj == null) continue;

                    tasks.Add(tarObj.Release());
                }
            }

            await UniTask.WhenAll(tasks);
        }
        #endregion

       

    }//------class

    /// <summary>
    /// 池子分類(因為同樣的type也會有不同的material,所以打算用enum去區分比較快)
    /// </summary>
    public enum PoolObjectClearKind
    {
        /// <summary>
        /// 遊戲類物件
        /// </summary>
        Game
    }

}//----- namespace