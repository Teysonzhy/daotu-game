using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using DaotuGame.Player;
using DaotuGame.Items;
using DaotuGame.Core;
using DaotuGame.UI;

namespace DaotuGame.Tutorial
{
    /// <summary>
    /// 教程步骤触发类型
    /// </summary>
    public enum TutorialTriggerType
    {
        MoveToPosition,     // 移动到指定位置
        KillEnemy,          // 击杀敌人
        UseSkill,           // 使用技能
        AllocateAttribute,  // 分配属性点
        PickupItem,         // 拾取物品
        EquipItem,          // 装备物品
        ApproachEnemy,      // 靠近敌人
        OpenInventory       // 打开背包
    }

    /// <summary>
    /// 教程步骤数据
    /// </summary>
    [System.Serializable]
    public class TutorialStep
    {
        [Header("基本信息")]
        public string stepName;                   // 步骤名称
        [TextArea] public string instructionText;  // 教程提示文字

        [Header("触发条件")]
        public TutorialTriggerType triggerType;    // 触发类型
        public Vector3 targetPosition;             // 目标位置（MoveToPosition时使用）
        public int targetCount = 1;                // 目标数量（KillEnemy等使用）
        public string requiredSkillKey;            // 需要使用的技能键名（UseSkill时使用）

        [Header("状态（运行时）")]
        [HideInInspector] public int currentProgress; // 当前进度
    }

    /// <summary>
    /// 新手教程系统 - 单例，管理教程流程的推进和完成检测
    /// 支持自动创建教程UI（高亮框+箭头+文字提示）
    /// </summary>
    public class TutorialManager : MonoBehaviour
    {
        public static TutorialManager Instance { get; private set; }

        [Header("教程步骤")]
        public List<TutorialStep> steps = new List<TutorialStep>(); // 所有教程步骤

        [Header("UI引用")]
        public TutorialUI tutorialUI; // 教程界面组件

        [Header("当前状态")]
        public int currentStepIndex = 0; // 当前步骤索引
        public bool isTutorialActive = false; // 教程是否正在进行

        [Header("教程目标位置（运行时自动设置）")]
        public Vector3 moveTargetPosition = new Vector3(5f, 0f, 0f); // 步骤1移动目标
        public float approachDistance = 3f; // 步骤2靠近敌人的距离

        // 事件
        public UnityEvent<TutorialStep> OnStepStart;       // 步骤开始时触发
        public UnityEvent<TutorialStep> OnStepComplete;    // 步骤完成时触发
        public UnityEvent OnTutorialComplete;              // 教程全部完成时触发

        private TutorialStep _currentStep; // 当前步骤缓存

        // 自动创建的UI引用
        private Canvas _tutorialCanvas;
        private GameObject _tutorialPanel;
        private Text _autoInstructionText;
        private Image _autoHighlightImage;
        private RectTransform _autoArrowTransform;

        // 箭头动画
        // private float _arrowBobTimer = 0f; // 预留：箭头浮动动画计时
        private float _arrowBobSpeed = 2f;
        private float _arrowBobAmount = 0.3f;
        private float _arrowOffset = 1.5f;
        private Vector3 _arrowTargetWorldPos;

        // 高亮框脉冲动画
        private float _highlightPulseTimer = 0f;

        // 按键检测
        private bool _waitingForSpace = false;
        private bool _waitingForB = false;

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
            // 如果没有手动配置教程步骤，使用默认的新手教程步骤
            if (steps == null || steps.Count == 0)
            {
                InitializeDefaultSteps();
            }

            // 如果没有手动绑定TutorialUI，自动创建
            if (tutorialUI == null)
            {
                CreateTutorialUI();
            }
        }

        /// <summary>
        /// 初始化默认的新手教程步骤
        /// </summary>
        private void InitializeDefaultSteps()
        {
            steps = new List<TutorialStep>
            {
                new TutorialStep
                {
                    stepName = "学习移动",
                    instructionText = "使用 WASD 键移动到目标位置",
                    triggerType = TutorialTriggerType.MoveToPosition,
                    targetPosition = moveTargetPosition,
                    targetCount = 1
                },
                new TutorialStep
                {
                    stepName = "靠近敌人",
                    instructionText = "靠近前方的敌人，了解战斗范围",
                    triggerType = TutorialTriggerType.ApproachEnemy,
                    targetCount = 1
                },
                new TutorialStep
                {
                    stepName = "学习攻击",
                    instructionText = "按 空格键 攻击敌人",
                    triggerType = TutorialTriggerType.UseSkill,
                    requiredSkillKey = "Attack",
                    targetCount = 1
                },
                new TutorialStep
                {
                    stepName = "拾取掉落物",
                    instructionText = "走到掉落物旁边自动拾取",
                    triggerType = TutorialTriggerType.PickupItem,
                    targetCount = 1
                },
                new TutorialStep
                {
                    stepName = "打开背包",
                    instructionText = "按 B 键打开背包查看物品",
                    triggerType = TutorialTriggerType.OpenInventory,
                    targetCount = 1
                }
            };
        }

