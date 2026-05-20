using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DaotuGame.Player;
using DaotuGame.Combat;
using DaotuGame.Map;

namespace DaotuGame.Enemy.Boss
{
    /// <summary>
    /// 光之族长Boss控制器
    /// 技能：
    /// 1. 圣光闪烁：瞬移到随机位置，释放3道光波（扇形攻击）
    /// 2. 光辉护盾：每15秒获得一个吸收100伤害的护盾
    /// 3. 召唤光之守卫：血量低于50%时召唤2个光之守卫
    /// </summary>
    public class LightBossController : BossController
    {
        [Header("光之族长技能")]
        public float holyBlinkInterval = 8f;         // 圣光闪烁间隔
        public float lightWaveDamage = 30f;          // 光波伤害
        public float lightWaveRange = 6f;            // 光波范围
        public int lightWaveCount = 3;               // 光波数量

        [Header("光辉护盾")]
        public float shieldInterval = 15f;           // 护盾间隔
        public int shieldAbsorbAmount = 100;         // 护盾吸收量

        [Header("召唤光之守卫")]
        public float summonThreshold = 0.5f;         // 召唤血量阈值（50%）
        public int summonCount = 2;                  // 召唤数量
        public GameObject lightGuardianPrefab;       // 光之守卫预制体
        public float summonCooldown = 30f;           // 召唤冷却

        [Header("光之特效")]
        public Color bossColor = new Color(1f, 0.85f, 0.2f);  // 金色
        public GameObject lightWavePrefab;           // 光波特效预制体
        public GameObject shieldEffectPrefab;        // 护盾特效预制体

        private float _holyBlinkTimer = 0f;
        private float _shieldTimer = 0f;
        private float _summonTimer = 0f;
        private bool _hasSummoned = false;
        private int _currentShield = 0;
        private SpriteRenderer _spriteRenderer;
        private EnemyBase _enemyBase;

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
            _holyBlinkTimer += Time.deltaTime;
            _shieldTimer += Time.deltaTime;
            _summonTimer += Time.deltaTime;

            // 执行技能
            if (_holyBlinkTimer >= holyBlinkInterval)
            {
                ExecuteHolyBlink();
                _holyBlinkTimer = 0f;
            }

            if (_shieldTimer >= shieldInterval)
            {
                ExecuteRadiantShield();
                _shieldTimer = 0f;
            }

            // 检查召唤条件
            CheckSummonCondition();
        }

        /// <summary>
        /// 执行圣光闪烁
        /// </summary>
        private void ExecuteHolyBlink()
        {
            // 瞬移到随机位置
            Vector2 randomOffset = Random.insideUnitCircle * 5f;
            Vector3 targetPosition = transform.position + new Vector3(randomOffset.x, randomOffset.y, 0f);
            transform.position = targetPosition;

            // 释放光波
            StartCoroutine(ReleaseLightWaves());

            // 闪烁特效
            PlayBlinkEffect();

            Debug.Log("[光之族长] 使用了圣光闪烁！");
        }

        /// <summary>
        /// 释放光波（扇形攻击）
        /// </summary>
        private IEnumerator ReleaseLightWaves()
        {
            float angleStep = 360f / lightWaveCount;

            for (int i = 0; i < lightWaveCount; i++)
            {
                float angle = i * angleStep;
                Vector2 direction = new Vector2(
                    Mathf.Cos(angle * Mathf.Deg2Rad),
                    Mathf.Sin(angle * Mathf.Deg2Rad)
                );

                // 创建光波
                CreateLightWave(direction);

                yield return new WaitForSeconds(0.1f);
            }
        }

        /// <summary>
        /// 创建光波
        /// </summary>
        private void CreateLightWave(Vector2 direction)
        {
            if (lightWavePrefab != null)
            {
                GameObject wave = Instantiate(lightWavePrefab, transform.position, Quaternion.identity);
                var projectile = wave.GetComponent<Projectile>();
                if (projectile != null)
                {
                    projectile.Initialize(direction, Mathf.RoundToInt(lightWaveDamage), FiveElement.Metal);
                }
            }
            else
            {
                // 射线检测模拟光波
                RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, direction, lightWaveRange, LayerMask.GetMask("Player"));
                foreach (var hit in hits)
                {
                    if (hit.collider.CompareTag("Player"))
                    {
                        var playerStats = hit.collider.GetComponent<PlayerStats>();
                        if (playerStats != null)
                        {
                            playerStats.TakeDamage(Mathf.RoundToInt(lightWaveDamage));
                        }
                    }
                }
            }

