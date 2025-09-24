using Common.StaticExpansion;
using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using PlantPlanet.Expansion;
using PlantPlanet.User;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 建築資訊彈窗
    /// </summary>
    public class ArchitectureInfoPopup : BasePopup
    {
        /// <summary>
        /// 標題文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI titleText;
        /// <summary>
        /// 等級文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI levelText;
        /// <summary>
        /// 建築名稱
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI archNameText;
        /// <summary>
        /// 縮寫文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI abbreviationText;
        /// <summary>
        /// 縮寫按鈕
        /// </summary>
        [SerializeField]
        private CustomButton abbreviationBtn;
        /// <summary>
        /// 詳細介紹母物件
        /// </summary>
        [SerializeField]
        private Transform introductionParent;
        /// <summary>
        /// 詳細介紹文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI introductionText;

        /// <summary>
        /// 建築資訊母物件
        /// </summary>
        [SerializeField]
        private Transform archInfoContent;
        /// <summary>
        /// 普遍的母物件 銷毀 升級
        /// </summary>
        [Header("BottomGroup")]
        
        [SerializeField]
        private Transform universalParent;

        [SerializeField]
        private CustomButton destoryBtn;

        [SerializeField]
        private ConditionCustomButton levelBtn;

        /// <summary>
        /// 加仔母物件 取消建造 調整工人數等
        /// </summary>
        [SerializeField]
        private Transform loadBarParent;
        /// <summary>
        /// 加載圖片
        /// </summary>
        [SerializeField]
        private Image loadBar;

        /// <summary>
        /// 剩餘可用人數
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI remainPopulationText;

        /// <summary>
        /// 時間顯示文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI timeText;
        /// <summary>
        /// 目前派遣工人數量
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI countText;
        /// <summary>
        /// 增加按鈕
        /// </summary>
        [SerializeField]
        private CustomButton addBtn;
        /// <summary>
        /// 減少按鈕
        /// </summary>
        [SerializeField]
        private CustomButton reduceBtn;


        /// <summary>
        /// 能力介紹cell
        /// </summary>
        [SerializeField]
        private GameObject archInfoCellPrefab;

        private ArchitectureInfoPopupFunc mFunc;

        public async UniTask Init(ArchitectureInfoPopupFunc _func) 
        {
            mFunc = _func;
            await UpdateUI();
            SetButtonSetting();
        }

        private void SetButtonSetting() 
        {
            ButtonDispose();
            OnClickAbbreviation(MUser.mUserData.isAbbreviation);
            abbreviationBtn.onClick.AddListener(() => OnClickAbbreviation(!MUser.mUserData.isAbbreviation));

        }

        private async UniTask UpdateUI()
        {
            List<UniTask> list = new List<UniTask>();
            var arch = mFunc.land.GetCurArchitectureObject;

            if (MUser.mUserData.isAbbreviation)
                introductionParent.gameObject.SetActive(false);
            else
                introductionParent.gameObject.SetActive(true);

            if (arch.Kind.GetArchitectureType() == ArchitectureType.Decorate)
            {
                universalParent.gameObject.SetActive(false);
                loadBarParent.gameObject.SetActive(false);
            }
            else if(mFunc.calc==null)
            {
                universalParent.gameObject.SetActive(true);
                loadBarParent.gameObject.SetActive(false);
                list.Add(UICodeName.Destory.eTranslate(str => destoryBtn.SetChildBtnText(str)));
                list.Add( levelBtn.JudgeCondition(new ConditionCustomButton.ConditionCustomButtonFunc
                    (
                    ()=>mFunc.land.curArchitectureObj.Level<mFunc.land.curArchitectureObj.Kind.MaxLevel(),
                    "BlueSquare",
                    UICodeName.LevelUp,
                    "DarkGarySquare",
                     UICodeName.AchieveMaxLevel
                    )));
             //   list.Add(UICodeName.LevelUp.eTranslate(str => levelBtn.SetChildBtnText(str)));
            }
            else
            {
                universalParent.gameObject.SetActive(false);
                loadBarParent.gameObject.SetActive(true);
                mFunc.calc.OnDisplayProgress += DisplayTime;
                list.Add(UpdateCanAssignPopulationText());
            }

            list.Add(UICodeName.ArchitectureInfoPopup.eTranslate(str => titleText.text = str));
            list.Add(UICodeName.IntorduceAbbreviation.eTranslate(str => abbreviationText.text = str));
            levelText.text = "LV:" + arch.Level;
            list.Add(arch.Kind.eTranslate(str => archNameText.text = str));

            list.Add(arch.Kind.eTranslate(str => introductionText.text = str,  TranslateOfCsvExpansion.ArchitectureKindArticleStyle.Illustrate));
            list.Add(DisplayContent());

            await UniTask.WhenAll(list);
        }
        /// <summary>
        /// 更新可分派人數
        /// </summary>
        private async UniTask UpdateCanAssignPopulationText() 
        {
            countText.text = mFunc.workerCount.ToString();
            await UICodeName.RemainingAvailablePopuplation.eTranslate(str => 
           remainPopulationText.text = str + MainGameManager.Instance.workerManager.GetWorkerStateCount(WorkerState.Idle));
        }

        /// <summary>
        /// 顯示內容
        /// </summary>
        /// <returns></returns>
        private async UniTask DisplayContent() 
        {
            var arch = mFunc.land.GetCurArchitectureObject;
            List<UniTask> list = new List<UniTask>();
            ArchitectureInfoCell.ArchitectureInfoCellFunc[] dataList=new ArchitectureInfoCell.ArchitectureInfoCellFunc[0];

            var extraInfo = arch.Kind.GetArchitectureType() switch
            {
                ArchitectureType.ImproveMorale => arch.Kind.GetInfo().extraAdditions,
                ArchitectureType.ImproveSpeed => arch.Kind.GetInfo().extraAdditions,
                ArchitectureType.ImproveProduct => arch.Kind.GetInfo().extraAdditions,
                _ =>null
            };

            switch (arch.Kind.GetArchitectureType()) 
            {
                case ArchitectureType.Production:
                case ArchitectureType.Fabrication:
                    dataList = new ArchitectureInfoCell.ArchitectureInfoCellFunc[2];

                    list.Add( LoadProductionIngredient(arch.Kind.GetArchitectureProduceList(arch.Kind.MaxLevel())
                        .Select(v => v.productIngredient).ToArray(), 
                        str => dataList[0]=new ArchitectureInfoCell.ArchitectureInfoCellFunc()
                        {
                             abbreviation=str,
                             content=str,
                        }));

                    list.Add(LoadProductionIngredient(arch.Kind.GetArchitectureProduceList(arch.Kind.MaxLevel())
                        .Select(v => v.consumeExchange).ToArray(),
                        str => dataList[1] = new ArchitectureInfoCell.ArchitectureInfoCellFunc()
                        {
                            abbreviation = str,
                            content = str,
                        }));


                    break;
                case ArchitectureType.Consume:
                case ArchitectureType.Sale:
                case ArchitectureType.Store:
                    dataList = new ArchitectureInfoCell.ArchitectureInfoCellFunc[1];
                    list.Add(arch.Kind.eTranslate(str => dataList[0] = new ArchitectureInfoCell.ArchitectureInfoCellFunc() 
                    {
                     abbreviation=str,
                     content=str,
                    }, TranslateOfCsvExpansion.ArchitectureKindArticleStyle.Effect));


                    break;
                case ArchitectureType.ImproveProduct:
                case ArchitectureType.ImproveMorale:
                case ArchitectureType.ImproveSpeed:
                    dataList = new ArchitectureInfoCell.ArchitectureInfoCellFunc[extraInfo.Length];
                    var valueList=((ImproveArch)arch).GetEffectValueArray();

                    for(int i=0;i<extraInfo.Length;i++)
                        list.Add(LoadImproveArch(extraInfo[i], valueList[i].value,data => dataList[i]=data ));
                    break;
            }

            await UniTask.WhenAll(list);

            CreateArchinfoCell(dataList);

        }

        /// <summary>
        /// 加載生產材料
        /// </summary>
        /// <param name="productIngredient"></param>
        /// <returns></returns>
        private async UniTask LoadProductionIngredient(List<VolumeAndCount>[] productIngredient,Action<string> cb ) 
        {
            List<UniTask> list = new List<UniTask>();
            string[] strArr = new string[0];
            StringBuilder build = new StringBuilder();
            
            var productList = productIngredient.Select(v => v.Select(c => c.kind).ToArray()).ToArray();

            int count = 0;
            for (int i = 0; i < productList.Length; i++) 
                count += productList[i].Length;

            strArr = new string[count + 2];
            strArr[0] = EmjioOfResources.Emjio.Effect.GetIngredientEmjio();
            list.Add(UICodeName.Production.eTranslate(str => strArr[1] = str));

            for (int i = 0; i < productList.Length; i++)
                for (int a = 0; a < productList[i].Length; a++)
                    list.Add(productList[i][a].eTranslate(str => strArr[i + 2] = str));

            await UniTask.WhenAll(list);
            for (int i = 0; i < strArr.Length; i++)build.Append(strArr[i]);
            cb(build.ToString());

        }

        /// <summary>
        /// 加載提升建築物的介紹
        /// </summary>
        /// <param name="data"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        private async UniTask LoadImproveArch(ExtraAddition data ,float totalValue,Action<ArchitectureInfoCell.ArchitectureInfoCellFunc> cb) 
        {
            List<UniTask> list=new List<UniTask>();
            StringBuilder builder = new StringBuilder();
            string [] strArr=new string[2];
            string detail = "";
            string _abbreviation= "";

            list.Add( data.Introduce(mFunc.land.GetCurArchitectureObject.Level,str=>detail=str));

            list.Add(UICodeName.Total.eTranslate(str => strArr[0] = str));
            list.Add(data.addType.eTranslate(str => strArr[1] = str));

            await UniTask.WhenAll(list);

            for(int i=0;i<strArr.Length;i++)builder.Append(strArr[i]);
            builder.Append(totalValue);

            detail+= builder.ToString(); 

            _abbreviation =builder.ToString();
            //builder.Append()
            cb(new ArchitectureInfoCell.ArchitectureInfoCellFunc() 
            {
                 content=detail,
                  abbreviation=_abbreviation
            });
            //詳細的寫在Extraaddition
        //簡介的寫在這裡
        
        }

        /// <summary>
        /// 生成info cell
        /// </summary>
        /// <param name="dataArr"></param>
        private void CreateArchinfoCell(params ArchitectureInfoCell.ArchitectureInfoCellFunc[] dataArr ) 
        {
            for (int i=0;i<dataArr.Length;i++) 
            {
                var data=dataArr[i];
                GameObject sp = null;
                if (i +1< archInfoContent.childCount)
                    sp = archInfoContent.GetChild(i+1).gameObject;
                else
                    sp = Instantiate(archInfoCellPrefab);

                sp.transform.SetParentAndInit(archInfoContent);
                sp.SetActive(true);
                sp.GetComponent<ArchitectureInfoCell>().Init(data, MUser.mUserData.isAbbreviation);
            }
        
        }

        /// <summary>
        /// 是否縮寫按鈕
        /// 主要變化在提升效果功能的建築
        /// </summary>
        /// <param name="_switch"></param>
        private void OnClickAbbreviation(bool _switch) 
        {
            MUser.mUserData.isAbbreviation = _switch;
            string reserveBtnPath = MUser.mUserData.isAbbreviation ? "OnBtn" : "OffBtn";
            abbreviationBtn.SetBtnImg(reserveBtnPath);
            introductionParent.gameObject.SetActive(!_switch);
            archInfoContent.EveryChild<ArchitectureInfoCell>(c => c.SetDisplayText(_switch));

        }

        private void OnClickAddBtn() 
        {
            if (mFunc.buildMaxPopulation <= mFunc.workerCount()) return;
            mFunc.addBuildWorkerCb?.Invoke();
        }
        private void OnClickRecudeBtn()
        {
            if ( mFunc.workerCount()<=0) return;
            mFunc.reduceBuildWorkerCb?.Invoke();
        }

        private void OnClickLevelUpBtn() 
        {
            mFunc.levelUpCb?.Invoke();
        }
        private void OnClickDestoryBtn()
        {
            mFunc.destoryCb?.Invoke();
        }

        private void DisplayTime(string time,float percent) 
        {
            timeText.text = time;
            loadBar.fillAmount = percent;
        
        }

        protected override void ButtonDispose()
        {
            levelBtn.onClick.RemoveAllListeners();
            destoryBtn.onClick.RemoveAllListeners();
            addBtn.onClick.RemoveAllListeners();
            reduceBtn.onClick.RemoveAllListeners();

        }


        protected override void Dispose()
        {
            archInfoContent.SetActiveChildObj(false);
            mFunc.calc.OnDisplayProgress -= DisplayTime;
        }

        public struct ArchitectureInfoPopupFunc 
        {
            /// <summary>
            /// 點選的土地
            ///  含建築 種類 等級 土地種類  跟土地的判斷等
            /// </summary>
            public PieceLand land;
            #region building state
            /// <summary>
            /// 進度條
            /// </summary>
            public CalculateTime calc;
            /// <summary>
            /// 建造人口上限
            /// </summary>
            public int buildMaxPopulation;

            /// <summary>
            /// 工人數量
            /// </summary>
            public Func<int> workerCount;

            /// <summary>
            /// 增加建築工人
            /// </summary>
            public Action addBuildWorkerCb;
            /// <summary>
            /// 減少建築工人
            /// </summary>
            public Action reduceBuildWorkerCb;
            #endregion


            #region 升級狀態
            /// <summary>
            /// 升級建築
            /// </summary>
            public Func<UniTask> levelUpCb;
            /// <summary>
            /// 銷毀建築
            /// </summary>
            public Action destoryCb;
            #endregion
        }


    }//--------class
}//-----------namespace
