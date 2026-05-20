using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using DaotuGame.Player;
using DaotuGame.Items;

namespace DaotuGame.Systems
{
    /// <summary>
    /// 制作材料数据 - 描述一个制作所需的材料
    /// </summary>
    [System.Serializable]
    public class CraftingIngredient
    {
        public string itemId;       // 材料物品ID
        public string itemName;     // 材料名称（用于UI显示）
        public int requiredCount;   // 需要数量

        public CraftingIngredient(string id, string name, int count)
        {
            itemId = id;
            itemName = name;
            requiredCount = count;
        }
    }

    /// <summary>
    /// 制作配方 - 定义一个制作配方
    /// </summary>
    [System.Serializable]
    public class CraftingRecipe
    {
        [Header("配方信息")]
        public string recipeName;                           // 配方名称
        public List<CraftingIngredient> ingredients;        // 所需材料列表
        public ItemData resultItem;                         // 成品物品数据
        public int resultCount = 1;                         // 成品数量
        public int craftExp = 10;                           // 制作经验奖励

        public CraftingRecipe()
        {
            ingredients = new List<CraftingIngredient>();
        }
    }

    /// <summary>
    /// 制作系统 - 管理制作配方、检查材料、执行制作
    /// 玩家与NPC交互时打开制作界面
    /// </summary>
    public class CraftingSystem : MonoBehaviour
    {
        public static CraftingSystem Instance { get; private set; }

        [Header("配方列表")]
        public List<CraftingRecipe> recipes = new List<CraftingRecipe>();

        // 事件
        public UnityEvent<CraftingRecipe> OnCraftSuccess;       // 制作成功时触发
        public UnityEvent<string, int> OnCraftFailed;           // 制作失败时触发（原因, 缺少数量）
        public UnityEvent<int> OnCraftExpGained;                // 获得制作经验时触发

        // 内部缓存：材料ID -> ItemData映射
        private Dictionary<string, ItemData> _materialItemMap = new Dictionary<string, ItemData>();

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            InitializeRecipes();
            InitializeMaterialItems();
        }

        /// <summary>
        /// 初始化所有制作配方
        /// </summary>
        private void InitializeRecipes()
        {
            recipes.Clear();

            // 配方1：灵草x2 + 铁矿石x1 = 初级回血药（恢复30HP）
            CraftingRecipe healthPotionRecipe = new CraftingRecipe();
            healthPotionRecipe.recipeName = "初级回血药";
            healthPotionRecipe.ingredients = new List<CraftingIngredient>
            {
                new CraftingIngredient("herb", "灵草", 2),
                new CraftingIngredient("iron_ore", "铁矿石", 1)
            };
            healthPotionRecipe.resultCount = 1;
            healthPotionRecipe.craftExp = 15;

            // 创建初级回血药ItemData
            ItemData healthPotion = ScriptableObject.CreateInstance<ItemData>();
            healthPotion.name = "HealthPotion";
            healthPotion.itemId = "health_potion";
            healthPotion.itemName = "初级回血药";
            healthPotion.description = "恢复30点生命值的初级药水";
            healthPotion.itemType = ItemType.Consumable;
            healthPotion.rarity = Rarity.Common;
            healthPotion.stackable = true;
            healthPotion.maxStack = 20;
            healthPotionRecipe.resultItem = healthPotion;

            recipes.Add(healthPotionRecipe);

            // 配方2：铁矿石x2 = 粗糙护腕（防御+2）
            CraftingRecipe wristbandRecipe = new CraftingRecipe();
            wristbandRecipe.recipeName = "粗糙护腕";
            wristbandRecipe.ingredients = new List<CraftingIngredient>
            {
                new CraftingIngredient("iron_ore", "铁矿石", 2)
            };
            wristbandRecipe.resultCount = 1;
            wristbandRecipe.craftExp = 20;

            // 创建粗糙护腕Equipment
            Equipment wristband = ScriptableObject.CreateInstance<Equipment>();
            wristband.name = "RoughWristband";
            wristband.itemId = "rough_wristband";
            wristband.itemName = "粗糙护腕";
            wristband.description = "粗糙的铁制护腕，提供少量防御";
            wristband.itemType = ItemType.Equipment;
            wristband.rarity = Rarity.Common;
            wristband.stackable = false;
            wristband.maxStack = 1;
            wristband.equipmentSlot = EquipmentSlot.Accessory;
            wristband.bonusDefense = 2;
            wristbandRecipe.resultItem = wristband;

            recipes.Add(wristbandRecipe);

            // 配方3：铁矿石x3 = 新手木剑（攻击+3）
            CraftingRecipe swordRecipe = new CraftingRecipe();
            swordRecipe.recipeName = "新手木剑";
            swordRecipe.ingredients = new List<CraftingIngredient>
            {
                new CraftingIngredient("iron_ore", "铁矿石", 3)
            };
            swordRecipe.resultCount = 1;
            swordRecipe.craftExp = 25;

            // 创建新手木剑Equipment
            Equipment sword = ScriptableObject.CreateInstance<Equipment>();
            sword.name = "StarterWoodSword";
            sword.itemId = "starter_wood_sword";
            sword.itemName = "新手木剑";
            sword.description = "初入修途的弟子使用的木剑，附带少量灵力";
            sword.itemType = ItemType.Equipment;
            sword.rarity = Rarity.Common;
            sword.stackable = false;
            sword.maxStack = 1;
            sword.equipmentSlot = EquipmentSlot.Weapon;
            sword.bonusAttack = 3;
            swordRecipe.resultItem = sword;

            recipes.Add(swordRecipe);

            Debug.Log($"制作系统初始化完成，共 {recipes.Count} 个配方");
        }

