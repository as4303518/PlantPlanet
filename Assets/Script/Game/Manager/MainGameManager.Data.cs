using System.Collections;
using System.Collections.Generic; 
using UnityEngine;
namespace PlantPlanet.Game
{
    /// <summary>
    /// 用來進行資料轉換的MainGameManager腳本
    /// </summary>
    public partial class MainGameManager
    {
        /// <summary>
        /// 遊戲執行所需參數
        /// </summary>
        private MainGameExecuteParam param=new MainGameExecuteParam();

        /// <summary>
        /// 遊戲執行所需參數
        /// </summary>
        public MainGameExecuteParam Param { get { return param; } }
        /// <summary>
        /// 假傳入參數
        /// </summary>
        private void FakeParamData()
        { 
        param = new MainGameExecuteParam() 
        { 
         mode=GameMode.Task,
          canBuildingArchitecture=new List<ArchitectureKind>() 
          { 
           ArchitectureKind.Sawmill,
           ArchitectureKind.Quarry,
           ArchitectureKind.StoreHouse,
           ArchitectureKind.Field,
           ArchitectureKind.SynthesisTable,
           ArchitectureKind.DanceHall,
           ArchitectureKind.Kitchen,
           ArchitectureKind.AmusementPark,
           ArchitectureKind.Nightclub,
           ArchitectureKind.DetectionMachine,
          },
        };
        }
    }

    /// <summary>
    /// 遊戲執行所需的參數
    /// </summary>
    public struct MainGameExecuteParam
    {
        /// <summary>
        /// 遊戲模式
        /// </summary>
        public GameMode mode;
        /// <summary>
        /// 可建造的建築
        /// </summary>
        public List<ArchitectureKind> canBuildingArchitecture;

    }
    /// <summary>
    /// 遊戲模式
    /// </summary>
    public enum GameMode
    {
        /// <summary>
        /// 沒有
        /// </summary>
        None,
        /// <summary>
        /// 家園星球
        /// </summary>
        HomeLand,
        /// <summary>
        /// 任務模式
        /// </summary>
        Task,
        /// <summary>
        /// 居民(造訪其他任務星球)
        /// </summary>
        Reside
    }
}//----------- PlantPlanet.Game
