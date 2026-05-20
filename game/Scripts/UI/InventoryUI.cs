using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using DaotuGame.Items;
using DaotuGame.Player;

namespace DaotuGame.UI
{
    /// <summary>
    /// 背包格子UI - 单个物品槽位的显示组件
    /// </summary>
    public class InventorySlotUI : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
    {
        [Header("UI References")]
        public Image iconImage;       // 物品图标
        public Image borderImage;     // 品质边框
        public Text nameText;         // 物品名称
        public Text countText;        // 物品数量

        [Header("Events")]
        public UnityEvent<InventorySlotUI> OnSlotClicked;    // 点击事件
        public UnityEvent<InventorySlotUI> OnSlotRightClicked; // 右键事件
        public UnityEvent<InventorySlotUI, InventorySlotUI> OnSlotSwapped; // 拖拽交换事件

        // 数据
        public int slotIndex { get; private set; }  // 对应的背包槽位索引
        public InventorySlot slotData { get; private set; }  // 槽位数据引用

        // 拖拽状态
        private Image dragIcon;       // 拖拽时的跟随图标
        private Canvas dragCanvas;    // 拖拽画布
        private bool isDragging = false;

        /// <summary>
        /// 初始化槽位
        /// </summary>
        /// <param name="index">背包槽位索引</param>
        public void Initialize(int index)
        {
            slotIndex = index;
        }

        /// <summary>
        /// 更新槽位显示
        /// </summary>
        /// <param name="data">槽位数据</param>
        public void UpdateDisplay(InventorySlot data)
        {
            slotData = data;

            if (data == null || data.IsEmpty)
            {
                // 空槽位
                if (iconImage != null)
                {
                    iconImage.enabled = false;
                    iconImage.sprite = null;
                }
                if (borderImage != null) borderImage.color = Color.gray;
                if (nameText != null) nameText.text = "";
                if (countText != null) countText.text = "";
            }
            else
            {
                // 有物品
                if (iconImage != null && data.itemData.icon != null)
                {
                    iconImage.enabled = true;
                    iconImage.sprite = data.itemData.icon;
                }
                if (borderImage != null) borderImage.color = data.itemData.GetRarityColor();
                if (nameText != null)
                {
                    nameText.text = data.itemData.itemName;
                    nameText.color = data.itemData.GetRarityColor();
                }
                if (countText != null)
                {
                    countText.text = data.count > 1 ? data.count.ToString() : "";
                }
            }
        }

        /// <summary>
        /// 获取当前槽位中的物品数据
        /// </summary>
        public ItemData GetItemData()
        {
            return slotData != null ? slotData.itemData : null;
        }

        #region 点击事件

        public void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (eventData.button == UnityEngine.EventSystems.PointerEventData.InputButton.Left)
            {
                OnSlotClicked?.Invoke(this);
            }
            else if (eventData.button == UnityEngine.EventSystems.PointerEventData.InputButton.Right)
            {
                OnSlotRightClicked?.Invoke(this);
            }
        }

        #endregion

        #region 拖拽事件

        public void OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (slotData == null || slotData.IsEmpty) return;

            isDragging = true;
            CreateDragIcon();

