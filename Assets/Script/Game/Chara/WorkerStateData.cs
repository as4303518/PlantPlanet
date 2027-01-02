using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Expansion;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.InputManagerEntry;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 工人狀態數據
    /// </summary>
    public class WorkerStateData 
    {
        /// <summary>
        /// 切換狀態時的回調
        /// </summary>

        public event Action<WorkerState> OnStateChange = null;

        /// <summary>
        /// 顯示目標
        /// </summary>
        public ProductionAndConsumption Propose { get { return data.pac; } }

        /// <summary>
        /// 角色在星球上的位置(角色在z軸的位置)
        /// </summary>
        public float zPos => move.zPos;
        /// <summary>
        /// 當前星球
        /// </summary>
        public PlanetData curPlanetData => data.curPlanetData;
        /// <summary>
        /// 搬運量
        /// </summary>
        private int transport =>Mathf.FloorToInt( MainGameManager.Instance.aData.morale);

        /// <summary>
        /// 角色是否顯示在場景上（由 View 訂閱 OnVisibleChange 響應，Model 不直接持有 View）
        /// </summary>
        public event Action<bool> OnVisibleChange = null;

        public bool IsVisible { get; private set; } = true;

        private void SetVisible(bool visible)
        {
            if (IsVisible == visible) return;
            IsVisible = visible;
            OnVisibleChange?.Invoke(visible);
        }

        /// <summary>
        /// 個人 工作，休息進度
        /// </summary>
        private CalculateTime workProcess = null;
        /// <summary>
        /// 走路
        /// </summary>
        public Move move =new Move();

        /// <summary>
        /// 角色當前狀態
        /// </summary>
        [SerializeField]
        protected WorkerState curState = WorkerState.None;
        /// <summary>
        /// 角色待動作的狀態
        /// 通常是動作優先及較低，先暫存的位置
        /// 通常角色正在休息時，優先級最高
        /// </summary>
        [SerializeField]
        protected WorkContent workContent =  WorkContent.None;

        /// <summary>
        /// 角色當前狀態
        /// 確認材料完整->拿材料->放材料->工作->消耗與生產一次->放回倉庫
        /// </summary>
        public WorkerState CurState
        {
            set
            {
                switch (value)
                {
                    case WorkerState.None:
                        StopChara();
                        break;
                    case WorkerState.Idle:
                        StopChara();
                        SetVisible(true);
                        //取消動畫
                        //放回材料到原位
                        data = default;
                        break;
                    case WorkerState.JudgeWork:
                        JudgeWorkerState();
                        //檢查材料是否足夠任務目標
                        //工作地點尚未被
                        break;
                    case WorkerState.RunToGetThing:
                        GoDestination(cb:RunToGetThing).Forget();
                        break;
                    case WorkerState.PutToThing:
                        GoDestination(cb:PutIngredient).Forget();
                        break;
                    case WorkerState.WaitIngredient:
                        break;
                    case WorkerState.GoToDestination:
                        GoDestination(cb:StartWork).Forget();
                        break;
                }
                if (curState != WorkerState.Break)
                {
                    Debug.Log("設置狀態=>" + value);
                    curState = value;
                }
                OnStateChange?.Invoke(value);
            }
            get
            {
                return curState;
            }
        }
        #region data
        /// <summary>
        /// 已獲得或預約的需求道具
        /// </summary>
        public Dictionary<string, int> requestIngredientDic = new Dictionary<string, int>(System.StringComparer.Ordinal);



        /// <summary>
        /// 角色當前的目標地點 
        /// </summary>
        public PieceLandData tarLandData;

        /// <summary>
        /// 材料返回的地點 
        /// </summary>
        public InventoryArchitectureData ingReturnArchData;
        /// <summary>
        /// 當前需求道具
        /// </summary>
        public VolumeAndCount requestVac ;
        /// <summary>
        /// 目前預約的道具(角色拿的或預約的)
        /// </summary>
        public VolumeAndCount curVac;

        /// <summary>
        /// 玩家工作的數據
        /// </summary>
        private WorkerData data;

        /// <summary>
        /// 角色士氣值
        /// </summary>
        private float moraleValue = 100;




        #endregion

        #region 初始化與設定狀態
        public void Init()
        {
            CurState = WorkerState.Idle;
            
        }
        /// <summary>
        /// 讓腳色進入休息狀態
        /// 角色在不同狀態下設置偷懶會有不同的處理事件
        /// </summary>
        /// <param name="_propose"></param>
        public void SetIdleToWorker(WorkerState state = WorkerState.Idle)
        {
            switch (curState)
            {
            /*    case WorkerState.Break:
                    Debug.Log("休息完再回到閒置，記得偵測propose或工作地是否還有");
                    instructionState = state;
                    break;*/
                case WorkerState.JudgeWork:
                    Debug.Log("丟下做到一半的工作");
                    CurState = state;
                    break;
                case WorkerState.GoToDestination:
                    CurState = state;
                    break;
            }
            UnReverseIngredient();
            data = default;
        }

        /// <summary>
        /// 設置工作給角色
        /// </summary>
        /// <param name="_propose"></param>
        public void SetProposeToWorker(PieceLandData land, ProductionAndConsumption _propose, PlanetData workPlanet=null)
        {

            if (workPlanet == null) workPlanet = MainGameManager.Instance.curPlanet.aData;

            data = new WorkerData()
            {
                 curPlanetData=workPlanet,
                workPlaceData = land,
                pac = _propose
            };
            CurState = WorkerState.JudgeWork;
        }
        /// <summary>
        /// 設置倉庫工作給角色
        /// </summary>
        /// <param name="_propose"></param>
        public void SetWithdrawIngredientToWorker(PieceLandData land, PlanetData workPlanet = null)
        {

            if (workPlanet == null) workPlanet = MainGameManager.Instance.curPlanet.aData;

            data = new WorkerData()
            {
                curPlanetData = workPlanet,
                workPlaceData = land,
            };
            workContent = WorkContent.WithdrawIngredient;
            CurState = WorkerState.JudgeWork;
        }
        /// <summary>
        /// 設置工作給角色
        /// 蓋房子，做農場類生產  腳色不用真正做事，只要到達目的，不能被使喚其他工作就好
        /// </summary>
        /// <param name="_propose"></param>
        public void SetProposeToWorker(PieceLandData land, WorkerState state = WorkerState.GoToDestination, PlanetData workPlanet = null)
        {
            if (workPlanet == null) workPlanet = MainGameManager.Instance.curPlanet.aData;

            data = new WorkerData()
            {
                curPlanetData = workPlanet,
                workPlaceData = land,
            };
            CurState = state;
        }
        /// <summary>
        /// 判斷工人狀態
        /// </summary>
        private void JudgeWorkerState() 
        {
            //先判斷目標建築有沒有以需要的材料
            //再去判斷取材料
            //沒辦法取再回報沒有材料，並重複檢查
            //先檢查是否有足夠的，都沒有  再跑不足夠但有

            if (workContent == WorkContent.WithdrawIngredient) 
            {
                //需要判斷從倉庫搬運的東西
              //  tarLandData = FindNearStock().LandData;
                ingReturnArchData = (InventoryArchitectureData)data.workPlaceData.archData;
                CurState = WorkerState.RunToGetThing;
                return;
            }


            if (data.pac.consumeExchange != null)
            {
                ////確認當前的材料缺失狀況
                PriorityGetIngredientFormMyinventoryArchitecture();
                var consumeList = ReturnMissingIngredientList(data.pac.consumeExchange);
                if (consumeList==null||consumeList.Count <= 0) 
                {
                    ////沒有缺的材料
                    
                    tarLandData = data.workPlaceData;
                    CurState = WorkerState.GoToDestination;
                    return;
                }

                ////先以能一次拿完整材料的地方為主
                Dictionary<InventoryArchitectureData.IngredientEnough,List<InventoryArchitectureData>> dic = null;
                var consumeVac = consumeList.FirstOrDefault(
                    vac => 
                    {
                        dic = GetIngredientObtainState(vac);
                        return dic[InventoryArchitectureData.IngredientEnough.Enough].Count>0;
                    });
                if (consumeVac.count>0)//這樣才確定不是default
                {
                    requestVac = consumeVac;
                    var arch = this.GetAngleDifferenceWorker(dic[InventoryArchitectureData.IngredientEnough.Enough].ToArray());
                    ReserveIngredient((InventoryArchitectureData)arch, consumeVac);
                    CurState = WorkerState.RunToGetThing;
                    return;
                }


                var unEnoughConsumeVac = consumeList.FirstOrDefault(
                    vac =>
                    {
                        dic = GetIngredientObtainState(vac);
                        return dic[InventoryArchitectureData.IngredientEnough.UnEnoughButHaveIngredient].Count > 0;
                    });
                if (unEnoughConsumeVac.count > 0)//這樣才確定不是default
                {
                    requestVac = unEnoughConsumeVac;
                    var arch = this.GetAngleDifferenceWorker(dic[InventoryArchitectureData.IngredientEnough.UnEnoughButHaveIngredient].ToArray());
                    ReserveIngredient((InventoryArchitectureData)arch, unEnoughConsumeVac);
                    CurState = WorkerState.RunToGetThing;
                    return;
                }
                //####沒有可以預約的材料，角色會輪番要求需求的材料
                CurState = WorkerState.WaitIngredient;
            }
            else
            {
                tarLandData = data.workPlaceData;
                CurState = WorkerState.GoToDestination;
            }

        }



        /// <summary>
        /// 優先從角色的工作建築提取或預約材料
        /// </summary>
        private void PriorityGetIngredientFormMyinventoryArchitecture() 
        {
            if (data.pac.consumeExchange != null)
            {
                //判斷尚未材料取得完全的有那些
                var consumeList = ReturnMissingIngredientList();

                if (consumeList!=null&&consumeList.Count > 0)
                {
                    for (int i = 0; i < consumeList.Count; i++)
                    {
                        var vacReq = consumeList[i];
                        var mArch = (data.workPlaceData.archData as InventoryArchitectureData);

                        if (mArch.JudgeIngredientReverseState(vacReq.kind,transport) != InventoryArchitectureData.IngredientEnough.UnEnough)//先從自己的建築拿完材料(不用多跑 優先拿取
                            AddIngredientInSelfInventory(mArch, vacReq);
                    }
                }
            }
        }



        /// <summary>
        /// 角色移動
        /// </summary>
        /// <param name="angle"></param>
        /// <returns></returns>
        private async UniTask GoDestination(float angleZ=-361,Action cb=null)
        {
            if (angleZ < -360) //跑預設
                angleZ = tarLandData.angleToZ;

            await move.MoveChara(angleZ,cb);
        }

        /// <summary>
        /// 開始工作
        /// </summary>
        /// <returns></returns>
        private void StartWork() 
        {
            //檢查道具是否齊全 
            var consumeList = ReturnMissingIngredientList();

            if (consumeList != null && consumeList.Count > 0) 
            {
                //重新檢查整理道具
                CurState = WorkerState.JudgeWork;
                return;
            }

            //####非生產型建築(蓋建築)
            if (data.pac.productIngredient == null || data.pac.productIngredient.Count <= 0)
            {
                Debug.Log("蓋建築");
                SetVisible(false);
            }
            //####沒有消耗材料的(農場)
            else if ((data.pac.consumeExchange == null || data.pac.consumeExchange.Count <= 0) &&
                PlantPlanet.StaticData.StaticDataStageQuery.IsPlotProduction(data.workPlaceData.archKind))
            {
                //開始生產道具的步驟
                Debug.Log("農場 生產材料");
                SetVisible(false);
            }
            else
            {
                Debug.Log(" 生產材料");
                SetVisible(false);
                StopWorkerProcess();
                workProcess = new CalculateTime(data.pac.consumeTime);
                workProcess.OnUpdate += SetProductValue;
                workProcess.StartCalc(complete: CompleteProduct).Forget();
            }
            CurState = WorkerState.Working;

            //data.ConsumePacRequest();生產完成的瞬間
            //開始生產 產品
        }
        /// <summary>
        /// 完成拿道具步驟
        /// </summary>
        private void RunToGetThing()
        {
            if (workContent == WorkContent.WithdrawIngredient)
                tarLandData = FindNearStoreData().LandData;
            else
                tarLandData = data.workPlaceData;

            CurState = WorkerState.PutToThing;
        }
        /// <summary>
        /// 放道具
        /// </summary>
        private void PutIngredient()
        {
            ingReturnArchData.Inventory.CatchIngredientToIngredient(curVac);
            (tarLandData.archData as InventoryArchitectureData).Inventory.SaveIngredientToInventory(curVac);
            CurState = WorkerState.JudgeWork;

        }

        /// <summary>
        /// 完成生產
        /// </summary>
        private void CompleteProduct() 
        {
            requestIngredientDic.Clear();
            data.Product();
            if (workContent == WorkContent.ProductHaveConsume)
                SetVisible(true);
            CurState = WorkerState.JudgeWork;
            //####運回倉庫?
        }

        /// <summary>
        /// 停止角色的所有行為
        /// 切換為idle時
        /// </summary>
        public void StopChara()
        {
            StopWorkerProcess();
            move.StopMove();
        }
        #endregion

        #region 資料轉換

        /// <summary>
        /// 獲得材料的"可能獲得的狀態"
        /// </summary>
        /// <param name="vac"></param>
        /// <returns></returns>
        private Dictionary<InventoryArchitectureData.IngredientEnough,List< InventoryArchitectureData>> GetIngredientObtainState(VolumeAndCount vac) 
        {

            var archArr = curPlanetData.landDataList.Select(land => land.archData)?.OfType<InventoryArchitectureData>().ToArray();
            var resultDic =new Dictionary<InventoryArchitectureData.IngredientEnough,List< InventoryArchitectureData>>() 
            {
                {InventoryArchitectureData.IngredientEnough.Enough,new List<InventoryArchitectureData>() },
                {InventoryArchitectureData.IngredientEnough.UnEnoughButHaveIngredient,new List<InventoryArchitectureData>() },
                {InventoryArchitectureData.IngredientEnough.UnEnough,new List<InventoryArchitectureData>() },
            };

            Debug.Log("有倉庫的建築數量有=>" + archArr.Length);
            if (archArr.Length <= 0) return null;

            for (int i = 0; i < archArr.Length; i++) 
            {
                var arch=archArr[i];
                resultDic[arch.JudgeIngredientReverseState(vac.kind, transport)].Add(arch);
            } 
            return resultDic;
        }
        /// <summary>
        /// 找出最近的倉庫
        /// </summary>
        /// <param name="vac"></param>
        /// <returns></returns>
        private StoreArchData FindNearStoreData()
        {
            var archArr = curPlanetData.landDataList.Select(land => land.archData)?.OfType<StoreArchData>().ToArray();
            var tarArch = (StoreArchData)this.GetAngleDifferenceWorker(archArr);

            return tarArch;
        }

        /// <summary>
        /// 返回當前從不擁有的材料(缺的材料
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private List<VolumeAndCount> ReturnMissingIngredientList(List<VolumeAndCount> list = null)
        {
            List<VolumeAndCount> result = null;
            if (list == null ) 
                list = data.pac.consumeExchange;

            if (list == null) return null;

                result = list.Where(v =>
            !requestIngredientDic.ContainsKey(v.kind) ||
            requestIngredientDic[v.kind] < v.count
            ).ToList();

            return result != null && result.Count > 0 ? result : null;
        }

        /// <summary>
        /// 預約道具(其他建築
        /// </summary>
        /// <param name="invArch"></param>
        /// <param name="kind"></param>
        /// <param name="count">所需的全部數量(會自動去核對)</param>
        public void ReserveIngredient(InventoryArchitectureData invArch, VolumeAndCount vac)
        {

            if (!invArch.InventoryQuantity.ContainsKey(vac.kind))
            {
                Debug.Log("無法成立的預約，該建築物沒有材料可領取");
                return;
            }
            int canCatchCount = transport;
            if (!requestIngredientDic.ContainsKey(vac.kind))
            {                                   //3            2
                canCatchCount = Mathf.Min(vac.count, transport);  
            }
            else
            {
                var remainCount = (vac.count - requestIngredientDic[vac.kind]);
                canCatchCount = Mathf.Min(remainCount, transport); 
            }

            if (invArch.InventoryQuantity[vac.kind] < canCatchCount)
            {
                canCatchCount = invArch.InventoryQuantity[vac.kind];
                Debug.Log("建築剩餘數量不足，只能拿建築剩的量");
            }
            tarLandData = invArch.LandData;
            ingReturnArchData = invArch;
            curVac = vac;
            curVac.count = canCatchCount;

        }

        /// <summary>
        /// 直接加入道具到預約倉庫(角色工作的建築
        /// </summary>
        /// <param name="invArch"></param>
        public void AddIngredientInSelfInventory(InventoryArchitectureData invArch, VolumeAndCount vac)
        {

            if (!invArch.InventoryQuantity.ContainsKey(vac.kind))
            {
                Debug.Log("無法成立的預約，該建築物沒有材料可領取");
                return;
            }
            int canCatchCount = vac.count;
            var archCount = invArch.InventoryQuantity[vac.kind];

            if (!requestIngredientDic.ContainsKey(vac.kind))
            {
                canCatchCount = vac.count>archCount?archCount:vac.count;
                requestIngredientDic.Add(vac.kind, canCatchCount);
                return;
            }
            else
            {
                var remainCount = (vac.count - requestIngredientDic[vac.kind]);
                canCatchCount = remainCount <= archCount ? remainCount : archCount;
                requestIngredientDic[vac.kind]+=canCatchCount;
            }
        }


        //道具分開地點拿取判斷 假如需要兩個木頭 
        // 先判斷哪裡有兩個木頭以上的近的地方 假如沒有  只有各一個再分開去取
        // (取道具放置後應該會判斷道具是否足夠)
        //也必須考量到角色的取物量
        /// <summary>
        /// 取消預約
        /// </summary>
        /// <param name="invArch"></param>
        public void UnReverseIngredient()
        {
            //Debug.Log("瞬間把角色手上的材料歸還回取物的建築");
            requestIngredientDic.Clear();
            ingReturnArchData = null;
            tarLandData = null;
        }
        /// <summary>
        /// 初始化個人工作或事情的進度
        /// </summary>
        private void StopWorkerProcess()
        {
            if (workProcess != null)
            {
                workProcess.OnUpdate -= SetProductValue;
                workProcess.Dispose();
                workProcess = null;
            }
        }
        #endregion

        /// <summary>
        /// 偵測目標地點是否更換
        /// 玩家刪除建築或蓋新建築會用到，需要更換目標地點
        /// </summary>
        private void DetectProposePlace() 
        {
            if (tarLandData == null)
            {
                
            }
        }
        /// <summary>
        /// 設置生產速度
        /// </summary>
        private void SetProductValue() 
        {
            if( workProcess!=null)
            workProcess.SetRecudeValue = MainGameManager.Product;
        }

    }//------------class



    /// <summary>
    /// 玩家工作的基本資訊
    /// 換工作前基本不會變
    /// </summary>
    public struct WorkerData 
    {
        /// <summary>
        /// 角色當前所屬的星球
        /// </summary>
        public PlanetData curPlanetData ;
        /// <summary>
        /// 工作地點
        /// 會根據不同的建築會有不同的應對(農場類的到達地點就會結束)
        /// </summary>
        public PieceLandData workPlaceData;

        /// <summary>
        /// 目標
        /// </summary>
        public ProductionAndConsumption pac;

        /// <summary>
        /// 放生產成品到建築的倉庫
        /// </summary>
        public void PutIngredientInInventory()
        {
            var inv = (workPlaceData?.archData as InventoryArchitectureData)?.Inventory;
            if (inv == null || pac.productIngredient == null) return;

            for (int i = 0; i < pac.productIngredient.Count; i++)
            {
                var vac = pac.productIngredient[i];
                inv.SaveIngredientToInventory(vac);
            }
        }

        /// <summary>
        /// 生產
        /// 消耗所需材料瞬間生產對應成品
        /// </summary>
        public void Product()
        {
            var inv = (workPlaceData?.archData as InventoryArchitectureData)?.Inventory;
            if (inv == null)
            {
                Debug.LogWarning("[WorkerData] Product 失敗：目標建築沒有可用的 Inventory");
                return;
            }
            inv.ProductAndConsume(pac);
        }

    }

    /// <summary>
    /// 角色工作狀態
    /// </summary>
    public enum WorkerState
    {
        /// <summary>
        /// 無 (初始化用)
        /// </summary>
        None,
        /// <summary>
        /// 閒置
        /// </summary>
        Idle,
        /// <summary>
        /// 工作
        /// </summary>
        JudgeWork,
        /// <summary>
        /// 判斷狀態
        /// </summary>
        Working,
        /// <summary>
        /// 跑去取材料
        /// </summary>
        RunToGetThing,
        /// <summary>
        /// 跑去放材料
        /// </summary>
        PutToThing,
        /// <summary>
        /// 等待材料需求
        /// </summary>
        WaitIngredient,
        /// <summary>
        /// 休息
        /// </summary>
        Break,
        /// <summary>
        /// 前往目的
        /// 蓋房子，做農場類生產  腳色不用真正做事，只要到達目的，不能被使喚其他工作就好
        /// </summary>
        GoToDestination,

    }
    /// <summary>
    /// 工作內容
    /// </summary>
    public enum WorkContent
    {
        None,
        /// <summary>
        /// 蓋建築
        /// </summary>
        Building,
        /// <summary>
        /// 農場生產
        /// </summary>
        SpecialProduct,
        /// <summary>
        /// 無消耗生產
        /// </summary>
        Product,
        /// <summary>
        /// 消耗生產
        /// </summary>
        ProductHaveConsume,
        /// <summary>
        /// 撤回物品(另類狀態，不在流程上，給流程判斷用)
        /// </summary>
        WithdrawIngredient,

    }





}//-----------------namespace


