using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Expansion;
using PlantPlanet.StaticData;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 建築清單底部預覽圖示 Cell（使用新版靜態資料字串 ID 載入建築與產物圖示）
    /// </summary>
    public class ArchitectureVisualCell : MonoBehaviour
    {
        [SerializeField]
        private Transform ingredientParent;

        [SerializeField]
        private Image architectureImg;

        [SerializeField]
        private CustomButton architectureBtn;

        private ArchitectureVisualCellFunc mFunc;

        public string GetCellArchitectureKind => mFunc.kind;

        public async UniTask Init(ArchitectureVisualCellFunc _func)
        {
            mFunc = _func;
            await UpdateUI();
            SetUISetting();
        }

        private async UniTask UpdateUI()
        {
            Sprite architectureSpr = null;
            var archType = StaticDataStageQuery.GetArchitectureType(mFunc.kind);
            await mFunc.kind.GetArchitectureSpr(res => { architectureSpr = res; });
            architectureImg.sprite = architectureSpr;

            if (mFunc.grayMat != null)
            {
                architectureBtn.interactable = false;
            }
            else
            {
                architectureImg.material = mFunc.grayMat;
                architectureBtn.interactable = true;
            }

            ingredientParent.AllChildsReturnToPool();
            if (CommonUIPool.Instance == null) return;

            if (mFunc.ingredientArr == null || mFunc.ingredientArr.Length <= 0)
            {
                var cell = CommonUIPool.Instance.RentIngredientCell50(ingredientParent, active: true);
                if (cell != null)
                {
                    await cell.Init(new IngredientCell.IngredientCellFunc
                    {
                        IngredKind = string.Empty,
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
                    await cell.Init(new IngredientCell.IngredientCellFunc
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
            mFunc.clickArchitectureInfo?.Invoke(mFunc.kind).Forget();
        }

        public struct ArchitectureVisualCellFunc
        {
            public string kind;
            public string[] ingredientArr;
            public Material grayMat;
            public Func<string, UniTask> clickArchitectureInfo;
        }
    }
}
