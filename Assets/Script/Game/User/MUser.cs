using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlantPlanet.Game;

namespace PlantPlanet.User
{
    public static class MUser 
    {
        public static GameMode curMode=GameMode.Task;


        public static UserData userData=new UserData();


        public static  void Init() 
        { 
        
            SetFakeData();
        
        
        }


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
