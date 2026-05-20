using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DaotuGame.Player;
using DaotuGame.Combat;
using DaotuGame.Map;

namespace DaotuGame.Enemy.Boss
{
    /// <summary>
    /// 暗影之主Boss控制器
    /// 技能：
    /// 1. 暗影分身：创建2个分身，分身继承30%属性
    /// 2. 暗影突袭：隐身3秒后瞬移到玩家背后攻击
    /// 3. 黑暗领域：血量低于50%时，降低玩家视野范围
    /// </summary>
    public class ShadowBossController : BossController
    {
        [Header("暗影分身")]
        public float cloneInterval = 20f;            // 分身间隔
        public int cloneCount = 2;                   // 分身数量
        public float cloneHealthPercent = 0.3f;      // 分身生命比例
        public float cloneAttackPercent = 0.4f;      // 分身攻击比例
        public GameObject shadowClonePrefab;         // 分身预制体

        [Header("暗影突袭")]
        public float shadowAssaultInterval = 12f;    // 突袭间隔
        public float stealthDuration = 3f;           // 隐身持续时间
        public float teleportDistance = 2f;          // 瞬移距离（玩家背后）
        public int assaultDamage = 50;               // 突袭伤害

        [Header("黑暗领域")]
        public float darknessThreshold = 0.5f;       // 黑暗领域触发阈值（50%）
        public float visionReduction = 0.5f;         // 视野降低比例（50%）
        public float darknessDuration = 10f;         // 黑暗领域持续时间

        [Header("暗之特效")]
        public Color bossColor = new Color(0.1f, 0.1f, 0.1f);  // 黑色
        public Color stealthColor = new Color(0.1f, 0.1f, 0.1f, 0.2f);  // 隐身颜色
        public GameObject cloneEffectPrefab;         // 分身特效预制体
        public GameObject darknessZonePrefab;        // 黑暗领域特效预制体

        private float _cloneTimer = 0f;
        private float _assaultTimer = 0f;
        private float _darknessTimer = 0f;
        private bool _isDarknessActive = false;
        private bool _isStealthed = false;
        private float _stealthTimer = 0f;
        private SpriteRenderer _spriteRenderer;
        private EnemyBase _enemyBase;
        private List<GameObject> _activeClones = new List<GameObject>();

        protected new void Awake()
        {
            base.Awake();
            _enemyBase = GetComponent<EnemyBase>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = bossColor;
            }
        }

        protected new void Update()
        {
            base.Update();

            if (_enemyBase == null || _enemyBase.isDead) return;

            // 更新技能计时器
            _cloneTimer += Time.deltaTime;
            _assaultTimer += Time.deltaTime;

            // 处理隐身状态
            if (_isStealthed)
            {
                _stealthTimer -= Time.deltaTime;
                if (_stealthTimer <= 0)
                {
                    ExecuteShadowAssault();
                }
            }

            // 执行暗影分身
            if (_cloneTimer >= cloneInterval)
            {
                SpawnShadowClones();
                _cloneTimer = 0f;
            }

            // 执行暗影突袭
            if (_assaultTimer >= shadowAssaultInterval && !_isStealthed)
            {
                StartShadowAssault();
                _assaultTimer = 0f;
            }

            // 检查并执行黑暗领域
            CheckAndExecuteDarkness();
        }

        /// <summary>
        /// 生成暗影分身
        /// </summary>
        private void SpawnShadowClones()
        {
            // 清理已死亡的分身
            _activeClones.RemoveAll(clone => clone == null);

            for (int i = 0; i < cloneCount; i++)
            {
                float angle = (360f / cloneCount) * i;
                Vector2 offset = new Vector2(
                    Mathf.Cos(angle * Mathf.Deg2Rad) * 3f,
                    Mathf.Sin(angle * Mathf.Deg2Rad) * 3f
                );
                Vector3 spawnPosition = transform.position + new Vector3(offset.x, offset.y, 0f);

                GameObject clone;
                if (shadowClonePrefab != null)
                {
                    clone = Instantiate(shadowClonePrefab, spawnPosition, Quaternion.identity);
                }
                else
                {
                    clone = CreateSimpleClone(spawnPosition);
                }

                // 配置分身属性
                var enemyBase = clone.GetComponent<EnemyBase>();
                if (enemyBase != null)
                {
                    enemyBase.maxHealth = Mathf.RoundToInt(_enemyBase.maxHealth * cloneHealthPercent);
                    enemyBase.currentHealth = enemyBase.maxHealth;
                    enemyBase.attack = Mathf.RoundToInt(_enemyBase.attack * cloneAttackPercent);
                    enemyBase.enemyName = "暗影分身";
                }

                _activeClones.Add(clone);

                // 分身特效
                if (cloneEffectPrefab != null)
                {
                    GameObject effect = Instantiate(cloneEffectPrefab, spawnPosition, Quaternion.identity);
                    Destroy(effect, 2f);
                }
            }

            // 视觉反馈
            if (_spriteRenderer != null)
            {
                StartCoroutine(FlashColor(Color.gray, 0.3f));
            }

            Debug.Log($"[暗影之主] 生成了{cloneCount}个暗影分身！");
        }

