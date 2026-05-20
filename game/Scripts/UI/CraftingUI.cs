using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Systems;
using DaotuGame.Items;
using DaotuGame.Player;

namespace DaotuGame.UI
{
    /// <summary>
    /// 制作界面 - 显示可用配方列表，点击查看材料需求，执行制作
    /// 自动创建Canvas UI，与CraftingSystem配合使用
    /// </summary>
    public class CraftingUI : MonoBehaviour
    {
        [Header("引用")]
        public CraftingSystem craftingSystem;

        // UI元素引用
        private Canvas _canvas;
        private GameObject _panel;
        private GameObject _recipeListContent;
        private GameObject _detailPanel;
        private Text _detailRecipeName;
        private Text _detailResultText;
        private GameObject _ingredientListContent;
        private Button _craftButton;
        private Text _craftButtonText;
        private GameObject _resultTooltip;

        // 配方按钮列表
        private List<GameObject> _recipeButtons = new List<GameObject>();
        private CraftingRecipe _selectedRecipe;

        // 提示消息计时器
        private float _tooltipTimer = 0f;
        private const float TOOLTIP_DURATION = 2f;

        protected void Awake()
        {
            CreateUI();
        }

        protected void Start()
        {
            if (craftingSystem == null)
            {
                craftingSystem = CraftingSystem.Instance;
            }

            // 监听制作成功事件
            if (craftingSystem != null)
            {
                craftingSystem.OnCraftSuccess.AddListener(OnCraftSuccess);
            }
        }

        protected void Update()
        {
            // 更新提示消息计时器
            if (_tooltipTimer > 0f)
            {
                _tooltipTimer -= Time.deltaTime;
                if (_tooltipTimer <= 0f && _resultTooltip != null)
                {
                    _resultTooltip.SetActive(false);
                }
            }

            // ESC关闭
            if (Input.GetKeyDown(KeyCode.Escape) && _panel != null && _panel.activeSelf)
            {
                Hide();
            }
        }

        /// <summary>
        /// 自动创建完整的制作界面UI
        /// </summary>
        private void CreateUI()
        {
            // 获取或创建Canvas
            _canvas = FindObjectOfType<Canvas>();
            if (_canvas == null)
            {
                GameObject canvasObj = new GameObject("UI Canvas");
                _canvas = canvasObj.AddComponent<Canvas>();
                _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<CanvasScaler>();
                canvasObj.AddComponent<GraphicRaycaster>();
            }

            // 创建主面板
            _panel = new GameObject("Crafting Panel");
            _panel.transform.SetParent(_canvas.transform, false);
            RectTransform panelRect = _panel.AddComponent<RectTransform>();
            panelRect.sizeDelta = new Vector2(550f, 450f);
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            Image panelImg = _panel.AddComponent<Image>();
            panelImg.color = new Color(0.08f, 0.08f, 0.12f, 0.95f);

            // 标题栏
            CreateTitleBar(_panel.transform);

            // 左侧：配方列表
            CreateRecipeList(_panel.transform);

            // 右侧：配方详情
            CreateDetailPanel(_panel.transform);

            // 制作成功提示
            CreateResultTooltip(_panel.transform);

            // 初始隐藏
            _panel.SetActive(false);
        }

