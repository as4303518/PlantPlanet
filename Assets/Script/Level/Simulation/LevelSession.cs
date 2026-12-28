using System;
using System.Collections.Generic;
using System.Linq;
using PlantPlanet.Game;
using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>關卡模擬目前的進行或結算狀態。</summary>
    public enum LevelOutcome
    {
        /// <summary>關卡仍在進行。</summary>
        Playing,
        /// <summary>已達成關卡目標。</summary>
        Cleared,
        /// <summary>關卡挑戰失敗。</summary>
        Failed,
    }

    /// <summary>
    /// 玩家指令的執行結果
    /// </summary>
    public struct CommandResult
    {
        /// <summary>指令是否成功執行。</summary>
        public bool ok;
        /// <summary>提供給介面顯示的指令結果訊息。</summary>
        public string message;

        /// <summary>建立成功的指令結果。</summary>
        /// <param name="message">要顯示或傳遞的訊息。</param>
        public static CommandResult Ok(string message = null)
        {
            return new CommandResult { ok = true, message = message };
        }

        /// <summary>建立失敗的指令結果與原因。</summary>
        /// <param name="message">要顯示或傳遞的訊息。</param>
        public static CommandResult Fail(string message)
        {
            return new CommandResult { ok = false, message = message };
        }
    }

    /// <summary>
    /// 倉庫供餐設定
    /// </summary>
    public class FoodPolicy
    {
        /// <summary>已勾選供應的食物</summary>
        public readonly HashSet<IngredientKind> Supplied = new HashSet<IngredientKind>();
        /// <summary>最低體力要求：完成一份工作後低於此值會去倉庫進食</summary>
        public float MinStamina;
        /// <summary>吃飽最低要求：吃完仍低於此值會繼續吃（0 為關閉）</summary>
        public float EatUntil;
        /// <summary>選擇食物時使用的供餐模式。</summary>
        public FoodSelectMode Mode = FoodSelectMode.ClosestFit;

        /// <summary>供餐模式、進食門檻或供應清單變更時觸發。</summary>
        public event Action OnChanged;

        /// <summary>切換選餐模式並通知監聽者。</summary>
        public void ToggleMode()
        {
            Mode = Mode == FoodSelectMode.ClosestFit ? FoodSelectMode.FillFirst : FoodSelectMode.ClosestFit;
            if (OnChanged != null) OnChanged();
        }

        /// <summary>設定開始進食門檻並通知監聽者（不可高於吃飽目標）。</summary>
        /// <param name="value">新的開始進食體力門檻。</param>
        /// <param name="maxStamina">體力上限。</param>
        public void SetMinStamina(float value, float maxStamina)
        {
            float upper = Mathf.Clamp(EatUntil, 0f, maxStamina);
            float clamped = Mathf.Clamp(value, 0f, upper);
            if (Mathf.Approximately(MinStamina, clamped)) return;
            MinStamina = clamped;
            if (OnChanged != null) OnChanged();
        }

        /// <summary>設定吃飽目標體力並通知監聽者（不可低於開始進食門檻）。</summary>
        /// <param name="value">新的吃飽目標體力。</param>
        /// <param name="maxStamina">體力上限。</param>
        public void SetEatUntil(float value, float maxStamina)
        {
            float lower = Mathf.Clamp(MinStamina, 0f, maxStamina);
            float clamped = Mathf.Clamp(value, lower, maxStamina);
            if (Mathf.Approximately(EatUntil, clamped)) return;
            EatUntil = clamped;
            if (OnChanged != null) OnChanged();
        }

        /// <summary>同時設定開始進食門檻與吃飽目標，確保開始進食門檻不高於吃飽目標。</summary>
        /// <param name="minStamina">新的開始進食體力門檻。</param>
        /// <param name="eatUntil">新的吃飽目標體力。</param>
        /// <param name="maxStamina">體力上限。</param>
        public void SetStaminaThresholds(float minStamina, float eatUntil, float maxStamina)
        {
            float clampedMin = Mathf.Clamp(minStamina, 0f, maxStamina);
            float clampedEat = Mathf.Clamp(eatUntil, clampedMin, maxStamina);
            if (Mathf.Approximately(MinStamina, clampedMin) && Mathf.Approximately(EatUntil, clampedEat)) return;
            MinStamina = clampedMin;
            EatUntil = clampedEat;
            if (OnChanged != null) OnChanged();
        }

        /// <summary>切換指定食物是否納入自動供應並通知監聽者。</summary>
        /// <param name="kind">食物種類。</param>
        public void ToggleSupplied(IngredientKind kind)
        {
            if (!Supplied.Remove(kind)) Supplied.Add(kind);
            if (OnChanged != null) OnChanged();
        }
    }

    /// <summary>
    /// 關卡星球的模擬核心（純資料，不依賴場景物件）
    /// 負責建造、升級、工人派遣、生產、搬運、供餐、士氣與通關判定
    /// </summary>
    public partial class LevelSession
    {
        /// <summary>關卡模擬使用的資料庫。</summary>
        public readonly LevelGameDatabase Db;
        /// <summary>目前關卡的設定資料。</summary>
        public readonly LevelConfig Config;
        /// <summary>此星球的土地清單。</summary>
        public readonly List<LandSlot> Lands = new List<LandSlot>();
        /// <summary>此關卡所有工人的執行資料。</summary>
        public readonly List<WorkerUnit> Workers = new List<WorkerUnit>();
        /// <summary>共用主倉庫</summary>
        public readonly LevelStorage MainStorage;
        /// <summary>關卡開始後各材料的累計產量</summary>
        public readonly Dictionary<IngredientKind, int> ProducedTotals = new Dictionary<IngredientKind, int>();
        /// <summary>工人的供餐選擇與體力門檻設定。</summary>
        public readonly FoodPolicy Food = new FoodPolicy();

        /// <summary>關卡模擬已經過的秒數。</summary>
        public float Elapsed { get; private set; }
        /// <summary>關卡目前的進行或結算狀態。</summary>
        public LevelOutcome Outcome { get; private set; }

        /// <summary>通知介面顯示模擬訊息。</summary>
        public event Action<string> OnMessage;
        /// <summary>通知訂閱者關卡結果已改變。</summary>
        public event Action<LevelOutcome> OnOutcome;
        /// <summary>通知訂閱者指定土地的資料已變更。</summary>
        public event Action<LandSlot> OnLandChanged;
        /// <summary>通知顯示層有新工人加入。</summary>
        public event Action<WorkerUnit> OnWorkerAdded;
        /// <summary>通知訂閱者工人數量或職務指派已變更。</summary>
        public event Action OnWorkersChanged;
        /// <summary>通知訂閱者建築內部狀態（如緊急供料）已變更。</summary>
        public event Action<BuildingUnit> OnBuildingStateChanged;
        /// <summary>建築產出材料（土地、材料、數量）</summary>
        public event Action<LandSlot, IngredientKind, int> OnProduced;

        /// <summary>下一位新工人使用的識別碼。</summary>
        private int nextWorkerId;

        /// <summary>關卡共用的平衡數值。</summary>
        public LevelBalance Balance => Db.balance;
        /// <summary>關卡使用的材料資料表。</summary>
        public IngredientCatalog Ingredients => Db.ingredients;
        /// <summary>關卡使用的建築資料表。</summary>
        public BuildingCatalog Buildings => Db.buildings;

        /// <summary>依關卡設定建立土地、初始庫存與工人，初始化模擬。</summary>
        /// <param name="db">關卡系統使用的資料庫。</param>
        /// <param name="config">要建立模擬或載入的關卡設定。</param>
        public LevelSession(LevelGameDatabase db, LevelConfig config)
        {
            if (db == null) throw new ArgumentNullException("db");
            if (config == null) throw new ArgumentNullException("config");
            Db = db;
            Config = config;
            MainStorage = new LevelStorage(Balance.storageCapPerItem);

            CreateLands();
            MainStorage.AddAll(config.initialStorage);

            Food.MinStamina = Mathf.Clamp(Balance.defaultMinStamina, 0f, Balance.maxStamina);
            Food.EatUntil = Mathf.Clamp(Mathf.Max(Balance.defaultEatUntil, Food.MinStamina), 0f, Balance.maxStamina);
            foreach (var def in Ingredients.items)
                if (def != null && def.isFood) Food.Supplied.Add(def.kind);

            float spawnAngle = MainWarehouse != null ? MainWarehouse.Land.Angle : 0f;
            for (int i = 0; i < config.initialWorkers; i++) SpawnWorker(spawnAngle, false);

            Outcome = LevelOutcome.Playing;
        }

        /// <summary>依關卡設定建立土地，並放置預設建築。</summary>
        private void CreateLands()
        {
            int count = Config.LandCount;
            float radian = 360f / count;
            for (int i = 0; i < count; i++)
            {
                var setup = i < Config.lands.Count ? Config.lands[i] : new LandSetup();
                var land = new LandSlot
                {
                    Index = i,
                    Angle = i * radian,
                    Radian = radian,
                    Terrain = setup.terrain,
                };
                Lands.Add(land);

                if (setup.prebuilt != ArchitectureKind.None)
                {
                    var def = Buildings.Get(setup.prebuilt);
                    if (def == null)
                    {
                        Debug.LogWarning("[Level] 找不到預設建築資料：" + setup.prebuilt);
                        continue;
                    }
                    var building = new BuildingUnit(def, land, Balance.storageCapPerItem)
                    {
                        Level = Mathf.Clamp(setup.prebuiltLevel, 1, Mathf.Max(1, def.MaxLevel)),
                    };
                    land.Building = building;
                }
            }
        }

        #region 查詢

        /// <summary>主倉庫（火箭）</summary>
        public BuildingUnit MainWarehouse
        {
            get
            {
                foreach (var land in Lands)
                    if (land.Building != null && land.Building.Def.isMainWarehouse) return land.Building;
                foreach (var land in Lands)
                    if (land.Building != null && land.Building.IsStorage && land.Building.IsOperational) return land.Building;
                return null;
            }
        }

        /// <summary>逐一列舉目前土地上的建築。</summary>
        public IEnumerable<BuildingUnit> AllBuildings()
        {
            foreach (var land in Lands)
                if (land.Building != null) yield return land.Building;
        }

        /// <summary>星球士氣 = 關卡基礎士氣 + 士氣建築提供的值</summary>
        public float PlanetMorale
        {
            get
            {
                float total = Config.baseMorale;
                foreach (var b in AllBuildings()) total += b.MoraleProvided;
                return total;
            }
        }

        /// <summary>計算具有指定職務的工人數量。</summary>
        /// <param name="role">要統計的工人職務。</param>
        public int WorkerCount(WorkerRole role)
        {
            int c = 0;
            foreach (var w in Workers) if (w.Role == role) c++;
            return c;
        }

        /// <summary>計算指定建築的生產工人數，可限定配方。</summary>
        /// <param name="building">要查詢工人指派數量的建築。</param>
        /// <param name="recipeIndex">指定生產配方的索引，從 0 開始。</param>
        public int AssignedCount(BuildingUnit building, int recipeIndex = -1)
        {
            int c = 0;
            foreach (var w in Workers)
                if (w.Role == WorkerRole.Producer && w.JobBuilding == building && (recipeIndex < 0 || w.JobRecipe == recipeIndex)) c++;
            return c;
        }

        /// <summary>查詢關卡開始後指定材料的累計產量。</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        public int ProducedTotal(IngredientKind kind)
        {
            int v;
            return ProducedTotals.TryGetValue(kind, out v) ? v : 0;
        }

        /// <summary>工人的工作效率 = 體力效率 ×（1 + 士氣加成），低士氣維持初始效率</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        public float Efficiency(WorkerUnit w)
        {
            float staminaEff;
            if (w.Stamina >= Balance.fullEfficiencyStamina) staminaEff = 1f;
            else staminaEff = Mathf.Lerp(Balance.minEfficiency, 1f, w.Stamina / Mathf.Max(0.01f, Balance.fullEfficiencyStamina));
            float morale = Mathf.Max(0f, PlanetMorale + w.PersonalMorale);
            return staminaEff * (1f + morale * Balance.moraleBonusPerPoint);
        }

        /// <summary>計算兩個角度沿圓周的最短距離。</summary>
        /// <param name="a">第一個角度，單位為度。</param>
        /// <param name="b">第二個角度，單位為度。</param>
        public static float AngleDistance(float a, float b)
        {
            return Mathf.Abs(Mathf.DeltaAngle(a, b));
        }

        /// <summary>距離指定角度最近、可運作的倉庫建築</summary>
        /// <param name="angle">用來比較倉庫距離的角度，單位為度。</param>
        /// <param name="exclude">搜尋時略過的建築，空值代表不排除。</param>
        public BuildingUnit NearestStorageBuilding(float angle, BuildingUnit exclude = null)
        {
            BuildingUnit best = null;
            float bestDist = float.MaxValue;
            foreach (var b in AllBuildings())
            {
                if (!b.IsStorage || !b.IsOperational || b == exclude) continue;
                float d = AngleDistance(angle, b.Land.Angle);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = b;
                }
            }
            return best;
        }

        #endregion

        #region 主迴圈

        /// <summary>
        /// 推進模擬（暫停時不要呼叫）
        /// </summary>
        /// <param name="dt">本次更新經過的時間，單位為秒。</param>
        public void Tick(float dt)
        {
            if (Outcome != LevelOutcome.Playing || dt <= 0f) return;

            // 拆成小步長，2 倍速時也維持穩定
            while (dt > 0f && Outcome == LevelOutcome.Playing)
            {
                float step = Mathf.Min(dt, 0.1f);
                dt -= step;
                Step(step);
            }
        }

        /// <summary>執行一次模擬步進並更新各項關卡狀態。</summary>
        /// <param name="dt">本次更新經過的時間，單位為秒。</param>
        private void Step(float dt)
        {
            Elapsed += dt;
            TickConstruction(dt);

            for (int i = 0; i < Workers.Count; i++) TickWorker(Workers[i], dt);

            EvaluateOutcome();
        }

        /// <summary>推進施工時間，並完成已達所需時間的工程。</summary>
        /// <param name="dt">本次更新經過的時間，單位為秒。</param>
        private void TickConstruction(float dt)
        {
            foreach (var land in Lands)
            {
                var b = land.Building;
                if (b == null || !b.UnderConstruction) continue;
                b.BuildElapsed += dt;
                if (b.BuildElapsed >= b.BuildDuration) CompleteConstruction(b);
            }
        }

        /// <summary>檢查目標與時間限制，判定關卡是否結束。</summary>
        private void EvaluateOutcome()
        {
            if (Config.objectives != null && Config.objectives.Count > 0)
            {
                bool done = Config.objectiveMode == ObjectiveMode.All;
                foreach (var o in Config.objectives)
                {
                    bool d = IsObjectiveDone(o);
                    if (Config.objectiveMode == ObjectiveMode.All) done &= d;
                    else done |= d;
                }
                if (done)
                {
                    SetOutcome(LevelOutcome.Cleared);
                    return;
                }
            }

            if (Config.timeLimitSeconds > 0f && Elapsed >= Config.timeLimitSeconds)
                SetOutcome(LevelOutcome.Failed);
        }

        /// <summary>更新關卡結果並通知訂閱者。</summary>
        /// <param name="outcome">關卡目前或結束時的結果。</param>
        private void SetOutcome(LevelOutcome outcome)
        {
            if (Outcome != LevelOutcome.Playing) return;
            Outcome = outcome;
            if (OnOutcome != null) OnOutcome(outcome);
        }

        /// <summary>發送訊息供介面顯示。</summary>
        /// <param name="message">要顯示或傳遞的訊息。</param>
        private void Notify(string message)
        {
            if (OnMessage != null && !string.IsNullOrEmpty(message)) OnMessage(message);
        }

        /// <summary>通知顯示層指定土地的資料已變更。</summary>
        /// <param name="land">要查詢或更新的土地資料。</param>
        private void RaiseLandChanged(LandSlot land)
        {
            if (OnLandChanged != null) OnLandChanged(land);
        }

        /// <summary>通知訂閱者工人數量或職務指派已變更。</summary>
        private void RaiseWorkersChanged()
        {
            if (OnWorkersChanged != null) OnWorkersChanged();
        }

        /// <summary>通知訂閱者指定建築的內部狀態已變更。</summary>
        /// <param name="building">狀態變更的建築。</param>
        private void RaiseBuildingStateChanged(BuildingUnit building)
        {
            if (OnBuildingStateChanged != null) OnBuildingStateChanged(building);
        }

        #endregion

        #region 通關條件

        /// <summary>取得指定目標目前的完成數值。</summary>
        /// <param name="o">要查詢目前進度的目標。</param>
        public int ObjectiveCurrent(ObjectiveDef o)
        {
            switch (o.type)
            {
                case ObjectiveType.ProduceTotal:
                    return ProducedTotal(o.item);
                case ObjectiveType.HoldInStorage:
                    return MainStorage.Count(o.item);
                case ObjectiveType.BuildingLevel:
                    int best = 0;
                    foreach (var b in AllBuildings())
                        if (b.Kind == o.building) best = Mathf.Max(best, b.Level);
                    return best;
            }
            return 0;
        }

        /// <summary>判斷指定通關目標是否已達成。</summary>
        /// <param name="o">要判斷是否達成的目標。</param>
        public bool IsObjectiveDone(ObjectiveDef o)
        {
            return ObjectiveCurrent(o) >= o.amount;
        }

        /// <summary>產生此關卡目標的顯示文字。</summary>
        /// <param name="o">要產生顯示文字的目標。</param>
        public string ObjectiveLabel(ObjectiveDef o)
        {
            if (!string.IsNullOrEmpty(o.customLabel)) return o.customLabel;
            return BuildObjectiveLabel(o, Db);
        }

        /// <summary>依目標種類與資料表產生預設說明文字。</summary>
        /// <param name="o">要產生預設文字的目標。</param>
        /// <param name="db">用來取得材料與建築名稱的資料庫。</param>
        public static string BuildObjectiveLabel(ObjectiveDef o, LevelGameDatabase db)
        {
            if (!string.IsNullOrEmpty(o.customLabel)) return o.customLabel;
            switch (o.type)
            {
                case ObjectiveType.ProduceTotal:
                    return "累計生產 " + db.ingredients.DisplayName(o.item) + " ×" + o.amount;
                case ObjectiveType.HoldInStorage:
                    return "主倉庫持有 " + db.ingredients.DisplayName(o.item) + " ×" + o.amount;
                case ObjectiveType.BuildingLevel:
                    var def = db.buildings.Get(o.building);
                    return (def != null ? def.displayName : o.building.ToString()) + " 達到 Lv" + o.amount;
            }
            return o.type.ToString();
        }

        #endregion
    }
}
