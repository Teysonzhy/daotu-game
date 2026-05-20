using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Core;

namespace DaotuGame.Map
{
    /// <summary>
    /// 地图传送门 - 放在地图边缘的传送门物体
    /// 靠近时显示"按F前往XXX"，按F传送（加载新地图）
    /// 未解锁时显示"未解锁"并提示条件
    /// 传送门有发光效果（SpriteRenderer脉冲动画）
    /// </summary>
    public class MapTransitionGate : MonoBehaviour
    {
        [Header("目标地图")]
        public string targetMapId;          // 目标地图ID
        public string targetMapName;        // 目标地图显示名称
        public string targetSceneName;      // 目标场景名称

        [Header("解锁条件")]
        public int requiredLevel = 1;       // 需要的最低等级
        public string requiredQuest = "";   // 需要完成的任务ID（空=无要求）

        [Header("传送门外观")]
        public Color gateColor = new Color(0.3f, 0.6f, 1f, 1f);  // 传送门颜色
        public float interactDistance = 2f;  // 交互距离
        public float pulseSpeed = 2f;        // 脉冲动画速度
        public float pulseMinAlpha = 0.4f;   // 脉冲最低透明度
        public float pulseMaxAlpha = 1f;     // 脉冲最高透明度

        [Header("组件引用")]
        public SpriteRenderer gateRenderer;  // 传送门SpriteRenderer
        public SpriteRenderer glowRenderer;  // 发光效果SpriteRenderer

        // 内部状态
        private GameObject player;
        private bool isPlayerInRange = false;
        private float pulseTimer = 0f;
        private GameObject promptCanvas;
        private Text promptText;
        private bool isUnlocked = false;

        /// <summary>
        /// 传送门是否已解锁
        /// </summary>
        public bool IsUnlocked => isUnlocked;

        protected void Awake()
        {
            InitializeGate();
        }

        protected void Start()
        {
            // 查找玩家
            player = GameObject.FindGameObjectWithTag("Player");

            // 检查解锁状态
            CheckUnlockStatus();

            // 创建交互提示UI
            CreatePromptUI();
        }

        protected void Update()
        {
            // 更新脉冲动画
            UpdatePulseAnimation();

            // 检查玩家距离
            CheckPlayerDistance();

            // 处理交互输入
            HandleInteraction();
        }

        /// <summary>
        /// 初始化传送门
        /// </summary>
        private void InitializeGate()
        {
            // 创建传送门主体
            if (gateRenderer == null)
            {
                GameObject gateObj = new GameObject("GateBody");
                gateObj.transform.SetParent(transform);
                gateObj.transform.localPosition = Vector3.zero;

                gateRenderer = gateObj.AddComponent<SpriteRenderer>();
                gateRenderer.color = gateColor;
                gateRenderer.sortingOrder = 5;

                // 创建默认传送门纹理
                gateRenderer.sprite = CreateGateSprite();
            }

            // 创建发光效果
            if (glowRenderer == null)
            {
                GameObject glowObj = new GameObject("GateGlow");
                glowObj.transform.SetParent(transform);
                glowObj.transform.localPosition = new Vector3(0f, 0f, -0.1f);
                glowObj.transform.localScale = new Vector3(1.5f, 1.5f, 1f);

                glowRenderer = glowObj.AddComponent<SpriteRenderer>();
                glowRenderer.color = new Color(gateColor.r, gateColor.g, gateColor.b, 0.3f);
                glowRenderer.sortingOrder = 4;

                glowRenderer.sprite = CreateGlowSprite();
            }

            // 添加碰撞体用于检测
            CircleCollider2D collider = GetComponent<CircleCollider2D>();
            if (collider == null)
            {
                collider = gameObject.AddComponent<CircleCollider2D>();
            }
            collider.isTrigger = true;
            collider.radius = interactDistance;

            Debug.Log($"[MapTransitionGate] 传送门初始化完成: {targetMapName}");
        }

