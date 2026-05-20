using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DaotuGame.NPC
{
    /// <summary>
    /// 对话界面 - 单例，管理对话UI的显示和交互
    /// 自动创建Canvas UI，包含对话框、说话人名字、对话内容、选项按钮
    /// </summary>
    public class DialogueUI : MonoBehaviour
    {
        public static DialogueUI Instance { get; private set; }

        [Header("打字机效果设置")]
        public float typeSpeed = 0.05f;       // 每个字符的显示间隔
        public float continueDelay = 0.3f;    // 完成显示后的继续提示延迟

        // UI根节点
        private Canvas _canvas;
        private CanvasScaler _canvasScaler;

        // 对话框UI元素
        private GameObject _dialoguePanel;
        private Image _dialogueBackground;
        private Text _speakerText;
        private Text _contentText;
        private Text _continueHint;

        // 选项按钮
        private GameObject _choicePanel;
        private List<GameObject> _choiceButtons = new List<GameObject>();

        // 对话状态
        private DialogueData _currentDialogue;
        private int _currentLineIndex = 0;
        private bool _isTyping = false;
        private bool _isDialogueActive = false;
        private Coroutine _typeCoroutine;
        private bool _waitForChoice = false;

        // 已加载的对话数据缓存（用于ID跳转）
        private Dictionary<string, DialogueData> _dialogueCache = new Dictionary<string, DialogueData>();

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            CreateUI();
            HideDialogue();
        }

        protected void Update()
        {
            if (!_isDialogueActive) return;

            // 等待选项选择时不响应继续
            if (_waitForChoice) return;

            // 点击鼠标左键或按空格继续
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                OnContinue();
            }
        }

        /// <summary>
        /// 创建完整的对话UI
        /// </summary>
        private void CreateUI()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // 创建Canvas
            GameObject canvasObj = new GameObject("DialogueCanvas");
            _canvas = canvasObj.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 100;

            _canvasScaler = canvasObj.AddComponent<CanvasScaler>();
            _canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            _canvasScaler.referenceResolution = new Vector2(1920f, 1080f);

            canvasObj.AddComponent<GraphicRaycaster>();
            canvasObj.transform.SetParent(transform);

            // 创建对话框面板
            CreateDialoguePanel(font);

            // 创建选项面板
            CreateChoicePanel(font);
        }

        /// <summary>
        /// 创建对话框面板（底部半透明黑色背景）
        /// </summary>
        private void CreateDialoguePanel(Font font)
        {
            _dialoguePanel = new GameObject("DialoguePanel");
            _dialoguePanel.transform.SetParent(_canvas.transform, false);

            RectTransform panelRect = _dialoguePanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0f, 0f);
            panelRect.anchorMax = new Vector2(1f, 0f);
            panelRect.pivot = new Vector2(0.5f, 0f);
            panelRect.sizeDelta = new Vector2(0f, 250f);
            panelRect.anchoredPosition = Vector2.zero;

            // 半透明黑色背景
            _dialogueBackground = _dialoguePanel.AddComponent<Image>();
            _dialogueBackground.color = new Color(0f, 0f, 0f, 0.8f);

            // 说话人名字（左上角，黄色）
            GameObject speakerObj = new GameObject("SpeakerText");
            speakerObj.transform.SetParent(_dialoguePanel.transform, false);

            _speakerText = speakerObj.AddComponent<Text>();
            _speakerText.font = font;
            _speakerText.fontSize = 24;
            _speakerText.fontStyle = FontStyle.Bold;
            _speakerText.alignment = TextAnchor.UpperLeft;
            _speakerText.color = new Color(1f, 0.9f, 0.3f); // 黄色

            RectTransform speakerRect = speakerObj.GetComponent<RectTransform>();
            speakerRect.anchorMin = new Vector2(0f, 1f);
            speakerRect.anchorMax = new Vector2(0f, 1f);
            speakerRect.pivot = new Vector2(0f, 1f);
            speakerRect.sizeDelta = new Vector2(400f, 35f);
            speakerRect.anchoredPosition = new Vector2(30f, -15f);

            // 对话内容（逐字显示）
            GameObject contentObj = new GameObject("ContentText");
            contentObj.transform.SetParent(_dialoguePanel.transform, false);

            _contentText = contentObj.AddComponent<Text>();
            _contentText.font = font;
            _contentText.fontSize = 20;
            _contentText.alignment = TextAnchor.UpperLeft;
            _contentText.color = Color.white;
            _contentText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _contentText.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform contentRect = contentObj.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 0f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 0.5f);
            contentRect.sizeDelta = new Vector2(-60f, -80f);
            contentRect.anchoredPosition = new Vector2(0f, 10f);

            // 继续提示（右下角）
            GameObject hintObj = new GameObject("ContinueHint");
            hintObj.transform.SetParent(_dialoguePanel.transform, false);

            _continueHint = hintObj.AddComponent<Text>();
            _continueHint.font = font;
            _continueHint.fontSize = 16;
            _continueHint.alignment = TextAnchor.MiddleCenter;
            _continueHint.color = new Color(0.7f, 0.7f, 0.7f);
            _continueHint.text = "点击继续...";

            RectTransform hintRect = hintObj.GetComponent<RectTransform>();
            hintRect.anchorMin = new Vector2(1f, 0f);
            hintRect.anchorMax = new Vector2(1f, 0f);
            hintRect.pivot = new Vector2(1f, 0f);
            hintRect.sizeDelta = new Vector2(150f, 30f);
            hintRect.anchoredPosition = new Vector2(-20f, 15f);
        }

        /// <summary>
        /// 创建选项按钮面板
        /// </summary>
        private void CreateChoicePanel(Font font)
        {
            _choicePanel = new GameObject("ChoicePanel");
            _choicePanel.transform.SetParent(_canvas.transform, false);

            RectTransform choiceRect = _choicePanel.AddComponent<RectTransform>();
            choiceRect.anchorMin = new Vector2(0.5f, 0f);
            choiceRect.anchorMax = new Vector2(0.5f, 0f);
            choiceRect.pivot = new Vector2(0.5f, 1f);
            choiceRect.sizeDelta = new Vector2(500f, 0f);
            choiceRect.anchoredPosition = new Vector2(0f, 260f);

            // 预创建3个选项按钮
            for (int i = 0; i < 3; i++)
            {
                GameObject buttonObj = new GameObject($"ChoiceButton_{i}");
                buttonObj.transform.SetParent(_choicePanel.transform, false);

                RectTransform btnRect = buttonObj.AddComponent<RectTransform>();
                btnRect.sizeDelta = new Vector2(460f, 40f);
                btnRect.anchoredPosition = new Vector2(0f, -i * 50f);

                Image btnImage = buttonObj.AddComponent<Image>();
                btnImage.color = new Color(0.2f, 0.2f, 0.3f, 0.9f);

                Button btn = buttonObj.AddComponent<Button>();
                btn.targetGraphic = btnImage;

                // 选项文字
                GameObject textObj = new GameObject("Text");
                textObj.transform.SetParent(buttonObj.transform, false);

                Text btnText = textObj.AddComponent<Text>();
                btnText.font = font;
                btnText.fontSize = 18;
                btnText.alignment = TextAnchor.MiddleCenter;
                btnText.color = new Color(1f, 1f, 0.8f);

                RectTransform textRect = textObj.GetComponent<RectTransform>();
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.sizeDelta = Vector2.zero;

                // 按钮颜色变化效果
                ColorBlock colors = btn.colors;
                colors.normalColor = new Color(0.2f, 0.2f, 0.3f, 0.9f);
                colors.highlightedColor = new Color(0.3f, 0.3f, 0.5f, 0.95f);
                colors.pressedColor = new Color(0.4f, 0.4f, 0.6f, 1f);
                btn.colors = colors;

                buttonObj.SetActive(false);
                _choiceButtons.Add(buttonObj);
            }
        }

        /// <summary>
        /// 显示对话
        /// </summary>
        /// <param name="dialogue">对话数据</param>
        public void ShowDialogue(DialogueData dialogue)
        {
            if (dialogue == null || dialogue.LineCount == 0)
            {
                Debug.LogWarning("对话数据为空或没有对话行。");
                return;
            }

            _currentDialogue = dialogue;
            _currentLineIndex = 0;
            _isDialogueActive = true;
            _waitForChoice = false;

            // 缓存对话数据用于ID跳转
            if (!string.IsNullOrEmpty(dialogue.dialogueId) && !_dialogueCache.ContainsKey(dialogue.dialogueId))
            {
                _dialogueCache[dialogue.dialogueId] = dialogue;
            }

            // 暂停玩家移动
            PausePlayerMovement(true);

            // 显示UI
            _dialoguePanel.SetActive(true);
            _choicePanel.SetActive(false);

            // 显示第一行
            DisplayLine(0);
        }

        /// <summary>
        /// 隐藏对话界面
        /// </summary>
        public void HideDialogue()
        {
            _isDialogueActive = false;
            _waitForChoice = false;
            _currentDialogue = null;
            _currentLineIndex = 0;

            if (_typeCoroutine != null)
            {
                StopCoroutine(_typeCoroutine);
                _typeCoroutine = null;
            }

            if (_dialoguePanel != null)
            {
                _dialoguePanel.SetActive(false);
            }
            if (_choicePanel != null)
            {
                _choicePanel.SetActive(false);
            }

            // 恢复玩家移动
            PausePlayerMovement(false);
        }

        /// <summary>
        /// 显示指定行的对话内容
        /// </summary>
        private void DisplayLine(int index)
        {
            if (_currentDialogue == null || index >= _currentDialogue.LineCount)
            {
                HideDialogue();
                return;
            }

            _currentLineIndex = index;
            DialogueLine line = _currentDialogue.GetLine(index);

            // 设置说话人名字
            _speakerText.text = string.IsNullOrEmpty(line.speaker) ? "" : line.speaker;

            // 隐藏选项面板
            _choicePanel.SetActive(false);
            _waitForChoice = false;

            // 开始逐字显示
            if (_typeCoroutine != null)
            {
                StopCoroutine(_typeCoroutine);
            }
            _typeCoroutine = StartCoroutine(TypeText(line.content));
        }

        /// <summary>
        /// 逐字显示文本（打字机效果）
        /// </summary>
        private IEnumerator TypeText(string fullText)
        {
            _isTyping = true;
            _contentText.text = "";
            _continueHint.gameObject.SetActive(false);

            foreach (char c in fullText)
            {
                _contentText.text += c;
                yield return new WaitForSeconds(typeSpeed);
            }

            _isTyping = false;
            _continueHint.gameObject.SetActive(true);

            // 显示选项（如果有）
            DialogueLine line = _currentDialogue.GetLine(_currentLineIndex);
            if (line.choices != null && line.choices.Count > 0)
            {
                yield return new WaitForSeconds(continueDelay);
                ShowChoices(line.choices);
            }
        }

        /// <summary>
        /// 显示选项按钮
        /// </summary>
        private void ShowChoices(List<DialogueChoice> choices)
        {
            _waitForChoice = true;
            _choicePanel.SetActive(true);

            // 调整面板高度
            RectTransform choiceRect = _choicePanel.GetComponent<RectTransform>();
            choiceRect.sizeDelta = new Vector2(500f, choices.Count * 50f);

            // 显示对应数量的按钮
            for (int i = 0; i < _choiceButtons.Count; i++)
            {
                if (i < choices.Count)
                {
                    _choiceButtons[i].SetActive(true);
                    _choiceButtons[i].GetComponentInChildren<Text>().text = choices[i].choiceText;

                    // 绑定按钮事件（使用索引捕获）
                    int choiceIndex = i;
                    _choiceButtons[i].GetComponent<Button>().onClick.RemoveAllListeners();
                    _choiceButtons[i].GetComponent<Button>().onClick.AddListener(() =>
                    {
                        OnChoiceSelected(choices[choiceIndex]);
                    });
                }
                else
                {
                    _choiceButtons[i].SetActive(false);
                }
            }
        }

        /// <summary>
        /// 继续对话（点击/空格）
        /// </summary>
        private void OnContinue()
        {
            // 如果正在打字，直接显示全部内容
            if (_isTyping)
            {
                if (_typeCoroutine != null)
                {
                    StopCoroutine(_typeCoroutine);
                    _typeCoroutine = null;
                }

                DialogueLine line = _currentDialogue.GetLine(_currentLineIndex);
                _contentText.text = line.content;
                _isTyping = false;
                _continueHint.gameObject.SetActive(true);

                // 如果有选项则显示
                if (line.choices != null && line.choices.Count > 0)
                {
                    ShowChoices(line.choices);
                }
                return;
            }

            // 如果在等待选项选择，不继续
            if (_waitForChoice) return;

            // 显示下一行
            int nextIndex = _currentLineIndex + 1;
            if (nextIndex < _currentDialogue.LineCount)
            {
                DisplayLine(nextIndex);
            }
            else
            {
                HideDialogue();
            }
        }

        /// <summary>
        /// 选项被选择时的处理
        /// </summary>
        /// <param name="choice">被选中的选项</param>
        public void OnChoiceSelected(DialogueChoice choice)
        {
            // 执行动作
            ExecuteDialogueAction(choice.action);

            // 根据跳转ID决定下一步
            if (!string.IsNullOrEmpty(choice.nextDialogueId))
            {
                // 查找缓存的对话数据
                if (_dialogueCache.TryGetValue(choice.nextDialogueId, out DialogueData nextDialogue))
                {
                    ShowDialogue(nextDialogue);
                }
                else
                {
                    Debug.LogWarning($"未找到对话ID: {choice.nextDialogueId}");
                    HideDialogue();
                }
            }
            else if (choice.action == DialogueAction.Close
                || choice.action == DialogueAction.AcceptQuest
                || choice.action == DialogueAction.CompleteQuest)
            {
                HideDialogue();
            }
            else
            {
                // 没有跳转目标且不是Close动作，尝试显示下一行
                int nextIndex = _currentLineIndex + 1;
                if (_currentDialogue != null && nextIndex < _currentDialogue.LineCount)
                {
                    DisplayLine(nextIndex);
                }
                else
                {
                    HideDialogue();
                }
            }
        }

        /// <summary>
        /// 执行对话动作
        /// </summary>
        private void ExecuteDialogueAction(DialogueAction action)
        {
            switch (action)
            {
                case DialogueAction.None:
                    break;

                case DialogueAction.Heal:
                    HealPlayer();
                    break;

                case DialogueAction.OpenShop:
                    Debug.Log("打开商店（待实现）");
                    break;

                case DialogueAction.AcceptQuest:
                    // 通知最近的QuestNPC接取任务
                    var questNpc = FindNearestQuestNPC();
                    if (questNpc != null)
                    {
                        questNpc.AcceptFirstAvailableQuest();
                    }
                    break;

                case DialogueAction.CompleteQuest:
                    var completeNpc = FindNearestQuestNPC();
                    if (completeNpc != null)
                    {
                        completeNpc.CompleteCurrentQuest();
                    }
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// 查找最近的QuestNPC
        /// </summary>
        private QuestNPC FindNearestQuestNPC()
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return null;

            var npcs = FindObjectsOfType<QuestNPC>();
            QuestNPC nearest = null;
            float minDist = 3f; // 最大交互距离

            foreach (var npc in npcs)
            {
                float dist = Vector2.Distance(player.transform.position, npc.transform.position);
                if (dist < minDist)
                {
                    minDist = dist;
                    nearest = npc;
                }
            }
            return nearest;
        }

        /// <summary>
        /// 恢复玩家生命值
        /// </summary>
        private void HealPlayer()
        {
            var playerStats = FindObjectOfType<DaotuGame.Player.PlayerStats>();
            if (playerStats != null)
            {
                playerStats.Heal(playerStats.maxHealth);
                Debug.Log("生命值已完全恢复！");
            }
        }

        /// <summary>
        /// 暂停/恢复玩家移动
        /// </summary>
        private void PausePlayerMovement(bool pause)
        {
            var playerController = FindObjectOfType<DaotuGame.Player.PlayerController>();
            if (playerController != null)
            {
                if (pause)
                {
                    playerController.DisableMovement();
                }
                else
                {
                    playerController.EnableMovement();
                }
            }
        }

        /// <summary>
        /// 注册对话数据到缓存（用于ID跳转）
        /// </summary>
        /// <param name="dialogue">对话数据</param>
        public void RegisterDialogue(DialogueData dialogue)
        {
            if (dialogue != null && !string.IsNullOrEmpty(dialogue.dialogueId))
            {
                _dialogueCache[dialogue.dialogueId] = dialogue;
            }
        }

        /// <summary>
        /// 对话界面是否正在显示
        /// </summary>
        public bool IsDialogueActive => _isDialogueActive;
    }
}
