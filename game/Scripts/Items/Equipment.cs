using UnityEngine;
using DaotuGame.Player;

namespace DaotuGame.Items
{
    /// <summary>
    /// 装备槽位枚举
    /// </summary>
    public enum EquipmentSlot
    {
        Weapon,     // 武器
        Armor,      // 防具
        Accessory   // 饰品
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

        [Header("五行加成")]
        public FiveElementStats fiveElementBonus; // 五行属性加成

        [Header("基础属性加成")]
        public int bonusHealth;   // 生命值加成
        public int bonusAttack;   // 攻击力加成
        public int bonusDefense;  // 防御力加成

        /// <summary>
        /// 获取装备的综合属性描述字符串
        /// 用于UI显示装备属性面板
        /// </summary>
        /// <returns>综合属性描述</returns>
        public string GetTotalStats()
        {
            string stats = "";

            // 基础属性
            if (bonusHealth > 0) stats += $"生命 +{bonusHealth}\n";
            if (bonusAttack > 0) stats += $"攻击 +{bonusAttack}\n";
            if (bonusDefense > 0) stats += $"防御 +{bonusDefense}\n";

            // 五行属性
            if (fiveElementBonus.metal > 0) stats += $"金 +{fiveElementBonus.metal}\n";
            if (fiveElementBonus.wood > 0)  stats += $"木 +{fiveElementBonus.wood}\n";
            if (fiveElementBonus.water > 0) stats += $"水 +{fiveElementBonus.water}\n";
            if (fiveElementBonus.fire > 0)  stats += $"火 +{fiveElementBonus.fire}\n";
            if (fiveElementBonus.earth > 0) stats += $"土 +{fiveElementBonus.earth}\n";

            return stats.TrimEnd('\n');
        }
    }
}
