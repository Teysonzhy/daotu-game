using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Combat;

namespace DaotuGame.UI
{
    /// <summary>
    /// 波次防守UI - 显示波次防守模式的所有界面元素
    /// 自动创建Canvas UI，监听WaveDefenseManager事件
    /// </summary>
    public class WaveDefenseUI : MonoBehaviour
    {
        public static WaveDefenseUI Instance { get; private set; }

        [Header("UI引用（自动创建，也可手动绑定）")]
        public Text waveText;           // 当前波次文本
        public Text enemyCountText;     // 剩余敌人数文本
        public Slider altarHealthBar;   // 祭坛血条
        public Text altarHealthText;    // 祭坛血量文本

        [Header("提示文本")]
        public Text waveStartText;      // 波次开始大字提示
        public Text waveCompleteText;   // 波次完成提示
        public GameObject victoryPanel; // 胜利面板
        public GameObject defeatPanel;  // 失败面板

        // 内部计时器
        private float _waveStartTimer = 0f;
        private float _waveCompleteTimer = 0f;
        private bool _showWaveStart = false;
        private bool _showWaveComplete = false;
        private const float HINT_DISPLAY_DURATION = 2f;

        // Canvas引用
        private Canvas _canvas;
        private CanvasScaler _canvasScaler;

        // 字体缓存
        private Font _font;

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            CreateUI();
        }

        protected void Start()
        {
            // 查找WaveDefenseManager并绑定事件
            if (WaveDefenseManager.Instance != null)
            {
                BindEvents();
            }
            else
            {
                // 延迟一帧再绑定，确保WaveDefenseManager已初始化
                Invoke(nameof(TryBindEvents), 0.1f);
            }

            // 初始隐藏所有提示
            HideAllHints();
        }

        protected void Update()
        {
            // 波次开始提示倒计时
            if (_showWaveStart)
            {
                _waveStartTimer -= Time.deltaTime;
                if (_waveStartTimer <= 0f)
                {
                    _showWaveStart = false;
                    if (waveStartText != null) waveStartText.gameObject.SetActive(false);
                }
            }

            // 波次完成提示倒计时
            if (_showWaveComplete)
            {
                _waveCompleteTimer -= Time.deltaTime;
                if (_waveCompleteTimer <= 0f)
                {
                    _showWaveComplete = false;
                    if (waveCompleteText != null) waveCompleteText.gameObject.SetActive(false);
                }
            }

            // 实时更新祭坛血条
            UpdateAltarHealth();
        }

        /// <summary>
        /// 尝试绑定事件
        /// </summary>
        private void TryBindEvents()
        {
            if (WaveDefenseManager.Instance != null)
            {
                BindEvents();
            }
            else
            {
                Debug.LogWarning("WaveDefenseManager.Instance 未找到，无法绑定波次事件。");
            }
        }

        /// <summary>
        /// 绑定WaveDefenseManager事件
        /// </summary>
        private void BindEvents()
        {
            WaveDefenseManager.Instance.OnWaveStart.AddListener(OnWaveStart);
            WaveDefenseManager.Instance.OnWaveComplete.AddListener(OnWaveComplete);
            WaveDefenseManager.Instance.OnDefenseVictory.AddListener(OnDefenseVictory);
            WaveDefenseManager.Instance.OnDefenseFailed.AddListener(OnDefenseFailed);
        }

        /// <summary>
        /// 自动创建所有UI元素
        /// </summary>
        private void CreateUI()
        {
            // 创建Canvas
            GameObject canvasObj = new GameObject("WaveDefenseCanvas");
            canvasObj.transform.SetParent(transform);

            _canvas = canvasObj.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 100;

            _canvasScaler = canvasObj.AddComponent<CanvasScaler>();
            _canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            _canvasScaler.referenceResolution = new Vector2(1920, 1080);

            canvasObj.AddComponent<GraphicRaycaster>();

            // 创建顶部信息栏
            CreateTopInfoBar(canvasObj.transform);

            // 创建波次开始大字提示
            CreateWaveStartHint(canvasObj.transform);

            // 创建波次完成提示
            CreateWaveCompleteHint(canvasObj.transform);

            // 创建胜利面板
            CreateVictoryPanel(canvasObj.transform);

            // 创建失败面板
            CreateDefeatPanel(canvasObj.transform);
        }

