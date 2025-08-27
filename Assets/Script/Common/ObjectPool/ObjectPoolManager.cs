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

            disuseObjectPool= new Dictionary<PoolObjectClearKind, PoolObjectType[]>() 
            {
                {  PoolObjectClearKind.Game,new PoolObjectType[]{ PoolObjectType.Piece_} }
            };

            //InitializePools();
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

        public PoolObject Spawn(PoolObjectType type)
        {
            if (!poolDictionary.ContainsKey(type))
            {
                poolDictionary.Add(type, new Queue<PoolObject>());
            }
            if (poolDictionary[type].Count == 0)
            {
                var tarSp = prefabManager.GetType().GetField(type.ToString() + "Prefab", DefaultBindingFlags).GetValue(prefabManager) as PoolObject;
                PoolObject newObj = Instantiate(tarSp).GetComponent<PoolObject>();
                //newObj.SetActive(false);
                poolDictionary[type].Enqueue(newObj);
            }

            PoolObject obj = poolDictionary[type].Dequeue();

            return obj;
        }
        /// <summary>
        /// 返回物件池
        /// </summary>
        /// <param name="type"></param>
        /// <param name="obj"></param>
        public void ReturnToPool(PoolObjectType type, PoolObject obj)
        {
            if (!poolDictionary.ContainsKey(type))
            {
                Debug.LogWarning($"No pool for type {type}. Destroying object.");
                Destroy(obj);
                return;
            }

            if (obj.GetComponent<PoolObject>()) 
                obj.GetComponent<PoolObject>()?.EndState();
            else 
            obj.gameObject.SetActive(false);
            obj.transform.SetParent(transform);
            poolDictionary[type].Enqueue(obj);
        }

        /// <summary>
        /// 清理部分物件池釋放
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public async UniTask ClearPool(PoolObjectClearKind kind ) 
        {

            var objArray = disuseObjectPool[kind];
            List<UniTask> tasks = new List<UniTask>();
            for (int i=0;i<objArray.Length;i++)
            {
                var tarObjType=objArray[i];
                var tarEnumObj=poolDictionary[tarObjType];

                for (int a = 0; a < tarEnumObj.Count; a++)
                {
                    var tarObj=tarEnumObj.Dequeue();

                    if(tarObj.GetComponent<PoolObject>())
                    tasks.Add(tarObj.GetComponent<PoolObject>().Release());
                    else
                    Destroy(tarObj);
                }
                    poolDictionary[tarObjType].Clear();
            }

            await UniTask.WhenAll(tasks);
        }
        #endregion

       

    }//------class
    #region enum

    /// <summary>
    /// 池子分類(因為同樣的type也會有不同的material,所以打算用enum去區分比較快)
    /// </summary>
    public enum PoolObjectType
    {
        /// <summary>
        /// 無
        /// </summary>
        None,
        /// <summary>
        /// 星球
        /// </summary>
        Planet,
        /// <summary>
        /// 任務人
        /// </summary>
        Npc,
        /// <summary>
        /// 土地
        /// </summary>
        Piece_,
        /// <summary>
        /// 建造中的模型特效
        /// </summary>
        BuildingConstruction,
        /// <summary>
        /// 提示文字
        /// </summary>
        TipPopup,
        /// <summary>
        /// 遮罩UI版本
        /// </summary>
        MaskUI,
        /// <summary>
        /// obj版本
        /// </summary>
        MaskObj,
        /// <summary>
        /// (生產，製造)建築
        /// </summary>
        ProductionArch,
        /// <summary>
        /// 消耗 建築
        /// </summary>
        ConsumeArch,
        /// <summary>
        /// 提升(士氣，速度，產能)建築
        /// </summary>
        ImproveArch,
        /// <summary>
        /// (增加人口,銷售,儲存,裝飾，其他特殊開面板)建築
        /// </summary>
        StoreArch,
        /// <summary>
        /// 材料cell
        /// </summary>
        IngredientCellBackground150
    }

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
    #endregion

}//----- namespace