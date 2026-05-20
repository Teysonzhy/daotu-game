using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using DaotuGame.Player;

namespace DaotuGame.UI
{
    /// <summary>
    /// 五行属性加点界面 - 显示五行属性当前值和加点按钮
    /// 自动创建Canvas UI，按P键或点击按钮打开/关闭
    /// 每级获得2个属性点，显示五行相克关系图
    /// </summary>
    public class FiveElementUI : MonoBehaviour
    {
        [Header("UI设置")]
        public float panelWidth = 400f;
        public float panelHeight = 500f;
        public int attributePointsPerLevel = 5;

        [Header("引用")]
        public PlayerStats playerStats;
        public FiveElementSkillSystem skillSystem;

        // UI组件
        private GameObject mainCanvas;
        private GameObject panelObj;
        private Text titleText;
        private Text pointsText;
        private bool isOpen = false;

        // 五行属性UI元素
        private struct ElementUIRow
        {
            public Text nameText;
            public Text valueText;
            public Button addButton;
            public Text elementDesc;
        }
        private List<ElementUIRow> elementRows = new List<ElementUIRow>();

        // 按钮引用
        private Button confirmButton;
        private Button resetButton;
        private Button closeButton;

        // 临时加点数据
        private int[] tempAddPoints = new int[5];  // 临时加的点数
        private int tempUsedPoints = 0;             // 临时已使用的点数

        // 五行颜色
        private static readonly Color[] elementColors = new Color[]
        {
            new Color(0.85f, 0.85f, 0.9f),  // 金 - 银白
            new Color(0.2f, 0.7f, 0.2f),    // 木 - 绿色
            new Color(0.2f, 0.4f, 0.9f),    // 水 - 蓝色
            new Color(0.9f, 0.3f, 0.1f),    // 火 - 红色
            new Color(0.7f, 0.5f, 0.2f)     // 土 - 土黄
        };

        private static readonly string[] elementNames = { "金", "木", "水", "火", "土" };
        private static readonly string[] elementDescs =
        {
            "金 - 物理攻击",
            "木 - 控制/治愈",
            "水 - 治疗/闪避",
            "火 - 法术攻击",
            "土 - 防御"
        };

        protected void Awake()
        {
            playerStats = FindObjectOfType<PlayerStats>();
            skillSystem = FindObjectOfType<FiveElementSkillSystem>();

            CreateUI();
        }

        protected void Start()
        {
            // 初始关闭
            if (panelObj != null)
            {
                panelObj.SetActive(false);
            }
        }

        protected void Update()
        {
            // 按P键切换五行界面
            if (Input.GetKeyDown(KeyCode.P))
            {
                Toggle();
            }
        }

        /// <summary>
        /// 创建五行属性加点UI
        /// </summary>
        private void CreateUI()
        {
            // 创建Canvas
            mainCanvas = new GameObject("FiveElementCanvas");
            Canvas canvas = mainCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;

            CanvasScaler scaler = mainCanvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            // 创建面板背景
            panelObj = new GameObject("FiveElementPanel");
            panelObj.transform.SetParent(mainCanvas.transform, false);

            RectTransform panelRect = panelObj.AddComponent<RectTransform>();
            panelRect.sizeDelta = new Vector2(panelWidth, panelHeight);
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;

            Image panelBg = panelObj.AddComponent<Image>();
            panelBg.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);

            // 添加垂直布局
            VerticalLayoutGroup layout = panelObj.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(20, 20, 20, 20);
            layout.spacing = 8f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            ContentSizeFitter fitter = panelObj.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // 标题
            titleText = CreateText("五行属性", 24, Color.white, TextAnchor.MiddleCenter);
            titleText.transform.SetParent(panelObj.transform, false);

            // 可用属性点
            pointsText = CreateText("可用属性点: 0", 18, Color.yellow, TextAnchor.MiddleCenter);
            pointsText.transform.SetParent(panelObj.transform, false);

            // 分隔线
            CreateSeparator(panelObj.transform);

            // 五行属性行
            for (int i = 0; i < 5; i++)
            {
                CreateElementRow(i, panelObj.transform);
            }

            // 分隔线
            CreateSeparator(panelObj.transform);

            // 五行相克关系图
            CreateCounterDiagram(panelObj.transform);

            // 分隔线
            CreateSeparator(panelObj.transform);

            // 按钮区域
            CreateButtonRow(panelObj.transform);
        }

