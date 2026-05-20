using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Player;

namespace DaotuGame.NPC
{
    /// <summary>
    /// NPC类型枚举
    /// </summary>
    public enum NPCType
    {
        Quest,       // 任务NPC
        Shop,        // 商店NPC
        Heal,        // 恢复NPC
        Lore,        // 传说NPC
        Blacksmith   // 铁匠NPC
    }

    /// <summary>
    /// NPC基类 - 所有NPC的公共行为和属性
    /// 提供头顶名字显示、交互提示、距离检测等功能
    /// </summary>
    public class NPCBase : MonoBehaviour
    {
        [Header("基本信息")]
        public string npcName = "NPC";
        public NPCType npcType = NPCType.Quest;

        [Header("显示设置")]
        public Color spriteColor = Color.blue;
        public float interactRange = 3f;

        [Header("对话设置")]
        [Tooltip("默认对话（无任务时显示）")]
        public DialogueData defaultDialogue;

        [Header("组件引用")]
        protected SpriteRenderer _spriteRenderer;
        protected GameObject _nameLabel;
        protected Text _nameText;
        protected GameObject _interactHint;
        protected Text _hintText;

        // 玩家引用
        protected Transform _playerTransform;
        protected bool _isPlayerInRange = false;

        // NPC类型对应颜色
        private static readonly Color[] TypeColors = new Color[]
        {
            new Color(0.3f, 0.5f, 1.0f),   // Quest - 蓝色
            new Color(1.0f, 0.85f, 0.2f),   // Shop - 黄色
            new Color(0.2f, 0.8f, 0.3f),    // Heal - 绿色
            Color.white,                      // Lore - 白色
            new Color(1.0f, 0.55f, 0.1f)    // Blacksmith - 橙色
        };

        protected virtual void Awake()
        {
            InitializeNPC();
        }

        protected virtual void Start()
        {
            FindPlayer();
        }

        protected virtual void Update()
        {
            CheckPlayerDistance();
            UpdateInteractHint();
        }

        /// <summary>
        /// 初始化NPC外观和UI元素
        /// </summary>
        private void InitializeNPC()
        {
            // 设置NPC本体颜色和渲染顺序
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (_spriteRenderer == null)
            {
                _spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }
            _spriteRenderer.color = spriteColor;
            _spriteRenderer.sortingLayerName = "Default";
            _spriteRenderer.sortingOrder = 10; // 确保在地面(0)和墙壁之上

            // 创建NPC名字标签（子物体）
            CreateNameLabel();

            // 创建交互提示
            CreateInteractHint();
        }

        /// <summary>
        /// 创建头顶名字标签
        /// 使用阴影Text组件模拟描边效果（不依赖Outline组件）
        /// </summary>
        private void CreateNameLabel()
        {
            // 创建World Space Canvas作为名字标签容器
            _nameLabel = new GameObject("NameLabel");
            _nameLabel.transform.SetParent(transform);
            _nameLabel.transform.localPosition = new Vector3(0f, 1.2f, 0f);

            Canvas nameCanvas = _nameLabel.AddComponent<Canvas>();
            nameCanvas.renderMode = RenderMode.WorldSpace;
            nameCanvas.sortingOrder = 15; // 在NPC本体(10)之上

            // 阴影层（黑色偏移文字，模拟描边）
            GameObject shadowObj = new GameObject("ShadowText");
            shadowObj.transform.SetParent(_nameLabel.transform, false);
            shadowObj.transform.localPosition = new Vector3(0.5f, -0.5f, 0f);
            Text shadowText = shadowObj.AddComponent<Text>();
            shadowText.text = npcName;
            shadowText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            shadowText.fontSize = 14;
            shadowText.alignment = TextAnchor.MiddleCenter;
            shadowText.color = Color.black;

            // 主文字层（在阴影之上）
            GameObject textObj = new GameObject("MainText");
            textObj.transform.SetParent(_nameLabel.transform, false);
            _nameText = textObj.AddComponent<Text>();
            _nameText.text = npcName;
            _nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _nameText.fontSize = 14;
            _nameText.alignment = TextAnchor.MiddleCenter;
            _nameText.color = TypeColors[(int)npcType];

            // 设置RectTransform尺寸
            RectTransform shadowRect = shadowText.GetComponent<RectTransform>();
            shadowRect.sizeDelta = new Vector2(200f, 30f);
            shadowRect.pivot = new Vector2(0.5f, 0f);

            RectTransform rectTransform = _nameText.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(200f, 30f);
            rectTransform.pivot = new Vector2(0.5f, 0f);

            // 设置Canvas缩放（适配世界空间）
            _nameLabel.transform.localScale = new Vector3(0.02f, 0.02f, 1f);
        }

