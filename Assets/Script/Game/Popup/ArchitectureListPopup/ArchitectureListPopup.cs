using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using PlantPlanet.Support;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Threading.Tasks;
using UnityEditor;
using Support.Expansion;
using PlantPlanet.User;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 建築列表
    /// </summary>
    public class ArchitectureListPopup : BasePopup<ArchitectureListPopupFunc>
    {
        #region UI
        //拿建築列表的靜態靜態資料
        /// <summary>
        /// 建築類型
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI architectureType;
        /// <summary>
        /// 建築名稱
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI architectureName;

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
        /// 介紹功能(生產及消耗)母物件
        /// </summary>
        [SerializeField]
        private Transform functionListParent;

        /// <summary>
        /// 介紹功能(生產及消耗)母物件
        /// </summary>
        [SerializeField]
        private GameObject architectureTypeParent;

        /// <summary>
        /// 選擇建築(主要顯示)
        /// </summary>
        [SerializeField]
        private GameObject architectureParent;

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

        /// <summary>
        /// 取消按鈕(建造建築)
        /// </summary>
        [SerializeField]
        private Button cancelBtn;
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

        private ArchitectureListPopupFunc mFunc = new ArchitectureListPopupFunc();

        public override  async  UniTask Init(ArchitectureListPopupFunc _Func) 
        {
            mFunc = _Func;
            await UpdateUI();
        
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
        /// 任務模式的UI設定調整
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateUIForTaskMode() 
        {
            await BottomArchitecIcon();
        }
        /// <summary>
        /// 設置建築至
        /// </summary>
        /// <returns></returns>
        private async UniTask SetArchitectureInfo(ArchitectureKind kind)
        {
            List<Task> tasks=new List<Task>();
            ClearParent();
            Sprite archSpr = null;
            var archInfo=ArchitectureFixedData.staticArchitectureDictionary[kind];
            await LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.ImagePath + "Architecture/{0}.png", kind.ToString()), res => { archSpr = res; });
            architectureImgBtn.GetComponent<Image>().sprite = archSpr;
            //設定  terrain  UI
            foreach (var terrain in archInfo.canBuildTerrain) 
            {
                async UniTask resLoad()
                {
                    Sprite terrainSpr = null;
                    var sp = Instantiate(terrainPrefab, canBuildTerrainParent);
                    await LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.TerrainIconPath, terrain.ToString()), res => { terrainSpr = res; });
                    sp.GetComponent<Image>().sprite=terrainSpr;
                }
                tasks.Add(resLoad().AsTask());
            }
            await RunTaskAsUniTask(tasks);
            tasks.Clear();

            //建設建築消耗的資源
            foreach (var consume in archInfo.buildAndExchangeCondition[mFunc.gameMode][1].levelUpConsume) 
            {
                async UniTask resLoad()
                {
                    Sprite ingSpr = null;
                    var sp = Instantiate(architectureBuildConsumePrefab, canBuildTerrainParent);
                    await LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.IngredientPath, consume.ingredientKind.ToString()), res => { ingSpr = res; });
                    sp.GetComponent<ConsumeRequireCell>().Init(new ConsumeRequireCell.ConsumeRequireCellData() 
                    { 
                        sprite = ingSpr,
                        countCalc = consume.count.ToString()+"/" +MUser.userData.depositary[mFunc.gameMode][consume.ingredientKind].ToString(),
                        textColor=Color.white
                    });
                }

                tasks.Add(resLoad().AsTask());
            }
            await RunTaskAsUniTask(tasks);
            tasks.Clear();
            HashSet<(ArchitectureType, IngredientKind)> ingreds = new HashSet<(ArchitectureType, IngredientKind)>();
            foreach (var consume in archInfo.buildAndExchangeCondition[mFunc.gameMode].Values)
                foreach (var pac in consume.productionAndConsumption)
                {
                    foreach (var ing in pac.productIngredient.TidyListOutPutIngredientArr())
                    {
                        switch (consume.additionEffect) 
                        {
                            case ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue :
                                ingreds.Add(( ArchitectureType.Production, ing));
                                break;
                        }
                    }
                    foreach (var ing in pac.consumeExchange.TidyListOutPutIngredientArr())
                    {
                        ingreds.Add((ArchitectureType.Consume, ing));
                    }
                }



            foreach (var ingred in ingreds) 
            {

                     var sp = Instantiate(introduceFunctionPrefab, functionListParent);
                    await sp.GetComponent<IngredientCell>().Init(new IngredientCell.IngredientCellFunc() 
                    {
                         archType=ingred.Item1,
                         IngredKind=ingred.Item2,
                         introduceInfoCb=null

                    });


            }
            ArchitectureKind aa = ArchitectureKind.Housing;


            await RunTaskAsUniTask(tasks);
            tasks.Clear();

        }

        /// <summary>
        /// 執行下方建築列表的顯示
        /// </summary>
        /// <returns></returns>
        private async UniTask BottomArchitecIcon() 
        {
            List<Task> tasks = new List<Task>();
            architectureBuildConsumeParent.gameObject.SetActive(true);
            Material grayMat = null;
            await LoadAssetManager.LoadAsset<Material>(ResourcesPath.MaterialPath + "Color/AdjustColorForShader.mat", res => { grayMat = res; });

            foreach (var appear in mFunc.appearArchitectureList)
            {
                var sp = Instantiate(architectureImagePrefab, architectureParent.transform);
                Material mat = null;
                if (!mFunc.unlockArchitectureList.Contains(appear)) mat = Instantiate(grayMat);

                tasks.Add(sp.GetComponent<ArchitectureVisualCell>().Init(new ArchitectureVisualCell.ArchitectureVisualCellFunc()
                {
                    grayMat = mat,
                    kind = appear,
                    ingredientArr = GetProbablyForKind(appear),
                    clickArchitectureInfo = OnClickInArchitectureInfo
                }).AsTask());
            }
            await RunTaskAsUniTask(tasks);

        }


        /// <summary>
        /// 清空子物件(隨點選的建築變化)
        /// </summary>
        private void ClearParent()
        {
            canBuildTerrainParent.ClearChildObj();
            architectureBuildConsumeParent.ClearChildObj();
            functionListParent.ClearChildObj();

        }
        /// <summary>
        /// 同步執行
        /// </summary>
        /// <param name="tasks"></param>
        /// <returns></returns>
        private async UniTask RunTaskAsUniTask(List<Task> tasks)
        {

            await Task.WhenAll(tasks);

            // 若有例外拋出，處理它
            foreach (var t in tasks)
            {
                if (t.IsFaulted)
                    throw t.Exception;
            }
            Debug.Log("加載完topicInfo了");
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
                foreach (var consume in dic[(uint)level].productionAndConsumption)
                {
                    foreach (var product in consume.productIngredient)
                    {
                        if (ingredients.Count >= 3) goto Done;
                        if (!ingredients.Contains(product.ingredientKind)) ingredients.Add(product.ingredientKind);
                    }
                }
               // if (ingredients.Count >= 3) break;
            }
            Done:
            return ingredients.ToArray();
        }
        /// <summary>
        /// 點擊後主頁面顯示建築資訊
        /// </summary>
        private void OnClickInArchitectureInfo() 
        { 
        
        
        
        }


    }//--ArchitectureListPopup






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

        #endregion


    }


}//----------PlantPlanet.Game
