using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Game
{

    /// <summary>
    /// 紀錄角色數據,特性,目標,持有物等
    /// </summary>
    public class Chara : MonoBehaviour
    {
        /// <summary>
        /// 角色的任務目標
        /// </summary>
        public List<CharaEvent> taskPurpose=new List<CharaEvent>();
        /// <summary>
        /// 腳色當前在執行的動作(如有中斷或暫停的需求可以調用
        /// </summary>
        public Coroutine curAction = null;

        public Move move = null;

        public void Awake()
        {
            move = GetComponent<Move>();
        }


        //需要一個初始化的功能(中斷或暫停的需求







    }
}
