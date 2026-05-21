using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Player;
using DaotuGame.Quest;

namespace DaotuGame.UI
{
    /// <summary>
    /// 游戏 HUD 管理器 - 统一管理所有游戏内 UI
    /// 包括血条、经验条、属性显示、任务追踪等
    /// </summary>
    public class HUDManager : MonoBehaviour
    {
        [Header("UI 引用")]
        public Canvas canvas;
        
        [Header("玩家状态")]
        public GameObject healthBarPanel;
        public Slider healthBarSlider;
        public Text healthBarText;
        public Text levelText;
        
        [Header("经验条")]
        public GameObject expBarPanel;
        public Slider expBarSlider;
        public Text expBarText;
        
        [Header("五行属性显示")]
        public Text metalText;
        public Text woodText;
        public Text waterText;
        public Text fireText;
        public Text earthText;
        public Text attributePointText;
        
        [Header("任务追踪")]
        public GameObject questTrackerPanel;
        public Text questNameText;
        public Text questProgressText;

        // 缓存引用
        private PlayerStats _playerStats;
        private QuestManager _questManager;

        // 单例
        public static HUDManager Instance { get; private set; }

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            // 自动创建 Canvas（如果场景中不存在）
            if (canvas == null)
            {
                AutoCreateCanvas();
            }
        }

        protected void Start()
        {
            _playerStats = FindObjectOfType<PlayerStats>();
            _questManager = FindObjectOfType<QuestManager>();

            if (_playerStats != null)
            {
                // 注册事件
                _playerStats.OnHealthChanged.AddListener(UpdateHealthBar);
                _playerStats.OnLevelUp.AddListener(UpdateLevel);
                _playerStats.OnStatsRecalculated.AddListener(UpdateAttributes);
                
                // 初始化显示
                UpdateHealthBar(_playerStats.currentHealth, _playerStats.maxHealth);
                UpdateLevel(_playerStats.level);
                UpdateAttributes();
            }

            if (_questManager != null)
            {
                _questManager.OnQuestAccepted.AddListener(UpdateQuestTracker);
                _questManager.OnQuestProgress.AddListener(UpdateQuestProgress);
                _questManager.OnQuestCompleted.AddListener(OnQuestCompleted);
            }
        }

        protected void OnDestroy()
        {
            if (_playerStats != null)
            {
                _playerStats.OnHealthChanged.RemoveListener(UpdateHealthBar);
                _playerStats.OnLevelUp.RemoveListener(UpdateLevel);
                _playerStats.OnStatsRecalculated.RemoveListener(UpdateAttributes);
            }

            if (_questManager != null)
            {
                _questManager.OnQuestAccepted.RemoveListener(UpdateQuestTracker);
                _questManager.OnQuestProgress.RemoveListener(UpdateQuestProgress);
                _questManager.OnQuestCompleted.RemoveListener(OnQuestCompleted);
            }
        }

        #region 血条更新

        public void UpdateHealthBar(int current, int max)
        {
            if (healthBarSlider == null || healthBarText == null) return;

            healthBarSlider.maxValue = max;
            healthBarSlider.value = current;
            healthBarText.text = $"{current}/{max}";

            // 根据血量百分比改变颜色
            float percent = (float)current / max;
            if (percent > 0.6f)
            {
                healthBarSlider.fillRect.GetComponent<Image>().color = new Color(0.2f, 0.8f, 0.2f); // 绿色
            }
            else if (percent > 0.3f)
            {
                healthBarSlider.fillRect.GetComponent<Image>().color = new Color(1f, 0.8f, 0.2f); // 黄色
            }
            else
            {
                healthBarSlider.fillRect.GetComponent<Image>().color = new Color(1f, 0.2f, 0.2f); // 红色
            }
        }

        #endregion

        #region 经验条更新

        public void UpdateExpBar(int current, int max)
        {
            if (expBarSlider == null || expBarText == null) return;

            expBarSlider.maxValue = max;
            expBarSlider.value = current;
            expBarText.text = $"{current}/{max}";
        }

        #endregion

        #region 等级更新

