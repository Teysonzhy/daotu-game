using UnityEngine;
using System.Collections.Generic;

namespace DaotuGame.Player
{
    /// <summary>
    /// 玩家技能系统 - 管理五行技能
    /// </summary>
    public class PlayerSkills : MonoBehaviour
    {
        [System.Serializable]
        public class Skill
        {
            public string name;
            public FiveElement element;
            public int level = 1;
            public int requiredAttribute;
            public float cooldown;
            public float currentCooldown;
            public GameObject skillPrefab;
            public bool unlocked = false;
        }

        [Header("Skills")]
        public List<Skill> skills = new List<Skill>();

        [Header("References")]
        public PlayerStats Stats;

        protected void Awake()
        {
            InitializeSkills();
        }

        protected void Update()
        {
            UpdateCooldowns();
        }

        private void InitializeSkills()
        {
            // 金 - 物理攻击技能
            skills.Add(new Skill { name = "金刃斩", element = FiveElement.Metal, requiredAttribute = 5, cooldown = 2f });
            // 木 - 控制技能
            skills.Add(new Skill { name = "藤蔓缠绕", element = FiveElement.Wood, requiredAttribute = 5, cooldown = 3f });
            // 水 - 治疗技能
            skills.Add(new Skill { name = "治愈之泉", element = FiveElement.Water, requiredAttribute = 5, cooldown = 5f });
            // 火 - 法术攻击技能
            skills.Add(new Skill { name = "烈焰冲击", element = FiveElement.Fire, requiredAttribute = 5, cooldown = 2f });
            // 土 - 防御技能
            skills.Add(new Skill { name = "岩石护盾", element = FiveElement.Earth, requiredAttribute = 5, cooldown = 8f });
        }

        private void UpdateCooldowns()
        {
            foreach (var skill in skills)
            {
                if (skill.currentCooldown > 0)
                {
                    skill.currentCooldown -= Time.deltaTime;
                }
            }
        }

        public void UseSkill(int index)
        {
            if (index < 0 || index >= skills.Count) return;

            Skill skill = skills[index];

            // 检查是否解锁
            if (!skill.unlocked)
            {
                if (Stats.fiveElements.Get(skill.element) >= skill.requiredAttribute)
                {
                    skill.unlocked = true;
                }
                else
                {
                    return;
                }
            }

            // 检查冷却
            if (skill.currentCooldown > 0) return;

            // 执行技能
            ExecuteSkill(skill);
            skill.currentCooldown = skill.cooldown;
        }

        private void ExecuteSkill(Skill skill)
        {
            switch (skill.element)
            {
                case FiveElement.Metal:
                    ExecuteMetalSkill(skill);
                    break;
                case FiveElement.Wood:
                    ExecuteWoodSkill(skill);
                    break;
                case FiveElement.Water:
                    ExecuteWaterSkill(skill);
                    break;
                case FiveElement.Fire:
                    ExecuteFireSkill(skill);
                    break;
                case FiveElement.Earth:
                    ExecuteEarthSkill(skill);
                    break;
            }
        }

        private void ExecuteMetalSkill(Skill skill)
        {
            // 金刃斩 - 向前方发射金刃
            Debug.Log($"释放技能: {skill.name}, 伤害: {Stats.physicalAttack}");
            // TODO: 实例化技能特效
        }

        private void ExecuteWoodSkill(Skill skill)
        {
            // 藤蔓缠绕 - 控制周围敌人
            Debug.Log($"释放技能: {skill.name}, 控制力: {Stats.controlPower}");
        }

        private void ExecuteWaterSkill(Skill skill)
        {
            // 治愈之泉 - 恢复生命
            int healAmount = Stats.healPower * skill.level;
            Stats.Heal(healAmount);
            Debug.Log($"释放技能: {skill.name}, 治疗: {healAmount}");
        }

        private void ExecuteFireSkill(Skill skill)
        {
            // 烈焰冲击 - 法术伤害
            Debug.Log($"释放技能: {skill.name}, 伤害: {Stats.magicAttack}");
        }

        private void ExecuteEarthSkill(Skill skill)
        {
            // 岩石护盾 - 增加防御
            Debug.Log($"释放技能: {skill.name}, 防御: {Stats.defense}");
        }

        public void UpgradeSkill(int index)
        {
            if (index < 0 || index >= skills.Count) return;
            skills[index].level++;
        }
    }
}
