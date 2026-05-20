using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using DaotuGame.Player;
using DaotuGame.Core;

namespace DaotuGame.Enemy
{
    /// <summary>
    /// Boss技能数据 - 定义Boss可使用的技能
    /// </summary>
    [System.Serializable]
    public class BossSkill
    {
        [Header("基本信息")]
        public string skillName;             // 技能名称
        public float damageMultiplier = 1f;  // 伤害倍率（基于Boss基础攻击力）

        [Header("冷却")]
        public float cooldown = 3f;          // 技能冷却时间（秒）

        [Header("投射物")]
        public string projectileTag;         // 投射物标签（使用对象池生成）

        [Header("AOE设置")]
        public bool isAOE = false;           // 是否为范围技能
        public float aoeRadius = 3f;         // AOE半径
    }

    /// <summary>
    /// Boss控制器 - 作为组件挂载在Boss敌人上
    /// 管理Boss的阶段切换和技能释放逻辑
    /// 不继承EnemyBase，而是与EnemyBase组件配合使用
    /// </summary>
    public class BossController : MonoBehaviour
    {
        [Header("阶段设置")]
        public List<float> phaseThresholds = new List<float>(); // 血量阶段阈值（百分比，如0.5表示50%血量）

        [Header("技能设置")]
        public List<BossSkill> skillList = new List<BossSkill>(); // Boss所有技能列表
        public float skillCooldown = 2f;     // 技能释放间隔

        [Header("当前状态")]
        public int currentPhase = 0;         // 当前阶段索引

        // 事件
        public UnityEvent<int> OnPhaseChange;    // Boss切换阶段时触发（新阶段索引）
        public UnityEvent OnBossDefeated;        // Boss被击败时触发

        // 内部状态
        private EnemyBase _enemyBase;             // 关联的EnemyBase组件
        private float _skillTimer = 0f;           // 技能冷却计时器
        private Dictionary<int, List<BossSkill>> _phaseSkills; // 每个阶段可用的技能
        private bool _isDefeated = false;         // Boss是否已被击败

        protected void Awake()
        {
            _enemyBase = GetComponent<EnemyBase>();
            InitializePhaseSkills();
        }

        protected void Start()
        {
            // 监听Boss死亡事件
            if (_enemyBase != null)
            {
                _enemyBase.OnDeath.AddListener(OnDefeated);
            }
        }

        protected void Update()
        {
            if (_isDefeated || _enemyBase == null) return;

            // 检查是否需要切换阶段
            UpdatePhase();

            // 管理技能释放
            HandleSkillExecution();
        }

        /// <summary>
        /// 初始化每个阶段的技能列表
        /// 将技能按阶段平均分配
        /// </summary>
        private void InitializePhaseSkills()
        {
            _phaseSkills = new Dictionary<int, List<BossSkill>>();
            int totalPhases = Mathf.Max(1, phaseThresholds.Count + 1);

            for (int i = 0; i < totalPhases; i++)
            {
                _phaseSkills[i] = new List<BossSkill>();
            }

            // 将技能分配到各个阶段
            if (skillList != null)
            {
                for (int i = 0; i < skillList.Count; i++)
                {
                    int phase = i % totalPhases;
                    _phaseSkills[phase].Add(skillList[i]);
                }
            }
        }

        /// <summary>
        /// 检测并更新Boss阶段
        /// 根据当前血量百分比判断是否需要切换到下一阶段
        /// </summary>
        public void UpdatePhase()
        {
            if (_enemyBase == null || _enemyBase.maxHealth <= 0) return;

            float healthPercent = (float)_enemyBase.currentHealth / _enemyBase.maxHealth;

            // 检查是否降到下一个阶段阈值
            for (int i = phaseThresholds.Count - 1; i >= 0; i--)
            {
                if (healthPercent <= phaseThresholds[i] && currentPhase <= i)
                {
                    int newPhase = i + 1;
                    if (newPhase != currentPhase)
                    {
                        currentPhase = newPhase;
                        OnPhaseChange?.Invoke(currentPhase);
                        OnPhaseChanged(currentPhase);
                        Debug.Log($"Boss进入第{currentPhase}阶段！血量：{healthPercent * 100:F1}%");
                    }
                    break;
                }
            }
        }

