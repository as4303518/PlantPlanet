using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;




namespace PlantPlanet.Game
{
    /// <summary>
    /// 任務靜態資料
    /// </summary>
    public static class TaskFixedData
    {
        /// <summary>
        /// 任務編號跟任務資訊
        /// </summary>
        public static Dictionary<uint, TaskInfo> TaskFixedDataList = new Dictionary<uint, TaskInfo>() 
        {
            { 1, 
                new TaskInfo( 
                TaskManager.TaskStyle.Serial, 
                TaskManager.CompleteCondition.CompleteTasks,
                new TaskReward(ArchitectureKind.DanceHall,0),
                new List<TaskPanel>()
                {new TaskPanel(new Task (
                new CalcObjectCount[]
                {
                new CalcObjectCount( IngredientKind.Wood,5),
                new CalcObjectCount( IngredientKind.Stone,3)
                } ),
            _nextNum:new uint[]{ 1,2}
            ),
            new TaskPanel(new Task(
                new CalcObjectCount[]
                {
                new CalcObjectCount( IngredientKind.Rice,5),
                new CalcObjectCount( IngredientKind.StoneStrip,5),
                new CalcObjectCount( IngredientKind.IronPlate,7)
                }),1),
            new TaskPanel(new Task(
                new CalcObjectCount[]{
                new CalcObjectCount( IngredientKind.MangoIce,4),
                new CalcObjectCount( IngredientKind.RoastBeefRice,3),
                }),2)}
                ) 
            }
        };
        /// <summary>
        /// 獲得對應編號的任務資訊
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static List<ITaskPanel> GetTaskListInfo(uint num)
        {
            return TaskFixedDataList[num].taskList.Cast<ITaskPanel>().ToList();
        }


    }//-------------class


    /// <summary>
    /// 任務資訊
    /// </summary>
    public struct TaskInfo
    {
        /// <summary>
        /// 任務配給模式
        /// </summary>
        public TaskManager.TaskStyle style;
        /// <summary>
        /// 完成關卡的條件
        /// </summary>
        public TaskManager.CompleteCondition condition;
        /// <summary>
        /// 任務獎勵
        /// </summary>
        public TaskReward reward;

        //完成後的解鎖關卡?

        /// <summary>
        /// 任務列表
        /// </summary>
        public List<TaskPanel> taskList;

        /// <summary>
        /// 獲得對應編號的任務資訊
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public List<ITaskPanel> GetAllTaskListInfo()
        {
            return taskList.Cast<ITaskPanel>().ToList();
        }


        public TaskInfo(TaskManager.TaskStyle _style, TaskManager.CompleteCondition _condition, TaskReward _reward, List<TaskPanel> _taskList)
        {
            style = _style;
            condition = _condition;
            reward = _reward;
            taskList = _taskList;
        }



    }

    /// <summary>
    /// 任務獎勵
    /// </summary>
    public struct TaskReward
    {
        /// <summary>
        /// 獎勵類型
        /// 獎勵(金幣，藍圖，建築造型，土地造型，角色造型，其他妝飾(外面飄的衛星,花花世界等))
        /// </summary>
        public Enum rewardEnum;
        /// <summary>
        /// 造型編號
        /// </summary>
        public uint skinNum;

        public TaskReward(Enum _rewardEnum, uint _skinNum = 0)
        {
            rewardEnum = _rewardEnum;
            skinNum = _skinNum;
        }

    }










}//---------namespace