        /// <summary>
        /// 初始化材料ItemData映射（用于背包查询）
        /// </summary>
        private void InitializeMaterialItems()
        {
            _materialItemMap.Clear();

            // 灵草
            ItemData herb = ScriptableObject.CreateInstance<ItemData>();
            herb.name = "Herb";
            herb.itemId = "herb";
            herb.itemName = "灵草";
            herb.itemType = ItemType.Material;
            herb.stackable = true;
            herb.maxStack = 99;
            _materialItemMap["herb"] = herb;

            // 铁矿石
            ItemData ironOre = ScriptableObject.CreateInstance<ItemData>();
            ironOre.name = "IronOre";
            ironOre.itemId = "iron_ore";
            ironOre.itemName = "铁矿石";
            ironOre.itemType = ItemType.Material;
            ironOre.stackable = true;
            ironOre.maxStack = 99;
            _materialItemMap["iron_ore"] = ironOre;
        }

        /// <summary>
        /// 检查是否可以制作指定配方
        /// </summary>
        /// <param name="recipe">要检查的配方</param>
        /// <param name="inventory">玩家背包</param>
        /// <returns>是否可以制作</returns>
        public bool CanCraft(CraftingRecipe recipe, PlayerInventory inventory)
        {
            if (recipe == null || inventory == null) return false;

            foreach (var ingredient in recipe.ingredients)
            {
                if (!inventory.HasItem(ingredient.itemId, ingredient.requiredCount))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 获取指定配方的材料持有情况
        /// </summary>
        /// <param name="recipe">配方</param>
        /// <param name="inventory">玩家背包</param>
        /// <returns>每个材料是否足够的列表</returns>
        public List<bool> GetIngredientStatus(CraftingRecipe recipe, PlayerInventory inventory)
        {
            List<bool> status = new List<bool>();

            if (recipe == null || inventory == null)
            {
                return status;
            }

            foreach (var ingredient in recipe.ingredients)
            {
                bool hasEnough = inventory.HasItem(ingredient.itemId, ingredient.requiredCount);
                status.Add(hasEnough);
            }

            return status;
        }

        /// <summary>
        /// 获取指定材料的当前持有数量
        /// </summary>
        /// <param name="itemId">材料物品ID</param>
        /// <param name="inventory">玩家背包</param>
        /// <returns>持有数量</returns>
        public int GetMaterialCount(string itemId, PlayerInventory inventory)
        {
            if (inventory == null) return 0;

            if (_materialItemMap.TryGetValue(itemId, out ItemData item))
            {
                return inventory.GetItemCount(item);
            }

            return 0;
        }

        /// <summary>
        /// 执行制作
        /// </summary>
        /// <param name="recipe">要制作的配方</param>
        /// <param name="inventory">玩家背包</param>
        /// <returns>是否制作成功</returns>
        public bool Craft(CraftingRecipe recipe, PlayerInventory inventory)
        {
            if (recipe == null || inventory == null) return false;

            // 检查材料是否足够
            if (!CanCraft(recipe, inventory))
            {
                // 找出缺少的材料
                foreach (var ingredient in recipe.ingredients)
                {
                    if (!inventory.HasItem(ingredient.itemId, ingredient.requiredCount))
                    {
                        int currentCount = GetMaterialCount(ingredient.itemId, inventory);
                        int lacking = ingredient.requiredCount - currentCount;
                        OnCraftFailed?.Invoke($"缺少 {ingredient.itemName}（需要{ingredient.requiredCount}，拥有{currentCount}）", lacking);
                        Debug.LogWarning($"制作失败：缺少 {ingredient.itemName}");
                        return false;
                    }
                }
                return false;
            }

            // 消耗材料
            foreach (var ingredient in recipe.ingredients)
            {
                if (_materialItemMap.TryGetValue(ingredient.itemId, out ItemData materialItem))
                {
                    inventory.RemoveItem(materialItem, ingredient.requiredCount);
                }
            }

            // 添加成品到背包
            if (recipe.resultItem != null)
            {
                inventory.AddItem(recipe.resultItem, recipe.resultCount);
            }

            // 发放制作经验
            if (recipe.craftExp > 0)
            {
                GiveCraftExp(recipe.craftExp);
                OnCraftExpGained?.Invoke(recipe.craftExp);
            }

            // 触发制作成功事件
            OnCraftSuccess?.Invoke(recipe);

            Debug.Log($"制作成功：{recipe.recipeName} x{recipe.resultCount}，获得 {recipe.craftExp} 经验");
            return true;
        }

        /// <summary>
        /// 发放制作经验给玩家
        /// </summary>
        /// <param name="exp">经验值</param>
        private void GiveCraftExp(int exp)
        {
            var playerStats = FindObjectOfType<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.AddExp(exp);
            }
        }

        /// <summary>
        /// 打开制作界面
        /// </summary>
        public void OpenCraftingUI()
        {
            var craftingUI = FindObjectOfType<UI.CraftingUI>();
            if (craftingUI != null)
            {
                craftingUI.Show();
            }
            else
            {
                Debug.LogWarning("未找到 CraftingUI 组件");
            }
        }

        /// <summary>
        /// 关闭制作界面
        /// </summary>
        public void CloseCraftingUI()
        {
            var craftingUI = FindObjectOfType<UI.CraftingUI>();
            if (craftingUI != null)
            {
                craftingUI.Hide();
            }
        }
    }
}
