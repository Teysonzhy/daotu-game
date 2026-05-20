using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Player;

namespace DaotuGame.Systems
{
    /// <summary>
    /// 经验来源类型枚举
    /// </summary>
    public enum ExpSource
    {
        Dialogue,      // 对话
        Exploration,   // 探索
        Gathering,     // 采集
        Crafting,      // 制作
        Kill,          // 击杀
        Quest,         // 任务
        Wave,          // 守卫波次
        FirstPickup,   // 首次拾取
        Combo,         // 连击
        Perfect        // 完美评价
    }

    /// <summary>
    /// 经验奖励管理 - 统一管理各种经验奖励来源
    /// 支持首次奖励检测（同一来源只给一次额外奖励）
    /// 经验浮动文字显示（+100经验！）
    /// </summary>
    public class ExperienceReward : MonoBehaviour
    {
        public static ExperienceReward Instance { get; private set; }

        [Header("首次奖励倍率")]
        public float firstTimeBonusMultiplier = 1.5f;

        [Header("浮动文字设置")]
        public float floatSpeed = 1.2f;
        public float floatDuration = 1.5f;
        public Color normalExpColor = new Color(1f, 0.95f, 0.5f);    // 普通经验颜色（金色）
        public Color firstTimeExpColor = new Color(0.5f, 1.0f, 1.0f); // 首次奖励颜色（青色）

        // 首次奖励记录：记录已经获得过首次奖励的来源
        private HashSet<string> _firstTimeRewarded = new HashSet<string>();

        // Canvas引用（用于创建浮动文字）
        private Canvas _canvas;

        // 浮动文字对象池
        private List<GameObject> _activeFloatTexts = new List<GameObject>();

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        protected void Start()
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
        }

        /// <summary>
        /// 给予经验奖励
        /// </summary>
        /// <param name="amount">经验值</param>
        /// <param name="source">经验来源类型</param>
        /// <param name="sourceId">来源标识（用于首次奖励检测，可选）</param>
        /// <returns>实际获得的经验值</returns>
        public int GiveExperience(int amount, ExpSource source, string sourceId = null)
        {
            if (amount <= 0) return 0;

            int actualExp = amount;
            bool isFirstTime = false;

            // 首次奖励检测
            if (!string.IsNullOrEmpty(sourceId))
            {
                string key = $"{source}_{sourceId}";
                if (!_firstTimeRewarded.Contains(key))
                {
                    _firstTimeRewarded.Add(key);
                    actualExp = Mathf.RoundToInt(amount * firstTimeBonusMultiplier);
                    isFirstTime = true;
                }
            }

            // 发放经验给玩家
            var playerStats = FindObjectOfType<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.AddExp(actualExp);
            }

            // 显示浮动文字
            ShowExpFloatText(actualExp, isFirstTime);

            Debug.Log($"获得经验：{actualExp}（来源：{source}{(isFirstTime ? "，首次奖励！" : "")}）");

            return actualExp;
        }

        /// <summary>
        /// 给予经验奖励（指定玩家）
        /// </summary>
        /// <param name="amount">经验值</param>
        /// <param name="source">经验来源类型</param>
        /// <param name="playerStats">目标玩家属性</param>
        /// <param name="sourceId">来源标识（可选）</param>
        /// <returns>实际获得的经验值</returns>
        public int GiveExperience(int amount, ExpSource source, PlayerStats playerStats, string sourceId = null)
        {
            if (amount <= 0 || playerStats == null) return 0;

            int actualExp = amount;
            bool isFirstTime = false;

            // 首次奖励检测
            if (!string.IsNullOrEmpty(sourceId))
            {
                string key = $"{source}_{sourceId}";
                if (!_firstTimeRewarded.Contains(key))
                {
                    _firstTimeRewarded.Add(key);
                    actualExp = Mathf.RoundToInt(amount * firstTimeBonusMultiplier);
                    isFirstTime = true;
                }
            }

            // 发放经验
            playerStats.AddExp(actualExp);

            // 显示浮动文字
            ShowExpFloatText(actualExp, isFirstTime);

            return actualExp;
        }

        /// <summary>
        /// 显示经验浮动文字
        /// </summary>
        /// <param name="amount">经验值</param>
        /// <param name="isFirstTime">是否首次奖励</param>
        private void ShowExpFloatText(int amount, bool isFirstTime)
        {
            if (_canvas == null) return;

            // 创建浮动文字GameObject
            GameObject floatObj = new GameObject($"ExpFloat_{amount}");
            floatObj.transform.SetParent(_canvas.transform, false);

            RectTransform rect = floatObj.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200f, 30f);
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            // 随机水平偏移，避免重叠
            float randomOffsetX = Random.Range(-50f, 50f);
            rect.anchoredPosition = new Vector2(randomOffsetX, 50f);

            Text text = floatObj.AddComponent<Text>();
            text.text = isFirstTime
                ? $"+{amount}经验！首次奖励！"
                : $"+{amount}经验！";
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = isFirstTime ? 18 : 16;
            text.fontStyle = FontStyle.Bold;
            text.color = isFirstTime ? firstTimeExpColor : normalExpColor;
            text.alignment = TextAnchor.MiddleCenter;

            // 添加阴影
            Shadow shadow = floatObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
            shadow.effectDistance = new Vector2(1f, -1f);

            // 添加轮廓（首次奖励时）
            if (isFirstTime)
            {
                Outline outline = floatObj.AddComponent<Outline>();
                outline.effectColor = new Color(0.2f, 0.5f, 0.8f, 0.8f);
                outline.effectDistance = new Vector2(1f, -1f);
            }

            // 启动浮动动画协程
            StartCoroutine(FloatTextAnimation(floatObj, rect));

            _activeFloatTexts.Add(floatObj);
        }

        /// <summary>
        /// 浮动文字动画协程
        /// </summary>
        private System.Collections.IEnumerator FloatTextAnimation(GameObject obj, RectTransform rect)
        {
            float elapsed = 0f;
            Vector2 startPos = rect.anchoredPosition;
            float targetY = startPos.y + 80f;

            while (elapsed < floatDuration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / floatDuration;

                // 向上移动
                float currentY = Mathf.Lerp(startPos.y, targetY, progress);
                rect.anchoredPosition = new Vector2(startPos.x, currentY);

                // 逐渐淡出
                float alpha = 1f - progress;
                Text text = obj.GetComponent<Text>();
                if (text != null)
                {
                    Color c = text.color;
                    c.a = alpha;
                    text.color = c;
                }

                yield return null;
            }

            // 销毁
            _activeFloatTexts.Remove(obj);
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        /// <summary>
        /// 检查指定来源是否已获得首次奖励
        /// </summary>
        /// <param name="source">经验来源类型</param>
        /// <param name="sourceId">来源标识</param>
        /// <returns>是否已获得首次奖励</returns>
        public bool HasFirstTimeReward(ExpSource source, string sourceId)
        {
            if (string.IsNullOrEmpty(sourceId)) return false;

            string key = $"{source}_{sourceId}";
            return _firstTimeRewarded.Contains(key);
        }

        /// <summary>
        /// 重置所有首次奖励记录
        /// </summary>
        public void ResetFirstTimeRewards()
        {
            _firstTimeRewarded.Clear();
            Debug.Log("首次奖励记录已重置");
        }

        /// <summary>
        /// 获取已记录的首次奖励数量
        /// </summary>
        public int GetFirstTimeRewardCount()
        {
            return _firstTimeRewarded.Count;
        }
    }
}