        /// <summary>
        /// 创建标题栏
        /// </summary>
        private void CreateTitleBar(Transform parent)
        {
            // 标题栏背景
            GameObject titleBg = new GameObject("Title Bar");
            titleBg.transform.SetParent(parent, false);
            RectTransform titleBgRect = titleBg.AddComponent<RectTransform>();
            titleBgRect.anchorMin = new Vector2(0f, 1f);
            titleBgRect.anchorMax = new Vector2(1f, 1f);
            titleBgRect.sizeDelta = new Vector2(0f, 40f);
            titleBgRect.pivot = new Vector2(0.5f, 1f);
            Image titleBgImg = titleBg.AddComponent<Image>();
            titleBgImg.color = new Color(0.12f, 0.12f, 0.18f, 1f);

            // 标题文字
            GameObject titleObj = new GameObject("Title Text");
            titleObj.transform.SetParent(titleBg.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 0f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.sizeDelta = new Vector2(-60f, 0f);
            titleRect.pivot = new Vector2(0f, 0.5f);
            titleRect.anchoredPosition = new Vector2(10f, 0f);
            Text titleText = titleObj.AddComponent<Text>();
            titleText.text = "制作";
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleText.fontSize = 20;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = new Color(1f, 0.95f, 0.7f);
            titleText.alignment = TextAnchor.MiddleLeft;

            // 关闭按钮
            GameObject closeBtnObj = new GameObject("Close Button");
            closeBtnObj.transform.SetParent(titleBg.transform, false);
            RectTransform closeBtnRect = closeBtnObj.AddComponent<RectTransform>();
            closeBtnRect.sizeDelta = new Vector2(30f, 30f);
            closeBtnRect.anchorMin = new Vector2(1f, 0.5f);
            closeBtnRect.anchorMax = new Vector2(1f, 0.5f);
            closeBtnRect.pivot = new Vector2(1f, 0.5f);
            closeBtnRect.anchoredPosition = new Vector2(-5f, 0f);
            Image closeBtnImg = closeBtnObj.AddComponent<Image>();
            closeBtnImg.color = new Color(0.8f, 0.2f, 0.2f);
            Button closeBtn = closeBtnObj.AddComponent<Button>();
            Text closeBtnText = new GameObject("Text").AddComponent<Text>();
            closeBtnText.transform.SetParent(closeBtnObj.transform, false);
            RectTransform closeTextRect = closeBtnText.GetComponent<RectTransform>();
            closeTextRect.anchorMin = Vector2.zero;
            closeTextRect.anchorMax = Vector2.one;
            closeTextRect.sizeDelta = Vector2.zero;
            closeBtnText.text = "X";
            closeBtnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            closeBtnText.fontSize = 16;
            closeBtnText.fontStyle = FontStyle.Bold;
            closeBtnText.color = Color.white;
            closeBtnText.alignment = TextAnchor.MiddleCenter;
            closeBtn.onClick.AddListener(() => Hide());
        }

        /// <summary>
        /// 创建左侧配方列表
        /// </summary>
        private void CreateRecipeList(Transform parent)
        {
            // 列表背景
            GameObject listBg = new GameObject("Recipe List BG");
            listBg.transform.SetParent(parent, false);
            RectTransform listBgRect = listBg.AddComponent<RectTransform>();
            listBgRect.anchorMin = new Vector2(0f, 0f);
            listBgRect.anchorMax = new Vector2(0.45f, 1f);
            listBgRect.sizeDelta = new Vector2(-10f, -50f);
            listBgRect.pivot = new Vector2(0f, 0f);
            listBgRect.anchoredPosition = new Vector2(5f, -45f);
            Image listBgImg = listBg.AddComponent<Image>();
            listBgImg.color = new Color(0.06f, 0.06f, 0.1f, 0.8f);

            // 列表标题
            GameObject listTitle = new GameObject("List Title");
            listTitle.transform.SetParent(listBg.transform, false);
            RectTransform listTitleRect = listTitle.AddComponent<RectTransform>();
            listTitleRect.anchorMin = new Vector2(0f, 1f);
            listTitleRect.anchorMax = new Vector2(1f, 1f);
            listTitleRect.sizeDelta = new Vector2(0f, 30f);
            listTitleRect.pivot = new Vector2(0.5f, 1f);
            Text listTitleText = listTitle.AddComponent<Text>();
            listTitleText.text = "可用配方";
            listTitleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            listTitleText.fontSize = 14;
            listTitleText.fontStyle = FontStyle.Bold;
            listTitleText.color = new Color(0.8f, 0.8f, 0.7f);
            listTitleText.alignment = TextAnchor.MiddleCenter;

            // 配方列表内容区域
            _recipeListContent = new GameObject("Recipe List Content");
            _recipeListContent.transform.SetParent(listBg.transform, false);
            RectTransform contentRect = _recipeListContent.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 0f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.sizeDelta = new Vector2(-10f, -35f);
            contentRect.pivot = new Vector2(0.5f, 0.5f);
            contentRect.anchoredPosition = new Vector2(0f, -17f);
        }

        /// <summary>
        /// 创建右侧配方详情面板
        /// </summary>
        private void CreateDetailPanel(Transform parent)
        {
            // 详情背景
            _detailPanel = new GameObject("Detail Panel");
            _detailPanel.transform.SetParent(parent, false);
            RectTransform detailRect = _detailPanel.AddComponent<RectTransform>();
            detailRect.anchorMin = new Vector2(0.45f, 0f);
            detailRect.anchorMax = new Vector2(1f, 1f);
            detailRect.sizeDelta = new Vector2(-10f, -50f);
            detailRect.pivot = new Vector2(1f, 0f);
            detailRect.anchoredPosition = new Vector2(-5f, -45f);
            Image detailImg = _detailPanel.AddComponent<Image>();
            detailImg.color = new Color(0.06f, 0.06f, 0.1f, 0.8f);

            // 配方名称
            GameObject nameObj = new GameObject("Recipe Name");
            nameObj.transform.SetParent(_detailPanel.transform, false);
            RectTransform nameRect = nameObj.AddComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0f, 1f);
            nameRect.anchorMax = new Vector2(1f, 1f);
            nameRect.sizeDelta = new Vector2(0f, 35f);
            nameRect.pivot = new Vector2(0.5f, 1f);
            _detailRecipeName = nameObj.AddComponent<Text>();
            _detailRecipeName.text = "选择一个配方";
            _detailRecipeName.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _detailRecipeName.fontSize = 16;
            _detailRecipeName.fontStyle = FontStyle.Bold;
            _detailRecipeName.color = new Color(1f, 0.95f, 0.7f);
            _detailRecipeName.alignment = TextAnchor.MiddleCenter;

            // 成品信息
            GameObject resultObj = new GameObject("Result Info");
            resultObj.transform.SetParent(_detailPanel.transform, false);
            RectTransform resultRect = resultObj.AddComponent<RectTransform>();
            resultRect.anchorMin = new Vector2(0f, 1f);
            resultRect.anchorMax = new Vector2(1f, 1f);
            resultRect.sizeDelta = new Vector2(-20f, 25f);
            resultRect.pivot = new Vector2(0.5f, 1f);
            resultRect.anchoredPosition = new Vector2(0f, -40f);
            _detailResultText = resultObj.AddComponent<Text>();
            _detailResultText.text = "";
            _detailResultText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _detailResultText.fontSize = 13;
            _detailResultText.color = new Color(0.7f, 0.9f, 0.7f);
            _detailResultText.alignment = TextAnchor.MiddleCenter;

            // 材料标题
            GameObject matTitleObj = new GameObject("Material Title");
            matTitleObj.transform.SetParent(_detailPanel.transform, false);
            RectTransform matTitleRect = matTitleObj.AddComponent<RectTransform>();
            matTitleRect.anchorMin = new Vector2(0f, 1f);
            matTitleRect.anchorMax = new Vector2(1f, 1f);
            matTitleRect.sizeDelta = new Vector2(0f, 25f);
            matTitleRect.pivot = new Vector2(0.5f, 1f);
            matTitleRect.anchoredPosition = new Vector2(0f, -70f);
            Text matTitleText = matTitleObj.AddComponent<Text>();
            matTitleText.text = "所需材料";
            matTitleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            matTitleText.fontSize = 13;
            matTitleText.fontStyle = FontStyle.Bold;
            matTitleText.color = new Color(0.8f, 0.8f, 0.7f);
            matTitleText.alignment = TextAnchor.MiddleCenter;

            // 材料列表内容
            _ingredientListContent = new GameObject("Ingredient List");
            _ingredientListContent.transform.SetParent(_detailPanel.transform, false);
            RectTransform ingRect = _ingredientListContent.AddComponent<RectTransform>();
            ingRect.anchorMin = new Vector2(0f, 0f);
            ingRect.anchorMax = new Vector2(1f, 1f);
            ingRect.sizeDelta = new Vector2(-20f, -170f);
            ingRect.pivot = new Vector2(0.5f, 0.5f);
            ingRect.anchoredPosition = new Vector2(0f, -55f);

            // 制作按钮
            GameObject craftBtnObj = new GameObject("Craft Button");
            craftBtnObj.transform.SetParent(_detailPanel.transform, false);
            RectTransform craftBtnRect = craftBtnObj.AddComponent<RectTransform>();
            craftBtnRect.sizeDelta = new Vector2(180f, 40f);
            craftBtnRect.anchorMin = new Vector2(0.5f, 0f);
            craftBtnRect.anchorMax = new Vector2(0.5f, 0f);
            craftBtnRect.pivot = new Vector2(0.5f, 0f);
            craftBtnRect.anchoredPosition = new Vector2(0f, 10f);
            Image craftBtnImg = craftBtnObj.AddComponent<Image>();
            craftBtnImg.color = new Color(0.2f, 0.5f, 0.2f, 0.9f);
            _craftButton = craftBtnObj.AddComponent<Button>();
            _craftButtonText = new GameObject("Text").AddComponent<Text>();
            _craftButtonText.transform.SetParent(craftBtnObj.transform, false);
            RectTransform craftTextRect = _craftButtonText.GetComponent<RectTransform>();
            craftTextRect.anchorMin = Vector2.zero;
            craftTextRect.anchorMax = Vector2.one;
            craftTextRect.sizeDelta = Vector2.zero;
            _craftButtonText.text = "制作";
            _craftButtonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _craftButtonText.fontSize = 16;
            _craftButtonText.fontStyle = FontStyle.Bold;
            _craftButtonText.color = Color.white;
            _craftButtonText.alignment = TextAnchor.MiddleCenter;
            _craftButton.onClick.AddListener(OnCraftButtonClick);
        }

