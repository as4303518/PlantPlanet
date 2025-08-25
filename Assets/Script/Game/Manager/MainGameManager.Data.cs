using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
        /// 目前擁有的角色
        /// </summary>
        public List<Chara> charas = new List<Chara>();


        /// <summary>
        /// 玩家遊戲內相關數值
        /// </summary>
        public GameData aData = new GameData();

        /// <summary>
        /// 顯示部分狀態的人數
        /// </summary>
        /// <returns></returns>
        public int StatePeopleCount(Worker.WorkerState state= Worker.WorkerState.Idle) 
        {
            return charas.Where(c => c.curState == state).Count();
        }


        /// <summary>
        /// 假傳入參數
        /// </summary>
        private void FakeParamData()
        { 

            aData = new GameData()
            { 
             architectureBuildingPercent=0,
              morale=0.7f,
              product=1,
              speed=1
            };

        param = new MainGameExecuteParam() 
        { 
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
           ArchitectureKind.Nightclub
          },
        };
        }
    }
    [Serializable]
    /// <summary>
    /// 遊戲執行數據(紀錄  士氣，速度  等數值)
    /// </summary>
    public struct GameData
    {
        /// <summary>
        /// 人口
        /// </summary>
        public uint population;

        /// <summary>
        /// 士氣
        /// </summary>
        public float morale;
        /// <summary>
        /// 產能
        /// </summary>
        public float product;
        /// <summary>
        /// 速度
        /// </summary>
        public float speed;

        /// <summary>
        /// 建造完成度預設完成趴數 (1-architectureBuildingPercent)
        /// 0~1
        /// </summary>
        public float architectureBuildingPercent;



        public GameData(uint _population,float _morale=1,float _product=1,float _speed=1, float _architectureBuildingPercent=1) 
        {
            population = _population;
            morale = _morale;
            product = _product;
            speed = _speed;
            architectureBuildingPercent = _architectureBuildingPercent;
        }


    }

    /// <summary>
    /// 遊戲執行所需的參數
    /// </summary>
    public struct MainGameExecuteParam
    {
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
