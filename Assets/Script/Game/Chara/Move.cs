using System;
using Common.Support;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace PlantPlanet.Game
{
    public class Move : IDisposable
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
        /// 回傳角度回調
        /// </summary>
        public Action<float> OnCharaAngleCb = null;

        /// <summary>
        /// 移動計算
        /// </summary>
        public CalculateTime moveCalc = null;

        #region Public Func

        /// <summary>
        /// 移動角色至指定位置（僅在確實抵達時觸發 cb，被中斷或無路可走時不觸發）
        /// </summary>
        public async UniTask MoveChara(float angle, Action cb = null)
        {
            var direction = JudgeMoveDirection(angle);
            bool completed = false;

            if (!PlanetDataCalc.MoveHinder(direction, zPos, angle))
            {
                completed = await NormalMoveToTargetAngle(angle);
            }
            else
            {
                switch (direction)
                {
                    case CharaDirection.Right:
                        if (!PlanetDataCalc.MoveHinder(CharaDirection.Left, zPos, angle))
                            completed = await ReverseMoveToTargetAngle(angle);
                        break;

                    case CharaDirection.Left:
                        if (!PlanetDataCalc.MoveHinder(CharaDirection.Right, zPos, angle))
                            completed = await ReverseMoveToTargetAngle(angle);
                        break;
                }
            }

            if (completed)
                cb?.Invoke();
        }

        private CharaDirection JudgeMoveDirection(float angle)
        {
            return MathAngle.JudgeMoveDirection(zPos, angle);
        }

        /// <summary>
        /// 設置角色移動到星球的角度
        /// </summary>
        private async UniTask<bool> NormalMoveToTargetAngle(float _targetAngle)
        {
            if (moveType != MoveType.Idle)
            {
                Debug.Log("移動中 無法變更位置");
                return false;
            }

            moveType = MoveType.Move;
            try
            {
                return await MoveToAngle(_targetAngle);
            }
            finally
            {
                moveType = MoveType.Idle;
            }
        }

        /// <summary>
        /// 設置角色移動到星球的角度（繞遠路版）
        /// </summary>
        private async UniTask<bool> ReverseMoveToTargetAngle(float _targetAngle)
        {
            if (moveType != MoveType.Idle)
            {
                Debug.Log("移動中 無法變更位置");
                return false;
            }

            moveType = MoveType.Move;
            try
            {
                float reverseAngle = 0f;
                switch (JudgeMoveDirection(_targetAngle))
                {
                    case CharaDirection.Left:
                        Debug.Log("左邊比較近 所以往右");
                        reverseAngle = zPos - 179f;
                        break;

                    case CharaDirection.Right:
                        Debug.Log("右邊比較近 所以往左");
                        reverseAngle = zPos + 179f;
                        break;
                }

                if (!await MoveToAngle(reverseAngle)) return false;
                return await MoveToAngle(_targetAngle);
            }
            finally
            {
                moveType = MoveType.Idle;
            }
        }

        /// <summary>
        /// 依絕對角度差移動至目標角度（修正負角度差會直接瞬移的 Bug）
        /// </summary>
        private async UniTask<bool> MoveToAngle(float _targetAngle)
        {
            float dis = Mathf.Abs(Mathf.DeltaAngle(zPos, _targetAngle));
            if (dis <= 0.001f)
            {
                zPos = _targetAngle;
                OnCharaAngleCb?.Invoke(zPos);
                return true;
            }

            moveCalc?.Dispose();
            moveCalc = new CalculateTime(dis, MoveSpeed());

            bool completed = await moveCalc.StartCalc((str, f) =>
            {
                float speed = MoveSpeed();
                moveCalc.SetRecudeValue = speed;
                zPos = Mathf.MoveTowardsAngle(zPos, _targetAngle, Time.deltaTime * speed);
                OnCharaAngleCb?.Invoke(zPos);
            });

            if (!completed) return false;

            zPos = _targetAngle;
            OnCharaAngleCb?.Invoke(_targetAngle);
            return true;
        }

        public void StopMove()
        {
            moveCalc?.Dispose();
            moveCalc = null;
            moveType = MoveType.Idle;
        }

        /// <summary>
        /// 角色移動速度
        /// </summary>
        public float MoveSpeed()
        {
            return MainGameManager.Instance.aData.speed * 10f;
        }

        /// <summary>
        /// 處置
        /// </summary>
        public void Dispose()
        {
            StopMove();
            OnCharaAngleCb = null;
        }

        #endregion

        #region Enum

        public enum MoveType
        {
            Idle,
            Move,
            Run
        }

        public enum CharaDirection
        {
            None,
            Right,
            Left
        }

        #endregion
    }
}
