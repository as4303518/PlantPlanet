using System.Collections.Generic;
using PlantPlanet.Game;
using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 星球上的一塊土地
    /// </summary>
    public class LandSlot
    {
        /// <summary>土地在星球清單中的索引。</summary>
        public int Index;
        /// <summary>土地中心角度（0 在星球正上方，逆時針增加）</summary>
        public float Angle;
        /// <summary>單塊土地涵蓋的角度，單位為度。</summary>
        public float Radian;
        /// <summary>土地的地形種類。</summary>
        public TerrainKind Terrain;
        /// <summary>土地上的建築執行資料，空地為空值。</summary>
        public BuildingUnit Building;

        /// <summary>此土地是否沒有建築。</summary>
        public bool IsEmpty => Building == null;
    }

    /// <summary>
    /// 建築在關卡中的執行狀態
    /// </summary>
    public class BuildingUnit
    {
        /// <summary>沒有可用配方時回傳的空清單。</summary>
        private static readonly List<RecipeDef> EmptyRecipes = new List<RecipeDef>();

        /// <summary>建築的靜態定義。</summary>
        public readonly BuildingDef Def;
        /// <summary>建築所在的土地。</summary>
        public readonly LandSlot Land;

        /// <summary>目前生效的等級（首次建造中為 0）</summary>
        public int Level;

        /// <summary>建築是否正在建造或升級。</summary>
        public bool UnderConstruction;
        /// <summary>本次施工完成後的目標等級。</summary>
        public int TargetLevel;
        /// <summary>本次施工已經過的秒數。</summary>
        public float BuildElapsed;
        /// <summary>本次施工所需的秒數。</summary>
        public float BuildDuration;
        /// <summary>此次施工已支付的材料（取消施工時退還）</summary>
        public List<ItemAmount> PaidCost = new List<ItemAmount>();

        /// <summary>本地倉庫（倉庫類建築為 null，改用共用主倉庫）</summary>
        public readonly LevelStorage Storage;

        /// <summary>搬運途中、預計送達的材料</summary>
        public readonly Dictionary<IngredientKind, int> Incoming = new Dictionary<IngredientKind, int>();

        /// <summary>允許搬出的材料（預設為此建築可生產的材料）</summary>
        public readonly HashSet<IngredientKind> Exportable;

        /// <summary>生產條緊急供料：配方索引 → 按下時間（後按的排前面）</summary>
        public readonly Dictionary<int, float> EmergencyStamp = new Dictionary<int, float>();

        /// <summary>建立建築執行資料，並依建築類別配置本地倉庫。</summary>
        /// <param name="def">此建築的靜態定義。</param>
        /// <param name="land">此建築所在的土地。</param>
        /// <param name="storageCap">本地倉庫每種材料的容量上限。</param>
        public BuildingUnit(BuildingDef def, LandSlot land, int storageCap)
        {
            Def = def;
            Land = land;
            if (def.role != BuildingRole.Storage) Storage = new LevelStorage(storageCap);
            Exportable = def.AllOutputs();
        }

        /// <summary>建築的種類。</summary>
        public ArchitectureKind Kind => Def.kind;
        /// <summary>建築是否已有可運作的等級。</summary>
        public bool IsOperational => Level >= 1;
        /// <summary>建築是否正在升級。</summary>
        public bool IsUpgrading => UnderConstruction && Level >= 1;
        /// <summary>建築是否屬於倉庫類別。</summary>
        public bool IsStorage => Def.role == BuildingRole.Storage;
        /// <summary>建築是否屬於生產類別。</summary>
        public bool IsProduction => Def.role == BuildingRole.Production;
        /// <summary>建築是否可開始下一級施工。</summary>
        public bool CanUpgrade => IsOperational && !UnderConstruction && Level < Def.MaxLevel;

        /// <summary>建築目前生效等級的設定，尚未完工時為空值。</summary>
        public BuildingLevelDef CurrentLevelDef => IsOperational ? Def.GetLevel(Level) : null;

        /// <summary>建築目前等級可執行的配方清單。</summary>
        public List<RecipeDef> Recipes
        {
            get
            {
                var lv = CurrentLevelDef;
                return lv != null && lv.recipes != null ? lv.recipes : EmptyRecipes;
            }
        }

        /// <summary>建築目前等級可容納的生產工人數量。</summary>
        public int WorkerSlots
        {
            get
            {
                var lv = CurrentLevelDef;
                return lv != null ? Mathf.Max(0, lv.workerSlots) : 0;
            }
        }

        /// <summary>此建築目前提供的星球士氣。</summary>
        public float MoraleProvided
        {
            get
            {
                if (Def.role != BuildingRole.Morale || !IsOperational) return 0f;
                return CurrentLevelDef.morale;
            }
        }

        /// <summary>施工進度，範圍為零至一。</summary>
        public float BuildProgress01 => BuildDuration <= 0f ? 1f : Mathf.Clamp01(BuildElapsed / BuildDuration);

        /// <summary>查詢指定材料目前預計送達此建築的數量。</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        public int IncomingOf(IngredientKind kind)
        {
            int v;
            return Incoming.TryGetValue(kind, out v) ? v : 0;
        }

        /// <summary>調整指定材料的預計送達量，最低為零。</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        /// <param name="amount">材料數量或數量調整值，依方法用途決定。</param>
        public void AddIncoming(IngredientKind kind, int amount)
        {
            Incoming[kind] = Mathf.Max(0, IncomingOf(kind) + amount);
        }
    }
}
