using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace DaotuGame.Combat
{
    /// <summary>
    /// 五行祭坛 - 波次防守模式中需要保护的核心建筑
    /// 挂载在祭坛预制体上，负责血量管理和血条显示
    /// </summary>
    public class Altar : MonoBehaviour
    {
        [Header("生命值")]
        public int maxHP = 1000;        // 祭坛最大生命值
        public int currentHP;            // 祭坛当前生命值

        [Header("UI组件")]
        public Slider healthBar;         // 血条滑动条
        public Text healthText;          // 血量文字显示

        [Header("状态")]
        public bool isDestroyed = false; // 祭坛是否已被摧毁

        // 事件
        public UnityEvent<int, int> OnHealthChanged;  // 血量变化时触发（当前值, 最大值）
        public UnityEvent OnAltarDestroyed;           // 祭坛被摧毁时触发

        protected void Awake()
        {
            currentHP = maxHP;
            UpdateHealthUI();
        }

        /// <summary>
        /// 祭坛受到伤害
        /// </summary>
        /// <param name="damage">伤害值</param>
        public void TakeDamage(int damage)
        {
            if (isDestroyed) return;

            currentHP = Mathf.Max(0, currentHP - damage);

            // 更新血条UI
            UpdateHealthUI();

            // 触发血量变化事件
            OnHealthChanged?.Invoke(currentHP, maxHP);

            // 检查是否被摧毁
            if (currentHP <= 0)
            {
                DestroyAltar();
            }
        }

        /// <summary>
        /// 修复祭坛
        /// </summary>
        /// <param name="amount">修复量</param>
        public void Repair(int amount)
        {
            if (isDestroyed) return;

            currentHP = Mathf.Min(maxHP, currentHP + amount);

            // 更新血条UI
            UpdateHealthUI();

            // 触发血量变化事件
            OnHealthChanged?.Invoke(currentHP, maxHP);
        }

        /// <summary>
        /// 摧毁祭坛
        /// </summary>
        public void DestroyAltar()
        {
            if (isDestroyed) return;

            isDestroyed = true;

            // 触发祭坛摧毁事件
            OnAltarDestroyed?.Invoke();

            // 通知波次防守管理器防守失败
            if (WaveDefenseManager.Instance != null)
            {
                WaveDefenseManager.Instance.EndWaveDefense(false);
            }

            Debug.Log("五行祭坛已被摧毁！");
        }

        /// <summary>
        /// 更新血条UI显示
        /// </summary>
        private void UpdateHealthUI()
        {
            if (healthBar != null)
            {
                healthBar.maxValue = maxHP;
                healthBar.value = currentHP;
            }

            if (healthText != null)
            {
                healthText.text = $"{currentHP} / {maxHP}";
            }
        }
    }
}
