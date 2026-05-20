using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Quest;

namespace DaotuGame.UI
{
    /// <summary>
    /// 任务追踪UI - 显示当前已接取任务的名称、描述和进度
    /// 按Q键切换显示/隐藏
    /// 自动创建Canvas（ScreenSpaceOverlay），无需手动配置
    /// </summary>
    public class QuestTrackerUI : MonoBehaviour
    {
        // UI组件引用
        private Canvas _canvas;
        private GameObject _panel;
        private Text _headerText;
        private Text _questNameText;
        private Text _questDescText;
        private Text _questProgressText;
        private Text _noQuestText;

        // 缓存的进度数据
        private int _lastProgress = -1;
        private int _lastTarget = -1;
        private string _lastQuestName = "";

        // 显示状态
        private bool _isVisible = true;

        // 字体缓存
        private Font _font;

        protected virtual void Awake()
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            CreateCanvas();
            CreatePanel();
            CreateContent();
            RegisterEvents();
            RefreshDisplay();
        }

        protected virtual void Update()
        {
            // Q键切换显示
            if (Input.GetKeyDown(KeyCode.Q))
            {
                _isVisible = !_isVisible;
                if (_panel != null)
                {
                    _panel.SetActive(_isVisible);
                }
            }
        }

        protected virtual void OnDestroy()
        {
            UnregisterEvents();
        }

        /// <summary>
        /// 创建Canvas（ScreenSpaceOverlay），如果场景中已存在则复用
        /// </summary>
        private void CreateCanvas()
        {
            _canvas = FindObjectOfType<Canvas>();
            if (_canvas == null)
            {
                GameObject canvasObj = new GameObject("QuestTracker Canvas");
                _canvas = canvasObj.AddComponent<Canvas>();
                _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<CanvasScaler>();
                canvasObj.AddComponent<GraphicRaycaster>();
                Debug.Log("[QuestTrackerUI] Canvas 自动创建完成");
            }
        }

        /// <summary>
        /// 创建半透明深色背景面板（左上角，围墙外面）
        /// </summary>
        private void CreatePanel()
        {
            _panel = new GameObject("QuestTrackerPanel");
            _panel.transform.SetParent(_canvas.transform, false);

            RectTransform panelRect = _panel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0f, 1f);
            panelRect.anchorMax = new Vector2(0f, 1f);
            panelRect.pivot = new Vector2(0f, 1f);
            panelRect.anchoredPosition = new Vector2(10f, -10f);
            panelRect.sizeDelta = new Vector2(280f, 180f);

            // 半透明深色背景
            Image bgImage = _panel.AddComponent<Image>();
            Texture2D bgTex = new Texture2D(1, 1);
            bgTex.SetPixel(0, 0, new Color(0.1f, 0.1f, 0.15f, 0.85f));
            bgTex.Apply();
            bgImage.sprite = Sprite.Create(bgTex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            bgImage.color = new Color(0.1f, 0.1f, 0.15f, 0.85f);
        }

        /// <summary>
        /// 创建面板内容：标题、任务名称、描述、进度、无任务提示
        /// </summary>
        private void CreateContent()
        {
            float yOffset = -25f;

            // 标题："当前任务:"
            _headerText = CreateTextElement("Header", _panel.transform,
                "当前任务:", 18, TextAnchor.UpperLeft,
                new Color(1f, 0.9f, 0.5f, 1f),
                new Vector2(10f, yOffset), new Vector2(260f, 25f));

            yOffset -= 30f;

            // 任务名称
            _questNameText = CreateTextElement("QuestName", _panel.transform,
                "", 16, TextAnchor.UpperLeft,
                new Color(0.6f, 0.8f, 1f, 1f),
                new Vector2(10f, yOffset), new Vector2(260f, 22f));

            yOffset -= 25f;

            // 任务描述
            _questDescText = CreateTextElement("QuestDesc", _panel.transform,
                "", 13, TextAnchor.UpperLeft,
                new Color(0.85f, 0.85f, 0.85f, 1f),
                new Vector2(10f, yOffset), new Vector2(260f, 50f));

            yOffset -= 55f;

            // 任务进度
            _questProgressText = CreateTextElement("QuestProgress", _panel.transform,
                "", 15, TextAnchor.UpperLeft,
                new Color(0.4f, 1f, 0.4f, 1f),
                new Vector2(10f, yOffset), new Vector2(260f, 22f));

            // 无任务提示（默认隐藏）
            _noQuestText = CreateTextElement("NoQuest", _panel.transform,
                "暂无任务", 16, TextAnchor.MiddleCenter,
                new Color(0.6f, 0.6f, 0.6f, 1f),
                new Vector2(0f, -80f), new Vector2(280f, 80f));
            _noQuestText.gameObject.SetActive(false);
        }

        /// <summary>
        /// 创建Text UI元素的辅助方法
        /// </summary>
        private Text CreateTextElement(string name, Transform parent, string text,
            int fontSize, TextAnchor alignment, Color color,
            Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);

            Text textComponent = textObj.AddComponent<Text>();
            textComponent.text = text;
            textComponent.font = _font;
            textComponent.fontSize = fontSize;
            textComponent.alignment = alignment;
            textComponent.color = color;
            textComponent.horizontalOverflow = HorizontalWrapMode.Wrap;
            textComponent.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform rect = textComponent.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;

