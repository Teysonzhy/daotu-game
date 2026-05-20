using System.Collections.Generic;
using UnityEngine;

namespace DaotuGame.Quest
{
    /// <summary>
    /// 任务类型枚举
    /// </summary>
    public enum QuestType
    {
        Kill,     // 击杀任务
        Collect,  // 收集任务
        Talk,     // 对话任务
        Boss      // Boss任务
    }

    /// <summary>
    /// 任务奖励条目 - 定义任务完成后的物品奖励
    /// </summary>
    [System.Serializable]
    public class QuestRewardItem
    {
        public DaotuGame.Items.ItemData itemData; // 奖励物品数据
        public int count = 1;                      // 奖励数量
    }

    /// <summary>
    /// 任务数据 - 定义任务的全部信息
    /// 使用ScriptableObject，方便策划配置任务链和奖励
    /// </summary>
    [CreateAssetMenu(fileName = "NewQuestData", menuName = "Daotu/Quest/QuestData")]
    public class QuestData : ScriptableObject
    {
        [Header("基本信息")]
        public string questId;         // 任务唯一标识
        public string questName;       // 任务名称
        [TextArea]
        public string description;     // 任务描述

        [Header("任务类型")]
        public QuestType questType;    // 任务类型

        [Header("任务目标")]
        public int targetCount = 1;    // 目标完成数量

        [Header("收集任务参数")]
        public string requiredItemId;  // 需要收集的物品ID（收集任务用）

        [Header("击杀任务参数")]
        public string targetEnemyTag;  // 目标敌人标签（击杀任务用）

        [Header("任务奖励")]
        public int rewardExp;                          // 经验奖励
        public List<QuestRewardItem> rewardItems = new List<QuestRewardItem>(); // 物品奖励列表

        [Header("任务链")]
        public QuestData nextQuest; // 下一个任务（用于串联任务链）

        /// <summary>
        /// 检查任务是否已完成
        /// 需要结合QuestManager中的当前进度来判断
        /// </summary>
        /// <param name="currentProgress">当前进度值</param>
        /// <returns>任务是否完成</returns>
        public bool IsComplete(int currentProgress)
        {
            return currentProgress >= targetCount;
        }
    }
}