        /// <summary>
        /// 创建简化版分身
        /// </summary>
        private GameObject CreateSimpleClone(Vector3 position)
        {
            GameObject clone = new GameObject("ShadowClone_Boss");
            clone.transform.position = position;

            // 添加SpriteRenderer
            SpriteRenderer sr = clone.AddComponent<SpriteRenderer>();
            if (_spriteRenderer != null && _spriteRenderer.sprite != null)
            {
                sr.sprite = _spriteRenderer.sprite;
            }
            sr.color = new Color(0.1f, 0.1f, 0.1f, 0.7f);

            // 添加碰撞体
            CircleCollider2D col = clone.AddComponent<CircleCollider2D>();
            col.radius = 0.4f;

            // 添加EnemyBase
            EnemyBase enemyBase = clone.AddComponent<EnemyBase>();
            enemyBase.maxHealth = Mathf.RoundToInt(_enemyBase.maxHealth * cloneHealthPercent);
            enemyBase.currentHealth = enemyBase.maxHealth;
            enemyBase.attack = Mathf.RoundToInt(_enemyBase.attack * cloneAttackPercent);
            enemyBase.enemyName = "暗影分身";

            // 添加AI（ShadowMonsterAI将在后期实现）
            EnemyAI ai = clone.AddComponent<EnemyAI>();

            return clone;
        }

        /// <summary>
        /// 开始暗影突袭
        /// </summary>
        private void StartShadowAssault()
        {
            _isStealthed = true;
            _stealthTimer = stealthDuration;

            // 隐身效果
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = stealthColor;
            }

            Debug.Log("[暗影之主] 进入隐身状态，准备暗影突袭！");
        }

        /// <summary>
        /// 执行暗影突袭
        /// </summary>
        private void ExecuteShadowAssault()
        {
            _isStealthed = false;

            // 寻找玩家
            var player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                // 瞬移到玩家背后
                Vector2 playerDirection = player.transform.right;
                Vector3 targetPosition = player.transform.position - new Vector3(playerDirection.x, playerDirection.y, 0f) * teleportDistance;
                transform.position = targetPosition;

                // 现身并攻击
                if (_spriteRenderer != null)
                {
                    _spriteRenderer.color = bossColor;
                    StartCoroutine(FlashColor(Color.red, 0.2f));
                }

                // 造成伤害
                var playerStats = player.GetComponent<PlayerStats>();
                if (playerStats != null)
                {
                    playerStats.TakeDamage(assaultDamage);
                }

                Debug.Log($"[暗影之主] 暗影突袭！造成{assaultDamage}伤害！");
            }
            else
            {
                // 如果没有找到玩家，恢复正常状态
                if (_spriteRenderer != null)
                {
                    _spriteRenderer.color = bossColor;
                }
            }
        }

        /// <summary>
        /// 检查并执行黑暗领域
        /// </summary>
        private void CheckAndExecuteDarkness()
        {
            float healthPercent = (float)_enemyBase.currentHealth / _enemyBase.maxHealth;

            // 激活黑暗领域
            if (healthPercent <= darknessThreshold && !_isDarknessActive)
            {
                _isDarknessActive = true;
                ActivateDarknessZone();
                Debug.Log("[暗影之主] 激活了黑暗领域！");
            }

            // 更新黑暗领域
            if (_isDarknessActive)
            {
                _darknessTimer += Time.deltaTime;
                if (_darknessTimer >= darknessDuration)
                {
                    DeactivateDarknessZone();
                    _isDarknessActive = false;
                    _darknessTimer = 0f;
                    Debug.Log("[暗影之主] 黑暗领域结束！");
                }
            }
        }

        /// <summary>
        /// 激活黑暗领域
        /// </summary>
        private void ActivateDarknessZone()
        {
            // 特效
            if (darknessZonePrefab != null)
            {
                GameObject zone = Instantiate(darknessZonePrefab, transform.position, Quaternion.identity);
                zone.transform.SetParent(transform);
                Destroy(zone, darknessDuration);
            }

            // 降低玩家视野
            var player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                // 这里可以调用玩家的视野降低方法
                // player.ReduceVision(visionReduction, darknessDuration);
            }

            // 视觉反馈
            if (_spriteRenderer != null)
            {
                StartCoroutine(FlashColor(Color.black, 0.5f));
            }
        }

        /// <summary>
        /// 关闭黑暗领域
        /// </summary>
        private void DeactivateDarknessZone()
        {
            // 恢复玩家视野
            var player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                // 这里可以调用玩家的视野恢复方法
                // player.RestoreVision();
            }
        }

        /// <summary>
        /// 颜色闪烁协程
        /// </summary>
        private IEnumerator FlashColor(Color flashColor, float duration)
        {
            if (_spriteRenderer == null) yield break;

            _spriteRenderer.color = flashColor;
            yield return new WaitForSeconds(duration);
            _spriteRenderer.color = _isStealthed ? stealthColor : bossColor;
        }

        /// <summary>
        /// 获取当前活跃的分身数量
        /// </summary>
        public int GetActiveCloneCount()
        {
            _activeClones.RemoveAll(clone => clone == null);
            return _activeClones.Count;
        }

        // 调试用：显示技能范围
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.1f, 0.1f, 0.1f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, 5f);
        }
    }
}