        /// <summary>
        /// 创建制作成功提示
        /// </summary>
        private void CreateResultTooltip(Transform parent)
        {
            _resultTooltip = new GameObject("Result Tooltip");
            _resultTooltip.transform.SetParent(parent.transform, false);
            RectTransform tooltipRect = _resultTooltip.AddComponent<RectTransform>();
            tooltipRect.sizeDelta = new Vector2(300f, 50f);
            tooltipRect.anchorMin = new Vector2(0.5f, 0.5f);
            tooltipRect.anchorMax = new Vector2(0.5f, 0.5f);
            tooltipRect.pivot = new Vector2(0.5f, 0.5f);
            tooltipRect.anchoredPosition = new Vector2(0f, 80f);
            Image tooltipImg = _resultTooltip.AddComponent<Image>();
            tooltipImg.color = new Color(0.1f, 0.3f, 0.1f, 0.9f);
            Text tooltipText = new GameObject("Text").AddComponent<Text>();
            tooltipText.transform.SetParent(_resultTooltip.transform, false);
            RectTransform tooltipTextRect = tooltipText.GetComponent<RectTransform>();
            tooltipTextRect.anchorMin = Vector2.zero;
            tooltipTextRect.anchorMax = Vector2.one;
            tooltipTextRect.sizeDelta = new Vector2(-10f, -10f);
            tooltipText.text = "";
            tooltipText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tooltipText.fontSize = 15;
            tooltipText.fontStyle = FontStyle.Bold;
            tooltipText.color = new Color(0.5f, 1.0f, 0.5f);
            tooltipText.alignment = TextAnchor.MiddleCenter;
            tooltipText.name = "TooltipText";

            _resultTooltip.SetActive(false);
        }

