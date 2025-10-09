using PlantPlanet.Game;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PlantPlanet.Expansion
{
    /// <summary>
    /// 工人方法擴充
    /// </summary>
    public static class WorkerExpansion
    {

        #region ProductionAndConsumptionExpansion
        /// <summary>
        /// 偵測相同的工作任務有幾個角色
        /// </summary>
        /// <param name="list"></param>
        /// <param name="pac"></param>
        /// <returns></returns>
        public static byte StatisticsCountToSamePac(this List<WorkerStateData> list, ProductionAndConsumption pac)
        {
            byte count = 0;
            for (int i = 0; i < list.Count; i++)
            {
                var worker = list[i];
                if (worker.Propose == pac)
                    count++;
            }

            return count;
        }
        /// <summary>
        /// 根據工作任務返回對應的角色
        /// 返回工作任務對應且進度最慢的角色
        /// </summary>
        /// <param name="list"></param>
        /// <param name="pac"></param>
        /// <returns></returns>
        public static WorkerStateData AssignToChara(this List<WorkerStateData> list, ProductionAndConsumption pac)
        {
            WorkerStateData tarWorker = null;
            for (int i = 0; i < list.Count; i++)
            {
                var worker = list[i];
                if (worker.Propose == pac)
                {
                    if (tarWorker == null)
                        tarWorker = worker;
                    //####額外判斷
               /*     else if (worker.CurProgressRateBar < tarWorker.CurProgressRateBar)
                        tarWorker = worker;*/
                }
            }

            return tarWorker;
        }

        /// <summary>
        /// 根據工作任務地點返回最近的閒置角色
        /// </summary>
        /// <param name="list"></param>
        /// <param name="pac"></param>
        /// <returns></returns>
        public static WorkerStateData GetAngleDifferenceWorker(this List<WorkerStateData> list, float tarAngle)
        {
            WorkerStateData tarWorker = null;
            for (int i = 0; i < list.Count; i++)
            {
                var worker = list[i];                                  //離目標更遠                                                                                            離目標更近
                if(tarWorker==null|| MathAngle.GetAngleDifference(tarWorker.move.zPos, tarAngle) > MathAngle.GetAngleDifference(worker.move.zPos, tarAngle))
                    tarWorker = worker;
            } 
            return tarWorker;
        }

        /// <summary>
        /// 根據工人位置選最近的建築
        /// </summary>
        /// <param name="list"></param>
        /// <param name="pac"></param>
        /// <returns></returns>
        public static ArchitectureData GetAngleDifferenceWorker(this WorkerStateData workerData,params ArchitectureData[] list)
        {
            ArchitectureData tarData = null;
            for (int i = 0; i < list.Length; i++)
            {
                var data = list[i];                                  //離目標更遠                                                                                            離目標更近
                if (tarData == null || MathAngle.GetAngleDifference(tarData.LandData.angleToZ, workerData.zPos) > MathAngle.GetAngleDifference(data.LandData.angleToZ,workerData.zPos))
                    tarData = data;
            }
            return tarData;
        }
        #endregion






    }
}