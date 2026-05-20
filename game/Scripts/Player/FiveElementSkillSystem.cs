using UnityEngine;
using System.Collections.Generic;
using DaotuGame.Enemy;

namespace DaotuGame.Player
{
    /// <summary>
    /// 五行技能数据 - 单个五行技能的完整配置
    /// </summary>
    [System.Serializable]
    public class FiveElementSkill
    {
        [Header("基本信息")]
        public string skillName;           // 技能名称
        public FiveElement element;        // 五行属性
        public string description;         // 技能描述

        [Header("数值配置")]
        public float cooldown;             // 冷却时间（秒）
        public float duration;             // 持续时间（秒）
        public float effectValue;          // 效果数值（百分比或固定值）

        [Header("等级配置")]
        public int level = 1;              // 当前等级
        public int maxLevel = 5;           // 最大等级

        [Header("运行时状态")]
        public float currentCooldown = 0f; // 当前冷却剩余
        public float remainingDuration = 0f; // 剩余持续时间
        public bool isActive = false;      // 是否正在生效

        /// <summary>
        /// 技能是否就绪（冷却完成）
        /// </summary>
        public bool IsReady => currentCooldown <= 0f;

        /// <summary>
        /// 技能是否已解锁
        /// </summary>
        public bool IsUnlocked => level > 0;

        /// <summary>
        /// 获取当前等级的实际冷却时间
        /// </summary>
        public float GetActualCooldown()
        {
            // 每升一级减少5%冷却
            return cooldown * (1f - (level - 1) * 0.05f);
        }

        /// <summary>
        /// 获取当前等级的实际效果数值
        /// </summary>
        public float GetActualEffectValue()
        {
            // 每升一级增加10%效果
            return effectValue * (1f + (level - 1) * 0.1f);
        }

        /// <summary>
        /// 获取当前等级的实际持续时间
        /// </summary>
        public float GetActualDuration()
        {
            // 每升一级增加1秒
            return duration + (level - 1) * 1f;
        }

        /// <summary>
        /// 升级技能
        /// </summary>
        /// <returns>是否升级成功</returns>
        public bool Upgrade()
        {
            if (level >= maxLevel) return false;
            level++;
            return true;
        }

        /// <summary>
        /// 重置冷却
        /// </summary>
        public void ResetCooldown()
        {
            currentCooldown = 0f;
        }

        /// <summary>
        /// 开始冷却
        /// </summary>
        public void StartCooldown()
        {
            currentCooldown = GetActualCooldown();
        }

        /// <summary>
        /// 激活技能效果
        /// </summary>
        public void Activate()
        {
            isActive = true;
            remainingDuration = GetActualDuration();
            StartCooldown();
        }

        /// <summary>
        /// 停用技能效果
        /// </summary>
        public void Deactivate()
        {
            isActive = false;
            remainingDuration = 0f;
        }
    }

    /// <summary>
    /// 五行技能系统 - 管理五行技能的解锁、使用和升级
    /// 10级解锁五行系统
    /// 五行相克关系：金克木、木克土、土克水、水克火、火克金
    /// </summary>
    public class FiveElementSkillSystem : MonoBehaviour
    {
        [Header("系统设置")]
        public int unlockLevel = 10;           // 解锁五行系统的等级
        public bool isSystemUnlocked = false;  // 系统是否已解锁

        [Header("五行技能列表")]
        public List<FiveElementSkill> skills = new List<FiveElementSkill>();

        [Header("引用")]
        public PlayerStats stats;

        // 五行相克关系表
        private static readonly Dictionary<FiveElement, FiveElement> elementCounters = new Dictionary<FiveElement, FiveElement>
        {
            { FiveElement.Metal, FiveElement.Wood },   // 金克木
            { FiveElement.Wood, FiveElement.Earth },    // 木克土
            { FiveElement.Earth, FiveElement.Water },   // 土克水
            { FiveElement.Water, FiveElement.Fire },    // 水克火
            { FiveElement.Fire, FiveElement.Metal }     // 火克金
        };

        // 事件
        public event System.Action<FiveElementSkill> OnSkillActivated;
        public event System.Action<FiveElementSkill> OnSkillDeactivated;
        public event System.Action<FiveElementSkill> OnSkillUpgraded;
        public event System.Action OnSystemUnlocked;

        protected void Awake()
        {
            stats = GetComponent<PlayerStats>();
            InitializeSkills();
        }

        protected void Start()
        {
            // 检查是否已达到解锁等级
            CheckSystemUnlock();
        }

