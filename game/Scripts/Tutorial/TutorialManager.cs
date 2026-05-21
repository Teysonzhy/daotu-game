using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace DaotuGame.Tutorial
{
    /// <summary>
    /// 教程管理器 - 分步引导玩家学习游戏操作
    /// 支持移动、攻击、技能、拾取、装备等教程
    /// </summary>
    public class TutorialManager : MonoBehaviour
    {
        [Header("教程配置")]
        public List<TutorialStep> steps;      // 教程步骤列表
        public int currentStepIndex = 0;      // 当前步骤索引
        public bool isTutorialActive = false; // 教程是否激活
        public bool isTutorialComplete = false; // 教程是否完成

        [Header("UI 引用")]
        public GameObject tutorialPanel;
        public Text stepTitleText;
        public Text stepDescriptionText;
        public Text stepHintText;
        public GameObject highlightObject;    // 高亮目标物体

        [Header("玩家引用")]
        public Transform player;

        // 事件
        public System.Action<int> OnStepStart;      // 步骤开始
        public System.Action<int> OnStepComplete;   // 步骤完成
        public System.Action OnTutorialComplete;    // 教程完成

        // 统计（用于任务联动）
        private int _killCount = 0;
        private int _pickupCount = 0;

        // 单例
        public static TutorialManager Instance { get; private set; }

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
            if (steps == null || steps.Count == 0)
            {
                Debug.LogWarning("[教程] 未配置教程步骤");
                return;
            }

            // 自动创建 UI（如果未设置）
            if (tutorialPanel == null)
            {
                AutoCreateUI();
            }

            // 开始教程
            StartTutorial();
        }

        protected void Update()
        {
            if (!isTutorialActive || isTutorialComplete) return;

            // 检查当前步骤的完成条件
            CheckStepCompletion();

            // 更新高亮物体位置
            if (highlightObject != null && player != null)
            {
                UpdateHighlightPosition();
            }
        }

        /// <summary>
        /// 开始教程
        /// </summary>
        public void StartTutorial()
        {
            isTutorialActive = true;
            currentStepIndex = 0;
            isTutorialComplete = false;

            Debug.Log("[教程] 教程开始");

            if (tutorialPanel != null)
            {
                tutorialPanel.SetActive(true);
            }

            StartStep(currentStepIndex);
        }

        /// <summary>
        /// 开始指定步骤
        /// </summary>
        private void StartStep(int index)
        {
            if (index >= steps.Count)
            {
                CompleteTutorial();
                return;
            }

            TutorialStep step = steps[index];
            Debug.Log($"[教程] 步骤 {index + 1}: {step.title}");

            // 更新 UI
            UpdateStepUI(step);

            // 显示高亮目标
            if (highlightObject != null && step.targetObject != null)
            {
                highlightObject.SetActive(true);
            }

            // 触发事件
            OnStepStart?.Invoke(index);
        }

        /// <summary>
        /// 检查步骤完成条件
        /// </summary>
        private void CheckStepCompletion()
        {
            if (currentStepIndex >= steps.Count) return;

            TutorialStep step = steps[currentStepIndex];
            bool completed = false;

            switch (step.conditionType)
            {
                case ConditionType.Move:
                    completed = CheckMoveCondition(step);
                    break;

                case ConditionType.Attack:
                    completed = CheckAttackCondition(step);
                    break;

                case ConditionType.Skill:
                    completed = CheckSkillCondition(step);
                    break;

                case ConditionType.Pickup:
                    completed = CheckPickupCondition(step);
                    break;

                case ConditionType.Equip:
                    completed = CheckEquipCondition(step);
                    break;

                case ConditionType.Talk:
                    completed = CheckTalkCondition(step);
                    break;

                case ConditionType.Kill:
                    completed = CheckKillCondition(step);
                    break;
            }

            if (completed)
            {
                CompleteStep();
            }
        }

        #region 条件检查

        private bool CheckMoveCondition(TutorialStep step)
        {
            // 检查玩家是否移动到目标位置
            if (step.targetPosition == null || player == null) return false;

            float distance = Vector2.Distance(player.position, step.targetPosition.position);
            return distance <= step.targetRange;
        }

        private bool CheckAttackCondition(TutorialStep step)
        {
            // 检查玩家是否进行了攻击
            // 由 PlayerAttack 调用 ReportAttack() 来触发
            return step.requiredCount > 0 && _killCount >= step.requiredCount;
        }

        private bool CheckSkillCondition(TutorialStep step)
        {
            // 检查玩家是否使用了技能
            // 由 PlayerSkills 调用 ReportSkillUse() 来触发
            return step.requiredCount > 0 && _killCount >= step.requiredCount;
        }

        private bool CheckPickupCondition(TutorialStep step)
        {
            // 检查玩家是否拾取了物品
            return step.requiredCount > 0 && _pickupCount >= step.requiredCount;
        }

        private bool CheckEquipCondition(TutorialStep step)
        {
            // 检查玩家是否穿戴了装备
            // TODO: 检查背包系统
            return false;
        }

        private bool CheckTalkCondition(TutorialStep step)
        {
            // 检查玩家是否与 NPC 对话
            // TODO: 检查对话系统
            return false;
        }

        private bool CheckKillCondition(TutorialStep step)
        {
            // 检查玩家是否击杀了敌人
            return step.requiredCount > 0 && _killCount >= step.requiredCount;
        }

        #endregion

        /// <summary>
        /// 完成当前步骤
        /// </summary>
        private void CompleteStep()
        {
            TutorialStep step = steps[currentStepIndex];
            Debug.Log($"[教程] 步骤 {currentStepIndex + 1} 完成！");

            // 播放完成特效
            if (step.completeEffect != null)
            {
                Instantiate(step.completeEffect, transform.position, Quaternion.identity);
            }

            // 触发事件
            OnStepComplete?.Invoke(currentStepIndex);

            // 进入下一步
            currentStepIndex++;
            if (currentStepIndex < steps.Count)
            {
                StartStep(currentStepIndex);
            }
            else
            {
                CompleteTutorial();
            }
        }

        /// <summary>
        /// 完成教程
        /// </summary>
        private void CompleteTutorial()
        {
            isTutorialActive = false;
            isTutorialComplete = true;

            Debug.Log("[教程] 教程完成！");

            // 隐藏 UI
            if (tutorialPanel != null)
            {
                tutorialPanel.SetActive(false);
            }

            // 隐藏高亮
            if (highlightObject != null)
            {
                highlightObject.SetActive(false);
            }

            // 触发事件
            OnTutorialComplete?.Invoke();
        }

        /// <summary>
        /// 更新步骤 UI
        /// </summary>
        private void UpdateStepUI(TutorialStep step)
        {
            if (stepTitleText != null)
            {
                stepTitleText.text = step.title;
            }

            if (stepDescriptionText != null)
            {
                stepDescriptionText.text = step.description;
            }

            if (stepHintText != null)
            {
                stepHintText.text = step.hint;
            }
        }

        /// <summary>
        /// 更新高亮物体位置
        /// </summary>
        private void UpdateHighlightPosition()
        {
            if (highlightObject == null) return;

            TutorialStep step = steps[currentStepIndex];
            if (step.targetObject != null)
            {
                highlightObject.transform.position = step.targetObject.position;
            }
            else if (step.targetPosition != null)
            {
                highlightObject.transform.position = step.targetPosition.position;
            }
        }

        #region 外部调用接口

        /// <summary>
        /// 报告攻击（由 PlayerAttack 调用）
        /// </summary>
        public void ReportAttack()
        {
            if (!isTutorialActive) return;
            _killCount++;
        }

        /// <summary>
        /// 报告技能使用（由 PlayerSkills 调用）
        /// </summary>
        public void ReportSkillUse()
        {
            if (!isTutorialActive) return;
            _killCount++;
        }

        /// <summary>
        /// 报告拾取（由 DropItem 调用）
        /// </summary>
        public void ReportPickup()
        {
            if (!isTutorialActive) return;
            _pickupCount++;
        }

        /// <summary>
        /// 报告击杀（由 EnemyBase 调用）
        /// </summary>
        public void ReportKill()
        {
            if (!isTutorialActive) return;
            _killCount++;
        }

        #endregion

        #region 自动创建 UI

        private void AutoCreateUI()
        {
            // 创建 Canvas
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObj = new GameObject("TutorialCanvas");
                canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<CanvasScaler>();
                canvasObj.AddComponent<GraphicRaycaster>();
            }

            // 教程面板（屏幕上方中央）
            tutorialPanel = new GameObject("TutorialPanel");
            tutorialPanel.transform.SetParent(canvas.transform, false);
            RectTransform rect = tutorialPanel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0, -10);
            rect.sizeDelta = new Vector2(500f, 120f);

            // 背景
            Image bg = tutorialPanel.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.15f, 0.9f);

            // 标题
            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(tutorialPanel.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0f, 1f);
            titleRect.anchoredPosition = new Vector2(20f, -15f);
            titleRect.sizeDelta = new Vector2(-40f, 30f);
            Text title = titleObj.AddComponent<Text>();
            title.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            title.fontSize = 20;
            title.alignment = TextAnchor.UpperLeft;
            title.color = new Color(1f, 0.9f, 0.5f, 1f);
            title.text = "教程步骤";
            stepTitleText = title;

            // 描述
            GameObject descObj = new GameObject("Description");
            descObj.transform.SetParent(tutorialPanel.transform, false);
            RectTransform descRect = descObj.AddComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0f, 1f);
            descRect.anchorMax = new Vector2(1f, 1f);
            descRect.pivot = new Vector2(0f, 1f);
            descRect.anchoredPosition = new Vector2(20f, -50f);
            descRect.sizeDelta = new Vector2(-40f, 30f);
            Text desc = descObj.AddComponent<Text>();
            desc.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            desc.fontSize = 15;
            desc.alignment = TextAnchor.UpperLeft;
            desc.color = new Color(0.85f, 0.85f, 0.85f, 1f);
            desc.text = "按照提示完成操作";
            stepDescriptionText = desc;

            // 提示
            GameObject hintObj = new GameObject("Hint");
            hintObj.transform.SetParent(tutorialPanel.transform, false);
            RectTransform hintRect = hintObj.AddComponent<RectTransform>();
            hintRect.anchorMin = new Vector2(1f, 0f);
            hintRect.anchorMax = new Vector2(1f, 0f);
            hintRect.pivot = new Vector2(1f, 0f);
            hintRect.anchoredPosition = new Vector2(-20f, 15f);
            hintRect.sizeDelta = new Vector2(200f, 25f);
            Text hint = hintObj.AddComponent<Text>();
            hint.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            hint.fontSize = 13;
            hint.alignment = TextAnchor.MiddleRight;
            hint.color = new Color(0.6f, 0.8f, 1f, 1f);
            hint.text = "按提示操作";
            stepHintText = hint;

            tutorialPanel.SetActive(false);
        }

        #endregion
    }

    /// <summary>
    /// 教程步骤数据
    /// </summary>
    [System.Serializable]
    public class TutorialStep
    {
        [Header("基本信息")]
        public string title;              // 步骤标题
        public string description;        // 步骤描述
        public string hint;               // 操作提示

        [Header("完成条件")]
        public ConditionType conditionType; // 条件类型
        public int requiredCount = 1;       // 需要完成的次数

        [Header("目标")]
        public Transform targetObject;      // 目标物体
        public Transform targetPosition;    // 目标位置
        public float targetRange = 2f;      // 目标范围

        [Header("特效")]
        public GameObject completeEffect;   // 完成特效
    }

    /// <summary>
    /// 教程条件类型
    /// </summary>
    public enum ConditionType
    {
        Move,       // 移动到指定位置
        Attack,     // 进行攻击
        Skill,      // 使用技能
        Pickup,     // 拾取物品
        Equip,      // 穿戴装备
        Talk,       // 与 NPC 对话
        Kill        // 击杀敌人
    }
}
