using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Newtonsoft.Json;
using PlantPlanet.Support;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class MaskObj : PoolObject
{
    /// <summary>
    /// 主視覺圖片
    /// </summary>
    [SerializeField]
    private SpriteRenderer mSpr;
    /// <summary>
    /// 遮罩
    /// </summary>
    [SerializeField]
    private SpriteMask mSprMask;

    #region HardHighlight
    /// <summary>
    /// 反光白線
    /// </summary>
    [SerializeField]
    private Transform whiteLine;
    #endregion

    private MaskObjFunc mFunc;

    public async UniTask Init(MaskObjFunc _func) 
    { 
        mFunc = _func;
        InitSetting();
        await UpdateUI();
    
    }
    private async UniTask UpdateUI() 
    { 
        mSpr.sprite=mFunc.render.sprite;
        mSpr.sortingLayerName = mFunc.render.sortingLayerName;
        mSpr.sortingOrder = mFunc.render.sortingOrder + 1;
        gameObject.SetActive(true);
        

        switch (mFunc.style) 
        {
            case MaskObjStyle.WhiteHighlight:
                await WhiteHighlight();
                break;
            case MaskObjStyle.Dissolve:
                await Dissolve(mFunc.specifySprite,mFunc.fadeOut,mFunc.dur,mFunc.token.Token);
                break;
            case MaskObjStyle.HardHighlight:
                await HardHighlight();
                break;
        }

    }
    /// <summary>
    /// 初始化設定
    /// </summary>
    private void InitSetting() 
    {
        transform.SetParentAndInit(mFunc.render.transform);//寫在這裡是為了方便物件池調用時重製
        mSpr.sprite = null;
        mSpr.color = new Color(1, 1, 1, 1);
        mSpr.maskInteraction = SpriteMaskInteraction.None;
        mSprMask.sprite = null;
        
        whiteLine.gameObject.SetActive(false);

    }

    /// <summary>
    /// 反白
    /// </summary>
    private async UniTask WhiteHighlight() 
    {
        mSpr.maskInteraction = SpriteMaskInteraction.None;
        string path = "Color/SetMaskColor.mat";
        await LoadAssetManager.LoadAsset<Material>(ResourcesPath.MaterialPath + path, res =>mSpr.material=res);
        mSpr.material.SetColor("Color", Color.white);
        //加載材質
        uint fadeVal = 0;//淡入淡出決定值
        if (mFunc.fadeOut) fadeVal = 1;
        mSpr.color = new Color(1, 1, 1, fadeVal);
        await mSpr.DOColor(new Color(1, 1, 1, 1 - fadeVal), mFunc.dur)
            .OnComplete(() => this.ReturnToPool())
            .WithCancellation(mFunc.token.Token);
    }



    /// <summary>
    /// 溶解
    /// </summary>
    /// <returns></returns>
    private async UniTask Dissolve(Sprite specifySpr,bool fadeOut,float dur,CancellationToken token)
    {
        mSpr.maskInteraction = SpriteMaskInteraction.None;

        mSpr.sprite=specifySpr;
        string path = "Dissolve/DissolveShadowMat.mat";
        await LoadAssetManager.LoadAsset<Material>(ResourcesPath.MaterialPath + path, res => mSpr.material = res);

        mSpr.material.SetColor("_Color", Color.white*7);
        
        uint fadeVal = 0;//淡入淡出決定值
        if (fadeOut) fadeVal = 1;
        mSpr.material.SetFloat("_Fade", fadeVal);
        await mSpr.material.DOFloat(1 - fadeVal, "_Fade", dur)
            .OnComplete(() => this.ReturnToPool())
            .WithCancellation(token);
    }
    /// <summary>
    /// 反光
    /// </summary>
    /// <returns></returns>
    private async UniTask HardHighlight() 
    {

        mSpr.sprite = null;
        mSprMask.sprite = mFunc.render.sprite;
        var lineSpr = whiteLine.GetComponent<SpriteRenderer>();
        SetOrderDisplayThanMainSpr(lineSpr, 1);
        var bond = mSprMask.bounds.size;
        lineSpr.transform.localPosition= new Vector3(-(bond.x/2)-1, 0, 0);
        whiteLine.gameObject.SetActive(true);

        if (mFunc.dur > 0)
            await whiteLine.DOLocalMoveX(bond.x , mFunc.dur)
                .SetLoops(mFunc.frequency)
                .SetEase(Ease.InCirc)
                .WithCancellation(mFunc.token.Token);
        else if (mFunc.dur< 0)
            await whiteLine .DOLocalMoveX(bond.x, mFunc.dur )
                .SetLoops(-1, LoopType.Restart)
                .SetEase(Ease.InCirc)
                .WithCancellation(mFunc.token.Token);

    }
    /// <summary>
    /// 設置比主顯示圖片的圖層層級前面還是後面
    /// 
    /// </summary>
    /// <param name="mSpr"></param>
    /// <param name="justNum"></param>
    private void SetOrderDisplayThanMainSpr(SpriteRenderer tarSpr,int justNum)
    {
        tarSpr.sortingLayerName=mSpr.sortingLayerName;
        tarSpr.sortingOrder = mSpr.sortingOrder+justNum;
    
    }

    public struct MaskObjFunc
    {
        /// <summary>
        /// 目標圖片
        /// </summary>
        public SpriteRenderer render;
        /// <summary>
        /// 遮罩效果
        /// </summary>
        public MaskObjStyle style;
        /// <summary>
        /// 指定顏色
        /// </summary>
        public Color specifyColor;
        /// <summary>
        /// 指定圖片
        /// </summary>
        public Sprite specifySprite;

        /// <summary>
        /// 持續時間
        /// </summary>
        public float dur;
        /// <summary>
        /// 淡出或者淡入
        /// </summary>
        public bool fadeOut;
        /// <summary>
        /// 次數
        /// </summary>
        public int frequency;
        /// <summary>
        /// 動畫tween
        /// </summary>
        public CancellationTokenSource token;
    }

    public enum MaskObjStyle
    {
        None,
        /// <summary>
        /// 反白
        /// </summary>
        WhiteHighlight,
        /// <summary>
        /// 溶解
        /// </summary>
        Dissolve,
        /// <summary>
        /// 硬反光
        /// </summary>
        HardHighlight


    }






}
