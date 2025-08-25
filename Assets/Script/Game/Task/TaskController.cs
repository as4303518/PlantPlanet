using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static PlantPlanet.Game.TaskManager;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 儲存任務數據與目標，
    /// </summary>
    public class TaskController : MonoBehaviour
    {
        /// <summary>
        /// 紀錄任務完成進度
        /// </summary>
        private TaskManager taskManager;

        /// <summary>
        /// 顯示任務模式
        /// </summary>
        private TaskStyle style = TaskStyle.None;

        /// <summary>
        /// 顯示用陣列
        /// 到時候可能是放UI的顯示腳本
        /// </summary>
        public List<ITaskPanel> taskList = new List<ITaskPanel>();

        #region
        /// <summary>
        /// 數據
        /// </summary>
        private TaskInfo data;

        /// <summary>
        /// 任務數據
        /// </summary>
        private TaskControllerFunc mFunc=new TaskControllerFunc();

        #endregion


        public async UniTask Init(TaskControllerFunc _func) 
        {
            await UniTask.Yield();
            mFunc = _func;
            GetTaskFixedData(mFunc.num);
            GetTaskData();
        }
        /// <summary>
        /// 獲得任務數據
        /// </summary>
        private void GetTaskFixedData(uint num) 
        {
            data = TaskFixedData.TaskFixedDataList[num];
            style = data.style;

        }


        /// <summary>
        /// 獲得當前顯示的task
        /// </summary>
        private void GetTaskData()
        {

            switch (style)
            {
                case TaskStyle.DisplayAll:
                    taskManager.taskList = data.GetAllTaskListInfo();
                    taskList = data.GetAllTaskListInfo();
                    break;
                case TaskStyle.Serial:
                    taskManager.taskList = data.GetAllTaskListInfo();
                    taskList.AddRange( GetCurTask());
                    break;
                case TaskStyle.Random:
                    taskList.AddRange(GetCurTask(data.GetAllTaskListInfo(), 3, 1));
                    break;
            }
        }


        /// <summary>
        /// 顯示在UI上
        /// </summary>
        /// <param name="tasksNum"></param>
        private List<ITaskPanel> GetCurTask(uint[] tasksNum=null)
        { 
            tasksNum = tasksNum ?? new uint[] {0};
            var tasks=taskManager.GetDisplayTask(tasksNum);
            return tasks;
        
        }

        /// <summary>
        /// 顯示在UI上
        /// </summary>
        /// <param name="tasksNum"></param>
        private List<ITaskPanel> GetCurTask(List<ITaskPanel> totalTask, uint count, uint level)
        {
            return taskManager.GetDisplayTask(totalTask, 3, 1);

        }
        /// <summary>
        /// 任務控制器數據需求
        /// </summary>
        public struct TaskControllerFunc 

        {
            /// <summary>
            /// 任務編號
            /// </summary>
            public uint num;

            public TaskControllerFunc(uint _num=1) 
            { 
            num = _num;
            }


        }



    }//-----class



}//----------namespace
