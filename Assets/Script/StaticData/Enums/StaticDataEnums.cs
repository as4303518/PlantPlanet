using System;
using Newtonsoft.Json;

namespace PlantPlanet.StaticData
{
    /// <summary>
    /// 關卡建築主功能分類（對應「關卡建築.category」）
    /// </summary>
    public enum StaticDataBuildingCategory
    {
        None = 0,
        Production,
        Effect,
        Consume,
        House
    }

    /// <summary>
    /// 關卡建築細部功能子類型（對應「關卡建築.subCategory」）
    /// </summary>
    public enum StaticDataBuildingSubCategory
    {
        None = 0,
        NormalProduction,
        PlotProduction,
        TerrainChange,
        ConsumableProduction,
        MissionConsume,
        PassiveEffect,
        MainStorage
    }

    /// <summary>
    /// 靜態資料地形枚舉（對應可建地形與地形改造目標）
    /// </summary>
    public enum StaticDataTerrainType
    {
        None = 0,
        All,
        Grass,
        Wild,
        Forest,
        RockyGround,
        Snow,
        Desert,
        Obstacle
    }

    /// <summary>
    /// 效果建築提供的被動增益類型（對應「關卡建築.effectType」）
    /// </summary>
    public enum StaticDataEffectType
    {
        None = 0,
        AddMorale,
        ReduceMoraleDecay,
        ReduceStaminaDrain
    }

    /// <summary>
    /// 關卡配方作業模式（對應「關卡配方.frequency」）
    /// </summary>
    public enum StaticDataFabricateFrequency
    {
        Single = 0,
        Once,
        Collaborative
    }

    /// <summary>
    /// 關卡物品分類（對應「關卡物品.category」）
    /// </summary>
    public enum StaticDataItemCategory
    {
        None = 0,
        BasicMaterial,
        Mineral,
        CropFruit,
        LivestockIngredient,
        Dish,
        Blueprint,
        Currency
    }

    /// <summary>
    /// 家園建築主功能分類（對應「家園建築.category」）
    /// </summary>
    public enum StaticDataHomeBuildingCategory
    {
        None = 0,
        Production,
        Effect,
        Consume,
        Decorate
    }

    /// <summary>
    /// 家園物品類型（對應「家園物品.itemType」）
    /// </summary>
    public enum StaticDataHomeItemType
    {
        None = 0,
        Material,
        Booster,
        Blueprint,
        Skin,
        OrbitDecor,
        SpaceBg,
        LandTheme,
        Decor
    }

    /// <summary>
    /// 家園物品所屬商店頁籤（對應「家園物品.shopTab」）
    /// </summary>
    public enum StaticDataShopTab
    {
        None = 0,
        General,
        Boutique
    }

    /// <summary>
    /// 家園配方運作模式（對應「家園配方.recipeMode」）
    /// </summary>
    public enum StaticDataHomeRecipeMode
    {
        None = 0,
        OfflineAuto,
        ManualCraft
    }

    /// <summary>
    /// 家園配方產出類型（對應「家園配方.outputType」）
    /// </summary>
    public enum StaticDataHomeOutputType
    {
        None = 0,
        Item,
        Coin,
        Stamina,
        StaminaMax
    }

    /// <summary>
    /// 角色與 NPC 資料類型（對應「npc.roleType」）
    /// </summary>
    public enum StaticDataNpcRoleType
    {
        None = 0,
        Companion,
        ResidentTemplate,
        Npc
    }

    /// <summary>
    /// 角色物種枚舉（對應「npc.species」）
    /// </summary>
    public enum StaticDataSpecies
    {
        None = 0,
        RiceWorm,
        Rabbit,
        StarSpirit,
        Human,
        Slime,
        Penguin
    }

    /// <summary>
    /// 角色年齡類別枚舉（對應「npc.ageGroup」）
    /// </summary>
    public enum StaticDataAgeGroup
    {
        None = 0,
        Child,
        Adult,
        Elder
    }

    /// <summary>
    /// 角色性別枚舉（對應「npc.gender」）
    /// </summary>
    public enum StaticDataGender
    {
        None = 0,
        Male,
        Female
    }

    /// <summary>
    /// 角色適用星球範圍（對應「npc.planetScope」）
    /// </summary>
    public enum StaticDataPlanetScope
    {
        None = 0,
        Home,
        Station,
        Story
    }

    /// <summary>
    /// 劇情段落演出類型（對應「對話.presentationType」）
    /// </summary>
    public enum StaticDataPresentationType
    {
        None = 0,
        Dialogue,
        Comic
    }

    /// <summary>
    /// 劇情段落觸發時機（對應「對話.triggerType」）
    /// </summary>
    public enum StaticDataTriggerType
    {
        None = 0,
        Intro,
        EnterPlanet,
        StageClear,
        NpcTalk,
        QuestProgress
    }

    /// <summary>
    /// 關卡任務顯示模式（對應「關卡設計.taskDisplayStyle」）
    /// </summary>
    public enum StaticDataTaskDisplayStyle
    {
        None = 0,
        AllAtOnce,
        Serial,
        Random
    }

    /// <summary>
    /// 關卡通關條件模式（對應「關卡設計.winConditionMode」）
    /// </summary>
    public enum StaticDataWinConditionMode
    {
        None = 0,
        All,
        Any
    }

    /// <summary>
    /// 靜態資料物品 ID 與數量配對結構（由平行陣列 *ItemIds 與 *Counts 組合而成）
    /// </summary>
    [Serializable]
    public readonly struct StaticDataItemCountPair
    {
        public readonly string itemId;
        public readonly int count;

        public StaticDataItemCountPair(string itemId, int count)
        {
            this.itemId = itemId;
            this.count = count;
        }
    }

    /// <summary>
    /// 靜態資料副產品項目與抽率(%)結構（由 byproductItemIds 與 byproductRates 組合而成）
    /// </summary>
    [Serializable]
    public readonly struct StaticDataByproductEntry
    {
        public readonly string itemId;
        public readonly float rate;

        public StaticDataByproductEntry(string itemId, float rate)
        {
            this.itemId = itemId;
            this.rate = rate;
        }
    }

    /// <summary>
    /// 寬容字串枚舉 JSON 轉換器：解析 JSON 字串為 C# 枚舉，遇到空字串或未知值安全回傳預設值（None），避免反序列化中斷。
    /// </summary>
    public sealed class StaticDataSafeStringEnumConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            var t = Nullable.GetUnderlyingType(objectType) ?? objectType;
            return t.IsEnum;
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var enumType = Nullable.GetUnderlyingType(objectType) ?? objectType;
            bool isNullable = Nullable.GetUnderlyingType(objectType) != null;

            if (reader.TokenType == JsonToken.Null)
                return isNullable ? null : Activator.CreateInstance(enumType);

            if (reader.TokenType == JsonToken.String)
            {
                var raw = reader.Value as string;
                if (string.IsNullOrWhiteSpace(raw))
                    return isNullable ? null : Activator.CreateInstance(enumType);

                if (Enum.TryParse(enumType, raw.Trim(), ignoreCase: true, out var parsed))
                    return parsed;

                UnityEngine.Debug.LogWarning($"[StaticData] 無法解析枚舉 {enumType.Name} 的值 \"{raw}\"，改用預設值。");
                return isNullable ? null : Activator.CreateInstance(enumType);
            }

            if (reader.TokenType == JsonToken.Integer)
            {
                return Enum.ToObject(enumType, Convert.ToInt32(reader.Value));
            }

            return isNullable ? null : Activator.CreateInstance(enumType);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }
            writer.WriteValue(value.ToString());
        }
    }
}
