using UnityEngine;
using DaotuGame.Player;

namespace DaotuGame.Combat
{
    /// <summary>
    /// 投射物 - 技能弹道，直线飞行并造成伤害
    /// 由技能系统生成，命中目标后造成伤害并销毁
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Projectile : MonoBehaviour
    {
        [Header("伤害参数")]
        public int damage = 10;              // 基础伤害
        public FiveElement element;          // 伤害属性（五行）

        [Header("飞行参数")]
        public float speed = 10f;            // 飞行速度
        public float lifetime = 3f;          // 最大存活时间（秒）

        [Header("目标设置")]
        public string targetTag = "Enemy";   // 目标标签

        [Header("组件")]
        private Rigidbody2D _rb;

        [Header("状态")]
        private float _elapsedTime = 0f;     // 已存活时间
        private Vector2 _direction = Vector2.right; // 飞行方向

        protected void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        /// <summary>
        /// 初始化投射物
        /// </summary>
        /// <param name="dir">飞行方向（单位向量）</param>
        /// <param name="dmg">伤害值</param>
        /// <param name="elem">五行属性</param>
        public void Initialize(Vector2 dir, int dmg, FiveElement elem)
        {
            _direction = dir.normalized;
            damage = dmg;
            element = elem;
        }

        protected void Update()
        {
            // 直线移动
            _rb.velocity = _direction * speed;

            // 累计存活时间
            _elapsedTime += Time.deltaTime;
            if (_elapsedTime >= lifetime)
            {
                Destroy(gameObject);
            }
        }

        protected void OnTriggerEnter2D(Collider2D other)
        {
            // 检测是否命中目标
            if (other.CompareTag(targetTag))
            {
                // 对目标造成伤害
                var enemy = other.GetComponent<DaotuGame.Enemy.EnemyBase>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage, element);
                }

                // 命中后销毁投射物
                Destroy(gameObject);
            }
        }
    }
}
