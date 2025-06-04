using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 角色被委派的行為目標=>
    /// </summary>
    public class CharaEvent
    {
        public CharaEventType eventType = CharaEventType.None;

        /// <summary>
        /// 角色的任務目的
        /// </summary>
        public enum CharaEventType
        {
            None,
            Transport,
            Collection,


        }
    }
}
