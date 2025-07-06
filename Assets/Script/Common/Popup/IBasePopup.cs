using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Common
{
    public interface IBasePopup<T>
    {

        public UniTask Init(T t);

        public UniTask TweenIn(Action cb);


        public UniTask TweenOut(Action cb);


    }
}
