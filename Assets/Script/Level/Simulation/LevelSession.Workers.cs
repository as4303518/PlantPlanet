using System.Collections.Generic;
using System.Linq;
using PlantPlanet.Game;
using UnityEngine;

namespace PlantPlanet.Level
{
    public partial class LevelSession
    {
        /// <summary>依工人的行動狀態推進移動、生產、搬運或進食。</summary>
        /// <param name="w">本次要更新的工人。</param>
        /// <param name="dt">本次更新經過的時間，單位為秒。</param>
        private void TickWorker(WorkerUnit w, float dt)
        {
            // 個人料理士氣隨時間消退
            if (w.PersonalMorale > 0f)
            {
                float decay = (Balance.personalMoraleDecayPerMinute / 60f) * dt;
                w.PersonalMorale = Mathf.Max(0f, w.PersonalMorale - decay);
            }

            // 工作或搬運時消耗體力（各工作類別相同）
            if (w.IsWorkingActivity)
            {
                w.Stamina = Mathf.Max(0f, w.Stamina - Balance.staminaDrainPerSecond * dt);
            }

            switch (w.Activity)
            {
                case WorkerActivity.Idle:
                    break;

                case WorkerActivity.Returning:
                    if (MoveTowards(w, w.TargetAngle, dt))
                        w.Activity = WorkerActivity.Idle;
                    break;

                case WorkerActivity.GoingToEat:
                    TickGoingToEat(w, dt);
                    break;

                case WorkerActivity.Eating:
                    TickEating(w, dt);
                    break;

                case WorkerActivity.GoingToWork:
                    if (w.JobBuilding == null || !w.JobBuilding.IsOperational)
                    {
                        ReleaseWorker(w);
                        break;
                    }
                    if (MoveTowards(w, w.JobBuilding.Land.Angle, dt))
                    {
                        TryStartProductionCycle(w);
                    }
                    break;

                case WorkerActivity.WaitingInputs:
                case WorkerActivity.OutputFull:
                    if (w.JobBuilding == null || !w.JobBuilding.IsOperational)
                    {
                        ReleaseWorker(w);
                        break;
                    }
                    TryStartProductionCycle(w);
                    break;

                case WorkerActivity.Producing:
                    TickProducing(w, dt);
                    break;

                case WorkerActivity.HaulWaiting:
                    TickHaulWaiting(w, dt);
                    break;

                case WorkerActivity.HaulToPickup:
                    TickHaulToPickup(w, dt);
                    break;

                case WorkerActivity.HaulPickingUp:
                    TickHaulPickingUp(w, dt);
                    break;

                case WorkerActivity.HaulToDrop:
                    TickHaulToDrop(w, dt);
                    break;

                case WorkerActivity.HaulDropping:
                    TickHaulDropping(w, dt);
                    break;
            }
        }

        /// <summary>依體力與士氣計算速度，讓工人沿星球移向目標角度。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        /// <param name="targetAngle">工人要移往的角度，單位為度。</param>
        /// <param name="dt">本次更新經過的時間，單位為秒。</param>
        private bool MoveTowards(WorkerUnit w, float targetAngle, float dt)
        {
            // 士氣與體力共同影響搬運／移動速度
            float speed = Balance.workerMoveSpeed * Efficiency(w);
            w.Angle = Mathf.MoveTowardsAngle(w.Angle, targetAngle, speed * dt);
            if (w.Angle < 0f) w.Angle += 360f;
            if (w.Angle >= 360f) w.Angle -= 360f;
            return AngleDistance(w.Angle, targetAngle) <= 0.25f;
        }

        #region 生產流程

        /// <summary>安排工人前往已指派的生產建築，抵達時嘗試開始生產。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        private void GoToWork(WorkerUnit w)
        {
            if (w.JobBuilding == null)
            {
                ReleaseWorker(w);
                return;
            }
            w.TargetAngle = w.JobBuilding.Land.Angle;
            if (AngleDistance(w.Angle, w.TargetAngle) <= 0.25f)
            {
                TryStartProductionCycle(w);
            }
            else
            {
                w.Activity = WorkerActivity.GoingToWork;
            }
        }