        /// <summary>
        /// 创建五行属性行
        /// </summary>
        private void CreateElementRow(int index, Transform parent)
        {
            GameObject rowObj = new GameObject($"ElementRow_{elementNames[index]}");
            rowObj.transform.SetParent(parent, false);

            HorizontalLayoutGroup rowLayout = rowObj.AddComponent<HorizontalLayoutGroup>();
            rowLayout.padding = new RectOffset(5, 5, 5, 5);
            rowLayout.spacing = 10f;
            rowLayout.childAlignment = TextAnchor.MiddleCenter;
            rowLayout.childControlWidth = false;
            rowLayout.childControlHeight = false;
            rowLayout.childForceExpandWidth = false;

            ElementUIRow row = new ElementUIRow();

            // 属性名称
            row.nameText = CreateText(elementNames[index], 20, elementColors[index], TextAnchor.MiddleCenter);
            row.nameText.transform.SetParent(rowObj.transform, false);
            SetWidth(row.nameText, 50f);

            // 属性描述
            row.elementDesc = CreateText(elementDescs[index], 14, Color.gray, TextAnchor.MiddleLeft);
            row.elementDesc.transform.SetParent(rowObj.transform, false);
            SetWidth(row.elementDesc, 120f);

            // 当前值
            row.valueText = CreateText("0", 20, Color.white, TextAnchor.MiddleCenter);
            row.valueText.transform.SetParent(rowObj.transform, false);
            SetWidth(row.valueText, 40f);

            // 加号按钮
            row.addButton = CreateButton("+", elementColors[index], 30f, 30f);
            row.addButton.transform.SetParent(rowObj.transform, false);
            int capturedIndex = index;
            row.addButton.onClick.AddListener(() => OnAddPointClicked(capturedIndex));

            elementRows.Add(row);
        }

        /// <summary>
        /// 创建五行相克关系图
        /// </summary>
        private void CreateCounterDiagram(Transform parent)
        {
            GameObject diagramObj = new GameObject("CounterDiagram");
            diagramObj.transform.SetParent(parent, false);

            HorizontalLayoutGroup diagramLayout = diagramObj.AddComponent<HorizontalLayoutGroup>();
            diagramLayout.padding = new RectOffset(5, 5, 5, 5);
            diagramLayout.spacing = 5f;
            diagramLayout.childAlignment = TextAnchor.MiddleCenter;
            diagramLayout.childControlWidth = false;
            diagramLayout.childControlHeight = false;

            // 相克关系文字：金克木、木克土、土克水、水克火、火克金
            string[] counterTexts = { "金>木", "木>土", "土>水", "水>火", "火>金" };
            Color[] counterColors =
            {
                new Color(0.85f, 0.85f, 0.9f),
                new Color(0.2f, 0.7f, 0.2f),
                new Color(0.7f, 0.5f, 0.2f),
                new Color(0.2f, 0.4f, 0.9f),
                new Color(0.9f, 0.3f, 0.1f)
            };

            for (int i = 0; i < counterTexts.Length; i++)
            {
                Text counterText = CreateText(counterTexts[i], 14, counterColors[i], TextAnchor.MiddleCenter);
                counterText.transform.SetParent(diagramObj.transform, false);
                SetWidth(counterText, 60f);
            }
        }

        /// <summary>
        /// 创建按钮行（确认/重置/关闭）
        /// </summary>
        private void CreateButtonRow(Transform parent)
        {
            GameObject btnRowObj = new GameObject("ButtonRow");
            btnRowObj.transform.SetParent(parent, false);

            HorizontalLayoutGroup btnLayout = btnRowObj.AddComponent<HorizontalLayoutGroup>();
            btnLayout.padding = new RectOffset(10, 10, 5, 5);
            btnLayout.spacing = 20f;
            btnLayout.childAlignment = TextAnchor.MiddleCenter;
            btnLayout.childControlWidth = false;
            btnLayout.childControlHeight = false;

            // 确认加点按钮
            confirmButton = CreateButton("确认加点", new Color(0.2f, 0.6f, 0.2f), 100f, 35f);
            confirmButton.transform.SetParent(btnRowObj.transform, false);
            confirmButton.onClick.AddListener(OnConfirmClicked);

            // 重置加点按钮
            resetButton = CreateButton("重置加点", new Color(0.6f, 0.3f, 0.1f), 100f, 35f);
            resetButton.transform.SetParent(btnRowObj.transform, false);
            resetButton.onClick.AddListener(OnResetClicked);

            // 关闭按钮
            closeButton = CreateButton("关闭", new Color(0.5f, 0.2f, 0.2f), 80f, 35f);
            closeButton.transform.SetParent(btnRowObj.transform, false);
            closeButton.onClick.AddListener(Close);
        }

        /// <summary>
        /// 打开/关闭五行界面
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
        /// 打开五行界面
        /// </summary>
        public void Open()
        {
            if (playerStats == null)
            {
                playerStats = FindObjectOfType<PlayerStats>();
            }

            isOpen = true;
            if (panelObj != null)
            {
                panelObj.SetActive(true);
            }
            if (mainCanvas != null)
            {
                mainCanvas.SetActive(true);
            }

            // 重置临时加点数据
            ResetTempPoints();
            RefreshUI();
        }

        /// <summary>
        /// 关闭五行界面
        /// </summary>
        public void Close()
        {
            isOpen = false;
            if (panelObj != null)
            {
                panelObj.SetActive(false);
            }
        }

