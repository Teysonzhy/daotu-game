using UnityEngine;
using UnityEngine.UI;

namespace DaotuGame.Combat
{
    /// <summary>
    /// 祭坛血条 - 在祭坛头顶显示当前生命值
    /// 使用 SpriteRenderer 实现，跟随祭坛位置移动
    /// 作为子物体挂载在祭坛上
    /// </summary>
    public class AltarHealthBar : MonoBehaviour
    {
        [Header("血条尺寸")]
        public float barWidth = 2.0f;       // 血条宽度（世界单位）
        public float barHeight = 0.15f;     // 血条高度（世界单位）
        public float offsetY = 1.5f;        // 血条在祭坛头顶的偏移量

        [Header("颜色设置")]
        public Color backgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        public Color healthColor = new Color(0.2f, 0.8f, 0.2f);   // 满血颜色（绿色）
        public Color lowHealthColor = new Color(1.0f, 0.2f, 0.2f); // 低血量颜色（红色）
        public float lowHealthThreshold = 0.3f;

        [Header("组件引用")]
        private Transform _ownerTransform;
        private GameObject _barBackground;
        private GameObject _barFill;
        private SpriteRenderer _bgRenderer;
        private SpriteRenderer _fillRenderer;

        [Header("状态")]
        private float _currentHealthPercent = 1f;
        private Altar _altar;

        protected void Awake()
        {
            _ownerTransform = transform.parent;
            _altar = _ownerTransform?.GetComponent<Altar>();
            CreateHealthBar();
        }

        protected void Start()
        {
            if (_altar != null)
            {
                _altar.OnHealthChanged.AddListener(UpdateHealth);
                UpdateHealth(_altar.currentHP, _altar.maxHP);
            }
        }

        private void CreateHealthBar()
        {
            // 创建背景
            _barBackground = new GameObject("AltarBarBackground");
            _barBackground.transform.SetParent(transform, false);
            _barBackground.transform.localPosition = Vector3.zero;

            _bgRenderer = _barBackground.AddComponent<SpriteRenderer>();
            _bgRenderer.sprite = CreateRectSprite();
            _bgRenderer.color = backgroundColor;
            _bgRenderer.sortingOrder = 10;
            _bgRenderer.drawMode = SpriteDrawMode.Simple;

            // 创建填充
            _barFill = new GameObject("AltarBarFill");
            _barFill.transform.SetParent(transform, false);
            _barFill.transform.localPosition = Vector3.zero;

            _fillRenderer = _barFill.AddComponent<SpriteRenderer>();
            _fillRenderer.sprite = CreateRectSprite();
            _fillRenderer.color = healthColor;
            _fillRenderer.sortingOrder = 11;
            _fillRenderer.drawMode = SpriteDrawMode.Simple;

            UpdateBarSize();
        }

        private Sprite CreateRectSprite()
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }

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

        public void UpdateHealth(int currentHealth, int maxHealth)
        {
            if (maxHealth <= 0) return;

            _currentHealthPercent = Mathf.Clamp01((float)currentHealth / maxHealth);
            UpdateBarSize();
            UpdateBarColor();
        }

        private void UpdateBarColor()
        {
            if (_fillRenderer == null) return;

            if (_currentHealthPercent <= lowHealthThreshold)
            {
                _fillRenderer.color = lowHealthColor;
            }
            else
            {
                _fillRenderer.color = healthColor;
            }
        }

        protected void LateUpdate()
        {
            if (_ownerTransform != null)
            {
                transform.position = _ownerTransform.position + new Vector3(0, offsetY, 0);
            }
        }

        protected void OnDestroy()
        {
            if (_altar != null && _altar.OnHealthChanged != null)
            {
                _altar.OnHealthChanged.RemoveListener(UpdateHealth);
            }
        }
    }
}
