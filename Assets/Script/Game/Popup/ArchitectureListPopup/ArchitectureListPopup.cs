using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using PlantPlanet.Support;
using PlantPlanet.Expansion;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using PlantPlanet.User;
using System;
using DG.Tweening;
using Unity.VisualScripting;
using Common.Support;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 建築列表
    /// </summary>
    public class ArchitectureListPopup : BasePopup
    {
        private BasePopupParam param=new BasePopupParam() 
        { 
             popupName= PopupName.ArchitectureListPopup
        };
        public override BasePopupParam Param { get { return param; } }
        #region UI
        //拿建築列表的靜態靜態資料
        /// <summary>
        /// 建築類型
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI architectureTypeText;
        /// <summary>
        /// 建築名稱
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI architectureNameText;

        /// <summary>
        /// 可建造地形母物件
        /// </summary>
        [SerializeField]
        private Transform canBuildTerrainParent;
        /// <summary>
        /// 建築建造所需消耗材料母物件
        /// </summary>
        [SerializeField]
        private Transform architectureBuildConsumeParent;
        /// <summary>
        /// 建築建造所需消耗材料母物件輪軸
        /// </summary>
        [SerializeField]
        private ScrollRect architectureBuildConsumeScrollRect;
        /// <summary>
        /// 介紹功能(生產及消耗)母物件
        /// </summary>
        [SerializeField]
        private Transform functionListParent;
        /// <summary>
        /// 介紹功能輪軸
        /// </summary>
        [SerializeField]
        private ScrollRect functionListScrollRect;

        /// <summary>
        /// 選擇建築(主要顯示)
        /// </summary>
        [SerializeField]
        private Transform architectureParent;
        /// <summary>
        /// 選擇建築(主要顯示)
        /// </summary>
        [SerializeField]
        private ScrollRect architectureScrollRect;

        /// <summary>
        /// tab標示色塊
        /// </summary>
        [SerializeField]
        private RectTransform tabsSwitchBlockColors;


        /// <summary>
        /// 主建築圖示按鈕(點擊開啟字典視窗)
        /// </summary>
        [SerializeField]
        private Button architectureImgBtn;


        /// <summary>
        /// 建築類型按鈕陣列(方便找建築)
        /// </summary>
        [SerializeField]
        private Button[] architectureTypeListBtn;

        /// <summary>
        /// 確認按鈕(建造建築)
        /// </summary>
        [SerializeField]
        private Button confirmBtn;


        #endregion

        #region prefab&coroutinue
        /// <summary>
        /// 可建造地形Prefab
        /// </summary>
        [SerializeField]
        private GameObject terrainPrefab;
        /// <summary>
        /// 建築建造所需消耗材料Prefab
        /// </summary>
        [SerializeField]
        private GameObject architectureBuildConsumePrefab;
        /// <summary>
        /// 介紹生產或者消耗Prefab
        /// </summary>
        [SerializeField]
        private GameObject introduceFunctionPrefab;

        /// <summary>
        /// 建築類型Prefab
        /// </summary>
        [SerializeField]
        private GameObject architectureImagePrefab;
        #endregion
        #region data類型
        private bool firstInit = true;

        /// <summary>
        /// 數據加載與方法
        /// </summary>
        private ArchitectureListPopupFunc mFunc = new ArchitectureListPopupFunc();
        /// <summary>
        /// 當前主要顯示的建築(避免重複加載)
        /// </summary>
        private ArchitectureKind curArchKind= ArchitectureKind.None;

        #endregion

        public  async  UniTask Init(ArchitectureListPopupFunc _Func) 
        {
            mFunc = _Func;
            await UpdateUI();
            SetButtonSetting();
            if (firstInit)
                firstInit = false;
        }
        /// <summary>
        /// 更新UI
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateUI()
        {
            switch (mFunc.gameMode) 
            {
            case GameMode.Task:
                    await UpdateUIForTaskMode();
                    break;
            case GameMode.HomeLand:
                    break;
                default:
                    Debug.LogError("not setting mode=>"+mFunc.gameMode);
                    break;
            }
        }
        /// <summary>
        /// 設定按鈕功能
        /// </summary>
        private void SetButtonSetting()
        {
            
            filterBtn.onClick.AddListener(OnClickCancelBtn);
            confirmBtn.onClick.AddListener(OnClickComfirmBtn);

            for (int i=0;i<architectureTypeListBtn.Length;i++) 
            { 
                var btn=architectureTypeListBtn[i];
                btn.onClick.AddListener(()=> { OnClickArchitectureTypeTab(btn.gameObject); });
            }

        }

        /// <summary>
        /// 任務模式的UI設定調整
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateUIForTaskMode() 
        {
            await BottomArchitecIcon();
            await SetArchitectureInfo(mFunc.appearArchitectureList[0]);
            gameObject.SetActive(true);
        }

        //Key=Assets/Application/Image/SpriteAtlas/IngredientSpriteAtlas.spriteatlasv2[Wood]
        //Assets/Application/Image/SpriteAtlas/IngredientSpriteAtlasSpriteAtlas.spriteatlasv2[Wood]

        /// <summary>
        /// 設置建築至主顯示
        /// </summary>
        /// <returns></returns>
        private async UniTask SetArchitectureInfo(ArchitectureKind kind)
        {
            if (curArchKind == kind) return;
            curArchKind = kind;
            List<UniTask> tasks=new List<UniTask>();
            var archInfo=ArchitectureFixedData.staticArchitectureDictionary[kind];

            // TranslateOfCsv.GetSpecifyValueOfCsvFile(kind.ToString(), AssetTextType.NameTable, SettingLanguage.TW, str => { architectureNameText.text = str; });
            // TranslateOfCsv.GetSpecifyValueOfCsvFile(archInfo.type.ToString(), AssetTextType.NameTable, SettingLanguage.TW, str => { architectureTypeText.text = str; });

            kind.ToString().Translate(str=> architectureNameText.text=str);
            archInfo.type.ToString().Translate(str=> architectureTypeText.text=str);

            await LoadArchitectureImg(kind);
            ClearParent();
            //設定  terrain  UI
            foreach (var terrain in archInfo.canBuildTerrain) 
            {
                tasks.Add(LoadTerrain(terrain));
            }
            await UniTask.WhenAll(tasks);
            tasks.Clear();

            //建設建築消耗的資源
            foreach (var vol in archInfo.buildAndExchangeCondition[mFunc.gameMode][1].levelUpConsume) 
            {
                tasks.Add(LoadArchitectureConsumeRes(vol));
            }

            await UniTask.WhenAll(tasks);
            tasks.Clear();

            //顯示建築材料
            var ingreds = GetArchitectureIngredientFunction(archInfo);

            foreach (var ingred in ingreds) 
            {
                string mDisplayStr = "";
                kind.ToString().Translate(str => mDisplayStr = str);
                var sp = Instantiate(introduceFunctionPrefab, functionListParent);
                    tasks.Add(sp.GetComponent<IngredientCell>().Init(new IngredientCell.IngredientCellFunc()
                    {
                        archType = ingred.Item1,
                        IngredKind = ingred.Item2,
                        againClickTime=1,
                       cbKind= IngredientCell.IngredientCellFunc.IngredientCellCbKind.TipPopup
                    }));
                //####introduceInfoCb會顯示材料名稱的小視窗
            }

            await UniTask.WhenAll(tasks);
            tasks.Clear();

        }
        /*
        /// <summary>
        /// 顯示材料名稱提示文字
        /// </summary>
        private TipPopup.TipPopupFunc DisplayIntroduceTextFunction(IngredientKind kind)
        {
            string mDisplayStr = "";
            kind.ToString().Translate(str => mDisplayStr=str);
            return new TipPopup.TipPopupFunc() 
            { 
             displayStr=mDisplayStr,
             whetherToScale=true,
             ease= Ease.OutElastic,
             duration=1
            };

        }
        */
        /// <summary>
        /// 顯示地形名稱提示文字
        /// </summary>
        private void OnClickTerrainTextFunction(GameObject obj,TerrainKind kind)
        {

            string mDisplayStr = "";
            kind.ToString().Translate(str => mDisplayStr = str);
            var func=new TipPopup.TipPopupFunc()
            {
                 direction= TipPopup.Direction.Down,
                distance=50,
                displayStr = mDisplayStr,
                whetherToScale = true,
                ease = Ease.OutElastic,
                duration = 1
            };

            obj.CreateTipPopup(func);

        }

        /// <summary>
        /// 執行下方建築列表的顯示
        /// </summary>
        /// <returns></returns>
        private async UniTask BottomArchitecIcon() 
        {
            if (!firstInit)return;

            List<UniTask> tasks = new List<UniTask>();
            Material grayMat = null;
            await LoadAssetManager.LoadAsset<Material>(ResourcesPath.MaterialPath + "Color/AdjustColorForShader.mat", res => { grayMat = res; });
            foreach (var _kind in mFunc.appearArchitectureList)
            {
                var sp = Instantiate(architectureImagePrefab, architectureParent);
                Material mat = null;

                if (!mFunc.unlockArchitectureList.Contains(_kind))
                    mat = Instantiate(grayMat);

                tasks.Add(sp.GetComponent<ArchitectureVisualCell>().Init(new ArchitectureVisualCell.ArchitectureVisualCellFunc()
                {
                    grayMat = mat,
                    kind = _kind,
                    ingredientArr = GetProbablyForKind(_kind),
                    clickArchitectureInfo = SetArchitectureInfo
                }));
            }
            await UniTask.WhenAll(tasks);

        }
        /// <summary>
        /// 加載主建築視覺圖
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        private async UniTask LoadArchitectureImg(ArchitectureKind kind)
        {
            Sprite archSpr = null;
            await kind.GetArchitectureSpr(res => { archSpr = res; });
            architectureImgBtn.GetComponent<Image>().sprite = archSpr;
        }

        /// <summary>
        /// 生成土地的prefab
        /// </summary>
        /// <param name="terrain"></param>
        /// <returns></returns>
        private async UniTask LoadTerrain(TerrainKind terrain)
        {
                Sprite terrainSpr = null;
                var sp = Instantiate(terrainPrefab, canBuildTerrainParent);
                await terrain.GetTerrainSpr(res => { terrainSpr = res; });
                sp.GetComponent<Image>().sprite = terrainSpr;
                var btn = sp.GetComponent<Button>();
                btn.onClick.AddListener(() => { 
                    OnClickTerrainTextFunction(sp, terrain);
                });
        }


        /// <summary>
        /// 生成建造建築消耗的prefab
        /// </summary>
        /// <param name="terrain"></param>
        /// <returns></returns>
        private async UniTask LoadArchitectureConsumeRes(VolumeAndCount consume)
        {
                var sp = Instantiate(architectureBuildConsumePrefab, architectureBuildConsumeParent);
                string curCountText = MUser.mUserData.GetIngredientCount(consume.kind).ToString();
                string countText = consume.count.ToString() + "/" + curCountText;
                 await  sp.GetComponent<ConsumeRequireCell>().Init(new ConsumeRequireCell.ConsumeRequireCellFunc()
                {
                    kind = consume.kind,
                    countCalc = countText,
                    textColor = Color.white
                });
        }
        /// <summary>
        /// 建築材料對應的功能
        /// </summary>
        /// <param name="archInfo"></param>
        /// <returns></returns>
        private List<(ArchitectureType,IngredientKind)> GetArchitectureIngredientFunction(ArchitectureInfo archInfo )
        {
            HashSet<(ArchitectureType, IngredientKind)> ingreds = new HashSet<(ArchitectureType, IngredientKind)>();

            if (archInfo.type == ArchitectureType.Fabrication || archInfo.type == ArchitectureType.Production)
            {
                foreach (var consume in archInfo.buildAndExchangeCondition[mFunc.gameMode].Values)

                    if(consume.productionAndConsumptionList!=null)
                    foreach (var pac in consume.productionAndConsumptionList)
                    {
                        foreach (var ing in pac.productIngredient.TidyListOutPutIngredientArr())
                         ingreds.Add((ArchitectureType.Production, ing));

                        if(pac.consumeExchange!=null)
                        foreach (var ing in pac.consumeExchange.TidyListOutPutIngredientArr())
                        ingreds.Add((ArchitectureType.Consume, ing));
                    }
            }
            else
            {
                ingreds.Add((archInfo.type,  IngredientKind.None));
            }
            var ingredLIst = ingreds.ToList();

            ingredLIst.Sort(
                (v1, v2) => {
                    if (v1.Item1== ArchitectureType.Consume) 
                    return 1;
                    return -1;
                });
            return ingredLIst;
        }

        /// <summary>
        /// 清空子物件(隨點選的建築變化)
        /// </summary>
        private void ClearParent()
        {
            canBuildTerrainParent.ClearChildObj();
            architectureBuildConsumeParent.ClearChildObj();
            functionListParent.ClearChildObj();
          //  architectureBuildConsumeScrollRect.normalizedPosition = Vector3.zero;
            architectureBuildConsumeScrollRect.verticalNormalizedPosition = 0;
            functionListScrollRect.normalizedPosition = Vector3.zero;

        }

        /// <summary>
        /// 獲取大致上的材料(簡介建築功能用)
        /// </summary>
        private IngredientKind[] GetProbablyForKind( ArchitectureKind kind) 
        { 
            List<IngredientKind> ingredients = new List<IngredientKind>();
            var dic = ArchitectureFixedData.staticArchitectureDictionary[kind].buildAndExchangeCondition[mFunc.gameMode];

            for (int level = 1; level <= dic.Count; level++)
            {
                var pac = dic[(uint)level].productionAndConsumptionList;


                if (pac == null) continue; 
                foreach (var consume in pac)
                {
                    foreach (var product in consume.productIngredient)
                    {
                        if (ingredients.Count >= 3) goto Done;
                        if (!ingredients.Contains(product.kind)) ingredients.Add(product.kind);
                    }
                }


               // if (ingredients.Count >= 3) break;
            }
            Done:
            return ingredients.ToArray();
        }
        /// <summary>
        /// 按下建築類型分類標籤
        /// </summary>
        private void OnClickArchitectureTypeTab(GameObject tab)
        {
            //token.ThrowIfCancellationRequested();
            string tabName=tab.name;
            var tabEnum = (TabName)Enum.Parse(typeof(TabName), tabName);


            for (int i=0;i<architectureParent.childCount;i++) 
            { 
                var tarArch=architectureParent.GetChild(i).GetComponent<ArchitectureVisualCell>();
                var archType = ArchitectureFixedData.GetArchitectureType(tarArch.GetCellArchitectureKind);
                switch (tabEnum) 
                {
                    case TabName.AllTab:
                        tarArch.gameObject.SetActive(true);
                        break;
                    case TabName.ProductTab:
                        if(archType ==  ArchitectureType.Production) 
                            tarArch.gameObject.SetActive(true);
                        else
                            tarArch.gameObject.SetActive(false);
                        break;
                    case TabName.FabricationTab:
                        if (archType == ArchitectureType.Fabrication)
                            tarArch.gameObject.SetActive(true);
                        else
                            tarArch.gameObject.SetActive(false);
                        break;
                    case TabName.StoreTab:
                        if (archType == ArchitectureType.Store|| archType == ArchitectureType.Sale)
                            tarArch.gameObject.SetActive(true);
                        else
                            tarArch.gameObject.SetActive(false);
                        break;
                    case TabName.ImproveTab:
                        if (archType == ArchitectureType.ImproveMorale|| archType == ArchitectureType.ImproveSpeed|| archType == ArchitectureType.ImproveProduct)
                            tarArch.gameObject.SetActive(true);
                        else
                            tarArch.gameObject.SetActive(false);
                        break;
                    case TabName.ConsumeTab:
                        if (archType == ArchitectureType.Consume)
                            tarArch.gameObject.SetActive(true);
                        else
                            tarArch.gameObject.SetActive(false);
                        break;
                    case TabName.DecorateTab:
                        if (archType == ArchitectureType.Decorate)
                            tarArch.gameObject.SetActive(true);
                        else
                            tarArch.gameObject.SetActive(false);
                        break;
                }
            }
            architectureScrollRect.horizontalNormalizedPosition = 0;
            OnClickSwitchBlockColor(tab.GetComponent<RectTransform>()).Forget();
        }

        /// <summary>
        /// 建築類別背景板塊位移token
        /// </summary>
        private Tween switchMoveToken=null;

        /// <summary>
        /// 移動背景色塊
        /// </summary>
        private async UniTask OnClickSwitchBlockColor(RectTransform tarTransform)
        {

            switchMoveToken?.Kill();
            switchMoveToken = tabsSwitchBlockColors.DOMove(tarTransform.position, 0.2f);
            await switchMoveToken.AsyncWaitForCompletion();
            /*await tabsSwitchBlockColors
            .DOMoveX(tarTransform.position.x, 1f)
            .OnUpdate(() => { Debug.Log("測試看看dotween" + qq); })
            .AsyncWaitForCompletion().AsUniTask()
            .AttachExternalCancellation(token);*/
        }
        /// <summary>
        /// 確認按鈕
        /// </summary>
        private void OnClickComfirmBtn()
        {
            ButtonDispose();
            mFunc.land.CreateBuildingConstruction(curArchKind,1);
            mFunc.closeBtnCB?.Invoke();
            gameObject.SetActive(false);
          //  Destroy(this.gameObject);
        }
        /// <summary>
        /// 關閉按鈕
        /// </summary>
        private void OnClickCancelBtn()
        {
            ButtonDispose();
            mFunc.closeBtnCB?.Invoke();
            gameObject.SetActive(false);
           // Destroy(this.gameObject);
        }

        protected override void ButtonDispose() 
        {
            filterBtn.onClick.RemoveAllListeners();
            confirmBtn.onClick.RemoveAllListeners();
            for (int i = 0; i < architectureTypeListBtn.Length; i++)
            {
                var btn = architectureTypeListBtn[i];
                btn.onClick.RemoveAllListeners();
            }
        }

        private enum TabName
        {
            AllTab,
            ProductTab,
            FabricationTab,
            ConsumeTab,
            StoreTab,
            ImproveTab,
            DecorateTab
        }


    }//--ArchitectureListPopup

   /// <summary>
   /// 建築陣列視窗的功能
   /// </summary>
    public struct ArchitectureListPopupFunc 
    {
        #region Common
        /// <summary>
        /// 玩家解鎖的建築
        /// </summary>
        public ArchitectureKind[] unlockArchitectureList;
        #endregion
        #region Task
        /// <summary>
        /// 此關卡規定出現的建築
        /// </summary>
        public ArchitectureKind[] appearArchitectureList;
        /// <summary>
        /// 遊戲模式
        /// </summary>
        public GameMode gameMode;
        /// <summary>
        /// 生成的土地位置
        /// </summary>
        public PieceLand land;
        /// <summary>
        /// 關閉按鈕
        /// </summary>
        public Action closeBtnCB;

        #endregion


    }


}//----------PlantPlanet.Game
