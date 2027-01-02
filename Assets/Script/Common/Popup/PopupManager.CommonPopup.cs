using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Common
{
    /// <summary>
    /// 紀錄公共Popup
    /// </summary>
    public partial class PopupManager 
    {
        [SerializeField]
        private GameObject confirmPopupPrefab;
        [SerializeField]
        private GameObject productConditionInfoPopupPrefab;

        #region Common Popup 彈窗類 必須玩家自主離開
        /// <summary>
        /// 確認彈窗
        /// </summary>
        /// <param name="func"></param>
        /// <returns></returns>
        public async UniTask OpenConfirmPopup(ConfirmPopup.ConfirmPopupFunc func, bool sameCloseBtn = false)
        {
            var sp = FindPopupFromPopupParent<ConfirmPopup>(confirmPopupPrefab, isCommon: true);

            if (sameCloseBtn) func.cancelCb = () => sp.OnClickCloseBtn().Forget();

            await OpenPopup(sp,
                async () => {
                await sp.Init(func);
            });

        }
        /// <summary>
        /// 開啟細項消耗與生產資訊
        /// </summary>
        /// <param name="pac"></param>
        /// <returns></returns>
        public async UniTask OpenConsumeInfoPopup(ProductionAndConsumption pac)
        {

            var spPopup = FindPopupFromPopupParent<ProductConditionInfoPopup>(productConditionInfoPopupPrefab, isCommon: true);

            await OpenPopup(spPopup,
                async () =>
                {
                    await spPopup.Init(pac);
                });
        }
        #endregion

        #region CommonTip 提示類 (通常隨時間消逝，自帶canvas)
        /// <summary>
        /// 因為會出現在不同的parent上 有時會在PieceCanvas或popup上
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public void CreateTipPopup(Transform parent, TipText.TipTextFunc func)
        {
            if (CommonUIPool.Instance == null) return;
            var tip = CommonUIPool.Instance.RentTipText(parent, active: false);
            if (tip != null)
                tip.Init(func);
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
        #endregion
    }
}//------namespace
