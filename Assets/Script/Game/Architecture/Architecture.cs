using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Expansion;

namespace PlantPlanet.Game
{

    public abstract class Architecture<T> : PoolObject,IArchitecture  where T :struct
    {



        //生產或合成所產生的物件(還未放倉庫，留在建築的，後面如果有角色要去拿，會提前先對該建築做判斷，沒材料的角色會原地等待材料)

        /// <summary>
        /// 主視覺
        /// (根據不同等級1,4,7,10有不同的主視覺)
        /// </summary>
        [SerializeField]
        private SpriteRenderer mainSprRender;
        /// <summary>
        /// 個別建築的種類
        /// </summary>
        private ArchitectureKind kind= ArchitectureKind.None;

        public ArchitectureKind Kind { get { return kind; } }

        protected uint level = 0;
        public uint Level { get { return level; } }

        protected T mFunc=new T();

        public async UniTask Init(T t) 
        {
            mFunc = t;
            await LoadMainRenderer();
        
        }


        /// <summary>
        /// 加載建築主視覺
        /// </summary>
        private async UniTask LoadMainRenderer()
        {
            await kind.GetArchitectureSpr(res=> mainSprRender.sprite=res);
        }

        public virtual void OnDestoryArchitecture()
        {
            Debug.Log("Not Destory Function");

        }
        public virtual void OnClickArchitecture()
        {
            Debug.Log("Not On Click Function");

        }

    }


}