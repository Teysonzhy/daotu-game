using UnityEngine;
using TMPro;

namespace DaotuGame.Combat
{
    /// <summary>
    /// 伤害数字飘字 - 在受伤位置显示伤害数值
    /// 生成后向上飘动并逐渐淡出，用于战斗反馈
    /// </summary>
    public class DamageNumber : MonoBehaviour
    {
        [Header("显示设置")]
        public float floatSpeed = 1.5f;  // 向上飘动速度
        public float lifetime = 1.0f;    // 显示持续时间（秒）

        [Header("组件")]
        private TextMeshPro _damageText; // 伤害数字文本组件

        [Header("状态")]
        private float _elapsedTime = 0f; // 已存活时间

        protected void Awake()
        {
            _damageText = GetComponent<TextMeshPro>();
        }

        /// <summary>
        /// 初始化伤害数字
        /// </summary>
        /// <param name="damage">显示的伤害值</param>
        /// <param name="color">文字颜色（可选，默认白色）</param>
        public void Initialize(int damage, Color? color = null)
        {
            if (_damageText != null)
            {
                _damageText.text = damage.ToString();
                _damageText.color = color ?? Color.white;
            }
        }

        protected void Update()
        {
            // 向上飘动
            transform.Translate(Vector3.up * floatSpeed * Time.deltaTime);

            // 逐渐淡出
            _elapsedTime += Time.deltaTime;
            float alpha = 1f - (_elapsedTime / lifetime);
            alpha = Mathf.Max(0f, alpha);

            if (_damageText != null)
            {
                Color currentColor = _damageText.color;
                currentColor.a = alpha;
                _damageText.color = currentColor;
            }

            // 超过生命周期后销毁
            if (_elapsedTime >= lifetime)
            {
                Destroy(gameObject);
            }
        }
    }
}
