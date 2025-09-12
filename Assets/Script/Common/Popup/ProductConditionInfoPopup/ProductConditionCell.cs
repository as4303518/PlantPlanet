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
            var sp=this.Spawn(PoolObjectType.IngredientCellBackground120);
             sp.transform.SetParentAndInit(ingredientCellPoint);
            sp.gameObject.SetActive(true);
           await sp.GetComponent<IngredientCellBackground>().Init(
                new IngredientCell.IngredientCellFunc() 
            { 
             IngredKind=data.kind,
            });
        }

        public void Dispose() 
        { 
            ingredientCellPoint.AllChildsReturnToPool();
            gameObject.SetActive(false);
        }




    }
}
