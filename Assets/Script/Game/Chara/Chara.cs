using Common.Support;
using UnityEngine;

namespace PlantPlanet.Game
{

    /// <summary>
    /// 紀錄角色數據,特性,目標,持有物等
    /// </summary>
    public abstract class Chara : PoolObject
    {
        /// <summary>
        /// 角色皮膚
        /// </summary>
        [SerializeField]
        protected CharaSkin skin;

        [SerializeField]
        protected Transform charaFoot;


        [SerializeField]
        public abstract Move move { get; }


        //需要一個初始化的功能(中斷或暫停的需求





    }
}
