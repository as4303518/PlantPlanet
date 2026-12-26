using PlantPlanet.Game;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 工人職務
    /// </summary>
    public enum WorkerRole
    {
        /// <summary>閒置，可被指派</summary>
        Idle,
        /// <summary>在生產建築執行指定配方</summary>
        Producer,
        /// <summary>在主倉庫登記的搬運工</summary>
        Hauler,
    }

    /// <summary>
    /// 工人當下的行動
    /// </summary>
    public enum WorkerActivity
    {
        /// <summary>閒置，等待後續行動。</summary>
        Idle,
        /// <summary>前往工作建築</summary>
        GoingToWork,
        /// <summary>在建築等待材料（由搬運工送入）</summary>
        WaitingInputs,
        /// <summary>建築本地倉庫已滿，暫停生產</summary>
        OutputFull,
        /// <summary>生產中</summary>
        Producing,
        /// <summary>搬運工等待工作</summary>
        HaulWaiting,
        /// <summary>前往取料</summary>
        HaulToPickup,
        /// <summary>取料中</summary>
        HaulPickingUp,
        /// <summary>前往放料</summary>
        HaulToDrop,
        /// <summary>放料中</summary>
        HaulDropping,
        /// <summary>前往倉庫進食</summary>
        GoingToEat,
        /// <summary>進食中</summary>
        Eating,
        /// <summary>回到倉庫待命</summary>
        Returning,
    }

    /// <summary>
    /// 搬運工作
    /// </summary>
    public class HaulJob
    {
        /// <summary>搬運工作處理的材料種類。</summary>
        public IngredientKind Item;
        /// <summary>搬運工作預計處理的材料數量。</summary>
        public int Amount;
        /// <summary>來源建築（null 代表共用主倉庫）</summary>
        public BuildingUnit Source;
        /// <summary>實際取貨地點（主倉庫時為最近的倉庫建築）</summary>
        public BuildingUnit PickupAt;
        /// <summary>目的建築（null 代表存入共用主倉庫）</summary>
        public BuildingUnit Dest;
        /// <summary>實際放貨地點</summary>
        public BuildingUnit DropAt;
        /// <summary>供料工作對應的配方（緊急供料用）</summary>
        public int RecipeIndex = -1;
        /// <summary>搬運工是否已經取走材料。</summary>
        public bool PickedUp;
    }

    /// <summary>
    /// 工人執行狀態
    /// </summary>
    public class WorkerUnit
    {
        /// <summary>工人在關卡中的識別碼。</summary>
        public int Id;
        /// <summary>在星球上的角度位置</summary>
        public float Angle;
        /// <summary>工人目前要移往的角度，單位為度。</summary>
        public float TargetAngle;
        /// <summary>工人目前的體力。</summary>
        public float Stamina;
        /// <summary>料理提供的個人士氣，隨時間消退</summary>
        public float PersonalMorale;

        /// <summary>工人目前被指派的職務。</summary>
        public WorkerRole Role = WorkerRole.Idle;
        /// <summary>工人當下的行動狀態。</summary>
        public WorkerActivity Activity = WorkerActivity.Idle;

        // 生產
        /// <summary>工人被指派的生產建築。</summary>
        public BuildingUnit JobBuilding;
        /// <summary>工人執行的配方索引，負值代表未指派。</summary>
        public int JobRecipe = -1;
        /// <summary>目前這輪生產使用的配方（投入已扣除）</summary>
        public RecipeDef CurrentRecipe;
        /// <summary>目前生產輪次已累積的工作進度。</summary>
        public float WorkProgress;

        // 搬運
        /// <summary>搬運工目前執行的工作。</summary>
        public HaulJob Job;
        /// <summary>工人目前攜帶的材料種類。</summary>
        public IngredientKind CarryItem;
        /// <summary>工人目前攜帶的材料數量。</summary>
        public int CarryAmount;
        /// <summary>下次嘗試規劃搬運工作的剩餘秒數。</summary>
        public float PlanCooldown;

        // 進食與計時
        /// <summary>目前取貨、放貨或進食的剩餘秒數。</summary>
        public float Timer;
        /// <summary>工人前往進食的倉庫建築。</summary>
        public BuildingUnit EatAt;
        /// <summary>工人是否已在本次到訪倉庫時進食。</summary>
        public bool EatenThisVisit;

        /// <summary>工人是否攜帶有效種類且數量大於零的材料。</summary>
        public bool IsCarrying => CarryAmount > 0 && CarryItem != IngredientKind.None;
        /// <summary>工人目前是否正在生產或執行搬運。</summary>
        public bool IsWorkingActivity =>
            Activity == WorkerActivity.Producing ||
            Activity == WorkerActivity.HaulToPickup ||
            Activity == WorkerActivity.HaulPickingUp ||
            Activity == WorkerActivity.HaulToDrop ||
            Activity == WorkerActivity.HaulDropping;
    }
}
