using UnityEngine;
using UnityEngine.UI;

namespace DaotuGame.Systems
{
    /// <summary>
    /// 五行祭坛 - 混沌兽来袭的防守目标
    /// 显示血量，可被敌人攻击
    /// </summary>
    public class Altar : MonoBehaviour
    {
        [Header("祭坛配置")]
        public int maxHealth = 1000;
        public int currentHealth;

        [Header("UI 显示")]
        public GameObject healthBarPanel;
        public Slider healthBarSlider;
        public Text healthBarText;

        [Header("特效")]
        public GameObject damagedEffect;      // 受击特效
        public GameObject destroyedEffect;    // 摧毁特效

        [Header("引用")]
        private WaveDefense _waveDefense;

        protected void Start()
        {
            currentHealth = maxHealth;
            _waveDefense = FindObjectOfType<WaveDefense>();

            // 自动创建 UI（如果未设置）
            if (healthBarSlider == null)
            {
                AutoCreateHealthBar();
            }

            UpdateHealthBar();
        }

        /// <summary>
        /// 祭坛受到伤害
        /// </summary>
        public void TakeDamage(int damage)
        {
            currentHealth -= damage;
            currentHealth = Mathf.Max(0, currentHealth);

            Debug.Log($"[五行祭坛] 受到 {damage} 点伤害，剩余：{currentHealth}/{maxHealth}");

            // 更新 UI
            UpdateHealthBar();

            // 生成受击特效
            if (damagedEffect != null)
            {
                Instantiate(damagedEffect, transform.position, Quaternion.identity);
            }

            // 通知防守系统
            if (_waveDefense != null)
            {
                _waveDefense.TargetTakeDamage(damage);
            }

            // 检查是否被摧毁
            if (currentHealth <= 0)
            {
                Destroy();
            }
        }

        /// <summary>
        /// 祭坛被摧毁
        /// </summary>
        private void Destroy()
        {
            Debug.Log("[五行祭坛] 已被摧毁！");

            // 生成摧毁特效
            if (destroyedEffect != null)
            {
                Instantiate(destroyedEffect, transform.position, Quaternion.identity);
            }

            // 隐藏 UI
            if (healthBarPanel != null)
            {
                healthBarPanel.SetActive(false);
            }

            // 禁用祭坛
            gameObject.SetActive(false);
        }

        /// <summary>
        /// 更新血条显示
        /// </summary>
        private void UpdateHealthBar()
        {
            if (healthBarSlider != null)
            {
                healthBarSlider.maxValue = maxHealth;
                healthBarSlider.value = currentHealth;
            }

            if (healthBarText != null)
            {
                healthBarText.text = $"{currentHealth}/{maxHealth}";
            }

            // 根据血量百分比改变颜色
            if (healthBarSlider != null)
            {
                float percent = (float)currentHealth / maxHealth;
                Color color;
                if (percent > 0.6f)
                {
                    color = new Color(0.2f, 0.8f, 0.2f); // 绿色
                }
                else if (percent > 0.3f)
                {
                    color = new Color(1f, 0.8f, 0.2f); // 黄色
                }
                else
                {
                    color = new Color(1f, 0.2f, 0.2f); // 红色
                }
                healthBarSlider.fillRect.GetComponent<Image>().color = color;
            }
        }

        /// <summary>
        /// 自动创建血条 UI
        /// </summary>
        private void AutoCreateHealthBar()
        {
            // 创建 Canvas（如果不存在）
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObj = new GameObject("AltarCanvas");
                canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<CanvasScaler>();
                canvasObj.AddComponent<GraphicRaycaster>();
            }

            // 血条面板（祭坛上方）
            healthBarPanel = new GameObject("AltarHealthBar");
            healthBarPanel.transform.SetParent(canvas.transform, false);
            RectTransform rect = healthBarPanel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0, -50);
            rect.sizeDelta = new Vector2(200f, 25f);

            // 背景
            Image bg = healthBarPanel.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

            // Slider
            GameObject sliderObj = new GameObject("Slider");
            sliderObj.transform.SetParent(healthBarPanel.transform, false);
            RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0f, 0f);
            sliderRect.anchorMax = new Vector2(1f, 1f);
            sliderRect.sizeDelta = new Vector2(-10f, -10f);
            sliderRect.anchoredPosition = new Vector2(5f, -5f);

            healthBarSlider = sliderObj.AddComponent<Slider>();
            healthBarSlider.minValue = 0;
            healthBarSlider.maxValue = maxHealth;
            healthBarSlider.value = currentHealth;

            // 填充
            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(sliderObj.transform, false);
            RectTransform fillRect = fillObj.AddComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(1f, 1f);
            Image fillImage = fillObj.AddComponent<Image>();
            fillImage.color = new Color(0.2f, 0.8f, 0.2f, 1f);
            healthBarSlider.fillRect = fillRect;

            // 文字
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(sliderObj.transform, false);
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0f, 0f);
            textRect.anchorMax = new Vector2(1f, 1f);
            Text text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 14;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.text = $"{currentHealth}/{maxHealth}";
            healthBarText = text;
        }

        /// <summary>
        /// 绘制血条（Scene 视图）
        /// </summary>
        protected void OnDrawGizmosSelected()
        {
            // 绘制祭坛范围
            Gizmos.color = new Color(0.2f, 0.5f, 1f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, 2f);
        }
    }
}
