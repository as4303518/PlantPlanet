using UnityEngine;


namespace PlantPlanet.Game
{

    public static class PlanetDataCalc
    {

        /// <summary>
        /// 每片土地間的區間
        /// </summary>
        /// <returns></returns>
        public static int CurrentPlanetRadian()
        {
            return MainGameManager.Instance.curPlanet.Radian;
        }

        /// <summary>
        /// 檢查角色往該方向是否會經過路障
        /// </summary>
        /// <param name="direction"></param>
        /// <param name="selfAngle"></param>
        /// <param name="tarAngle"></param>
        /// <returns></returns>
        public static bool MoveHinder(Move.CharaDirection direction, float selfAngle, float tarAngle)
        {
            //間隔(正數或負數
            int interval = 0;
            switch (direction)
            {
                case Move.CharaDirection.Left:
                    interval = CurrentPlanetRadian();
                    break;

                case Move.CharaDirection.Right:
                    interval = -CurrentPlanetRadian();
                    break;
            }

            var pieceUnderOfFoot = GetPieceLandInfoFormAngle(direction, MathAngle.CalcAngleFor0To360(selfAngle));

            if (pieceUnderOfFoot.getObstacle) 
            {
                return true;
            }
            var tarPieceOfFoot = GetPieceLandInfoFormAngle(direction, MathAngle.CalcAngleFor0To360(tarAngle));
            if (tarPieceOfFoot.getObstacle)
            {
                return true;
            }

            PieceLand piece = null;
            int i = 0;
            //每個經過的地面都檢查
            while (piece!=tarPieceOfFoot)
            {
                piece = GetPieceLandInfoFormAngle(direction, selfAngle + i * interval);
                if (piece.getObstacle)
                {
                    return true;
                }
                i++;
            }

            return false;
        }

        /// <summary>
        /// 獲得指定角度的土地
        /// </summary>
        /// <param name="mAngle"></param>
        /// <param name="tarAngle"></param>
        /// <returns></returns>
        public static PieceLand GetPieceLandOfAngle(float mAngle,float tarAngle)
        {
            var dir = MathAngle.JudgeMoveDirection(mAngle, tarAngle);
            return GetPieceLandInfoFormAngle(dir, tarAngle);
        }
        /// <summary>
        /// 根據角度拿對應位置的土地資訊
        /// </summary>
        /// <param name="direction">根據方向判斷 當下的角色移動位置,如果有土地重疊,則拿舊有的(ex: 30度會有兩塊土地同時交會 則拿來時方向的</param>
        /// <param name="angle"></param>
        /// <returns></returns>
        public static PieceLand GetPieceLandInfoFormAngle(Move.CharaDirection direction, float angle)
        {

            var tarAngle = MathAngle.CalcAngleFor0To360(angle);
            var piece = MainGameManager.Instance.curPlanet.pieceLIst.Find(p => p.anglePosition == tarAngle);

            //要另外計算角度問題 例如角度大減角度小350-10 340該如何計算 是以角度兼具除2去判斷? 如果角度加上弧度/2大於360則除以360
            if (piece == null)
            {
                float dis = (float)CurrentPlanetRadian() / 2f;//22.5
                var resList = MainGameManager.Instance.curPlanet.pieceLIst.FindAll(
                    p =>
                  {
                      //  20    7  350    358   
                      //先計算每片土地是否在弧度的誤差範圍(也就是以該土地角度中心點拓展出去,該角度是否包含在土地上
                      var calcResult = Mathf.Abs(p.anglePosition - tarAngle);

                      if (calcResult>180) {

                          calcResult = 180 - (calcResult % 180);//算出實際最短的差距
                      
                      }
                        //最短的差距都還在範圍裡 返回true
                      return calcResult <= dis;
                  }

                );


                if (resList.Count > 1)
                {
                    float tarFloat = 0;
                    switch (direction)
                    {
                        //10 16 20
                        case Move.CharaDirection.Right:
                            tarFloat = tarAngle + 1f;
                            
                            break;

                        case Move.CharaDirection.Left:
                             tarFloat = tarAngle - 1f;
                            break;
                    }
                    return GetPieceLandInfoFormAngle(direction, tarFloat);
                }
                else
                {
                    piece =resList[0];
                }

            }
            return piece;
        }


    }//---------class

}//-------------namespace
