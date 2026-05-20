using System.Collections.Generic;
using UnityEngine;

namespace DaotuGame.NPC
{
    /// <summary>
    /// 对话动作枚举 - 选项触发后的动作类型
    /// </summary>
    public enum DialogueAction
    {
        None,           // 无动作，仅跳转对话
        AcceptQuest,    // 接受任务
        CompleteQuest,  // 完成任务
        OpenShop,       // 打开商店
        Heal,           // 恢复生命
        Close           // 关闭对话
    }

    /// <summary>
    /// 对话选项 - 玩家可以选择的回复/动作
    /// </summary>
    [System.Serializable]
    public struct DialogueChoice
    {
        [Tooltip("选项显示文字")]
        public string choiceText;

        [Tooltip("选择后跳转的对话ID，为空则关闭对话")]
        public string nextDialogueId;

        [Tooltip("选择后触发的动作")]
        public DialogueAction action;
    }

    /// <summary>
    /// 对话行 - 单条对话内容
    /// </summary>
    [System.Serializable]
    public struct DialogueLine
    {
        [Tooltip("说话人名字")]
        public string speaker;

        [Tooltip("对话内容")]
        [TextArea]
        public string content;

        [Tooltip("该行对话后的选项列表")]
        public List<DialogueChoice> choices;
    }

    /// <summary>
    /// 对话数据 - ScriptableObject，定义一段完整的对话内容
    /// 策划可通过创建资产文件来配置NPC对话
    /// </summary>
    [CreateAssetMenu(fileName = "NewDialogueData", menuName = "Daotu/NPC/DialogueData")]
    public class DialogueData : ScriptableObject
    {
        [Header("基本信息")]
        [Tooltip("对话唯一标识，用于选项跳转")]
        public string dialogueId;

        [Header("对话内容")]
        [Tooltip("对话行列表，按顺序显示")]
        public List<DialogueLine> lines = new List<DialogueLine>();

        /// <summary>
        /// 获取指定对话行
        /// </summary>
        /// <param name="index">行索引</param>
        /// <returns>对话行数据</returns>
        public DialogueLine GetLine(int index)
        {
            if (index >= 0 && index < lines.Count)
            {
                return lines[index];
            }
            return default;
        }

        /// <summary>
        /// 获取对话总行数
        /// </summary>
        public int LineCount => lines != null ? lines.Count : 0;
    }
}