        /// <summary>
        /// 显示制作界面
        /// </summary>
        public void Show()
        {
            if (_panel == null) return;

            _panel.SetActive(true);
            RefreshRecipeList();

            Debug.Log("制作界面已打开");
        }

        /// <summary>
        /// 隐藏制作界面
        /// </summary>
        public void Hide()
        {
            if (_panel == null) return;

            _panel.SetActive(false);
            _selectedRecipe = null;

            Debug.Log("制作界面已关闭");
        }

        /// <summary>
        /// 刷新配方列表
        /// </summary>
        private void RefreshRecipeList()
        {
            // 清除旧按钮
            foreach (var btn in _recipeButtons)
            {
                if (btn != null) Destroy(btn);
            }
            _recipeButtons.Clear();

            if (craftingSystem == null) return;

            float yOffset = 0f;
            float buttonHeight = 45f;
            float buttonPadding = 5f;

            for (int i = 0; i < craftingSystem.recipes.Count; i++)
            {
                CraftingRecipe recipe = craftingSystem.recipes[i];
                int index = i; // 闭包捕获

                // 配方按钮
                GameObject btnObj = new GameObject($"RecipeBtn_{i}");
                btnObj.transform.SetParent(_recipeListContent.transform, false);

                RectTransform btnRect = btnObj.AddComponent<RectTransform>();
                btnRect.sizeDelta = new Vector2(-10f, buttonHeight);
                btnRect.pivot = new Vector2(0.5f, 1f);
                btnRect.anchoredPosition = new Vector2(0f, -yOffset);

                Image btnImg = btnObj.AddComponent<Image>();
                btnImg.color = new Color(0.15f, 0.15f, 0.2f, 0.8f);

                Button btn = btnObj.AddComponent<Button>();
                int capturedIndex = i;
                btn.onClick.AddListener(() => SelectRecipe(capturedIndex));

                // 配方名称文字
                GameObject textObj = new GameObject("Text");
                textObj.transform.SetParent(btnObj.transform, false);
                RectTransform textRect = textObj.AddComponent<RectTransform>();
                textRect.anchorMin = new Vector2(0f, 0f);
                textRect.anchorMax = new Vector2(1f, 1f);
                textRect.sizeDelta = new Vector2(-20f, 0f);
                textRect.pivot = new Vector2(0f, 0.5f);
                textRect.anchoredPosition = new Vector2(10f, 0f);
                Text btnText = textObj.AddComponent<Text>();
                btnText.text = recipe.recipeName;
                btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                btnText.fontSize = 14;
                btnText.color = Color.white;
                btnText.alignment = TextAnchor.MiddleLeft;

                // 经验标签
                GameObject expObj = new GameObject("Exp Tag");
                expObj.transform.SetParent(btnObj.transform, false);
                RectTransform expRect = expObj.AddComponent<RectTransform>();
                expRect.sizeDelta = new Vector2(60f, 18f);
                expRect.anchorMin = new Vector2(1f, 0.5f);
                expRect.anchorMax = new Vector2(1f, 0.5f);
                expRect.pivot = new Vector2(1f, 0.5f);
                expRect.anchoredPosition = new Vector2(-5f, 0f);
                Image expImg = expObj.AddComponent<Image>();
                expImg.color = new Color(0.2f, 0.2f, 0.4f, 0.8f);
                Text expText = new GameObject("Text").AddComponent<Text>();
                expText.transform.SetParent(expObj.transform, false);
                RectTransform expTextRect = expText.GetComponent<RectTransform>();
                expTextRect.anchorMin = Vector2.zero;
                expTextRect.anchorMax = Vector2.one;
                expTextRect.sizeDelta = Vector2.zero;
                expText.text = $"+{recipe.craftExp}EXP";
                expText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                expText.fontSize = 10;
                expText.color = new Color(0.8f, 0.8f, 1.0f);
                expText.alignment = TextAnchor.MiddleCenter;

                _recipeButtons.Add(btnObj);
                yOffset += buttonHeight + buttonPadding;
            }
        }

