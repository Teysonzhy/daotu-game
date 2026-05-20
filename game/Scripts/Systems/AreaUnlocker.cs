using UnityEngine;
using UnityEngine.Events;
using DaotuGame.Player;
using DaotuGame.Items;
using DaotuGame.Quest;

namespace DaotuGame.Systems
{
    /// <summary>
    /// 区域解锁器 - 管理游戏区域的解锁条件检测和状态切换
    /// 玩家需要满足等级、任务和物品条件才能解锁新区域
    /// </summary>
    public class AreaUnlocker : MonoBehaviour
    {
        [Header("目标区域")]
        public string targetSceneName;      // 目标场景名称

        [Header("解锁条件")]
        public int requiredLevel = 1;       // 需要达到的等级
        public string requiredQuestId;      // 需要完成的任务ID
        public string requiredItemId;       // 需要拥有的物品ID

        [Header("特效")]
        public GameObject unlockEffect;     // 解锁时播放的特效
        public GameObject lockIcon;         // 锁定状态下显示的锁图标
        public GameObject conditionPanel;   // 条件提示面板

        [Header("状态")]
        public bool isUnlocked = false;     // 区域是否已解锁

        // 事件
        public UnityEvent OnAreaUnlocked;   // 区域解锁时触发
        public UnityEvent OnAreaLocked;     // 区域锁定时触发

        // 内部状态
        private Collider2D _interactionCollider; // 交互碰撞体

        protected void Awake()
        {
            _interactionCollider = GetComponent<Collider2D>();
        }

        protected void Start()
        {
            // 初始化时检查解锁状态
            CheckUnlockConditions();
        }

        protected void Update()
        {
            // 持续检测解锁条件（玩家可能随时满足条件）
            if (!isUnlocked)
            {
                CheckUnlockConditions();
            }
        }

        /// <summary>
        /// 检测玩家是否满足解锁条件
        /// 需要同时满足：等级 >= 要求等级、已完成指定任务、拥有指定物品
        /// </summary>
        public void CheckUnlockConditions()
        {
            if (isUnlocked) return;

            // 检查等级条件
            if (!CheckLevelCondition())
            {
                return;
            }

            // 检查任务条件（如果设置了任务ID）
            if (!string.IsNullOrEmpty(requiredQuestId) && !CheckQuestCondition())
            {
                return;
            }

            // 检查物品条件（如果设置了物品ID）
            if (!string.IsNullOrEmpty(requiredItemId) && !CheckItemCondition())
            {
                return;
            }

            // 所有条件满足，解锁区域
            UnlockArea();
        }

        /// <summary>
        /// 检查等级条件
        /// </summary>
        /// <returns>是否满足等级要求</returns>
        private bool CheckLevelCondition()
        {
            var playerStats = UnityEngine.Object.FindObjectOfType<Player.PlayerStats>();
            if (playerStats == null) return false;

            return playerStats.level >= requiredLevel;
        }

        /// <summary>
        /// 检查任务完成条件
        /// </summary>
        /// <returns>是否已完成指定任务</returns>
        private bool CheckQuestCondition()
        {
            var questManager = Quest.QuestManager.Instance;
            if (questManager == null) return false;

            return questManager.IsQuestCompleted(requiredQuestId);
        }

        /// <summary>
        /// 检查物品拥有条件
        /// </summary>
        /// <returns>是否拥有指定物品</returns>
        private bool CheckItemCondition()
        {
            var inventory = UnityEngine.Object.FindObjectOfType<Items.PlayerInventory>();
            if (inventory == null) return false;

            return inventory.HasItem(requiredItemId);
        }

        /// <summary>
        /// 解锁区域
        /// </summary>
        public void UnlockArea()
        {
            if (isUnlocked) return;

            isUnlocked = true;

            // 隐藏锁图标和条件提示
            if (lockIcon != null)
            {
                lockIcon.SetActive(false);
            }

            if (conditionPanel != null)
            {
                conditionPanel.SetActive(false);
            }

            // 播放解锁特效
            if (unlockEffect != null)
            {
                unlockEffect.SetActive(true);
                // 特效播放后自动隐藏
                Invoke(nameof(HideUnlockEffect), 3f);
            }

            // 启用交互碰撞体
            if (_interactionCollider != null)
            {
                _interactionCollider.enabled = true;
            }

            // 触发解锁事件
            OnAreaUnlocked?.Invoke();

            Debug.Log($"区域已解锁：{targetSceneName}");
        }

        /// <summary>
        /// 锁定区域
        /// </summary>
        public void LockArea()
        {
            isUnlocked = false;

            // 显示锁图标和条件提示
            if (lockIcon != null)
            {
                lockIcon.SetActive(true);
            }

            if (conditionPanel != null)
            {
                conditionPanel.SetActive(true);
                UpdateConditionText();
            }

            // 禁用交互碰撞体
            if (_interactionCollider != null)
            {
                _interactionCollider.enabled = false;
            }

            // 触发锁定事件
            OnAreaLocked?.Invoke();

            Debug.Log($"区域已锁定：{targetSceneName}");
        }

        /// <summary>
        /// 隐藏解锁特效
        /// </summary>
        private void HideUnlockEffect()
        {
            if (unlockEffect != null)
            {
                unlockEffect.SetActive(false);
            }
        }

        /// <summary>
        /// 更新条件提示文字
        /// </summary>
        private void UpdateConditionText()
        {
            // TODO: 更新条件面板中的文字，显示具体的解锁条件
            // 例如："需要等级 10\n需要完成任务：xxx\n需要物品：xxx"
        }

        /// <summary>
        /// 玩家与区域入口交互时触发
        /// </summary>
        protected void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            if (isUnlocked)
            {
                // 已解锁，加载目标场景
                EnterArea();
            }
            else
            {
                // 未解锁，显示条件提示
                ShowConditionHint();
            }
        }

        /// <summary>
        /// 进入已解锁的区域
        /// </summary>
        private void EnterArea()
        {
            if (string.IsNullOrEmpty(targetSceneName))
            {
                Debug.LogWarning("未设置目标场景名称。");
                return;
            }

            // 自动存档后加载场景
            if (SaveSystem.Instance != null) SaveSystem.Instance.AutoSave();
            Core.SceneLoader.Instance.LoadScene(targetSceneName);
        }

        /// <summary>
        /// 显示解锁条件提示
        /// </summary>
        private void ShowConditionHint()
        {
            if (conditionPanel != null)
            {
                conditionPanel.SetActive(true);
                UpdateConditionText();
            }

            Debug.Log($"区域未解锁，需要满足以下条件：等级>={requiredLevel}" +
                      (string.IsNullOrEmpty(requiredQuestId) ? "" : $"，完成任务：{requiredQuestId}") +
                      (string.IsNullOrEmpty(requiredItemId) ? "" : $"，拥有物品：{requiredItemId}"));
        }
    }
}
