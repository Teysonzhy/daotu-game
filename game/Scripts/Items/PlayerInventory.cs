using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using DaotuGame.Player;

namespace DaotuGame.Items
{
    /// <summary>
    /// 背包槽位 - 存储物品数据及其数量
    /// </summary>
    [System.Serializable]
    public class InventorySlot
    {
        public ItemData itemData;  // 物品数据引用
        public int count;          // 物品数量

        /// <summary>
        /// 判断槽位是否为空
        /// </summary>
        public bool IsEmpty => itemData == null;
    }

    /// <summary>
    /// 背包存档数据项 - 用于保存和加载
    /// </summary>
    [System.Serializable]
    public class InventorySaveItem
    {
        public string itemId;
        public int count;
        public bool isEquipped;
    }

    /// <summary>
    /// 玩家背包 - 管理玩家的物品存储和装备穿戴
    /// 挂在Player对象上，负责物品的添加、删除、查询和装备管理
    /// </summary>
    public class PlayerInventory : MonoBehaviour
    {
        [Header("背包设置")]
        public int maxSlots = 30;  // 最大槽位数

        [Header("背包数据")]
        public List<InventorySlot> slots = new List<InventorySlot>(); // 背包槽位列表

        [Header("装备数据")]
        [SerializeField]
        private Dictionary<EquipmentSlot, Equipment> equippedItems = new Dictionary<EquipmentSlot, Equipment>(); // 已装备的物品

        // 事件
        public UnityEvent OnInventoryChanged;      // 背包内容变化时触发
        public UnityEvent OnEquipmentChanged;       // 装备变化时触发

        protected void Awake()
        {
            InitializeSlots();
        }

        /// <summary>
        /// 初始化所有槽位为空
        /// </summary>
        private void InitializeSlots()
        {
            slots.Clear();
            for (int i = 0; i < maxSlots; i++)
            {
                slots.Add(new InventorySlot());
            }
        }

        /// <summary>
        /// 添加物品到背包
        /// </summary>
        /// <param name="item">要添加的物品数据</param>
        /// <param name="count">添加数量</param>
        /// <returns>是否添加成功</returns>
        public bool AddItem(ItemData item, int count = 1)
        {
            if (item == null || count <= 0) return false;

            int originalCount = count; // 记录原始数量，用于判断是否部分添加成功

            // 如果物品可堆叠，先尝试叠加到已有槽位
            if (item.stackable)
            {
                for (int i = 0; i < slots.Count; i++)
                {
                    if (!slots[i].IsEmpty && slots[i].itemData.itemId == item.itemId)
                    {
                        int spaceLeft = item.maxStack - slots[i].count;
                        int addAmount = Mathf.Min(count, spaceLeft);
                        slots[i].count += addAmount;
                        count -= addAmount;

                        if (count <= 0)
                        {
                            OnInventoryChanged?.Invoke();
                            return true;
                        }
                    }
                }
            }

            // 剩余数量放入空槽位
            while (count > 0)
            {
                int emptyIndex = FindEmptySlot();
                if (emptyIndex == -1)
                {
                    // 背包已满，如果有部分添加成功则返回true
                    OnInventoryChanged?.Invoke();
                    return count < originalCount;
                }

                int addAmount = item.stackable ? Mathf.Min(count, item.maxStack) : 1;
                slots[emptyIndex] = new InventorySlot { itemData = item, count = addAmount };
                count -= addAmount;
            }

            OnInventoryChanged?.Invoke();
            return true;
        }

        /// <summary>
        /// 从背包中移除物品
        /// </summary>
        /// <param name="item">要移除的物品数据</param>
        /// <param name="count">移除数量</param>
        /// <returns>是否移除成功</returns>
        public bool RemoveItem(ItemData item, int count = 1)
        {
            if (item == null || count <= 0) return false;

            int remaining = count;

            for (int i = 0; i < slots.Count; i++)
            {
                if (!slots[i].IsEmpty && slots[i].itemData.itemId == item.itemId)
                {
                    int removeAmount = Mathf.Min(remaining, slots[i].count);
                    slots[i].count -= removeAmount;
                    remaining -= removeAmount;

                    // 如果槽位数量归零，清空槽位
                    if (slots[i].count <= 0)
                    {
                        slots[i] = new InventorySlot();
                    }

                    if (remaining <= 0)
                    {
                        OnInventoryChanged?.Invoke();
                        return true;
                    }
                }
            }

            // 数量不足
            if (remaining > 0)
            {
                OnInventoryChanged?.Invoke();
                return false;
            }

            OnInventoryChanged?.Invoke();
            return true;
        }

