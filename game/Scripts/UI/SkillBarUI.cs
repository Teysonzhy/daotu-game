using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using DaotuGame.Player;

namespace DaotuGame.UI
{
    /// <summary>
    /// 技能栏UI - 屏幕底部技能栏
    /// 显示已学习的技能图标，J/K/L/U/I对应5个技能槽位
    /// 显示冷却时间遮罩，快捷键提示
    /// </summary>
    public class SkillBarUI : MonoBehaviour
    {
        [Header("技能栏设置")]
        public int slotCount = 5;              // 技能槽位数量
        public float slotSize = 60f;           // 槽位大小
        public float slotSpacing = 8f;         // 槽位间距
        public float barOffsetY = 80f;         // 距屏幕底部偏移

        [Header("引用")]
        public FiveElementSkillSystem skillSystem;

        // 快捷键配置
        private static readonly KeyCode[] hotkeys = new KeyCode[]
        {
            KeyCode.J, KeyCode.K, KeyCode.L, KeyCode.U, KeyCode.I
        };
        private static readonly string[] hotkeyLabels = { "J", "K", "L", "U", "I" };

        // 五行颜色
        private static readonly Color[] elementColors = new Color[]
        {
            new Color(0.85f, 0.85f, 0.9f),  // 金 - 银白
            new Color(0.2f, 0.7f, 0.2f),    // 木 - 绿色
            new Color(0.2f, 0.4f, 0.9f),    // 水 - 蓝色
            new Color(0.9f, 0.3f, 0.1f),    // 火 - 红色
            new Color(0.7f, 0.5f, 0.2f)     // 土 - 土黄
        };

        // UI组件
        private GameObject mainCanvas;
        private GameObject barObj;

        // 技能槽位UI数据
        private struct SkillSlotUI
        {
            public GameObject slotObj;
            public Image iconImage;           // 技能图标
            public Image cooldownMask;        // 冷却遮罩
            public Text cooldownText;         // 冷却时间文字
            public Text hotkeyText;           // 快捷键提示
            public Text skillNameText;        // 技能名称
            public Image activeBorder;        // 激活状态边框
            public Image lockMask;            // 未解锁遮罩
        }
        private List<SkillSlotUI> slotUIList = new List<SkillSlotUI>();

        protected void Awake()
        {
            skillSystem = FindObjectOfType<FiveElementSkillSystem>();
            CreateSkillBar();
        }

        protected void Start()
        {
            RefreshAllSlots();
        }

        protected void Update()
        {
            UpdateCooldownDisplay();
        }

        /// <summary>
        /// 创建技能栏UI
        /// </summary>
        private void CreateSkillBar()
        {
            // 创建Canvas
            mainCanvas = new GameObject("SkillBarCanvas");
            Canvas canvas = mainCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 400;

            CanvasScaler scaler = mainCanvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            // 创建技能栏容器
            barObj = new GameObject("SkillBar");
            barObj.transform.SetParent(mainCanvas.transform, false);

            RectTransform barRect = barObj.AddComponent<RectTransform>();
            barRect.anchorMin = new Vector2(0.5f, 0f);
            barRect.anchorMax = new Vector2(0.5f, 0f);
            barRect.pivot = new Vector2(0.5f, 0f);
            barRect.anchoredPosition = new Vector2(0f, barOffsetY);

            // 水平布局
            HorizontalLayoutGroup layout = barObj.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.spacing = slotSpacing;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;

            // 技能栏背景
            Image barBg = barObj.AddComponent<Image>();
            barBg.color = new Color(0.05f, 0.05f, 0.1f, 0.8f);

            // 创建技能槽位
            for (int i = 0; i < slotCount; i++)
            {
                CreateSkillSlot(i, barObj.transform);
            }
        }

