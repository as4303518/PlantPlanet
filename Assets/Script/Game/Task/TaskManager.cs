using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
namespace PlantPlanet.Game
{
    /// <summary>
    /// 角色與關卡任務
    /// </summary>
    public class TaskManager
    {
        /// <summary>
        /// 完成模式
        /// </summary>
        private CompleteCondition condition= CompleteCondition.None;


        private TaskState winCondition { get 
            {
                switch (condition)
                {
                 case CompleteCondition.CompleteTasks: return CompleteAllTask();

                    case CompleteCondition.CollectCountOrScore:
                        if (curCount>=maxCount)
                            return TaskState.Complete;
                        else
                            return TaskState.UnFinish;
                }
                return TaskState.UnFinish;
            }
        }

        //獎勵

        /// <summary>
        /// 總共有的任務列表
        /// (顯示與沒顯示的)
        /// </summary>
        public List<ITaskPanel> taskList = new List<ITaskPanel>();


        /// <summary>
        /// 被動任務列表
        /// 隨機分配任務用
        /// </summary>
        private Dictionary<uint, List<ITaskPanel>> spareTaskList = new Dictionary<uint, List<ITaskPanel>>();



        /// <summary>
        /// 目標總分 或完成數
        /// </summary>
        private uint maxCount = 0;

        /// <summary>
        /// 當前 總分 或完成數
        /// </summary>
        private uint curCount= 0;


        /// <summary>
        /// 獲得任務編號
        /// 根據要求號碼給予任務
        /// </summary>
        /// <param name="requestTaskNum"></param>
        /// <returns></returns>
        public List<ITaskPanel> GetDisplayTask(uint[] requestTaskNum) 
        {
            List< ITaskPanel > tarlist=new List<ITaskPanel> ();

            for (int i = 0; i < requestTaskNum.Length; i++) 
            { 
                var num=requestTaskNum[i];
               tarlist.AddRange(taskList.Where(t => t.GetNum == num));
            
            }

            return tarlist;
        }

        /// <summary>
        /// 獲得任務編號
        /// 根據要求號碼給予任務
        /// </summary>
        /// <param name="requestTaskNum"></param>
        /// <returns></returns>
        public List<ITaskPanel> GetDisplayTask(List<ITaskPanel> totalTask, uint count,uint level)
        {
            List<ITaskPanel> tarlist = new List<ITaskPanel>();
            
            var tasks= totalTask.Where(t => t.GetNum == level).ToList();
            if (!spareTaskList.ContainsKey(level)) spareTaskList.Add(level,null);
            var spareList = spareTaskList[level];
 
            for (int i = 0; i < count; i++)
            {
                if (spareList==null||spareList.Count() <= 0) spareList = JsonConvert.DeserializeObject<List<ITaskPanel>>(JsonConvert.SerializeObject(tasks));
               int ranNum = UnityEngine.Random.Range(0, tasks.Count());
                tarlist.Add(spareList[ranNum]);
                spareList.RemoveAt(ranNum);
            }
            taskList.AddRange(tarlist);
            return tarlist;
        }


        /// <summary>
        /// 將完成的物件，加入判斷標準，根據不同的條件判定是否完成
        /// 直接從data抓材料數據跟數量
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public TaskState AddTaskProposeReturnResult<T>(T t,uint count) where T:Enum
        {
          /*  List<Task<IngredientKind>> aa = new List<Task<IngredientKind>>();
            aa.Add((Task<IngredientKind>)taskList[0].mTask);
            var ee = taskList.ConvertAll(new Converter<ITaskPanel, Task<IngredientKind>>(v => (Task<IngredientKind>)v.mTask ));*/

            for (int i = 0; i < taskList.Count; i++) 
            {
                taskList[i].mTask.AddTaskPropose(t, count);
            } 

            return winCondition;
        }



        /// <summary>
        /// 檢查所有任務是否完成
        /// </summary>
        /// <returns></returns>
        private TaskState CompleteAllTask() 
        {
            var unFinishEx = taskList.Any(
                v => 
                {
                     if (v.mTask.State == TaskState.NotStart || v.mTask.State == TaskState.UnFinish) 
                        return true;
                    else 
                        return false;
                }  
            );
            return unFinishEx ? TaskState.UnFinish : TaskState.Complete;
        
        }




