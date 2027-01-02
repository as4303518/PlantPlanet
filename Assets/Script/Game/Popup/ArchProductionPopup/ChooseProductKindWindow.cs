using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PlantPlanet.Game
{
    public class ChooseProductKindWindow : MonoBehaviour
    {

        /// <summary>
        /// 標題文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI titleText;
        /// <summary>
        /// 背景關閉按鈕
        /// </summary>
        [SerializeField]
        private CustomButton filterBtn;
        /// <summary>
        /// 背景關閉按鈕
        /// </summary>
        [SerializeField]
        private Transform cellContent;



        private ChooseProductKindWindowFunc mFunc;

        public async UniTask Init(ChooseProductKindWindowFunc _func) 
        {
            gameObject.SetUICanvasGroup(0);
            ButtonDispose();
            mFunc = _func;
            await UpdateUI();
            await TweenIn();

            SetButtonSetting();
        }

        private async UniTask UpdateUI()
        {
            List<UniTask>list=new List<UniTask>();
            list.Add( UICodeName.PleaseSelectProduction.eTranslate(str => titleText.text = str));
            list.Add( CreateCells());

            await UniTask.WhenAll(list);
        }

        private void SetButtonSetting()
        {
            filterBtn.onClick.AddListener(OnClickCloseBtn);
        }

        private async UniTask CreateCells() 
        {
            cellContent.AllChildsReturnToPool();
            if (CommonUIPool.Instance == null) return;

            List<UniTask> list = new List<UniTask>();
            for (int i = 0; i < mFunc.pacList.Count; i++)
            {
                var data = mFunc.pacList[i];
                var cell = CommonUIPool.Instance.RentIngredientBg240(cellContent, active: true);
                if (cell == null) continue;

                list.Add(cell.Init(
                   new IngredientCell.IngredientCellFunc() 
                   { 
                     IngredKind=data.GetMainProductionProduct(),
                      count=0,
                      cbKind= IngredientCell.IngredientCellFunc.IngredientCellCbKind.Custom,
                      onClickCb=()=> 
                      { 
                          mFunc.onClickCell(data); 
                          OnClickCloseBtn();
                      },
                       againClickTime=0
                   }));
            }
            await UniTask.WhenAll(list);
        }
        private void OnClickCloseBtn()
        {
            Dispose();
            gameObject.SetActive(false);
        }


        private void Dispose() 
        { 
            cellContent.AllChildsReturnToPool();
        }

        private void OnDestroy()
        {
            cellContent.AllChildsReturnToPool();
        }

        private void ButtonDispose() 
        {
            filterBtn.onClick.RemoveAllListeners();
        }

        private async UniTask TweenIn() 
        {
            List<UniTask>list=new List<UniTask>();

            gameObject.SetUICanvasGroup(0);
            gameObject.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);

            list.Add( gameObject.eSetUICanvasGroup(1));
            list.Add(gameObject.transform.DOScale(1, 0.25f).ToUniTask());
            await UniTask.WhenAll(list);
        
        }


        public struct ChooseProductKindWindowFunc 
        {
            /// <summary>
            /// 顯示的材料
            /// </summary>
            public List<ProductionAndConsumption> pacList;
            /// <summary>
            /// 點擊cell時回傳
            /// </summary>
            public Func<ProductionAndConsumption,UniTask> onClickCell;
        
        
        }



    }
}