        /// <summary>
        /// 创建顶部信息栏（波次、敌人数、祭坛血条）
        /// </summary>
        private void CreateTopInfoBar(Transform parent)
        {
            // 背景面板
            GameObject topBar = CreateUIPanel(parent, "TopInfoBar", new Vector2(800, 60), new Vector2(0, -40));
            Image topBarBg = topBar.GetComponent<Image>();
            topBarBg.color = new Color(0, 0, 0, 0.6f);

            // 波次文本
            waveText = CreateUIText(topBar.transform, "WaveText", "第1波", new Vector2(150, 40), new Vector2(-280, 0), 24, Color.yellow);

            // 剩余敌人数文本
            enemyCountText = CreateUIText(topBar.transform, "EnemyCountText", "剩余敌人: 0", new Vector2(200, 40), new Vector2(-80, 0), 20, Color.white);

            // 祭坛血条
            GameObject altarBarObj = new GameObject("AltarHealthBar");
            altarBarObj.transform.SetParent(topBar.transform);
            altarBarObj.transform.localPosition = new Vector3(130, 0, 0);
            altarBarObj.transform.localScale = Vector3.one;

            altarHealthBar = altarBarObj.AddComponent<Slider>();
            altarHealthBar.minValue = 0;
            altarHealthBar.maxValue = 1000;
            altarHealthBar.value = 1000;

            // 血条背景
            GameObject bgObj = new GameObject("Background");
            bgObj.transform.SetParent(altarBarObj.transform);
            bgObj.transform.localScale = Vector3.one;
            Image bgImage = bgObj.AddComponent<Image>();
            bgImage.color = new Color(0.3f, 0.3f, 0.3f, 1f);
            RectTransform bgRect = bgImage.rectTransform;
            bgRect.anchorMin = new Vector2(0, 0);
            bgRect.anchorMax = new Vector2(1, 1);
            bgRect.sizeDelta = Vector2.zero;
            altarHealthBar.fillRect = bgRect.transform as RectTransform;
            altarHealthBar.targetGraphic = bgImage;

            // 血条填充区域
            GameObject fillAreaObj = new GameObject("Fill Area");
            fillAreaObj.transform.SetParent(altarBarObj.transform);
            fillAreaObj.transform.localScale = Vector3.one;
            RectTransform fillAreaRect = fillAreaObj.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = new Vector2(0, 0);
            fillAreaRect.anchorMax = new Vector2(1, 1);
            fillAreaRect.sizeDelta = Vector2.zero;

            // 血条填充
            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(fillAreaObj.transform);
            fillObj.transform.localScale = Vector3.one;
            Image fillImage = fillObj.AddComponent<Image>();
            fillImage.color = Color.green;
            RectTransform fillRect = fillImage.rectTransform;
            fillRect.anchorMin = new Vector2(0, 0);
            fillRect.anchorMax = new Vector2(1, 1);
            fillRect.sizeDelta = Vector2.zero;
            altarHealthBar.fillRect = fillRect;

            // 设置Slider尺寸
            RectTransform sliderRect = altarBarObj.GetComponent<RectTransform>();
            sliderRect.sizeDelta = new Vector2(200, 20);
            sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
            sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
            sliderRect.pivot = new Vector2(0.5f, 0.5f);

            // 祭坛血量文本
            altarHealthText = CreateUIText(topBar.transform, "AltarHealthText", "1000/1000", new Vector2(100, 40), new Vector2(310, 0), 18, Color.white);

            // 初始隐藏信息栏
            topBar.SetActive(false);
        }

        /// <summary>
        /// 创建波次开始大字提示
        /// </summary>
        private void CreateWaveStartHint(Transform parent)
        {
            waveStartText = CreateUIText(parent, "WaveStartText", "", new Vector2(800, 100), new Vector2(0, 0), 48, Color.red);
            waveStartText.alignment = TextAnchor.MiddleCenter;
            waveStartText.fontStyle = FontStyle.Bold;
            waveStartText.gameObject.SetActive(false);
        }