        /// <summary>
        /// 获取指定物品的总数量
        /// </summary>
        /// <param name="item">要查询的物品数据</param>
        /// <returns>物品总数量</returns>
        public int GetItemCount(ItemData item)
        {
            if (item == null) return 0;

            int totalCount = 0;
            for (int i = 0; i < slots.Count; i++)
            {
                if (!slots[i].IsEmpty && slots[i].itemData.itemId == item.itemId)
                {
                    totalCount += slots[i].count;
                }
            }
            return totalCount;
        }

        /// <summary>
        /// 检查背包中是否拥有指定物品
        /// </summary>
        /// <param name="item">要查询的物品数据</param>
        /// <param name="minCount">最低数量要求</param>
        /// <returns>是否拥有足够数量的物品</returns>
        public bool HasItem(ItemData item, int minCount = 1)
        {
            return GetItemCount(item) >= minCount;
        }

        /// <summary>
        /// 通过物品ID检查背包中是否拥有指定物品
        /// </summary>
        /// <param name="itemId">物品ID</param>
        /// <param name="minCount">最低数量要求</param>
        /// <returns>是否拥有足够数量的物品</returns>
        public bool HasItem(string itemId, int minCount = 1)
        {
            int totalCount = 0;
            for (int i = 0; i < slots.Count; i++)
            {
                if (!slots[i].IsEmpty && slots[i].itemData.itemId == itemId)
                {
                    totalCount += slots[i].count;
                }
            }
            return totalCount >= minCount;
        }

        /// <summary>
        /// 获取背包物品的存档数据列表
        /// </summary>
        /// <returns>存档物品列表</returns>
        public List<InventorySaveItem> GetSaveItems()
        {
            var saveItems = new List<InventorySaveItem>();
            for (int i = 0; i < slots.Count; i++)
            {
                if (!slots[i].IsEmpty)
                {
                    saveItems.Add(new InventorySaveItem
                    {
                        itemId = slots[i].itemData.itemId,
                        count = slots[i].count,
                        isEquipped = false
                    });
                }
            }
            return saveItems;
        }

        /// <summary>
        /// 从存档数据恢复背包物品
        /// </summary>
        /// <param name="saveItems">存档物品列表</param>
        public void LoadSaveItems(List<InventorySaveItem> saveItems)
        {
            // 清空当前背包
            InitializeSlots();

            if (saveItems == null) return;

            // TODO: 根据itemId查找对应的ItemData资源并添加到背包
            // 此处需要配合资源管理系统使用
            foreach (var saveItem in saveItems)
            {
                // var itemData = Resources.Load<ItemData>($"Items/{saveItem.itemId}");
                // if (itemData != null)
                // {
                //     AddItem(itemData, saveItem.count);
                // }
            }
        }

