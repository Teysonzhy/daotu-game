using UnityEngine;
using DaotuGame.Stats;

namespace DaotuGame.Combat
{
    /// <summary>
    /// 投射物基类 - 技能/攻击的飞行道具
    /// 支持直线飞行、追踪、爆炸等效果
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        [Header("基础配置")]
        public float speed = 10f;             // 飞行速度
        public float lifetime = 3f;           // 存在时间
        public int damage = 10;               // 基础伤害
        public FiveElement element = FiveElement.Metal; // 五行属性

        [Header("飞行配置")]
        public bool homing = false;           // 是否追踪目标
        public float turnSpeed = 5f;          // 追踪转向速度
        public Transform target;              // 追踪目标

        [Header("爆炸效果")]
        public bool explode = false;          // 是否爆炸
        public float explosionRadius = 2f;    // 爆炸范围
        public LayerMask hitMask;             // 碰撞层级

        [Header("特效")]
        public GameObject hitEffectPrefab;    // 击中特效
        public GameObject explodeEffectPrefab; // 爆炸特效

        // 状态
        private Rigidbody2D _rb;
        private bool _hasHit = false;

        protected void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        protected void Start()
        {
            // 设置初始速度
            if (_rb != null && !homing)
            {
                _rb.velocity = transform.right * speed;
            }

            // 自动销毁
            Destroy(gameObject, lifetime);
        }

        protected void Update()
        {
            if (homing && target != null)
            {
                // 追踪目标
                Vector2 direction = (target.position - transform.position).normalized;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 0, angle), turnSpeed * Time.deltaTime);

                if (_rb != null)
                {
                    _rb.velocity = transform.right * speed;
                }
            }
        }

        protected void OnCollisionEnter2D(Collision2D collision)
        {
            if (_hasHit) return;

            // 检测是否击中敌人
            Enemy.EnemyBase enemy = collision.gameObject.GetComponent<Enemy.EnemyBase>();
            if (enemy != null)
            {
                HitEnemy(enemy, collision.contacts[0].point);
            }
            else
            {
                // 击中其他物体
                HitObstacle(collision.contacts[0].point, collision.normal);
            }
        }

        protected void OnTriggerEnter2D(Collider2D other)
        {
            if (_hasHit) return;

            // 检测是否击中敌人
            Enemy.EnemyBase enemy = other.GetComponent<Enemy.EnemyBase>();
            if (enemy != null)
            {
                HitEnemy(enemy, transform.position);
            }
        }

        /// <summary>
        /// 击中敌人
        /// </summary>
        private void HitEnemy(Enemy.EnemyBase enemy, Vector2 hitPoint)
        {
            _hasHit = true;

            // 计算五行克制
            int finalDamage = CalculateDamage(enemy);

            // 应用伤害
            enemy.TakeDamage(finalDamage, element);

            Debug.Log($"[投射物] 击中 {enemy.enemyName}, 伤害：{finalDamage}");

            // 生成击中特效
            SpawnHitEffect(hitPoint);

            // 如果需要爆炸
            if (explode)
            {
                Explode(hitPoint);
            }

            // 销毁投射物
            Destroy(gameObject);
        }

        /// <summary>
        /// 击中障碍物
        /// </summary>
        private void HitObstacle(Vector2 hitPoint, Vector2 normal)
        {
            _hasHit = true;

            // 生成击中特效
            SpawnHitEffect(hitPoint);

            // 如果需要爆炸
            if (explode)
            {
                Explode(hitPoint);
            }

            // 销毁投射物
            Destroy(gameObject);
        }

        /// <summary>
        /// 计算伤害（含五行克制）
        /// </summary>
        private int CalculateDamage(Enemy.EnemyBase enemy)
        {
            float multiplier = 1.0f;

            // 五行克制：攻击属性克制敌人弱点时 1.5x 伤害
            if (IsElementStrongAgainst(element, enemy.weakness))
            {
                multiplier = 1.5f;
            }

            return Mathf.RoundToInt(damage * multiplier);
        }

        /// <summary>
        /// 判断五行是否克制
        /// 金克木、木克土、土克水、水克火、火克金
        /// </summary>
        private bool IsElementStrongAgainst(FiveElement attack, FiveElement defense)
        {
            return (attack == FiveElement.Metal && defense == FiveElement.Wood) ||
                   (attack == FiveElement.Wood && defense == FiveElement.Earth) ||
                   (attack == FiveElement.Earth && defense == FiveElement.Water) ||
                   (attack == FiveElement.Water && defense == FiveElement.Fire) ||
                   (attack == FiveElement.Fire && defense == FiveElement.Metal);
        }

        /// <summary>
        /// 生成击中特效
        /// </summary>
        private void SpawnHitEffect(Vector2 position)
        {
            if (hitEffectPrefab != null)
            {
                Instantiate(hitEffectPrefab, position, Quaternion.identity);
            }
        }

        /// <summary>
        /// 爆炸效果
        /// </summary>
        private void Explode(Vector2 position)
        {
            // 生成爆炸特效
            if (explodeEffectPrefab != null)
            {
                Instantiate(explodeEffectPrefab, position, Quaternion.identity);
            }

            // 范围伤害
            Collider2D[] hits = Physics2D.OverlapCircleAll(position, explosionRadius, hitMask);
            foreach (Collider2D hit in hits)
            {
                Enemy.EnemyBase enemy = hit.GetComponent<Enemy.EnemyBase>();
                if (enemy != null)
                {
                    // 距离越远伤害越低
                    float distance = Vector2.Distance(position, hit.transform.position);
                    float damageMultiplier = 1f - (distance / explosionRadius);
                    int explosionDamage = Mathf.RoundToInt(damage * damageMultiplier);
                    enemy.TakeDamage(explosionDamage, element);
                }
            }
        }

        /// <summary>
        /// 设置投射物目标（追踪用）
        /// </summary>
        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            homing = true;
        }

        /// <summary>
        /// 设置投射物方向
        /// </summary>
        public void SetDirection(Vector2 direction)
        {
            transform.right = direction;
            if (_rb != null && !homing)
            {
                _rb.velocity = direction * speed;
            }
        }
    }
}