        /// <summary>
        /// 自动创建教程UI（高亮框+箭头+文字提示）
        /// </summary>
        private void CreateTutorialUI()
        {
            // 创建Canvas
            _tutorialCanvas = FindObjectOfType<Canvas>();
            if (_tutorialCanvas == null)
            {
                GameObject canvasObj = new GameObject("Tutorial Canvas");
                _tutorialCanvas = canvasObj.AddComponent<Canvas>();
                _tutorialCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                _tutorialCanvas.sortingOrder = 100; // 确保教程UI在最上层
                canvasObj.AddComponent<CanvasScaler>();
                canvasObj.AddComponent<GraphicRaycaster>();
            }

            // 创建教程面板
            _tutorialPanel = new GameObject("Tutorial Panel");
            _tutorialPanel.transform.SetParent(_tutorialCanvas.transform, false);
            RectTransform panelRect = _tutorialPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.sizeDelta = Vector2.zero;
            panelRect.anchoredPosition = Vector2.zero;

            // 创建半透明背景遮罩
            GameObject maskObj = new GameObject("Tutorial Mask");
            maskObj.transform.SetParent(_tutorialPanel.transform, false);
            RectTransform maskRect = maskObj.AddComponent<RectTransform>();
            maskRect.anchorMin = Vector2.zero;
            maskRect.anchorMax = Vector2.one;
            maskRect.sizeDelta = Vector2.zero;
            Image maskImg = maskObj.AddComponent<Image>();
            maskImg.color = new Color(0f, 0f, 0f, 0.3f);

            // 创建高亮框
            GameObject highlightObj = new GameObject("Highlight Frame");
            highlightObj.transform.SetParent(_tutorialPanel.transform, false);
            RectTransform highlightRect = highlightObj.AddComponent<RectTransform>();
            highlightRect.sizeDelta = new Vector2(80f, 80f);
            highlightRect.pivot = new Vector2(0.5f, 0.5f);
            _autoHighlightImage = highlightObj.AddComponent<Image>();
            _autoHighlightImage.color = new Color(1f, 0.9f, 0f, 0.6f); // 金色半透明
            highlightObj.SetActive(false);

            // 创建指引箭头（使用三角形Image）
            GameObject arrowObj = new GameObject("Arrow Indicator");
            arrowObj.transform.SetParent(_tutorialPanel.transform, false);
            RectTransform arrowRect = arrowObj.AddComponent<RectTransform>();
            arrowRect.sizeDelta = new Vector2(30f, 30f);
            arrowRect.pivot = new Vector2(0.5f, 0.5f);
            _autoArrowTransform = arrowRect;

            // 使用带箭头形状的Image
            Image arrowImg = arrowObj.AddComponent<Image>();
            arrowImg.color = new Color(1f, 0.85f, 0f, 0.9f); // 金色箭头

            // 创建箭头三角形纹理
            Texture2D arrowTex = CreateArrowTexture();
            Sprite arrowSprite = Sprite.Create(arrowTex, new Rect(0, 0, arrowTex.width, arrowTex.height), new Vector2(0.5f, 0.3f));
            arrowImg.sprite = arrowSprite;

            arrowObj.SetActive(false);

            // 创建文字提示框
            GameObject textBgObj = new GameObject("Instruction Background");
            textBgObj.transform.SetParent(_tutorialPanel.transform, false);
            RectTransform textBgRect = textBgObj.AddComponent<RectTransform>();
            textBgRect.sizeDelta = new Vector2(400f, 60f);
            textBgRect.anchorMin = new Vector2(0.5f, 0f);
            textBgRect.anchorMax = new Vector2(0.5f, 0f);
            textBgRect.pivot = new Vector2(0.5f, 0.5f);
            textBgRect.anchoredPosition = new Vector2(0f, 120f);
            Image textBgImg = textBgObj.AddComponent<Image>();
            textBgImg.color = new Color(0.1f, 0.1f, 0.1f, 0.85f);

            // 创建文字提示
            GameObject textObj = new GameObject("Instruction Text");
            textObj.transform.SetParent(textBgObj.transform, false);
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = new Vector2(-20f, -10f);
            _autoInstructionText = textObj.AddComponent<Text>();
            _autoInstructionText.text = "";
            _autoInstructionText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _autoInstructionText.fontSize = 18;
            _autoInstructionText.color = new Color(1f, 0.95f, 0.7f); // 淡金色文字
            _autoInstructionText.alignment = TextAnchor.MiddleCenter;
            _autoInstructionText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _autoInstructionText.verticalOverflow = VerticalWrapMode.Overflow;

            // 添加文字阴影
            Shadow shadow = textObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
            shadow.effectDistance = new Vector2(1f, -1f);

            // 创建步骤计数文本
            GameObject stepCountObj = new GameObject("Step Count Text");
            stepCountObj.transform.SetParent(textBgObj.transform, false);
            RectTransform stepCountRect = stepCountObj.AddComponent<RectTransform>();
            stepCountRect.anchorMin = new Vector2(0f, 1f);
            stepCountRect.anchorMax = new Vector2(1f, 1f);
            stepCountRect.sizeDelta = new Vector2(0f, 25f);
            stepCountRect.pivot = new Vector2(0.5f, 1f);
            Text stepCountText = stepCountObj.AddComponent<Text>();
            stepCountText.text = "";
            stepCountText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            stepCountText.fontSize = 12;
            stepCountText.color = new Color(0.7f, 0.7f, 0.7f, 0.8f);
            stepCountText.alignment = TextAnchor.MiddleCenter;
            stepCountText.name = "StepCountText";

            // 初始隐藏整个面板
            _tutorialPanel.SetActive(false);

            // 创建TutorialUI组件并绑定引用
            GameObject tutorialUIObj = new GameObject("TutorialUI");
            tutorialUIObj.transform.SetParent(_tutorialPanel.transform, false);
            tutorialUI = tutorialUIObj.AddComponent<TutorialUI>();
            tutorialUI.instructionText = _autoInstructionText;
            tutorialUI.highlightImage = _autoHighlightImage;
            tutorialUI.arrowTransform = _autoArrowTransform.transform;
            tutorialUI.arrowOffset = _arrowOffset;
            tutorialUI.arrowBobSpeed = _arrowBobSpeed;
            tutorialUI.arrowBobAmount = _arrowBobAmount;
        }