        protected void Update()
        {
            if (!isSystemUnlocked) return;

            UpdateCooldowns();
            UpdateActiveEffects();
            HandleSkillInput();
        }

        /// <summary>
        /// 初始化五行技能
        /// </summary>
        private void InitializeSkills()
        {
            skills.Clear();

            // 金戈铁马 - 金属性 - 物理攻击+30%，10秒，冷却30秒
            skills.Add(new FiveElementSkill
            {
                skillName = "金戈铁马",
                element = FiveElement.Metal,
                description = "金属性爆发，物理攻击力提升30%",
                cooldown = 30f,
                duration = 10f,
                effectValue = 0.3f,
                level = 0,
                maxLevel = 5
            });

            // 生生不息 - 木属性 - 持续恢复生命，15秒，冷却45秒
            skills.Add(new FiveElementSkill
            {
                skillName = "生生不息",
                element = FiveElement.Wood,
                description = "木属性治愈，持续恢复生命值",
                cooldown = 45f,
                duration = 15f,
                effectValue = 5f,
                level = 0,
                maxLevel = 5
            });

            // 流水无形 - 水属性 - 闪避+50%，8秒，冷却25秒
            skills.Add(new FiveElementSkill
            {
                skillName = "流水无形",
                element = FiveElement.Water,
                description = "水属性身法，闪避率大幅提升",
                cooldown = 25f,
                duration = 8f,
                effectValue = 0.5f,
                level = 0,
                maxLevel = 5
            });

            // 烈焰焚天 - 火属性 - 范围火焰伤害，冷却35秒
            skills.Add(new FiveElementSkill
            {
                skillName = "烈焰焚天",
                element = FiveElement.Fire,
                description = "火属性法术，对周围敌人造成范围火焰伤害",
                cooldown = 35f,
                duration = 0f,
                effectValue = 50f,
                level = 0,
                maxLevel = 5
            });

            // 不动如山 - 土属性 - 防御+50%，12秒，冷却40秒
            skills.Add(new FiveElementSkill
            {
                skillName = "不动如山",
                element = FiveElement.Earth,
                description = "土属性护体，防御力大幅提升",
                cooldown = 40f,
                duration = 12f,
                effectValue = 0.5f,
                level = 0,
                maxLevel = 5
            });
        }

        /// <summary>
        /// 检查五行系统是否解锁
        /// </summary>
        private void CheckSystemUnlock()
        {
            if (isSystemUnlocked) return;
            if (stats == null) return;

            if (stats.level >= unlockLevel)
            {
                UnlockSystem();
            }
        }

        /// <summary>
        /// 解锁五行系统
        /// </summary>
        public void UnlockSystem()
        {
            if (isSystemUnlocked) return;

            isSystemUnlocked = true;

            // 默认解锁所有技能（等级设为1）
            foreach (var skill in skills)
            {
                if (skill.level == 0)
                {
                    skill.level = 1;
                }
            }

            Debug.Log("[FiveElementSkillSystem] 五行技能系统已解锁！");
            OnSystemUnlocked?.Invoke();
        }

        /// <summary>
        /// 更新所有技能的冷却时间
        /// </summary>
        private void UpdateCooldowns()
        {
            foreach (var skill in skills)
            {
                if (skill.currentCooldown > 0f)
                {
                    skill.currentCooldown -= Time.deltaTime;
                    if (skill.currentCooldown < 0f)
                    {
                        skill.currentCooldown = 0f;
                    }
                }
            }
        }

        /// <summary>
        /// 更新正在生效的技能效果
        /// </summary>
        private void UpdateActiveEffects()
        {
            foreach (var skill in skills)
            {
                if (!skill.isActive) continue;

                skill.remainingDuration -= Time.deltaTime;

                // 持续效果处理
                switch (skill.element)
                {
                    case FiveElement.Wood:
                        // 生生不息 - 持续恢复生命
                        if (stats != null)
                        {
                            int healPerTick = Mathf.RoundToInt(skill.GetActualEffectValue() * Time.deltaTime);
                            if (healPerTick > 0)
                            {
                                stats.Heal(healPerTick);
                            }
                        }
                        break;
                }

                // 效果结束
                if (skill.remainingDuration <= 0f)
                {
                    DeactivateSkill(skill);
                }
            }
        }

