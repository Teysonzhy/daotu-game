using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using DaotuGame.Player;
using DaotuGame.Core;
using DaotuGame.Combat;
using DaotuGame.NPC;

namespace DaotuGame.Tutorial
{
    /// <summary>
    /// 分步引导步骤类型
    /// </summary>
    public enum StepType
    {
        MoveToPosition,     // 移动到指定位置
        TalkToNPC,          // 与NPC对话
        GatherItem,         // 采集物品
        CraftItem,          // 制作物品
        KillEnemies,        // 击杀敌人
        CompleteWaveDefense // 完成守卫战
    }

    /// <summary>
    /// 分步引导步骤数据
    /// </summary>
    [System.Serializable]
    public class StepData
    {
        [Header("基本信息")]
        public string stepName;                   // 步骤名称
        [TextArea] public string instructionText;  // 引导提示文字
        public StepType stepType;                  // 步骤类型

        [Header("条件参数")]
        public Vector3 targetPosition;             // 目标位置（MoveToPosition时使用）
        public string targetNPCName;               // 目标NPC名称（TalkToNPC时使用）
        public int targetCount = 1;                // 目标数量（KillEnemies时使用）

        [Header("状态")]
        [HideInInspector] public int currentProgress; // 当前进度
        [HideInInspector] public bool isCompleted;    // 是否已完成
    }

    /// <summary>
    /// 分步引导系统 - 管理第一单元的引导步骤
    /// 每步有条件检测和完成回调，步骤间有箭头指引
    /// 完成所有步骤后隐藏
    /// </summary>
    public class StepTutorial : MonoBehaviour
    {
        public static StepTutorial Instance { get; private set; }

        [Header("引导步骤")]
        public List<StepData> steps = new List<StepData>();

        [Header("当前状态")]
        public int currentStepIndex = 0;
        public bool isActive = false;

        [Header("箭头指引设置")]
        public float arrowBobSpeed = 2f;
        public float arrowBobAmount = 0.3f;
        public float arrowOffset = 2f;

        // 事件
        public UnityEvent<int> OnStepStart;          // 步骤开始时触发（步骤索引）
        public UnityEvent<int> OnStepComplete;       // 步骤完成时触发（步骤索引）
        public UnityEvent OnAllStepsComplete;        // 所有步骤完成时触发

        // UI引用
        private Canvas _canvas;
        private GameObject _panel;
        private Text _instructionText;
        private Text _stepCountText;
        private Image _arrowImage;
        private RectTransform _arrowTransform;
        private GameObject _highlightObj;

        // 动画
        private float _arrowBobTimer = 0f;
        private float _highlightPulseTimer = 0f;

        // 箭头纹理
        private Texture2D _arrowTexture;

        // 当前步骤缓存
        private StepData _currentStep;

        // 对话完成记录
        private HashSet<string> _completedDialogues = new HashSet<string>();

        // 采集完成记录
        private HashSet<string> _completedGathers = new HashSet<string>();

        // 制作完成记录
        private HashSet<string> _completedCrafts = new HashSet<string>();

        // 击杀计数
        private int _killCount = 0;

        // 守卫战完成
#pragma warning disable CS0414
        private bool _waveDefenseCompleted = false;
#pragma warning restore CS0414

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        protected void Start()
        {
            // 如果没有手动配置步骤，使用默认的第一单元引导步骤
            if (steps == null || steps.Count == 0)
            {
                InitializeUnit1Steps();
            }

            // 创建UI
            CreateUI();

            // 创建箭头纹理
            _arrowTexture = CreateArrowTexture();

            // 监听守卫战完成事件
            var waveManager = FindObjectOfType<WaveDefenseManager>();
            if (waveManager != null)
            {
                waveManager.OnDefenseVictory.AddListener(OnWaveDefenseVictory);
            }
        }