        /// <summary>
        /// 创建箭头纹理（三角形）
        /// </summary>
        private Texture2D CreateArrowTexture()
        {
            int size = 64;
            Texture2D tex = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];

            // 绘制一个向下的三角形箭头
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    // 归一化坐标到 -1~1
                    float nx = (x / (float)size) * 2f - 1f;
                    float ny = (y / (float)size) * 2f - 1f;

                    // 三角形判定：顶点在上(0,1)，左下(-0.5,-1)，右下(0.5,-1)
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
        /// 开始教程
        /// </summary>
        public void StartTutorial()
        {
            if (steps == null || steps.Count == 0)
            {
                Debug.LogWarning("教程步骤列表为空，无法开始教程。");
                return;
            }

            isTutorialActive = true;
            currentStepIndex = 0;

            // 重置所有步骤的进度
            foreach (var step in steps)
            {
                step.currentProgress = 0;
            }

            // 重置按键检测状态
            _waitingForSpace = false;
            _waitingForB = false;

            // 显示教程UI并开始第一步
            if (tutorialUI != null)
            {
                tutorialUI.gameObject.SetActive(true);
            }

            // 显示自动创建的面板
            if (_tutorialPanel != null)
            {
                _tutorialPanel.SetActive(true);
            }

            StartCurrentStep();
        }