        /// <summary>
        /// 刷新UI显示
        /// </summary>
        public void RefreshUI()
        {
            if (playerStats == null) return;

            // 更新可用属性点
            int availablePoints = playerStats.attributePoints - tempUsedPoints;
            if (pointsText != null)
            {
                pointsText.text = $"可用属性点: {availablePoints}";
                pointsText.color = availablePoints > 0 ? Color.yellow : Color.gray;
            }

            // 更新五行属性值
            FiveElementStats elements = playerStats.fiveElements;
            for (int i = 0; i < 5; i++)
            {
                if (i < elementRows.Count)
                {
                    int baseValue = elements.Get((FiveElement)i);
                    int addedValue = tempAddPoints[i];
                    int totalValue = baseValue + addedValue;

                    if (elementRows[i].valueText != null)
                    {
                        if (addedValue > 0)
                        {
                            elementRows[i].valueText.text = $"{baseValue} <color=green>+{addedValue}</color>";
                        }
                        else
                        {
                            elementRows[i].valueText.text = totalValue.ToString();
                        }
                    }

                    // 更新按钮状态
                    if (elementRows[i].addButton != null)
                    {
                        elementRows[i].addButton.interactable = availablePoints > 0;
                    }
                }
            }
        }

        /// <summary>
        /// 加号按钮点击事件
        /// </summary>
        private void OnAddPointClicked(int elementIndex)
        {
            if (playerStats == null) return;

            int availablePoints = playerStats.attributePoints - tempUsedPoints;
            if (availablePoints <= 0)
            {
                Debug.Log("[FiveElementUI] 没有可用的属性点");
                return;
            }

            tempAddPoints[elementIndex]++;
            tempUsedPoints++;

            RefreshUI();
        }

        /// <summary>
        /// 确认加点
        /// </summary>
        private void OnConfirmClicked()
        {
            if (playerStats == null) return;

            // 应用临时加点
            for (int i = 0; i < 5; i++)
            {
                if (tempAddPoints[i] > 0)
                {
                    playerStats.AddAttributePoint((FiveElement)i, tempAddPoints[i]);
                    Debug.Log($"[FiveElementUI] {elementNames[i]}属性 +{tempAddPoints[i]}");
                }
            }

            // 重置临时数据
            ResetTempPoints();
            RefreshUI();

            Debug.Log("[FiveElementUI] 属性加点已确认");
        }

        /// <summary>
        /// 重置加点
        /// </summary>
        private void OnResetClicked()
        {
            ResetTempPoints();
            RefreshUI();
            Debug.Log("[FiveElementUI] 加点已重置");
        }

        /// <summary>
        /// 重置临时加点数据
        /// </summary>
        private void ResetTempPoints()
        {
            for (int i = 0; i < tempAddPoints.Length; i++)
            {
                tempAddPoints[i] = 0;
            }
            tempUsedPoints = 0;
        }

        #region UI创建辅助方法

        /// <summary>
        /// 创建文本组件
        /// </summary>
        private Text CreateText(string content, int fontSize, Color color, TextAnchor alignment)
        {
            GameObject textObj = new GameObject("Text");
            Text text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = content;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;

            RectTransform rect = text.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200f, 30f);

            return text;
        }

        /// <summary>
        /// 创建按钮
        /// </summary>
        private Button CreateButton(string label, Color color, float width, float height)
        {
            GameObject btnObj = new GameObject("Button");
            Image btnImage = btnObj.AddComponent<Image>();
            btnImage.color = color;

            Button btn = btnObj.AddComponent<Button>();

            RectTransform rect = btnObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(width, height);

            // 按钮文字
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform, false);
            Text text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = label;
            text.fontSize = 16;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;

            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            // 颜色变化效果
            ColorBlock colors = btn.colors;
            colors.highlightedColor = new Color(
                Mathf.Min(1f, color.r + 0.2f),
                Mathf.Min(1f, color.g + 0.2f),
                Mathf.Min(1f, color.b + 0.2f)
            );
            colors.pressedColor = new Color(
                Mathf.Max(0f, color.r - 0.2f),
                Mathf.Max(0f, color.g - 0.2f),
                Mathf.Max(0f, color.b - 0.2f)
            );
            btn.colors = colors;

            return btn;
        }

        /// <summary>
        /// 创建分隔线
        /// </summary>
        private void CreateSeparator(Transform parent)
        {
            GameObject sepObj = new GameObject("Separator");
            sepObj.transform.SetParent(parent, false);

            Image sepImage = sepObj.AddComponent<Image>();
            sepImage.color = new Color(0.4f, 0.4f, 0.5f, 0.5f);

            RectTransform rect = sepObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(panelWidth - 60f, 2f);

            LayoutElement layoutElem = sepObj.AddComponent<LayoutElement>();
            layoutElem.preferredWidth = panelWidth - 60f;
            layoutElem.preferredHeight = 2f;
        }

        /// <summary>
        /// 设置UI元素宽度
        /// </summary>
        private void SetWidth(Component component, float width)
        {
            RectTransform rect = component.transform as RectTransform;
            if (rect != null)
            {
                rect.sizeDelta = new Vector2(width, rect.sizeDelta.y);
            }

            LayoutElement layout = component.GetComponent<LayoutElement>();
            if (layout == null)
            {
                layout = component.gameObject.AddComponent<LayoutElement>();
            }
            layout.preferredWidth = width;
            layout.minWidth = width;
        }

        #endregion
    }
}
