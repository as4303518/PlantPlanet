using System.Collections.Generic;
using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.StaticData;
using PlantPlanet.User;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 建築獨立倉庫實體（純 C#，供 ProductionArchData / FarmProductionArchCellData 使用）
    /// </summary>
    public class ArchitectureInventory : Inventory
    {
        private readonly Dictionary<string, int> _items = new Dictionary<string, int>(System.StringComparer.Ordinal);
        protected override Dictionary<string, int> inventoryQuantity => _items;
    }

    /// <summary>
    /// 生產建築數據模型
    /// </summary>
    public class ProductionArchData : InventoryArchitectureData
    {
        /// <summary>
        /// 倉庫系統
        /// </summary>
        private readonly Inventory inventory = new ArchitectureInventory();

        /// <summary>
        /// 倉庫系統拾取
        /// </summary>
        public override Inventory Inventory => inventory;

        /// <summary>
        /// 處置
        /// </summary>
        public void Dispose()
        {
            Inventory?.InventoryQuantity?.Clear();

            if (workerDataList != null)
            {
                for (int i = 0; i < workerDataList.Count; i++)
                    workerDataList[i].SetIdleToWorker();
                workerDataList.Clear();
            }

            ingredientStateList?.Clear();
        }
    }

    /// <summary>
    /// 農場生產建築數據模型
    /// </summary>
    public class FarmProductionArchData : ProductionArchData
    {
        /// <summary>
        /// 生產序列數據
        /// </summary>
        public List<FarmProductionArchCellData> farmProductionArchDatas = new List<FarmProductionArchCellData>();

        /// <summary>
        /// 刪除生產資料
        /// </summary>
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
    /// 農場單格生產資料模型
    /// </summary>
    public class FarmProductionArchCellData : InventoryArchitectureData, ISaveableModel<FarmCellSaveData>
    {
        /// <summary>
        /// 倉庫系統
        /// </summary>
        private readonly Inventory inventory = new ArchitectureInventory();

        /// <summary>
        /// 倉庫系統拾取
        /// </summary>
        public override Inventory Inventory => inventory;

        /// <summary>
        /// 產品生產與消耗資訊
        /// </summary>
        public ProductionAndConsumption pac;

        /// <summary>
        /// 檢查是否有副產品
        /// </summary>
        public bool haveProductionByProductBool => StaticDataStageQuery.HasByproducts(pac.GetMainProductionProduct());

        /// <summary>
        /// 是否生產副產品（沒副產品的永遠是false）
        /// </summary>
        private bool isProductionByProductBool;

        public bool IsProductionByProductBool
        {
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
            }
        }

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
            pac = _pac;

            Productcalc = new CalculateTime(pac.consumeTime);

            var ingKind = pac.GetMainProductionProduct();

            if (StaticDataStageQuery.HasByproducts(ingKind))
            {
                byProductCalc = new CalculateTime(StaticDataStageQuery.GetByproductIntervalSec(ingKind));
                byProductCalc.OnUpdate += SetByProductSpeed;
            }
        }

        /// <summary>
        /// 開始工作
        /// </summary>
        public void StartWork()
        {
            if (pac.productIngredient == null || pac.productIngredient.Count <= 0) return;

            Productcalc.OnUpdate += SetProductSpeed;
            Productcalc.StartCalc(null, ProductionByProduct).Forget();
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
                byProductCalc.ReStartCalc(null, () =>
                {
                    MUser.mUserData.SaveIngredientToInventory(StaticDataStageQuery.RollByproductId(pac.GetMainProductionProduct()), 1);
                    ProductionByProduct();
                }).Forget();
            }
        }

        /// <summary>
        /// 暫停運作
        /// </summary>
        public void StopOperation()
        {
            if (Productcalc != null && Productcalc.GetLoadingPercent() >= 1f)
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
            Productcalc.SetRecudeValue = MainGameManager.Product;
        }

        /// <summary>
        /// 設定副產品生產速度
        /// </summary>
        private void SetByProductSpeed()
        {
            byProductCalc.SetRecudeValue = MainGameManager.Product;
        }

        /// <summary>
        /// 處置計時器與事件
        /// </summary>
        public void Dispose()
        {
            if (Productcalc != null)
            {
                Productcalc.OnUpdate -= SetProductSpeed;
                Productcalc?.StopResetToZero();
            }
            if (byProductCalc != null)
            {
                byProductCalc.OnUpdate -= SetByProductSpeed;
                byProductCalc?.StopResetToZero();
            }
        }

        public FarmCellSaveData ToSaveData()
        {
            return new FarmCellSaveData
            {
                mainProductKind = pac.GetMainProductionProduct(),
                isProductionByProduct = isProductionByProductBool,
                productRemainValue = Productcalc != null ? Productcalc.CurValue : 0f,
                byProductRemainValue = byProductCalc != null ? byProductCalc.CurValue : 0f
            };
        }
    }
}
