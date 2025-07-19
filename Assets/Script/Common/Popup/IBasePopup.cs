using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Common
{
    public interface IBasePopup<T>
    {

        public abstract UniTask Init(T t);


        public abstract UniTask TweenIn(Action cb);


        public abstract UniTask TweenOut(Action cb);


    }
}
