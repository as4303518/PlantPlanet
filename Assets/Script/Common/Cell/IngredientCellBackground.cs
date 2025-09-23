using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using PlantPlanet.Expansion;
using PlantPlanet.Support;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;



namespace PlantPlanet.Game
{
    /// <summary>
    /// 道具(有背景)
    /// </summary>
    public class IngredientCellBackground : IngredientCell
    {
        public readonly string BlueCircle = "Assets/Application/Image/Common/Background/BlueCircle.png";

        public readonly string RedCircle = "Assets/Application/Image/Common/Background/RedCircle.png";

        public readonly string OrangeCircle = "Assets/Application/Image/Common/Background/OrangeCircle.png";
        /// <summary>
        /// 背景圖像
        /// </summary>
        [SerializeField]
        private Image backgroundImg = null;
        [SerializeField]
        private TextMeshProUGUI countText=null;

        protected override async UniTask UpdateUI()
        {
            List<UniTask> list = new List<UniTask>();
            functionIconImg.gameObject.SetActive(false);
            if (mFunc.count > 0)
            {
                countText.gameObject.SetActive(true);
                countText.text = mFunc.count + "";
            }
            else
            {
                countText.gameObject.SetActive(false);
            }

            if (mFunc.IngredKind == IngredientKind.None)
            { 
                 if(mFunc.specifyDisplayImg==null)
                    Debug.LogWarning("丟失類型=>" + JsonConvert.SerializeObject(mFunc));

                ingredientImg.sprite=mFunc.specifyDisplayImg;
            }
            else
            {
                list.Add(mFunc.IngredKind.GetIngredientSpr(res => { ingredientImg.sprite = res; }));
            }

            backgroundImg?.gameObject.SetActive(true);
            string path="";

            if (backgroundImg != null)
                if (mFunc.archType == ArchitectureType.Consume)
                    path = RedCircle;
                else if (mFunc.archType == ArchitectureType.None)
                {
                    path = OrangeCircle;
                }
                else
                    path = BlueCircle;

            list.Add(LoadAssetManager.LoadAsset<Sprite>(path, res => { backgroundImg.sprite = res; }));

            await UniTask.WhenAll(list);

        }

    }
}
