using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Data
{

    public struct Quest
    {
        /// <summary>
        /// 任務編號
        /// </summary>
        public uint num;
        /// <summary>
        /// 任務狀態
        /// </summary>
        public QuestState state;
            
        //完成日期?  可以讓npc說出來

    }
    /// <summary>
    /// 任務狀態
    /// </summary>
    public enum QuestState
    {
        /// <summary>
        /// 未開啟
        /// </summary>
        None,
        /// <summary>
        /// 啟用任務未完成
        /// </summary>
        Enabled,
        /// <summary>
        /// 任務完成
        /// </summary>
        Finish,
    }

}//--------------namespace PlantPlanet.Game
