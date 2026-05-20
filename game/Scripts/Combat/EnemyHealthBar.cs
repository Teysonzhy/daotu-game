using UnityEngine;

namespace DaotuGame.Combat
{
    /// <summary>
    /// 敌人头顶血条 - 在敌人头顶显示当前生命值
    /// 使用 SpriteRenderer 实现，跟随敌人位置移动
    /// 作为子物体挂载在敌人预制体上
    /// </summary>
    public class EnemyHealthBar : MonoBehaviour
    {
        [Header("血条尺寸")]
        public float barWidth = 1.0f;       // 血条宽度（世界单位）
        public float barHeight = 0.1f;      // 血条高度（世界单位）
        public float offsetY = 0.8f;        // 血条在敌人头顶的偏移量

        [Header("颜色设置")]
        public Color backgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.8f); // 背景色（深灰）
        public Color healthColor = new Color(0.9f, 0.2f, 0.2f);           // 满血颜色（红色）
        public Color lowHealthColor = new Color(1.0f, 0.6f, 0.0f);        // 低血量颜色（橙色）
        public float lowHealthThreshold = 0.3f;  // 低血量阈值（30%）

        [Header("显示设置")]
        public bool alwaysShow = false;      // 是否始终显示（false则满血时隐藏）
        public float showDelay = 2.0f;       // 受伤后持续显示时间（秒）

        [Header("组件引用")]
        private Transform _ownerTransform;   // 敌人（父物体）的Transform
        private GameObject _barBackground;   // 血条背景Sprite
        private GameObject _barFill;         // 血条填充Sprite
        private SpriteRenderer _bgRenderer;  // 背景SpriteRenderer
        private SpriteRenderer _fillRenderer;// 填充SpriteRenderer

        [Header("状态")]
        private float _currentHealthPercent = 1f;  // 当前血量百分比
        private float _displayTimer = 0f;          // 显示计时器
        private bool _isVisible = false;           // 当前是否可见

        protected void Awake()
        {
            _ownerTransform = transform.parent;
            CreateHealthBar();
            SetVisible(false);
        }

        /// <summary>
        /// 创建血条的SpriteRenderer结构
        /// 结构：this(空节点) -> barBackground(背景) + barFill(填充)
        /// </summary>
        private void CreateHealthBar()
        {
            // 创建背景
            _barBackground = new GameObject("BarBackground");
            _barBackground.transform.SetParent(transform, false);
            _barBackground.transform.localPosition = Vector3.zero;

            _bgRenderer = _barBackground.AddComponent<SpriteRenderer>();
            _bgRenderer.sprite = CreateRectSprite();
            _bgRenderer.color = backgroundColor;
            _bgRenderer.sortingOrder = 10;
            _bgRenderer.drawMode = SpriteDrawMode.Simple;

            // 创建填充
            _barFill = new GameObject("BarFill");
            _barFill.transform.SetParent(transform, false);
            _barFill.transform.localPosition = Vector3.zero;

            _fillRenderer = _barFill.AddComponent<SpriteRenderer>();
            _fillRenderer.sprite = CreateRectSprite();
            _fillRenderer.color = healthColor;
            _fillRenderer.sortingOrder = 11;
            _fillRenderer.drawMode = SpriteDrawMode.Simple;

            // 设置初始尺寸
            UpdateBarSize();
        }

        /// <summary>
        /// 创建一个1x1的白色方形Sprite（用于血条渲染）
        /// </summary>
        private Sprite CreateRectSprite()
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }

        /// <summary>
        /// 更新血条尺寸
        /// </summary>
        private void UpdateBarSize()
        {
            if (_bgRenderer != null)
            {
                _barBackground.transform.localScale = new Vector3(barWidth, barHeight, 1f);
            }
            if (_fillRenderer != null)
            {
                _barFill.transform.localScale = new Vector3(barWidth * _currentHealthPercent, barHeight, 1f);
            }
        }

        /// <summary>
        /// 初始化血条数据（由EnemyBase调用）
        /// </summary>
        /// <param name="maxHealth">最大生命值</param>
        public void Initialize(int maxHealth)
        {
            _currentHealthPercent = 1f;
            UpdateBarSize();
            UpdateBarColor();
        }

        /// <summary>
        /// 更新血条显示（由EnemyBase在受伤时调用）
        /// </summary>
        /// <param name="currentHealth">当前生命值</param>
        /// <param name="maxHealth">最大生命值</param>
        public void UpdateHealth(int currentHealth, int maxHealth)
        {
            if (maxHealth <= 0) return;

            _currentHealthPercent = Mathf.Clamp01((float)currentHealth / maxHealth);
            _displayTimer = showDelay;

            UpdateBarSize();
            UpdateBarColor();
        }

        /// <summary>
        /// 根据血量百分比更新血条颜色
        /// </summary>
        private void UpdateBarColor()
        {
            if (_fillRenderer == null) return;

            if (_currentHealthPercent <= lowHealthThreshold)
            {
                // 低血量时使用橙色
                _fillRenderer.color = lowHealthColor;
            }
            else
            {
                _fillRenderer.color = healthColor;
            }
        }

        protected void LateUpdate()
        {
            // 跟随敌人位置
            if (_ownerTransform != null)
            {
                transform.position = _ownerTransform.position + new Vector3(0, offsetY, 0);
            }

            // 更新显示计时器
            if (_displayTimer > 0f)
            {
                _displayTimer -= Time.deltaTime;
            }

            // 控制可见性
            bool shouldShow = alwaysShow || _displayTimer > 0f;
            if (shouldShow != _isVisible)
            {
                SetVisible(shouldShow);
            }
        }

        /// <summary>
        /// 设置血条可见性
        /// </summary>
        /// <param name="visible">是否可见</param>
        private void SetVisible(bool visible)
        {
            _isVisible = visible;
            gameObject.SetActive(visible);
        }

        /// <summary>
        /// 敌人死亡时隐藏血条
        /// </summary>
        public void Hide()
        {
            SetVisible(false);
        }

        protected void OnDestroy()
        {
            // 清理创建的Texture
            if (_bgRenderer != null && _bgRenderer.sprite != null && _bgRenderer.sprite.texture != null)
            {
                Destroy(_bgRenderer.sprite.texture);
            }
            if (_fillRenderer != null && _fillRenderer.sprite != null && _fillRenderer.sprite.texture != null)
            {
                // 两个Sprite共享同一个Texture，只需销毁一次
                if (_bgRenderer == null || _bgRenderer.sprite == null || _fillRenderer.sprite.texture != _bgRenderer.sprite.texture)
                {
                    Destroy(_fillRenderer.sprite.texture);
                }
            }
        }
    }
}
