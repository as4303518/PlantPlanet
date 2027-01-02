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
using TMPro.Examples;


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
        private CustomButton architectureImgBtn;


        /// <summary>
        /// 建築類型按鈕陣列(方便找建築)
        /// </summary>
        [SerializeField]
        private CustomButton[] architectureTypeListBtn;

        /// <summary>
        /// 確認按鈕(建造建築)
        /// </summary>
        [SerializeField]
        private CustomButton confirmBtn;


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
        /// 建築類型Prefab
        /// </summary>
        [SerializeField]
        private GameObject architectureImagePrefab;

        private ComponentPool<Button> terrainCellPool;
        private ComponentPool<ConsumeRequireCell> consumeRequirePool;
        private ComponentPool<ArchitectureVisualCell> archVisualPool;

        private ComponentPool<Button> GetTerrainCellPool()
        {
            if (terrainCellPool == null || terrainCellPool.IsDisposed)
            {
                terrainCellPool = ComponentPool<Button>.CreateLocal(
                    terrainPrefab,
                    transform,
                    "TerrainLogoBtn",
                    defaultCapacity: 6,
                    maxSize: 16,
                    onReturn: btn => btn.onClick.RemoveAllListeners());
            }
            return terrainCellPool;
        }

        private ComponentPool<ConsumeRequireCell> GetConsumeRequirePool()
        {
            if (consumeRequirePool == null || consumeRequirePool.IsDisposed)
            {
                consumeRequirePool = ComponentPool<ConsumeRequireCell>.CreateLocal(
                    architectureBuildConsumePrefab,
                    transform,
                    "ConsumeRequireCell",
                    defaultCapacity: 6,
                    maxSize: 24);
            }
            return consumeRequirePool;
        }

        private ComponentPool<ArchitectureVisualCell> GetArchVisualPool()
        {
            if (archVisualPool == null || archVisualPool.IsDisposed)
            {
                archVisualPool = ComponentPool<ArchitectureVisualCell>.CreateLocal(
                    architectureImagePrefab,
                    transform,
                    "ArchitectureVisualCell",
                    defaultCapacity: 12,
                    maxSize: 48,
                    onReturn: cell => cell.Dispose());
            }
            return archVisualPool;
        }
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
            architectureScrollRect.horizontalNormalizedPosition = 0;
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

            OnClickArchitectureTypeTab(architectureTypeListBtn[0].gameObject,false);

        }
        /// <summary>
        /// 設定按鈕功能
        /// </summary>
        private void SetButtonSetting()
        {
            ButtonDispose();
            filterBtn.onClick.AddListener(() => OnClickCloseBtn().Forget());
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

            kind.Translate(str=> architectureNameText.text=str);
            archInfo.type.Translate(str=> architectureTypeText.text=str);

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

            //顯示建築材料（共用 UI 池 IngredientCell_100）
            var ingreds = archInfo.GetArchitectureIngredientFunction();

            foreach (var ingred in ingreds) 
            {
                if (CommonUIPool.Instance == null) break;
                var cell = CommonUIPool.Instance.RentIngredientCell100(functionListParent, active: true);
                if (cell == null) continue;
                tasks.Add(cell.Init(new IngredientCell.IngredientCellFunc()
                {
                    archType = ingred.Item1,
                    IngredKind = ingred.Item2,
                    againClickTime = 1,
                    cbKind = IngredientCell.IngredientCellFunc.IngredientCellCbKind.TipPopup
                }));
            }

            await UniTask.WhenAll(tasks);
            tasks.Clear();

        }
        /// <summary>
        /// 顯示地形名稱提示文字
        /// </summary>
        private void OnClickTerrainTextFunction(GameObject obj,TerrainKind kind)
        {

            string mDisplayStr = "";
            kind.Translate(str => mDisplayStr = str);
            var func=new TipText.TipTextFunc()
            {
                 direction= TipText.Direction.Down,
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
            var pool = GetArchVisualPool();
            if (pool == null) return;

            foreach (var _kind in mFunc.appearArchitectureList)
            {
                var cell = pool.Rent(architectureParent, active: true, resetLocalTransform: true);
                if (cell == null) continue;

                Material mat = null;
                if (!mFunc.unlockArchitectureList.Contains(_kind))
                    mat = Instantiate(grayMat);

                tasks.Add(cell.Init(new ArchitectureVisualCell.ArchitectureVisualCellFunc()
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
            var pool = GetTerrainCellPool();
            if (pool == null) return;

            var btn = pool.Rent(canBuildTerrainParent, active: true, resetLocalTransform: true);
            if (btn == null) return;

            Sprite terrainSpr = null;
            await terrain.GetTerrainSpr(res => { terrainSpr = res; });
            if (btn == null || !btn.gameObject.activeInHierarchy) return;

            btn.GetComponent<Image>().sprite = terrainSpr;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => { 
                OnClickTerrainTextFunction(btn.gameObject, terrain);
            });
        }


        /// <summary>
        /// 生成建造建築消耗的prefab
        /// </summary>
        /// <param name="terrain"></param>
        /// <returns></returns>
        private async UniTask LoadArchitectureConsumeRes(VolumeAndCount consume)
        {
            var pool = GetConsumeRequirePool();
            if (pool == null) return;

            var cell = pool.Rent(architectureBuildConsumeParent, active: true, resetLocalTransform: true);
            if (cell == null) return;

            string curCountText = MUser.mUserData.GetIngredientCount(consume.kind).ToString();
            string countText = consume.count.ToString() + "/" + curCountText;
            await cell.Init(new ConsumeRequireCell.ConsumeRequireCellFunc()
            {
                kind = consume.kind,
                countCalc = countText,
                textColor = Color.white
            });
        }

        /// <summary>
        /// 回收子物件(隨點選的建築變化)
        /// </summary>
        private void ClearParent()
        {
            terrainCellPool?.ReturnAllActive();
            consumeRequirePool?.ReturnAllActive();
            functionListParent.AllChildsReturnToPool();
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

            for (byte level = 1; level <= dic.Count; level++)
            {
                var pac = dic[level].productionAndConsumptionList;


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
        private void OnClickArchitectureTypeTab(GameObject tab, bool tween = true)
        {
            //token.ThrowIfCancellationRequested();
            string tabName=tab.name;
            var tabEnum = (TabName)Enum.Parse(typeof(TabName), tabName);


            for (int i=0;i<architectureParent.childCount;i++) 
            { 
                var tarArch=architectureParent.GetChild(i).GetComponent<ArchitectureVisualCell>();
                var archType = tarArch.GetCellArchitectureKind.GetArchitectureType();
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
            OnClickSwitchBlockColor(tab.GetComponent<RectTransform>(),tween).Forget();
        }

        /// <summary>
        /// 建築類別背景板塊位移token
        /// </summary>
        private Tween switchMoveToken=null;

        /// <summary>
        /// 移動背景色塊
        /// </summary>
        private async UniTask OnClickSwitchBlockColor(RectTransform tarTransform,bool tween=true)
        {
            if (tween)
            {
                switchMoveToken?.Kill();
                switchMoveToken = tabsSwitchBlockColors.DOMove(tarTransform.position, 0.2f);
                await switchMoveToken.AsyncWaitForCompletion();
            }
            else
            {
                switchMoveToken?.Kill();
                tabsSwitchBlockColors.position=tarTransform.position;
            }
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
            var fixedData = curArchKind.GetInfo();
            if (fixedData.canBuildTerrain.Contains( TerrainKind.All)|| fixedData.canBuildTerrain.Contains(mFunc.land.landType))
            {
                mFunc.land.CreateBuildingConstruction(false, curArchKind, 1).Forget();
                OnClickCloseBtn().Forget();
            }
            else
            {
                TipManager.Instance.Release(UICodeName.NotAvailableBuildLand);
            }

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

        protected override void Dispose()
        {
            switchMoveToken?.Kill();
            switchMoveToken = null;
            ButtonDispose();
            curArchKind = ArchitectureKind.None;
            ClearParent();
        }

        private void OnDestroy()
        {
            switchMoveToken?.Kill();
            terrainCellPool?.Dispose();
            terrainCellPool = null;
            consumeRequirePool?.Dispose();
            consumeRequirePool = null;
            archVisualPool?.Dispose();
            archVisualPool = null;
            functionListParent.AllChildsReturnToPool();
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

        #endregion


    }


}//----------PlantPlanet.Game
