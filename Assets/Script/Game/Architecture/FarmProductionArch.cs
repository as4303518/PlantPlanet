using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using PlantPlanet.User;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PlantPlanet.Game
{
    public class FarmProductionArch : ProductionArch
    {
        /// <summary>
        /// 生產序列數據
        /// </summary>
         public List<FarmProductionArchData> farmProductionArchDatas = new List<FarmProductionArchData>();

        private void Update()
        {
            SettingDataCalcReduceValue();
        }

        /// <summary>
        /// 實時更新產品生成的減少值
        /// </summary>
        private void SettingDataCalcReduceValue()
        {
            for (int i = 0; i < farmProductionArchDatas.Count; i++)
            {
                var data = farmProductionArchDatas[i];
                data.SettingCalcReduceValue(MainGameManager.Instance.aData.product);
                //farmProductionArchDatas[i]
            }
        }
        /// <summary>
        /// 刪除生產資料
        /// </summary>
        /// <param name="data"></param>
        public void RemoveFarmProductionData(FarmProductionArchData data) 
        { 
            data.StopOperation();
            farmProductionArchDatas.Remove(data);
        }
        /// <summary>
        /// 移除所有資料
        /// </summary>
        private void RemoveFarmProductionDataAtAll() 
        { 
            for(int i=0;i<farmProductionArchDatas.Count;i++) RemoveFarmProductionData(farmProductionArchDatas[i]);
            farmProductionArchDatas.Clear();
        }

        protected override void Dispose()
        {
            RemoveFarmProductionDataAtAll();
            base.Dispose();
        }

        /// <summary>
        /// 農場加載情況
        /// </summary>
        public class FarmProductionArchData 
        {
            /// <summary>
            /// 產品生產與消耗資訊
            /// </summary>
            public ProductionAndConsumption pac;

            /// <summary>
            /// 檢查是否有副產品
            /// 控制開啟副產品按鈕是否出現
            /// </summary>
            public bool haveProductionByProductBool=> pac.GetMainProductionProduct().CheckIngredientIsHaveByProduction();

             

            /// <summary>
            /// 是否生產副產品
            /// 沒副產品的永遠是false
            /// </summary>
            private bool isProductionByProductBool;

            public bool IsProductionByProductBool { 
                get { return isProductionByProductBool; }
                set 
                {
                    if (!value)
                    {
                        isProductionByProductBool = value;
                        if (Productcalc.GetLoadingPercent() >= 1)
                        {
                            TerminationProductByProduction();
                        }
                    }
                    else
                    {
                        isProductionByProductBool = value;
                    }

                    

                } }

            /// <summary>
            /// 生產進度狀態
            /// </summary>
            public CalculateTime Productcalc;

            /// <summary>
            /// 副產品進度狀態
            /// </summary>
            public CalculateTime byProductCalc;


            public FarmProductionArchData(ProductionAndConsumption _pac) 
            {
                pac= _pac;
                
                Productcalc = new CalculateTime(pac.consumeTime);

                var ingKind = pac.GetMainProductionProduct();

                if (ingKind.CheckIngredientIsHaveByProduction())
                byProductCalc = new CalculateTime(ingKind.GetIngredientByProductionInfo().time);
            }

            

            /// <summary>
            /// 開始工作
            /// </summary>
            /// <returns></returns>
            public void StartWork() 
            {
                if (pac.productIngredient == null || pac.productIngredient.Count <= 0) return;

                     Productcalc.StartCalc(null,ProductionByProduct).Forget();

            }

            /// <summary>
            /// 終止生產副產品
            /// </summary>
            private void TerminationProductByProduction() 
            { 
                byProductCalc?.ResetToZero();
                ProductionByProduct();
            }



            /// <summary>
            /// 生產副產品
            /// </summary>
            private void ProductionByProduct() 
            {
                if (!isProductionByProductBool) 
                {
                    MUser.mUserData.DepositIngredient(pac);
                    Productcalc.ReStartCalc(null, ProductionByProduct).Forget();
                }
                else
                {
                    byProductCalc.ReStartCalc(null,()=> {
                        MUser.mUserData.DepositIngredient(pac.GetMainProductionProduct().GetByProduction(),1);
                        ProductionByProduct();
                    }).Forget();
                }
            }
            /// <summary>
            /// 暫停運作
            /// </summary>
            public void StopOperation() 
            {
                //如果主產品已經生好 獲得獎勵
                if (Productcalc.GetLoadingPercent()>1) 
                {
                    MUser.mUserData.DepositIngredient(pac);
                }
                Dispose();


            }


            public void SettingCalcReduceValue(float reduce) 
            { 
                Productcalc.SetRecudeValue=reduce;
                if(isProductionByProductBool)
                byProductCalc.SetRecudeValue = reduce;
            
            }


            public void Dispose() 
            {
                Productcalc?.ResetToZero();
                byProductCalc?.ResetToZero();
            }
        }




    }




}
