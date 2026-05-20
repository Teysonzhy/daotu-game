using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Combat;
using DaotuGame.Player;

namespace DaotuGame.Systems
{
    /// <summary>
    /// 波次触发管理器 - 检测玩家等级，在达到5的倍数时提示并触发波次防守
    /// 每个单元（5的倍数）只能触发一次
    /// </summary>
    public class WaveTrigger : MonoBehaviour
    {
        public static WaveTrigger Instance { get; private set; }

        [Header("触发设置")]
        public int triggerLevelInterval = 5;  // 每隔多少级触发一次（默认5级）
        public int startTriggerLevel = 5;     // 首次触发的等级（默认5级）

        [Header("按键设置")]
        public KeyCode triggerKey = KeyCode.T; // 触发波次防守的按键

        // 内部状态
        private HashSet<int> _triggeredLevels = new HashSet<int>(); // 已触发的等级集合
        private int _lastCheckedLevel = 0;       // 上次检测的等级
        private bool _showingPrompt = false;     // 是否正在显示提示
        private int _pendingTriggerLevel = 0;    // 等待确认触发的等级

        // UI引用
        private Canvas _canvas;
        private Text _promptText;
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

            CreatePromptUI();
        }

        protected void Start()
        {
            // 初始隐藏提示
            HidePrompt();
        }

        protected void Update()
        {
            // 查找玩家等级
            PlayerStats playerStats = GetPlayerStats();
            if (playerStats == null) return;

            int currentLevel = playerStats.level;

            // 检测等级是否达到触发条件
            CheckLevelTrigger(currentLevel);

            // 检测按键触发
            if (_showingPrompt && Input.GetKeyDown(triggerKey))
            {
                OnTriggerKeyPressed();
            }
        }

        /// <summary>
        /// 获取玩家属性组件
        /// </summary>
        private PlayerStats GetPlayerStats()
        {
            var player = FindObjectOfType<PlayerStats>();
            return player;
        }

        /// <summary>
        /// 检测玩家等级是否达到触发条件
        /// </summary>
        private void CheckLevelTrigger(int currentLevel)
        {
            // 等级没有变化则跳过
            if (currentLevel == _lastCheckedLevel) return;

            _lastCheckedLevel = currentLevel;

            // 检查是否达到5的倍数且未触发过
            if (currentLevel >= startTriggerLevel && currentLevel % triggerLevelInterval == 0)
            {
                if (!_triggeredLevels.Contains(currentLevel))
                {
                    // 显示提示
                    ShowPrompt(currentLevel);
                }
            }
        }

        /// <summary>
        /// 显示波次触发提示
        /// </summary>
        private void ShowPrompt(int level)
        {
            _showingPrompt = true;
            _pendingTriggerLevel = level;

            if (_promptText != null)
            {
                _promptText.text = $"混沌兽来袭！按{triggerKey}键开始防守";
                _promptText.gameObject.SetActive(true);
                _promptText.transform.parent.gameObject.SetActive(true);
            }

            Debug.Log($"玩家达到{level}级，波次防守已就绪。按{triggerKey}键开始。");
        }

        /// <summary>
        /// 隐藏提示
        /// </summary>
        private void HidePrompt()
        {
            _showingPrompt = false;
            _pendingTriggerLevel = 0;

            if (_promptText != null && _promptText.transform.parent != null)
            {
                _promptText.transform.parent.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 按键触发波次防守
        /// </summary>
        private void OnTriggerKeyPressed()
        {
            // 标记当前等级已触发
            if (_pendingTriggerLevel > 0)
            {
                _triggeredLevels.Add(_pendingTriggerLevel);
            }

            // 隐藏提示
            HidePrompt();

            // 触发波次防守
            if (WaveDefenseManager.Instance != null)
            {
                WaveDefenseManager.Instance.StartWaveDefense();
                Debug.Log("波次防守已通过按键触发！");
            }
            else
            {
                Debug.LogWarning("WaveDefenseManager.Instance 未找到，无法开始波次防守。");
            }
        }

        /// <summary>
        /// 创建提示UI
        /// </summary>
        private void CreatePromptUI()
        {
            // 创建Canvas
            GameObject canvasObj = new GameObject("WaveTriggerCanvas");
            canvasObj.transform.SetParent(transform);

            _canvas = canvasObj.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 200;

            CanvasScaler canvasScaler = canvasObj.AddComponent<CanvasScaler>();
            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasScaler.referenceResolution = new Vector2(1920, 1080);

            // 创建背景面板
            GameObject panelObj = new GameObject("PromptPanel");
            panelObj.transform.SetParent(canvasObj.transform);
            panelObj.transform.localScale = Vector3.one;

            RectTransform panelRect = panelObj.AddComponent<RectTransform>();
            panelRect.sizeDelta = new Vector2(700, 80);
            panelRect.anchoredPosition = new Vector2(0, 100);
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);

            Image panelImage = panelObj.AddComponent<Image>();
            panelImage.color = new Color(0, 0, 0, 0.7f);

            // 创建提示文本
            GameObject textObj = new GameObject("PromptText");
            textObj.transform.SetParent(panelObj.transform);
            textObj.transform.localScale = Vector3.one;

            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            _promptText = textObj.AddComponent<Text>();
            _promptText.text = "";
            _promptText.font = _font;
            _promptText.fontSize = 28;
            _promptText.color = Color.yellow;
            _promptText.alignment = TextAnchor.MiddleCenter;
            _promptText.horizontalOverflow = HorizontalWrapMode.Overflow;
            _promptText.verticalOverflow = VerticalWrapMode.Overflow;

            // 初始隐藏
            panelObj.SetActive(false);
        }

        /// <summary>
        /// 手动重置触发状态（用于测试或特殊需求）
        /// </summary>
        public void ResetTrigger(int level)
        {
            _triggeredLevels.Remove(level);
        }

        /// <summary>
        /// 重置所有触发状态
        /// </summary>
        public void ResetAllTriggers()
        {
            _triggeredLevels.Clear();
            _lastCheckedLevel = 0;
        }
    }
}
