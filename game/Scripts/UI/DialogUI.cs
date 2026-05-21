using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using DaotuGame.NPC;

namespace DaotuGame.UI
{
    /// <summary>
    /// 对话 UI 系统 - 显示 NPC 对话、任务选项
    /// 支持逐字显示、多页对话、选项分支
    /// </summary>
    public class DialogUI : MonoBehaviour
    {
        [Header("UI 引用")]
        public Canvas canvas;
        public GameObject dialogPanel;
        public Image npcPortrait;      // NPC 头像
        public Text npcNameText;       // NPC 名字
        public Text dialogText;        // 对话内容
        public Text continueTipText;   // "按 F 继续" 提示
        public GameObject optionsPanel; // 选项面板
        public Button[] optionButtons;  // 选项按钮数组（最多 4 个）

        [Header("配置")]
        public float textSpeed = 0.05f;     // 逐字显示速度（秒/字）
        public int maxOptions = 4;           // 最大选项数
        public KeyCode interactKey = KeyCode.F; // 交互键
        public KeyCode closeKey = KeyCode.Escape; // 关闭键

        [Header("状态")]
        public bool isDialogOpen = false;
        public bool isTyping = false;       // 是否正在逐字显示

        // 当前对话数据
        private string _currentDialogText = "";
        private int _currentPage = 0;
        private int _totalPages = 1;
        private string[] _dialogPages;
        
        // 当前 NPC
        private QuestNPC _currentNPC;

        // 单例
        public static DialogUI Instance { get; private set; }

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
            if (dialogPanel != null)
            {
                dialogPanel.SetActive(false);
            }
            if (optionsPanel != null)
            {
                optionsPanel.SetActive(false);
            }

            // 绑定选项按钮事件
            for (int i = 0; i < optionButtons.Length; i++)
            {
                int index = i; // 闭包需要
                optionButtons[i].onClick.AddListener(() => OnOptionClicked(index));
            }
        }

        protected void Update()
        {
            if (!isDialogOpen) return;

            // 按 ESC 关闭对话
            if (Input.GetKeyDown(closeKey))
            {
                CloseDialog();
                return;
            }

            // 按 F 键继续（跳过逐字显示或下一页）
            if (Input.GetKeyDown(interactKey))
            {
                if (isTyping)
                {
                    // 正在逐字显示时，按 F 立即显示完整文本
                    StopCoroutine(TypeWriterEffect());
                    dialogText.text = _currentDialogText;
                    isTyping = false;
                }
                else
                {
                    // 显示完整文本后，按 F 翻到下一页
                    NextPage();
                }
            }
        }

        /// <summary>
        /// 自动创建 Canvas 和 UI 元素（用于测试）
        /// </summary>
        private void AutoCreateCanvas()
        {
            // 创建 Canvas
            GameObject canvasObj = new GameObject("DialogCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            // 创建对话框
            CreateDialogPanel();
            CreateOptionsPanel();

            Debug.Log("[DialogUI] Canvas 和 UI 元素自动创建完成");
        }

        /// <summary>
        /// 创建对话框面板
        /// </summary>
        private void CreateDialogPanel()
        {
            dialogPanel = new GameObject("DialogPanel");
            dialogPanel.transform.SetParent(canvas.transform, false);

            RectTransform rect = dialogPanel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(1f, 0.3f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0, 0);
            rect.sizeDelta = new Vector2(0, 0);

            // 背景
            Image bg = dialogPanel.AddComponent<Image>();
            bg.color = new Color(0.05f, 0.05f, 0.1f, 0.95f);

            // NPC 头像（左侧）
            GameObject portraitObj = new GameObject("NPCPortrait");
            portraitObj.transform.SetParent(dialogPanel.transform, false);
            RectTransform portraitRect = portraitObj.AddComponent<RectTransform>();
            portraitRect.anchorMin = new Vector2(0f, 0f);
            portraitRect.anchorMax = new Vector2(0f, 1f);
            portraitRect.sizeDelta = new Vector2(120, -40);
            portraitRect.anchoredPosition = new Vector2(70, 20);

            npcPortrait = portraitObj.AddComponent<Image>();
            npcPortrait.color = new Color(1, 1, 1, 0.3f); // 默认半透明

            // NPC 名字（头像上方）
            GameObject nameObj = new GameObject("NPCName");
            nameObj.transform.SetParent(portraitObj.transform, false);
            RectTransform nameRect = nameObj.AddComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0.5f, 1f);
            nameRect.anchorMax = new Vector2(0.5f, 1f);
            nameRect.pivot = new Vector2(0.5f, 1f);
            nameRect.anchoredPosition = new Vector2(0, -10);
            nameRect.sizeDelta = new Vector2(140, 30);

            npcNameText = nameObj.AddComponent<Text>();
            npcNameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            npcNameText.fontSize = 18;
            npcNameText.alignment = TextAnchor.UpperCenter;
            npcNameText.color = new Color(1f, 0.9f, 0.5f, 1f);
            npcNameText.text = "NPC";

            // 对话内容（右侧）
            GameObject textObj = new GameObject("DialogText");
            textObj.transform.SetParent(dialogPanel.transform, false);
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0.35f, 0.15f);
            textRect.anchorMax = new Vector2(0.98f, 0.85f);
            textRect.pivot = new Vector2(0f, 1f);
            textRect.anchoredPosition = new Vector2(10, -10);
            textRect.sizeDelta = new Vector2(-20, -20);

