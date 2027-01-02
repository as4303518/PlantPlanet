using Common.Support;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 顯示建築倉庫
    /// </summary>
    public class InventoryWindow : MonoBehaviour
    {
        /// <summary>
        /// 顯示道具數量的事件
        /// </summary>
        public event Action<Dictionary<IngredientKind, int>> OnDisplayItemCount;

        [SerializeField]
        private TextMeshProUGUI archNameText;
        /// <summary>
        /// 篩選道具條件
        /// </summary>
        [SerializeField]
        private TMP_Dropdown filterDropDown;
        /// <summary>
        /// 材料cell顯示母物件
        /// </summary>
        [SerializeField]
        private RectTransform ingredientCellContent;

        /// <summary>
        /// 菜單按鈕
        /// </summary>
        [SerializeField]
        private CustomButton emnuToggleBtn;

        /// <summary>
        /// 設定全體cell 上鎖
        /// </summary>
        [SerializeField]
        private CustomButton lockAtAllBtn;
        /// <summary>
        /// 設定全體cell 不上鎖
        /// </summary>
        [SerializeField]
        private CustomButton unLockAtAllBtn;
        /// <summary>
        /// 設定全體cell 搬運
        /// </summary>
        [SerializeField]
        private CustomButton transportAllBtn;
        /// <summary>
        /// 設定全體cell 不搬運
        /// </summary>
        [SerializeField]
        private CustomButton untransportAtAllBtn;

        #region data & prefab
        /// <summary>
        /// 材料cell
        /// </summary>
        [SerializeField]
        private GameObject cellPrefab;
        /// <summary>
        /// 建築數據
        /// </summary>
        private InventoryArchitectureData archData;

        private ComponentPool<StoreCell> storeCellPool;

        private ComponentPool<StoreCell> GetStoreCellPool()
        {
            if (storeCellPool == null || storeCellPool.IsDisposed)
            {
                storeCellPool = ComponentPool<StoreCell>.CreateLocal(
                    cellPrefab,
                    transform,
                    "StoreCell",
                    defaultCapacity: 8,
                    maxSize: 32,
                    onReturn: cell =>
                    {
                        cell.Dispose();
                        if (archData != null && archData.Inventory != null)
                            archData.Inventory.OnInventoryUpdate -= cell.UpdateCountState;
                    });
            }
            return storeCellPool;
        }

        #endregion


        public async UniTask Init(InventoryArchitectureData _data) 
        {
            archData= _data;
            await UpdateUI();
        }

        private async UniTask UpdateUI()
        {
            List<UniTask>list=new List<UniTask>();
            list.Add(archData.Kind.eTranslate(str => archNameText.text = str));
            list.Add(CreateCell());
            //設置篩選功能的文字
            
           await UniTask.WhenAll(list);

        }

        /// <summary>
        /// 生成cell物件
        /// </summary>
        /// <returns></returns>
        private async UniTask CreateCell() 
        {
            var pool = GetStoreCellPool();
            if (pool == null) return;
            pool.ReturnAllActive();

            List<UniTask> list = new List<UniTask>();
            var activeCells = new List<StoreCell>(archData.ingredientStateList.Count);
            var kindList = archData.ingredientStateList.Keys.ToArray();
            for (int i = 0; i < archData.ingredientStateList.Count; i++) 
            {
                var data = archData.ingredientStateList[kindList[i]];
                var cell = pool.Rent(ingredientCellContent, active: false, resetLocalTransform: true);
                if (cell == null) continue;

                activeCells.Add(cell);
                list.Add(cell.Init(
                      data,
                      new StoreCell.StoreCellFunc()
                      {
                          setLockCb = archData.SetIngredientLockState,
                          setTransportCb = archData.SetIngredientTransportState,
                      }
                      ));
                archData.Inventory.OnInventoryUpdate += cell.UpdateCountState;
            }
            await UniTask.WhenAll(list);
            for (int i = 0; i < activeCells.Count; i++)
            {
                if (activeCells[i] != null)
                    activeCells[i].gameObject.SetActive(true);
            }
        }
        /// <summary>
        /// 設置所有道具的鎖定狀態
        /// </summary>
        /// <param name="_switch"></param>
        private void SetLockIngredientAtAll(bool _switch) 
        {
            archData.SetLockIngredientAtAll(_switch);
            ingredientCellContent.EveryChild<StoreCell>(c => c.SetLockState(_switch));
        }
        /// <summary>
        /// 設定所有道具的
        /// </summary>
        /// <param name="_switch"></param>
        private void SetTransportIngredientAtAll(bool _switch)
        {
            archData.SetLockIngredientAtAll(_switch);
            ingredientCellContent.EveryChild<StoreCell>(c => c.SetLockState(_switch));
        }
        /// <summary>
        /// 處置
        /// </summary>
        private void Dispose() 
        {
            storeCellPool?.ReturnAllActive();
        }

        private void OnDestroy()
        {
            storeCellPool?.Dispose();
            storeCellPool = null;
        }


        /// <summary>
        /// 篩選材料顯示
        /// </summary>
        private enum FilterIngredientDisplay 
        {
            /// <summary>
            /// 數量多到少
            /// </summary>
            CountFromMostToLeast,
            /// <summary>
            /// 數量少到多
            /// </summary>
            CountFromLeastToMost,
            /// <summary>
            /// 材料等級從大到小
            /// </summary>
            IngredientLevelFromLargeToSmall,
            /// <summary>
            /// 材料等級從小到大
            /// </summary>
            IngredientLevelFromSmallToLarge,
        }

    }//-----------class

}//---------namespace