        /// <summary>檢查產物空間與投入材料，條件足夠時開始一輪生產。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        private void TryStartProductionCycle(WorkerUnit w)
        {
            var b = w.JobBuilding;
            if (b == null || !b.IsOperational || w.JobRecipe < 0 || w.JobRecipe >= b.Recipes.Count)
            {
                ReleaseWorker(w);
                return;
            }

            var recipe = b.Recipes[w.JobRecipe];

            // 檢查本地倉庫是否達上限（依 Notion：達上限時生產工人閒置）
            if (b.Storage != null && recipe.outputs != null)
            {
                foreach (var o in recipe.outputs)
                {
                    if (b.Storage.SpaceFor(o.item) < o.amount)
                    {
                        w.Activity = WorkerActivity.OutputFull;
                        return;
                    }
                }
            }

            // 檢查投入材料（生產工人不自行取料，由搬運工人供料）
            if (recipe.HasInputs)
            {
                if (b.Storage == null || !b.Storage.HasAll(recipe.inputs))
                {
                    w.Activity = WorkerActivity.WaitingInputs;
                    return;
                }
                b.Storage.RemoveAll(recipe.inputs);
            }

            w.CurrentRecipe = recipe;
            w.WorkProgress = 0f;
            w.Activity = WorkerActivity.Producing;
        }

        /// <summary>推進生產進度，完成後存入產物並檢查是否需要進食。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        /// <param name="dt">本次推進生產的時間，單位為秒。</param>
        private void TickProducing(WorkerUnit w, float dt)
        {
            var b = w.JobBuilding;
            if (b == null || !b.IsOperational || w.CurrentRecipe == null)
            {
                ReleaseWorker(w);
                return;
            }

            w.WorkProgress += dt * Efficiency(w);
            if (w.WorkProgress < w.CurrentRecipe.duration) return;

            // 完成一輪生產
            var recipe = w.CurrentRecipe;
            w.CurrentRecipe = null;
            w.WorkProgress = 0f;

            if (recipe.outputs != null)
            {
                foreach (var o in recipe.outputs)
                {
                    int added = b.Storage != null ? b.Storage.Add(o.item, o.amount) : MainStorage.Add(o.item, o.amount);
                    if (added > 0)
                    {
                        int cur;
                        ProducedTotals.TryGetValue(o.item, out cur);
                        ProducedTotals[o.item] = cur + added;
                        if (OnProduced != null) OnProduced(b.Land, o.item, added);
                    }
                }
            }

            // 完成一份工作後檢查體力，低於最低要求則前往倉庫進食
            if (ShouldGoEat(w))
            {
                StartGoingToEat(w);
                return;
            }

            TryStartProductionCycle(w);
        }

        #endregion

        #region 自動供餐與進食

        /// <summary>檢查體力是否低於供餐門檻，以及是否有可用食物。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        private bool ShouldGoEat(WorkerUnit w)
        {
            if (w.Stamina > Food.MinStamina) return false;
            if (Food.Supplied.Count == 0) return false;
            if (NearestStorageBuilding(w.Angle) == null) return false;
            return PickFood(w.Stamina) != IngredientKind.None;
        }

        /// <summary>安排工人前往最近的倉庫進食。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        private void StartGoingToEat(WorkerUnit w)
        {
            var storage = NearestStorageBuilding(w.Angle);
            if (storage == null)
            {
                ResumeAfterEat(w);
                return;
            }
            w.EatAt = storage;
            w.EatenThisVisit = false;
            w.TargetAngle = storage.Land.Angle;
            w.Activity = WorkerActivity.GoingToEat;
        }

        /// <summary>推進工人前往供餐倉庫的移動，抵達後嘗試取餐。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        /// <param name="dt">本次更新經過的時間，單位為秒。</param>
        private void TickGoingToEat(WorkerUnit w, float dt)
        {
            if (w.EatAt == null || !w.EatAt.IsOperational)
            {
                w.EatAt = NearestStorageBuilding(w.Angle);
                if (w.EatAt == null)
                {
                    ResumeAfterEat(w);
                    return;
                }
            }

            if (MoveTowards(w, w.EatAt.Land.Angle, dt))
            {
                TryStartEating(w);
            }
        }