        /// <summary>
        /// 初始化第一单元的5个引导步骤
        /// </summary>
        private void InitializeUnit1Steps()
        {
            steps = new List<StepData>
            {
                // 步骤1：登录引导 - 移动到指定位置
                new StepData
                {
                    stepName = "登录引导",
                    instructionText = "使用 WASD 键移动到前方标记位置",
                    stepType = StepType.MoveToPosition,
                    targetPosition = new Vector3(5f, 2f, 0f),
                    targetCount = 1
                },

                // 步骤2：认识NPC - 与灵泉守卫对话、与铁匠对话
                new StepData
                {
                    stepName = "认识NPC",
                    instructionText = "与灵泉守卫和铁匠对话，了解村庄情况",
                    stepType = StepType.TalkToNPC,
                    targetNPCName = "灵泉守卫",
                    targetCount = 2  // 需要与2个NPC对话
                },

                // 步骤3：采集制作 - 采集灵草、制作药水
                new StepData
                {
                    stepName = "采集制作",
                    instructionText = "前往西侧采集灵草，然后制作初级回血药",
                    stepType = StepType.CraftItem,
                    targetCount = 1  // 制作1次药水
                },

                // 步骤4：村口战斗 - 击杀5只怪
                new StepData
                {
                    stepName = "村口战斗",
                    instructionText = "前往村口消灭原始兽幼体（击杀5只）",
                    stepType = StepType.KillEnemies,
                    targetCount = 5
                },

                // 步骤5：守卫战 - 完成守卫战
                new StepData
                {
                    stepName = "守卫战",
                    instructionText = "前往祭坛区域，完成守卫战保护五行祭坛",
                    stepType = StepType.CompleteWaveDefense,
                    targetCount = 1
                }
            };
        }

        /// <summary>
        /// 创建引导UI
        /// </summary>
        private void CreateUI()
        {
            _canvas = FindObjectOfType<Canvas>();
            if (_canvas == null)
            {
                GameObject canvasObj = new GameObject("StepTutorial Canvas");
                _canvas = canvasObj.AddComponent<Canvas>();
                _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                _canvas.sortingOrder = 90;
                canvasObj.AddComponent<CanvasScaler>();
                canvasObj.AddComponent<GraphicRaycaster>();
            }

            // 主面板
            _panel = new GameObject("Step Tutorial Panel");
            _panel.transform.SetParent(_canvas.transform, false);
            RectTransform panelRect = _panel.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.sizeDelta = Vector2.zero;

            // 半透明遮罩
            GameObject maskObj = new GameObject("Mask");
            maskObj.transform.SetParent(_panel.transform, false);
            RectTransform maskRect = maskObj.AddComponent<RectTransform>();
            maskRect.anchorMin = Vector2.zero;
            maskRect.anchorMax = Vector2.one;
            maskRect.sizeDelta = Vector2.zero;
            Image maskImg = maskObj.AddComponent<Image>();
            maskImg.color = new Color(0f, 0f, 0f, 0.2f);

            // 高亮框
            _highlightObj = new GameObject("Highlight");
            _highlightObj.transform.SetParent(_panel.transform, false);
            RectTransform hlRect = _highlightObj.AddComponent<RectTransform>();
            hlRect.sizeDelta = new Vector2(60f, 60f);
            hlRect.pivot = new Vector2(0.5f, 0.5f);
            Image hlImg = _highlightObj.AddComponent<Image>();
            hlImg.color = new Color(1f, 0.9f, 0f, 0.5f);
            _highlightObj.SetActive(false);

            // 指引箭头
            GameObject arrowObj = new GameObject("Arrow");
            arrowObj.transform.SetParent(_panel.transform, false);
            _arrowTransform = arrowObj.AddComponent<RectTransform>();
            _arrowTransform.sizeDelta = new Vector2(30f, 30f);
            _arrowTransform.pivot = new Vector2(0.5f, 0.5f);
            _arrowImage = arrowObj.AddComponent<Image>();
            _arrowImage.color = new Color(1f, 0.85f, 0f, 0.9f);
            arrowObj.SetActive(false);

            // 提示框背景
            GameObject textBgObj = new GameObject("Instruction BG");
            textBgObj.transform.SetParent(_panel.transform, false);
            RectTransform textBgRect = textBgObj.AddComponent<RectTransform>();
            textBgRect.sizeDelta = new Vector2(450f, 70f);
            textBgRect.anchorMin = new Vector2(0.5f, 0f);
            textBgRect.anchorMax = new Vector2(0.5f, 0f);
            textBgRect.pivot = new Vector2(0.5f, 0.5f);
            textBgRect.anchoredPosition = new Vector2(0f, 100f);
            Image textBgImg = textBgObj.AddComponent<Image>();
            textBgImg.color = new Color(0.08f, 0.08f, 0.12f, 0.9f);

            // 步骤计数
            GameObject countObj = new GameObject("Step Count");
            countObj.transform.SetParent(textBgObj.transform, false);
            RectTransform countRect = countObj.AddComponent<RectTransform>();
            countRect.anchorMin = new Vector2(0f, 1f);
            countRect.anchorMax = new Vector2(1f, 1f);
            countRect.sizeDelta = new Vector2(0f, 22f);
            countRect.pivot = new Vector2(0.5f, 1f);
            _stepCountText = countObj.AddComponent<Text>();
            _stepCountText.text = "";
            _stepCountText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _stepCountText.fontSize = 11;
            _stepCountText.color = new Color(0.6f, 0.6f, 0.6f);
            _stepCountText.alignment = TextAnchor.MiddleCenter;

            // 提示文字
            GameObject textObj = new GameObject("Instruction Text");
            textObj.transform.SetParent(textBgObj.transform, false);
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0f, 0f);
            textRect.anchorMax = new Vector2(1f, 1f);
            textRect.sizeDelta = new Vector2(-20f, -25f);
            textRect.pivot = new Vector2(0.5f, 0.5f);
            textRect.anchoredPosition = new Vector2(0f, -12f);
            _instructionText = textObj.AddComponent<Text>();
            _instructionText.text = "";
            _instructionText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _instructionText.fontSize = 16;
            _instructionText.color = new Color(1f, 0.95f, 0.7f);
            _instructionText.alignment = TextAnchor.MiddleCenter;
            _instructionText.horizontalOverflow = HorizontalWrapMode.Wrap;