        public void UpdateLevel(int level)
        {
            if (levelText != null)
            {
                levelText.text = $"Lv.{level}";
            }

            // 同时更新经验条
            if (_playerStats != null)
            {
                UpdateExpBar(_playerStats.currentExp, _playerStats.expToNextLevel);
            }
        }

        #endregion

        #region 属性更新

        public void UpdateAttributes()
        {
            if (_playerStats == null) return;

            if (metalText != null)
                metalText.text = $"金：{_playerStats.fiveElements.metal}";
            if (woodText != null)
                woodText.text = $"木：{_playerStats.fiveElements.wood}";
            if (waterText != null)
                waterText.text = $"水：{_playerStats.fiveElements.water}";
            if (fireText != null)
                fireText.text = $"火：{_playerStats.fiveElements.fire}";
            if (earthText != null)
                earthText.text = $"土：{_playerStats.fiveElements.earth}";
            if (attributePointText != null)
                attributePointText.text = $"可用：{_playerStats.attributePoints}";
        }

        #endregion

        #region 任务追踪

        public void UpdateQuestTracker(QuestData quest)
        {
            if (questTrackerPanel != null)
            {
                questTrackerPanel.SetActive(quest != null);
            }

            if (quest == null) return;

            if (questNameText != null)
            {
                questNameText.text = quest.questName;
            }

            UpdateQuestProgress(quest, 0, quest.targetCount);
        }

        public void UpdateQuestProgress(QuestData quest, int current, int target)
        {
            if (questProgressText != null)
            {
                string typeLabel = GetQuestTypeLabel(quest.questType);
                questProgressText.text = $"{typeLabel}: {current}/{target}";

                // 完成时显示提示
                if (current >= target)
                {
                    questProgressText.color = new Color(1f, 0.85f, 0.2f, 1f); // 金色
                    questProgressText.text += " ✓\n<color=#FFD700>去找 NPC 交付！</color>";
                }
                else
                {
                    questProgressText.color = new Color(0.4f, 1f, 0.4f, 1f); // 绿色
                }
            }
        }

        public void OnQuestCompleted(QuestData quest)
        {
            if (questTrackerPanel != null)
            {
                questTrackerPanel.SetActive(false);
            }
        }

        private string GetQuestTypeLabel(QuestType type)
        {
            switch (type)
            {
                case QuestType.Kill: return "击杀进度";
                case QuestType.Collect: return "收集进度";
                case QuestType.Talk: return "对话进度";
                case QuestType.Boss: return "Boss 进度";
                default: return "进度";
            }
        }

        #endregion

        #region 自动创建 UI

        private void AutoCreateCanvas()
        {
            GameObject canvasObj = new GameObject("HUDCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            CreateHealthBar();
            CreateExpBar();
            CreateAttributeDisplay();
            CreateQuestTracker();

            Debug.Log("[HUDManager] Canvas 和 UI 元素自动创建完成");
        }

        private void CreateHealthBar()
        {
            // 血条面板（左上角）
            healthBarPanel = new GameObject("HealthBarPanel");
            healthBarPanel.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = healthBarPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0f, 1f);
            panelRect.anchorMax = new Vector2(0f, 1f);
            panelRect.pivot = new Vector2(0f, 1f);
            panelRect.anchoredPosition = new Vector2(10f, -10f);
            panelRect.sizeDelta = new Vector2(200f, 30f);

            // 背景
            Image bg = healthBarPanel.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

            // 血条 Slider
            GameObject sliderObj = new GameObject("HealthBarSlider");
            sliderObj.transform.SetParent(healthBarPanel.transform, false);
            RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0f, 0f);
            sliderRect.anchorMax = new Vector2(1f, 1f);
            sliderRect.sizeDelta = new Vector2(-10f, -10f);
            sliderRect.anchoredPosition = new Vector2(5f, -5f);

            healthBarSlider = sliderObj.AddComponent<Slider>();
            healthBarSlider.minValue = 0;
            healthBarSlider.maxValue = 100;
            healthBarSlider.value = 100;

