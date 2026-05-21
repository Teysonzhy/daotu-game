using UnityEngine;
using DaotuGame.Player;

namespace DaotuGame.Combat
{
    /// <summary>
    /// 玩家攻击控制 - 处理普通攻击和连击
    /// 支持键盘（空格）和鼠标点击攻击
    /// </summary>
    public class PlayerAttack : MonoBehaviour
    {
        [Header("攻击配置")]
        public float attackRange = 1.5f;        // 攻击范围
        public float attackCooldown = 0.5f;     // 攻击冷却时间
        public LayerMask enemyLayer;            // 敌人层级

        [Header("连击系统")]
        public int maxCombo = 3;                // 最大连击数
        public float comboWindow = 0.3f;        // 连击时间窗口

        [Header("攻击动画")]
        public float attackDuration = 0.3f;     // 攻击动画时长

        // 状态
        private PlayerStats _stats;
        private float _lastAttackTime = 0f;
        private int _currentCombo = 0;
        private float _comboTimer = 0f;
        private bool _isAttacking = false;

        // 事件
        public System.Action<int> OnAttackPerformed; // 攻击时触发（连击数）
        public System.Action<Enemy.EnemyBase> OnEnemyHit; // 击中敌人时触发

        protected void Awake()
        {
            _stats = GetComponent<PlayerStats>();
        }

        protected void Update()
        {
            // 更新连击计时器
            if (_comboTimer > 0)
            {
                _comboTimer -= Time.deltaTime;
                if (_comboTimer <= 0)
                {
                    _currentCombo = 0; // 重置连击
                }
            }

            // 攻击输入
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                TryAttack();
            }
        }

        /// <summary>
        /// 尝试攻击
        /// </summary>
        public void TryAttack()
        {
            if (_isAttacking) return;

            float timeSinceLastAttack = Time.time - _lastAttackTime;
            if (timeSinceLastAttack < attackCooldown) return;

            // 执行攻击
            PerformAttack();
        }

        /// <summary>
        /// 执行攻击
        /// </summary>
        private void PerformAttack()
        {
            _isAttacking = true;
            _lastAttackTime = Time.time;

            // 更新连击
            if (_comboTimer > 0)
            {
                _currentCombo = (_currentCombo % maxCombo) + 1;
            }
            else
            {
                _currentCombo = 1;
            }
            _comboTimer = comboWindow;

            Debug.Log($"[攻击] 连击 {_currentCombo}");

            // 检测命中
            DetectHit();

            // 触发事件
            OnAttackPerformed?.Invoke(_currentCombo);

            // 攻击持续时间后重置
            Invoke(nameof(ResetAttack), attackDuration);
        }

        /// <summary>
        /// 检测攻击命中
        /// </summary>
        private void DetectHit()
        {
            // 2D 圆形范围检测
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);

            foreach (Collider2D hit in hits)
            {
                Enemy.EnemyBase enemy = hit.GetComponent<Enemy.EnemyBase>();
                if (enemy != null && !enemy.isDead)
                {
                    // 计算伤害
                    int damage = CalculateDamage(enemy);

                    // 应用伤害
                    enemy.TakeDamage(damage);

                    Debug.Log($"[命中] {enemy.enemyName}, 伤害：{damage}");

                    // 触发击中事件
                    OnEnemyHit?.Invoke(enemy);
                }
            }

            // 调试：显示攻击范围
            DebugDrawAttackRange();
        }

        /// <summary>
        /// 计算伤害
        /// 公式：基础攻击 + 五行加成 - 敌人防御
        /// </summary>
        private int CalculateDamage(Enemy.EnemyBase enemy)
        {
            if (_stats == null) return 1;

            // 基础伤害（物理攻击）
            int baseDamage = _stats.physicalAttack;

            // 五行克制加成
            float elementMultiplier = GetElementMultiplier(enemy.weakness);

            // 连击加成（每连击 +10% 伤害）
            float comboMultiplier = 1f + (_currentCombo - 1) * 0.1f;

            // 最终伤害
            int finalDamage = Mathf.RoundToInt(baseDamage * elementMultiplier * comboMultiplier);

            // 至少造成 1 点伤害
            return Mathf.Max(1, finalDamage);
        }

        /// <summary>
        /// 获取五行克制倍率
        /// 金克木、木克土、土克水、水克火、火克金
        /// </summary>
        private float GetElementMultiplier(DaotuGame.Stats.FiveElement enemyWeakness)
        {
            // 简化：如果敌人有弱点属性，攻击克制时 1.5x 伤害
            // 实际应该根据玩家的五行专精来判断
            // TODO: 完善五行克制逻辑
            return 1.0f;
        }

        /// <summary>
        /// 重置攻击状态
        /// </summary>
        private void ResetAttack()
        {
            _isAttacking = false;
        }

        /// <summary>
        /// 调试：绘制攻击范围
        /// </summary>
        private void DebugDrawAttackRange()
        {
            Debug.DrawLine(transform.position, transform.position + Vector3.right * attackRange, Color.red, 0.5f);
            Debug.DrawLine(transform.position, transform.position + Vector3.left * attackRange, Color.red, 0.5f);
            Debug.DrawLine(transform.position, transform.position + Vector3.up * attackRange, Color.red, 0.5f);
            Debug.DrawLine(transform.position, transform.position + Vector3.down * attackRange, Color.red, 0.5f);
        }

        /// <summary>
        /// 绘制攻击范围（Scene 视图）
        /// </summary>
        protected void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1, 0, 0, 0.3f);
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
