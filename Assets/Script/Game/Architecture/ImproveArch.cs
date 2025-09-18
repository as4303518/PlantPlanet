using Common.Support;
using Cysharp.Threading.Tasks;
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
            archBtn.onClick.AddListener(() => mFunc.OpenImproveArchPopup(this).Forget());
        }

        /// <summary>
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

                arr[i] = new EffectAdditionValue()
                {
                    //global= (effects[i].addStyle== additionStyle.Global|| effects[i].addStyle == additionStyle.GlobalLand|| effects[i].addStyle == additionStyle.GlobalArchType),
                    global = effects[i].addStyle switch
                    { 
                         additionStyle.Global=>true,
                         additionStyle.GlobalLand=>true,
                        additionStyle.GlobalArchType=>true,
                        _ =>false
                    },
                    addType = effects[i].addType,
                    value = valueList[i]
                };

            }

            return arr;
        }

        /// <summary>
        /// 建築升級設定
        /// </summary>
        public void LevelUpValueSetting()
        {
            mFunc.refreshEffectValue();
        }
        protected override void Dispose()
        {
            mFunc.refreshEffectValue();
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
            public Func<ImproveArch, UniTask> OpenImproveArchPopup;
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
                Func<ImproveArch, UniTask> _OpenImproveArchPopup, Func<PieceLand, 
                    ArchitectureKind, byte, List<float>> _GetEffectTotalValue, Action _refreshEffectValue)
            {
                level = _level;
                pieceLand = _land;
                kind = _kind;
                OpenImproveArchPopup = _OpenImproveArchPopup;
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
