using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DaotuGame.Player;
using DaotuGame.Combat;
using DaotuGame.Map;

namespace DaotuGame.Enemy.Boss
{
    /// <summary>
    /// 雷霆之主Boss控制器
    /// 技能：
    /// 1. 雷霆万钧：召唤5道闪电随机劈下（有预警圈）
    /// 2. 连锁闪电：攻击时连锁到附近2个目标
    /// 3. 雷暴领域：血量低于50%时，全场随机落雷
    /// </summary>
    public class ThunderBossController : BossController
    {
        [Header("雷霆万钧")]
        public float thunderStrikeInterval = 8f;     // 雷霆万钧间隔
        public int thunderStrikeCount = 5;           // 闪电数量
        public float thunderStrikeRadius = 8f;       // 闪电落点范围
        public int thunderStrikeDamage = 40;         // 闪电伤害
        public float warningDuration = 0.8f;         // 预警时间

        [Header("连锁闪电")]
        public float chainRadius = 4f;               // 连锁范围
        public int chainCount = 2;                   // 连锁目标数
        public float chainDamageMultiplier = 0.7f;   // 连锁伤害倍率

        [Header("雷暴领域")]
        public float thunderstormThreshold = 0.5f;   // 雷暴领域触发阈值（50%）
        public float thunderstormInterval = 3f;      // 落雷间隔
        public float thunderstormRadius = 12f;       // 雷暴领域范围
        public int thunderstormDamage = 25;          // 落雷伤害

        [Header("雷之特效")]
        public Color bossColor = new Color(0.7f, 0.3f, 1f);  // 紫色
        public GameObject lightningWarningPrefab;    // 闪电预警预制体
        public GameObject lightningEffectPrefab;     // 闪电特效预制体
        public GameObject thunderstormZonePrefab;    // 雷暴领域特效预制体

        private float _thunderStrikeTimer = 0f;
        private float _thunderstormTimer = 0f;
        private bool _isThunderstormActive = false;
        private SpriteRenderer _spriteRenderer;
        private EnemyBase _enemyBase;
        private List<Vector2> _pendingStrikes = new List<Vector2>();
        private float _warningTimer = 0f;
        private bool _isWarning = false;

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
            _thunderStrikeTimer += Time.deltaTime;

            // 处理预警
            if (_isWarning)
            {
                _warningTimer -= Time.deltaTime;
                if (_warningTimer <= 0)
                {
                    ExecuteThunderStrikes();
                }
            }

            // 执行雷霆万钧
            if (_thunderStrikeTimer >= thunderStrikeInterval && !_isWarning)
            {
                StartThunderStrikeWarning();
                _thunderStrikeTimer = 0f;
            }

            // 检查并执行雷暴领域
            CheckAndExecuteThunderstorm();
        }

        /// <summary>
        /// 开始雷霆万钧预警
        /// </summary>
        private void StartThunderStrikeWarning()
        {
            _isWarning = true;
            _warningTimer = warningDuration;
            _pendingStrikes.Clear();

            // 生成随机落点
            for (int i = 0; i < thunderStrikeCount; i++)
            {
                Vector2 randomOffset = Random.insideUnitCircle * thunderStrikeRadius;
                Vector2 strikePosition = (Vector2)transform.position + randomOffset;
                _pendingStrikes.Add(strikePosition);

                // 显示预警
                ShowWarningCircle(strikePosition);
            }

            // 视觉反馈
            if (_spriteRenderer != null)
            {
                StartCoroutine(FlashColor(Color.yellow, warningDuration));
            }

            Debug.Log("[雷霆之主] 雷霆万钧预警！");
        }

        /// <summary>
        /// 执行雷霆万钧
        /// </summary>
        private void ExecuteThunderStrikes()
        {
            _isWarning = false;

            foreach (var position in _pendingStrikes)
            {
                // 造成伤害
                ApplyLightningDamage(position, thunderStrikeDamage);

                // 播放特效
                PlayLightningEffect(position);
            }

            // 屏幕震动效果
            // CameraShake.Instance?.Shake(0.2f, 0.3f);

            Debug.Log($"[雷霆之主] 释放了雷霆万钧！{thunderStrikeCount}道闪电劈下！");
        }

        /// <summary>
        /// 检查并执行雷暴领域
        /// </summary>
        private void CheckAndExecuteThunderstorm()
        {
            float healthPercent = (float)_enemyBase.currentHealth / _enemyBase.maxHealth;

            // 激活雷暴领域
            if (healthPercent <= thunderstormThreshold && !_isThunderstormActive)
            {
                _isThunderstormActive = true;
                ActivateThunderstormZone();
                Debug.Log("[雷霆之主] 激活了雷暴领域！");
            }

            // 执行雷暴领域落雷
            if (_isThunderstormActive)
            {
                _thunderstormTimer += Time.deltaTime;
                if (_thunderstormTimer >= thunderstormInterval)
                {
                    ExecuteThunderstormStrike();
                    _thunderstormTimer = 0f;
                }
            }
        }

