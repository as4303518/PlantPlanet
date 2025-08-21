using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Common
{

    /// <summary>
    /// 紀錄與輔助性質的popupManager
    /// 可能會需要彈窗歷史紀錄，上一個最後彈窗的開啟樣式，轉場運鏡等
    /// </summary>
    public class PopupManager : SingletonMonoBehaviour<PopupManager>
    {
        /// <summary>
        /// 彈窗母物件
        /// </summary>
        [SerializeField]
        private Transform popupParent;

        private FixedSizeQueue<BasePopupParam> PopupParams=new FixedSizeQueue<BasePopupParam>(5);


        public async UniTask OpenPopup(BasePopup popup)
        {
            popup.transform.SetParent(popupParent);
            popup.GetComponent<RectTransform>().anchoredPosition=new Vector2(0, 0);
            popup.transform.localScale = Vector3.one;
            popup.transform.localEulerAngles = Vector3.zero;
            popup.gameObject.SetActive(true);
            PopupParams.Enqueue(popup.Param);
            await popup.TweenIn();
        }

        /// <summary>
        /// 因為會出現在不同的parent上 有時會在PieceCanvas或popup上
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public void CreateTipPopup(Transform parent,TipPopup.TipPopupFunc func)
        {
            var sp = this.Spawn(PoolObjectType.TipPopup);
            sp.transform.SetParent(parent);
            sp.transform.localEulerAngles = Vector3.zero;
            sp.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
            sp.transform.localScale = Vector3.one;
            sp.GetComponent<TipPopup>().Init(func);
        }
        /// <summary>
        /// 生成告示(告知玩家訊息)
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public void CreateNotice(string content)
        {
            Debug.Log("create=>" + content);
        }



    }
}