        /// <summary>
        /// 创建单个技能槽位
        /// </summary>
        private void CreateSkillSlot(int index, Transform parent)
        {
            SkillSlotUI slot = new SkillSlotUI();

            // 槽位容器
            slot.slotObj = new GameObject($"SkillSlot_{index}");
            slot.slotObj.transform.SetParent(parent, false);

            RectTransform slotRect = slot.slotObj.AddComponent<RectTransform>();
            slotRect.sizeDelta = new Vector2(slotSize, slotSize);

            // 技能图标背景
            Image bgImage = slot.slotObj.AddComponent<Image>();
            bgImage.color = new Color(0.15f, 0.15f, 0.2f, 0.9f);

            // 激活状态边框
            GameObject borderObj = new GameObject("ActiveBorder");
            borderObj.transform.SetParent(slot.slotObj.transform, false);
            slot.activeBorder = borderObj.AddComponent<Image>();
            slot.activeBorder.color = Color.clear;
            RectTransform borderRect = borderObj.GetComponent<RectTransform>();
            borderRect.anchorMin = new Vector2(-0.05f, -0.05f);
            borderRect.anchorMax = new Vector2(1.05f, 1.05f);
            borderRect.sizeDelta = Vector2.zero;

            // 技能图标（使用五行颜色方块代替）
            GameObject iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(slot.slotObj.transform, false);
            slot.iconImage = iconObj.AddComponent<Image>();
            slot.iconImage.color = elementColors[index];
            slot.iconImage.raycastTarget = false;
            RectTransform iconRect = iconObj.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.1f, 0.15f);
            iconRect.anchorMax = new Vector2(0.9f, 0.85f);
            iconRect.sizeDelta = Vector2.zero;

            // 技能名称
            GameObject nameObj = new GameObject("SkillName");
            nameObj.transform.SetParent(slot.slotObj.transform, false);
            slot.skillNameText = nameObj.AddComponent<Text>();
            slot.skillNameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            slot.skillNameText.fontSize = 10;
            slot.skillNameText.alignment = TextAnchor.MiddleCenter;
            slot.skillNameText.color = Color.white;
            slot.skillNameText.raycastTarget = false;
            RectTransform nameRect = nameObj.GetComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0f, 0f);
            nameRect.anchorMax = new Vector2(1f, 0.2f);
            nameRect.sizeDelta = Vector2.zero;

            // 冷却遮罩（从下往上填充）
            GameObject cdMaskObj = new GameObject("CooldownMask");
            cdMaskObj.transform.SetParent(slot.slotObj.transform, false);
            slot.cooldownMask = cdMaskObj.AddComponent<Image>();
            slot.cooldownMask.color = new Color(0f, 0f, 0f, 0.6f);
            slot.cooldownMask.type = Image.Type.Filled;
            slot.cooldownMask.fillMethod = Image.FillMethod.Vertical;
            slot.cooldownMask.fillOrigin = 0;
            slot.cooldownMask.fillAmount = 0f;
            slot.cooldownMask.raycastTarget = false;
            RectTransform cdMaskRect = cdMaskObj.GetComponent<RectTransform>();
            cdMaskRect.anchorMin = Vector2.zero;
            cdMaskRect.anchorMax = Vector2.one;
            cdMaskRect.sizeDelta = Vector2.zero;

            // 冷却时间文字
            GameObject cdTextObj = new GameObject("CooldownText");
            cdTextObj.transform.SetParent(slot.slotObj.transform, false);
            slot.cooldownText = cdTextObj.AddComponent<Text>();
            slot.cooldownText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            slot.cooldownText.fontSize = 18;
            slot.cooldownText.alignment = TextAnchor.MiddleCenter;
            slot.cooldownText.color = Color.white;
            slot.cooldownText.raycastTarget = false;
            slot.cooldownText.text = "";
            RectTransform cdTextRect = cdTextObj.GetComponent<RectTransform>();
            cdTextRect.anchorMin = new Vector2(0f, 0.2f);
            cdTextRect.anchorMax = new Vector2(1f, 0.9f);
            cdTextRect.sizeDelta = Vector2.zero;

            // 未解锁遮罩
            GameObject lockObj = new GameObject("LockMask");
            lockObj.transform.SetParent(slot.slotObj.transform, false);
            slot.lockMask = lockObj.AddComponent<Image>();
            slot.lockMask.color = new Color(0f, 0f, 0f, 0.7f);
            slot.lockMask.raycastTarget = false;
            RectTransform lockRect = lockObj.GetComponent<RectTransform>();
            lockRect.anchorMin = Vector2.zero;
            lockRect.anchorMax = Vector2.one;
            lockRect.sizeDelta = Vector2.zero;

            // 未解锁文字
            GameObject lockTextObj = new GameObject("LockText");
            lockTextObj.transform.SetParent(lockObj.transform, false);
            Text lockText = lockTextObj.AddComponent<Text>();
            lockText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            lockText.fontSize = 14;
            lockText.alignment = TextAnchor.MiddleCenter;
            lockText.color = Color.gray;
            lockText.text = "未解锁";
            lockText.raycastTarget = false;
            RectTransform lockTextRect = lockTextObj.GetComponent<RectTransform>();
            lockTextRect.anchorMin = Vector2.zero;
            lockTextRect.anchorMax = Vector2.one;
            lockTextRect.sizeDelta = Vector2.zero;

