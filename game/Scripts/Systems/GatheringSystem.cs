using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Player;
using DaotuGame.Items;

namespace DaotuGame.Systems
{
    /// <summary>
    /// 采集类型枚举
    /// </summary>
    public enum GatheringType
    {
        Herb,  // 灵草
        Ore    // 矿石
    }

    /// <summary>
    /// 采集点物体 - 放在地图上，玩家靠近按F采集
    /// 采集完成后获得物品添加到PlayerInventory，采集点进入冷却刷新
    /// </summary>
    public class GatheringNode : MonoBehaviour
    {
        [Header("采集设置")]
        public GatheringType gatheringType = GatheringType.Herb;
        public string itemName = "灵草";
        public float gatherTime = 2f;
        public float respawnTime = 30f;

        [Header("状态")]
        public bool isDepleted = false;

        [Header("交互")]
        public float interactRange = 2f;

        // 采集物品对应的ItemData
        [HideInInspector]
        public ItemData itemData;

        // 内部状态
        private SpriteRenderer _spriteRenderer;
        private GameObject _nameLabel;
        private Text _nameText;
        private GameObject _interactHint;
        private Text _hintText;
        private Transform _playerTransform;
        private bool _isPlayerInRange = false;

        // 采集进度
        private bool _isGathering = false;
        private float _gatherProgress = 0f;

        // 进度条UI
        private Canvas _canvas;
        private GameObject _progressBarBg;
        private Image _progressBarFill;
        private Text _progressText;

        // 采集特效（Sprite闪烁）
        private float _flashTimer = 0f;
        private bool _isFlashing = false;
        private Color _originalColor;

        // 刷新计时器
        private float _respawnTimer = 0f;

        // 采集点颜色
        private static readonly Color HerbColor = new Color(0.2f, 0.75f, 0.2f);   // 灵草绿色
        private static readonly Color OreColor = new Color(0.55f, 0.55f, 0.6f);   // 矿石灰色
        private static readonly Color DepletedColor = new Color(0.3f, 0.3f, 0.3f); // 耗尽灰色

        protected void Awake()
        {
            InitializeNode();
        }

        protected void Start()
        {
            FindPlayer();
            CreateProgressBar();
        }

        protected void Update()
        {
            // 刷新计时
            if (isDepleted)
            {
                _respawnTimer += Time.deltaTime;
                if (_respawnTimer >= respawnTime)
                {
                    Respawn();
                }
                return;
            }

            CheckPlayerDistance();
            UpdateInteractHint();
            UpdateGathering();
            UpdateFlashEffect();
        }

        /// <summary>
        /// 初始化采集点外观
        /// </summary>
        private void InitializeNode()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (_spriteRenderer == null)
            {
                _spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }

            // 根据采集类型设置颜色
            _originalColor = gatheringType == GatheringType.Herb ? HerbColor : OreColor;
            _spriteRenderer.color = _originalColor;
            _spriteRenderer.sortingOrder = 1;

            // 创建名字标签
            CreateNameLabel();

            // 创建交互提示
            CreateInteractHint();

            // 创建对应的ItemData
            CreateItemData();

            // 设置刷新时间
            respawnTime = gatheringType == GatheringType.Herb ? 30f : 45f;
        }

        /// <summary>
        /// 创建采集物品的ItemData
        /// </summary>
        private void CreateItemData()
        {
            itemData = ScriptableObject.CreateInstance<ItemData>();

            switch (gatheringType)
            {
                case GatheringType.Herb:
                    itemData.name = "Herb";
                    itemData.itemId = "herb";
                    itemData.itemName = "灵草";
                    itemData.description = "蕴含灵气的草药，可用于制作药水";
                    itemData.itemType = ItemType.Material;
                    itemData.rarity = Rarity.Common;
                    itemData.stackable = true;
                    itemData.maxStack = 99;
                    break;

                case GatheringType.Ore:
                    itemData.name = "IronOre";
                    itemData.itemId = "iron_ore";
                    itemData.itemName = "铁矿石";
                    itemData.description = "含有灵力的铁矿石，可用于锻造装备";
                    itemData.itemType = ItemType.Material;
                    itemData.rarity = Rarity.Common;
                    itemData.stackable = true;
                    itemData.maxStack = 99;
                    break;
            }
        }

        /// <summary>
        /// 创建头顶名字标签
        /// </summary>
        private void CreateNameLabel()
        {
            _nameLabel = new GameObject("NameLabel");
            _nameLabel.transform.SetParent(transform);
            _nameLabel.transform.localPosition = new Vector3(0f, 1.0f, 0f);

            _nameText = _nameLabel.AddComponent<Text>();
            _nameText.text = itemName;
            _nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _nameText.fontSize = 12;
            _nameText.alignment = TextAnchor.MiddleCenter;
            _nameText.color = gatheringType == GatheringType.Herb
                ? new Color(0.5f, 1.0f, 0.5f)
                : new Color(0.8f, 0.8f, 0.85f);

            Outline outline = _nameLabel.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(1, -1);

            RectTransform rectTransform = _nameText.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(120f, 20f);
            rectTransform.pivot = new Vector2(0.5f, 0f);
        }

