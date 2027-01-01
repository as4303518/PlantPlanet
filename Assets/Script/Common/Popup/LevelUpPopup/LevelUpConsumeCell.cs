using Common.StaticExpansion;
using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using PlantPlanet.Game;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;

/// <summary>
/// 升級消耗項目 Cell（純 View：不直接存取 MUser，由 Controller 透過 LevelUpPopup 推播數量更新）
/// </summary>
public class LevelUpConsumeCell : MonoBehaviour
{
    /// <summary>
    /// 材料icon（由物件池借出）
    /// </summary>
    private PoolObject ingredientCell;

    /// <summary>
    /// 道具cell母物件
    /// </summary>
    [SerializeField]
    private Transform ingredientCellParent;

    /// <summary>
    /// 顯示需求數量
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI countText;

    /// <summary>
    /// 顯示持有數量
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI consumeCountText;

    /// <summary>
    /// 消耗字樣動畫
    /// </summary>
    private CancellationTokenSource consumeTextToken;

    private VolumeAndCount data;

    public IngredientKind Kind => data.kind;

    /// <summary>
    /// 初始化並載入池化材料圖示（支援 CancellationToken，避免載入中途關閉彈窗造成物件池洩漏）
    /// </summary>
    public async UniTask Init(VolumeAndCount _data, int possessCount, CancellationToken token = default)
    {
        data = _data;
        UpdateCountDisplay(possessCount);
        await CreateCellAsync(token);
    }

    /// <summary>
    /// 生成並初始化池化 Cell
    /// </summary>
    private async UniTask CreateCellAsync(CancellationToken token)
    {
        ReturnIngredientCell();

        var spawned = this.Spawn(PoolObjectType.IngredientCellBackground120);
        if (spawned == null) return;

        spawned.transform.SetParentAndInit(ingredientCellParent);

        await spawned.GetComponent<IngredientCellBackground>().Init(
            new IngredientCell.IngredientCellFunc
            {
                IngredKind = data.kind,
                count = 0,
                archType = ArchitectureType.None,
            });

        // Addressables 非同步載圖完成後檢查是否已被取消或銷毀，避免殘留在場景中
        if (token.IsCancellationRequested || this == null)
        {
            spawned.ReturnToPool();
            return;
        }

        ingredientCell = spawned;
        ingredientCell.gameObject.SetActive(true);
    }

    /// <summary>
    /// 更新數量顯示（由 Controller 收到 Inventory 變更事件後推播）
    /// </summary>
    public void UpdateCountDisplay(int possessCount)
    {
        string gradientColor = possessCount >= data.count
            ? possessCount.ToString().SetColorGradientLabel(ColorGradient.LToDGreenVer)
            : possessCount.ToString().SetColorGradientLabel(ColorGradient.LToDRedVer);

        countText.text = data.count.ToString();
        consumeCountText.text = gradientColor;
    }

    /// <summary>
    /// 關閉時清理並歸還物件池元件
    /// </summary>
    public void OnDispose()
    {
        ReturnIngredientCell();
        CancelConsumeTween();
        gameObject.SetActive(false);
    }

    /// <summary>
    /// 材料不足時的抖動提示動畫
    /// </summary>
    public async UniTask ConsumeTextTween()
    {
        CancelConsumeTween();
        consumeTextToken = new CancellationTokenSource();
        var token = consumeTextToken.Token;

        consumeCountText.transform.DOKill();
        consumeCountText.transform.localScale = Vector3.one;

        var list = new List<UniTask>(2);
        var sq = DOTween.Sequence();
        list.Add(sq
            .Append(consumeCountText.transform.DOScale(new Vector3(1.6f, 1.6f, 1.6f), 0.3f))
            .Append(consumeCountText.transform.DOScale(Vector3.one, 0.3f))
            .WithCancellation(token)
            .SuppressCancellationThrow());
        list.Add(consumeCountText.transform
            .DOShakeRotation(0.6f)
            .WithCancellation(token)
            .SuppressCancellationThrow());

        await UniTask.WhenAll(list);
    }

    private void ReturnIngredientCell()
    {
        if (ingredientCell != null)
        {
            ingredientCell.ReturnToPool();
            ingredientCell = null;
        }
    }

    private void CancelConsumeTween()
    {
        if (consumeTextToken != null)
        {
            consumeTextToken.Cancel();
            consumeTextToken.Dispose();
            consumeTextToken = null;
        }
        if (consumeCountText != null)
            consumeCountText.transform.DOKill();
    }

    private void OnDestroy()
    {
        ReturnIngredientCell();
        CancelConsumeTween();
    }
}
