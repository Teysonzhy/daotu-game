using UnityEngine;
using DaotuGame.Player;

namespace DaotuGame.Items
{
    /// <summary>
    /// 武器类型枚举
    /// </summary>
    public enum WeaponType
    {
        Fist,        // 拳套
        ShortSword,  // 短剑
        LongSword,   // 长剑
        BattleAxe,   // 战斧
        Spear,       // 长矛
        Bow,         // 弓
        Staff,       // 法杖
        Shield       // 盾牌
    }

    /// <summary>
    /// 装备数据 - 继承物品数据基类，添加装备特有属性
    /// 装备可提供五行属性加成和基础战斗属性加成
    /// </summary>
    [CreateAssetMenu(fileName = "NewEquipment", menuName = "Daotu/Items/Equipment")]
    public class Equipment : ItemData
    {
        [Header("装备信息")]
        public EquipmentSlot equipmentSlot; // 装备槽位

        [Header("武器信息（仅 Weapon/OffHand 槽位）")]
        public WeaponType? weaponType;      // 武器类型（null 表示非武器）
        public float attackSpeed = 1.0f;    // 攻击速度倍率
        public float attackRange = 1.5f;    // 攻击范围

        [Header("等级与强化")]
        public int levelRequirement = 1;    // 等级需求
        public int enhanceLevel = 0;        // 当前强化等级（0~10）
        public int maxEnhanceLevel = 10;    // 最大强化等级

        [Header("强化材料")]
        public string enhanceMaterialId;    // 强化所需材料 ID
        public int enhanceMaterialCount = 1; // 每级强化所需材料数量

        [Header("五行加成")]
        public FiveElementStats fiveElementBonus; // 五行属性加成

        [Header("基础属性加成")]
        public int bonusHealth;   // 生命值加成
        public int bonusAttack;   // 攻击力加成
        public int bonusDefense;  // 防御力加成

        /// <summary>
        /// 获取强化后的属性倍率
        /// +1~+3: +5%/级，+4~+6: +8%/级，+7~+9: +10%/级，+10: +15%
        /// </summary>
        public float GetEnhanceMultiplier()
        {
            if (enhanceLevel <= 3) return 1f + enhanceLevel * 0.05f;
            if (enhanceLevel <= 6) return 1.15f + (enhanceLevel - 3) * 0.08f;
            if (enhanceLevel <= 9) return 1.39f + (enhanceLevel - 6) * 0.10f;
            return 1.69f + 0.15f; // +10
        }

        /// <summary>
        /// 获取品质属性倍率
        /// </summary>
        public float GetRarityMultiplier()
        {
            return rarity switch
            {
                Rarity.Common    => 1.0f,
                Rarity.Uncommon  => 1.2f,
                Rarity.Rare      => 1.5f,
                Rarity.Epic      => 2.0f,
                Rarity.Legendary => 3.0f,
                _ => 1.0f
            };
        }

        /// <summary>
        /// 获取装备的综合属性描述字符串（含强化信息）
        /// 用于 UI 显示装备属性面板
        /// </summary>
        /// <returns>综合属性描述</returns>
        public string GetTotalStats()
        {
            float enhanceMul = GetEnhanceMultiplier();
            float rarityMul = GetRarityMultiplier();
            float totalMul = enhanceMul * rarityMul;

            string stats = "";

            // 强化和等级信息
            if (enhanceLevel > 0) stats += $"强化 +{enhanceLevel}\n";
            if (levelRequirement > 1) stats += $"需求等级：{levelRequirement}\n";

            // 基础属性（应用强化和品质倍率）
            int effectiveHealth = Mathf.RoundToInt(bonusHealth * totalMul);
            int effectiveAttack = Mathf.RoundToInt(bonusAttack * totalMul);
            int effectiveDefense = Mathf.RoundToInt(bonusDefense * totalMul);

            if (effectiveHealth > 0) stats += $"生命 +{effectiveHealth}\n";
            if (effectiveAttack > 0) stats += $"攻击 +{effectiveAttack}\n";
            if (effectiveDefense > 0) stats += $"防御 +{effectiveDefense}\n";

            // 五行属性（应用强化和品质倍率）
            if (fiveElementBonus.metal > 0) stats += $"金 +{Mathf.RoundToInt(fiveElementBonus.metal * totalMul)}\n";
            if (fiveElementBonus.wood > 0)  stats += $"木 +{Mathf.RoundToInt(fiveElementBonus.wood * totalMul)}\n";
            if (fiveElementBonus.water > 0) stats += $"水 +{Mathf.RoundToInt(fiveElementBonus.water * totalMul)}\n";
            if (fiveElementBonus.fire > 0)  stats += $"火 +{Mathf.RoundToInt(fiveElementBonus.fire * totalMul)}\n";
            if (fiveElementBonus.earth > 0) stats += $"土 +{Mathf.RoundToInt(fiveElementBonus.earth * totalMul)}\n";

            // 武器信息
            if (weaponType.HasValue)
            {
                stats += $"\n武器类型：{weaponType.Value}\n";
                stats += $"攻速：{attackSpeed:F1}x, 范围：{attackRange:F1}\n";
            }

            return stats.TrimEnd('\n');
        }
    }
}
