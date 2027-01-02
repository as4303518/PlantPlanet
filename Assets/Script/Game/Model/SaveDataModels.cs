using System;
using System.Collections.Generic;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 可輸出純資料存檔快照的 Model 介面（與執行期計時器、Move、事件完全分離）
    /// </summary>
    public interface ISaveableModel<TSaveData>
    {
        TSaveData ToSaveData();
    }

    /// <summary>
    /// 遊戲總存檔根結構（純資料 DTO，全面採用字串 ID，可直接交給 JSON 序列化）
    /// </summary>
    [Serializable]
    public class GameSaveData
    {
        public int saveVersion = 2;
        public long savedAtUnixSeconds;
        public GameMode curMode = GameMode.Task;
        public List<PlanetSaveData> planets = new List<PlanetSaveData>();
        public List<WorkerSaveData> workers = new List<WorkerSaveData>();
        public List<IngredientCountSaveData> taskInventory = new List<IngredientCountSaveData>();
        public List<IngredientCountSaveData> homeLandInventory = new List<IngredientCountSaveData>();
        public List<string> unlockedArchitectures = new List<string>();
    }

    [Serializable]
    public struct IngredientCountSaveData
    {
        public string kind;
        public int count;

        public IngredientCountSaveData(string itemId, int count)
        {
            this.kind = itemId ?? string.Empty;
            this.count = count;
        }
    }

    [Serializable]
    public class PlanetSaveData
    {
        public uint num;
        public Planet.PlanetSize size;
        public List<PieceLandSaveData> lands = new List<PieceLandSaveData>();
    }

    [Serializable]
    public class PieceLandSaveData
    {
        public TerrainKind landType;
        public float angleToZ;
        public float radian;
        public string archKind;
        public ArchitectureSaveData archSaveData;
    }

    [Serializable]
    public class ArchitectureSaveData
    {
        public string kind;
        public byte level;
        public List<IngredientCountSaveData> storedIngredients = new List<IngredientCountSaveData>();
        public List<FarmCellSaveData> farmCells = new List<FarmCellSaveData>();
    }

    [Serializable]
    public class FarmCellSaveData
    {
        public string mainProductKind;
        public bool isProductionByProduct;
        public float productRemainValue;
        public float byProductRemainValue;
    }

    [Serializable]
    public class WorkerSaveData
    {
        public uint curPlanetNum;
        public float zPos;
        public WorkerState curState;
        public bool isVisible;
    }
}