        /// <summary>選取並扣除一份食物，開始進食計時。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        private void TryStartEating(WorkerUnit w)
        {
            var food = PickFood(w.Stamina);
            if (food == IngredientKind.None || !MainStorage.Remove(food, 1))
            {
                ResumeAfterEat(w);
                return;
            }

            w.CarryItem = food;
            w.CarryAmount = 1;
            w.Timer = Balance.eatDuration;
            w.Activity = WorkerActivity.Eating;
        }

        /// <summary>推進進食計時，完成後恢復體力與個人士氣。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        /// <param name="dt">本次更新經過的時間，單位為秒。</param>
        private void TickEating(WorkerUnit w, float dt)
        {
            w.Timer -= dt;
            if (w.Timer > 0f) return;

            var def = Ingredients.Get(w.CarryItem);
            w.CarryItem = IngredientKind.None;
            w.CarryAmount = 0;

            if (def != null)
            {
                w.Stamina = Mathf.Min(Balance.maxStamina, w.Stamina + def.staminaRestore);
                if (def.moraleBonus > 0f)
                {
                    w.PersonalMorale = Mathf.Min(Balance.personalMoraleCap, w.PersonalMorale + def.moraleBonus);
                }
            }
            w.EatenThisVisit = true;

            // 吃飽最低要求：吃完仍低於目標且有供應食物，繼續吃
            float target = Mathf.Max(Food.MinStamina, Food.EatUntil);
            if (w.Stamina < target && w.Stamina < Balance.maxStamina && PickFood(w.Stamina) != IngredientKind.None)
            {
                TryStartEating(w);
                return;
            }

            ResumeAfterEat(w);
        }

        /// <summary>依原本職務恢復生產、等待搬運或回到閒置。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        private void ResumeAfterEat(WorkerUnit w)
        {
            w.EatAt = null;
            if (w.Role == WorkerRole.Producer)
            {
                GoToWork(w);
            }
            else if (w.Role == WorkerRole.Hauler)
            {
                w.Activity = WorkerActivity.HaulWaiting;
                w.PlanCooldown = 0f;
            }
            else
            {
                w.Activity = WorkerActivity.Idle;
            }
        }

        /// <summary>
        /// 依 Notion 02 規則選餐：
        /// - ClosestFit：補充量與體力缺額的絕對差最小
        /// - FillFirst：先找能補滿體力的食物再比差額；都補不滿則選補充量最大
        /// </summary>
        /// <param name="currentStamina">工人目前的體力值。</param>
        public IngredientKind PickFood(float currentStamina)
        {
            float missing = Mathf.Max(0f, Balance.maxStamina - currentStamina);
            if (missing <= 0.01f) return IngredientKind.None;

            var available = new List<IngredientDef>();
            foreach (var kind in Food.Supplied)
            {
                if (MainStorage.Available(kind) <= 0) continue;
                var def = Ingredients.Get(kind);
                if (def != null && def.isFood && def.staminaRestore > 0f) available.Add(def);
            }
            if (available.Count == 0) return IngredientKind.None;

            if (Food.Mode == FoodSelectMode.FillFirst)
            {
                var full = available.Where(d => d.staminaRestore >= missing).ToList();
                if (full.Count > 0)
                {
                    return full.OrderBy(d => Mathf.Abs(d.staminaRestore - missing))
                        .ThenByDescending(d => d.staminaRestore)
                        .ThenBy(d => d.kind)
                        .First().kind;
                }
                return available.OrderByDescending(d => d.staminaRestore).ThenBy(d => d.kind).First().kind;
            }

            return available.OrderBy(d => Mathf.Abs(d.staminaRestore - missing))
                .ThenByDescending(d => d.staminaRestore)
                .ThenBy(d => d.kind)
                .First().kind;
        }

        #endregion

        #region 搬運排程

        /// <summary>等待排程冷卻後尋找搬運工作，或在需要時前往進食。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        /// <param name="dt">本次更新經過的時間，單位為秒。</param>
        private void TickHaulWaiting(WorkerUnit w, float dt)
        {
            if (ShouldGoEat(w))
            {
                StartGoingToEat(w);
                return;
            }

            w.PlanCooldown -= dt;
            if (w.PlanCooldown > 0f) return;

            var job = PlanHaulJob(w);
            if (job == null)
            {
                w.PlanCooldown = 0.25f;
                return;
            }

            w.Job = job;
            w.TargetAngle = job.PickupAt.Land.Angle;
            w.Activity = WorkerActivity.HaulToPickup;
        }