        /// <summary>
        /// 处理技能快捷键输入
        /// J/K/L/U/I 对应5个技能槽位
        /// </summary>
        private void HandleSkillInput()
        {
            if (Input.GetKeyDown(KeyCode.J)) UseSkill(0);
            if (Input.GetKeyDown(KeyCode.K)) UseSkill(1);
            if (Input.GetKeyDown(KeyCode.L)) UseSkill(2);
            if (Input.GetKeyDown(KeyCode.U)) UseSkill(3);
            if (Input.GetKeyDown(KeyCode.I)) UseSkill(4);
        }

        /// <summary>
        /// 使用指定索引的技能
        /// </summary>
        /// <param name="index">技能索引</param>
        public void UseSkill(int index)
        {
            if (!isSystemUnlocked) return;
            if (index < 0 || index >= skills.Count) return;

            FiveElementSkill skill = skills[index];

            // 检查是否解锁
            if (!skill.IsUnlocked)
            {
                Debug.Log($"[FiveElementSkillSystem] 技能未解锁: {skill.skillName}");
                return;
            }

            // 检查冷却
            if (!skill.IsReady)
            {
                Debug.Log($"[FiveElementSkillSystem] 技能冷却中: {skill.skillName} ({skill.currentCooldown:F1}秒)");
                return;
            }

            // 激活技能
            ActivateSkill(skill);
        }

        /// <summary>
        /// 激活技能效果
        /// </summary>
        private void ActivateSkill(FiveElementSkill skill)
        {
            skill.Activate();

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

            Debug.Log($"[FiveElementSkillSystem] 释放技能: {skill.skillName} Lv.{skill.level}");
            OnSkillActivated?.Invoke(skill);
        }

        /// <summary>
        /// 停用技能效果（效果结束时调用）
        /// </summary>
        private void DeactivateSkill(FiveElementSkill skill)
        {
            skill.Deactivate();

            // 移除增益效果
            if (stats != null)
            {
                stats.RecalculateStats();
            }

            Debug.Log($"[FiveElementSkillSystem] 技能效果结束: {skill.skillName}");
            OnSkillDeactivated?.Invoke(skill);
        }

        #region 五行技能效果实现

        /// <summary>
        /// 金戈铁马 - 物理攻击+30%
        /// </summary>
        private void ExecuteMetalSkill(FiveElementSkill skill)
        {
            if (stats != null)
            {
                float bonus = skill.GetActualEffectValue();
                stats.physicalAttack = Mathf.RoundToInt(stats.physicalAttack * (1f + bonus));
                Debug.Log($"[金戈铁马] 物理攻击提升 {bonus * 100:F0}%，持续 {skill.GetActualDuration():F0} 秒");
            }
        }

        /// <summary>
        /// 生生不息 - 持续恢复生命
        /// </summary>
        private void ExecuteWoodSkill(FiveElementSkill skill)
        {
            // 持续恢复在UpdateActiveEffects中处理
            float healPerSec = skill.GetActualEffectValue();
            Debug.Log($"[生生不息] 每秒恢复 {healPerSec} 点生命，持续 {skill.GetActualDuration():F0} 秒");
        }

        /// <summary>
        /// 流水无形 - 闪避+50%
        /// </summary>
        private void ExecuteWaterSkill(FiveElementSkill skill)
        {
            float dodgeBonus = skill.GetActualEffectValue();
            Debug.Log($"[流水无形] 闪避率提升 {dodgeBonus * 100:F0}%，持续 {skill.GetActualDuration():F0} 秒");
            // TODO: 实现闪避机制
        }

        /// <summary>
        /// 烈焰焚天 - 范围火焰伤害
        /// </summary>
        private void ExecuteFireSkill(FiveElementSkill skill)
        {
            float damage = skill.GetActualEffectValue() + stats.magicAttack * 0.5f;
            Debug.Log($"[烈焰焚天] 对周围敌人造成 {damage:F0} 点火焰伤害");

            // 瞬发技能，直接标记为非激活
            skill.Deactivate();

            // TODO: 实现范围伤害检测
            // 检测周围敌人并造成伤害
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, 5f);
            foreach (var collider in hitColliders)
            {
                if (collider.CompareTag("Enemy"))
                {
                    var enemy = collider.GetComponent<EnemyBase>();
                    if (enemy != null && !enemy.isDead)
                    {
                        enemy.TakeDamage(Mathf.RoundToInt(damage));
                    }
                }
            }
        }

        /// <summary>
        /// 不动如山 - 防御+50%
        /// </summary>
        private void ExecuteEarthSkill(FiveElementSkill skill)
        {
            if (stats != null)
            {
                float bonus = skill.GetActualEffectValue();
                stats.defense = Mathf.RoundToInt(stats.defense * (1f + bonus));
                Debug.Log($"[不动如山] 防御力提升 {bonus * 100:F0}%，持续 {skill.GetActualDuration():F0} 秒");
            }
        }

