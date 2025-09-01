using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using PlantPlanet.Expansion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


namespace PlantPlanet.Game
{

    public class IngredientArchCell : IngredientCell
    {

        protected override async UniTask UpdateUI()
        {
            if (mFunc.IngredKind == IngredientKind.None)
            {
                functionIconImg.gameObject.SetActive(false);
                //                                                                                       因為材料是主視覺
                await mFunc.archType.GetArchTypeSpr(res => { ingredientImg.sprite = res; }, false);
            }
            else
            {
                functionIconImg.gameObject.SetActive(true);

                await mFunc.archType.GetArchTypeSpr(res => { functionIconImg.sprite = res; });
                await mFunc.IngredKind.GetIngredientSpr(res => { ingredientImg.sprite = res; });
            }


        }

    }
}//-----------namespace