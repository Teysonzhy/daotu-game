using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DaotuGame.Player;
using DaotuGame.Combat;
using DaotuGame.Map;

namespace DaotuGame.Enemy.Boss
{
    /// <summary>
    /// 冰盾之主Boss控制器
    /// 技能：
    /// 1. 冰霜新星：范围冰冻，减速80%持续4秒
    /// 2. 冰盾：每20秒获得冰盾，吸收伤害并反弹20%
    /// 3. 召唤冰之法师：血量低于50%时召唤2个冰之法师
    /// </summary>
    public class IceBossController : BossController
    {
        [Header("冰盾之主技能")]
        public float frostNovaInterval = 10f;        // 冰霜新星间隔
        public float frostNovaRadius = 5f;           // 冰霜新星范围
        public float frostNovaSlowAmount = 0.8f;     // 减速比例（80%）
        public float frostNovaDuration = 4f;         // 冰冻持续时间
        public int frostNovaDamage = 25;             // 冰霜新星伤害

        [Header("冰盾")]
        public float iceShieldInterval = 20f;        // 冰盾间隔
        public int iceShieldAbsorbAmount = 150;      // 冰盾吸收量
        public float damageReflectPercent = 0.2f;    // 伤害反弹比例（20%）

        [Header("召唤冰之法师")]
        public float summonThreshold = 0.5f;         // 召唤血量阈值（50%）
        public int summonCount = 2;                  // 召唤数量
        public GameObject iceMagePrefab;             // 冰之法师预制体
        public float summonCooldown = 30f;           // 召唤冷却

        [Header("冰之特效")]
        public Color bossColor = new Color(0.3f, 0.7f, 1f);  // 青色
        public GameObject frostNovaPrefab;           // 冰霜新星特效预制体
        public GameObject iceShieldEffectPrefab;     // 冰盾特效预制体

        private float _frostNovaTimer = 0f;
        private float _iceShieldTimer = 0f;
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
            _frostNovaTimer += Time.deltaTime;
            _iceShieldTimer += Time.deltaTime;
            _summonTimer += Time.deltaTime;

            // 执行技能
            if (_frostNovaTimer >= frostNovaInterval)
            {
                ExecuteFrostNova();
                _frostNovaTimer = 0f;
            }

            if (_iceShieldTimer >= iceShieldInterval)
            {
                ExecuteIceShield();
                _iceShieldTimer = 0f;
            }

            // 检查召唤条件
            CheckSummonCondition();
        }

        /// <summary>
        /// 执行冰霜新星
        /// </summary>
        private void ExecuteFrostNova()
        {
            // 播放特效
            if (frostNovaPrefab != null)
            {
                GameObject nova = Instantiate(frostNovaPrefab, transform.position, Quaternion.identity);
                Destroy(nova, 2f);
            }

            // 视觉反馈
            if (_spriteRenderer != null)
            {
                StartCoroutine(FlashColor(Color.cyan, 0.5f));
            }

            // 检测范围内玩家
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, frostNovaRadius, LayerMask.GetMask("Player"));
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    var playerStats = hit.GetComponent<PlayerStats>();
                    var playerController = hit.GetComponent<PlayerController>();

                    // 造成伤害
                    if (playerStats != null)
                    {
                        playerStats.TakeDamage(frostNovaDamage);
                    }

                    // 施加冰冻减速（通过PlayerController的moveSpeed）
                    if (playerController != null)
                    {
                        playerController.moveSpeed *= (1f - frostNovaSlowAmount);
                    }
                }
            }

            Debug.Log($"[冰盾之主] 释放了冰霜新星！范围内玩家被减速{frostNovaSlowAmount * 100}%");
        }

        /// <summary>
        /// 执行冰盾
        /// </summary>
        private void ExecuteIceShield()
        {
            _currentShield = iceShieldAbsorbAmount;

            // 护盾特效
            if (iceShieldEffectPrefab != null)
            {
                GameObject shield = Instantiate(iceShieldEffectPrefab, transform.position, Quaternion.identity);
                shield.transform.SetParent(transform);
                Destroy(shield, iceShieldInterval);
            }

            // 视觉反馈
            if (_spriteRenderer != null)
            {
                StartCoroutine(FlashColor(Color.blue, 0.3f));
            }

            Debug.Log($"[冰盾之主] 获得了冰盾，可吸收{iceShieldAbsorbAmount}伤害并反弹{damageReflectPercent * 100}%！");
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
                SummonIceMages();
                _hasSummoned = true;
            }
        }

        /// <summary>
        /// 召唤冰之法师
        /// </summary>
        private void SummonIceMages()
        {
            for (int i = 0; i < summonCount; i++)
            {
                float angle = (360f / summonCount) * i + 45f; // 偏移角度
                Vector2 offset = new Vector2(
                    Mathf.Cos(angle * Mathf.Deg2Rad) * 4f,
                    Mathf.Sin(angle * Mathf.Deg2Rad) * 4f
                );
                Vector3 spawnPosition = transform.position + new Vector3(offset.x, offset.y, 0f);

                if (iceMagePrefab != null)
                {
                    Instantiate(iceMagePrefab, spawnPosition, Quaternion.identity);
                }
                else
                {
                    // 创建简化版法师
                    CreateSimpleMage(spawnPosition);
                }
            }

            Debug.Log($"[冰盾之主] 召唤了{summonCount}个冰之法师！");
        }

        /// <summary>
        /// 创建简化版冰之法师
        /// </summary>
        private void CreateSimpleMage(Vector3 position)
        {
            GameObject mage = new GameObject("IceMage_Summoned");
            mage.transform.position = position;

            // 添加SpriteRenderer
            SpriteRenderer sr = mage.AddComponent<SpriteRenderer>();
            sr.color = new Color(0.4f, 0.8f, 1f, 0.9f);

            // 添加碰撞体
            CircleCollider2D col = mage.AddComponent<CircleCollider2D>();
            col.radius = 0.4f;

            // 添加EnemyBase
            EnemyBase enemyBase = mage.AddComponent<EnemyBase>();
            enemyBase.maxHealth = 40;
            enemyBase.currentHealth = 40;
            enemyBase.attack = 18;
            enemyBase.enemyName = "冰之法师（召唤）";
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
        /// 处理带有冰盾的受伤
        /// </summary>
        public void TakeDamageWithIceShield(int damage, FiveElement element, PlayerStats attacker)
        {
            // 先扣除护盾
            if (_currentShield > 0)
            {
                int absorbedDamage = Mathf.Min(damage, _currentShield);
                _currentShield -= absorbedDamage;
                damage -= absorbedDamage;

                // 反弹伤害
                if (attacker != null)
                {
                    int reflectDamage = Mathf.RoundToInt(absorbedDamage * damageReflectPercent);
                    attacker.TakeDamage(reflectDamage);
                    Debug.Log($"[冰盾之主] 冰盾反弹了{reflectDamage}伤害！");
                }

                if (_currentShield <= 0)
                {
                    Debug.Log("[冰盾之主] 冰盾被打破！");
                }
                else
                {
                    Debug.Log($"[冰盾之主] 冰盾吸收了{absorbedDamage}伤害，剩余护盾：{_currentShield}");
                }

                if (damage <= 0) return;
            }

            // 护盾吸收完后，正常受伤
            _enemyBase.TakeDamage(damage, element);
        }

        // 调试用：显示技能范围
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.3f, 0.7f, 1f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, frostNovaRadius);
        }
    }
}