            if (iconImage != null) iconImage.color = new Color(1, 1, 1, 0.5f);
        }

        public void OnDrag(UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!isDragging || dragIcon == null) return;

            Vector3 worldPos;
            UnityEngine.EventSystems.PointerEventData pointerData = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
            pointerData.position = eventData.position;
            List<UnityEngine.EventSystems.RaycastResult> results = new List<UnityEngine.EventSystems.RaycastResult>();
            UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointerData, results);

            if (results.Count > 0)
            {
                RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    dragCanvas.transform as RectTransform,
                    eventData.position,
                    null,
                    out worldPos);
                dragIcon.transform.position = worldPos;
            }
        }

        public void OnEndDrag(UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!isDragging) return;

            isDragging = false;

            if (iconImage != null) iconImage.color = Color.white;

            if (dragIcon != null)
            {
                Destroy(dragIcon.gameObject);
                dragIcon = null;
            }
        }

        public void OnDrop(UnityEngine.EventSystems.PointerEventData eventData)
        {
            // 拖拽到其他槽位上时触发交换
            InventorySlotUI draggedSlot = eventData.pointerDrag?.GetComponent<InventorySlotUI>();
            if (draggedSlot != null && draggedSlot != this)
            {
                OnSlotSwapped?.Invoke(draggedSlot, this);
            }
        }

        /// <summary>
        /// 创建拖拽跟随图标
        /// </summary>
        private void CreateDragIcon()
        {
            if (dragCanvas == null)
            {
                GameObject canvasObj = new GameObject("DragCanvas");
                dragCanvas = canvasObj.AddComponent<Canvas>();
                dragCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                dragCanvas.sortingOrder = 1000;
                CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
            }

            GameObject iconObj = new GameObject("DragIcon");
            iconObj.transform.SetParent(dragCanvas.transform);
            dragIcon = iconObj.AddComponent<Image>();
            dragIcon.sprite = slotData.itemData.icon;
            dragIcon.SetNativeSize();
            dragIcon.rectTransform.sizeDelta *= 0.8f;
        }

        #endregion
    }

    /// <summary>
    /// 物品详情面板 - 显示选中物品的详细信息
    /// </summary>
    public class ItemDetailPanel : MonoBehaviour
    {
        [Header("UI References")]
        public Text itemNameText;       // 物品名称
        public Text itemTypeText;       // 物品类型
        public Text descriptionText;    // 物品描述
        public Text statsText;          // 属性加成
        public Text rarityText;         // 品质文本
        public Button equipButton;      // 穿戴/卸下按钮
        public Button closeButton;      // 关闭按钮

        private ItemData currentItem;   // 当前显示的物品

        /// <summary>
        /// 显示物品详情
        /// </summary>
        /// <param name="item">要显示的物品数据</param>
        /// <param name="isEquipped">是否已装备</param>
        public void ShowItem(ItemData item, bool isEquipped = false)
        {
            currentItem = item;
            gameObject.SetActive(true);

            if (item == null) return;

            // 名称和品质颜色
            if (itemNameText != null)
            {
                itemNameText.text = item.itemName;
                itemNameText.color = item.GetRarityColor();
            }

            // 物品类型
            if (itemTypeText != null)
            {
                string typeStr = item.itemType switch
                {
                    ItemType.Consumable => "消耗品",
                    ItemType.Equipment => "装备",
                    ItemType.Material => "材料",
                    _ => "未知"
                };
                itemTypeText.text = typeStr;
            }

            // 描述
            if (descriptionText != null)
            {
                descriptionText.text = item.description;
            }

            // 品质
            if (rarityText != null)
            {
                string rarityStr = item.rarity switch
                {
                    Rarity.Common => "普通",
                    Rarity.Uncommon => "优秀",
                    Rarity.Rare => "稀有",
                    Rarity.Epic => "史诗",
                    Rarity.Legendary => "传说",
                    _ => "未知"
                };
                rarityText.text = rarityStr;
                rarityText.color = item.GetRarityColor();
            }

            // 装备属性
            if (statsText != null)
            {
                if (item is Equipment equip)
                {
                    statsText.text = equip.GetTotalStats();
                    statsText.gameObject.SetActive(true);
                }
                else
                {
                    statsText.text = "";
                    statsText.gameObject.SetActive(false);
                }
            }

            // 穿戴按钮
            if (equipButton != null)
            {
                equipButton.gameObject.SetActive(item.itemType == ItemType.Equipment);
                if (equipButton.gameObject.activeSelf)
                {
                    Text btnText = equipButton.GetComponentInChildren<Text>();
                    if (btnText != null)
                    {
                        btnText.text = isEquipped ? "卸下" : "穿戴";
                    }
                }
            }
        }

        /// <summary>
        /// 隐藏详情面板
        /// </summary>
        public void Hide()
        {
            gameObject.SetActive(false);
            currentItem = null;
        }

        /// <summary>
        /// 获取当前显示的物品
        /// </summary>
        public ItemData GetCurrentItem()
        {
            return currentItem;
        }
    }

    /// <summary>
    /// 背包UI界面 - 管理背包界面的显示和交互
    /// 挂在背包面板GameObject上
    /// </summary>
    public class InventoryUI : MonoBehaviour
    {
        [Header("UI Settings")]
        public int rows = 5;            // 行数
        public int columns = 6;         // 列数
        public float slotSize = 70f;    // 格子大小
        public float spacing = 5f;      // 格子间距

        [Header("UI References")]
        public Transform slotsContainer;    // 格子容器
        public GameObject slotPrefab;       // 格子预制体
        public ItemDetailPanel detailPanel; // 物品详情面板
        public Button toggleButton;         // 切换按钮（可选）

        [Header("Equipment Slots")]
        public InventorySlotUI weaponSlotUI;    // 武器槽位UI
        public InventorySlotUI armorSlotUI;     // 防具槽位UI
        public InventorySlotUI accessorySlotUI; // 饰品槽位UI

        // 内部数据
        private List<InventorySlotUI> slotUIList = new List<InventorySlotUI>();
        private PlayerInventory inventory;
        private PlayerStats playerStats;
        private bool isOpen = false;

        /// <summary>
        /// 背包界面是否打开
        /// </summary>
        public bool IsOpen => isOpen;

        protected void Awake()
        {
            // 查找背包和玩家属性引用
            inventory = FindObjectOfType<PlayerInventory>();
            playerStats = FindObjectOfType<PlayerStats>();

            // 初始化UI
            InitializeSlots();
            InitializeEquipmentSlots();
            InitializeEvents();
        }

        protected void Start()
        {
            // 初始关闭
            if (detailPanel != null) detailPanel.Hide();
        }

        protected void Update()
        {
            // 按 B 键切换背包
            if (Input.GetKeyDown(KeyCode.B))
            {
                Toggle();
            }
        }

        /// <summary>
        /// 初始化背包格子
        /// </summary>
        private void InitializeSlots()
        {
            // 如果没有指定容器，自动创建
            if (slotsContainer == null)
            {
                slotsContainer = CreateSlotsContainer();
            }

            // 如果没有预制体，自动创建
            if (slotPrefab == null)
            {
                slotPrefab = CreateSlotPrefab();
            }

            // 生成格子
            slotUIList.Clear();
            for (int i = 0; i < rows * columns; i++)
            {
                GameObject slotObj = Instantiate(slotPrefab, slotsContainer);
                slotObj.name = $"Slot_{i}";
                InventorySlotUI slotUI = slotObj.GetComponent<InventorySlotUI>();
                if (slotUI == null)
                {
                    slotUI = slotObj.AddComponent<InventorySlotUI>();
                }
                slotUI.Initialize(i);
                slotUIList.Add(slotUI);
            }

            // 设置网格布局
            GridLayoutGroup grid = slotsContainer.GetComponent<GridLayoutGroup>();
            if (grid == null) grid = slotsContainer.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(slotSize, slotSize);
            grid.spacing = new Vector2(spacing, spacing);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = columns;
            grid.childAlignment = TextAnchor.UpperLeft;

            // 设置Content Size Fitter
            ContentSizeFitter fitter = slotsContainer.GetComponent<ContentSizeFitter>();
            if (fitter == null) fitter = slotsContainer.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        /// <summary>
        /// 初始化装备槽位UI
        /// </summary>
        private void InitializeEquipmentSlots()
        {
            if (weaponSlotUI != null) weaponSlotUI.Initialize(-1);
            if (armorSlotUI != null) armorSlotUI.Initialize(-2);
            if (accessorySlotUI != null) accessorySlotUI.Initialize(-3);
        }

        /// <summary>
        /// 初始化事件监听
        /// </summary>
        private void InitializeEvents()
        {
            // 监听背包变化
            if (inventory != null)
            {
                inventory.OnInventoryChanged.AddListener(RefreshInventory);
            }

            // 监听格子点击事件
            foreach (var slotUI in slotUIList)
            {
                slotUI.OnSlotClicked.AddListener(OnSlotClicked);
                slotUI.OnSlotRightClicked.AddListener(OnSlotRightClicked);
                slotUI.OnSlotSwapped.AddListener(OnSlotSwapped);
            }

            // 监听装备槽位点击
            if (weaponSlotUI != null) weaponSlotUI.OnSlotRightClicked.AddListener(OnSlotClicked);
            if (armorSlotUI != null) armorSlotUI.OnSlotRightClicked.AddListener(OnSlotClicked);
            if (accessorySlotUI != null) accessorySlotUI.OnSlotRightClicked.AddListener(OnSlotClicked);

            // 切换按钮
            if (toggleButton != null)
            {
                toggleButton.onClick.AddListener(Toggle);
            }

            // 详情面板穿戴按钮
            if (detailPanel != null && detailPanel.equipButton != null)
            {
                detailPanel.equipButton.onClick.AddListener(OnEquipButtonClicked);
            }

            // 详情面板关闭按钮
            if (detailPanel != null && detailPanel.closeButton != null)
            {
                detailPanel.closeButton.onClick.AddListener(() => detailPanel.Hide());
            }
        }

        /// <summary>
        /// 打开/关闭背包
        /// </summary>
        public void Toggle()
        {
            if (isOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        }

        /// <summary>
        /// 打开背包
        /// </summary>
        public void Open()
        {
            isOpen = true;
            gameObject.SetActive(true);
            RefreshInventory();
            RefreshEquipmentSlots();
        }

        /// <summary>
        /// 关闭背包
        /// </summary>
        public void Close()
        {
            isOpen = false;
            gameObject.SetActive(false);
            if (detailPanel != null) detailPanel.Hide();
        }

        /// <summary>
        /// 刷新背包显示
        /// </summary>
        public void RefreshInventory()
        {
            if (inventory == null) return;

            for (int i = 0; i < slotUIList.Count; i++)
            {
                if (i < inventory.slots.Count)
                {
                    slotUIList[i].UpdateDisplay(inventory.slots[i]);
                }
                else
                {
                    slotUIList[i].UpdateDisplay(null);
                }
            }
        }

        /// <summary>
        /// 刷新装备槽位显示
        /// </summary>
        public void RefreshEquipmentSlots()
        {
            if (inventory == null) return;

            var equippedItems = inventory.GetEquippedItems();
            foreach (var equipped in equippedItems)
            {
                InventorySlotUI slotUI = GetEquipmentSlotUI(equipped.Value.equipmentSlot);
                if (slotUI != null)
                {
                    slotUI.UpdateDisplay(new InventorySlot
                    {
                        itemData = equipped.Value,
                        count = 1
                    });
                }
            }
        }

        /// <summary>
        /// 格子点击事件处理 - 显示物品详情
        /// </summary>
        private void OnSlotClicked(InventorySlotUI clickedSlot)
        {
            if (detailPanel == null) return;

            ItemData item = clickedSlot.GetItemData();
            if (item == null)
            {
                detailPanel.Hide();
                return;
            }

            bool isEquipped = false;
            if (inventory != null && item is Equipment equip)
            {
                isEquipped = inventory.IsEquipped(equip);
            }

            detailPanel.ShowItem(item, isEquipped);
        }

        /// <summary>
        /// 格子右键点击事件处理 - 快捷穿戴/使用
        /// </summary>
        private void OnSlotRightClicked(InventorySlotUI clickedSlot)
        {
            if (inventory == null) return;

            ItemData item = clickedSlot.GetItemData();
            if (item == null) return;

            if (item.itemType == ItemType.Equipment)
            {
                Equipment equip = item as Equipment;
                if (inventory.IsEquipped(equip))
                {
                    inventory.UnequipItem(equip.equipmentSlot);
                }
                else
                {
                    inventory.EquipItem(clickedSlot.slotIndex);
                }
                RefreshInventory();
                RefreshEquipmentSlots();
            }
        }

        /// <summary>
        /// 格子拖拽交换事件处理
        /// </summary>
        private void OnSlotSwapped(InventorySlotUI fromSlot, InventorySlotUI toSlot)
        {
            if (inventory == null) return;

            // 只处理背包格子之间的交换
            if (fromSlot.slotIndex < 0 || toSlot.slotIndex < 0) return;
            if (fromSlot.slotIndex >= inventory.slots.Count || toSlot.slotIndex >= inventory.slots.Count) return;

            // 交换两个槽位的数据
            var tempSlot = inventory.slots[fromSlot.slotIndex];
            inventory.slots[fromSlot.slotIndex] = inventory.slots[toSlot.slotIndex];
            inventory.slots[toSlot.slotIndex] = tempSlot;

            inventory.OnInventoryChanged?.Invoke();
        }

        /// <summary>
        /// 穿戴按钮点击事件
        /// </summary>
        private void OnEquipButtonClicked()
        {
            if (detailPanel == null || inventory == null) return;

            ItemData item = detailPanel.GetCurrentItem();
            if (item == null || !(item is Equipment equip)) return;

            if (inventory.IsEquipped(equip))
            {
                inventory.UnequipItem(equip.equipmentSlot);
            }
            else
            {
                // 查找物品在背包中的位置
                int slotIndex = FindItemSlotIndex(equip);
                if (slotIndex >= 0)
                {
                    inventory.EquipItem(slotIndex);
                }
            }

            RefreshInventory();
            RefreshEquipmentSlots();
            detailPanel.Hide();
        }

        /// <summary>
        /// 查找物品在背包中的槽位索引
        /// </summary>
        private int FindItemSlotIndex(ItemData item)
        {
            if (inventory == null || item == null) return -1;

            for (int i = 0; i < inventory.slots.Count; i++)
            {
                if (!inventory.slots[i].IsEmpty && inventory.slots[i].itemData.itemId == item.itemId)
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// 根据装备槽位获取对应的UI组件
        /// </summary>
        private InventorySlotUI GetEquipmentSlotUI(EquipmentSlot slot)
        {
            return slot switch
            {
                EquipmentSlot.Weapon => weaponSlotUI,
                EquipmentSlot.Armor => armorSlotUI,
                EquipmentSlot.Accessory => accessorySlotUI,
                _ => null
            };
        }

        /// <summary>
        /// 自动创建格子容器
        /// </summary>
        private Transform CreateSlotsContainer()
        {
            GameObject containerObj = new GameObject("SlotsContainer");
            containerObj.transform.SetParent(transform);

            RectTransform rect = containerObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;

            return containerObj.transform;
        }

        /// <summary>
        /// 自动创建格子预制体
        /// </summary>
        private GameObject CreateSlotPrefab()
        {
            GameObject slotObj = new GameObject("InventorySlot");
            slotObj.SetActive(false);

            RectTransform rect = slotObj.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(slotSize, slotSize);

            // 背景边框
            GameObject borderObj = new GameObject("Border");
            borderObj.transform.SetParent(slotObj.transform);
            Image border = borderObj.AddComponent<Image>();
            border.color = Color.gray;
            border.raycastTarget = true;
            RectTransform borderRect = borderObj.GetComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.sizeDelta = Vector2.zero;

            // 物品图标
            GameObject iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(slotObj.transform);
            Image icon = iconObj.AddComponent<Image>();
            icon.raycastTarget = false;
            RectTransform iconRect = iconObj.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.1f, 0.1f);
            iconRect.anchorMax = new Vector2(0.9f, 0.9f);
            iconRect.sizeDelta = Vector2.zero;

            // 物品名称
            GameObject nameObj = new GameObject("ItemName");
            nameObj.transform.SetParent(slotObj.transform);
            Text name = nameObj.AddComponent<Text>();
            name.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            name.fontSize = 10;
            name.alignment = TextAnchor.MiddleCenter;
            name.raycastTarget = false;
            name.color = Color.white;
            RectTransform nameRect = nameObj.GetComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0, 0);
            nameRect.anchorMax = new Vector2(1, 0.2f);
            nameRect.sizeDelta = Vector2.zero;

            // 数量文本
            GameObject countObj = new GameObject("Count");
            countObj.transform.SetParent(slotObj.transform);
            Text count = countObj.AddComponent<Text>();
            count.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            count.fontSize = 12;
            count.alignment = TextAnchor.LowerRight;
            count.raycastTarget = false;
            count.color = Color.yellow;
            RectTransform countRect = countObj.GetComponent<RectTransform>();
            countRect.anchorMin = Vector2.zero;
            countRect.anchorMax = Vector2.one;
            countRect.sizeDelta = Vector2.zero;

            // 添加 InventorySlotUI 组件并赋值引用
            InventorySlotUI slotUI = slotObj.AddComponent<InventorySlotUI>();
            slotUI.borderImage = border;
            slotUI.iconImage = icon;
            slotUI.nameText = name;
            slotUI.countText = count;

            // 添加拖拽所需的 EventSystem 支持
            // 注意：需要场景中存在 EventSystem

            return slotObj;
        }

        protected void OnDestroy()
        {
            // 清理事件监听
            if (inventory != null)
            {
                inventory.OnInventoryChanged.RemoveListener(RefreshInventory);
            }
        }
    }
}
