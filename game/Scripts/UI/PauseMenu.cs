using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Systems;

namespace DaotuGame.UI
{
    /// <summary>
    /// 暂停菜单 - 暂停/继续/退出游戏
    /// 按 ESC 键打开
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        [Header("UI 引用")]
        public Canvas canvas;
        public GameObject pausePanel;
        public Button resumeButton;
        public Button saveButton;
        public Button loadButton;
        public Button quitButton;
        public Text pauseTitleText;

        [Header("配置")]
        public KeyCode pauseKey = KeyCode.Escape; // 暂停键
        public bool allowSave = true;             // 允许保存
        public bool allowLoad = true;             // 允许加载
        public bool allowQuit = true;             // 允许退出

        // 状态
        private bool _isPaused = false;
        private float _unscaledTime = 1f;

        // 单例
        public static PauseMenu Instance { get; private set; }

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            // 自动创建 UI（如果未设置）
            if (canvas == null)
            {
                AutoCreateUI();
            }
        }

        protected void Start()
        {
            // 绑定按钮事件
            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(ResumeGame);
            }
            if (saveButton != null)
            {
                saveButton.onClick.AddListener(SaveGame);
            }
            if (loadButton != null)
            {
                loadButton.onClick.AddListener(LoadGame);
            }
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitGame);
            }

            // 初始状态
            if (pausePanel != null)
            {
                pausePanel.SetActive(false);
            }
        }

        protected void Update()
        {
            // 按暂停键切换暂停状态
            if (Input.GetKeyDown(pauseKey))
            {
                if (_isPaused)
                {
                    ResumeGame();
                }
                else
                {
                    PauseGame();
                }
            }
        }

        #region 游戏控制

        /// <summary>
        /// 暂停游戏
        /// </summary>
        public void PauseGame()
        {
            _isPaused = true;
            Time.timeScale = 0f;

            if (pausePanel != null)
            {
                pausePanel.SetActive(true);
            }

            Debug.Log("[暂停菜单] 游戏已暂停");
        }

        /// <summary>
        /// 继续游戏
        /// </summary>
        public void ResumeGame()
        {
            _isPaused = false;
            Time.timeScale = 1f;

            if (pausePanel != null)
            {
                pausePanel.SetActive(false);
            }

            Debug.Log("[暂停菜单] 游戏已继续");
        }

        /// <summary>
        /// 保存游戏
        /// </summary>
        public void SaveGame()
        {
            if (!allowSave) return;

            var saveSystem = SaveSystem.Instance;
            if (saveSystem != null)
            {
                saveSystem.ManualSave();
                
                // 显示保存成功提示
                ShowStatusMessage("游戏已保存 ✓");
            }
            else
            {
                ShowStatusMessage("保存失败：存档系统未找到");
            }
        }

        /// <summary>
        /// 加载游戏
        /// </summary>
        public void LoadGame()
        {
            if (!allowLoad) return;

            var saveSystem = SaveSystem.Instance;
            if (saveSystem != null)
            {
                saveSystem.LoadGame();
                ResumeGame();
                ShowStatusMessage("游戏已加载 ✓");
            }
            else
            {
                ShowStatusMessage("加载失败：存档系统未找到");
            }
        }

        /// <summary>
        /// 退出游戏
        /// </summary>
        public void QuitGame()
        {
            if (!allowQuit) return;

            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif

            Debug.Log("[暂停菜单] 游戏已退出");
        }

        #endregion

        #region 状态提示

        /// <summary>
        /// 显示状态消息
        /// </summary>
        private void ShowStatusMessage(string message)
        {
            if (pauseTitleText != null)
            {
                pauseTitleText.text = message;
                Invoke(nameof(ResetTitle), 2f);
            }
        }

        /// <summary>
        /// 重置标题
        /// </summary>
        private void ResetTitle()
        {
            if (pauseTitleText != null)
            {
                pauseTitleText.text = "游戏暂停";
            }
        }

        #endregion

        #region 自动创建 UI

        private void AutoCreateUI()
        {
            // 创建 Canvas
            GameObject canvasObj = new GameObject("PauseCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            // 暂停面板（半透明背景）
            pausePanel = new GameObject("PausePanel");
            pausePanel.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = pausePanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0f, 0f);
            panelRect.anchorMax = new Vector2(1f, 1f);
            panelRect.sizeDelta = new Vector2(0, 0);

            Image bg = pausePanel.AddComponent<Image>();
            bg.color = new Color(0f, 0f, 0f, 0.7f); // 半透明黑色

            // 菜单容器（居中）
            GameObject menuContainer = new GameObject("MenuContainer");
            menuContainer.transform.SetParent(pausePanel.transform, false);
            RectTransform containerRect = menuContainer.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.5f, 0.5f);
            containerRect.anchorMax = new Vector2(0.5f, 0.5f);
            containerRect.pivot = new Vector2(0.5f, 0.5f);
            containerRect.anchoredPosition = new Vector2(0, 0);
            containerRect.sizeDelta = new Vector2(300f, 400f);

            // 标题
            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(menuContainer.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0, -20);
            titleRect.sizeDelta = new Vector2(0, 50f);
            Text title = titleObj.AddComponent<Text>();
            title.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            title.fontSize = 36;
            title.alignment = TextAnchor.MiddleCenter;
            title.color = new Color(1f, 0.9f, 0.5f, 1f);
            title.text = "游戏暂停";
            pauseTitleText = title;

            // 按钮配置
            float buttonHeight = 50f;
            float buttonSpacing = 15f;
            float yOffset = -90f;

            // 继续按钮
            resumeButton = CreateButton("ResumeButton", menuContainer.transform, "继续游戏", yOffset);
            yOffset -= (buttonHeight + buttonSpacing);

            // 保存按钮
            if (allowSave)
            {
                saveButton = CreateButton("SaveButton", menuContainer.transform, "保存游戏", yOffset);
                yOffset -= (buttonHeight + buttonSpacing);
            }

            // 加载按钮
            if (allowLoad)
            {
                loadButton = CreateButton("LoadButton", menuContainer.transform, "加载游戏", yOffset);
                yOffset -= (buttonHeight + buttonSpacing);
            }

            // 退出按钮
            if (allowQuit)
            {
                quitButton = CreateButton("QuitButton", menuContainer.transform, "退出游戏", yOffset);
            }

            Debug.Log("[暂停菜单] UI 自动创建完成");
        }

        private Button CreateButton(string name, Transform parent, string text, float yOffset)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);
            RectTransform rect = btnObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0, yOffset);
            rect.sizeDelta = new Vector2(0, 50f);

            // 背景
            Image bg = btnObj.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.3f, 0.9f);

            // 按钮组件
            Button btn = btnObj.AddComponent<Button>();

            // 文字
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform, false);
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0f, 0f);
            textRect.anchorMax = new Vector2(1f, 1f);
            Text t = textObj.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = 20;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = new Color(0.9f, 0.9f, 0.9f, 1f);
            t.text = text;

            // 按钮颜色
            ColorBlock colors = btn.colors;
            colors.normalColor = new Color(0.2f, 0.2f, 0.3f, 0.9f);
            colors.highlightedColor = new Color(0.3f, 0.3f, 0.4f, 1f);
            colors.pressedColor = new Color(0.4f, 0.4f, 0.5f, 1f);
            btn.colors = colors;

            return btn;
        }

        #endregion

        protected void OnDestroy()
        {
            // 恢复时间流速
            Time.timeScale = 1f;
        }
    }
}
