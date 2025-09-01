using Cysharp.Threading.Tasks;
using Common.Support;
using PlantPlanet.Game;
using PlantPlanet.User;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace PlantPlanet.Main
{
    /// <summary>
    /// 主執行管理員
    /// </summary>
    public class MainManager : SingletonMonoBehaviour<MainManager>
    {

        [SerializeField]
        private MainGameManager mainGameManager;

        void  Start()
        {
            Init().Forget();
        }

        public new async UniTask Init()
        {
            MUser.Init();
            await TranslateOfCsv.LoadAllAssestText();//一次加載所有文本
            await mainGameManager.Init();
        }




    }
}