        /// <summary>
        /// 完成條件
        /// </summary>
        public enum CompleteCondition 
        { 
            /// <summary>
            /// 初始狀態
            /// </summary>
            None,
            /// <summary>
            /// 完成所有任務
            /// (錢幣也是道具，歸類在這)
            /// </summary>
            CompleteTasks,
            /// <summary>
            /// 完成到指定編號任務
            /// </summary>
            CompleteTaskSpecifyNum,

            /// <summary>
            /// 收集分數到一定數量或完成固定任務數量
            /// </summary>
            CollectCountOrScore,
        }
        /// <summary>
        /// 完顯示任務風格
        /// 根據此顯示任務
        /// </summary>
        public enum TaskStyle
        {
            /// <summary>
            /// 初始狀態
            /// </summary>
            None,
            /// <summary>
            /// 一次顯示全部
            /// </summary>
            DisplayAll,
            /// <summary>
            /// 根據next編號依次
            /// </summary>
            Serial,
            /// <summary>
            /// 隨機顯示任務(這時num代表難度)
            /// </summary>
            Random

        }


    }

    /* public struct IngredientTask:Task<IngredientKind>
     {
         /// <summary>
         /// 獲得任務的狀態
         /// </summary>
         /// <returns></returns>
         public TaskState State { 
             get {
                 var whereCount = curPropose.Where(v => v.count > 0);
                 if (whereCount.Count() <= 0) return TaskState.NotStart;
                 bool isComplete = true;
                 for (int i = 0; i < taskPropose.Count; i++)
                 {
                     var propose = taskPropose[i];
                     var curPro = curPropose.First(v => v.kind == propose.kind);
                     if (propose.count > curPro.count)
                     {
                         isComplete = false;
                         break;
                     }
                 }
                 return isComplete ? TaskState.Complete : TaskState.UnFinish;
             } 
         }

         /// <summary>
         /// 任務目標
         /// </summary>
         public List<VolumeAndCount> taskPropose;

         /// <summary>
         /// 當前進度
         /// </summary>
         public List<VolumeAndCount> curPropose;


         public IngredientTask(List<VolumeAndCount> _taskPropose) 
         { 
             taskPropose = _taskPropose;
             curPropose = _taskPropose;

             for (int i=0;i<curPropose.Count;i++)
             {
                 var tmp = curPropose[i];  // 拿副本
                 tmp.count = 0;            // 改副本
                 curPropose[i] = tmp;
             }

         }
         public TaskState AddTaskPropose(IngredientKind kind,uint count) 
         {
             bool canFind = false;

             for (int i = 0; i < curPropose.Count; i++) 
             { 
                 var propose= curPropose[i];
                 if (propose.kind == kind)
                 {
                     propose.count += (int)count;
                     curPropose[i] = propose;
                     canFind = true;
                 }
             }

             if (!canFind) 
             {
                 Debug.Log("mistake=>"+kind+"count=>"+count);
             } 

             return State;
         }


     }*/
    public class TaskPanel  :ITaskPanel 
    {
        /// <summary>
        /// 任務編號
        /// </summary>
        private uint taskNum=0;

        public  uint GetNum { get { return taskNum; } }
        /// <summary>
        /// 任務完成後指項的下個任務
        /// </summary>
        private uint [] taskNextNum=null;

        public uint[] GetNextNum { get { return taskNextNum; } }

        /// <summary>
        /// 完成任務的獎勵分數
        /// </summary>
        private uint score=0;
        public uint GetScore { get { return score; } }
        
        private Task mtask=new Task();
        public ITask mTask { get { return mtask; } }
        /// <summary>
        /// 紀錄是否結案
        /// </summary>
        public bool isClose=false;

        public TaskPanel(Task _task,uint _num = 0, uint[] _nextNum=null,uint _score=0) 
        { 
            mtask = _task;
            taskNum = _num;
            taskNextNum = _nextNum;
            score= _score;
        }

    }


  //  [Serializable]
    public struct Task : ITask 
    {

