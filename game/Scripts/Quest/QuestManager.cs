using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace DaotuGame.Quest
{
    /// <summary>
    /// 任务管理器 - 单例，管理当前任务的接取、进度和完成
    /// </summary>
    public class QuestManager : MonoBehaviour
    {
        public static QuestManager Instance { get; private set; }

        [Header("当前任务")]
        public QuestData currentQuest; // 当前正在进行的任务

        [Header("任务进度")]
        public int killCount = 0;      // 击杀计数
        public int collectCount = 0;   // 收集计数

        // 事件
        public UnityEvent<QuestData> OnQuestAccepted;      // 任务被接取时触发
        public UnityEvent<QuestData, int, int> OnQuestProgress; // 任务进度更新时触发（任务数据, 当前进度, 目标数量）
        public UnityEvent<QuestData> OnQuestCompleted;     // 任务完成时触发

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>
        /// 接受任务
        /// </summary>
        /// <param name="quest">要接受的任务数据</param>
        public void AcceptQuest(QuestData quest)
        {
            if (quest == null)
            {
                Debug.LogWarning("无法接受空任务。");
                return;
            }

            currentQuest = quest;
            killCount = 0;
            collectCount = 0;

            Debug.Log($"接受任务：{quest.questName} - {quest.description}");
            OnQuestAccepted?.Invoke(quest);
        }

        /// <summary>
        /// 更新任务进度
        /// 根据当前任务类型自动累加对应的计数器
        /// </summary>
        /// <param name="amount">进度增量</param>
        public void UpdateProgress(int amount = 1)
        {
            if (currentQuest == null) return;

            int currentProgress = 0;

            switch (currentQuest.questType)
            {
                case QuestType.Kill:
                case QuestType.Boss:
                    killCount += amount;
                    currentProgress = killCount;
                    break;

                case QuestType.Collect:
                    collectCount += amount;
                    currentProgress = collectCount;
                    break;

                case QuestType.Talk:
                    // 对话任务直接累加进度
                    killCount += amount; // 复用killCount作为通用计数
                    currentProgress = killCount;
                    break;
            }

            // 触发进度更新事件
            OnQuestProgress?.Invoke(currentQuest, currentProgress, currentQuest.targetCount);

            // 检查任务是否完成
            CheckCompletion();
        }

        /// <summary>
        /// 检查当前任务是否完成
        /// </summary>
        public void CheckCompletion()
        {
            if (currentQuest == null) return;

            int currentProgress = GetCurrentProgress();
            if (currentQuest.IsComplete(currentProgress))
            {
                CompleteQuest();
            }
        }

        /// <summary>
        /// 完成当前任务，发放奖励
        /// </summary>
        public void CompleteQuest()
        {
            if (currentQuest == null) return;

            Debug.Log($"任务完成：{currentQuest.questName}");

            // 发放经验奖励
            var playerStats = FindObjectOfType<DaotuGame.Player.PlayerStats>();
            if (playerStats != null && currentQuest.rewardExp > 0)
            {
                playerStats.AddExp(currentQuest.rewardExp);
                Debug.Log($"获得经验奖励：{currentQuest.rewardExp}");
            }

            // 发放物品奖励
            var inventory = FindObjectOfType<DaotuGame.Items.PlayerInventory>();
            if (inventory != null)
            {
                foreach (QuestRewardItem reward in currentQuest.rewardItems)
                {
                    if (reward.itemData != null)
                    {
                        inventory.AddItem(reward.itemData, reward.count);
                        Debug.Log($"获得物品奖励：{reward.itemData.itemName} x{reward.count}");
                    }
                }
            }

            // 触发任务完成事件
            OnQuestCompleted?.Invoke(currentQuest);

            // 记录已完成的任务ID
            if (!string.IsNullOrEmpty(currentQuest.questId))
            {
                _completedQuestIds.Add(currentQuest.questId);
            }

            // 不自动接取下一个任务，让玩家去找NPC手动接取
            string completedQuestName = currentQuest.questName;
            QuestData nextQuest = currentQuest.nextQuest;
            currentQuest = null;

            Debug.Log($"任务「{completedQuestName}」已完成！去找NPC领取下一个任务吧。");
        }

        /// <summary>
        /// 获取当前任务的进度值（公开方法）
        /// </summary>
        public int GetCurrentProgressDisplay()
        {
            return GetCurrentProgress();
        }

        /// <summary>
        /// 获取当前任务的进度值
        /// </summary>
        /// <returns>当前进度</returns>
        private int GetCurrentProgress()
        {
            if (currentQuest == null) return 0;

            return currentQuest.questType switch
            {
                QuestType.Kill => killCount,
                QuestType.Collect => collectCount,
                QuestType.Talk => killCount, // 复用killCount
                QuestType.Boss => killCount,
                _ => 0
            };
        }

        /// <summary>
        /// 检查指定任务是否已完成
        /// </summary>
        /// <param name="questId">任务ID</param>
        /// <returns>是否已完成</returns>
        public bool IsQuestCompleted(string questId)
        {
            return _completedQuestIds.Contains(questId);
        }

        /// <summary>
        /// 获取所有已完成任务的ID列表
        /// </summary>
        /// <returns>已完成任务ID列表</returns>
        public List<string> GetCompletedQuestIds()
        {
            return new List<string>(_completedQuestIds);
        }

        /// <summary>
        /// 从存档数据恢复已完成任务列表
        /// </summary>
        /// <param name="questIds">已完成任务ID列表</param>
        public void LoadCompletedQuestIds(List<string> questIds)
        {
            _completedQuestIds.Clear();
            if (questIds != null)
            {
                _completedQuestIds.AddRange(questIds);
            }
        }

        // 已完成任务ID列表（运行时记录）
        private List<string> _completedQuestIds = new List<string>();
    }
}
