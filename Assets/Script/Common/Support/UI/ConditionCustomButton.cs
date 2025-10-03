using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Common.Support
{
    /// <summary>
    /// 條件判斷變化按鈕
    /// </summary>
    public class ConditionCustomButton : CustomButton
    {



        private ConditionCustomButtonFunc mFunc;

        public async UniTask JudgeCondition(ConditionCustomButtonFunc _func)
        {
            mFunc = _func;
            await Judge();
        }

        /// <summary>
        /// 判斷條件
        /// </summary>
        private async UniTask Judge() 
        {
            if (mFunc.onJudge== null || mFunc .onJudge()) 
            {
                interactable = true;
                SetBtnImg(mFunc.passSpritePath).Forget();
                await mFunc.passStr.eTranslate(str => SetChildBtnText(str));

            }
            else
            {
                interactable = false;
                SetBtnImg(mFunc.failSpritePath).Forget();
                await mFunc.failStr.eTranslate(str => SetChildBtnText(str));
            }
        
        
        }

        public struct ConditionCustomButtonFunc 
        {

            /// <summary>
            /// 條件通過的sprite
            /// </summary>
            public string passSpritePath;
            /// <summary>
            /// 條件通過的文字
            /// </summary>
            public UICodeName passStr;
            /// <summary>
            /// 條件失敗的sprite
            /// </summary>
            public string failSpritePath;
            /// <summary>
            /// 條件失敗的文字
            /// </summary>
            public UICodeName failStr;
            /// <summary>
            /// 判斷式
            /// </summary>
            public Func<bool> onJudge;

            public ConditionCustomButtonFunc(Func<bool> _onJudge,string _passSpritePath, UICodeName _passStr, string _failSpritePath, UICodeName _failStr) 
            { 
                onJudge = _onJudge;
                passStr = _passStr;
                passSpritePath = _passSpritePath;
                failSpritePath = _failSpritePath;
                failStr = _failStr;
            
            
            }
        }


    }
}