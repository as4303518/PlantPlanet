using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PlantPlanet.Common
{
    public class BasePopup<T> : MonoBehaviour, IBasePopup<T>
    {

        public virtual async UniTask Init(T t)
        {
            Debug.Log("Not yet TweenIn");
            await UniTask.Yield();
        }


        public virtual async UniTask TweenIn(Action cb)
        {
            Debug.Log("Not yet TweenIn");
            await UniTask.Yield();
        }
        public virtual async UniTask TweenOut(Action cb)
        {
            Debug.Log("Not yet TweenOut");
            await UniTask.Yield();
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

