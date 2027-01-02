using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using PlantPlanet.Expansion;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Game
{
    public class ArchitectureVisualCell : MonoBehaviour
    {


        /// <summary>
        /// 材料母物件
        /// </summary>
        [SerializeField]
        private Transform ingredientParent;

        /// <summary>
        /// 建築圖片
        /// </summary>
        [SerializeField]
        private Image architectureImg;
        /// <summary>
        /// 建築按鈕
        /// </summary>
        [SerializeField]
        private CustomButton architectureBtn;

        /// <summary>
        /// 資料與方法
        /// </summary>
        private ArchitectureVisualCellFunc mFunc;

        public ArchitectureKind GetCellArchitectureKind { get { return mFunc.kind; } }


        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="_func"></param>
        /// <returns></returns>
        public async UniTask Init(ArchitectureVisualCellFunc  _func) 
        { 
            mFunc= _func;
            await UpdateUI();
            SetUISetting();
        
        }


        /// <summary>
        /// UI更新
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateUI()
        {
            Sprite architectureSpr = null;
            var archType = ArchitectureFixedData.staticArchitectureDictionary[mFunc.kind].type;
            await mFunc.kind.GetArchitectureSpr(res => { architectureSpr = res; });
            architectureImg.sprite = architectureSpr;

            if (mFunc.grayMat!=null) 
            {
                architectureBtn.interactable = false;
            }
            else
            {
                architectureImg.material=mFunc.grayMat;
                architectureBtn.interactable=true;
            }
            ingredientParent.AllChildsReturnToPool();
            if (CommonUIPool.Instance == null) return;

            if (mFunc.ingredientArr.Length <= 0)
            {
                var cell = CommonUIPool.Instance.RentIngredientCell50(ingredientParent, active: true);
                if (cell != null)
                {
                    await cell.Init(
                        new IngredientCell.IngredientCellFunc()
                        {
                            IngredKind = IngredientKind.None,
                            archType = archType,
                            againClickTime = 1,
                            cbKind = IngredientCell.IngredientCellFunc.IngredientCellCbKind.TipPopup
                        });
                }
            }
            else
            {
                foreach (var ingred in mFunc.ingredientArr)
                {
                    var cell = CommonUIPool.Instance.RentIngredientCell50(ingredientParent, active: true);
                    if (cell == null) continue;
                    await cell.Init(
                        new IngredientCell.IngredientCellFunc()
                        {
                            IngredKind = ingred,
                            archType = archType,
                            againClickTime = 1,
                            cbKind = IngredientCell.IngredientCellFunc.IngredientCellCbKind.TipPopup
                        });
                }
            }

        }



        private void SetUISetting()
        {
            architectureBtn.onClick.RemoveAllListeners();
            architectureBtn.onClick.AddListener(OnClickArchitectureBtn);
        }

        public void Dispose()
        {
            if (architectureBtn != null)
                architectureBtn.onClick.RemoveAllListeners();
            ingredientParent.AllChildsReturnToPool();
        }

        private void OnDestroy()
        {
            Dispose();
        }

        private void OnClickArchitectureBtn()
        {
            mFunc.clickArchitectureInfo(mFunc.kind).Forget();
        }
      /*  /// <summary>
        /// 透過 kind 獲得對應的 functionIcon
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public  async UniTask GetFunctionIcon(ArchitectureKind kind, Action<Sprite> cb)
        {
            Sprite functionSpr = null;
            uint num = 0;
            try
            {
                var Info = ArchitectureFixedData.staticArchitectureDictionary[kind];

                switch (Info.type)
                {
                    case ArchitectureType.Production:
                    case ArchitectureType.Fabrication:
                        num = 0;
                        break;
                    case ArchitectureType.Consume:
                        num = 1;
                        break;
                    case ArchitectureType.Store:
                        num = 3;
                        break;
                    case ArchitectureType.ImproveProduct:
                        num = 2;
                        break;
                    case ArchitectureType.ImproveSpeed:
                        num = 4;
                        break;
                    case ArchitectureType.ImproveMorale:
                        num = 5;
                        break;
                    case ArchitectureType.Decorate:
                        num = 6;
                        break;
                }

                await LoadAssetManager.LoadAsset<Sprite>(string.Format(ResourcesPath.ArchitectureTypeIcon, num), res => { functionSpr = res; });
                cb(functionSpr);
            }
            catch (Exception e)
            {
                Debug.LogError("dont happen event" + e);
            }


        }*/

        public struct ArchitectureVisualCellFunc 
        {
            /// <summary>
            /// 建築種類
            /// </summary>
            public ArchitectureKind kind;
            /// <summary>
            /// 生產的
            /// </summary>
            public IngredientKind[] ingredientArr;
            /// <summary>
            /// 鎖定反灰
            /// </summary>
            public Material grayMat;
            /// <summary>
            /// 在建築陣列清單顯示點選的建築資訊
            /// </summary>
            public Func<ArchitectureKind,UniTask> clickArchitectureInfo;
        }

    }
}
