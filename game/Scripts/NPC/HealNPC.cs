using UnityEngine;
using DaotuGame.Player;

namespace DaotuGame.NPC
{
    /// <summary>
    /// 恢复NPC - 交互后恢复玩家满血
    /// </summary>
    public class HealNPC : NPCBase
    {
        [Header("恢复设置")]
        [Tooltip("恢复后的提示文字")]
        public string healMessage = "已恢复";

        [Header("对话设置")]
        [Tooltip("恢复前的对话")]
        public DialogueData healDialogue;

        [Header("冷却设置")]
        [Tooltip("恢复冷却时间（秒）")]
        public float healCooldown = 0f;
        private float _cooldownTimer = 0f;

        protected override void Awake()
        {
            base.Awake();
            npcType = NPCType.Heal;
            spriteColor = GetTypeColor(NPCType.Heal);
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = spriteColor;
            }
        }

        protected override void Start()
        {
            base.Start();

            // 注册对话数据
            if (DialogueUI.Instance != null && healDialogue != null)
            {
                DialogueUI.Instance.RegisterDialogue(healDialogue);
            }
        }

        protected override void Update()
        {
            base.Update();

            // 更新冷却计时器
            if (_cooldownTimer > 0f)
            {
                _cooldownTimer -= Time.deltaTime;
            }
        }

        /// <summary>
        /// 交互 - 恢复玩家满血
        /// </summary>
        public override void Interact()
        {
            base.Interact();

            // 检查冷却
            if (_cooldownTimer > 0f)
            {
                Debug.Log($"{npcName}: 恢复技能冷却中，请稍候...");
                return;
            }

            // 如果有对话，先显示对话
            if (healDialogue != null && DialogueUI.Instance != null)
            {
                DialogueUI.Instance.ShowDialogue(healDialogue);
            }
            else
            {
                // 直接恢复
                HealPlayer();
            }
        }

        /// <summary>
        /// 恢复玩家生命值到满
        /// </summary>
        private void HealPlayer()
        {
            var playerStats = FindObjectOfType<PlayerStats>();
            if (playerStats == null)
            {
                Debug.LogWarning("未找到玩家属性组件。");
                return;
            }

            // 检查是否已满血
            if (playerStats.currentHealth >= playerStats.maxHealth)
            {
                Debug.Log($"{npcName}: 你的生命值已满，无需恢复。");
                return;
            }

            // 恢复满血
            playerStats.Heal(playerStats.maxHealth);
            Debug.Log($"{npcName}: {healMessage}！生命值已完全恢复。");

            // 设置冷却
            if (healCooldown > 0f)
            {
                _cooldownTimer = healCooldown;
            }
        }
    }
}
