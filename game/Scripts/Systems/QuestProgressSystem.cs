using UnityEngine;
using DaotuGame.Enemy;
using DaotuGame.Quest;
using DaotuGame.Items;

namespace DaotuGame.Systems
{
    /// <summary>
    /// 任务进度联动系统 - 自动更新任务进度
    /// 监听击杀、收集等事件，自动推进任务
    /// </summary>
    public class QuestProgressSystem : MonoBehaviour
    {
        public static QuestProgressSystem Instance { get; private set; }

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
        /// 敌人死亡时调用 - 更新击杀类任务进度
        /// </summary>
        public void OnEnemyKilled(EnemyBase enemy)
        {
            var questManager = QuestManager.Instance;
            if (questManager == null || questManager.currentQuest == null) return;

            QuestData currentQuest = questManager.currentQuest;

            // 检查是否符合任务目标
            bool isTargetEnemy = false;

            switch (currentQuest.questType)
            {
                case QuestType.Kill:
                case QuestType.Boss:
                    // 检查敌人标签是否匹配
                    if (!string.IsNullOrEmpty(currentQuest.targetEnemyTag))
                    {
                        isTargetEnemy = enemy.CompareTag(currentQuest.targetEnemyTag);
                    }
                    break;

                case QuestType.Collect:
                    // 击杀任务不触发收集进度，由拾取系统处理
                    return;
            }

            if (isTargetEnemy)
            {
                Debug.Log($"任务进度更新：击杀 {enemy.enemyName}");
                questManager.UpdateProgress(1);
            }
        }

        /// <summary>
        /// 物品拾取时调用 - 更新收集类任务进度
        /// </summary>
        public void OnItemPickedUp(ItemData item, int count)
        {
            var questManager = QuestManager.Instance;
            if (questManager == null || questManager.currentQuest == null) return;

            QuestData currentQuest = questManager.currentQuest;

            // 只处理收集任务
            if (currentQuest.questType != QuestType.Collect) return;

            // 检查物品 ID 是否匹配
            if (!string.IsNullOrEmpty(currentQuest.requiredItemId) && 
                item.itemId == currentQuest.requiredItemId)
            {
                Debug.Log($"任务进度更新：拾取 {item.itemName} x{count}");
                questManager.UpdateProgress(count);
            }
        }

        /// <summary>
        /// NPC 对话时调用 - 更新对话类任务进度
        /// </summary>
        public void OnTalkToNPC(string npcId)
        {
            var questManager = QuestManager.Instance;
            if (questManager == null || questManager.currentQuest == null) return;

            QuestData currentQuest = questManager.currentQuest;

            // 只处理对话任务
            if (currentQuest.questType != QuestType.Talk) return;

            // 对话任务直接增加进度
            Debug.Log($"任务进度更新：与 NPC 对话");
            questManager.UpdateProgress(1);
        }
    }
}
