using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using Support.Expansion;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PlantPlanet.Common
{
    public abstract class BasePopup : MonoBehaviour, IBasePopup
    {

        public abstract BasePopupParam Param { get; }
        //public  BasePopupParam Param { get { return param; } set { param = value; } }

        // public virtual BasePopupParam Param;

        public virtual async UniTask TweenIn(Action cb=null)
        {
            Debug.Log("Not yet TweenIn");
            cb?.Invoke();
            await gameObject.eSetCanvasGroup(1);
        }
        public virtual async UniTask TweenOut(Action cb=null)
        {
            Debug.Log("Not yet TweenOut");
            cb?.Invoke();
            await gameObject.eSetCanvasGroup(0);
        }

        /* public virtual async UniTask TweenIn(Action cb)
         {
             Debug.Log("Not yet TweenIn");
             await UniTask.Yield();
         }

         public virtual async UniTask TweenOut(Action cb)
         {
             Debug.Log("Not yet TweenOut");
             await UniTask.Yield();
         }*/




    }
}

