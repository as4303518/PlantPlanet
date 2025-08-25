using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlantPlanet.Game;
using Common.Support;

namespace PlantPlanet.User
{
    public static class MUser 
    {
        /// <summary>
        /// 當前玩家進入的遊戲模式
        /// </summary>
        public static GameMode curMode=GameMode.Task;
        /// <summary>
        /// 當前語言
        /// </summary>
        private static SettingLanguage curLanguage = SettingLanguage.TW;
        /// <summary>
        /// 當前語言
        /// </summary>
        public static SettingLanguage MyLanguage => curLanguage;
        /// <summary>
        /// 玩家儲存數據
        /// </summary>
        public static UserData mUserData=new UserData();


        public static  void Init() 
        { 
            mUserData=new UserData();
            mUserData.SetFakeData();
        }




    }
}
