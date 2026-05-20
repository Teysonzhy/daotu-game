using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Player;

namespace DaotuGame.UI
{
    /// <summary>
    /// HUD管理器 - 自动创建并管理游戏UI
    /// 显示血量、经验、等级、五行属性
    /// </summary>
    public class HUDManager : MonoBehaviour
    {
        [Header("UI引用")]
        public Slider healthBar;
        public Text healthText;
        public Slider expBar;
        public Text expText;
        public Text levelText;
        public Text[] elementTexts; // 金木水火土

        [Header("玩家引用")]
        public PlayerStats playerStats;

        private void Start()
        {
            // 自动查找玩家
            if (playerStats == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    playerStats = player.GetComponent<PlayerStats>();
                }
            }

            // 如果UI不存在，自动创建
            if (healthBar == null)
            {
                CreateHUD();
            }

            // 绑定事件
            if (playerStats != null)
            {
                playerStats.OnHealthChanged.AddListener(UpdateHealth);
                playerStats.OnLevelUp.AddListener(UpdateLevel);
                UpdateHealth(playerStats.currentHealth, playerStats.maxHealth);
                UpdateLevel(playerStats.level);
            }
        }

        private void Update()
        {
            if (playerStats == null) return;

            // 更新经验条
            if (expBar != null)
            {
                expBar.value = (float)playerStats.currentExp / playerStats.expToNextLevel;
            }
            if (expText != null)
            {
                expText.text = $"EXP: {playerStats.currentExp}/{playerStats.expToNextLevel}";
            }

            // 更新五行属性显示
            if (elementTexts != null && elementTexts.Length >= 5)
            {
                elementTexts[0].text = $"金: {playerStats.fiveElements.Get(FiveElement.Metal)}";
                elementTexts[1].text = $"木: {playerStats.fiveElements.Get(FiveElement.Wood)}";
                elementTexts[2].text = $"水: {playerStats.fiveElements.Get(FiveElement.Water)}";
                elementTexts[3].text = $"火: {playerStats.fiveElements.Get(FiveElement.Fire)}";
                elementTexts[4].text = $"土: {playerStats.fiveElements.Get(FiveElement.Earth)}";
            }
        }

        public void UpdateHealth(int current, int max)
        {
            if (healthBar != null)
            {
                healthBar.maxValue = max;
                healthBar.value = current;
            }
            if (healthText != null)
            {
                healthText.text = $"HP: {current}/{max}";
            }
        }

        public void UpdateLevel(int level)
        {
            if (levelText != null)
            {
                levelText.text = $"Lv.{level}";
            }
        }

        /// <summary>
        /// 自动创建HUD UI
        /// </summary>
        public void CreateHUD()
        {
            // 创建Canvas
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObj = new GameObject("HUD Canvas");
                canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<CanvasScaler>();
                canvasObj.AddComponent<GraphicRaycaster>();
            }

            // 创建血条
            healthBar = CreateSlider(canvas.transform, "Health Bar", new Vector2(-200, -30), new Vector2(200, 20), Color.red);
            healthText = CreateText(canvas.transform, "Health Text", new Vector2(0, -30), new Vector2(200, 30), "HP: 100/100");

            // 创建经验条
            expBar = CreateSlider(canvas.transform, "Exp Bar", new Vector2(-200, -60), new Vector2(200, 15), Color.yellow);
            expText = CreateText(canvas.transform, "Exp Text", new Vector2(0, -60), new Vector2(200, 30), "EXP: 0/100");

            // 创建等级文本
            levelText = CreateText(canvas.transform, "Level Text", new Vector2(-350, -30), new Vector2(80, 30), "Lv.1");
            levelText.alignment = TextAnchor.MiddleCenter;
            levelText.fontSize = 20;
            levelText.fontStyle = FontStyle.Bold;

            // 创建五行属性文本
            elementTexts = new Text[5];
            string[] elementNames = { "金", "木", "水", "火", "土" };
            Color[] elementColors = {
                new Color(0.75f, 0.75f, 0.75f), // 金-灰白
                new Color(0.2f, 0.8f, 0.2f),    // 木-绿
                new Color(0.2f, 0.4f, 0.9f),    // 水-蓝
                new Color(0.9f, 0.3f, 0.1f),    // 火-红
                new Color(0.7f, 0.5f, 0.2f)     // 土-棕
            };

            for (int i = 0; i < 5; i++)
            {
                elementTexts[i] = CreateText(canvas.transform, $"{elementNames[i]} Text",
                    new Vector2(250, -30 - i * 25), new Vector2(100, 25), $"{elementNames[i]}: 0");
                elementTexts[i].color = elementColors[i];
                elementTexts[i].alignment = TextAnchor.MiddleLeft;
            }
        }

        private Slider CreateSlider(Transform parent, string name, Vector2 anchoredPos, Vector2 size, Color fillColor)
        {
            GameObject sliderObj = new GameObject(name);
            sliderObj.transform.SetParent(parent);

            RectTransform rect = sliderObj.AddComponent<RectTransform>();
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;
            rect.anchorMin = new Vector2(0.5f, 1);
            rect.anchorMax = new Vector2(0.5f, 1);
            rect.pivot = new Vector2(0.5f, 0.5f);

            Slider slider = sliderObj.AddComponent<Slider>();
            slider.minValue = 0;
            slider.maxValue = 100;
            slider.value = 100;

            // Background
            GameObject bg = new GameObject("Background");
            bg.transform.SetParent(sliderObj.transform);
            RectTransform bgRect = bg.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            Image bgImg = bg.AddComponent<Image>();
            bgImg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

            // Fill Area
            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderObj.transform);
            RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.sizeDelta = Vector2.zero;

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform);
            RectTransform fillRect = fill.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;
            Image fillImg = fill.AddComponent<Image>();
            fillImg.color = fillColor;

            slider.fillRect = fillRect;
            slider.targetGraphic = fillImg;

            return slider;
        }

        private Text CreateText(Transform parent, string name, Vector2 anchoredPos, Vector2 size, string text)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent);

            RectTransform rect = textObj.AddComponent<RectTransform>();
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;
            rect.anchorMin = new Vector2(0.5f, 1);
            rect.anchorMax = new Vector2(0.5f, 1);
            rect.pivot = new Vector2(0.5f, 0.5f);

            Text uiText = textObj.AddComponent<Text>();
            uiText.text = text;
            uiText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            uiText.fontSize = 14;
            uiText.color = Color.white;
            uiText.alignment = TextAnchor.MiddleCenter;

            // 添加阴影效果
            Shadow shadow = textObj.AddComponent<Shadow>();
            shadow.effectColor = Color.black;
            shadow.effectDistance = new Vector2(1, -1);

            return uiText;
        }
    }
}
