using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using PlantPlanet.User;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PlantPlanet.Game.FarmProductionArch;


namespace PlantPlanet.Game
{
    public class FarmProductionArch : ProductionArch
    {

        public new FarmProductionArchData aData => base.aData as FarmProductionArchData;
  
       // public List< FarmProductionArchCellData> farmProductionArchDatas => aData .farmProductionArchDatas;


        protected override void Dispose()
        {
            aData?.RemoveFarmProductionDataAtAll();
            base.Dispose();
        }

    }




}
