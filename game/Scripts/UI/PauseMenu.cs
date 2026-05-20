using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Core;
using DaotuGame.Systems;

namespace DaotuGame.UI
{
    /// <summary>
    /// 暂停菜单 - 管理游戏暂停状态和菜单交互
    /// 挂在暂停面板GameObject上，按ESC打开/关闭
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        [Header("UI References")]
        public Button continueButton;   // 继续游戏按钮
        public Button saveButton;       // 保存游戏按钮
        public Button quitButton;       // 退出游戏按钮
        public Text titleText;          // 标题文本

        [Header("Settings")]
        public KeyCode toggleKey = KeyCode.Escape;  // 切换快捷键

        // 状态
        private bool isPaused = false;

        /// <summary>
        /// 暂停菜单是否打开
        /// </summary>
        public bool IsPaused => isPaused;

        protected void Awake()
        {
            InitializeButtons();
        }

        protected void Update()
        {
            // 按ESC切换暂停菜单
            if (Input.GetKeyDown(toggleKey))
            {
                Toggle();
            }
        }

        /// <summary>
        /// 初始化按钮事件
        /// </summary>
        private void InitializeButtons()
        {
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(Resume);
            }

            if (saveButton != null)
            {
                saveButton.onClick.AddListener(SaveGame);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitGame);
            }

            // 设置标题
            if (titleText != null)
            {
                titleText.text = "游戏暂停";
            }
        }

        /// <summary>
        /// 打开/关闭暂停菜单
        /// </summary>
        public void Toggle()
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }

        /// <summary>
        /// 暂停游戏 - 打开暂停菜单并停止时间
        /// </summary>
        public void Pause()
        {
            isPaused = true;
            gameObject.SetActive(true);
            Time.timeScale = 0f;

            // 通知GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PauseGame();
            }

            Debug.Log("游戏已暂停");
        }

        /// <summary>
        /// 继续游戏 - 关闭暂停菜单并恢复时间
        /// </summary>
        public void Resume()
        {
            isPaused = false;
            gameObject.SetActive(false);
            Time.timeScale = 1f;

            // 通知GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ResumeGame();
            }

            Debug.Log("游戏已继续");
        }

        /// <summary>
        /// 保存游戏
        /// </summary>
        public void SaveGame()
        {
            if (SaveSystem.Instance != null) SaveSystem.Instance.SaveGame();
            Debug.Log("通过暂停菜单保存游戏");
        }

        /// <summary>
        /// 退出游戏 - 返回主菜单
        /// </summary>
        public void QuitGame()
        {
            // 恢复时间缩放，避免影响其他场景
            Time.timeScale = 1f;
            isPaused = false;

            // 通知GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CurrentState = GameState.MainMenu;
            }

            // 加载主菜单场景（场景名根据项目实际情况修改）
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");

            Debug.Log("退出到主菜单");
        }

        /// <summary>
        /// 自动创建暂停菜单UI（如果没有手动配置）
        /// </summary>
        public void CreateDefaultUI()
        {
            // 创建背景遮罩
            GameObject bgObj = new GameObject("Background");
            bgObj.transform.SetParent(transform);
            Image bgImage = bgObj.AddComponent<Image>();
            bgImage.color = new Color(0, 0, 0, 0.7f);
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;

            // 创建面板容器
            GameObject panelObj = new GameObject("MenuPanel");
            panelObj.transform.SetParent(transform);
            RectTransform panelRect = panelObj.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(300, 250);
            Image panelImage = panelObj.AddComponent<Image>();
            panelImage.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);

            // 创建标题
            GameObject titleObj = new GameObject("TitleText");
            titleObj.transform.SetParent(panelObj.transform);
            titleText = titleObj.AddComponent<Text>();
            titleText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            titleText.fontSize = 28;
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.color = Color.white;
            titleText.text = "游戏暂停";
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.8f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.sizeDelta = Vector2.zero;

            // 创建继续按钮
            continueButton = CreateButton("ContinueButton", panelObj.transform, new Vector2(0, 0.15f), "继续游戏");
            continueButton.onClick.AddListener(Resume);

            // 创建保存按钮
            saveButton = CreateButton("SaveButton", panelObj.transform, new Vector2(0, -0.2f), "保存游戏");
            saveButton.onClick.AddListener(SaveGame);

            // 创建退出按钮
            quitButton = CreateButton("QuitButton", panelObj.transform, new Vector2(0, -0.55f), "退出游戏");
            quitButton.onClick.AddListener(QuitGame);
        }

        /// <summary>
        /// 创建按钮辅助方法
        /// </summary>
        private Button CreateButton(string name, Transform parent, Vector2 anchorOffset, string text)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent);

            RectTransform btnRect = btnObj.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.2f, 0.5f + anchorOffset.y - 0.08f);
            btnRect.anchorMax = new Vector2(0.8f, 0.5f + anchorOffset.y + 0.08f);
            btnRect.sizeDelta = Vector2.zero;

            Image btnImage = btnObj.AddComponent<Image>();
            btnImage.color = new Color(0.3f, 0.3f, 0.4f, 1f);

            Button btn = btnObj.AddComponent<Button>();

            // 按钮颜色过渡
            ColorBlock colors = btn.colors;
            colors.normalColor = new Color(0.3f, 0.3f, 0.4f, 1f);
            colors.highlightedColor = new Color(0.4f, 0.4f, 0.5f, 1f);
            colors.pressedColor = new Color(0.2f, 0.2f, 0.3f, 1f);
            btn.colors = colors;

            // 按钮文本
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform);
            Text btnText = textObj.AddComponent<Text>();
            btnText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            btnText.fontSize = 20;
            btnText.alignment = TextAnchor.MiddleCenter;
            btnText.color = Color.white;
            btnText.text = text;
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            return btn;
        }
    }
}
