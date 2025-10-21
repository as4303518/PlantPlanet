using Common.Support;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 顯示建築倉庫的cell
    /// </summary>
    public class StoreCell : MonoBehaviour
    {
        /// <summary>
        /// 道具名稱
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI ingredientNameText;
        /// <summary>
        /// 道具數量
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI ingredientCountText;


        [SerializeField]
        private IngredientCellBackground ingredientCell;

        /// <summary>
        /// 留道具(搬運工人也不搬)
        /// </summary>
        [SerializeField]
        private CustomButton lockBtn;
        /// <summary>
        /// 可搬運(生產者也自動會搬)
        /// </summary>
        [SerializeField]
        private CustomButton transportBtn;

        private StoreCellData aData;

        private StoreCellFunc mFunc;


        public async UniTask Init(StoreCellFunc _func,StoreCellData _data) 
        {
            aData = _data;
            mFunc = _func;
            await UpdateUI();
            SetButtonSetting();
        }
        private async UniTask UpdateUI() 
        {
            List<UniTask> list = new List<UniTask>();

            mFunc.invArchData.Inventory.OnInventoryUpdate += UpdateCountState;

            list.Add(ingredientCell.Init(new IngredientCell.IngredientCellFunc() { IngredKind=aData.kind }));
            
            await UniTask.WhenAll(list);
        }
        /// <summary>
        /// 設定按鈕
        /// </summary>
        private void SetButtonSetting() 
        {
            ButtonDispose();
            SetLockState(aData.isLock);
            SetTransportState(aData.canTransport);
            lockBtn.onClick.AddListener(() => SetLockState(!aData.isLock));
            transportBtn.onClick.AddListener(() => SetTransportState(!aData.canTransport));
        }
        /// <summary>
        /// 更新數量顯示
        /// </summary>
        /// <param name="store"></param>
        private void UpdateCountState(Dictionary<IngredientKind, int> store) 
        {

            if (store.ContainsKey(aData.kind))
                ingredientCountText.text = store[aData.kind].ToString();
            else
                ingredientCountText.text = "0";
        }
        /// <summary>
        /// 設置材料上鎖狀態按鈕
        /// </summary>
        /// <param name="_switch"></param>
        private void SetLockState(bool _switch) 
        {
            var spr = _switch ? "GreenSquare" : "PinkSquare";
            lockBtn.SetBtnImg(spr).Forget();
            mFunc.setLockCb(_switch);
        }
        private void SetTransportState(bool _switch)
        {
            var spr = _switch ? "GreenSquare" : "PinkSquare";
            lockBtn.SetBtnImg(spr).Forget();
            mFunc.setTransportCb(_switch);
        }

        public void Dispose()
        {
            ButtonDispose();
            mFunc.invArchData.Inventory.OnInventoryUpdate -= UpdateCountState;
            gameObject.SetActive(false);
        }

        private void ButtonDispose() 
        {
            lockBtn.onClick.RemoveAllListeners();
            transportBtn.onClick.RemoveAllListeners();
        
        }

        public struct StoreCellFunc 
        {
            /// <summary>
            /// 設置上鎖狀態
            /// </summary>
            public Action<bool> setLockCb;
            /// <summary>
            /// 設置搬運狀態
            /// </summary>
            public Action<bool> setTransportCb;
            /// <summary>
            /// 倉庫建築數據
            /// </summary>
            public InventoryArchitectureData invArchData;

        }
        /// <summary>
        /// 數據
        /// </summary>
        public struct StoreCellData
        {
            /// <summary>
            /// 材料種類
            /// </summary>
            public IngredientKind kind;
            /// <summary>
            /// 是否上鎖
            /// </summary>
            public bool isLock;
            /// <summary>
            /// 需搬運搬運
            /// </summary>
            public bool canTransport;


        }

    }
}
