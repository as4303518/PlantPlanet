using Common.Support;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using PlantPlanet.Game;
using PlantPlanet.User;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PlantPlanet.Game.ExtraAddition;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 鼓動效能的建築
    /// </summary>
    public class ImproveArch : Architecture<ImproveArch.ImproveArchFunc>
    {

        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns></returns>
        public override async UniTask Init(ImproveArchFunc _func)
        {
            await base.Init(_func);
            SetButtonSetting();
            mFunc.refreshEffectValue();
        }
        private void SetButtonSetting()
        {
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
            //因為建築還未刪，這時候跑加成數據刷新 也只會把沒刪掉的建築算進去
            //mFunc.refreshEffectValue();

        }

        public struct ImproveArchFunc : IArchitectureFunc
        {
            /// <summary>
            /// 建築的類型
            /// </summary>
            private ArchitectureKind kind;
            /// <summary>
            /// 建築的類型
            /// </summary>
            public ArchitectureKind Kind { get { return kind; } }

            /// <summary>
            /// 等級
            /// </summary>
            public byte level;

            /// <summary>
            /// 建築的類型
            /// </summary>
            public byte Level { get { return level; } set { level = value; } }

            /// <summary>
            /// 對應的土地
            /// </summary>
            private PieceLand pieceLand;
            /// <summary>
            /// 顯示土地
            /// </summary>
            public PieceLand Land { get { return pieceLand; } }
            /// <summary>
            /// 開啟鼓舞視窗
            /// </summary>
            public Action OpenArchFunctionBtnList;
            /// <summary>
            /// 獲得該加成的總加成
            /// </summary>
            public Func<PieceLand, ArchitectureKind, byte,List< float>> GetEffectTotalValue;
            /// <summary>
            /// 重新統整加成
            /// (升級，銷毀，加成變動時用
            /// </summary>
            public Action refreshEffectValue;

            public ImproveArchFunc(PieceLand _land, ArchitectureKind _kind, byte _level,
                Action _OpenArchFunctionBtnList, Func<PieceLand, 
                    ArchitectureKind, byte, List<float>> _GetEffectTotalValue, Action _refreshEffectValue)
            {
                level = _level;
                pieceLand = _land;
                kind = _kind;
                OpenArchFunctionBtnList = _OpenArchFunctionBtnList;
                GetEffectTotalValue = _GetEffectTotalValue;
                refreshEffectValue= _refreshEffectValue;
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
