using UnityEngine;
using DaotuGame.Enemy;

namespace DaotuGame.Player
{
    /// <summary>
    /// 玩家控制器 - 处理玩家移动、输入、攻击
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 5f;
        public float sprintMultiplier = 1.5f;

        [Header("Attack")]
        public float attackRange = 1.5f;
        public float attackCooldown = 0.5f;
        public LayerMask enemyLayer;
        private float _attackTimer;

        [Header("Components")]
        private Rigidbody2D _rb;
        private Animator _animator;
        private Vector2 _movement;
        private bool _isSprinting;
        private Vector2 _facingDirection = Vector2.right;

        [Header("References")]
        public PlayerStats Stats;
        public PlayerSkills Skills;

        protected void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
        }

        protected void Update()
        {
            HandleInput();
            UpdateAnimations();
            UpdateTimers();
        }

        protected void FixedUpdate()
        {
            Move();
        }

        private void HandleInput()
        {
            _movement.x = Input.GetAxisRaw("Horizontal");
            _movement.y = Input.GetAxisRaw("Vertical");
            _movement.Normalize();

            // 更新朝向
            if (_movement.sqrMagnitude > 0.1f)
            {
                _facingDirection = _movement;
            }

            _isSprinting = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

            // 普通攻击（空格或鼠标左键）
            if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) && _attackTimer <= 0f)
            {
                PerformAttack();
            }

            // 技能输入
            if (Input.GetKeyDown(KeyCode.J)) Skills.UseSkill(0); // 金
            if (Input.GetKeyDown(KeyCode.K)) Skills.UseSkill(1); // 木
            if (Input.GetKeyDown(KeyCode.L)) Skills.UseSkill(2); // 水
            if (Input.GetKeyDown(KeyCode.U)) Skills.UseSkill(3); // 火
            if (Input.GetKeyDown(KeyCode.I)) Skills.UseSkill(4); // 土
        }

        private void UpdateTimers()
        {
            if (_attackTimer > 0f)
            {
                _attackTimer -= Time.deltaTime;
            }
        }

        /// <summary>
        /// 执行普通攻击
        /// </summary>
        private void PerformAttack()
        {
            _attackTimer = attackCooldown;

            // 计算攻击方向
            Vector2 attackDirection = _facingDirection.normalized;

            // 检测攻击范围内的敌人
            Vector2 attackCenter = (Vector2)transform.position + attackDirection * (attackRange * 0.5f);
            Collider2D[] hits = Physics2D.OverlapCircleAll(attackCenter, attackRange * 0.5f, enemyLayer);

            foreach (var hit in hits)
            {
                EnemyBase enemy = hit.GetComponent<EnemyBase>();
                if (enemy != null && !enemy.isDead)
                {
                    // 计算伤害
                    int damage = Stats.physicalAttack;
                    enemy.TakeDamage(damage, FiveElement.Metal);
                    Debug.Log($"攻击 {enemy.enemyName}，造成 {damage} 点伤害");
                }
            }

            // TODO: 播放攻击动画/特效
        }

        /// <summary>
        /// 获取攻击方向（用于调试显示）
        /// </summary>
        public Vector2 GetFacingDirection() => _facingDirection;

        private void Move()
        {
            float speed = moveSpeed * (_isSprinting ? sprintMultiplier : 1f);
            _rb.velocity = _movement * speed;
        }

        private void UpdateAnimations()
        {
            if (_animator == null || _animator.runtimeAnimatorController == null) return;

            _animator.SetFloat("Speed", _movement.sqrMagnitude);
            _animator.SetFloat("Horizontal", _movement.x);
            _animator.SetFloat("Vertical", _movement.y);
        }

        public void DisableMovement()
        {
            _rb.velocity = Vector2.zero;
            enabled = false;
        }

        public void EnableMovement()
        {
            enabled = true;
        }
    }
}
