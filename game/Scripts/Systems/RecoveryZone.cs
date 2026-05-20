using UnityEngine;
using UnityEngine.Events;

namespace DaotuGame.Systems
{
    /// <summary>
    /// 恢复区域 - 玩家进入后持续恢复生命值
    /// 使用触发器检测玩家进出，定时恢复生命
    /// </summary>
    public class RecoveryZone : MonoBehaviour
    {
        [Header("恢复设置")]
        public int healAmount = 5;          // 每次恢复的生命值
        public float healInterval = 1f;     // 恢复间隔（秒）
        public float zoneRadius = 2f;       // 恢复区域半径

        [Header("特效")]
        public ParticleSystem healEffect;   // 恢复特效粒子系统
        public SpriteRenderer zoneIndicator; // 区域指示器（绿色光环）

        [Header("状态")]
        public bool isPlayerInZone = false; // 玩家是否在区域内

        // 事件
        public UnityEvent OnPlayerEnter;    // 玩家进入恢复区域时触发
        public UnityEvent OnPlayerExit;     // 玩家离开恢复区域时触发
        public UnityEvent<int> OnHeal;      // 每次恢复时触发（恢复量）

        // 内部状态
        private float _healTimer = 0f;      // 恢复计时器
        private Player.PlayerStats _playerStats; // 玩家属性组件缓存

        protected void Awake()
        {
            // 设置恢复区域的大小
            if (zoneIndicator != null)
            {
                zoneIndicator.transform.localScale = new Vector3(zoneRadius * 2f, zoneRadius * 2f, 1f);
            }
        }

        protected void Update()
        {
            if (!isPlayerInZone) return;

            // 累计恢复计时器
            _healTimer += Time.deltaTime;
            if (_healTimer >= healInterval)
            {
                _healTimer = 0f;
                HealPlayer();
            }
        }

        /// <summary>
        /// 玩家进入恢复区域
        /// </summary>
        protected void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            isPlayerInZone = true;
            _playerStats = other.GetComponent<Player.PlayerStats>();
            _healTimer = 0f;

            // 显示恢复特效
            ShowHealEffect(true);

            // 触发进入事件
            OnPlayerEnter?.Invoke();

            Debug.Log("玩家进入恢复区域。");
        }

        /// <summary>
        /// 玩家离开恢复区域
        /// </summary>
        protected void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            isPlayerInZone = false;
            _playerStats = null;
            _healTimer = 0f;

            // 隐藏恢复特效
            ShowHealEffect(false);

            // 触发离开事件
            OnPlayerExit?.Invoke();

            Debug.Log("玩家离开恢复区域。");
        }

        /// <summary>
        /// 恢复玩家生命值
        /// </summary>
        private void HealPlayer()
        {
            if (_playerStats == null) return;

            // 检查玩家是否已满血
            if (_playerStats.currentHealth >= _playerStats.maxHealth) return;

            _playerStats.Heal(healAmount);

            // 触发恢复事件
            OnHeal?.Invoke(healAmount);
        }

        /// <summary>
        /// 显示或隐藏恢复特效
        /// </summary>
        /// <param name="show">是否显示</param>
        private void ShowHealEffect(bool show)
        {
            if (healEffect != null)
            {
                if (show)
                {
                    healEffect.Play();
                }
                else
                {
                    healEffect.Stop();
                }
            }
        }

        /// <summary>
        /// 在编辑器中绘制恢复区域范围
        /// </summary>
        protected void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
            Gizmos.DrawSphere(transform.position, zoneRadius);

            Gizmos.color = new Color(0f, 1f, 0f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, zoneRadius);
        }
    }
}
