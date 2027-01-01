using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PlantPlanet.Game.ImproveArch;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 鼓動效能的建築
    /// </summary>
    public class ImproveArch : Architecture<ImproveArchData, ImproveArchFunc>
    {

        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns></returns>
        public override async UniTask Init(ImproveArchData data, ImproveArchFunc _func)
        {
            await base.Init(data,_func);
            SetButtonSetting();
            mFunc.refreshEffectValue();
        }

        private void SetButtonSetting()
        {
            archBtn.onClick.RemoveAllListeners();
            archBtn.onClick.AddListener(() => mFunc.OpenArchFunctionBtnList());
        }

     /*   /// <summary>
        /// 獲得所有相應加成的數值
        /// </summary>
        /// <returns></returns>
        public EffectAdditionValue[] GetEffectValueArray() 
        {
            var effects = Kind.GetInfo().extraAdditions;
            var valueList = mFunc.GetEffectTotalValue(mFunc.Land, Kind, mFunc.level);
            EffectAdditionValue[] arr= new EffectAdditionValue[effects.Length];
            for (int i=0;i<arr.Length;i++) 
            {
                Debug.Log("測試=>" + JsonConvert.SerializeObject(valueList));
                
                arr[i]= new EffectAdditionValue()
                {
                    global = effects[i].addStyle switch
                    {
                        additionStyle.Global => true,
                        additionStyle.GlobalLand => true,
                        additionStyle.GlobalArchType => true,
                        _ => false
                    },
                    addType = effects[i].addType,
                    value = valueList[i]
                };
            }

            return arr;
        }*/

        /// <summary>
        /// 建築升級設定
        /// </summary>
        public void LevelUpValueSetting()
        {
            mFunc.refreshEffectValue();
        }
        protected override void Dispose()
        {
            base.Dispose();
            //因為建築還未刪，這時候跑加成數據刷新 也只會把沒刪掉的建築算進去
            //mFunc.refreshEffectValue();

        }

        public class ImproveArchData : ArchitectureData
        {


        }


        public struct ImproveArchFunc : IArchitectureFunc
        {
            /// <summary>
            /// 對應的土地
            /// </summary>
            private PieceLand pieceLand;
            /// <summary>
            /// 顯示土地
            /// </summary>
            public PieceLand Land { get { return pieceLand; } }

            /// <summary>
            /// 對應的土地
            /// </summary>
            private bool tweenIn;
            /// <summary>
            /// 顯示土地
            /// </summary>
            public bool TweenIn { get { return tweenIn; } }

            /// <summary>
            /// 開啟鼓舞視窗
            /// </summary>
            public Action OpenArchFunctionBtnList;
            /// <summary>
            /// 重新統整加成
            /// (升級，銷毀，加成變動時用
            /// </summary>
            public Action refreshEffectValue;

            public ImproveArchFunc(PieceLand _land, Action _OpenArchFunctionBtnList, Action _refreshEffectValue,bool _tweenIn=true)
            {
                pieceLand = _land;
                OpenArchFunctionBtnList = _OpenArchFunctionBtnList;
                refreshEffectValue= _refreshEffectValue;
                tweenIn= _tweenIn;
            }


        }




        /// <summary>
        /// 返回效果的結果
        /// </summary>
        public struct EffectAdditionValue 
        {
            /// <summary>
            /// 加成類型
            /// </summary>
            public bool global;

            /// <summary>
            /// 加成類型
            /// </summary>
            public ArchitectureType addType;

            /// <summary>
            /// 總加成值
            /// </summary>
            public float value;

        }

    }
}//----------------namespace
