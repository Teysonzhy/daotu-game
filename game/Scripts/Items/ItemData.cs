using UnityEngine;

namespace DaotuGame.Items
{
    /// <summary>
    /// 物品类型枚举
    /// </summary>
    public enum ItemType
    {
        Consumable, // 消耗品
        Equipment,  // 装备
        Material    // 材料
    }

    /// <summary>
    /// 物品稀有度枚举
    /// </summary>
    public enum Rarity
    {
        Common,    // 普通 - 白色
        Uncommon,  // 优秀 - 绿色
        Rare,      // 稀有 - 蓝色
        Epic,      // 史诗 - 紫色
        Legendary  // 传说 - 橙色
    }

    /// <summary>
    /// 物品数据基类 - 所有物品的数据定义
    /// 使用ScriptableObject实现数据与逻辑分离，方便策划配置
    /// </summary>
    [CreateAssetMenu(fileName = "NewItemData", menuName = "Daotu/Items/ItemData")]
    public class ItemData : ScriptableObject
    {
        [Header("基本信息")]
        public string itemId;         // 物品唯一标识
        public string itemName;       // 物品名称
        [TextArea]
        public string description;    // 物品描述

        [Header("显示")]
        public Sprite icon;           // 物品图标

        [Header("分类")]
        public ItemType itemType;     // 物品类型
        public Rarity rarity;         // 物品稀有度

        [Header("堆叠")]
        public bool stackable = true; // 是否可堆叠
        public int maxStack = 99;     // 最大堆叠数量

        /// <summary>
        /// 获取稀有度对应的颜色
        /// 普通(白) -> 优秀(绿) -> 稀有(蓝) -> 史诗(紫) -> 传说(橙)
        /// </summary>
        /// <returns>对应稀有度的颜色</returns>
        public Color GetRarityColor()
        {
            return rarity switch
            {
                Rarity.Common    => Color.white,
                Rarity.Uncommon  => new Color(0.2f, 0.8f, 0.2f),  // 绿色
                Rarity.Rare      => new Color(0.2f, 0.4f, 1.0f),  // 蓝色
                Rarity.Epic      => new Color(0.6f, 0.2f, 0.9f),  // 紫色
                Rarity.Legendary => new Color(1.0f, 0.5f, 0.0f),  // 橙色
                _ => Color.white
            };
        }
    }
}
