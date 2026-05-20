using UnityEngine;
using DaotuGame.Player;
using DaotuGame.Combat;

namespace DaotuGame.Enemy
{
    /// <summary>
    /// 敌人AI - 控制敌人行为
    /// 在波次防守模式下，敌人可以攻击祭坛
    /// </summary>
    [RequireComponent(typeof(EnemyBase))]
    public class EnemyAI : MonoBehaviour
    {
        [Header("Detection")]
        public float detectionRange = 5f;
        public float attackRange = 1f;
        public LayerMask playerLayer;

        [Header("Movement")]
        public float moveSpeed = 2f;
        public float patrolSpeed = 1f;

        [Header("Patrol")]
        public bool canPatrol = true;
        public float patrolRadius = 3f;
        public float patrolWaitTime = 2f;

        [Header("Attack")]
        public float attackCooldown = 1f;
        private float _attackTimer;

        [Header("Altar Attack")]
        public bool canAttackAltar = false;       // 是否可以攻击祭坛
        public float altarDetectionRange = 15f;   // 检测祭坛的范围
        public float altarAttackRange = 1.5f;     // 攻击祭坛的范围
        public float altarAttackCooldown = 2f;    // 攻击祭坛的间隔（秒）
        public int altarDamage = 20;              // 对祭坛造成的伤害
        private float _altarAttackTimer = 0f;     // 祭坛攻击计时器

        [Header("AI Priority")]
        public float playerChaseGiveUpRange = 12f; // 超过此距离放弃追击玩家，转向攻击祭坛

        private EnemyBase _enemy;
        private Transform _player;
        private Vector2 _patrolCenter;
        private Vector2 _patrolTarget;
        private float _patrolTimer;
        private AIState _state = AIState.Idle;

        protected void Awake()
        {
            _enemy = GetComponent<EnemyBase>();
            _patrolCenter = transform.position;
            _patrolTarget = GetRandomPatrolPoint();
        }

        protected void Update()
        {
            if (_enemy.isDead) return;

            _attackTimer -= Time.deltaTime;
            _altarAttackTimer -= Time.deltaTime;

            UpdateState();
            ExecuteBehavior();
        }

        private void UpdateState()
        {
            _player = DetectPlayer();

            // 波次防守模式下，敌人可以在追击玩家和攻击祭坛之间切换
            if (canAttackAltar && WaveDefenseManager.Instance != null && WaveDefenseManager.Instance.isWaveActive)
            {
                UpdateWaveDefenseState();
                return;
            }

            // 常规AI逻辑
            if (_player != null)
            {
                float distance = Vector2.Distance(transform.position, _player.position);
                if (distance <= attackRange)
                {
                    _state = AIState.Attack;
                }
                else
                {
                    _state = AIState.Chase;
                }
            }
            else
            {
                _state = canPatrol ? AIState.Patrol : AIState.Idle;
            }
        }

        /// <summary>
        /// 波次防守模式下的状态更新
        /// 敌人在追击玩家和攻击祭坛之间切换
        /// </summary>
        private void UpdateWaveDefenseState()
        {
            Transform altarTransform = GetAltarTransform();

            if (_player != null)
            {
                float distanceToPlayer = Vector2.Distance(transform.position, _player.position);

                // 玩家在攻击范围内，攻击玩家
                if (distanceToPlayer <= attackRange)
                {
                    _state = AIState.Attack;
                    return;
                }

                // 玩家在检测范围内但较远，检查是否应该转向攻击祭坛
                if (distanceToPlayer <= detectionRange)
                {
                    _state = AIState.Chase;
                    return;
                }

                // 玩家超出追击范围，转向攻击祭坛
                if (distanceToPlayer > playerChaseGiveUpRange && altarTransform != null)
                {
                    float distanceToAltar = Vector2.Distance(transform.position, altarTransform.position);
                    if (distanceToAltar <= altarAttackRange)
                    {
                        _state = AIState.AttackAltar;
                    }
                    else
                    {
                        _state = AIState.MoveToAltar;
                    }
                    return;
                }

                // 玩家不在检测范围，检查祭坛
                if (altarTransform != null)
                {
                    float distanceToAltar = Vector2.Distance(transform.position, altarTransform.position);
                    if (distanceToAltar <= altarAttackRange)
                    {
                        _state = AIState.AttackAltar;
                    }
                    else if (distanceToAltar <= altarDetectionRange)
                    {
                        _state = AIState.MoveToAltar;
                    }
                    else
                    {
                        _state = canPatrol ? AIState.Patrol : AIState.Idle;
                    }
                    return;
                }
            }
            else
            {
                // 玩家未检测到，检查祭坛
                if (altarTransform != null)
                {
                    float distanceToAltar = Vector2.Distance(transform.position, altarTransform.position);
                    if (distanceToAltar <= altarAttackRange)
                    {
                        _state = AIState.AttackAltar;
                    }
                    else if (distanceToAltar <= altarDetectionRange)
                    {
                        _state = AIState.MoveToAltar;
                    }
                    else
                    {
                        _state = canPatrol ? AIState.Patrol : AIState.Idle;
                    }
                }
                else
                {
                    _state = canPatrol ? AIState.Patrol : AIState.Idle;
                }
            }
        }