        /// <summary>檢查搬運工作並推進前往取貨地點的移動。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        /// <param name="dt">本次更新經過的時間，單位為秒。</param>
        private void TickHaulToPickup(WorkerUnit w, float dt)
        {
            if (w.Job == null || !IsJobValid(w.Job))
            {
                AbortJob(w);
                return;
            }
            if (MoveTowards(w, w.Job.PickupAt.Land.Angle, dt))
            {
                w.Timer = Balance.pickupDuration;
                w.Activity = WorkerActivity.HaulPickingUp;
            }
        }

        /// <summary>推進取貨計時，完成後取出預約材料並安排送貨。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        /// <param name="dt">本次更新經過的時間，單位為秒。</param>
        private void TickHaulPickingUp(WorkerUnit w, float dt)
        {
            if (w.Job == null || !IsJobValid(w.Job))
            {
                AbortJob(w);
                return;
            }
            w.Timer -= dt;
            if (w.Timer > 0f) return;

            var srcStorage = w.Job.Source != null ? w.Job.Source.Storage : MainStorage;
            int taken = srcStorage.TakeReserved(w.Job.Item, w.Job.Amount);
            if (taken <= 0)
            {
                AbortJob(w);
                return;
            }

            // 若實際取到的數量小於預計，調整目的地的 Incoming
            if (taken < w.Job.Amount && w.Job.Dest != null)
            {
                w.Job.Dest.AddIncoming(w.Job.Item, -(w.Job.Amount - taken));
            }
            w.Job.Amount = taken;
            w.Job.PickedUp = true;
            w.CarryItem = w.Job.Item;
            w.CarryAmount = taken;

            w.TargetAngle = w.Job.DropAt.Land.Angle;
            w.Activity = WorkerActivity.HaulToDrop;
        }

        /// <summary>推進前往放貨地點的移動，抵達後開始放貨計時。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        /// <param name="dt">本次更新經過的時間，單位為秒。</param>
        private void TickHaulToDrop(WorkerUnit w, float dt)
        {
            if (w.Job == null || !IsJobValid(w.Job))
            {
                AbortJob(w);
                return;
            }
            if (MoveTowards(w, w.Job.DropAt.Land.Angle, dt))
            {
                w.Timer = Balance.pickupDuration;
                w.Activity = WorkerActivity.HaulDropping;
            }
        }

        /// <summary>完成放貨，清理搬運資料並判斷下一步行動。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        /// <param name="dt">本次更新經過的時間，單位為秒。</param>
        private void TickHaulDropping(WorkerUnit w, float dt)
        {
            if (w.Job == null)
            {
                w.Activity = WorkerActivity.HaulWaiting;
                return;
            }
            w.Timer -= dt;
            if (w.Timer > 0f) return;

            var job = w.Job;
            var dstStorage = job.Dest != null ? job.Dest.Storage : MainStorage;
            if (job.Dest != null) job.Dest.AddIncoming(job.Item, -job.Amount);

            int placed = dstStorage.Add(w.CarryItem, w.CarryAmount);
            int leftover = w.CarryAmount - placed;
            if (leftover > 0)
            {
                // 若目的滿了，退回主倉庫
                MainStorage.Add(w.CarryItem, leftover);
            }

            w.CarryItem = IngredientKind.None;
            w.CarryAmount = 0;
            w.Job = null;

            // 完成一份工作後檢查體力
            if (ShouldGoEat(w))
            {
                StartGoingToEat(w);
                return;
            }

            w.Activity = WorkerActivity.HaulWaiting;
            w.PlanCooldown = 0f;
        }

        /// <summary>確認搬運工作涉及的建築仍存在。</summary>
        /// <param name="job">要檢查的搬運工作。</param>
        private bool IsJobValid(HaulJob job)
        {
            if (job.PickupAt == null || job.PickupAt.Land.Building != job.PickupAt) return false;
            if (job.DropAt == null || job.DropAt.Land.Building != job.DropAt) return false;
            if (job.Source != null && job.Source.Land.Building != job.Source) return false;
            if (job.Dest != null && job.Dest.Land.Building != job.Dest) return false;
            return true;
        }

