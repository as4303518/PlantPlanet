using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Cysharp.Threading.Tasks;
using Common.Support;


namespace PlantPlanet.Game { 

    public class Move 
    {

        /// <summary>
        /// 角色在星球上的位置(角色在z軸的位置)
        /// </summary>
        public float zPos = 0;
        /// <summary>
        /// 走路狀態
        /// </summary>
        public MoveType moveType = MoveType.Idle;
        /// <summary>
        /// 回傳角度 回調
        /// </summary>
        public Action<float> OnCharaAngleCb = null;
        /// <summary>
        /// 移動計算
        /// </summary>
        public CalculateTime moveCalc = null;

        #region Public Func

        /// <summary>
        /// 移動角色至指定位置
        /// </summary>
        /// <param name="angle"></param>
        /// <returns></returns>
        public async UniTask MoveChara(float angle,Action<CharaDirection> cb)
        {
            //根據角度位置計算向左向右
            //之後根據自己位置計算加減一格的星球土地是否能通過
            var direction = JudgeMoveDirection(angle);

            if (!PlanetDataCalc.MoveHinder(direction, zPos, angle)) 
            {
                await NormalMoveToTargetAngle(angle);
            }
            else//計算反向是否有路
            {
                switch (direction) {

                    case CharaDirection.Right:
                        if (!PlanetDataCalc.MoveHinder(CharaDirection.Left,  zPos,angle)) 
                        {
                            await ReverseMoveToTargetAngle(angle);
                        }
                        else
                        {
                            direction = CharaDirection.None;
                        }
                        break;

                    case CharaDirection.Left:
                        if (!PlanetDataCalc.MoveHinder(CharaDirection.Right,  zPos, angle))
                        {
                            await ReverseMoveToTargetAngle(angle);
                        }
                        else
                        {
                            direction = CharaDirection.None;
                        }
                        break;
                }
            }
            cb(direction);

        }
        /// <summary>
        /// 判斷角色的移動方向
        /// </summary>
        /// <param name="angle"></param>
        /// <returns></returns>
        private CharaDirection JudgeMoveDirection(float angle)
        {
            return MathAngle.JudgeMoveDirection( zPos, angle);
        }
        /// <summary>
        /// 設置角色移動到星球的角度
        /// </summary>
        /// <param name="_targetAngle"></param>
        /// <returns></returns>
        private async UniTask NormalMoveToTargetAngle(float _targetAngle)
        {
            if (moveType == MoveType.Idle)
            {
                moveType = MoveType.Move;
                await MoveToAngle(_targetAngle);
                moveType = MoveType.Idle;
            }
            else
            {
                Debug.Log("移動中 無法變更位置");
            }
        }
        /// <summary>
        /// 設置角色移動到星球的角度(繞遠路版 
        /// </summary>
        /// <param name="_targetAngle"></param>
        /// <returns></returns>
        private async UniTask ReverseMoveToTargetAngle(float _targetAngle)
        {
            if (moveType == MoveType.Idle)
            {
                moveType = MoveType.Move;
                float resverseAngle = 0;


                // -710-510   150

                switch (JudgeMoveDirection(_targetAngle)) {

                    case CharaDirection.Left:
                        Debug.Log("左邊比較近 所以往右");
                        resverseAngle =  zPos - 179;
                        break;

                    case CharaDirection.Right:
                        Debug.Log("右邊比較近 所以往左");
                        resverseAngle =  zPos + 179;
                        break;
                
                }

                await MoveToAngle(resverseAngle);
                await MoveToAngle(_targetAngle);
                moveType = MoveType.Idle;
            }
            else
            {
                Debug.Log("移動中 無法變更位置");
            }
        }



        /// <summary>
        /// 設置角色移動到星球的角度
        /// </summary>
        /// <param name="_targetAngle"></param>
        /// <returns></returns>
        private async UniTask MoveToAngle(float _targetAngle)
        {
            var dis = Mathf.DeltaAngle( zPos, _targetAngle);
            if(moveCalc!=null) moveCalc.Dispose();
            moveCalc = new CalculateTime(dis, MoveSpeed());

            await moveCalc.StartCalc((str, f) =>
            {
                moveCalc.SetRecudeValue = MoveSpeed();
                var angleZ = Mathf.MoveTowardsAngle( zPos, _targetAngle, Time.deltaTime * MoveSpeed());
                zPos = angleZ;
                OnCharaAngleCb?.Invoke(zPos);
            });
            OnCharaAngleCb?.Invoke(_targetAngle);
        }

        public void StopMove() 
        {
            moveCalc?.Dispose();

        
        }


        /// <summary>
        /// 角色移動速度
        /// </summary>
        /// <returns></returns>
        public float MoveSpeed() 
        {
            return MainGameManager.Instance.aData.speed * 10;
        }

        /// <summary>
        /// 處置
        /// </summary>
        public void Dispose() 
        {
            OnCharaAngleCb = null;
        }

        #endregion



        #region Enum
        /// <summary>
        /// 角色移動的狀態
        /// </summary>
        public enum MoveType
        {
            Idle,
            Move,
            Run
        }

        /// <summary>
        /// 角色移動方向
        /// </summary>
        public enum CharaDirection
        {
            None,
            Right,
            Left
        }

        #endregion
    }



}//--  PlantPlanet.Game