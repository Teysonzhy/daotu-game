using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using DaotuGame.Items;

namespace DaotuGame.Player
{
    /// <summary>
    /// 玩家背包系统 - 管理物品和装备
    /// </summary>
    public class PlayerInventory : MonoBehaviour
    {
        [Header("背包配置")]
        public int maxItemCount = 20;        // 最大物品堆叠数量
        public int bagSlots = 20;            // 背包格子数

        [Header("装备槽位")]
        public EquipmentSlot[] equipmentSlots = { 
            EquipmentSlot.Weapon, 
            EquipmentSlot.Armor, 
            EquipmentSlot.Accessory 
        };

        // 背包物品列表
        public List<InventorySlot> items = new List<InventorySlot>();

        // 已装备的装备
        public Dictionary<EquipmentSlot, Equipment> equippedItems = new Dictionary<EquipmentSlot, Equipment>();

        // 事件
        public UnityEvent<InventorySlot> OnItemAdded;
        public UnityEvent<InventorySlot, int> OnItemRemoved;
        public UnityEvent<EquipmentSlot, Equipment> OnEquipmentChanged; // 装备变化事件（槽位，新装备）

        protected void Awake()
        {
            // 初始化背包
            for (int i = 0; i < bagSlots; i++)
            {
                items.Add(new InventorySlot());
            }

            // 初始化装备槽位
            foreach (var slot in equipmentSlots)
            {
                equippedItems[slot] = null;
            }
        }

