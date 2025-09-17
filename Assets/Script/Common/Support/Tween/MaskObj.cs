using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Newtonsoft.Json;
using PlantPlanet.Support;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEditor;
using UnityEngine;

public class MaskObj : PoolObject
{
    /// <summary>
    /// 主視覺圖片
    /// </summary>
    [SerializeField]
    private SpriteRenderer mSpr;

    private MaskObjFunc mFunc;

    public async UniTask Init(MaskObjFunc _func) 
    { 
        mFunc = _func;
        transform.SetParentAndInit(mFunc.render.transform);//寫在這裡是為了方便物件池調用時重製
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
                await Dissolve();
                break;
        }

    }
    /// <summary>
    /// 反白
    /// </summary>
    private async UniTask WhiteHighlight() 
    {
        string path = "Color/SetMaskColor.mat";
        await LoadAssetManager.LoadAsset<Material>(ResourcesPath.MaterialPath + path, res =>mSpr.material=res);
        mSpr.material.SetColor("Color", Color.white);
        //加載材質
        uint fadeVal = 0;//淡入淡出決定值
        if (mFunc.fadeOut) fadeVal = 1;
        mSpr.color = new Color(1, 1, 1, fadeVal);
        await mSpr.DOColor(new Color(1, 1, 1, 1 - fadeVal), mFunc.dur)
            .OnComplete(() => this.ReturnToPool())
            .WithCancellation(mFunc.token.Token); ;
    }

    private async UniTask Dissolve()
    {
        mSpr.color=mFunc.render.color;
        string path = "Dissolve/DissolveShadowMat.mat";
        await LoadAssetManager.LoadAsset<Material>(ResourcesPath.MaterialPath + path, res => mSpr.material = res);

        mSpr.material.SetColor("_Color", Color.white*7);
        
        uint fadeVal = 0;//淡入淡出決定值
        if (mFunc.fadeOut) fadeVal = 1;
        mSpr.material.SetFloat("_Fade", fadeVal);
        await mSpr.material.DOFloat(1 - fadeVal, "_Fade", mFunc.dur)
            .OnComplete(() => this.ReturnToPool())
            .WithCancellation(mFunc.token.Token);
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
        /// 持續時間
        /// </summary>
        public float dur;
        /// <summary>
        /// 是否可透過點擊
        /// </summary>
        public bool fadeOut;
        /// <summary>
        /// 動畫tween
        /// </summary>
        public CancellationTokenSource token;

        public MaskObjFunc(SpriteRenderer _render, MaskObjStyle _style= MaskObjStyle.None,float _dur = 1,bool _fadeOut=true,CancellationTokenSource _token=null)
        {
            style = _style;
            render = _render;
            dur = _dur;
            fadeOut=_fadeOut;
            if(_token!=null)
            token = _token;
            else
                token = new CancellationTokenSource();
        }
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


    }






}
