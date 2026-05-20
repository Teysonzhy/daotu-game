using UnityEngine;
using UnityEngine.Events;
using DaotuGame.Items;

namespace DaotuGame.Player
{
    /// <summary>
    /// 玩家属性 - 五行、生命、等级等
    /// </summary>
    public class PlayerStats : MonoBehaviour
    {
        [Header("Health")]
        public int maxHealth = 100;
        public int currentHealth;

        [Header("Five Elements")]
        public FiveElementStats fiveElements;
        public int attributePoints = 0;
        public int[] specializationBonus = new int[5]; // 专精加成

        [Header("Level")]
        public int level = 1;
        public int currentExp = 0;
        public int expToNextLevel = 100;

        [Header("Realm")]
        public int realm = 1;
        public int[] realmAttributeRequirements = { 10, 30, 60, 100, 150, 200 };

        [Header("Combat Stats (Calculated)")]
        public int baseAttack = 10;  // 基础攻击力（不依赖五行属性）
        public int physicalAttack;
        public int magicAttack;
        public int defense;
        public int controlPower;
        public int healPower;

        [Header("Equipment Bonus (Calculated)")]
        public int equipmentBonusHealth;    // 装备生命加成
        public int equipmentBonusAttack;    // 装备攻击加成
        public int equipmentBonusDefense;   // 装备防御加成

        // References
        private PlayerInventory inventory;  // 背包引用（用于获取装备加成）

        // Events
        public UnityEvent<int, int> OnHealthChanged;
        public UnityEvent<int> OnLevelUp;
        public UnityEvent<int> OnRealmBreakthrough;
        public UnityEvent OnDeath;
        public UnityEvent OnStatsRecalculated; // 属性重算完成事件

        protected void Awake()
        {
            currentHealth = maxHealth;
            CalculateCombatStats();
            RecalculateStats();
        }

        protected void Start()
        {
            // 延迟获取背包引用并监听装备变化
            inventory = FindObjectOfType<PlayerInventory>();
            if (inventory != null)
            {
                inventory.OnEquipmentChanged.AddListener(RecalculateStats);
            }
        }

        public void TakeDamage(int damage)
        {
            damage = Mathf.Max(0, damage - defense / 2);
            currentHealth -= damage;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (currentHealth <= 0)
            {
                currentHealth = 0;
                Die();
            }
        }

        public void Heal(int amount)
        {
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void AddAttributePoint(FiveElement element, int amount = 1)
        {
            if (attributePoints < amount) return;

            fiveElements.Add(element, amount);
            attributePoints -= amount;
            CalculateCombatStats();
        }

        public void AddSpecialization(FiveElement element, int amount)
        {
            specializationBonus[(int)element] += amount;
            CalculateCombatStats();
        }

        public void AddExp(int exp)
        {
            currentExp += exp;
            while (currentExp >= expToNextLevel)
            {
                LevelUp();
            }
        }

        private void LevelUp()
        {
            currentExp -= expToNextLevel;
            level++;
            attributePoints += 5;
            expToNextLevel = (int)(expToNextLevel * 1.2f);

            // 升级增加生命值上限
            maxHealth += 20;
            currentHealth = maxHealth; // 升级回满血

            OnLevelUp?.Invoke(level);
            OnHealthChanged?.Invoke(currentHealth, maxHealth); // 更新血条UI

            Debug.Log($"升级！当前等级：{level}，生命上限：{maxHealth}");

            CheckRealmBreakthrough();
        }

        private void CheckRealmBreakthrough()
        {
            if (realm >= realmAttributeRequirements.Length) return;

            int requirement = realmAttributeRequirements[realm - 1];
            if (fiveElements.AllAbove(requirement))
            {
                realm++;
                OnRealmBreakthrough?.Invoke(realm);
            }
        }

        private void CalculateCombatStats()
        {
            // 金 -> 物理攻击（基础攻击 + 五行加成）
            physicalAttack = baseAttack + fiveElements.Get(FiveElement.Metal) * 2 + specializationBonus[0] * 3;
            // 火 -> 法术攻击
            magicAttack = baseAttack + fiveElements.Get(FiveElement.Fire) * 2 + specializationBonus[3] * 3;
            // 土 -> 防御
            defense = fiveElements.Get(FiveElement.Earth) * 2 + specializationBonus[4] * 3;
            // 木 -> 控制力
            controlPower = fiveElements.Get(FiveElement.Wood) * 2 + specializationBonus[1] * 3;
            // 水 -> 治疗力
            healPower = fiveElements.Get(FiveElement.Water) * 2 + specializationBonus[2] * 3;

            // 更新最大生命值
            maxHealth = 100 + defense * 5;
        }

        /// <summary>
        /// 重算全部属性 - 将基础属性和装备属性加成合并计算
        /// 在Awake初始化和装备变化时调用
        /// </summary>
        public void RecalculateStats()
        {
            // 先计算基础五行战斗属性
            CalculateCombatStats();

            // 获取装备属性加成
            equipmentBonusHealth = 0;
            equipmentBonusAttack = 0;
            equipmentBonusDefense = 0;

            if (inventory != null)
            {
                EquipmentStats equipBonus = inventory.GetTotalEquipmentBonus();

                equipmentBonusHealth = equipBonus.bonusHealth;
                equipmentBonusAttack = equipBonus.bonusAttack;
                equipmentBonusDefense = equipBonus.bonusDefense;

                // 装备五行加成叠加到战斗属性
                physicalAttack += equipBonus.bonusAttack + equipBonus.metalBonus * 2;
                magicAttack += equipBonus.bonusAttack + equipBonus.fireBonus * 2;
                defense += equipBonus.bonusDefense + equipBonus.earthBonus * 2;
                controlPower += equipBonus.woodBonus * 2;
                healPower += equipBonus.waterBonus * 2;

                // 装备生命加成叠加到最大生命值
                maxHealth += equipBonus.bonusHealth;
            }

            // 确保当前生命值不超过新的最大生命值
            if (currentHealth > maxHealth)
            {
                currentHealth = maxHealth;
            }

            // 触发属性重算事件
            OnStatsRecalculated?.Invoke();

            Debug.Log($"属性重算完成 - 攻击:{physicalAttack} 法攻:{magicAttack} 防御:{defense} 生命:{maxHealth}");
        }

        private void Die()
        {
            OnDeath?.Invoke();
        }
    }
}