        /// <summary>
        /// 添加物品到背包
        /// </summary>
        public bool AddItem(ItemData item, int count = 1)
        {
            if (item == null)
            {
                Debug.LogWarning("无法添加空物品。");
                return false;
            }

            // 如果是装备，尝试堆叠到已有装备
            if (item is Equipment equipment)
            {
                return AddEquipment(equipment);
            }

            // 普通物品：尝试堆叠
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].itemData != null && items[i].itemData.itemId == item.itemId)
                {
                    if (items[i].count < maxItemCount)
                    {
                        int canAdd = Mathf.Min(count, maxItemCount - items[i].count);
                        items[i].count += canAdd;
                        count -= canAdd;
                        OnItemAdded?.Invoke(items[i]);

                        if (count <= 0)
                        {
                            Debug.Log($"添加物品：{item.itemName} x{canAdd}");
                            return true;
                        }
                    }
                }
            }

            // 无法堆叠，找空格子
            while (count > 0)
            {
                int addCount = Mathf.Min(count, maxItemCount);
                bool added = false;

                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].itemData == null)
                    {
                        items[i].itemData = item;
                        items[i].count = addCount;
                        OnItemAdded?.Invoke(items[i]);
                        added = true;
                        break;
                    }
                }

                if (!added)
                {
                    Debug.LogWarning("背包已满，无法添加更多物品。");
                    return false;
                }

                count -= addCount;
            }

            Debug.Log($"添加物品：{item.itemName} x{addCount}");
            return true;
        }

        /// <summary>
        /// 添加装备到背包
        /// </summary>
        private bool AddEquipment(Equipment equipment)
        {
            // 装备不堆叠，每个装备占一个格子
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].itemData == null)
                {
                    items[i].itemData = equipment;
                    items[i].count = 1;
                    OnItemAdded?.Invoke(items[i]);
                    Debug.Log($"添加装备：{equipment.itemName}");
                    return true;
                }
            }

            Debug.LogWarning("背包已满，无法添加装备。");
            return false;
        }

        /// <summary>
        /// 从背包移除物品
        /// </summary>
        public bool RemoveItem(string itemId, int count = 1)
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].itemData != null && items[i].itemData.itemId == itemId)
                {
                    int removeCount = Mathf.Min(count, items[i].count);
                    items[i].count -= removeCount;
                    OnItemRemoved?.Invoke(items[i], removeCount);

                    if (items[i].count <= 0)
                    {
                        items[i] = new InventorySlot();
                    }

                    Debug.Log($"移除物品：{itemId} x{removeCount}");
                    return true;
                }
            }

            Debug.LogWarning($"背包中没有足够的物品：{itemId}");
            return false;
        }

        /// <summary>
        /// 检查背包是否有指定物品
        /// </summary>
        public bool HasItem(string itemId, int count = 1)
        {
            int totalCount = 0;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].itemData != null && items[i].itemData.itemId == itemId)
                {
                    totalCount += items[i].count;
                }
            }
            return totalCount >= count;
        }

        /// <summary>
        /// 获取物品数量
        /// </summary>
        public int GetItemCount(string itemId)
        {
            int totalCount = 0;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].itemData != null && items[i].itemData.itemId == itemId)
                {
                    totalCount += items[i].count;
                }
            }
            return totalCount;
        }

        /// <summary>
        /// 穿戴装备
        /// </summary>
        public bool EquipItem(Equipment equipment)
        {
            if (equipment == null) return false;

            EquipmentSlot slot = equipment.equipmentSlot;

            // 检查是否已装备同槽位装备，如果有则先卸下
            if (equippedItems.ContainsKey(slot) && equippedItems[slot] != null)
            {
                UnequipItem(slot);
            }

            // 穿戴新装备
            equippedItems[slot] = equipment;
            Debug.Log($"穿戴装备：{equipment.itemName} 到 {slot} 槽位");

            // 触发装备变化事件（传入新装备）
            OnEquipmentChanged?.Invoke(slot, equipment);

            // 从背包移除该装备
            RemoveItem(equipment.itemId, 1);

            return true;
        }

        /// <summary>
        /// 卸下装备
        /// </summary>
        public bool UnequipItem(EquipmentSlot slot)
        {
            if (!equippedItems.ContainsKey(slot) || equippedItems[slot] == null)
            {
                return false;
            }

            Equipment equipment = equippedItems[slot];

            // 将装备放回背包
            AddItem(equipment, 1);

            // 清空槽位
            equippedItems[slot] = null;
            Debug.Log($"卸下装备：{slot} 槽位");

            // 触发装备变化事件（传入 null 表示卸下）
            OnEquipmentChanged?.Invoke(slot, null);

            return true;
        }

        /// <summary>
        /// 获取指定槽位的装备
        /// </summary>
        public Equipment GetEquippedItem(EquipmentSlot slot)
        {
            if (equippedItems.ContainsKey(slot))
            {
                return equippedItems[slot];
            }
            return null;
        }

        /// <summary>
        /// 获取所有装备的属性加成总和
        /// </summary>
        public EquipmentStats GetTotalEquipmentBonus()
        {
            EquipmentStats total = new EquipmentStats();

            foreach (var slot in equippedItems)
            {
                if (slot.Value != null)
                {
                    Equipment equip = slot.Value;
                    total.bonusHealth += equip.bonusHealth;
                    total.bonusAttack += equip.bonusAttack;
                    total.bonusDefense += equip.bonusDefense;
                    total.metalBonus += equip.fiveElementBonus.metal;
                    total.woodBonus += equip.fiveElementBonus.wood;
                    total.waterBonus += equip.fiveElementBonus.water;
                    total.fireBonus += equip.fiveElementBonus.fire;
                    total.earthBonus += equip.fiveElementBonus.earth;
                }
            }

            return total;
        }

        /// <summary>
        /// 清理背包中的空槽位
        /// </summary>
        public void CleanupEmptySlots()
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].itemData == null || items[i].count <= 0)
                {
                    items[i] = new InventorySlot();
                }
            }
        }
    }

    /// <summary>
    /// 背包格子数据结构
    /// </summary>
    [System.Serializable]
    public class InventorySlot
    {
        public ItemData itemData;
        public int count;
    }

    /// <summary>
    /// 装备属性加成数据结构
    /// </summary>
    [System.Serializable]
    public class EquipmentStats
    {
        public int bonusHealth;
        public int bonusAttack;
        public int bonusDefense;
        public int metalBonus;
        public int woodBonus;
        public int waterBonus;
        public int fireBonus;
        public int earthBonus;
    }
}