        /// <summary>
        /// 创建交互提示
        /// </summary>
        private void CreateInteractHint()
        {
            _interactHint = new GameObject("InteractHint");
            _interactHint.transform.SetParent(transform);
            _interactHint.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            _interactHint.SetActive(false);

            _hintText = _interactHint.AddComponent<Text>();
            _hintText.text = "[F] 采集";
            _hintText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _hintText.fontSize = 11;
            _hintText.alignment = TextAnchor.MiddleCenter;
            _hintText.color = new Color(1f, 1f, 0.8f, 0.9f);

            Outline outline = _interactHint.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(1, -1);

            RectTransform rectTransform = _hintText.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(100f, 20f);
            rectTransform.pivot = new Vector2(0.5f, 0f);
        }

        /// <summary>
        /// 创建采集进度条UI
        /// </summary>
        private void CreateProgressBar()
        {
            _canvas = FindObjectOfType<Canvas>();
            if (_canvas == null)
            {
                GameObject canvasObj = new GameObject("UI Canvas");
                _canvas = canvasObj.AddComponent<Canvas>();
                _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<CanvasScaler>();
                canvasObj.AddComponent<GraphicRaycaster>();
            }

            // 进度条背景
            _progressBarBg = new GameObject("GatherProgressBg");
            _progressBarBg.transform.SetParent(_canvas.transform, false);
            RectTransform bgRect = _progressBarBg.AddComponent<RectTransform>();
            bgRect.sizeDelta = new Vector2(120f, 16f);
            bgRect.anchorMin = new Vector2(0.5f, 0.5f);
            bgRect.anchorMax = new Vector2(0.5f, 0.5f);
            bgRect.pivot = new Vector2(0.5f, 0.5f);
            Image bgImg = _progressBarBg.AddComponent<Image>();
            bgImg.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);

            // 进度条填充
            GameObject fillObj = new GameObject("GatherProgressFill");
            fillObj.transform.SetParent(_progressBarBg.transform, false);
            RectTransform fillRect = fillObj.AddComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(1f, 1f);
            fillRect.sizeDelta = new Vector2(-4f, -4f);
            fillRect.pivot = new Vector2(0f, 0.5f);
            fillRect.anchoredPosition = new Vector2(-2f, 0f);
            _progressBarFill = fillObj.AddComponent<Image>();
            _progressBarFill.color = gatheringType == GatheringType.Herb
                ? new Color(0.2f, 0.8f, 0.2f)
                : new Color(0.6f, 0.6f, 0.7f);

            // 进度文字
            GameObject textObj = new GameObject("GatherProgressText");
            textObj.transform.SetParent(_progressBarBg.transform, false);
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            _progressText = textObj.AddComponent<Text>();
            _progressText.text = "";
            _progressText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _progressText.fontSize = 11;
            _progressText.color = Color.white;
            _progressText.alignment = TextAnchor.MiddleCenter;