        public Enum kind
        {
            get
            {
                if (taskPropose.Length > 0)
                    return taskPropose[0].kind;
                else
                    return default;
            }
        }

        /// <summary>
        /// 獲得任務的狀態
        /// </summary>
        /// <returns></returns>
        public TaskState State
        {
            get
            {
                var whereCount = curPropose.Where(v => v.count > 0);
                if (whereCount.Count() <= 0) return TaskState.NotStart;
                bool isComplete = true;
                for (int i = 0; i < taskPropose.Length; i++)
                {
                    var propose = taskPropose[i];
                    //  var curPro = curPropose.First(v => EqualityComparer.Default.Equals(v.kind, propose.kind));
                    var curPro = curPropose.First(v =>v.kind==propose.kind);
                    if (propose.count > curPro.count)
                    {
                        isComplete = false;
                        break;
                    }
                }
                return isComplete ? TaskState.Complete : TaskState.UnFinish;
            }
        }

        /// <summary>
        /// 任務目標
        /// </summary>
        public CalcObjectCount[] taskPropose;

        /// <summary>
        /// 當前進度
        /// </summary>
        public CalcObjectCount[] curPropose;

        public Task(CalcObjectCount[] _taskPropose)
        {
            taskPropose = _taskPropose;
            curPropose = _taskPropose;
            ReSetCurPropose();
        }
        /// <summary>
        /// 重設當前進度
        /// 給工人的任務判斷使用(材料收集完，需要重新收集)
        /// </summary>
        public void ReSetCurPropose()
        {
            for (int i = 0; i < curPropose.Length; i++)
            {
                var tmp = curPropose[i];  // 拿副本
                tmp.count = 0;            // 改副本
                curPropose[i] = tmp;
            }
        }


       /* /// <summary>
        /// 輸入對應道具數量後 返回狀態 
        /// 方便轉換
        /// </summary>
        /// <param name="e"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        TaskState ITask.AddTaskPropose(Enum e, uint count)
        {
            // 轉型後呼叫你的泛型版本
            if (e.GetType() != kind.GetType())
                return State;
            else
                return AddTaskPropose((T)e, count);
        }*/

        /// <summary>
        /// 輸入對應道具數量後 返回狀態 
        /// </summary>
        /// <param name="e"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public TaskState AddTaskPropose(Enum kind, uint count)
        {
            bool canFind = false;

            for (int i = 0; i < curPropose.Length; i++)
            {
                var propose = curPropose[i];
                
                if (propose.kind== kind)
                {
                    propose.count = (int)count;
                    curPropose[i] = propose;
                    canFind = true;
                }

            }

            if (!canFind)
            {
                Debug.Log("mistake=>" + kind + "count=>" + count);
            }
            return State;
        }
    }
   /* public static class Task
    {
        public static Task<T> CreateTask<T>(params CalcObjectCount[] proposes) where T : Enum
        {
            return new Task<T>(proposes);
        }

    }*/
    // [Serializable]
    /// <summary>
    /// 記錄量價(為了方便json顯示)
    /// </summary>
    public struct CalcObjectCount
    {
        /// <summary>
        /// 物品種類
        /// </summary>
        public Enum kind;
        /// <summary>
        /// 數量
        /// </summary>
        public int count;


        public CalcObjectCount(Enum _kind, int _count)
        {
            kind = _kind;
            count = _count;
        }

    }

    public interface ITask
    {
        public TaskState State { get; }

        public TaskState AddTaskPropose(Enum e,uint count);

    }

    public interface ITaskPanel
    {

        public uint GetScore { get; }

        public uint GetNum { get; }

        public uint[] GetNextNum { get; }

        public ITask mTask { get; }
    }



    /// <summary>
    /// 任務狀態
    /// </summary>
    public enum TaskState
    {
        /// <summary>
        /// 未開始
        /// </summary>
        NotStart,
        /// <summary>
        /// 未完成
        /// </summary>
        UnFinish,
        /// <summary>
        /// 已完成(完成只代表可以領獎勵，有可能因為材料消耗，又沒完成)
        /// </summary>
        Complete,
        /// <summary>
        /// 已結案(代表已經不能被數字更改)
        /// </summary>
        CloseCase
    }



}