        /// <summary>
        /// 选择配方
        /// </summary>
        private void SelectRecipe(int index)
        {
            if (craftingSystem == null || index < 0 || index >= craftingSystem.recipes.Count) return;

            _selectedRecipe = craftingSystem.recipes[index];

            // 更新详情面板
            UpdateDetailPanel();

            // 更新按钮高亮
            UpdateButtonHighlight(index);

            Debug.Log($"选择配方：{_selectedRecipe.recipeName}");
        }

        /// <summary>
        /// 更新详情面板
        /// </summary>
        private void UpdateDetailPanel()
        {
            if (_selectedRecipe == null) return;

            // 更新配方名称
            if (_detailRecipeName != null)
            {
                _detailRecipeName.text = _selectedRecipe.recipeName;
            }

            // 更新成品信息
            if (_detailResultText != null)
            {
                string resultInfo = $"成品：{_selectedRecipe.resultItem?.itemName ?? "未知"} x{_selectedRecipe.resultCount}";
                _detailResultText.text = resultInfo;
            }

            // 清除旧材料列表
            for (int i = _ingredientListContent.transform.childCount - 1; i >= 0; i--)
            {
                Destroy(_ingredientListContent.transform.GetChild(i).gameObject);
            }

            // 获取玩家背包
            var inventory = FindObjectOfType<PlayerInventory>();

            // 创建材料列表项
            float yOffset = 0f;
            float itemHeight = 35f;

            foreach (var ingredient in _selectedRecipe.ingredients)
            {
                int currentCount = 0;
                if (craftingSystem != null && inventory != null)
                {
                    currentCount = craftingSystem.GetMaterialCount(ingredient.itemId, inventory);
                }

                bool hasEnough = currentCount >= ingredient.requiredCount;

                // 材料行背景
                GameObject rowObj = new GameObject($"Ingredient_{ingredient.itemId}");
                rowObj.transform.SetParent(_ingredientListContent.transform, false);
                RectTransform rowRect = rowObj.AddComponent<RectTransform>();
                rowRect.sizeDelta = new Vector2(-10f, itemHeight);
                rowRect.pivot = new Vector2(0.5f, 1f);
                rowRect.anchoredPosition = new Vector2(0f, -yOffset);
                Image rowImg = rowObj.AddComponent<Image>();
                rowImg.color = new Color(0.1f, 0.1f, 0.15f, 0.6f);

                // 材料名称
                GameObject nameObj = new GameObject("Name");
                nameObj.transform.SetParent(rowObj.transform, false);
                RectTransform nameRect = nameObj.AddComponent<RectTransform>();
                nameRect.anchorMin = new Vector2(0f, 0f);
                nameRect.anchorMax = new Vector2(0.6f, 1f);
                nameRect.sizeDelta = Vector2.zero;
                nameRect.pivot = new Vector2(0f, 0.5f);
                nameRect.anchoredPosition = new Vector2(10f, 0f);
                Text nameText = nameObj.AddComponent<Text>();
                nameText.text = ingredient.itemName;
                nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                nameText.fontSize = 13;
                nameText.color = hasEnough ? new Color(0.4f, 0.9f, 0.4f) : new Color(0.9f, 0.3f, 0.3f);
                nameText.alignment = TextAnchor.MiddleLeft;

                // 材料数量
                GameObject countObj = new GameObject("Count");
                countObj.transform.SetParent(rowObj.transform, false);
                RectTransform countRect = countObj.AddComponent<RectTransform>();
                countRect.anchorMin = new Vector2(0.6f, 0f);
                countRect.anchorMax = new Vector2(1f, 1f);
                countRect.sizeDelta = Vector2.zero;
                countRect.pivot = new Vector2(1f, 0.5f);
                countRect.anchoredPosition = new Vector2(-10f, 0f);
                Text countText = countObj.AddComponent<Text>();
                countText.text = $"{currentCount}/{ingredient.requiredCount}";
                countText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                countText.fontSize = 13;
                countText.fontStyle = FontStyle.Bold;
                countText.color = hasEnough ? new Color(0.4f, 0.9f, 0.4f) : new Color(0.9f, 0.3f, 0.3f);
                countText.alignment = TextAnchor.MiddleRight;

                yOffset += itemHeight;
            }

            // 更新制作按钮状态
            UpdateCraftButton();
        }