        /// <summary>
        /// 查找第一个空槽位的索引
        /// </summary>
        /// <returns>空槽位索引，没有空位返回-1</returns>
        private int FindEmptySlot()
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].IsEmpty)
                {
                    return i;
                }
            }
            return -1;
        }

        #region 装备系统

        /// <summary>
        /// 穿戴装备 - 从背包指定槽位穿戴装备
        /// </summary>
        /// <param name="slotIndex">背包槽位索引</param>
        /// <returns>是否穿戴成功</returns>
        public bool EquipItem(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= slots.Count) return false;
            if (slots[slotIndex].IsEmpty) return false;

            ItemData item = slots[slotIndex].itemData;
            if (item.itemType != ItemType.Equipment) return false;

            Equipment equipment = item as Equipment;
            if (equipment == null) return false;

            return EquipItem(equipment, slotIndex);
        }

        /// <summary>
        /// 穿戴装备 - 直接穿戴指定装备（需在背包中）
        /// </summary>
        /// <param name="equipment">要穿戴的装备</param>
        /// <param name="slotIndex">背包槽位索引（可选，自动查找）</param>
        /// <returns>是否穿戴成功</returns>
        public bool EquipItem(Equipment equipment, int slotIndex = -1)
        {
            if (equipment == null) return false;

            // 如果未指定槽位，自动查找
            if (slotIndex < 0)
            {
                slotIndex = FindItemSlot(equipment);
                if (slotIndex < 0) return false;
            }

            EquipmentSlot targetSlot = equipment.equipmentSlot;

            // 如果目标槽位已有装备，先卸下放回背包
            if (equippedItems.ContainsKey(targetSlot))
            {
                Equipment oldEquip = equippedItems[targetSlot];
                equippedItems.Remove(targetSlot);

                // 将旧装备放回背包原槽位
                slots[slotIndex] = new InventorySlot { itemData = oldEquip, count = 1 };
            }
            else
            {
                // 目标槽位为空，清空背包槽位
                slots[slotIndex] = new InventorySlot();
            }

            // 装备新物品
            equippedItems[targetSlot] = equipment;

            // 触发事件
            OnInventoryChanged?.Invoke();
            OnEquipmentChanged?.Invoke();

            Debug.Log($"穿戴装备：{equipment.itemName} -> {targetSlot}");
            return true;
        }

        /// <summary>
        /// 卸下装备 - 将装备从装备槽放回背包
        /// </summary>
        /// <param name="slot">要卸下的装备槽位</param>
        /// <returns>是否卸下成功</returns>
        public bool UnequipItem(EquipmentSlot slot)
        {
            if (!equippedItems.ContainsKey(slot)) return false;

            Equipment equipment = equippedItems[slot];

            // 查找空槽位放回装备
            int emptyIndex = FindEmptySlot();
            if (emptyIndex == -1)
            {
                Debug.LogWarning("背包已满，无法卸下装备！");
                return false;
            }

            // 从装备槽移除
            equippedItems.Remove(slot);

            // 放回背包
            slots[emptyIndex] = new InventorySlot { itemData = equipment, count = 1 };

            // 触发事件
            OnInventoryChanged?.Invoke();
            OnEquipmentChanged?.Invoke();

            Debug.Log($"卸下装备：{equipment.itemName} <- {slot}");
            return true;
        }

        /// <summary>
        /// 获取所有已装备的物品
        /// </summary>
        /// <returns>装备槽位与装备的字典</returns>
        public Dictionary<EquipmentSlot, Equipment> GetEquippedItems()
        {
            return new Dictionary<EquipmentSlot, Equipment>(equippedItems);
        }

        /// <summary>
        /// 检查指定装备是否已穿戴
        /// </summary>
        /// <param name="equipment">要检查的装备</param>
        /// <returns>是否已穿戴</returns>
        public bool IsEquipped(Equipment equipment)
        {
            if (equipment == null) return false;

            foreach (var kvp in equippedItems)
            {
                if (kvp.Value != null && kvp.Value.itemId == equipment.itemId)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 获取指定槽位的已装备物品
        /// </summary>
        /// <param name="slot">装备槽位</param>
        /// <returns>装备数据，未装备返回null</returns>
        public Equipment GetEquippedItem(EquipmentSlot slot)
        {
            if (equippedItems.ContainsKey(slot))
            {
                return equippedItems[slot];
            }
            return null;
        }

        /// <summary>
        /// 获取所有装备提供的属性加成总和
        /// </summary>
        /// <returns>装备属性加成总和</returns>
        public EquipmentStats GetTotalEquipmentBonus()
        {
            EquipmentStats total = new EquipmentStats();

            foreach (var kvp in equippedItems)
            {
                if (kvp.Value == null) continue;

                Equipment equip = kvp.Value;

                // 基础属性加成
                total.bonusHealth += equip.bonusHealth;
                total.bonusAttack += equip.bonusAttack;
                total.bonusDefense += equip.bonusDefense;

                // 五行属性加成
                if (equip.fiveElementBonus.metal > 0) total.metalBonus += equip.fiveElementBonus.metal;
                if (equip.fiveElementBonus.wood > 0) total.woodBonus += equip.fiveElementBonus.wood;
                if (equip.fiveElementBonus.water > 0) total.waterBonus += equip.fiveElementBonus.water;
                if (equip.fiveElementBonus.fire > 0) total.fireBonus += equip.fiveElementBonus.fire;
                if (equip.fiveElementBonus.earth > 0) total.earthBonus += equip.fiveElementBonus.earth;
            }

            return total;
        }

        /// <summary>
        /// 查找物品在背包中的槽位索引
        /// </summary>
        /// <param name="item">要查找的物品</param>
        /// <returns>槽位索引，未找到返回-1</returns>
        private int FindItemSlot(ItemData item)
        {
            if (item == null) return -1;

            for (int i = 0; i < slots.Count; i++)
            {
                if (!slots[i].IsEmpty && slots[i].itemData.itemId == item.itemId)
                {
                    return i;
                }
            }
            return -1;
        }

        #endregion
    }

    /// <summary>
    /// 装备属性加成总和 - 用于传递给PlayerStats进行属性重算
    /// </summary>
    [System.Serializable]
    public class EquipmentStats
    {
        public int bonusHealth;    // 生命值加成
        public int bonusAttack;    // 攻击力加成
        public int bonusDefense;   // 防御力加成
        public int metalBonus;     // 金属性加成
        public int woodBonus;      // 木属性加成
        public int waterBonus;     // 水属性加成
        public int fireBonus;      // 火属性加成
        public int earthBonus;     // 土属性加成
    }
}