        /// <summary>
        /// 激活雷暴领域特效
        /// </summary>
        private void ActivateThunderstormZone()
        {
            if (thunderstormZonePrefab != null)
            {
                GameObject zone = Instantiate(thunderstormZonePrefab, transform.position, Quaternion.identity);
                zone.transform.SetParent(transform);
            }

            // 视觉反馈
            if (_spriteRenderer != null)
            {
                StartCoroutine(FlashColor(Color.magenta, 1f));
            }
        }

        /// <summary>
        /// 执行雷暴领域落雷
        /// </summary>
        private void ExecuteThunderstormStrike()
        {
            // 随机位置落雷
            Vector2 randomOffset = Random.insideUnitCircle * thunderstormRadius;
            Vector2 strikePosition = (Vector2)transform.position + randomOffset;

            // 短暂预警
            ShowWarningCircle(strikePosition, 0.3f);

            // 延迟后造成伤害
            StartCoroutine(DelayedLightningStrike(strikePosition, 0.3f));
        }

        /// <summary>
        /// 延迟落雷
        /// </summary>
        private IEnumerator DelayedLightningStrike(Vector2 position, float delay)
        {
            yield return new WaitForSeconds(delay);

            ApplyLightningDamage(position, thunderstormDamage);
            PlayLightningEffect(position);
        }

        /// <summary>
        /// 应用闪电伤害
        /// </summary>
        private void ApplyLightningDamage(Vector2 position, int damage)
        {
            // 检测范围内的玩家
            Collider2D[] hits = Physics2D.OverlapCircleAll(position, 0.8f, LayerMask.GetMask("Player"));
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    var playerStats = hit.GetComponent<PlayerStats>();
                    if (playerStats != null)
                    {
                        playerStats.TakeDamage(damage);
                        Debug.Log($"[雷霆之主] 闪电击中玩家，造成{damage}伤害！");
                    }
                }
            }
        }

        /// <summary>
        /// 执行连锁闪电（在普通攻击时调用）
        /// </summary>
        public void ExecuteChainLightning(Vector2 originPosition, int baseDamage)
        {
            // 查找范围内的其他目标
            Collider2D[] potentialTargets = Physics2D.OverlapCircleAll(originPosition, chainRadius, LayerMask.GetMask("Player"));

            int chainsRemaining = chainCount;
            foreach (var target in potentialTargets)
            {
                if (chainsRemaining <= 0) break;

                // 对连锁目标造成伤害
                var playerStats = target.GetComponent<PlayerStats>();
                if (playerStats != null)
                {
                    int chainDamage = Mathf.RoundToInt(baseDamage * chainDamageMultiplier);
                    playerStats.TakeDamage(chainDamage);
                    chainsRemaining--;

                    // 播放连锁特效
                    PlayChainEffect(originPosition, target.transform.position);

                    Debug.Log($"[雷霆之主] 连锁闪电造成{chainDamage}伤害！");
                }
            }
        }

        /// <summary>
        /// 显示预警圈
        /// </summary>
        private void ShowWarningCircle(Vector2 position, float duration = -1f)
        {
            float warnDuration = duration > 0 ? duration : warningDuration;

            if (lightningWarningPrefab != null)
            {
                GameObject warning = Instantiate(lightningWarningPrefab, position, Quaternion.identity);
                Destroy(warning, warnDuration);
            }
            else
            {
                // 使用Debug绘制预警
                Debug.DrawLine(position + Vector2.left * 0.5f, position + Vector2.right * 0.5f, Color.yellow, warnDuration);
                Debug.DrawLine(position + Vector2.up * 0.5f, position + Vector2.down * 0.5f, Color.yellow, warnDuration);
            }
        }

        /// <summary>
        /// 播放闪电特效
        /// </summary>
        private void PlayLightningEffect(Vector2 position)
        {
            if (lightningEffectPrefab != null)
            {
                GameObject effect = Instantiate(lightningEffectPrefab, position, Quaternion.identity);
                Destroy(effect, 1f);
            }
        }

        /// <summary>
        /// 播放连锁特效
        /// </summary>
        private void PlayChainEffect(Vector2 from, Vector2 to)
        {
            Debug.DrawLine(from, to, Color.magenta, 0.5f);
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

        // 调试用：显示技能范围
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.7f, 0.3f, 1f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, thunderStrikeRadius);

            if (_isThunderstormActive)
            {
                Gizmos.color = new Color(0.7f, 0.3f, 1f, 0.15f);
                Gizmos.DrawWireSphere(transform.position, thunderstormRadius);
            }
        }
    }
}