            Shadow shadow = textObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
            shadow.effectDistance = new Vector2(1f, -1f);

            // 初始隐藏
            _panel.SetActive(false);
        }

        /// <summary>
        /// 创建箭头纹理
        /// </summary>
        private Texture2D CreateArrowTexture()
        {
            int size = 64;
            Texture2D tex = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x / (float)size) * 2f - 1f;
                    float ny = (y / (float)size) * 2f - 1f;

                    bool inside = false;
                    if (ny >= -1f && ny <= 1f)
                    {
                        float halfWidth = 0.5f * (1f - ny) * 0.5f + 0.15f * (1f + ny);
                        if (Mathf.Abs(nx) <= halfWidth)
                        {
                            inside = true;
                        }
                    }

                    pixels[y * size + x] = inside ? Color.white : new Color(0f, 0f, 0f, 0f);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            tex.filterMode = FilterMode.Point;
            tex.alphaIsTransparency = true;
            return tex;
        }

        /// <summary>
        /// 开始引导
        /// </summary>
        public void StartTutorial()
        {
            if (steps == null || steps.Count == 0)
            {
                Debug.LogWarning("引导步骤为空，无法开始。");
                return;
            }

            isActive = true;
            currentStepIndex = 0;

            // 重置所有步骤
            foreach (var step in steps)
            {
                step.currentProgress = 0;
                step.isCompleted = false;
            }

            // 重置记录
            _completedDialogues.Clear();
            _completedGathers.Clear();
            _completedCrafts.Clear();
            _killCount = 0;
            _waveDefenseCompleted = false;

            // 显示UI
            if (_panel != null)
            {
                _panel.SetActive(true);
            }

            // 设置箭头纹理
            if (_arrowImage != null && _arrowTexture != null)
            {
                Sprite arrowSprite = Sprite.Create(_arrowTexture,
                    new Rect(0, 0, _arrowTexture.width, _arrowTexture.height),
                    new Vector2(0.5f, 0.3f));
                _arrowImage.sprite = arrowSprite;
            }

            StartCurrentStep();

            Debug.Log("分步引导开始");
        }

        /// <summary>
        /// 开始当前步骤
        /// </summary>
        private void StartCurrentStep()
        {
            if (currentStepIndex >= steps.Count)
            {
                CompleteAllSteps();
                return;
            }

            _currentStep = steps[currentStepIndex];
            _currentStep.currentProgress = 0;
            _currentStep.isCompleted = false;

            // 更新UI
            UpdateUI();

            // 触发事件
            OnStepStart?.Invoke(currentStepIndex);

            Debug.Log($"引导步骤开始：{_currentStep.stepName}");
        }

        /// <summary>
        /// 更新UI显示
        /// </summary>
        private void UpdateUI()
        {
            if (_currentStep == null) return;

            // 更新提示文字
            if (_instructionText != null)
            {
                string progressText = "";
                if (_currentStep.targetCount > 1)
                {
                    progressText = $"（{_currentStep.currentProgress}/{_currentStep.targetCount}）";
                }
                _instructionText.text = $"{_currentStep.instructionText} {progressText}";
            }

            // 更新步骤计数
            if (_stepCountText != null)
            {
                _stepCountText.text = $"引导 {currentStepIndex + 1} / {steps.Count}";
            }

            // 更新高亮框和箭头位置
            UpdateHighlightAndArrow();
        }

        /// <summary>
        /// 更新高亮框和箭头位置
        /// </summary>
        private void UpdateHighlightAndArrow()
        {
            if (_currentStep == null) return;

            var player = GameManager.Instance?.Player;
            if (player == null) return;

            Vector3 targetWorldPos = Vector3.zero;

            switch (_currentStep.stepType)
            {
                case StepType.MoveToPosition:
                    targetWorldPos = _currentStep.targetPosition;
                    break;

                case StepType.TalkToNPC:
                    // 找到目标NPC位置
                    targetWorldPos = FindNPCPosition(_currentStep.targetNPCName);
                    if (targetWorldPos == Vector3.zero)
                    {
                        // 如果找不到指定NPC，尝试找任意NPC
                        targetWorldPos = FindAnyNPCPosition();
                    }
                    break;

                case StepType.GatherItem:
                case StepType.CraftItem:
                    // 指向采集区域（西侧）
                    targetWorldPos = new Vector3(-12f, 0f, 0f);
                    break;

                case StepType.KillEnemies:
                    // 指向村口（东侧）
                    targetWorldPos = new Vector3(10f, 5f, 0f);
                    break;

                case StepType.CompleteWaveDefense:
                    // 指向祭坛
                    targetWorldPos = Vector3.zero;
                    break;
            }

            // 将世界坐标转换为屏幕坐标
            if (targetWorldPos != Vector3.zero)
            {
                Camera mainCam = Camera.main;
                if (mainCam != null)
                {
                    Vector2 screenPos = mainCam.WorldToScreenPoint(targetWorldPos);

                    if (_highlightObj != null)
                    {
                        _highlightObj.SetActive(true);
                        _highlightObj.transform.position = screenPos;
                    }

                    if (_arrowTransform != null && _arrowImage != null)
                    {
                        _arrowImage.gameObject.SetActive(true);
                        // 箭头在高亮框上方
                        _arrowTransform.position = new Vector3(screenPos.x, screenPos.y + 50f, 0f);
                    }
                }
            }
        }

        /// <summary>
        /// 查找指定名称的NPC位置
        /// </summary>
        private Vector3 FindNPCPosition(string npcName)
        {
            if (string.IsNullOrEmpty(npcName)) return Vector3.zero;

            var npcs = FindObjectsOfType<NPCBase>();
            foreach (var npc in npcs)
            {
                if (npc.npcName == npcName)
                {
                    return npc.transform.position;
                }
            }
            return Vector3.zero;
        }

        /// <summary>
        /// 查找任意NPC位置
        /// </summary>
        private Vector3 FindAnyNPCPosition()
        {
            var npcs = FindObjectsOfType<NPCBase>();
            if (npcs.Length > 0)
            {
                return npcs[0].transform.position;
            }
            return Vector3.zero;
        }

        /// <summary>
        /// 完成当前步骤
        /// </summary>
        private void CompleteCurrentStep()
        {
            if (_currentStep == null) return;

            _currentStep.isCompleted = true;

            // 触发完成事件
            OnStepComplete?.Invoke(currentStepIndex);

            Debug.Log($"引导步骤完成：{_currentStep.stepName}");

            // 进入下一步
            currentStepIndex++;
            StartCurrentStep();
        }

        /// <summary>
        /// 完成所有步骤
        /// </summary>
        private void CompleteAllSteps()
        {
            isActive = false;
            _currentStep = null;

            // 隐藏UI
            if (_panel != null)
            {
                _panel.SetActive(false);
            }

            // 触发完成事件
            OnAllStepsComplete?.Invoke();

            Debug.Log("分步引导全部完成！");
        }

        protected void Update()
        {
            if (!isActive || _currentStep == null) return;

            // 检测当前步骤条件
            switch (_currentStep.stepType)
            {
                case StepType.MoveToPosition:
                    CheckMoveToPosition();
                    break;

                case StepType.TalkToNPC:
                    CheckTalkToNPC();
                    break;

                case StepType.GatherItem:
                    CheckGatherItem();
                    break;

                case StepType.CraftItem:
                    CheckCraftItem();
                    break;

                case StepType.KillEnemies:
                    // 击杀由外部调用 ReportKill 累加
                    CheckKillProgress();
                    break;

                case StepType.CompleteWaveDefense:
                    // 守卫战由事件回调
                    break;
            }

            // 更新箭头动画
            UpdateArrowAnimation();

            // 更新高亮脉冲
            UpdateHighlightPulse();

            // 更新高亮和箭头位置（跟随目标）
            UpdateHighlightAndArrow();
        }

        /// <summary>
        /// 检测移动到目标位置
        /// </summary>
        private void CheckMoveToPosition()
        {
            var player = GameManager.Instance?.Player;
            if (player == null) return;

            float distance = Vector3.Distance(player.transform.position, _currentStep.targetPosition);
            if (distance <= 1.5f)
            {
                _currentStep.currentProgress = _currentStep.targetCount;
                CompleteCurrentStep();
            }
        }

        /// <summary>
        /// 检测与NPC对话
        /// </summary>
        private void CheckTalkToNPC()
        {
            // 对话完成由外部调用 ReportDialogue 累加
            if (_currentStep.currentProgress >= _currentStep.targetCount)
            {
                CompleteCurrentStep();
            }
        }

        /// <summary>
        /// 检测采集进度
        /// </summary>
        private void CheckGatherItem()
        {
            // 采集完成由外部调用 ReportGather 累加
            if (_currentStep.currentProgress >= _currentStep.targetCount)
            {
                CompleteCurrentStep();
            }
        }

        /// <summary>
        /// 检测制作进度
        /// </summary>
        private void CheckCraftItem()
        {
            // 制作完成由外部调用 ReportCraft 累加
            if (_currentStep.currentProgress >= _currentStep.targetCount)
            {
                CompleteCurrentStep();
            }
        }

        /// <summary>
        /// 检测击杀进度
        /// </summary>
        private void CheckKillProgress()
        {
            if (_currentStep.currentProgress >= _currentStep.targetCount)
            {
                CompleteCurrentStep();
            }
        }

        /// <summary>
        /// 更新箭头弹跳动画
        /// </summary>
        private void UpdateArrowAnimation()
        {
            if (_arrowTransform == null || !_arrowTransform.gameObject.activeSelf) return;

            _arrowBobTimer += Time.deltaTime * arrowBobSpeed;
            float bob = Mathf.Sin(_arrowBobTimer) * arrowBobAmount;

            Vector2 pos = _arrowTransform.anchoredPosition;
            pos.y += bob * Time.deltaTime * 10f;
            _arrowTransform.anchoredPosition = pos;
        }

        /// <summary>
        /// 更新高亮框脉冲动画
        /// </summary>
        private void UpdateHighlightPulse()
        {
            if (_highlightObj == null || !_highlightObj.activeSelf) return;

            _highlightPulseTimer += Time.deltaTime * 3f;
            float pulse = Mathf.Sin(_highlightPulseTimer) * 0.15f + 0.5f;

            Image img = _highlightObj.GetComponent<Image>();
            if (img != null)
            {
                Color c = img.color;
                c.a = pulse;
                img.color = c;
            }

            float sizePulse = Mathf.Sin(_highlightPulseTimer * 0.8f) * 5f;
            _highlightObj.GetComponent<RectTransform>().sizeDelta =
                new Vector2(60f + sizePulse, 60f + sizePulse);
        }

        #region 外部调用接口

        /// <summary>
        /// 外部调用：报告与NPC对话完成
        /// </summary>
        /// <param name="npcName">NPC名称</param>
        public void ReportDialogue(string npcName)
        {
            if (!isActive || _currentStep == null) return;
            if (_currentStep.stepType != StepType.TalkToNPC) return;

            if (!_completedDialogues.Contains(npcName))
            {
                _completedDialogues.Add(npcName);
                _currentStep.currentProgress++;
                UpdateUI();
            }
        }

        /// <summary>
        /// 外部调用：报告采集完成
        /// </summary>
        /// <param name="itemName">采集物品名称</param>
        public void ReportGather(string itemName)
        {
            if (!isActive || _currentStep == null) return;

            if (_currentStep.stepType == StepType.GatherItem)
            {
                if (!_completedGathers.Contains(itemName))
                {
                    _completedGathers.Add(itemName);
                    _currentStep.currentProgress++;
                    UpdateUI();
                }
            }
        }

        /// <summary>
        /// 外部调用：报告制作完成
        /// </summary>
        /// <param name="recipeName">配方名称</param>
        public void ReportCraft(string recipeName)
        {
            if (!isActive || _currentStep == null) return;

            if (_currentStep.stepType == StepType.CraftItem)
            {
                if (!_completedCrafts.Contains(recipeName))
                {
                    _completedCrafts.Add(recipeName);
                    _currentStep.currentProgress++;
                    UpdateUI();
                }
            }
        }

        /// <summary>
        /// 外部调用：报告击杀敌人
        /// </summary>
        public void ReportKill()
        {
            if (!isActive || _currentStep == null) return;
            if (_currentStep.stepType != StepType.KillEnemies) return;

            _killCount++;
            _currentStep.currentProgress = _killCount;
            UpdateUI();
        }

        /// <summary>
        /// 守卫战胜利回调
        /// </summary>
        private void OnWaveDefenseVictory()
        {
            _waveDefenseCompleted = true;

            if (!isActive || _currentStep == null) return;
            if (_currentStep.stepType != StepType.CompleteWaveDefense) return;

            _currentStep.currentProgress = _currentStep.targetCount;
            CompleteCurrentStep();
        }

        #endregion

        #region 调试方法

        /// <summary>
        /// 跳过当前步骤（调试用）
        /// </summary>
        public void SkipCurrentStep()
        {
            if (!isActive || _currentStep == null) return;

            _currentStep.currentProgress = _currentStep.targetCount;
            CompleteCurrentStep();
        }

        /// <summary>
        /// 跳过所有步骤（调试用）
        /// </summary>
        public void SkipAll()
        {
            CompleteAllSteps();
        }

        #endregion
    }
}
