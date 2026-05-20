using System.Collections.Generic;
using UnityEngine;
using DaotuGame.Quest;

namespace DaotuGame.NPC
{
    /// <summary>
    /// 任务NPC - 提供任务接取和对话功能
    /// 检查玩家是否有可接取的任务，有则打开对话嵌入任务选项，无则显示默认对话
    /// </summary>
    public class QuestNPC : NPCBase
    {
        [Header("任务设置")]
        [Tooltip("可接取的任务列表")]
        public List<QuestData> availableQuests = new List<QuestData>();

        [Header("任务对话")]
        [Tooltip("有任务可接时的对话")]
        public DialogueData questAvailableDialogue;

        protected override void Awake()
        {
            base.Awake();
            npcType = NPCType.Quest;
            spriteColor = GetTypeColor(NPCType.Quest);
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = spriteColor;
            }
        }

        protected override void Start()
        {
            base.Start();

            // 注册对话数据到DialogueUI缓存
            if (DialogueUI.Instance != null)
            {
                if (defaultDialogue != null)
                {
                    DialogueUI.Instance.RegisterDialogue(defaultDialogue);
                }
                if (questAvailableDialogue != null)
                {
                    DialogueUI.Instance.RegisterDialogue(questAvailableDialogue);
                }
            }
        }

        /// <summary>
        /// 交互 - 检查任务状态并打开对话
        /// </summary>
        public override void Interact()
        {
            base.Interact();

            // 确保DialogueUI存在
            if (DialogueUI.Instance == null)
            {
                Debug.LogWarning("DialogueUI实例不存在，无法打开对话。");
                return;
            }

            var questManager = QuestManager.Instance;
            if (questManager == null)
            {
                questManager = FindObjectOfType<QuestManager>();
            }

            // 1. 检查当前任务是否已完成（可交付）
            if (questManager != null && questManager.currentQuest != null)
            {
                int progress = questManager.GetCurrentProgressDisplay();
                if (questManager.currentQuest.IsComplete(progress))
                {
                    // 任务完成，显示交付对话
                    string questName = questManager.currentQuest.questName;
                    DialogueData completeDialogue = CreateDialogue("quest_complete_" + questManager.currentQuest.questId,
                        npcName, $"太好了！你已经完成了任务「{questName}」！\n\n请领取奖励。",
                        new string[] { "领取奖励" }, new DialogueAction[] { DialogueAction.CompleteQuest });
                    DialogueUI.Instance.ShowDialogue(completeDialogue);
                    return;
                }
            }

            // 2. 检查是否有可接取的任务
            QuestData availableQuest = GetAvailableQuest();

            if (availableQuest != null)
            {
                // 有任务可接取，显示任务对话
                if (questAvailableDialogue != null)
                {
                    DialogueUI.Instance.ShowDialogue(questAvailableDialogue);
                }
                else
                {
                    // 没有配置任务对话，直接接取任务
                    AcceptQuestDirectly(availableQuest);
                }
            }
            else
            {
                // 没有可接取的任务，显示默认对话
                if (defaultDialogue != null)
                {
                    DialogueUI.Instance.ShowDialogue(defaultDialogue);
                }
                else
                {
                    Debug.Log($"{npcName}: 暂时没有可接取的任务。");
                }
            }
        }

        /// <summary>
        /// 创建对话数据（辅助方法）
        /// </summary>
        private DialogueData CreateDialogue(string id, string speaker, string content,
            string[] choiceTexts = null, DialogueAction[] choiceActions = null)
        {
            DialogueData dialogue = ScriptableObject.CreateInstance<DialogueData>();
            dialogue.dialogueId = id;
            dialogue.lines = new System.Collections.Generic.List<DialogueLine>();

            DialogueLine line = new DialogueLine
            {
                speaker = speaker,
                content = content,
                choices = new System.Collections.Generic.List<DialogueChoice>()
            };

            if (choiceTexts != null && choiceActions != null)
            {
                for (int i = 0; i < choiceTexts.Length && i < choiceActions.Length; i++)
                {
                    line.choices.Add(new DialogueChoice
                    {
                        choiceText = choiceTexts[i],
                        action = choiceActions[i]
                    });
                }
            }
            else
            {
                line.choices.Add(new DialogueChoice
                {
                    choiceText = "再见",
                    action = DialogueAction.Close
                });
            }

            dialogue.lines.Add(line);
            return dialogue;
        }

        /// <summary>
        /// 获取当前可接取的任务
        /// </summary>
        /// <returns>可接取的任务数据，无则返回null</returns>
        private QuestData GetAvailableQuest()
        {
            var questManager = QuestManager.Instance;
            if (questManager == null)
            {
                questManager = FindObjectOfType<QuestManager>();
            }

            foreach (var quest in availableQuests)
            {
                if (quest == null) continue;

                // 检查任务是否已完成
                if (questManager != null && questManager.IsQuestCompleted(quest.questId))
                {
                    continue;
                }

                // 检查是否已在进行中
                if (questManager != null && questManager.currentQuest != null
                    && questManager.currentQuest.questId == quest.questId)
                {
                    continue;
                }

                // 任务可接取
                return quest;
            }

            return null;
        }

        /// <summary>
        /// 直接接取任务（无对话时使用）
        /// </summary>
        /// <param name="quest">要接取的任务</param>
        private void AcceptQuestDirectly(QuestData quest)
        {
            var questManager = QuestManager.Instance;
            if (questManager == null)
            {
                questManager = FindObjectOfType<QuestManager>();
            }

            if (questManager != null)
            {
                questManager.AcceptQuest(quest);
                Debug.Log($"{npcName}: 接受了任务「{quest.questName}」！");
            }
        }

        /// <summary>
        /// 接受指定任务（供DialogueAction调用）
        /// </summary>
        /// <param name="quest">要接取的任务</param>
        public void AcceptQuest(QuestData quest)
        {
            if (quest == null) return;

            var questManager = QuestManager.Instance;
            if (questManager == null)
            {
                questManager = FindObjectOfType<QuestManager>();
            }

            if (questManager != null)
            {
                questManager.AcceptQuest(quest);
                Debug.Log($"{npcName}: 接受了任务「{quest.questName}」！");
            }
        }

        /// <summary>
        /// 完成指定任务（供DialogueAction调用）
        /// </summary>
        /// <param name="quest">要完成的任务</param>
        public void CompleteQuest(QuestData quest)
        {
            if (quest == null) return;

            var questManager = QuestManager.Instance;
            if (questManager == null)
            {
                questManager = FindObjectOfType<QuestManager>();
            }

            if (questManager != null && questManager.currentQuest != null
                && questManager.currentQuest.questId == quest.questId)
            {
                questManager.CompleteQuest();
                Debug.Log($"{npcName}: 任务「{quest.questName}」已完成！");
            }
        }

        /// <summary>
        /// 接取第一个可接取的任务（供DialogueUI调用）
        /// </summary>
        public void AcceptFirstAvailableQuest()
        {
            QuestData quest = GetAvailableQuest();
            if (quest != null)
            {
                AcceptQuestDirectly(quest);
            }
        }

        /// <summary>
        /// 完成当前任务（供DialogueUI调用）
        /// </summary>
        public void CompleteCurrentQuest()
        {
            var questManager = QuestManager.Instance;
            if (questManager == null)
            {
                questManager = FindObjectOfType<QuestManager>();
            }

            if (questManager != null && questManager.currentQuest != null)
            {
                questManager.CompleteQuest();
                Debug.Log($"{npcName}: 任务「{questManager.currentQuest.questName}」已完成！");
            }
        }
    }
}
