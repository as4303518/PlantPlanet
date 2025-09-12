using Common.StaticExpansion;
using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using PlantPlanet.User;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;

public class LevelUpConsumeCell : MonoBehaviour
{
    /// <summary>
    /// 材料icon
    /// </summary>
    private PoolObject ingredientCell;

    /// <summary>
    /// 道具cell母物件
    /// </summary>
    [SerializeField]
    private Transform ingredientCellParent;
    /// <summary>
    /// 顯示數量
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI countText;
    /// <summary>
    /// 消耗數量
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI consumeCountText;
    /// <summary>
    /// 關閉顯示當前儲量是否符合的text
    /// </summary>
   // private CancellationTokenSource updateCountTextToken = new CancellationTokenSource();

    private VolumeAndCount data;


    public void Update()
    {
        UpdateCountText();
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="vac"></param>
    /// <returns></returns>
    public async UniTask Init(VolumeAndCount _data) 
    { 
        data = _data;
       // if(updateCountTextToken==null) updateCountTextToken=new CancellationTokenSource();
        await UpdateUI();
    }
    /// <summary>
    /// 更新UI
    /// </summary>
    /// <returns></returns>
    private async UniTask UpdateUI() 
    {
        await CreateCell();
    }
    /// <summary>
    /// 生成cell
    /// </summary>
    /// <returns></returns>
    private async UniTask CreateCell() 
    {
        ingredientCell = this.Spawn(PoolObjectType.IngredientCellBackground120);
        ingredientCell.gameObject.SetActive(true);
        ingredientCell.transform.SetParentAndInit(ingredientCellParent);

        await ingredientCell.GetComponent<IngredientCellBackground>().Init(
            new IngredientCell.IngredientCellFunc 
            {
                   IngredKind= data.kind ,
                   count=0,
                    archType= ArchitectureType.None,
            });

    }

    /// <summary>
    /// 更新數量顯示
    /// </summary>
    private void UpdateCountText()
    {

            string gradientColor = "";
            var possessCount = MUser.mUserData.GetIngredientCount(data.kind);

            if (possessCount >= data.count)
                gradientColor = possessCount.ToString().SetColorGradientLabel(ColorGradient.LToDGreenVer);
            else
                gradientColor = possessCount.ToString().SetColorGradientLabel(ColorGradient.LToDRedVer);

            countText.text = data.count+"" ;
            consumeCountText.text=gradientColor;
    }

  /*  /// <summary>
    /// 更新數量顯示
    /// </summary>
    private async UniTask UpdateCountText() 
    {
        while (true)
        {
            string gradientColor = "";
            var possessCount = MUser.mUserData.GetIngredientCount(data.kind);

            if (possessCount >= data.count)
                gradientColor = possessCount.ToString().SetColorGradientLabel(ColorGradient.LToDGreenVer);
            else
                gradientColor = possessCount.ToString().SetColorGradientLabel(ColorGradient.LToDRedVer);

            countText.text = data.count + " / " + gradientColor;
            await UniTask.Yield(updateCountTextToken.Token);
        }
    }*/


    /// <summary>
    /// 關閉時，所做的初始化
    /// </summary>
   public void OnDispose()
    {
        ingredientCell?.ReturnToPool();
        ingredientCell = null;
        //updateCountTextToken?.Cancel();
       // updateCountTextToken = null;
        gameObject.SetActive(false);
    }

    public async UniTask ConsumeTextTween() 
    { 
        
    
    
    }


}