            // 快捷键提示
            GameObject hotkeyObj = new GameObject("Hotkey");
            hotkeyObj.transform.SetParent(slot.slotObj.transform, false);
            slot.hotkeyText = hotkeyObj.AddComponent<Text>();
            slot.hotkeyText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            slot.hotkeyText.fontSize = 12;
            slot.hotkeyText.alignment = TextAnchor.MiddleCenter;
            slot.hotkeyText.color = new Color(1f, 1f, 1f, 0.7f);
            slot.hotkeyText.text = hotkeyLabels[index];
            slot.hotkeyText.raycastTarget = false;
            RectTransform hotkeyRect = hotkeyObj.GetComponent<RectTransform>();
            hotkeyRect.anchorMin = new Vector2(0f, 0.85f);
            hotkeyRect.anchorMax = new Vector2(1f, 1f);
            hotkeyRect.sizeDelta = Vector2.zero;

            slotUIList.Add(slot);
        }

        /// <summary>
        /// 更新冷却时间显示
        /// </summary>
        private void UpdateCooldownDisplay()
        {
            if (skillSystem == null)
            {
                skillSystem = FindObjectOfType<FiveElementSkillSystem>();
                if (skillSystem == null) return;
            }

            for (int i = 0; i < slotUIList.Count && i < skillSystem.skills.Count; i++)
            {
                FiveElementSkill skill = skillSystem.skills[i];
                SkillSlotUI slot = slotUIList[i];

                if (!skill.IsUnlocked)
                {
                    // 未解锁状态
                    if (slot.lockMask != null) slot.lockMask.gameObject.SetActive(true);
                    if (slot.cooldownMask != null) slot.cooldownMask.fillAmount = 0f;
                    if (slot.cooldownText != null) slot.cooldownText.text = "";
                    if (slot.activeBorder != null) slot.activeBorder.color = Color.clear;
                    continue;
                }

                // 已解锁 - 隐藏锁定遮罩
                if (slot.lockMask != null) slot.lockMask.gameObject.SetActive(false);

                // 冷却显示
                if (skill.currentCooldown > 0f)
                {
                    float cdRatio = skill.currentCooldown / skill.GetActualCooldown();
                    if (slot.cooldownMask != null) slot.cooldownMask.fillAmount = cdRatio;
                    if (slot.cooldownText != null) slot.cooldownText.text = Mathf.CeilToInt(skill.currentCooldown).ToString();
                }
                else
                {
                    if (slot.cooldownMask != null) slot.cooldownMask.fillAmount = 0f;
                    if (slot.cooldownText != null) slot.cooldownText.text = "";
                }

                // 激活状态边框
                if (slot.activeBorder != null)
                {
                    if (skill.isActive)
                    {
                        slot.activeBorder.color = elementColors[i];
                    }
                    else
                    {
                        slot.activeBorder.color = Color.clear;
                    }
                }
            }
        }

        /// <summary>
        /// 刷新所有技能槽位
        /// </summary>
        public void RefreshAllSlots()
        {
            if (skillSystem == null)
            {
                skillSystem = FindObjectOfType<FiveElementSkillSystem>();
                if (skillSystem == null) return;
            }

            for (int i = 0; i < slotUIList.Count; i++)
            {
                if (i < skillSystem.skills.Count)
                {
                    FiveElementSkill skill = skillSystem.skills[i];
                    SkillSlotUI slot = slotUIList[i];

                    // 更新技能名称
                    if (slot.skillNameText != null)
                    {
                        slot.skillNameText.text = skill.skillName;
                    }

                    // 更新图标颜色
                    if (slot.iconImage != null)
                    {
                        slot.iconImage.color = FiveElementSkillSystem.GetElementColor(skill.element);
                    }

                    // 更新解锁状态
                    if (slot.lockMask != null)
                    {
                        slot.lockMask.gameObject.SetActive(!skill.IsUnlocked);
                    }
                }
            }
        }

        /// <summary>
        /// 设置技能栏可见性
        /// </summary>
        public void SetVisible(bool visible)
        {
            if (mainCanvas != null)
            {
                mainCanvas.SetActive(visible);
            }
        }
    }
}