            return textComponent;
        }

        /// <summary>
        /// 注册QuestManager事件
        /// </summary>
        private void RegisterEvents()
        {
            // 延迟注册，等待QuestManager初始化
            StartCoroutine(DelayedRegister());
        }

        private System.Collections.IEnumerator DelayedRegister()
        {
            // 等待几帧，确保QuestManager已创建
            for (int i = 0; i < 10; i++)
            {
                yield return null;
                if (QuestManager.Instance != null)
                {
                    QuestManager.Instance.OnQuestAccepted.AddListener(OnQuestAccepted);
                    QuestManager.Instance.OnQuestProgress.AddListener(OnQuestProgress);
                    QuestManager.Instance.OnQuestCompleted.AddListener(OnQuestCompleted);
                    Debug.Log("[QuestTrackerUI] 已注册QuestManager事件");
                    RefreshDisplay();
                    yield break;
                }
            }
            Debug.LogWarning("[QuestTrackerUI] 未找到QuestManager实例，事件注册失败");
        }

        /// <summary>
        /// 取消注册QuestManager事件
        /// </summary>
        private void UnregisterEvents()
        {
            if (QuestManager.Instance != null)
            {
                QuestManager.Instance.OnQuestAccepted.RemoveListener(OnQuestAccepted);
                QuestManager.Instance.OnQuestProgress.RemoveListener(OnQuestProgress);
                QuestManager.Instance.OnQuestCompleted.RemoveListener(OnQuestCompleted);
            }
        }

        /// <summary>
        /// 任务被接取时的回调
        /// </summary>
        private void OnQuestAccepted(QuestData quest)
        {
            Debug.Log($"[QuestTrackerUI] 任务已接取: {quest.questName}");
            RefreshDisplay();
        }

        /// <summary>
        /// 任务进度更新时的回调
        /// </summary>
        private void OnQuestProgress(QuestData quest, int current, int target)
        {
            // 仅在进度变化时更新UI，避免不必要的刷新
            if (current != _lastProgress || target != _lastTarget)
            {
                _lastProgress = current;
                _lastTarget = target;
                UpdateProgressText(quest, current, target);
            }
        }

        /// <summary>
        /// 任务完成时的回调
        /// </summary>
        private void OnQuestCompleted(QuestData quest)
        {
            Debug.Log($"[QuestTrackerUI] 任务已完成: {quest.questName}");
            _lastProgress = -1;
            _lastTarget = -1;
            _lastQuestName = "";
            RefreshDisplay();
        }

        /// <summary>
        /// 刷新整个任务追踪面板的显示
        /// </summary>
        private void RefreshDisplay()
        {
            if (QuestManager.Instance == null) return;

            QuestData quest = QuestManager.Instance.currentQuest;

            if (quest == null)
            {
                // 无任务状态 - 检查是否有刚完成的任务待交付
                ShowNoQuest();
            }
            else
            {
                // 有任务状态
                ShowQuestInfo(quest);
            }
        }

        /// <summary>
        /// 显示"暂无任务"
        /// </summary>
        private void ShowNoQuest()
        {
            if (_questNameText != null) _questNameText.gameObject.SetActive(false);
            if (_questDescText != null) _questDescText.gameObject.SetActive(false);
            if (_questProgressText != null) _questProgressText.gameObject.SetActive(false);
            if (_noQuestText != null)
            {
                _noQuestText.gameObject.SetActive(true);
                _noQuestText.text = "暂无任务\n\n去找村长或任务发布者接任务吧！";
            }
        }

        /// <summary>
        /// 显示任务信息
        /// </summary>
        private void ShowQuestInfo(QuestData quest)
        {
            if (_noQuestText != null) _noQuestText.gameObject.SetActive(false);
            if (_questNameText != null)
            {
                _questNameText.gameObject.SetActive(true);
                _questNameText.text = quest.questName;
                _lastQuestName = quest.questName;
            }
            if (_questDescText != null)
            {
                _questDescText.gameObject.SetActive(true);
                _questDescText.text = quest.description;
            }
            if (_questProgressText != null)
            {
                _questProgressText.gameObject.SetActive(true);
                // 获取当前进度
                int currentProgress = GetCurrentProgress();
                UpdateProgressText(quest, currentProgress, quest.targetCount);
            }
        }

        /// <summary>
        /// 更新进度文字
        /// </summary>
        private void UpdateProgressText(QuestData quest, int current, int target)
        {
            if (_questProgressText == null) return;

            string typeLabel = GetQuestTypeLabel(quest.questType);

            // 进度完成时显示交付提示
            if (current >= target)
            {
                _questProgressText.text = $"{typeLabel}: {current}/{target} ✓\n<color=#FFD700>去找NPC交付任务！</color>";
                _questProgressText.color = new Color(1f, 0.85f, 0.2f, 1f);
            }
            else
            {
                _questProgressText.text = $"{typeLabel}: {current}/{target}";
                _questProgressText.color = new Color(0.4f, 1f, 0.4f, 1f);
            }
        }

        /// <summary>
        /// 获取当前任务的进度值
        /// </summary>
        private int GetCurrentProgress()
        {
            if (QuestManager.Instance == null || QuestManager.Instance.currentQuest == null)
                return 0;

            switch (QuestManager.Instance.currentQuest.questType)
            {
                case QuestType.Collect:
                    return QuestManager.Instance.collectCount;
                default:
                    return QuestManager.Instance.killCount;
            }
        }

        /// <summary>
        /// 获取任务类型的中文标签
        /// </summary>
        private string GetQuestTypeLabel(QuestType type)
        {
            switch (type)
            {
                case QuestType.Kill:
                    return "击杀进度";
                case QuestType.Collect:
                    return "收集进度";
                case QuestType.Talk:
                    return "对话进度";
                case QuestType.Boss:
                    return "Boss进度";
                default:
                    return "进度";
            }
        }
    }
}