        #endregion

        #region 五行相克关系

        /// <summary>
        /// 获取指定五行属性克制的属性
        /// </summary>
        /// <param name="element">五行属性</param>
        /// <returns>被克制的属性</returns>
        public static FiveElement GetCounter(FiveElement element)
        {
            if (elementCounters.TryGetValue(element, out FiveElement counter))
            {
                return counter;
            }
            return element;
        }

        /// <summary>
        /// 检查攻击属性是否克制目标属性
        /// </summary>
        /// <param name="attackElement">攻击方五行属性</param>
        /// <param name="targetElement">目标方五行属性</param>
        /// <returns>是否克制（克制时伤害+50%）</returns>
        public static bool IsCounter(FiveElement attackElement, FiveElement targetElement)
        {
            return elementCounters.ContainsKey(attackElement) &&
                   elementCounters[attackElement] == targetElement;
        }

        /// <summary>
        /// 获取五行相克伤害倍率
        /// </summary>
        /// <param name="attackElement">攻击方五行属性</param>
        /// <param name="targetElement">目标方五行属性</param>
        /// <returns>伤害倍率（克制1.5，被克0.7，其他1.0）</returns>
        public static float GetDamageMultiplier(FiveElement attackElement, FiveElement targetElement)
        {
            if (IsCounter(attackElement, targetElement))
            {
                return 1.5f;  // 克制加成
            }
            else if (IsCounter(targetElement, attackElement))
            {
                return 0.7f;  // 被克减伤
            }
            return 1.0f;  // 无相克关系
        }

        /// <summary>
        /// 获取五行属性的中文名称
        /// </summary>
        public static string GetElementName(FiveElement element)
        {
            return element switch
            {
                FiveElement.Metal => "金",
                FiveElement.Wood => "木",
                FiveElement.Water => "水",
                FiveElement.Fire => "火",
                FiveElement.Earth => "土",
                _ => "未知"
            };
        }

        /// <summary>
        /// 获取五行属性对应的颜色
        /// </summary>
        public static Color GetElementColor(FiveElement element)
        {
            return element switch
            {
                FiveElement.Metal => new Color(0.85f, 0.85f, 0.9f),  // 金 - 银白色
                FiveElement.Wood => new Color(0.2f, 0.7f, 0.2f),    // 木 - 绿色
                FiveElement.Water => new Color(0.2f, 0.4f, 0.9f),    // 水 - 蓝色
                FiveElement.Fire => new Color(0.9f, 0.3f, 0.1f),     // 火 - 红色
                FiveElement.Earth => new Color(0.7f, 0.5f, 0.2f),    // 土 - 土黄色
                _ => Color.white
            };
        }

        #endregion

        #region 技能管理

        /// <summary>
        /// 获取指定索引的技能
        /// </summary>
        public FiveElementSkill GetSkill(int index)
        {
            if (index < 0 || index >= skills.Count) return null;
            return skills[index];
        }

        /// <summary>
        /// 升级指定技能
        /// </summary>
        /// <param name="index">技能索引</param>
        /// <returns>是否升级成功</returns>
        public bool UpgradeSkill(int index)
        {
            if (index < 0 || index >= skills.Count) return false;

            bool success = skills[index].Upgrade();
            if (success)
            {
                Debug.Log($"[FiveElementSkillSystem] 技能升级: {skills[index].skillName} -> Lv.{skills[index].level}");
                OnSkillUpgraded?.Invoke(skills[index]);
            }
            return success;
        }

        /// <summary>
        /// 获取所有已解锁的技能
        /// </summary>
        public List<FiveElementSkill> GetUnlockedSkills()
        {
            List<FiveElementSkill> unlocked = new List<FiveElementSkill>();
            foreach (var skill in skills)
            {
                if (skill.IsUnlocked)
                {
                    unlocked.Add(skill);
                }
            }
            return unlocked;
        }

        /// <summary>
        /// 检查指定技能是否正在生效
        /// </summary>
        public bool IsSkillActive(int index)
        {
            if (index < 0 || index >= skills.Count) return false;
            return skills[index].isActive;
        }

        /// <summary>
        /// 强制结束所有技能效果
        /// </summary>
        public void DeactivateAllSkills()
        {
            foreach (var skill in skills)
            {
                if (skill.isActive)
                {
                    DeactivateSkill(skill);
                }
            }
        }

        #endregion
    }
}
