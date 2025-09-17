using Common.StaticExpansion;
using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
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
    /// 消耗字樣動畫
    /// </summary>
    private CancellationTokenSource consumeTextToken=new CancellationTokenSource();

    /// <summary>
    /// 偵測數量是否足夠
    /// (不足返回true)
    /// </summary>
    public bool isCountInsufficient => data.count > MUser.mUserData.GetIngredientCount(data.kind);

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
        consumeTextToken?.Cancel();
        consumeTextToken = null;
        gameObject.SetActive(false);
    }
    /// <summary>
    /// 消耗字樣動畫
    /// </summary>
    /// <returns></returns>
    public async UniTask ConsumeTextTween() 
    {
        consumeTextToken?.Cancel();
        consumeTextToken = new CancellationTokenSource();
        List<UniTask>list = new List<UniTask>();
        consumeCountText.transform.localScale = Vector3.one;
        var sq = DOTween.Sequence();
        list.Add( sq.Append(consumeCountText.transform.DOScale(new Vector3(1.6f, 1.6f, 1.6f), 0.3f)).
            Append(consumeCountText.transform.DOScale(Vector3.one, 0.3f)).WithCancellation(consumeTextToken.Token));
        list.Add(consumeCountText.transform.DOShakeRotation(0.6f).WithCancellation(consumeTextToken.Token));
        await UniTask.WhenAll(list);
    
    
    }


}
