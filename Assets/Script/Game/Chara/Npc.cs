using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace PlantPlanet.Game
{
    public class Npc : MonoBehaviour
    {


        [SerializeField]
        private Sprite skin;
        /// <summary>
        /// 移動腳本
        /// </summary>
        [SerializeField]
        private Move _move;
        /// <summary>
        /// npc觸發樣板與條件
        /// </summary>
        [SerializeField]
        private NpcWalkType _walkType;

        /// <summary>
        /// 自動尋路
        /// </summary>
        private async UniTask AutoPathfinding()
        {
            int range= UnityEngine.Random.Range(0, 5);
            float angle= UnityEngine.Random.Range(0, 360);
            switch (range) 
            {
                case 0:
                   break;
                case 1:
                    break;
                case 2:
                    break;
                case 3:
                    break;
                case 4:
                    break;
            }



        }





    }
}
