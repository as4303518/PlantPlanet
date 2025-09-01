using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Cysharp.Threading.Tasks;


namespace PlantPlanet.Game { 

    public class Move : MonoBehaviour
    {

        //event list 紀錄腳色的執行事件

        // Start is called before the first frame update
       // [Range(0, 360)]
        [SerializeField] protected float targetAngle = 0;

        /// <summary>
        /// 現在角度下的土地
        /// </summary>
        [SerializeField] private GameObject underPiece=null;
        /// <summary>
        /// 角色轉動z軸的物件
        /// </summary>
        [SerializeField] private Transform charaFoot = null;

        public float TargetAngle { get { return targetAngle; } set { targetAngle = value; } }

        public float selfAngle { get { return charaFoot.eulerAngles.z; } }

        [SerializeField] protected float speed = 1;
        public MoveType moveType = MoveType.Idle;

        #region Public Func

        //如果要反方向(未來地圖封鎖用,可能要先+180

        //後續要判斷路上是否有障礙物,如果有則反方向,反方向如果也有,則不能移動


        //中心點跟土地範圍要計算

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

            if (!PlanetDataCalc.MoveHinder(direction, charaFoot.eulerAngles.z, angle)) 
            {
                await NormalMoveToTargetAngle(angle);
            }
            else//計算反向是否有路
            {
                switch (direction) {

                    case CharaDirection.Right:
                        if (!PlanetDataCalc.MoveHinder(CharaDirection.Left, charaFoot.eulerAngles.z,angle)) 
                        {
                            await ReverseMoveToTargetAngle(angle);
                        }
                        else
                        {
                            direction = CharaDirection.None;
                        }
                        break;

                    case CharaDirection.Left:
                        if (!PlanetDataCalc.MoveHinder(CharaDirection.Right, charaFoot.eulerAngles.z, angle))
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
            underPiece = PlanetDataCalc.GetPieceLandInfoFormAngle(direction, angle).gameObject;
            cb(direction);

        }
        /// <summary>
        /// 判斷角色的移動方向
        /// </summary>
        /// <param name="angle"></param>
        /// <returns></returns>
        private CharaDirection JudgeMoveDirection(float angle)
        {
            if (MathAngle.CalcAngleFor0To360(angle-charaFoot.eulerAngles.z)<=180) {
                return CharaDirection.Left;
            }
            else
            {
                return CharaDirection.Right;
            }
        }
        /// <summary>
        /// 設置角色移動到星球的角度
        /// </summary>
        /// <param name="_targetAngle"></param>
        /// <returns></returns>
        public async UniTask NormalMoveToTargetAngle(float _targetAngle)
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
        public async UniTask ReverseMoveToTargetAngle(float _targetAngle)
        {
            if (moveType == MoveType.Idle)
            {
                moveType = MoveType.Move;
                float resverseAngle = 0;


                // -710-510   150

                switch (JudgeMoveDirection(_targetAngle)) {

                    case CharaDirection.Left:
                        Debug.Log("左邊比較近 所以往右");
                        resverseAngle = charaFoot.eulerAngles.z - 179;
                        break;

                    case CharaDirection.Right:
                        Debug.Log("右邊比較近 所以往左");
                        resverseAngle = charaFoot.eulerAngles.z + 179;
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
            

           // while (Mathf.Abs(Mathf.Abs(CalcAngle(charaFoot.eulerAngles.z)) - Mathf.Abs(CalcAngle( _targetAngle % 360))) > 0.1f)

            while (Mathf.Abs(MathAngle.CalcAngleForNegativeTo180(charaFoot.eulerAngles.z) - MathAngle.CalcAngleForNegativeTo180(_targetAngle % 360)) > 0.1f
                && Mathf.Abs(MathAngle.CalcAngleForNegativeTo180(charaFoot.eulerAngles.z) - MathAngle.CalcAngleForNegativeTo180(_targetAngle % 360)) < 359f)
            {
               // Debug.Log("自己的angle=>" + charaFoot.eulerAngles.z + "絕對值=>" + Mathf.Abs(charaFoot.eulerAngles.z));
               // Debug.Log("目標的angle=>" + _targetAngle + "絕對值=>" + Mathf.Abs(_targetAngle % 360));
               
                var angleZ = Mathf.MoveTowardsAngle(charaFoot.eulerAngles.z, _targetAngle, Time.deltaTime * speed * 10);
                charaFoot.eulerAngles = new Vector3(0, 0, angleZ);
                await UniTask.Yield();
            }
            //Debug.Log("已到達位置");
            charaFoot.eulerAngles = new Vector3(0, 0, _targetAngle);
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