        /// <summary>中止搬運，釋放預約或嘗試將已取材料退回倉庫。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        private void AbortJob(WorkerUnit w)
        {
            var job = w.Job;
            w.Job = null;
            if (job == null) return;

            if (job.Dest != null && job.Dest.Land.Building == job.Dest)
                job.Dest.AddIncoming(job.Item, -job.Amount);

            if (!job.PickedUp)
            {
                var srcStorage = job.Source != null && job.Source.Land.Building == job.Source ? job.Source.Storage : MainStorage;
                srcStorage.Release(job.Item, job.Amount);
            }
            else if (w.IsCarrying)
            {
                // 手上材料回到取料原位（若原建築已被拆則進主倉庫）
                var returnStorage = job.Source != null && job.Source.Land.Building == job.Source ? job.Source.Storage : MainStorage;
                int returned = returnStorage.Add(w.CarryItem, w.CarryAmount);
                if (returned < w.CarryAmount) MainStorage.Add(w.CarryItem, w.CarryAmount - returned);
                w.CarryItem = IngredientKind.None;
                w.CarryAmount = 0;
            }

            if (w.Role == WorkerRole.Hauler)
            {
                w.Activity = WorkerActivity.HaulWaiting;
                w.PlanCooldown = 0.1f;
            }
        }

        /// <summary>建築移除時，中止涉及該建築的搬運工作。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        /// <param name="removed">剛從土地移除的建築。</param>
        private void FixJobForRemovedBuilding(WorkerUnit w, BuildingUnit removed)
        {
            var job = w.Job;
            if (job == null) return;
            if (job.Source == removed || job.PickupAt == removed || job.Dest == removed || job.DropAt == removed)
            {
                AbortJob(w);
            }
        }

        /// <summary>
        /// 規劃下一個搬運工作：
        /// 1. 緊急供料（後按的排最前）
        /// 2. 一般生產建築的缺料供料（優先從靠近需求建築且有材料的建築直接取料）
        /// 3. 將生產建築的成品搬回主倉庫（主倉庫達上限時不搬）
        /// </summary>
        /// <param name="hauler">正在尋找工作的搬運工。</param>
        private HaulJob PlanHaulJob(WorkerUnit hauler)
        {
            // 1. 收集所有需要供料的配方（依緊急優先排序）
            var demands = new List<(BuildingUnit b, int recipeIdx, IngredientKind item, int need, float emergencyStamp)>();
            foreach (var b in AllBuildings())
            {
                if (!b.IsProduction || !b.IsOperational || b.Storage == null) continue;
                var recipes = b.Recipes;
                for (int r = 0; r < recipes.Count; r++)
                {
                    int workersOnRecipe = AssignedCount(b, r);
                    if (workersOnRecipe <= 0) continue;
                    var recipe = recipes[r];
                    if (!recipe.HasInputs) continue;

                    float stamp;
                    bool isEmergency = b.EmergencyStamp.TryGetValue(r, out stamp);
                    if (!isEmergency) stamp = -1f;

                    foreach (var inp in recipe.inputs)
                    {
                        int target = inp.amount * workersOnRecipe * Mathf.Max(1, Balance.inputBufferCycles);
                        int current = b.Storage.Count(inp.item) + b.IncomingOf(inp.item);
                        int need = target - current;
                        if (need > 0 && b.Storage.SpaceFor(inp.item) > 0)
                        {
                            demands.Add((b, r, inp.item, Mathf.Min(need, b.Storage.SpaceFor(inp.item)), stamp));
                        }
                    }
                }
            }

            // 緊急供料排最前（後按的 stamp 較大排在前面），一般供料依距離排序
            demands.Sort((a, b) =>
            {
                bool aEm = a.emergencyStamp >= 0f;
                bool bEm = b.emergencyStamp >= 0f;
                if (aEm != bEm) return aEm ? -1 : 1;
                if (aEm && bEm) return b.emergencyStamp.CompareTo(a.emergencyStamp);
                return AngleDistance(hauler.Angle, a.b.Land.Angle).CompareTo(AngleDistance(hauler.Angle, b.b.Land.Angle));
            });

            foreach (var d in demands)
            {
                var job = TryCreateSupplyJob(d.b, d.recipeIdx, d.item, d.need);
                if (job != null) return job;
            }

            // 2. 搬運成品到主倉庫（優先搬出本地倉庫較多／較近的）
            var mainStore = NearestStorageBuilding(hauler.Angle);
            if (mainStore == null) return null;

            BuildingUnit bestSrc = null;
            IngredientKind bestItem = IngredientKind.None;
            int bestAmount = 0;
            float bestScore = float.MaxValue;

            foreach (var b in AllBuildings())
            {
                if (b.Storage == null || !b.IsOperational) continue;
                foreach (var pair in b.Storage.NonEmptyItems())
                {
                    if (!b.Exportable.Contains(pair.Key)) continue;
                    int avail = b.Storage.Available(pair.Key);
                    if (avail <= 0) continue;
                    int space = MainStorage.SpaceFor(pair.Key);
                    if (space <= 0) continue;

                    float dist = AngleDistance(hauler.Angle, b.Land.Angle);
                    // 庫存越多越優先
                    float score = dist - avail * 5f;
                    if (score < bestScore)
                    {
                        bestScore = score;
                        bestSrc = b;
                        bestItem = pair.Key;
                        bestAmount = Mathf.Min(avail, Mathf.Min(Balance.carryCapacity, space));
                    }
                }
            }

            if (bestSrc != null && bestAmount > 0 && bestSrc.Storage.Reserve(bestItem, bestAmount))
            {
                var dropStore = NearestStorageBuilding(bestSrc.Land.Angle) ?? mainStore;
                return new HaulJob
                {
                    Item = bestItem,
                    Amount = bestAmount,
                    Source = bestSrc,
                    PickupAt = bestSrc,
                    Dest = null,
                    DropAt = dropStore,
                };
            }

            return null;
        }