            dialogText = textObj.AddComponent<Text>();
            dialogText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            dialogText.fontSize = 16;
            dialogText.alignment = TextAnchor.UpperLeft;
            dialogText.color = new Color(0.95f, 0.95f, 0.95f, 1f);
            dialogText.horizontalOverflow = HorizontalWrapMode.Wrap;
            dialogText.verticalOverflow = VerticalWrapMode.Overflow;
            dialogText.text = "";

            // 继续提示（右下角）
            GameObject tipObj = new GameObject("ContinueTip");
            tipObj.transform.SetParent(dialogPanel.transform, false);
            RectTransform tipRect = tipObj.AddComponent<RectTransform>();
            tipRect.anchorMin = new Vector2(0.9f, 0f);
            tipRect.anchorMax = new Vector2(1f, 0.15f);
            tipRect.pivot = new Vector2(1f, 0f);
            tipRect.anchoredPosition = new Vector2(-10, 10);
            tipRect.sizeDelta = new Vector2(-20, 20);

            continueTipText = tipObj.AddComponent<Text>();
            continueTipText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            continueTipText.fontSize = 14;
            continueTipText.alignment = TextAnchor.MiddleRight;
            continueTipText.color = new Color(0.7f, 0.7f, 0.7f, 1f);
            continueTipText.text = "按 [F] 继续";
            continueTipText.gameObject.SetActive(false);
        }

        /// <summary>
        /// 创建选项面板
        /// </summary>
        private void CreateOptionsPanel()
        {
            optionsPanel = new GameObject("OptionsPanel");
            optionsPanel.transform.SetParent(canvas.transform, false);

            RectTransform rect = optionsPanel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.3f);
            rect.anchorMax = new Vector2(0.5f, 0.6f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0, 0);
            rect.sizeDelta = new Vector2(400, 200);

            // 选项按钮（最多 4 个）
            optionButtons = new Button[maxOptions];
            for (int i = 0; i < maxOptions; i++)
            {
                GameObject btnObj = new GameObject($"Option{i + 1}");
                btnObj.transform.SetParent(optionsPanel.transform, false);

                RectTransform btnRect = btnObj.AddComponent<RectTransform>();
                btnRect.anchorMin = new Vector2(0f, 1f - (i + 1) * 0.25f);
                btnRect.anchorMax = new Vector2(1f, 1f - i * 0.25f);
                btnRect.sizeDelta = new Vector2(-20, -10);
                btnRect.anchoredPosition = new Vector2(0, -(i * 50));

                // 背景
                Image bg = btnObj.AddComponent<Image>();
                bg.color = new Color(0.2f, 0.2f, 0.3f, 0.9f);

                // 按钮组件
                Button btn = btnObj.AddComponent<Button>();
                optionButtons[i] = btn;

                // 文本
                GameObject textObj = new GameObject("Text");
                textObj.transform.SetParent(btnObj.transform, false);
                RectTransform textRect = textObj.AddComponent<RectTransform>();
                textRect.anchorMin = new Vector2(0f, 0f);
                textRect.anchorMax = new Vector2(1f, 1f);
                textRect.sizeDelta = new Vector2(-20, -10);

                Text text = textObj.AddComponent<Text>();
                text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                text.fontSize = 15;
                text.alignment = TextAnchor.MiddleCenter;
                text.color = new Color(0.9f, 0.9f, 0.9f, 1f);
                text.text = $"选项 {i + 1}";

                // 按钮颜色
                ColorBlock colors = btn.colors;
                colors.normalColor = new Color(0.2f, 0.2f, 0.3f, 0.9f);
                colors.highlightedColor = new Color(0.3f, 0.3f, 0.4f, 1f);
                colors.pressedColor = new Color(0.4f, 0.4f, 0.5f, 1f);
                btn.colors = colors;

                btnObj.SetActive(false);
            }
        }

        /// <summary>
        /// 打开对话（简单文本，无选项）
        /// </summary>
        public void ShowDialog(string text, QuestNPC npc = null)
        {
            OpenDialog();
            _currentNPC = npc;
            
            if (npc != null)
            {
                npcNameText.text = npc.npcName;
            }

            _dialogPages = new string[] { text };
            _currentPage = 0;
            _totalPages = 1;
            _currentDialogText = text;

            StartCoroutine(TypeWriterEffect());
        }

        /// <summary>
        /// 打开对话（多页模式）
        /// </summary>
        public void ShowDialog(string[] pages, QuestNPC npc = null)
        {
            OpenDialog();
            _currentNPC = npc;

            if (npc != null)
            {
                npcNameText.text = npc.npcName;
            }

            _dialogPages = pages;
            _currentPage = 0;
            _totalPages = pages.Length;
            _currentDialogText = pages[0];

            StartCoroutine(TypeWriterEffect());
        }

        /// <summary>
        /// 打开对话（带选项）
        /// </summary>
        public void ShowDialogWithOptions(string text, string[] options, System.Action[] callbacks, QuestNPC npc = null)
        {
            ShowDialog(text, npc);
            ShowOptions(options, callbacks);
        }

        /// <summary>
        /// 显示选项
        /// </summary>
        private void ShowOptions(string[] options, System.Action[] callbacks)
        {
            if (optionsPanel == null) return;

            optionsPanel.SetActive(true);

            for (int i = 0; i < options.Length && i < maxOptions; i++)
            {
                // 设置按钮文本
                Text btnText = optionButtons[i].GetComponentInChildren<Text>();
                btnText.text = options[i];

                // 移除旧监听，添加新监听
                optionButtons[i].onClick.RemoveAllListeners();
                int index = i; // 闭包需要
                optionButtons[i].onClick.AddListener(() =>
                {
                    callbacks[index]?.Invoke();
                    CloseDialog();
                });

                optionButtons[i].gameObject.SetActive(true);
            }

            // 隐藏未使用的按钮
            for (int i = options.Length; i < maxOptions; i++)
            {
                optionButtons[i].gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 逐字显示效果
        /// </summary>
        private IEnumerator TypeWriterEffect()
        {
            isTyping = true;
            dialogText.text = "";
            continueTipText.gameObject.SetActive(false);

            foreach (char c in _currentDialogText)
            {
                dialogText.text += c;
                yield return new WaitForSeconds(textSpeed);
            }

            isTyping = false;
            continueTipText.gameObject.SetActive(true);
        }

        /// <summary>
        /// 翻到下一页
        /// </summary>
        private void NextPage()
        {
            if (_currentPage >= _totalPages - 1)
            {
                // 已经是最后一页
                if (optionsPanel.activeSelf)
                {
                    // 有选项时不自动关闭
                    return;
                }
                CloseDialog();
            }
            else
            {
                _currentPage++;
                _currentDialogText = _dialogPages[_currentPage];
                StartCoroutine(TypeWriterEffect());
            }
        }

        /// <summary>
        /// 选项被点击
        /// </summary>
        private void OnOptionClicked(int index)
        {
            Debug.Log($"[DialogUI] 选项 {index} 被点击");
            // 回调已在 ShowOptions 中绑定
        }

        /// <summary>
        /// 打开对话框
        /// </summary>
        private void OpenDialog()
        {
            if (dialogPanel != null)
            {
                dialogPanel.SetActive(true);
            }
            isDialogOpen = true;

            // 暂停游戏（可选）
            // Time.timeScale = 0f;
        }

        /// <summary>
        /// 关闭对话
        /// </summary>
        public void CloseDialog()
        {
            if (dialogPanel != null)
            {
                dialogPanel.SetActive(false);
            }
            if (optionsPanel != null)
            {
                optionsPanel.SetActive(false);
            }

            isDialogOpen = false;
            isTyping = false;

            // 恢复游戏（可选）
            // Time.timeScale = 1f;

            Debug.Log("[DialogUI] 对话已关闭");
        }

        /// <summary>
        /// 设置 NPC 头像
        /// </summary>
        public void SetNPCPortrait(Sprite portrait)
        {
            if (npcPortrait != null && portrait != null)
            {
                npcPortrait.sprite = portrait;
                npcPortrait.color = new Color(1, 1, 1, 1);
            }
        }
    }
}
