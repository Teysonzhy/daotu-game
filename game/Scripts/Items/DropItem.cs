using UnityEngine;
using DaotuGame.Player;

namespace DaotuGame.Items
{
    /// <summary>
    /// 掉落物实体 - 场景中可拾取的物品
    /// 挂在掉落物预制体上，玩家进入拾取范围后自动拾取
    /// 包含浮动动画和发光效果
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class DropItem : MonoBehaviour
    {
        [Header("物品信息")]
        public ItemData itemData;  // 物品数据引用
        public int amount = 1;     // 物品数量

        [Header("拾取设置")]
        public float pickupRange = 1.5f; // 拾取范围

        [Header("浮动动画设置")]
        public float floatAmplitude = 0.15f;  // 浮动幅度
        public float floatFrequency = 2.0f;   // 浮动频率
        public float rotateSpeed = 90f;       // 旋转速度（度/秒）

        [Header("发光效果")]
        public bool enableGlow = true;        // 是否启用发光效果
        public Color glowColor = new Color(1f, 1f, 0.5f, 0.3f); // 发光颜色

        [Header("组件")]
        private Collider2D _collider;
        private SpriteRenderer _spriteRenderer;

        [Header("状态")]
        private bool _isPickedUp = false; // 是否已被拾取
        private float _elapsedTime = 0f;  // 已存在时间（用于动画）
        private Vector3 _basePosition;    // 基准位置（浮动动画参考点）
        private GameObject _glowObject;   // 发光效果物体

        protected void Awake()
        {
            _collider = GetComponent<Collider2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();

            // 设置碰撞体为触发器
            if (_collider != null)
            {
                _collider.isTrigger = true;
            }

            // 记录基准位置
            _basePosition = transform.position;

            // 初始化显示
            UpdateVisual();
        }

        protected void Start()
        {
            // 创建发光效果
            if (enableGlow && _spriteRenderer != null)
            {
                CreateGlowEffect();
            }
        }

        /// <summary>
        /// 初始化掉落物数据
        /// </summary>
        /// <param name="data">物品数据</param>
        /// <param name="count">数量</param>
        public void Initialize(ItemData data, int count = 1)
        {
            itemData = data;
            amount = count;
            UpdateVisual();
        }

        /// <summary>
        /// 更新物品的视觉显示（图标）
        /// </summary>
        private void UpdateVisual()
        {
            if (_spriteRenderer != null && itemData != null && itemData.icon != null)
            {
                _spriteRenderer.sprite = itemData.icon;
                // 根据稀有度设置颜色
                _spriteRenderer.color = itemData.GetRarityColor();
            }
        }

        /// <summary>
        /// 创建发光效果（使用额外的SpriteRenderer）
        /// </summary>
        private void CreateGlowEffect()
        {
            _glowObject = new GameObject("Glow");
            _glowObject.transform.SetParent(transform, false);
            _glowObject.transform.localPosition = Vector3.zero;

            SpriteRenderer glowRenderer = _glowObject.AddComponent<SpriteRenderer>();
            // 使用与物品相同的Sprite
            glowRenderer.sprite = _spriteRenderer.sprite;
            glowRenderer.color = glowColor;
            glowRenderer.sortingOrder = _spriteRenderer.sortingOrder - 1;
            // 放大发光效果
            _glowObject.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
        }

        protected void Update()
        {
            if (_isPickedUp) return;

            // 更新浮动动画
            UpdateFloatAnimation();

            // 更新发光效果
            UpdateGlowEffect();
        }

        /// <summary>
        /// 更新浮动动画 - 上下浮动 + 缓慢旋转
        /// </summary>
        private void UpdateFloatAnimation()
        {
            _elapsedTime += Time.deltaTime;

            // 上下浮动
            float yOffset = Mathf.Sin(_elapsedTime * floatFrequency) * floatAmplitude;
            transform.position = _basePosition + new Vector3(0, yOffset, 0);

            // 缓慢旋转（Z轴）
            transform.Rotate(Vector3.forward, rotateSpeed * Time.deltaTime);
        }

        /// <summary>
        /// 更新发光效果的脉冲动画
        /// </summary>
        private void UpdateGlowEffect()
        {
            if (_glowObject == null) return;

            // 脉冲缩放效果
            float pulse = 1f + Mathf.Sin(_elapsedTime * 3f) * 0.2f;
            _glowObject.transform.localScale = new Vector3(1.5f * pulse, 1.5f * pulse, 1f);
        }

        protected void OnTriggerEnter2D(Collider2D other)
        {
            if (_isPickedUp) return;

            // 检测是否为玩家
            if (other.CompareTag("Player"))
            {
                TryPickup();
            }
        }

        /// <summary>
        /// 尝试拾取物品
        /// </summary>
        private void TryPickup()
        {
            if (itemData == null || _isPickedUp) return;

            // 查找玩家背包组件
            PlayerInventory inventory = FindObjectOfType<PlayerInventory>();
            if (inventory == null)
            {
                Debug.LogWarning("未找到玩家背包组件，无法拾取物品。");
                return;
            }

            // 尝试添加到背包
            bool added = inventory.AddItem(itemData, amount);
            if (added)
            {
                _isPickedUp = true;
                Debug.Log($"拾取了 {itemData.itemName} x{amount}");

                // 通知教程系统
                var tutorial = DaotuGame.Tutorial.TutorialManager.Instance;
                if (tutorial != null)
                {
                    tutorial.ReportPickup();
                }

                // 通知任务进度系统（自动更新收集类任务进度）
                var questProgress = DaotuGame.Systems.QuestProgressSystem.Instance;
                if (questProgress != null)
                {
                    questProgress.OnItemPickedUp(itemData, amount);
                }

                // 拾取成功后销毁掉落物
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("背包已满，无法拾取物品。");
            }
        }

        /// <summary>
        /// 在Scene视图中显示拾取范围（仅编辑器）
        /// </summary>
        protected void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, pickupRange);
        }
    }
}
