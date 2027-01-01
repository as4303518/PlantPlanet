using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using PlantPlanet.User;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PlantPlanet.Game.FarmProductionArch;


namespace PlantPlanet.Game
{
    public class FarmProductionArch : ProductionArch
    {

        public new FarmProductionArchData aData => base.aData as FarmProductionArchData;
  
       // public List< FarmProductionArchCellData> farmProductionArchDatas => aData .farmProductionArchDatas;


        protected override void Dispose()
        {
            aData?.RemoveFarmProductionDataAtAll();
            base.Dispose();
        }

        public class FarmProductionArchData :ProductionArchData
        {
            /// <summary>
            /// 生產序列數據
            /// </summary>
            public List<FarmProductionArchCellData> farmProductionArchDatas = new List<FarmProductionArchCellData>();

            /// <summary>
            /// 刪除生產資料
            /// </summary>
            /// <param name="data"></param>
            public void RemoveFarmProductionData(FarmProductionArchCellData data)
            {
                data.StopOperation();
                farmProductionArchDatas.Remove(data);
            }
            /// <summary>
            /// 移除所有資料
            /// </summary>
            public void RemoveFarmProductionDataAtAll()
            {
                for (int i = farmProductionArchDatas.Count - 1; i >= 0; i--)
                    farmProductionArchDatas[i].StopOperation();
                farmProductionArchDatas.Clear();
            }

        }

        /// <summary>
        /// 農場加載情況
        /// </summary>
        public class FarmProductionArchCellData : InventoryArchitectureData
        {
            /// <summary>
            /// 倉庫系統
            /// </summary>
            private Inventory inventory;
            /// <summary>
            /// 倉庫系統拾取
            /// </summary>
            public override Inventory Inventory { get { return inventory; } }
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


            public FarmProductionArchCellData(ProductionAndConsumption _pac) 
            {
                pac= _pac;
                
                Productcalc = new CalculateTime(pac.consumeTime);

                var ingKind = pac.GetMainProductionProduct();

                if (ingKind.CheckIngredientIsHaveByProduction())
                {
                    byProductCalc = new CalculateTime(ingKind.GetIngredientByProductionInfo().time);
                    byProductCalc.OnUpdate += SetByProductSpeed;
                }
            }

            

            /// <summary>
            /// 開始工作
            /// </summary>
            /// <returns></returns>
            public void StartWork() 
            {
                if (pac.productIngredient == null || pac.productIngredient.Count <= 0) return;

                Productcalc.OnUpdate += SetProductSpeed;
                Productcalc.StartCalc(null,ProductionByProduct).Forget();

            }


            /// <summary>
            /// 終止生產副產品
            /// </summary>
            private void TerminationProductByProduction() 
            { 
                byProductCalc?.StopResetToZero();
                ProductionByProduct();
            }



            /// <summary>
            /// 生產副產品
            /// </summary>
            private void ProductionByProduct() 
            {
                if (!isProductionByProductBool) 
                {
                    MUser.mUserData.SaveIngredientToInventory(pac);
                    Productcalc.ReStartCalc(null, ProductionByProduct).Forget();
                }
                else
                {
                    byProductCalc.ReStartCalc(null,()=> {
                        MUser.mUserData.SaveIngredientToInventory(pac.GetMainProductionProduct().GetByProduction(),1);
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
                    MUser.mUserData.SaveIngredientToInventory(pac);
                }
                Dispose();


            }
            /// <summary>
            /// 設定主產品生產速度
            /// </summary>
            private void SetProductSpeed()
            {
                Productcalc.SetRecudeValue=MainGameManager.Product;
            }

            /// <summary>
            /// 設定副產品生產速度
            /// </summary>
            private void SetByProductSpeed()
            {
                byProductCalc.SetRecudeValue=MainGameManager.Product;
            }
            /// <summary>
            /// 處置素質
            /// </summary>
            public void Dispose() 
            {
                if (Productcalc!=null)
                {
                    Productcalc.OnUpdate -= SetProductSpeed;
                    Productcalc?.StopResetToZero();
                }
                if (byProductCalc!=null)
                {
                    byProductCalc.OnUpdate -= SetByProductSpeed;
                    byProductCalc?.StopResetToZero();
                }
            }
        }




    }




}
