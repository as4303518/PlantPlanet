using Common.Support;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaskObj : PoolObject
{
    /// <summary>
    /// 主視覺圖片
    /// </summary>
    [SerializeField]
    private SpriteRenderer mSpr;

    private MaskObjFunc mFunc;

    public void Init(MaskObjFunc _func) 
    { 
        mFunc = _func;
        transform.SetParentAndInit(mFunc.render.transform);//寫在這裡是為了方便物件池調用時重製
        UpdateUI();
    
    }
    private void UpdateUI() 
    { 
        mSpr.sprite=mFunc.render.sprite;
        mSpr.sortingLayerName = mFunc.render.sortingLayerName;
        mSpr.sortingOrder = mFunc.render.sortingOrder + 1;
        gameObject.SetActive(true);
        uint fadeVal = 0;//淡入淡出決定值
        if (mFunc.fadeOut) fadeVal = 1;
        mSpr.color = new Color(1, 1, 1, fadeVal);
        mSpr.DOColor(new Color(1, 1, 1, 1-fadeVal), mFunc.dur).OnComplete(() =>this.ReturnToPool());
        
    
    }

    public struct MaskObjFunc
    {
        /// <summary>
        /// 目標圖片
        /// </summary>
        public SpriteRenderer render;
        /// <summary>
        /// 持續時間
        /// </summary>
        public float dur;
        /// <summary>
        /// 是否可透過點擊
        /// </summary>
        public bool fadeOut;

        public MaskObjFunc(SpriteRenderer _render,float _dur = 1,bool _fadeOut=true)
        {
            render = _render;
            dur = _dur;
            fadeOut=_fadeOut;
        }



    }












}