        /// <summary>
        /// 尋找距離需求建築最近且有材料的來源（其他建築本地倉庫或主倉庫）
        /// </summary>
        /// <param name="dest">接收材料的目標建築。</param>
        /// <param name="recipeIdx">此供料需求對應的配方索引。</param>
        /// <param name="item">目標配方需要的材料種類。</param>
        /// <param name="need">目標建築尚需補充的材料數量。</param>
        private HaulJob TryCreateSupplyJob(BuildingUnit dest, int recipeIdx, IngredientKind item, int need)
        {
            BuildingUnit bestSource = null; // null = MainStorage
            BuildingUnit bestPickup = null;
            float bestDist = float.MaxValue;
            int bestAvail = 0;

            // 先檢查主倉庫（以離需求建築最近的倉庫作為取貨點）
            int mainAvail = MainStorage.Available(item);
            if (mainAvail > 0)
            {
                var nearestStore = NearestStorageBuilding(dest.Land.Angle);
                if (nearestStore != null)
                {
                    bestSource = null;
                    bestPickup = nearestStore;
                    bestDist = AngleDistance(dest.Land.Angle, nearestStore.Land.Angle);
                    bestAvail = mainAvail;
                }
            }

            // 再檢查其他允許搬出此材料的建築（可就近直供，不需先回主倉庫）
            foreach (var b in AllBuildings())
            {
                if (b == dest || b.Storage == null || !b.IsOperational) continue;
                if (!b.Exportable.Contains(item)) continue;
                int avail = b.Storage.Available(item);
                if (avail <= 0) continue;
                float dist = AngleDistance(dest.Land.Angle, b.Land.Angle);
                if (dist < bestDist)
                {
                    bestSource = b;
                    bestPickup = b;
                    bestDist = dist;
                    bestAvail = avail;
                }
            }

            if (bestPickup == null || bestAvail <= 0) return null;

            int amount = Mathf.Min(need, Mathf.Min(bestAvail, Balance.carryCapacity));
            if (amount <= 0) return null;

            var srcStorage = bestSource != null ? bestSource.Storage : MainStorage;
            if (!srcStorage.Reserve(item, amount)) return null;

            dest.AddIncoming(item, amount);
            return new HaulJob
            {
                Item = item,
                Amount = amount,
                Source = bestSource,
                PickupAt = bestPickup,
                Dest = dest,
                DropAt = dest,
                RecipeIndex = recipeIdx,
            };
        }

        #endregion
    }
}
