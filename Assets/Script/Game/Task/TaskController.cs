using Cysharp.Threading.Tasks;
using PlantPlanet.StaticData;
using System.Collections.Generic;
using UnityEngine;
using static PlantPlanet.Game.TaskManager;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 關卡任務控制器：已改由新版 StaticDataManager.StageDesigns 讀取關卡設定（待「關卡設計」分頁填入資料後正式啟用）
    /// </summary>
    public class TaskController : MonoBehaviour
    {
        private TaskManager taskManager;
        private TaskStyle style = TaskStyle.None;

        /// <summary>
        /// 當前關卡載入的新版靜態關卡設計資料
        /// </summary>
        public StaticDataStageDesignRow CurrentStageDesign { get; private set; }

        /// <summary>
        /// 顯示用任務面板陣列
        /// </summary>
        public List<ITaskPanel> taskList = new List<ITaskPanel>();

        private TaskControllerFunc mFunc = new TaskControllerFunc();

        public async UniTask Init(TaskControllerFunc _func)
        {
            await UniTask.Yield();
            mFunc = _func;
            LoadStageDesign(mFunc.stageId);
        }

        /// <summary>
        /// 自新版 StaticDataManager.StageDesigns 載入對應關卡任務設定
        /// </summary>
        private void LoadStageDesign(string stageId)
        {
            CurrentStageDesign = null;
            style = TaskStyle.None;

            if (!StaticDataManager.IsLoaded || StaticDataManager.StageDesigns.Count == 0)
                return;

            if (!string.IsNullOrEmpty(stageId) && StaticDataManager.StageDesigns.TryGet(stageId, out var design))
            {
                CurrentStageDesign = design;
                style = design.taskDisplayStyle switch
                {
                    StaticDataTaskDisplayStyle.AllAtOnce => TaskStyle.DisplayAll,
                    StaticDataTaskDisplayStyle.Serial => TaskStyle.Serial,
                    StaticDataTaskDisplayStyle.Random => TaskStyle.Random,
                    _ => TaskStyle.None
                };
            }
        }

        public struct TaskControllerFunc
        {
            public string stageId;

            public TaskControllerFunc(string _stageId = "")
            {
                stageId = _stageId ?? string.Empty;
            }
        }
    }
}
