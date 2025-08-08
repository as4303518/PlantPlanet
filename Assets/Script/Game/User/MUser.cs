using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlantPlanet.Game;
using Fungus;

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
        public static UserData userData=new UserData();


        public static  void Init() 
        { 
        
            SetFakeData();
        
        
        }

        /// <summary>
        /// 假資料
        /// </summary>
        private static void SetFakeData() { 
        
            userData=new UserData();
            userData.researchRoomUnlockArchitectureKind = new ArchitectureKind[] 
            {
                ArchitectureKind.Sawmill,
                ArchitectureKind.Quarry,
                ArchitectureKind.StoreHouse,
                ArchitectureKind.Field,
                ArchitectureKind.DanceHall,
                ArchitectureKind.AmusementPark,
                ArchitectureKind.Nightclub,
                ArchitectureKind.DetectionMachine,
            };
            userData.depositary = new Dictionary<GameMode, Dictionary<IngredientKind, uint>>()
            {
                { GameMode.Task,new Dictionary<IngredientKind, uint>(){ } },
                { GameMode.HomeLand,new Dictionary<IngredientKind, uint>(){ } },
            };


        }




    }
}