            // 绘制光波线
            Debug.DrawRay(transform.position, direction * lightWaveRange, Color.yellow, 0.5f);
        }

        /// <summary>
        /// 执行光辉护盾
        /// </summary>
        private void ExecuteRadiantShield()
        {
            _currentShield = shieldAbsorbAmount;

            // 护盾特效
            if (shieldEffectPrefab != null)
            {
                GameObject shield = Instantiate(shieldEffectPrefab, transform.position, Quaternion.identity);
                shield.transform.SetParent(transform);
                Destroy(shield, shieldInterval);
            }

            // 视觉反馈
            if (_spriteRenderer != null)
            {
                StartCoroutine(FlashColor(Color.white, 0.3f));
            }

            Debug.Log($"[光之族长] 获得了光辉护盾，可吸收{shieldAbsorbAmount}伤害！");
        }

        /// <summary>
        /// 检查召唤条件
        /// </summary>
        private void CheckSummonCondition()
        {
            if (_hasSummoned) return;
            if (_summonTimer < summonCooldown) return;

            float healthPercent = (float)_enemyBase.currentHealth / _enemyBase.maxHealth;
            if (healthPercent <= summonThreshold)
            {
                SummonLightGuardians();
                _hasSummoned = true;
            }
        }

        /// <summary>
        /// 召唤光之守卫
        /// </summary>
        private void SummonLightGuardians()
        {
            for (int i = 0; i < summonCount; i++)
            {
                float angle = (360f / summonCount) * i;
                Vector2 offset = new Vector2(
                    Mathf.Cos(angle * Mathf.Deg2Rad) * 3f,
                    Mathf.Sin(angle * Mathf.Deg2Rad) * 3f
                );
                Vector3 spawnPosition = transform.position + new Vector3(offset.x, offset.y, 0f);

                if (lightGuardianPrefab != null)
                {
                    Instantiate(lightGuardianPrefab, spawnPosition, Quaternion.identity);
                }
                else
                {
                    // 创建简化版守卫
                    CreateSimpleGuardian(spawnPosition);
                }
            }

            Debug.Log($"[光之族长] 召唤了{summonCount}个光之守卫！");
        }

        /// <summary>
        /// 创建简化版光之守卫
        /// </summary>
        private void CreateSimpleGuardian(Vector3 position)
        {
            GameObject guardian = new GameObject("LightGuardian_Summoned");
            guardian.transform.position = position;

            // 添加SpriteRenderer
            SpriteRenderer sr = guardian.AddComponent<SpriteRenderer>();
            sr.color = new Color(1f, 0.9f, 0.5f, 0.8f);

            // 添加碰撞体
            CircleCollider2D col = guardian.AddComponent<CircleCollider2D>();
            col.radius = 0.4f;

            // 添加EnemyBase
            EnemyBase enemyBase = guardian.AddComponent<EnemyBase>();
            enemyBase.maxHealth = 70;
            enemyBase.currentHealth = 70;
            enemyBase.attack = 12;
            enemyBase.enemyName = "光之守卫（召唤）";
        }

        /// <summary>
        /// 播放闪烁特效
        /// </summary>
        private void PlayBlinkEffect()
        {
            if (_spriteRenderer != null)
            {
                StartCoroutine(FlashColor(Color.white, 0.2f));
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
            _spriteRenderer.color = bossColor;
        }

        /// <summary>
        /// 重写受伤方法，处理护盾
        /// </summary>
        public void TakeDamageWithShield(int damage, FiveElement element)
        {
            // 先扣除护盾
            if (_currentShield > 0)
            {
                if (damage <= _currentShield)
                {
                    _currentShield -= damage;
                    Debug.Log($"[光之族长] 护盾吸收了{damage}伤害，剩余护盾：{_currentShield}");
                    return;
                }
                else
                {
                    damage -= _currentShield;
                    _currentShield = 0;
                    Debug.Log($"[光之族长] 护盾被打破，剩余伤害：{damage}");
                }
            }

            // 护盾吸收完后，正常受伤
            _enemyBase.TakeDamage(damage, element);
        }

        // 调试用：显示技能范围
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.85f, 0.2f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, lightWaveRange);
        }
    }
}