        /// <summary>
        /// 阶段切换时的处理逻辑
        /// </summary>
        /// <param name="newPhase">新阶段索引</param>
        private void OnPhaseChanged(int newPhase)
        {
            // 重置技能冷却
            _skillTimer = 0f;

            // 可以在这里添加阶段切换时的特效、动画等
            if (_enemyBase != null)
            {
                var animator = _enemyBase.GetComponent<Animator>();
                if (animator != null)
                {
                    animator.SetTrigger("PhaseChange");
                }
            }
        }

        /// <summary>
        /// 管理技能释放逻辑
        /// </summary>
        private void HandleSkillExecution()
        {
            _skillTimer += Time.deltaTime;

            if (_skillTimer >= skillCooldown)
            {
                _skillTimer = 0f;
                ExecuteSkill();
            }
        }

        /// <summary>
        /// 执行当前阶段的随机技能
        /// </summary>
        public void ExecuteSkill()
        {
            if (!_phaseSkills.ContainsKey(currentPhase)) return;

            List<BossSkill> availableSkills = _phaseSkills[currentPhase];
            if (availableSkills == null || availableSkills.Count == 0)
            {
                // 当前阶段没有技能，使用普通攻击
                NormalAttack();
                return;
            }

            // 随机选择一个技能
            BossSkill skill = availableSkills[Random.Range(0, availableSkills.Count)];

            if (skill.isAOE)
            {
                ExecuteAOESkill(skill);
            }
            else
            {
                ExecuteProjectileSkill(skill);
            }
        }

        /// <summary>
        /// 执行投射物技能
        /// </summary>
        /// <param name="skill">技能数据</param>
        private void ExecuteProjectileSkill(BossSkill skill)
        {
            if (string.IsNullOrEmpty(skill.projectileTag)) return;

            // 计算朝向玩家的方向
            Vector2 direction = GetDirectionToPlayer();
            Vector3 spawnPos = transform.position;

            // 从对象池生成投射物
            GameObject projectile = Core.ObjectPool.Instance.Spawn(skill.projectileTag, spawnPos);
            if (projectile != null)
            {
                var proj = projectile.GetComponent<Combat.Projectile>();
                if (proj != null)
                {
                    int damage = Mathf.RoundToInt(_enemyBase.attack * skill.damageMultiplier);
                    proj.Initialize(direction, damage, _enemyBase.weakness);
                }
            }
        }

        /// <summary>
        /// 执行AOE范围技能
        /// </summary>
        /// <param name="skill">技能数据</param>
        private void ExecuteAOESkill(BossSkill skill)
        {
            // 检测AOE范围内的玩家
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, skill.aoeRadius);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    var playerStats = hit.GetComponent<Player.PlayerStats>();
                    if (playerStats != null)
                    {
                        int damage = Mathf.RoundToInt(_enemyBase.attack * skill.damageMultiplier);
                        playerStats.TakeDamage(damage);
                    }
                }
            }

            // TODO: 播放AOE特效
        }

        /// <summary>
        /// 普通攻击
        /// </summary>
        private void NormalAttack()
        {
            if (_enemyBase == null) return;

            var playerStats = UnityEngine.Object.FindObjectOfType<Player.PlayerStats>();
            if (playerStats != null)
            {
                _enemyBase.Attack(playerStats);
            }
        }

        /// <summary>
        /// 获取朝向玩家的方向向量
        /// </summary>
        /// <returns>单位方向向量</returns>
        private Vector2 GetDirectionToPlayer()
        {
            var player = GameManager.Instance?.Player;
            if (player != null)
            {
                Vector2 dir = (player.transform.position - transform.position).normalized;
                return dir;
            }

            return Vector2.right; // 默认朝右
        }

        /// <summary>
        /// Boss被击败时的回调
        /// </summary>
        private void OnDefeated()
        {
            _isDefeated = true;
            OnBossDefeated?.Invoke();
            Debug.Log("Boss已被击败！");
        }
    }
}