            // 初始隐藏
            _progressBarBg.SetActive(false);
        }

        /// <summary>
        /// 查找玩家
        /// </summary>
        private void FindPlayer()
        {
            var gameManager = DaotuGame.Core.GameManager.Instance;
            if (gameManager != null && gameManager.Player != null)
            {
                _playerTransform = gameManager.Player.transform;
            }
            else
            {
                var playerController = FindObjectOfType<PlayerController>();
                if (playerController != null)
                {
                    _playerTransform = playerController.transform;
                }
            }
        }

        /// <summary>
        /// 检测玩家是否在交互范围内
        /// </summary>
        private void CheckPlayerDistance()
        {
            if (_playerTransform == null)
            {
                FindPlayer();
                return;
            }

            float distance = Vector2.Distance(
                new Vector2(transform.position.x, transform.position.y),
                new Vector2(_playerTransform.position.x, _playerTransform.position.y)
            );

            _isPlayerInRange = distance <= interactRange;

            // 如果玩家离开范围，中断采集
            if (!_isPlayerInRange && _isGathering)
            {
                CancelGathering();
            }
        }

        /// <summary>
        /// 更新交互提示显示
        /// </summary>
        private void UpdateInteractHint()
        {
            if (_interactHint != null)
            {
                _interactHint.SetActive(_isPlayerInRange && !_isGathering);
            }

            // 检测F键采集
            if (_isPlayerInRange && !_isGathering && Input.GetKeyDown(KeyCode.F))
            {
                StartGathering();
            }
        }

        /// <summary>
        /// 开始采集
        /// </summary>
        private void StartGathering()
        {
            _isGathering = true;
            _gatherProgress = 0f;
            _isFlashing = true;
            _flashTimer = 0f;

            // 显示进度条
            if (_progressBarBg != null)
            {
                _progressBarBg.SetActive(true);
            }

            // 更新提示文字
            if (_hintText != null)
            {
                _hintText.text = "采集中...";
            }

            Debug.Log($"开始采集 {itemName}");
        }

        /// <summary>
        /// 更新采集进度
        /// </summary>
        private void UpdateGathering()
        {
            if (!_isGathering) return;

            _gatherProgress += Time.deltaTime;

            // 更新进度条
            float progressPercent = Mathf.Clamp01(_gatherProgress / gatherTime);
            if (_progressBarFill != null)
            {
                RectTransform fillRect = _progressBarFill.GetComponent<RectTransform>();
                fillRect.sizeDelta = new Vector2(
                    (120f - 4f) * progressPercent,
                    fillRect.sizeDelta.y
                );
            }

            if (_progressText != null)
            {
                _progressText.text = $"{Mathf.RoundToInt(progressPercent * 100)}%";
            }

            // 采集完成
            if (_gatherProgress >= gatherTime)
            {
                CompleteGathering();
            }
        }

        /// <summary>
        /// 完成采集
        /// </summary>
        private void CompleteGathering()
        {
            _isGathering = false;
            _isFlashing = false;

            // 隐藏进度条
            if (_progressBarBg != null)
            {
                _progressBarBg.SetActive(false);
            }

            // 添加物品到玩家背包
            var playerInventory = _playerTransform?.GetComponent<PlayerInventory>();
            if (playerInventory != null && itemData != null)
            {
                bool added = playerInventory.AddItem(itemData);
                if (added)
                {
                    Debug.Log($"采集成功！获得 {itemName} x1");

                    // 通知任务管理器更新采集进度
                    var questManager = DaotuGame.Quest.QuestManager.Instance;
                    if (questManager != null && questManager.currentQuest != null)
                    {
                        questManager.UpdateProgress(1);
                    }
                }
                else
                {
                    Debug.LogWarning($"背包已满，无法获得 {itemName}！");
                }
            }

            // 标记为已耗尽
            isDepleted = true;
            _respawnTimer = 0f;

            // 更新外观
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = DepletedColor;
            }

            if (_nameText != null)
            {
                _nameText.color = DepletedColor;
            }

            // 隐藏交互提示
            if (_interactHint != null)
            {
                _interactHint.SetActive(false);
            }

            // 缩小表示耗尽
            transform.localScale = new Vector3(0.5f, 0.5f, 1f);
        }

        /// <summary>
        /// 取消采集
        /// </summary>
        private void CancelGathering()
        {
            _isGathering = false;
            _isFlashing = false;
            _gatherProgress = 0f;

            // 隐藏进度条
            if (_progressBarBg != null)
            {
                _progressBarBg.SetActive(false);
            }

            // 恢复颜色
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = _originalColor;
            }

            // 恢复提示文字
            if (_hintText != null)
            {
                _hintText.text = "[F] 采集";
            }

            Debug.Log("采集已取消");
        }

        /// <summary>
        /// 刷新采集点
        /// </summary>
        private void Respawn()
        {
            isDepleted = false;
            _respawnTimer = 0f;

            // 恢复外观
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = _originalColor;
            }

            if (_nameText != null)
            {
                _nameText.color = gatheringType == GatheringType.Herb
                    ? new Color(0.5f, 1.0f, 0.5f)
                    : new Color(0.8f, 0.8f, 0.85f);
            }

            // 恢复大小
            transform.localScale = new Vector3(1f, 1f, 1f);

            Debug.Log($"{itemName} 已刷新");
        }

        /// <summary>
        /// 更新闪烁特效
        /// </summary>
        private void UpdateFlashEffect()
        {
            if (!_isFlashing || _spriteRenderer == null) return;

            _flashTimer += Time.deltaTime * 6f;
            float flash = Mathf.Abs(Mathf.Sin(_flashTimer));

            Color flashColor = gatheringType == GatheringType.Herb
                ? new Color(0.4f, 1.0f, 0.4f)
                : new Color(0.8f, 0.8f, 0.9f);

            _spriteRenderer.color = Color.Lerp(_originalColor, flashColor, flash * 0.6f);
        }

        /// <summary>
        /// 设置采集点数据（外部调用）
        /// </summary>
        public void Setup(GatheringType type, string name, Vector3 position)
        {
            gatheringType = type;
            itemName = name;
            transform.position = position;
        }
    }
}
