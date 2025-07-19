using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlantPlanet.Game;

namespace PlantPlanet.User
{
    public static class MUser 
    {

        public static UserData userData=new UserData();

        public static  void Init() 
        { 
        
            SetFakeData();
        
        
        }


        private static void SetFakeData() { 
        
            userData=new UserData();
            userData.researchRoomUnlockArchitectureKind = new ArchitectureKind[] {
                ArchitectureKind.Housing, 
                ArchitectureKind.Sawmill,
                ArchitectureKind.Quarry  };
        
        
        }




    }
}
