using Common.StaticExpansion;
using Common.Support;
using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PlantPlanet.Game
{
    public class ProductConditionCell : MonoBehaviour
    {
        [SerializeField]
        private Transform ingredientCellPoint;

        [SerializeField]
        private TextMeshProUGUI ingredientNameText;

        [SerializeField]
        private TextMeshProUGUI ingredientCountText;

        private VolumeAndCount data;
        private IngredientCellBackground ingredientCell;

        public async UniTask Init(VolumeAndCount vac) 
        {
            data = vac;
            await UpdateUI();

        
        }

        private async UniTask UpdateUI()
        { 
            List<UniTask>list=new List<UniTask>();

            list.Add( data.kind.eTranslate(str => ingredientNameText.text = str));
            string count = "x" + data.count.ToString();
            ingredientCountText.text = count.SetColorGradientLabel(ColorGradient.LToDGreenVer);
            list.Add(LoadingIngredientCell());
            await UniTask.WhenAll(list);
        }

        private async UniTask LoadingIngredientCell() 
        {
            ReturnIngredientCell();
            if (CommonUIPool.Instance == null) return;

            ingredientCell = CommonUIPool.Instance.RentIngredientBg120(ingredientCellPoint, active: true);
            if (ingredientCell == null) return;

            await ingredientCell.Init(
                new IngredientCell.IngredientCellFunc() 
            { 
             IngredKind=data.kind,
            });
        }

        private void ReturnIngredientCell()
        {
            if (ingredientCell != null)
            {
                ingredientCell.ReturnToPool();
                ingredientCell = null;
            }
        }

        public void Dispose() 
        { 
            ReturnIngredientCell();
            ingredientCellPoint.AllChildsReturnToPool();
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            ReturnIngredientCell();
        }




    }
}