        /// <summary>
        /// 更新制作按钮状态
        /// </summary>
        private void UpdateCraftButton()
        {
            if (_craftButton == null || _craftButtonText == null) return;
            if (_selectedRecipe == null) return;

            var inventory = FindObjectOfType<PlayerInventory>();
            bool canCraft = craftingSystem != null && craftingSystem.CanCraft(_selectedRecipe, inventory);

            Image btnImg = _craftButton.GetComponent<Image>();
            if (btnImg != null)
            {
                btnImg.color = canCraft
                    ? new Color(0.2f, 0.5f, 0.2f, 0.9f)
                    : new Color(0.3f, 0.15f, 0.15f, 0.9f);
            }

            _craftButtonText.text = canCraft ? "制作" : "材料不足";
            _craftButton.interactable = canCraft;
        }

        /// <summary>
        /// 更新按钮高亮
        /// </summary>
        private void UpdateButtonHighlight(int selectedIndex)
        {
            for (int i = 0; i < _recipeButtons.Count; i++)
            {
                if (_recipeButtons[i] == null) continue;

                Image img = _recipeButtons[i].GetComponent<Image>();
                if (img != null)
                {
                    img.color = i == selectedIndex
                        ? new Color(0.25f, 0.35f, 0.2f, 0.9f)
                        : new Color(0.15f, 0.15f, 0.2f, 0.8f);
                }
            }
        }

        /// <summary>
        /// 点击制作按钮
        /// </summary>
        private void OnCraftButtonClick()
        {
            if (_selectedRecipe == null || craftingSystem == null) return;

            var inventory = FindObjectOfType<PlayerInventory>();
            if (inventory == null)
            {
                Debug.LogWarning("未找到玩家背包");
                return;
            }

            craftingSystem.Craft(_selectedRecipe, inventory);

            // 刷新详情面板
            UpdateDetailPanel();
        }

        /// <summary>
        /// 制作成功回调
        /// </summary>
        private void OnCraftSuccess(CraftingRecipe recipe)
        {
            if (_resultTooltip == null) return;

            Text tooltipText = _resultTooltip.transform.Find("TooltipText")?.GetComponent<Text>();
            if (tooltipText != null)
            {
                tooltipText.text = $"制作成功！获得 {recipe.resultItem?.itemName ?? recipe.recipeName} x{recipe.resultCount}";
            }

            _resultTooltip.SetActive(true);
            _tooltipTimer = TOOLTIP_DURATION;
        }
    }
}
