using System.Collections.Generic;
using System.Linq;
using PlantPlanet.Game;
using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 建造選項的檢查結果（給建造清單顯示）
    /// </summary>
    public struct BuildOption
    {
        /// <summary>此建造選項對應的建築定義。</summary>
        public BuildingDef def;
        /// <summary>選取土地的地形是否允許建造。</summary>
        public bool terrainOk;
        /// <summary>主倉庫的可用材料是否足夠建造。</summary>
        public bool affordable;
        /// <summary>此建造選項是否符合地形與材料條件。</summary>
        public bool CanBuild => def != null && terrainOk && affordable;
    }

    public partial class LevelSession
    {
        #region 建造與升級

        /// <summary>列出關卡允許建造的建築及其地形、材料檢查結果。</summary>
        /// <param name="land">要查詢或更新的土地資料。</param>
        public List<BuildOption> GetBuildOptions(LandSlot land)
        {
            var list = new List<BuildOption>();
            if (Config.allowedBuildings == null) return list;
            foreach (var kind in Config.allowedBuildings)
            {
                var def = Buildings.Get(kind);
                if (def == null || def.MaxLevel == 0) continue;
                list.Add(new BuildOption
                {
                    def = def,
                    terrainOk = def.CanBuildOn(land.Terrain),
                    affordable = MainStorage.HasAll(def.GetLevel(1).cost),
                });
            }
            return list;
        }

        /// <summary>檢查土地、建築與材料條件，扣除材料並開始建造。</summary>
        /// <param name="landIndex">土地在星球清單中的索引。</param>
        /// <param name="kind">要查詢或操作的種類。</param>
        public CommandResult Build(int landIndex, ArchitectureKind kind)
        {
            if (Outcome != LevelOutcome.Playing) return CommandResult.Fail("關卡已結束");
            if (landIndex < 0 || landIndex >= Lands.Count) return CommandResult.Fail("土地不存在");
            var land = Lands[landIndex];
            if (!land.IsEmpty) return CommandResult.Fail("這塊土地已有建築");
            if (Config.allowedBuildings == null || !Config.allowedBuildings.Contains(kind)) return CommandResult.Fail("本關無法建造此建築");
            var def = Buildings.Get(kind);
            if (def == null || def.MaxLevel == 0) return CommandResult.Fail("缺少建築資料：" + kind);
            if (!def.CanBuildOn(land.Terrain)) return CommandResult.Fail(def.displayName + " 不能蓋在這種地形");

            var lv1 = def.GetLevel(1);
            if (!MainStorage.RemoveAll(lv1.cost)) return CommandResult.Fail("主倉庫材料不足");

            var building = new BuildingUnit(def, land, Balance.storageCapPerItem)
            {
                Level = 0,
                UnderConstruction = true,
                TargetLevel = 1,
                BuildElapsed = 0f,
                BuildDuration = Mathf.Max(0f, lv1.buildTime),
                PaidCost = new List<ItemAmount>(lv1.cost),
            };
            land.Building = building;
            RaiseLandChanged(land);
            if (building.BuildDuration <= 0f) CompleteConstruction(building);
            return CommandResult.Ok("開始建造 " + def.displayName);
        }

        /// <summary>檢查升級條件並扣除材料，開始下一級施工。</summary>
        /// <param name="landIndex">土地在星球清單中的索引。</param>
        public CommandResult Upgrade(int landIndex)
        {
            if (Outcome != LevelOutcome.Playing) return CommandResult.Fail("關卡已結束");
            var b = BuildingAt(landIndex);
            if (b == null) return CommandResult.Fail("沒有建築");
            if (b.UnderConstruction) return CommandResult.Fail("施工中");
            if (!b.CanUpgrade) return CommandResult.Fail("已達最高等級");

            var next = b.Def.GetLevel(b.Level + 1);
            if (!MainStorage.RemoveAll(next.cost)) return CommandResult.Fail("主倉庫材料不足");

            b.UnderConstruction = true;
            b.TargetLevel = b.Level + 1;
            b.BuildElapsed = 0f;
            b.BuildDuration = Mathf.Max(0f, next.buildTime);
            b.PaidCost = new List<ItemAmount>(next.cost);
            RaiseLandChanged(b.Land);
            if (b.BuildDuration <= 0f) CompleteConstruction(b);
            return CommandResult.Ok(b.Def.displayName + " 開始升級");
        }

        /// <summary>取消施工並退還材料</summary>
        /// <param name="landIndex">土地在星球清單中的索引。</param>
        public CommandResult CancelConstruction(int landIndex)
        {
            var b = BuildingAt(landIndex);
            if (b == null || !b.UnderConstruction) return CommandResult.Fail("沒有施工中的工程");

            foreach (var c in b.PaidCost) MainStorage.Add(c.item, c.amount);
            b.PaidCost.Clear();
            b.UnderConstruction = false;
            b.BuildElapsed = 0f;

            if (b.Level <= 0)
            {
                RemoveBuilding(b);
                return CommandResult.Ok("已取消建造，材料已退回");
            }
            RaiseLandChanged(b.Land);
            return CommandResult.Ok("已取消升級，材料已退回");
        }

        /// <summary>拆除建築：本地倉庫材料全部消失，不退還建造材料</summary>
        /// <param name="landIndex">土地在星球清單中的索引。</param>
        public CommandResult Demolish(int landIndex)
        {
            var b = BuildingAt(landIndex);
            if (b == null) return CommandResult.Fail("沒有建築");
            if (b.Def.isMainWarehouse) return CommandResult.Fail("主倉庫不能拆除");
            string name = b.Def.displayName;
            RemoveBuilding(b);
            return CommandResult.Ok("已拆除 " + name);
        }

        /// <summary>完成建造或升級，調整配方指派、人數與土地顯示。</summary>
        /// <param name="b">剛完成建造或升級的建築。</param>
        private void CompleteConstruction(BuildingUnit b)
        {
            List<RecipeDef> oldRecipes = b.IsOperational ? new List<RecipeDef>(b.Recipes) : new List<RecipeDef>();
            int previous = b.Level;

            b.Level = b.TargetLevel;
            b.UnderConstruction = false;
            b.BuildElapsed = 0f;
            b.PaidCost.Clear();

            // 升級後配方清單可能改變：依主要產物重新對應工人的工作
            if (previous > 0)
            {
                var newRecipes = b.Recipes;
                foreach (var w in Workers)
                {
                    if (w.Role != WorkerRole.Producer || w.JobBuilding != b) continue;
                    var oldOutput = w.JobRecipe >= 0 && w.JobRecipe < oldRecipes.Count ? oldRecipes[w.JobRecipe].MainOutput : IngredientKind.None;
                    int newIndex = newRecipes.FindIndex(r => r.MainOutput == oldOutput);
                    if (newIndex < 0) ReleaseWorker(w);
                    else w.JobRecipe = newIndex;
                }
                // 若人力上限下降，釋放多餘工人
                while (AssignedCount(b) > b.WorkerSlots)
                {
                    var extra = Workers.LastOrDefault(w => w.Role == WorkerRole.Producer && w.JobBuilding == b);
                    if (extra == null) break;
                    ReleaseWorker(extra);
                }
            }

            var lv = b.CurrentLevelDef;
            if (b.Def.isMainWarehouse && Config.canAddPopulation && previous > 0 && lv != null && lv.populationGain > 0)
            {
                for (int i = 0; i < lv.populationGain; i++) SpawnWorker(b.Land.Angle, true);
                Notify(b.Def.displayName + " 升到 Lv" + b.Level + "，增加 " + lv.populationGain + " 位工人");
            }
            else if (previous <= 0)
            {
                Notify(b.Def.displayName + " 建造完成");
            }
            else
            {
                Notify(b.Def.displayName + " 升到 Lv" + b.Level);
            }

            RaiseLandChanged(b.Land);
        }

        /// <summary>移除建築並處理相關工人與搬運工作。</summary>
        /// <param name="b">要移除的建築。</param>
        private void RemoveBuilding(BuildingUnit b)
        {
            foreach (var w in Workers.ToArray())
            {
                if (w.Role == WorkerRole.Producer && w.JobBuilding == b)
                {
                    ReleaseWorker(w);
                    continue;
                }
                if (w.Job != null) FixJobForRemovedBuilding(w, b);
                if (w.EatAt == b) w.EatAt = null;
            }

            b.Land.Building = null;
            RaiseLandChanged(b.Land);
        }

        /// <summary>依土地索引取得建築，索引無效或土地為空時回傳空值。</summary>
        /// <param name="landIndex">土地在星球清單中的索引。</param>
        private BuildingUnit BuildingAt(int landIndex)
        {
            if (landIndex < 0 || landIndex >= Lands.Count) return null;
            return Lands[landIndex].Building;
        }

        #endregion

        #region 工人指派

        /// <summary>指派一位閒置工人到建築的配方</summary>
        /// <param name="landIndex">土地在星球清單中的索引。</param>
        /// <param name="recipeIndex">指定生產配方的索引，從 0 開始。</param>
        public CommandResult AssignProducer(int landIndex, int recipeIndex)
        {
            var b = BuildingAt(landIndex);
            if (b == null || !b.IsOperational || !b.IsProduction) return CommandResult.Fail("此建築目前無法工作");
            if (recipeIndex < 0 || recipeIndex >= b.Recipes.Count) return CommandResult.Fail("配方不存在");
            if (AssignedCount(b) >= b.WorkerSlots) return CommandResult.Fail("人力已滿，升級可增加人數");

            var w = NearestIdleWorker(b.Land.Angle);
            if (w == null) return CommandResult.Fail("沒有閒置工人");

            w.Role = WorkerRole.Producer;
            w.JobBuilding = b;
            w.JobRecipe = recipeIndex;
            GoToWork(w);
            RaiseWorkersChanged();
            return CommandResult.Ok();
        }

        /// <summary>解除指定配方的一位生產工人，優先選擇尚未生產者。</summary>
        /// <param name="landIndex">土地在星球清單中的索引。</param>
        /// <param name="recipeIndex">指定生產配方的索引，從 0 開始。</param>
        public CommandResult UnassignProducer(int landIndex, int recipeIndex)
        {
            var b = BuildingAt(landIndex);
            if (b == null) return CommandResult.Fail("沒有建築");
            // 優先釋放尚未開始生產的工人
            var candidates = Workers.Where(w => w.Role == WorkerRole.Producer && w.JobBuilding == b && w.JobRecipe == recipeIndex).ToList();
            if (candidates.Count == 0) return CommandResult.Fail("此項目沒有工人");
            var target = candidates.FirstOrDefault(w => w.Activity != WorkerActivity.Producing) ?? candidates[0];
            ReleaseWorker(target);
            return CommandResult.Ok();
        }

        /// <summary>在主倉庫指派一位搬運工</summary>
        public CommandResult AssignHauler()
        {
            var house = MainWarehouse;
            var w = NearestIdleWorker(house != null ? house.Land.Angle : 0f);
            if (w == null) return CommandResult.Fail("沒有閒置工人");
            w.Role = WorkerRole.Hauler;
            w.Activity = WorkerActivity.HaulWaiting;
            w.PlanCooldown = 0f;
            RaiseWorkersChanged();
            return CommandResult.Ok();
        }

        /// <summary>解除一位搬運工的指派，優先選擇沒有搬運工作的工人。</summary>
        public CommandResult UnassignHauler()
        {
            var haulers = Workers.Where(w => w.Role == WorkerRole.Hauler).ToList();
            if (haulers.Count == 0) return CommandResult.Fail("沒有搬運工");
            var target = haulers.FirstOrDefault(w => w.Job == null) ?? haulers[haulers.Count - 1];
            ReleaseWorker(target);
            return CommandResult.Ok();
        }

        /// <summary>生產條緊急供料：把此配方的供料排到最前面（再按一次取消）</summary>
        /// <param name="landIndex">土地在星球清單中的索引。</param>
        /// <param name="recipeIndex">指定生產配方的索引，從 0 開始。</param>
        public CommandResult ToggleEmergency(int landIndex, int recipeIndex)
        {
            var b = BuildingAt(landIndex);
            if (b == null || recipeIndex < 0 || recipeIndex >= b.Recipes.Count) return CommandResult.Fail("配方不存在");
            if (!b.Recipes[recipeIndex].HasInputs) return CommandResult.Fail("此項目不需要材料");
            if (b.EmergencyStamp.ContainsKey(recipeIndex))
            {
                b.EmergencyStamp.Remove(recipeIndex);
                RaiseBuildingStateChanged(b);
                return CommandResult.Ok("已取消緊急供料");
            }
            b.EmergencyStamp[recipeIndex] = Elapsed;
            RaiseBuildingStateChanged(b);
            return CommandResult.Ok("已設為緊急供料");
        }

        /// <summary>尋找距離指定角度最近的閒置工人。</summary>
        /// <param name="angle">用來比較工人距離的目標角度，單位為度。</param>
        private WorkerUnit NearestIdleWorker(float angle)
        {
            WorkerUnit best = null;
            float bestDist = float.MaxValue;
            foreach (var w in Workers)
            {
                if (w.Role != WorkerRole.Idle) continue;
                float d = AngleDistance(w.Angle, angle);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = w;
                }
            }
            return best;
        }

        /// <summary>建立工人資料並加入清單，通知顯示層新增工人。</summary>
        /// <param name="angle">新工人生成位置的角度，單位為度。</param>
        /// <param name="notify">目前保留此參數；新增工人時會直接發送事件。</param>
        private WorkerUnit SpawnWorker(float angle, bool notify)
        {
            var w = new WorkerUnit
            {
                Id = nextWorkerId++,
                Angle = angle,
                TargetAngle = angle,
                Stamina = Balance.maxStamina,
                Role = WorkerRole.Idle,
                Activity = WorkerActivity.Idle,
            };
            Workers.Add(w);
            if (OnWorkerAdded != null) OnWorkerAdded(w);
            RaiseWorkersChanged();
            return w;
        }

        /// <summary>讓工人放下目前工作回到閒置；手上材料立即回到取料原位</summary>
        /// <param name="w">要解除職務並處理目前工作的工人。</param>
        private void ReleaseWorker(WorkerUnit w)
        {
            if (w.Role == WorkerRole.Producer && w.Activity == WorkerActivity.Producing && w.CurrentRecipe != null && w.JobBuilding != null && w.JobBuilding.Storage != null)
            {
                w.JobBuilding.Storage.AddAll(w.CurrentRecipe.inputs);
            }
            if (w.Job != null) AbortJob(w);

            w.CurrentRecipe = null;
            w.WorkProgress = 0f;
            w.JobBuilding = null;
            w.JobRecipe = -1;
            w.Role = WorkerRole.Idle;
            w.EatAt = null;

            var storage = NearestStorageBuilding(w.Angle);
            if (storage != null && AngleDistance(w.Angle, storage.Land.Angle) > 0.5f)
            {
                w.TargetAngle = storage.Land.Angle;
                w.Activity = WorkerActivity.Returning;
            }
            else
            {
                w.Activity = WorkerActivity.Idle;
            }
            RaiseWorkersChanged();
        }

        #endregion
    }
}