        /// <summary>
        /// 创建交互提示浮动文字
        /// 使用阴影Text组件模拟描边效果（不依赖Outline组件）
        /// </summary>
        private void CreateInteractHint()
        {
            _interactHint = new GameObject("InteractHint");
            _interactHint.transform.SetParent(transform);
            _interactHint.transform.localPosition = new Vector3(0f, 1.8f, 0f);
            _interactHint.SetActive(false);

            // 创建World Space Canvas
            Canvas hintCanvas = _interactHint.AddComponent<Canvas>();
            hintCanvas.renderMode = RenderMode.WorldSpace;
            hintCanvas.sortingOrder = 20; // 在名字标签(15)之上

            // 阴影层
            GameObject shadowObj = new GameObject("ShadowText");
            shadowObj.transform.SetParent(_interactHint.transform, false);
            shadowObj.transform.localPosition = new Vector3(0.5f, -0.5f, 0f);
            Text shadowText = shadowObj.AddComponent<Text>();
            shadowText.text = "[F] 交互";
            shadowText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            shadowText.fontSize = 12;
            shadowText.alignment = TextAnchor.MiddleCenter;
            shadowText.color = Color.black;

            // 主文字层
            GameObject textObj = new GameObject("MainText");
            textObj.transform.SetParent(_interactHint.transform, false);
            _hintText = textObj.AddComponent<Text>();
            _hintText.text = "[F] 交互";
            _hintText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _hintText.fontSize = 12;
            _hintText.alignment = TextAnchor.MiddleCenter;
            _hintText.color = new Color(1f, 1f, 0.8f, 0.9f);

            RectTransform shadowRect = shadowText.GetComponent<RectTransform>();
            shadowRect.sizeDelta = new Vector2(120f, 20f);
            shadowRect.pivot = new Vector2(0.5f, 0f);

            RectTransform rectTransform = _hintText.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(120f, 20f);
            rectTransform.pivot = new Vector2(0.5f, 0f);

            _interactHint.transform.localScale = new Vector3(0.02f, 0.02f, 1f);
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
        }

        /// <summary>
        /// 更新交互提示显示状态
        /// </summary>
        private void UpdateInteractHint()
        {
            if (_interactHint != null)
            {
                _interactHint.SetActive(_isPlayerInRange);
            }

            // 检测交互输入
            if (_isPlayerInRange && Input.GetKeyDown(KeyCode.F))
            {
                Interact();
            }
        }

        /// <summary>
        /// 交互方法 - 子类重写以实现具体交互逻辑
        /// </summary>
        public virtual void Interact()
        {
            // 有默认对话则显示
            if (defaultDialogue != null && DialogueUI.Instance != null)
            {
                DialogueUI.Instance.ShowDialogue(defaultDialogue);
            }
            else
            {
                Debug.Log($"与 {npcName} 交互");
            }
        }

        /// <summary>
        /// 获取NPC类型对应的颜色
        /// </summary>
        public static Color GetTypeColor(NPCType type)
        {
            int index = Mathf.Clamp((int)type, 0, TypeColors.Length - 1);
            return TypeColors[index];
        }
    }
}
