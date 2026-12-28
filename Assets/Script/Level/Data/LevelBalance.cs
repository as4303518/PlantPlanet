using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡共用平衡數值（工人、體力、士氣、倉庫）
    /// 數值皆為暫定，可直接在 Inspector 修改
    /// </summary>
    [CreateAssetMenu(menuName = "PlantPlanet/Level/Level Balance", fileName = "LevelBalance")]
    public class LevelBalance : ScriptableObject
    {
        /// <summary>工人的基礎移動速度，單位為度每秒。</summary>
        [Header("工人")]
        [Tooltip("移動速度（角度／秒）")]
        public float workerMoveSpeed = 36f;
        /// <summary>搬運工每趟可攜帶的材料數量上限。</summary>
        [Tooltip("搬運工每趟最多搬運數量")]
        public int carryCapacity = 5;
        /// <summary>取貨或放貨所需的秒數。</summary>
        [Tooltip("搬運工取放貨所需時間（秒）")]
        public float pickupDuration = 0.4f;
        /// <summary>每位工人的投入材料目標儲備輪數。</summary>
        [Tooltip("生產建築希望保留的投入材料循環數（每位工人）")]
        public int inputBufferCycles = 2;

        /// <summary>工人的體力上限。</summary>
        [Header("體力")]
        public float maxStamina = 100f;
        /// <summary>工作或搬運時每秒消耗的體力。</summary>
        [Tooltip("工作或搬運時每秒消耗的體力（各工作類別相同）")]
        public float staminaDrainPerSecond = 0.4f;
        /// <summary>體力耗盡時的最低工作效率倍率。</summary>
        [Tooltip("體力耗盡時的最低效率")]
        [Range(0.05f, 1f)] public float minEfficiency = 0.5f;
        /// <summary>達到完整工作效率所需的體力門檻。</summary>
        [Tooltip("體力高於此值時效率為 100%")]
        public float fullEfficiencyStamina = 50f;
        /// <summary>吃完一份食物所需的秒數。</summary>
        [Tooltip("進食一次所需時間（秒）")]
        public float eatDuration = 1.5f;
        /// <summary>工人進食的預設最低體力門檻。</summary>
        [Tooltip("預設的最低體力要求（低於或等於此值會去倉庫進食）")]
        public float defaultMinStamina = 30f;
        /// <summary>工人開始進食後的預設吃飽目標體力。</summary>
        [Tooltip("預設的吃飽目標體力（開始進食後吃到此值以上才繼續工作）")]
        public float defaultEatUntil = 75f;

        /// <summary>每點士氣提供的效率加成倍率。</summary>
        [Header("士氣（星球共享，只影響關卡星球）")]
        [Tooltip("每 1 點士氣增加的搬運速度與生產效率（0.01 = 1%）")]
        public float moraleBonusPerPoint = 0.01f;
        /// <summary>個人士氣每分鐘消退的點數。</summary>
        [Tooltip("個人料理士氣每分鐘消退量（例：20 點 5 分鐘後剩 5 點 → 3/分鐘）")]
        public float personalMoraleDecayPerMinute = 3f;
        /// <summary>個人料理士氣的上限。</summary>
        [Tooltip("個人料理士氣上限")]
        public float personalMoraleCap = 50f;

        /// <summary>每個倉庫對單一材料種類的容量上限。</summary>
        [Header("倉庫")]
        [Tooltip("本地倉庫與共用倉庫每種材料的容量上限")]
        public int storageCapPerItem = 9999;
    }
}