        /// <summary>
        /// 创建波次完成提示
        /// </summary>
        private void CreateWaveCompleteHint(Transform parent)
        {
            waveCompleteText = CreateUIText(parent, "WaveCompleteText", "", new Vector2(600, 80), new Vector2(0, 0), 40, Color.green);
            waveCompleteText.alignment = TextAnchor.MiddleCenter;
            waveCompleteText.fontStyle = FontStyle.Bold;
            waveCompleteText.gameObject.SetActive(false);
        }

        /// <summary>
        /// 创建胜利面板
        /// </summary>
        private void CreateVictoryPanel(Transform parent)
        {
            victoryPanel = CreateUIPanel(parent, "VictoryPanel", new Vector2(400, 250), new Vector2(0, 0));
            Image victoryBg = victoryPanel.GetComponent<Image>();
            victoryBg.color = new Color(0, 0.2f, 0, 0.85f);

            // 标题
            CreateUIText(victoryPanel.transform, "VictoryTitle", "防守成功！", new Vector2(300, 60), new Vector2(0, 50), 42, Color.green);

            // 确认按钮
            CreateUIButton(victoryPanel.transform, "ConfirmButton", "确认", new Vector2(160, 50), new Vector2(0, -40), 24, Color.green, OnConfirmClicked);

            victoryPanel.SetActive(false);
        }

        /// <summary>
        /// 创建失败面板
        /// </summary>
        private void CreateDefeatPanel(Transform parent)
        {
            defeatPanel = CreateUIPanel(parent, "DefeatPanel", new Vector2(400, 250), new Vector2(0, 0));
            Image defeatBg = defeatPanel.GetComponent<Image>();
            defeatBg.color = new Color(0.2f, 0, 0, 0.85f);

            // 标题
            CreateUIText(defeatPanel.transform, "DefeatTitle", "祭坛已被摧毁！", new Vector2(350, 60), new Vector2(0, 50), 38, Color.red);

            // 确认按钮
            CreateUIButton(defeatPanel.transform, "ConfirmButton", "确认", new Vector2(160, 50), new Vector2(0, -40), 24, Color.red, OnConfirmClicked);

            defeatPanel.SetActive(false);
        }

        #region 事件回调

        /// <summary>
        /// 波次开始事件回调
        /// </summary>
        private void OnWaveStart(int waveIndex)
        {
            // 显示顶部信息栏
            if (waveText != null && waveText.transform.parent != null)
            {
                waveText.transform.parent.gameObject.SetActive(true);
            }

            // 更新波次文本
            if (waveText != null)
            {
                waveText.text = $"第{waveIndex + 1}波";
            }

            // 显示大字提示
            if (waveStartText != null)
            {
                waveStartText.text = $"第{waveIndex + 1}波 混沌兽来袭！";
                waveStartText.gameObject.SetActive(true);
            }
            _showWaveStart = true;
            _waveStartTimer = HINT_DISPLAY_DURATION;

            // 隐藏胜利/失败面板
            if (victoryPanel != null) victoryPanel.SetActive(false);
            if (defeatPanel != null) defeatPanel.SetActive(false);
        }

        /// <summary>
        /// 波次完成事件回调
        /// </summary>
        private void OnWaveComplete(int waveIndex)
        {
            // 显示波次完成提示
            if (waveCompleteText != null)
            {
                waveCompleteText.text = "波次完成！";
                waveCompleteText.gameObject.SetActive(true);
            }
            _showWaveComplete = true;
            _waveCompleteTimer = HINT_DISPLAY_DURATION;
        }

        /// <summary>
        /// 防守胜利事件回调
        /// </summary>
        private void OnDefenseVictory()
        {
            if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
            }

