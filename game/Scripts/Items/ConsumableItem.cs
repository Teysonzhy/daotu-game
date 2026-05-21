using UnityEngine;

namespace DaotuGame.Items
{
    /// <summary>
    /// 消耗品类型枚举
    /// </summary>
    public enum ConsumableType
    {
        HealthPotion,    // 生命药水
        ManaPotion,      // 法力药水（如果未来有法力系统）
        BuffFood,        // 增益食物
        Scroll,          // 卷轴
        Other            // 其他
    }

    /// <summary>
    /// 消耗品数据 - 继承物品数据基类，添加消耗品特有属性
    /// 使用后提供一次性效果（治疗、增益等）
    /// </summary>
    [CreateAssetMenu(fileName = "NewConsumable", menuName = "Daotu/Items/Consumable")]
    public class ConsumableItem : ItemData
    {
        [Header("消耗品信息")]
        public ConsumableType consumableType; // 消耗品类型

        [Header("使用效果")]
        public int healAmount = 0;            // 治疗量（生命药水）
        public int buffDuration = 0;          // 增益持续时间（秒）
        public float buffMultiplier = 1.0f;   // 增益倍率

        [Header("使用限制")]
        public int minLevel = 1;              // 最低使用等级
        public float cooldown = 1.0f;         // 使用冷却时间（秒）

        [Header("消耗")]
        public bool consumeOnUse = true;      // 使用后是否消耗

        /// <summary>
        /// 使用消耗品
        /// </summary>
        /// <param name="user">使用者</param>
        /// <returns>是否使用成功</returns>
        public bool Use(DaotuGame.Player.PlayerStats user)
        {
            if (user == null)
            {
                Debug.LogWarning("ConsumableItem.Use: 使用者为空");
                return false;
            }

            // 检查等级限制
            if (user.level < minLevel)
            {
                Debug.LogWarning($"ConsumableItem.Use: 等级不足（需要{minLevel}级）");
                return false;
            }

            bool success = false;

            // 根据类型应用效果
            switch (consumableType)
            {
                case ConsumableType.HealthPotion:
                    if (healAmount > 0)
                    {
                        user.Heal(healAmount);
                        success = true;
                        Debug.Log($"使用 {itemName}，恢复 {healAmount} 点生命");
                    }
                    break;

                case ConsumableType.BuffFood:
                    // TODO: 实现增益系统
                    Debug.Log($"使用 {itemName}，获得增益效果（持续{buffDuration}秒）");
                    success = true;
                    break;

                case ConsumableType.Scroll:
                    // TODO: 实现卷轴效果
                    Debug.Log($"使用 {itemName}，卷轴效果");
                    success = true;
                    break;

                default:
                    Debug.Log($"使用 {itemName}");
                    success = true;
                    break;
            }

            return success;
        }

        /// <summary>
        /// 获取消耗品的效果描述
        /// </summary>
        /// <returns>效果描述字符串</returns>
        public string GetEffectDescription()
        {
            string desc = "";

            if (healAmount > 0)
            {
                desc += $"恢复 {healAmount} 点生命\n";
            }

            if (buffDuration > 0)
            {
                desc += $"增益效果持续 {buffDuration} 秒\n";
            }

            if (minLevel > 1)
            {
                desc += $"需要等级：{minLevel}\n";
            }

            if (cooldown > 0)
            {
                desc += $"冷却时间：{cooldown} 秒\n";
            }

            return desc.TrimEnd('\n');
        }
    }
}