        /// <summary>
        /// 开始当前步骤
        /// </summary>
        private void StartCurrentStep()
        {
            if (currentStepIndex >= steps.Count)
            {
                CompleteTutorial();
                return;
            }

            _currentStep = steps[currentStepIndex];
            _currentStep.currentProgress = 0;

            // 重置按键检测
            _waitingForSpace = false;
            _waitingForB = false;

            // 显示步骤提示
            if (tutorialUI != null)
            {
                tutorialUI.ShowStep(_currentStep);
            }

            // 更新步骤计数文本
            UpdateStepCountText();

            // 根据步骤类型设置特殊状态
            switch (_currentStep.triggerType)
            {
                case TutorialTriggerType.UseSkill:
                    if (_currentStep.requiredSkillKey == "Attack")
                    {
                        _waitingForSpace = true;
                    }
                    break;

                case TutorialTriggerType.OpenInventory:
                    _waitingForB = true;
                    break;
            }

            // 触发步骤开始事件
            OnStepStart?.Invoke(_currentStep);

            Debug.Log($"教程步骤开始：{_currentStep.stepName}");
        }

        /// <summary>
        /// 更新步骤计数文本
        /// </summary>
        private void UpdateStepCountText()
        {
            if (_tutorialPanel == null) return;

            Transform stepCountTransform = _tutorialPanel.transform.Find("Instruction Background/StepCountText");
            if (stepCountTransform != null)
            {
                Text stepCountText = stepCountTransform.GetComponent<Text>();
                if (stepCountText != null)
                {
                    stepCountText.text = $"步骤 {currentStepIndex + 1} / {steps.Count}";
                }
            }
        }

        /// <summary>
        /// 推进到下一步
        /// </summary>
        public void NextStep()
        {
            // 触发当前步骤完成事件
            OnStepComplete?.Invoke(_currentStep);

            Debug.Log($"教程步骤完成：{_currentStep.stepName}");

            currentStepIndex++;

            // 开始下一步
            StartCurrentStep();
        }

        /// <summary>
        /// 检查当前步骤是否完成
        /// </summary>
        public void CheckStepCompletion()
        {
            if (!isTutorialActive || _currentStep == null) return;

            if (_currentStep.currentProgress >= _currentStep.targetCount)
            {
                NextStep();
            }
        }

        /// <summary>
        /// 完成教程
        /// </summary>
        private void CompleteTutorial()
        {
            isTutorialActive = false;
            _currentStep = null;

            // 重置按键检测
            _waitingForSpace = false;
            _waitingForB = false;

            // 隐藏教程UI
            if (tutorialUI != null)
            {
                tutorialUI.Hide();
                tutorialUI.gameObject.SetActive(false);
            }

            // 隐藏自动创建的面板
            if (_tutorialPanel != null)
            {
                _tutorialPanel.SetActive(false);
            }

            // 触发教程完成事件
            OnTutorialComplete?.Invoke();

            Debug.Log("新手教程已全部完成！");
        }

        protected void Update()
        {
            if (!isTutorialActive || _currentStep == null) return;

            switch (_currentStep.triggerType)
            {
                case TutorialTriggerType.MoveToPosition:
                    CheckMoveToPosition();
                    break;

                case TutorialTriggerType.ApproachEnemy:
                    CheckApproachEnemy();
                    break;

                case TutorialTriggerType.KillEnemy:
                    // 击杀进度由外部调用 ReportKill() 累加，此处仅检测完成
                    CheckStepCompletion();
                    break;

                case TutorialTriggerType.UseSkill:
                    // 攻击技能：检测空格键按下
                    if (_waitingForSpace && Input.GetKeyDown(KeyCode.Space))
                    {
                        _currentStep.currentProgress++;
                        _waitingForSpace = false;
                    }
                    // 其他技能使用由外部调用 ReportSkillUse() 累加
                    CheckStepCompletion();
                    break;

                case TutorialTriggerType.AllocateAttribute:
                    // 属性分配由外部调用 ReportAttributeAllocate() 累加
                    CheckStepCompletion();
                    break;

                case TutorialTriggerType.PickupItem:
                    // 拾取物品由外部调用 ReportPickup() 累加
                    CheckStepCompletion();
                    break;

                case TutorialTriggerType.EquipItem:
                    // 装备物品由外部调用 ReportEquip() 累加
                    CheckStepCompletion();
                    break;

                case TutorialTriggerType.OpenInventory:
                    // 检测B键按下打开背包
                    if (_waitingForB && Input.GetKeyDown(KeyCode.B))
                    {
                        _currentStep.currentProgress++;
                        _waitingForB = false;
                    }
                    CheckStepCompletion();
                    break;
            }

            // 更新高亮框脉冲动画
            UpdateHighlightPulse();
        }

