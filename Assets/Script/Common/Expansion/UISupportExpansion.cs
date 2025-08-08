using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


namespace Support.Expansion
{
    /// <summary>
    /// UI輔助功能
    /// </summary>
    public static class UISupportExpansion
    {
        /// <summary>
        /// 設定UI互動
        /// </summary>
        /// <param name="mono"></param>
        /// <param name="_switch"></param>
        public static void SwitchEventSystem(this MonoBehaviour mono,bool _switch)
        {
            EventSystem.current.enabled = _switch;
        }


    }

}
