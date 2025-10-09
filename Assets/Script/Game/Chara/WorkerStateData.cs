using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Expansion;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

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
        /// 個人 工作，休息進度
        /// </summary>
        private CalculateTime workProcess = null;
        /// <summary>
        /// 走路
        /// </summary>
        public Move move = null;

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
        protected WorkerState instructionState = WorkerState.None;

        /// <summary>
        /// 角色當前狀態
        /// </summary>
        public WorkerState CurState
        {
            set
            {
                switch (value)
                {
                    case WorkerState.None:
                        break;
                    case WorkerState.Idle:
                        //取消動畫
                        //放回材料到原位
                        data = default;
                        break;
                    case WorkerState.RunToGetThing:
                        break;
                    case WorkerState.Working:
                        JudgeWorkerState();
                        //檢查材料是否足夠任務目標
                        //工作地點尚未被
                        break;
                    case WorkerState.PlaceToThing:
                        break;
                    case WorkerState.Break:
                        instructionState = value;
                        break;
                    case WorkerState.GoToDestination:
                        break;
                }
                if (curState != WorkerState.Break)
                {
                    curState = value;
                    Debug.Log("設置狀態=>" + value);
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
        /// 角色當前的目標地點 
        /// </summary>
        public PieceLandData tarPlace;
        /// <summary>
        /// 材料返回的地點 
        /// </summary>
        public PieceLandData ingRetPlace;
        /// <summary>
        /// 當前需求道具
        /// </summary>
        public VolumeAndCount curRequestVac ;
        /// <summary>
        /// 已獲得或預約的需求道具
        /// </summary>
        public Dictionary<InventoryArchitectureData, Dictionary<IngredientKind, int>> requestIngredientDic = new Dictionary<InventoryArchitectureData, Dictionary<IngredientKind, int>>();

        /// <summary>
        /// 將所有預約的道具統計起來
        /// </summary>
        private Dictionary<IngredientKind, int> allRequestIngredientDic 
        { get 
            {
                Dictionary<IngredientKind, int> dic = new Dictionary<IngredientKind, int>();
                var requestDic = requestIngredientDic.Values.ToList();
                var keys = dic.Keys.ToArray();

                for (int i = 0; i < dic.Count; i++) 
                {
                    var key = keys[i];
                    var dicVal = dic[key];

                    if (dic.ContainsKey(key)) 
                        dic[key] += dicVal;
                    else
                        dic.Add(key, dicVal);
                }
            
                return dic;
            } 
        }


        /// <summary>
        /// 角色顯示在遊戲中的的實體皮膚
        /// </summary>
        public Worker skin;
        /// <summary>
        /// 玩家工作的數據
        /// </summary>
        public WorkerData data;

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

        public async UniTask MoveChara(float angle) 
        {
            await move.MoveChara(angle);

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
            CurState = WorkerState.Working;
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
            //先檢查是否有足夠的，都沒有  再跑不足夠但有的

            if (data.pac.consumeExchange != null)
            {
                ////確認當前的材料缺失狀況
                PriorityGetIngredientFormMyinventoryArchitecture();
                var consumeList = ReturnMissingIngredientList(data.pac.consumeExchange);
                if (consumeList==null||consumeList.Count <= 0) 
                {
                    ////沒有缺的材料
                    CurState = WorkerState.GoToDestination;
                    return;
                }



                ////先以能一次拿完整材料的地方為主
                Dictionary<InventoryArchitectureData.IngredientEnough,List<InventoryArchitectureData>> dic = null;
                var consumeVac = consumeList.FirstOrDefault(
                    vac => 
                    {
                        dic = GetIngredientObtainState(vac);
                        return dic.ContainsKey(InventoryArchitectureData.IngredientEnough.Enough);
                    });
                if (consumeVac.count>0)//這樣才確定不是default
                {
                    var arch = this.GetAngleDifferenceWorker(dic[InventoryArchitectureData.IngredientEnough.Enough].ToArray());
                    ReverseIngredient((InventoryArchitectureData)arch, consumeVac);
                }

                var unEnoughConsumeVac = consumeList.FirstOrDefault(
                    vac =>
                    {
                        dic = GetIngredientObtainState(vac);
                        return dic.ContainsKey(InventoryArchitectureData.IngredientEnough.UnEnoughButHaveIngredient);
                    });

                if (unEnoughConsumeVac.count > 0)//這樣才確定不是default
                {
                    var arch = this.GetAngleDifferenceWorker(dic[InventoryArchitectureData.IngredientEnough.UnEnoughButHaveIngredient].ToArray());
                    ReverseIngredient((InventoryArchitectureData)arch, consumeVac);
                }



                //####沒有可以預約的材料，角色會輪番要求需求的材料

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
                var consumeList = ReturnMissingIngredientList(data.pac.consumeExchange);

                if (consumeList.Count > 0)
                {
                    for (int i = 0; i < consumeList.Count; i++)
                    {
                        var vacReq = consumeList[i];
                        var mArch = (data.workPlaceData.archData as InventoryArchitectureData);

                        if (mArch.JudgeIngredientReverseState(vacReq) != InventoryArchitectureData.IngredientEnough.UnEnough)//先從自己的建築拿完材料(不用多跑 優先拿取
                            ReverseIngredient(mArch, vacReq);
                    }
                }
            }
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
                case WorkerState.WithdrawIngredient:
                    Debug.Log("瞬間把角色手上的材料歸還回取物的建築");
                    CurState = state;
                    break;
                case WorkerState.Break:
                    Debug.Log("休息完再回到閒置，記得偵測propose或工作地是否還有");
                    instructionState = state;
                    break;
                case WorkerState.Working:
                    Debug.Log("丟下做到一半的工作");
                    CurState = state;
                    break;
                case WorkerState.GoToDestination:
                    CurState = state;
                    break;
            }
            data = default;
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
                resultDic[arch.JudgeIngredientReverseState(vac)].Add(arch);
            } 
            return resultDic;
        }

        /// <summary>
        /// 返回當前從不擁有的材料(缺的材料
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private List<VolumeAndCount> ReturnMissingIngredientList(List<VolumeAndCount> list)
        {
            var result = data.pac.consumeExchange.Where(v =>
            !allRequestIngredientDic.ContainsKey(v.kind) ||
            allRequestIngredientDic[v.kind] < v.count
            ).ToList();

            return result != null && result.Count > 0 ? result : null;
        }

        /// <summary>
        /// 獲得道具
        /// </summary>
        /// <param name="invArch"></param>
        public void GetIngredientFormInventoryArchData(InventoryArchitectureData invArch, VolumeAndCount vac)
        {
            invArch.CatchIngredient(vac);
        }
        /// <summary>
        /// 預約道具
        /// </summary>
        /// <param name="invArch"></param>
        public void ReverseIngredient(InventoryArchitectureData invArch,VolumeAndCount vac) 
        {

            if (!invArch.InventoryQuantity.ContainsKey(vac.kind)) 
            {
                Debug.Log("無法成立的預約，該建築物沒有材料可領取");
                return;
            }

            if (invArch.InventoryQuantity[vac.kind] < vac.count)
            {
                vac.count = invArch.InventoryQuantity[vac.kind];
                Debug.Log("建築剩餘數量不足，只能拿建築剩的量");
            }


            if (requestIngredientDic.ContainsKey(invArch))
                if (requestIngredientDic[invArch].ContainsKey(vac.kind)) 
                    requestIngredientDic[invArch][vac.kind] += vac.count;
                else
                    requestIngredientDic[invArch].Add(vac.kind, vac.count);
            else
                requestIngredientDic.Add(invArch, new Dictionary<IngredientKind, int>() { {vac.kind,vac.count} });

            curRequestVac = vac;//返還材料或
            tarPlace = invArch.LandData;
        }

        /// <summary>
        /// 取消預約
        /// </summary>
        /// <param name="invArch"></param>
        public void UnReverseIngredient(InventoryArchitectureData invArch, VolumeAndCount vac)
        {
            requestIngredientDic.Clear();
        }

        //道具分開地點拿取判斷 假如需要兩個木頭 
        // 先判斷哪裡有兩個木頭以上的近的地方 假如沒有  只有各一個再分開去取
        // (取道具放置後應該會判斷道具是否足夠)
        //也必須考量到角色的取物量

        #endregion

        /// <summary>
        /// 偵測目標地點是否更換
        /// 玩家刪除建築或蓋新建築會用到，需要更換目標地點
        /// </summary>
        private void DetectProposePlace() 
        {
            if (tarPlace == null)
            {
                
            }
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
        /// 跑去取材料
        /// </summary>
        RunToGetThing,
        /// <summary>
        /// 工作
        /// </summary>
        Working,
        /// <summary>
        /// 跑去放材料
        /// </summary>
        PlaceToThing,
        /// <summary>
        /// 休息
        /// </summary>
        Break,
        /// <summary>
        /// 撤回物品
        /// </summary>
        WithdrawIngredient,
        /// <summary>
        /// 前往目的
        /// 蓋房子，做農場類生產  腳色不用真正做事，只要到達目的，不能被使喚其他工作就好
        /// </summary>
        GoToDestination

    }



}//-----------------namespace