        /// <summary>
        /// 更新高亮框脉冲动画
        /// </summary>
        private void UpdateHighlightPulse()
        {
            if (_autoHighlightImage == null || !_autoHighlightImage.gameObject.activeSelf) return;

            _highlightPulseTimer += Time.deltaTime * 3f;
            float pulse = Mathf.Sin(_highlightPulseTimer) * 0.15f + 0.6f;
            Color c = _autoHighlightImage.color;
            c.a = pulse;
            _autoHighlightImage.color = c;

            // 更新高亮框大小脉冲
            float sizePulse = Mathf.Sin(_highlightPulseTimer * 0.8f) * 5f;
            _autoHighlightImage.rectTransform.sizeDelta = new Vector2(80f + sizePulse, 80f + sizePulse);
        }

        /// <summary>
        /// 检测玩家是否移动到目标位置
        /// </summary>
        private void CheckMoveToPosition()
        {
            var player = GameManager.Instance?.Player;
            if (player == null) return;

            float distance = Vector3.Distance(player.transform.position, _currentStep.targetPosition);
            if (distance <= 1f)
            {
                _currentStep.currentProgress = _currentStep.targetCount;
                CheckStepCompletion();
            }
        }

        /// <summary>
        /// 检测玩家是否靠近敌人
        /// </summary>
        private void CheckApproachEnemy()
        {
            var player = GameManager.Instance?.Player;
            if (player == null) return;

            // 查找最近的敌人
            var enemies = UnityEngine.Object.FindObjectsOfType<Enemy.EnemyBase>();
            if (enemies == null || enemies.Length == 0) return;

            float closestDistance = float.MaxValue;
            foreach (var enemy in enemies)
            {
                if (enemy.isDead) continue;
                float dist = Vector3.Distance(player.transform.position, enemy.transform.position);
                if (dist < closestDistance)
                {
                    closestDistance = dist;
                }
            }

            if (closestDistance <= approachDistance)
            {
                _currentStep.currentProgress = _currentStep.targetCount;
                CheckStepCompletion();
            }
        }

        /// <summary>
        /// 外部调用：报告击杀敌人
        /// </summary>
        public void ReportKill()
        {
            if (!isTutorialActive || _currentStep == null) return;
            if (_currentStep.triggerType == TutorialTriggerType.KillEnemy)
            {
                _currentStep.currentProgress++;
            }
        }

        /// <summary>
        /// 外部调用：报告使用了技能
        /// </summary>
        /// <param name="skillKey">使用的技能键名</param>
        public void ReportSkillUse(string skillKey)
        {
            if (!isTutorialActive || _currentStep == null) return;
            if (_currentStep.triggerType == TutorialTriggerType.UseSkill)
            {
                // 检查是否使用了指定的技能
                if (string.IsNullOrEmpty(_currentStep.requiredSkillKey) || skillKey == _currentStep.requiredSkillKey)
                {
                    _currentStep.currentProgress++;
                }
            }
        }

        /// <summary>
        /// 外部调用：报告分配了属性点
        /// </summary>
        public void ReportAttributeAllocate()
        {
            if (!isTutorialActive || _currentStep == null) return;
            if (_currentStep.triggerType == TutorialTriggerType.AllocateAttribute)
            {
                _currentStep.currentProgress++;
            }
        }

        /// <summary>
        /// 外部调用：报告拾取了物品
        /// </summary>
        public void ReportPickup()
        {
            if (!isTutorialActive || _currentStep == null) return;
            if (_currentStep.triggerType == TutorialTriggerType.PickupItem)
            {
                _currentStep.currentProgress++;
            }
        }

        /// <summary>
        /// 外部调用：报告装备了物品
        /// </summary>
        public void ReportEquip()
        {
            if (!isTutorialActive || _currentStep == null) return;
            if (_currentStep.triggerType == TutorialTriggerType.EquipItem)
            {
                _currentStep.currentProgress++;
            }
        }

        /// <summary>
        /// 跳过当前教程步骤（调试用）
        /// </summary>
        public void SkipCurrentStep()
        {
            if (!isTutorialActive || _currentStep == null) return;

            _currentStep.currentProgress = _currentStep.targetCount;
            NextStep();
        }

        /// <summary>
        /// 跳过整个教程（调试用）
        /// </summary>
        public void SkipTutorial()
        {
            CompleteTutorial();
        }
    }
}
