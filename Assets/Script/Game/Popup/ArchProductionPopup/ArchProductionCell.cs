using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class ArchProductionCell : MonoBehaviour
{
    /// <summary>
    /// 雇傭人數
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI empolyerText = null;

    /// <summary>
    /// 資訊按鈕
    /// </summary>
    [SerializeField]
    private CustomButton infoBtn=null;

    /// <summary>
    /// 減按鈕
    /// </summary>
    [SerializeField]
    private CustomButton reduceBtn = null;
    /// <summary>
    /// 加按鈕
    /// </summary>
    [SerializeField]
    private CustomButton addBtn = null;


    #region prefab data parent
    /// <summary>
    /// cell母物件
    /// </summary>
    [SerializeField]
    private Transform cellParent;
    /// <summary>
    /// 方法
    /// </summary>
    private ArchPorductionCellFunc mFunc;
    #endregion
    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="_func"></param>
    /// <returns></returns>
    public async UniTask Init(ArchPorductionCellFunc  _func) 
    { 
        mFunc = _func;
        await UpdateUI();
        SetButtonSetting();
    }
    /// <summary>
    /// UI 更新
    /// </summary>
    /// <returns></returns>
    private async UniTask UpdateUI() 
    {
        UpdateEmpolyerText();
        await CreateCells();


    }
    /// <summary>
    /// 按鈕設定
    /// </summary>
    private void SetButtonSetting() 
    {
        DisposeBtn();
        addBtn.onClick.AddListener(OnClickAddButton);
        reduceBtn.onClick.AddListener(OnClickReduceButton);
        infoBtn.onClick.AddListener(OnClickInfoButton);


    }


    /// <summary>
    /// 更新生成cell
    /// </summary>
    /// <returns></returns>
    private async UniTask CreateCells() 
    {
        List<UniTask> list=new List<UniTask>();
        for (int i = 0; i < mFunc.condition.productIngredient.Count; i++) 
        {
            var curData = mFunc.condition.productIngredient[i];
            var sp = this.Spawn(PoolObjectType.IngredientCellBackground150);
            sp.transform.SetParentAndInit(cellParent);
           list.Add( sp.GetComponent<IngredientCellBackground>().Init(new IngredientCell.IngredientCellFunc(curData.kind, ArchitectureType.Production)));
        
        }
        for (int i = 0; i < mFunc.condition.consumeExchange.Count; i++)
        {
            var curData = mFunc.condition.consumeExchange[i];
            var sp = this.Spawn(PoolObjectType.IngredientCellBackground150);
            sp.transform.SetParentAndInit(cellParent);
            list.Add(sp.GetComponent<IngredientCellBackground>().Init(new IngredientCell.IngredientCellFunc(curData.kind, ArchitectureType.Consume)));

        }
        await UniTask.WhenAll(list); 
    }
    /// <summary>
    /// 按下+按鈕
    /// </summary>
    private void OnClickAddButton()
    {
        mFunc.SetWorkerToJobPositions(mFunc.curNum);
        UpdateEmpolyerText();

    }
    /// <summary>
    /// 按下- 按鈕
    /// </summary>
    private void OnClickReduceButton() 
    {
        mFunc.SetWorkerToIdle(mFunc.curNum);
        UpdateEmpolyerText();
    }
    /// <summary>
    /// 更新雇傭人數的顯示
    /// </summary>
    private void UpdateEmpolyerText() 
    {
        empolyerText.text = "" + mFunc.taskPosArr.Where(v => v == mFunc.curNum).Count();
    }
    /// <summary>
    /// 詳細資訊按鈕
    /// 生產與消耗與時間詳細資訊
    /// </summary>
    private void OnClickInfoButton()
    {
        mFunc.openInfoPopup();
    }
    /// <summary>
    /// 清除按鈕事件
    /// </summary>
    private void DisposeBtn() 
    { 
        addBtn.onClick.RemoveAllListeners();    
        reduceBtn.onClick.RemoveAllListeners();
        infoBtn.onClick.RemoveAllListeners();
    }

    /// <summary>
    /// 關閉彈窗時的節省cell資源方法
    /// </summary>
    public void CellDispose()
    {
        for (int i=0;i<cellParent.childCount;i++) 
            cellParent.GetChild(i).GetComponent<PoolObject>().ReturnToPool();
    }



    public struct ArchPorductionCellFunc 
    {

        /// <summary>
        /// 當前編號
        /// </summary>
        public byte curNum;
        /// <summary>
        /// 普通生產紀錄哪些人在甚麼崗位 ex: {2 4 4 }兩個人在排序4的崗位
        /// 農莊與農場 紀錄正在生產幾號商品 ex: 田地{2 4 4} 假如一個2是小麥，4是番茄，那就是一個小麥跟兩個番茄
        /// </summary>
        public List<byte> taskPosArr;

        /// <summary>
        /// 設置工作者到對應的工作崗位 
        /// </summary>
        public Action<byte> SetWorkerToJobPositions;

        /// <summary>
        /// 設置工作者休息閒置
        /// </summary>
        public Action<byte> SetWorkerToIdle;
        /// <summary>
        /// 開啟資訊彈窗
        /// </summary>
        public Action openInfoPopup;

        /// <summary>
        /// 生產與消耗的條件
        /// </summary>
        public ProductionAndConsumption condition;
    }




}