        private Transform DetectPlayer()
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRange, playerLayer);
            if (hit != null)
            {
                return hit.transform;
            }
            return null;
        }

        /// <summary>
        /// 获取祭坛的Transform
        /// </summary>
        private Transform GetAltarTransform()
        {
            if (WaveDefenseManager.Instance != null && WaveDefenseManager.Instance.altar != null)
            {
                return WaveDefenseManager.Instance.altar.transform;
            }
            return null;
        }

        private void ExecuteBehavior()
        {
            switch (_state)
            {
                case AIState.Idle:
                    // 什么都不做
                    break;

                case AIState.Patrol:
                    Patrol();
                    break;

                case AIState.Chase:
                    Chase();
                    break;

                case AIState.Attack:
                    Attack();
                    break;

                case AIState.MoveToAltar:
                    MoveToAltar();
                    break;

                case AIState.AttackAltar:
                    AttackAltar();
                    break;
            }
        }

        private void Patrol()
        {
            Vector2 direction = (_patrolTarget - (Vector2)transform.position).normalized;
            transform.Translate(direction * patrolSpeed * Time.deltaTime);

            if (Vector2.Distance(transform.position, _patrolTarget) < 0.5f)
            {
                _patrolTimer += Time.deltaTime;
                if (_patrolTimer >= patrolWaitTime)
                {
                    _patrolTarget = GetRandomPatrolPoint();
                    _patrolTimer = 0f;
                }
            }
        }

        private void Chase()
        {
            if (_player == null) return;

            Vector2 direction = (_player.position - transform.position).normalized;
            transform.Translate(direction * moveSpeed * Time.deltaTime);
        }

        private void Attack()
        {
            if (_player == null) return;
            if (_attackTimer > 0) return;

            var playerStats = _player.GetComponent<Player.PlayerStats>();
            if (playerStats != null)
            {
                _enemy.Attack(playerStats);
                _attackTimer = attackCooldown;
            }
        }

        /// <summary>
        /// 移动到祭坛位置
        /// </summary>
        private void MoveToAltar()
        {
            Transform altarTransform = GetAltarTransform();
            if (altarTransform == null) return;

            Vector2 direction = (altarTransform.position - transform.position).normalized;
            transform.Translate(direction * moveSpeed * Time.deltaTime);
        }

        /// <summary>
        /// 攻击祭坛
        /// </summary>
        private void AttackAltar()
        {
            if (_altarAttackTimer > 0) return;

            if (WaveDefenseManager.Instance != null)
            {
                WaveDefenseManager.Instance.DamageAltar(altarDamage);
                _altarAttackTimer = altarAttackCooldown;

                Debug.Log($"{_enemy.enemyName} 攻击了祭坛，造成 {altarDamage} 点伤害！");
            }
        }

        private Vector2 GetRandomPatrolPoint()
        {
            Vector2 randomOffset = Random.insideUnitCircle * patrolRadius;
            return _patrolCenter + randomOffset;
        }

        // 调试用：显示检测范围
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);

            if (canPatrol)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawWireSphere(_patrolCenter, patrolRadius);
            }

            // 祭坛检测范围
            if (canAttackAltar)
            {
                Gizmos.color = Color.magenta;
                Gizmos.DrawWireSphere(transform.position, altarDetectionRange);

                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(transform.position, altarAttackRange);
            }
        }
    }

    public enum AIState
    {
        Idle,
        Patrol,
        Chase,
        Attack,
        MoveToAltar,     // 移动到祭坛
        AttackAltar       // 攻击祭坛
    }
}