        /// <summary>
        /// 创建传送门默认精灵
        /// </summary>
        private Sprite CreateGateSprite()
        {
            int size = 64;
            Texture2D tex = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - size / 2f) / (size / 2f);
                    float dy = (y - size / 2f) / (size / 2f);
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    if (dist < 0.8f && dist > 0.3f)
                    {
                        float alpha = 1f - Mathf.Abs(dist - 0.55f) / 0.25f;
                        pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                    }
                    else
                    {
                        pixels[y * size + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            tex.filterMode = FilterMode.Bilinear;

            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
        }

        /// <summary>
        /// 创建发光效果精灵
        /// </summary>
        private Sprite CreateGlowSprite()
        {
            int size = 64;
            Texture2D tex = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - size / 2f) / (size / 2f);
                    float dy = (y - size / 2f) / (size / 2f);
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    if (dist < 1f)
                    {
                        float alpha = (1f - dist) * 0.5f;
                        pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                    }
                    else
                    {
                        pixels[y * size + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            tex.filterMode = FilterMode.Bilinear;

            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
        }

        /// <summary>
        /// 创建交互提示UI
        /// </summary>
        private void CreatePromptUI()
        {
            promptCanvas = new GameObject("PromptCanvas");
            promptCanvas.transform.SetParent(transform);

            Canvas canvas = promptCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 200;

            // Canvas缩放
            RectTransform canvasRect = promptCanvas.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(4f, 1f);
            canvasRect.localScale = new Vector3(0.01f, 0.01f, 0.01f);

            // 背景面板
            GameObject bgObj = new GameObject("PromptBg");
            bgObj.transform.SetParent(promptCanvas.transform);
            Image bgImage = bgObj.AddComponent<Image>();
            bgImage.color = new Color(0f, 0f, 0f, 0.7f);
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;

            // 提示文字
            GameObject textObj = new GameObject("PromptText");
            textObj.transform.SetParent(promptCanvas.transform);
            promptText = textObj.AddComponent<Text>();
            promptText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            promptText.fontSize = 36;
            promptText.alignment = TextAnchor.MiddleCenter;
            promptText.color = Color.white;
            promptText.raycastTarget = false;
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            // 默认隐藏
            promptCanvas.SetActive(false);
        }

        /// <summary>
        /// 检查传送门解锁状态
        /// </summary>
        private void CheckUnlockStatus()
        {
            // 通过FogOfWarManager检查地图是否已解锁
            if (FogOfWarManager.Instance != null)
            {
                isUnlocked = FogOfWarManager.Instance.IsMapUnlocked(targetMapId);
            }
            else
            {
                // 没有管理器时默认解锁（兼容旧逻辑）
                isUnlocked = true;
            }

            // 更新传送门颜色
            UpdateGateAppearance();
        }

        /// <summary>
        /// 更新传送门外观（根据解锁状态）
        /// </summary>
        private void UpdateGateAppearance()
        {
            if (gateRenderer != null)
            {
                if (isUnlocked)
                {
                    gateRenderer.color = gateColor;
                }
                else
                {
                    gateRenderer.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
                }
            }

            if (glowRenderer != null)
            {
                if (isUnlocked)
                {
                    glowRenderer.color = new Color(gateColor.r, gateColor.g, gateColor.b, 0.3f);
                }
                else
                {
                    glowRenderer.color = new Color(0.2f, 0.2f, 0.2f, 0.1f);
                }
            }
        }

        /// <summary>
        /// 更新脉冲动画
        /// </summary>
        private void UpdatePulseAnimation()
        {
            if (!isUnlocked) return;

            pulseTimer += Time.deltaTime * pulseSpeed;
            float t = (Mathf.Sin(pulseTimer) + 1f) / 2f;
            float alpha = Mathf.Lerp(pulseMinAlpha, pulseMaxAlpha, t);

            if (glowRenderer != null)
            {
                Color c = glowRenderer.color;
                c.a = alpha * 0.5f;
                glowRenderer.color = c;
            }

            if (gateRenderer != null)
            {
                Color c = gateRenderer.color;
                c.a = alpha;
                gateRenderer.color = c;
            }
        }

        /// <summary>
        /// 检查玩家是否在交互范围内
        /// </summary>
        private void CheckPlayerDistance()
        {
            if (player == null)
            {
                player = GameObject.FindGameObjectWithTag("Player");
                if (player == null) return;
            }

            float distance = Vector2.Distance(transform.position, player.transform.position);
            bool wasInRange = isPlayerInRange;
            isPlayerInRange = distance <= interactDistance;

            // 进入/离开范围时更新提示
            if (isPlayerInRange != wasInRange)
            {
                UpdatePrompt();
            }
        }

        /// <summary>
        /// 更新交互提示内容
        /// </summary>
        private void UpdatePrompt()
        {
            if (promptCanvas == null) return;

            if (!isPlayerInRange)
            {
                promptCanvas.SetActive(false);
                return;
            }

            promptCanvas.SetActive(true);

            if (isUnlocked)
            {
                promptText.text = $"按 F 前往 {targetMapName}";
                promptText.color = Color.white;
            }
            else
            {
                string condition = GetUnlockConditionText();
                promptText.text = $"[未解锁] {condition}";
                promptText.color = new Color(1f, 0.5f, 0.5f);
            }
        }

        /// <summary>
        /// 获取解锁条件文本
        /// </summary>
        private string GetUnlockConditionText()
        {
            string condition = "";

            if (requiredLevel > 1)
            {
                condition += $"需要等级 {requiredLevel}";
            }

            if (!string.IsNullOrEmpty(requiredQuest))
            {
                if (!string.IsNullOrEmpty(condition)) condition += "，";
                condition += $"完成任务: {requiredQuest}";
            }

            if (string.IsNullOrEmpty(condition))
            {
                condition = "完成前置关卡";
            }

            return condition;
        }

        /// <summary>
        /// 处理交互输入
        /// </summary>
        private void HandleInteraction()
        {
            if (!isPlayerInRange) return;
            if (!Input.GetKeyDown(KeyCode.F)) return;

            if (!isUnlocked)
            {
                Debug.Log($"[MapTransitionGate] 传送门未解锁: {targetMapName}");
                return;
            }

            // 执行传送
            TeleportToTargetMap();
        }

        /// <summary>
        /// 传送到目标地图
        /// </summary>
        public void TeleportToTargetMap()
        {
            if (string.IsNullOrEmpty(targetSceneName))
            {
                Debug.LogError($"[MapTransitionGate] 目标场景名称为空: {targetMapId}");
                return;
            }

            Debug.Log($"[MapTransitionGate] 正在传送至: {targetMapName} ({targetSceneName})");

            // 使用SceneLoader加载目标场景
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(targetSceneName);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(targetSceneName);
            }
        }

        /// <summary>
        /// 设置传送门解锁状态
        /// </summary>
        /// <param name="unlocked">是否解锁</param>
        public void SetUnlocked(bool unlocked)
        {
            isUnlocked = unlocked;
            UpdateGateAppearance();
            UpdatePrompt();
        }

        /// <summary>
        /// 设置目标地图信息
        /// </summary>
        public void SetTarget(string mapId, string mapName, string sceneName)
        {
            targetMapId = mapId;
            targetMapName = mapName;
            targetSceneName = sceneName;
        }

        protected void OnDestroy()
        {
            if (promptCanvas != null)
            {
                Destroy(promptCanvas);
            }
        }
    }
}
