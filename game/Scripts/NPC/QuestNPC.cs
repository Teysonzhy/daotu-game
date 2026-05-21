using UnityEngine;
using DaotuGame.Quest;

namespace DaotuGame.NPC
{
    /// <summary>
    /// 任务 NPC - 提供任务接取和交付功能
    /// 挂载到 NPC 游戏对象上，配置任务列表
    /// </summary>
    public class QuestNPC : MonoBehaviour
    {
        [Header("NPC 信息")]
        public string npcName = "村长";
        [TextArea(3, 5)]
        public string greetingText = "欢迎来到盘古村，年轻的盘古。外面很危险，先帮我做点事吧。";

        [Header("可接取任务")]
        public QuestData[] availableQuests;  // 玩家可接取的任务列表

        [Header("配置")]
        public float interactionRange = 2f;  // 交互距离

        // 玩家引用
        private Transform _player;

        // 是否在交互范围内
        private bool _isPlayerInRange = false;

        protected void Start()
        {
            _player = GameObject.FindGameObjectWithTag("Player")?.transform;
        }

        protected void Update()
        {
            if (_player == null) return;

            // 检测玩家距离
            float distance = Vector2.Distance(transform.position, _player.position);
            _isPlayerInRange = distance <= interactionRange;

            // 玩家在范围内且按下交互键（F 键）
            if (_isPlayerInRange && Input.GetKeyDown(KeyCode.F))
            {
                OpenQuestDialog();
            }
        }

        /// <summary>
        /// 打开任务对话界面
        /// </summary>
        private void OpenQuestDialog()
        {
            Debug.Log($"与 {npcName} 对话");

            // 检查是否有可接取的任务
            var questManager = QuestManager.Instance;
            if (questManager == null)
            {
                Debug.LogWarning("QuestManager 未找到");
                return;
            }

            // 优先检查是否有已完成待交付的任务
            if (questManager.currentQuest == null && HasCompletedQuestInDialog())
            {
                DeliverQuest();
            }
            else
            {
                // 显示可接取任务列表
                ShowAvailableQuests();
            }
        }

        /// <summary>
        /// 检查对话中是否有已完成待交付的任务
        /// </summary>
        private bool HasCompletedQuestInDialog()
        {
            var questManager = QuestManager.Instance;
            if (questManager.currentQuest == null) return false;

            int currentProgress = questManager.GetCurrentProgressDisplay();
            return questManager.currentQuest.IsComplete(currentProgress);
        }

        /// <summary>
        /// 交付当前任务
        /// </summary>
        private void DeliverQuest()
        {
            var questManager = QuestManager.Instance;
            if (questManager.currentQuest == null) return;

            QuestData completedQuest = questManager.currentQuest;
            int currentProgress = questManager.GetCurrentProgressDisplay();

            if (completedQuest.IsComplete(currentProgress))
            {
                Debug.Log($"交付任务：{completedQuest.questName}");
                questManager.CompleteQuest();

                // 显示交付成功提示
                ShowDialog($"任务完成！\n\n{completedQuest.questName}\n\n获得经验：{completedQuest.rewardExp}\n\n{GetRewardText(completedQuest)}");
            }
        }

        /// <summary>
        /// 显示可接取任务列表（带选项）
        /// </summary>
        private void ShowAvailableQuests()
        {
            if (availableQuests == null || availableQuests.Length == 0)
            {
                ShowDialog($"{npcName}：\n\n{greetingText}\n\n（暂无可接取任务）");
                return;
            }

            // 过滤已完成的和正在进行中的任务
            var questManager = QuestManager.Instance;
            System.Collections.Generic.List<QuestData> availableList = new System.Collections.Generic.List<QuestData>();
            System.Collections.Generic.List<string> optionTexts = new System.Collections.Generic.List<string>();
            System.Collections.Generic.List<System.Action> callbacks = new System.Collections.Generic.List<System.Action>();

            for (int i = 0; i < availableQuests.Length; i++)
            {
                QuestData quest = availableQuests[i];
                if (quest == null) continue;

                // 检查是否已完成
                if (questManager.IsQuestCompleted(quest.questId))
                {
                    continue;
                }

                // 检查是否已在进行中
                if (questManager.currentQuest != null && questManager.currentQuest.questId == quest.questId)
                {
                    continue;
                }

                availableList.Add(quest);
                optionTexts.Add($"接取：{quest.questName}");
                int questIndex = i; // 闭包需要
                callbacks.Add(() => AcceptQuest(questIndex));
            }

            // 添加"离开"选项
            optionTexts.Add("离开");
            callbacks.Add(() => { /* 什么也不做，关闭对话 */ });

            // 显示对话和选项
            var dialogUI = DaotuGame.UI.DialogUI.Instance;
            if (dialogUI != null)
            {
                string greeting = $"{npcName}：\n\n{greetingText}\n\n有什么可以帮你的吗？";
                dialogUI.ShowDialogWithOptions(greeting, optionTexts.ToArray(), callbacks.ToArray(), this);
            }
        }

        /// <summary>
        /// 获取任务目标的文字描述
        /// </summary>
        private string GetQuestTargetText(QuestData quest)
        {
            switch (quest.questType)
            {
                case QuestType.Kill:
                    return $"击杀 {quest.targetCount} 个 {quest.targetEnemyTag}";
                case QuestType.Collect:
                    return $"收集 {quest.targetCount} 个 {quest.requiredItemId}";
                case QuestType.Talk:
                    return $"与 NPC 对话 {quest.targetCount} 次";
                case QuestType.Boss:
                    return $"击败 Boss {quest.targetCount} 次";
                default:
                    return $"完成 {quest.targetCount} 个目标";
            }
        }

        /// <summary>
        /// 获取任务奖励的文字描述
        /// </summary>
        private string GetRewardText(QuestData quest)
        {
            if (quest.rewardItems == null || quest.rewardItems.Count == 0)
            {
                return "";
            }

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("，物品：");
            for (int i = 0; i < quest.rewardItems.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append($"{quest.rewardItems[i].itemData.itemName} x{quest.rewardItems[i].count}");
            }
            return sb.ToString();
        }

        /// <summary>
        /// 显示对话（使用 DialogUI）
        /// </summary>
        private void ShowDialog(string text)
        {
            var dialogUI = DaotuGame.UI.DialogUI.Instance;
            if (dialogUI != null)
            {
                dialogUI.ShowDialog(text, this);
            }
            else
            {
                Debug.Log($"[对话]\n{text}");
            }
        }

        /// <summary>
        /// 接取任务（由 UI 系统调用）
        /// </summary>
        public void AcceptQuest(int questIndex)
        {
            if (questIndex < 0 || questIndex >= availableQuests.Length)
            {
                Debug.LogWarning($"无效的任务索引：{questIndex}");
                return;
            }

            QuestData quest = availableQuests[questIndex];
            if (quest == null)
            {
                Debug.LogWarning($"任务数据为空：{questIndex}");
                return;
            }

            var questManager = QuestManager.Instance;
            if (questManager == null)
            {
                Debug.LogWarning("QuestManager 未找到");
                return;
            }

            // 检查是否已接取其他任务
            if (questManager.currentQuest != null)
            {
                ShowDialog("你还有一个未完成的任务，请先完成它。");
                return;
            }

            // 接取任务
            questManager.AcceptQuest(quest);
            ShowDialog($"已接取任务：{quest.questName}\n\n{quest.description}\n\n目标：{GetQuestTargetText(quest)}");
        }

        /// <summary>
        /// 绘制交互范围（Editor 中可见）
        /// </summary>
        protected virtual void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionRange);
        }
    }
}