            // 隐藏信息栏
            if (waveText != null && waveText.transform.parent != null)
            {
                waveText.transform.parent.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 防守失败事件回调
        /// </summary>
        private void OnDefenseFailed()
        {
            if (defeatPanel != null)
            {
                defeatPanel.SetActive(true);
            }

            // 隐藏信息栏
            if (waveText != null && waveText.transform.parent != null)
            {
                waveText.transform.parent.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 确认按钮点击回调
        /// </summary>
        private void OnConfirmClicked()
        {
            if (victoryPanel != null) victoryPanel.SetActive(false);
            if (defeatPanel != null) defeatPanel.SetActive(false);
        }

        #endregion

        #region UI更新

        /// <summary>
        /// 更新祭坛血条显示
        /// </summary>
        private void UpdateAltarHealth()
        {
            if (WaveDefenseManager.Instance == null) return;

            int currentHP = WaveDefenseManager.Instance.currentAltarHP;
            int maxHP = WaveDefenseManager.Instance.altarMaxHP;

            if (altarHealthBar != null)
            {
                altarHealthBar.maxValue = maxHP;
                altarHealthBar.value = currentHP;
            }

            if (altarHealthText != null)
            {
                altarHealthText.text = $"{currentHP}/{maxHP}";
            }

            // 更新剩余敌人数
            UpdateRemainingEnemies();
        }

        /// <summary>
        /// 更新剩余敌人数显示
        /// </summary>
        private void UpdateRemainingEnemies()
        {
            if (enemyCountText == null || WaveDefenseManager.Instance == null) return;

            if (!WaveDefenseManager.Instance.isWaveActive)
            {
                enemyCountText.text = "剩余敌人: 0";
                return;
            }

            // 计算剩余敌人 = 已生成 - 已击杀
            // 通过查找场景中存活的敌人来计算
            int remainingEnemies = CountAliveEnemies();

            if (enemyCountText != null)
            {
                enemyCountText.text = $"剩余敌人: {remainingEnemies}";
            }
        }

        /// <summary>
        /// 统计场景中存活的敌人数量
        /// </summary>
        private int CountAliveEnemies()
        {
            var enemies = FindObjectsOfType<Enemy.EnemyBase>();
            int count = 0;
            for (int i = 0; i < enemies.Length; i++)
            {
                if (!enemies[i].isDead)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>
        /// 隐藏所有提示
        /// </summary>
        private void HideAllHints()
        {
            if (waveStartText != null) waveStartText.gameObject.SetActive(false);
            if (waveCompleteText != null) waveCompleteText.gameObject.SetActive(false);
            if (victoryPanel != null) victoryPanel.SetActive(false);
            if (defeatPanel != null) defeatPanel.SetActive(false);
        }

        #endregion

        #region UI工具方法

        /// <summary>
        /// 创建UI面板
        /// </summary>
        private GameObject CreateUIPanel(Transform parent, string name, Vector2 size, Vector2 position)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent);
            panel.transform.localScale = Vector3.one;

            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);

            Image image = panel.AddComponent<Image>();
            image.color = Color.clear;

            return panel;
        }

        /// <summary>
        /// 创建UI文本
        /// </summary>
        private Text CreateUIText(Transform parent, string name, string content, Vector2 size, Vector2 position, int fontSize, Color color)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent);
            textObj.transform.localScale = Vector3.one;

            RectTransform rect = textObj.AddComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);

            Text text = textObj.AddComponent<Text>();
            text.text = content;
            text.font = _font;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            return text;
        }

        /// <summary>
        /// 创建UI按钮
        /// </summary>
        private Button CreateUIButton(Transform parent, string name, string label, Vector2 size, Vector2 position, int fontSize, Color color, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent);
            btnObj.transform.localScale = Vector3.one;

            RectTransform rect = btnObj.AddComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);

            Image btnImage = btnObj.AddComponent<Image>();
            btnImage.color = new Color(color.r * 0.3f, color.g * 0.3f, color.b * 0.3f, 1f);

            Button button = btnObj.AddComponent<Button>();
            button.targetGraphic = btnImage;
            button.onClick.AddListener(onClick);

            // 按钮文字
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform);
            textObj.transform.localScale = Vector3.one;

            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            Text text = textObj.AddComponent<Text>();
            text.text = label;
            text.font = _font;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;

            return button;
        }

        #endregion
    }
}