            // 血条填充
            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(sliderObj.transform, false);
            RectTransform fillRect = fillObj.AddComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(1f, 1f);
            Image fillImage = fillObj.AddComponent<Image>();
            fillImage.color = new Color(0.2f, 0.8f, 0.2f, 1f);
            healthBarSlider.fillRect = fillRect;

            // 血条文字
            GameObject textObj = new GameObject("HealthText");
            textObj.transform.SetParent(healthBarPanel.transform, false);
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0f, 0f);
            textRect.anchorMax = new Vector2(1f, 1f);
            Text text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 14;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.text = "100/100";
            healthBarText = text;

            // 等级文字
            GameObject levelObj = new GameObject("LevelText");
            levelObj.transform.SetParent(healthBarPanel.transform, false);
            RectTransform levelRect = levelObj.AddComponent<RectTransform>();
            levelRect.anchorMin = new Vector2(1f, 0f);
            levelRect.anchorMax = new Vector2(1f, 1f);
            levelRect.pivot = new Vector2(1f, 0.5f);
            levelRect.anchoredPosition = new Vector2(10f, 0f);
            levelRect.sizeDelta = new Vector2(50f, 30f);
            Text level = levelObj.AddComponent<Text>();
            level.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            level.fontSize = 16;
            level.alignment = TextAnchor.MiddleRight;
            level.color = new Color(1f, 0.9f, 0.5f, 1f);
            level.text = "Lv.1";
            levelText = level;
        }

        private void CreateExpBar()
        {
            // 经验条（血条下方）
            expBarPanel = new GameObject("ExpBarPanel");
            expBarPanel.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = expBarPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0f, 1f);
            panelRect.anchorMax = new Vector2(0f, 1f);
            panelRect.pivot = new Vector2(0f, 1f);
            panelRect.anchoredPosition = new Vector2(10f, -45f);
            panelRect.sizeDelta = new Vector2(200f, 20f);

            Image bg = expBarPanel.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.3f, 0.8f);

            // 经验条 Slider
            GameObject sliderObj = new GameObject("ExpBarSlider");
            sliderObj.transform.SetParent(expBarPanel.transform, false);
            RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0f, 0f);
            sliderRect.anchorMax = new Vector2(1f, 1f);
            sliderRect.sizeDelta = new Vector2(-10f, -10f);
            sliderRect.anchoredPosition = new Vector2(5f, -5f);

            expBarSlider = sliderObj.AddComponent<Slider>();
            expBarSlider.minValue = 0;
            expBarSlider.maxValue = 100;
            expBarSlider.value = 0;

            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(sliderObj.transform, false);
            RectTransform fillRect = fillObj.AddComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(1f, 1f);
            Image fillImage = fillObj.AddComponent<Image>();
            fillImage.color = new Color(0.2f, 0.4f, 1f, 1f);
            expBarSlider.fillRect = fillRect;

            GameObject textObj = new GameObject("ExpText");
            textObj.transform.SetParent(expBarPanel.transform, false);
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0f, 0f);
            textRect.anchorMax = new Vector2(1f, 1f);
            Text text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 12;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.text = "0/100";
            expBarText = text;
        }

        private void CreateAttributeDisplay()
        {
            // 属性显示（右上角）
            GameObject attrPanel = new GameObject("AttributePanel");
            attrPanel.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = attrPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(1f, 1f);
            panelRect.anchorMax = new Vector2(1f, 1f);
            panelRect.pivot = new Vector2(1f, 1f);
            panelRect.anchoredPosition = new Vector2(-10f, -10f);
            panelRect.sizeDelta = new Vector2(150f, 120f);

            Image bg = attrPanel.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.15f, 0.85f);

            float yOffset = -10f;
            float fontSize = 13f;

            // 创建属性文字
            metalText = CreateAttributeText("MetalText", attrPanel.transform, "金：0", fontSize, yOffset);
            yOffset -= 20f;
            woodText = CreateAttributeText("WoodText", attrPanel.transform, "木：0", fontSize, yOffset);
            yOffset -= 20f;
            waterText = CreateAttributeText("WaterText", attrPanel.transform, "水：0", fontSize, yOffset);
            yOffset -= 20f;
            fireText = CreateAttributeText("FireText", attrPanel.transform, "火：0", fontSize, yOffset);
            yOffset -= 20f;
            earthText = CreateAttributeText("EarthText", attrPanel.transform, "土：0", fontSize, yOffset);
            yOffset -= 25f;
            attributePointText = CreateAttributeText("AttrPointText", attrPanel.transform, "可用：0", fontSize + 2f, yOffset, new Color(1f, 0.9f, 0.5f, 1f));
        }

        private Text CreateAttributeText(string name, Transform parent, string text, float fontSize, float yOffset, Color? color = null)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);
            RectTransform rect = textObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(10f, yOffset);
            rect.sizeDelta = new Vector2(-20f, 20f);

            Text t = textObj.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fontSize;
            t.alignment = TextAnchor.MiddleLeft;
            t.color = color ?? new Color(0.85f, 0.85f, 0.85f, 1f);
            t.text = text;
            return t;
        }

        private void CreateQuestTracker()
        {
            // 任务追踪（右侧中间）
            questTrackerPanel = new GameObject("QuestTrackerPanel");
            questTrackerPanel.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = questTrackerPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(1f, 0.5f);
            panelRect.anchorMax = new Vector2(1f, 0.5f);
            panelRect.pivot = new Vector2(1f, 1f);
            panelRect.anchoredPosition = new Vector2(-10f, 0f);
            panelRect.sizeDelta = new Vector2(250f, 100f);

            Image bg = questTrackerPanel.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.15f, 0.85f);

            float yOffset = -10f;

            // 标题
            GameObject headerObj = new GameObject("Header");
            headerObj.transform.SetParent(questTrackerPanel.transform, false);
            RectTransform headerRect = headerObj.AddComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0f, 1f);
            headerRect.anchorMax = new Vector2(1f, 1f);
            headerRect.pivot = new Vector2(0f, 1f);
            headerRect.anchoredPosition = new Vector2(10f, yOffset);
            headerRect.sizeDelta = new Vector2(-20f, 25f);
            Text header = headerObj.AddComponent<Text>();
            header.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            header.fontSize = 16;
            header.alignment = TextAnchor.MiddleLeft;
            header.color = new Color(1f, 0.9f, 0.5f, 1f);
            header.text = "当前任务:";
            yOffset -= 30f;

            // 任务名称
            GameObject nameObj = new GameObject("QuestName");
            nameObj.transform.SetParent(questTrackerPanel.transform, false);
            RectTransform nameRect = nameObj.AddComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0f, 1f);
            nameRect.anchorMax = new Vector2(1f, 1f);
            nameRect.pivot = new Vector2(0f, 1f);
            nameRect.anchoredPosition = new Vector2(10f, yOffset);
            nameRect.sizeDelta = new Vector2(-20f, 25f);
            Text name = nameObj.AddComponent<Text>();
            name.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            name.fontSize = 15;
            name.alignment = TextAnchor.MiddleLeft;
            name.color = new Color(0.6f, 0.8f, 1f, 1f);
            name.text = "";
            questNameText = name;
            yOffset -= 25f;

            // 任务进度
            GameObject progressObj = new GameObject("QuestProgress");
            progressObj.transform.SetParent(questTrackerPanel.transform, false);
            RectTransform progressRect = progressObj.AddComponent<RectTransform>();
            progressRect.anchorMin = new Vector2(0f, 1f);
            progressRect.anchorMax = new Vector2(1f, 1f);
            progressRect.pivot = new Vector2(0f, 1f);
            progressRect.anchoredPosition = new Vector2(10f, yOffset);
            progressRect.sizeDelta = new Vector2(-20f, 25f);
            Text progress = progressObj.AddComponent<Text>();
            progress.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            progress.fontSize = 14;
            progress.alignment = TextAnchor.MiddleLeft;
            progress.color = new Color(0.4f, 1f, 0.4f, 1f);
            progress.text = "";
            questProgressText = progress;

            questTrackerPanel.SetActive(false);
        }

        #endregion
    }
}
