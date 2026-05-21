using UnityEngine;
using System.IO;

namespace DaotuGame.Systems
{
    /// <summary>
    /// 存档系统 - 本地 JSON 存档
    /// 保存玩家进度、任务状态、背包物品等
    /// </summary>
    public class SaveSystem : MonoBehaviour
    {
        [Header("存档配置")]
        public string saveFileName = "savegame.json"; // 存档文件名
        public string saveDirectory;                  // 存档目录（留空则使用默认）

        [Header("自动保存")]
        public bool autoSave = true;                  // 是否自动保存
        public float autoSaveInterval = 60f;          // 自动保存间隔（秒）

        // 存档数据
        private SaveData _currentSave;
        private float _autoSaveTimer = 0f;

        // 单例
        public static SaveSystem Instance { get; private set; }

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            // 设置存档目录
            if (string.IsNullOrEmpty(saveDirectory))
            {
                saveDirectory = Application.persistentDataPath + "/DaotuGame/Saves/";
            }

            // 确保目录存在
            if (!Directory.Exists(saveDirectory))
            {
                Directory.CreateDirectory(saveDirectory);
            }

            // 加载存档
            LoadGame();
        }

        protected void Update()
        {
            // 自动保存
            if (autoSave)
            {
                _autoSaveTimer += Time.deltaTime;
                if (_autoSaveTimer >= autoSaveInterval)
                {
                    SaveGame();
                    _autoSaveTimer = 0f;
                }
            }
        }

        #region 存档操作

        /// <summary>
        /// 保存游戏
        /// </summary>
        public void SaveGame()
        {
            if (_currentSave == null)
            {
                _currentSave = new SaveData();
            }

            // 收集当前游戏状态
            CollectGameData();

            // 序列化为 JSON
            string json = JsonUtility.ToJson(_currentSave, true);

            // 写入文件
            string filePath = saveDirectory + saveFileName;
            File.WriteAllText(filePath, json);

            Debug.Log($"[存档] 游戏已保存：{filePath}");
        }

        /// <summary>
        /// 加载游戏
        /// </summary>
        public void LoadGame()
        {
            string filePath = saveDirectory + saveFileName;

            if (!File.Exists(filePath))
            {
                Debug.Log("[存档] 未找到存档文件，创建新存档");
                _currentSave = new SaveData();
                InitializeNewGame();
                return;
            }

            // 读取文件
            string json = File.ReadAllText(filePath);

            // 反序列化 JSON
            _currentSave = JsonUtility.FromJson<SaveData>(json);

            Debug.Log($"[存档] 游戏已加载：{filePath}");

            // 应用存档数据
            ApplyGameData();
        }

        /// <summary>
        /// 删除存档
        /// </summary>
        public void DeleteSave()
        {
            string filePath = saveDirectory + saveFileName;
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Debug.Log("[存档] 存档已删除");
            }

            _currentSave = new SaveData();
            InitializeNewGame();
        }

        #endregion

        #region 数据收集

        /// <summary>
        /// 收集当前游戏数据
        /// </summary>
        private void CollectGameData()
        {
            // 玩家数据
            var playerStats = FindObjectOfType<DaotuGame.Player.PlayerStats>();
            if (playerStats != null)
            {
                _currentSave.playerLevel = playerStats.level;
                _currentSave.playerExp = playerStats.currentExp;
                _currentSave.playerHealth = playerStats.currentHealth;
                _currentSave.playerMaxHealth = playerStats.maxHealth;
                _currentSave.attributePoints = playerStats.attributePoints;
                _currentSave.fiveElements = playerStats.fiveElements;
            }

            // 玩家位置
            var player = FindObjectOfType<DaotuGame.Player.PlayerController>();
            if (player != null)
            {
                _currentSave.playerPosition = player.transform.position;
                _currentSave.currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            }

            // 任务进度
            var questManager = FindObjectOfType<DaotuGame.Quest.QuestManager>();
            if (questManager != null)
            {
                _currentSave.completedQuestIds = questManager.GetCompletedQuestIds();
                
                if (questManager.currentQuest != null)
                {
                    _currentSave.currentQuestId = questManager.currentQuest.questId;
                    _currentSave.currentQuestProgress = questManager.GetCurrentProgressDisplay();
                }
                else
                {
                    _currentSave.currentQuestId = "";
                    _currentSave.currentQuestProgress = 0;
                }
            }

            // 背包物品
            var inventory = FindObjectOfType<DaotuGame.Player.PlayerInventory>();
            if (inventory != null)
            {
                _currentSave.inventoryItems = new System.Collections.Generic.List<InventoryItemData>();
                foreach (var slot in inventory.items)
                {
                    if (slot.itemData != null)
                    {
                        _currentSave.inventoryItems.Add(new InventoryItemData
                        {
                            itemId = slot.itemData.itemId,
                            count = slot.count
                        });
                    }
                }

                // 装备
                _currentSave.equippedItems = new System.Collections.Generic.Dictionary<string, string>();
                foreach (var slot in inventory.equippedItems)
                {
                    if (slot.Value != null)
                    {
                        _currentSave.equippedItems[slot.Key.ToString()] = slot.Value.itemId;
                    }
                }
            }

            // 游戏统计
            _currentSave.totalPlayTime += Time.deltaTime;
        }

        /// <summary>
        /// 应用存档数据
        /// </summary>
        private void ApplyGameData()
        {
            // 玩家数据
            var playerStats = FindObjectOfType<DaotuGame.Player.PlayerStats>();
            if (playerStats != null)
            {
                playerStats.level = _currentSave.playerLevel;
                playerStats.currentExp = _currentSave.playerExp;
                playerStats.currentHealth = _currentSave.playerHealth;
                playerStats.maxHealth = _currentSave.playerMaxHealth;
                playerStats.attributePoints = _currentSave.attributePoints;
                playerStats.fiveElements = _currentSave.fiveElements;
            }

            // 玩家位置
            var player = FindObjectOfType<DaotuGame.Player.PlayerController>();
            if (player != null && !string.IsNullOrEmpty(_currentSave.currentSceneName))
            {
                // TODO: 加载场景
                player.transform.position = _currentSave.playerPosition;
            }

            // 任务进度
            var questManager = FindObjectOfType<DaotuGame.Quest.QuestManager>();
            if (questManager != null)
            {
                questManager.LoadCompletedQuestIds(_currentSave.completedQuestIds);
                
                // TODO: 恢复当前任务
                if (!string.IsNullOrEmpty(_currentSave.currentQuestId))
                {
                    // 需要根据 ID 查找任务数据并恢复
                }
            }

            // 背包物品
            var inventory = FindObjectOfType<DaotuGame.Player.PlayerInventory>();
            if (inventory != null && _currentSave.inventoryItems != null)
            {
                // TODO: 恢复背包物品
            }

            Debug.Log("[存档] 游戏数据已应用");
        }

        /// <summary>
        /// 初始化新游戏
        /// </summary>
        private void InitializeNewGame()
        {
            _currentSave = new SaveData
            {
                playerLevel = 1,
                playerExp = 0,
                playerHealth = 100,
                playerMaxHealth = 100,
                attributePoints = 0,
                currentSceneName = "Scene_Village",
                playerPosition = new Vector3(0, 0, 0)
            };

            Debug.Log("[存档] 新游戏已初始化");
        }

        #endregion

        #region 手动保存点

        /// <summary>
        /// 手动保存（玩家触发）
        /// </summary>
        public void ManualSave()
        {
            SaveGame();
            Debug.Log("[存档] 手动保存成功");
        }

        /// <summary>
        /// 快速保存（快捷键）
        /// </summary>
        public void QuickSave()
        {
            saveFileName = "quicksave.json";
            SaveGame();
            saveFileName = "savegame.json";
        }

        /// <summary>
        /// 快速加载
        /// </summary>
        public void QuickLoad()
        {
            saveFileName = "quicksave.json";
            LoadGame();
            saveFileName = "savegame.json";
        }

        #endregion
    }

    #region 存档数据结构

    /// <summary>
    /// 存档数据
    /// </summary>
    [System.Serializable]
    public class SaveData
    {
        // 玩家数据
        public int playerLevel = 1;
        public int playerExp = 0;
        public int playerHealth = 100;
        public int playerMaxHealth = 100;
        public int attributePoints = 0;
        public DaotuGame.Stats.FiveElementStats fiveElements;

        // 玩家位置
        public string currentSceneName = "";
        public Vector3 playerPosition;

        // 任务进度
        public string currentQuestId = "";
        public int currentQuestProgress = 0;
        public System.Collections.Generic.List<string> completedQuestIds;

        // 背包物品
        public System.Collections.Generic.List<InventoryItemData> inventoryItems;
        public System.Collections.Generic.Dictionary<string, string> equippedItems;

        // 游戏统计
        public float totalPlayTime = 0f;
        public int totalKills = 0;
        public int totalDeaths = 0;

        public SaveData()
        {
            completedQuestIds = new System.Collections.Generic.List<string>();
            inventoryItems = new System.Collections.Generic.List<InventoryItemData>();
            equippedItems = new System.Collections.Generic.Dictionary<string, string>();
            fiveElements = new DaotuGame.Stats.FiveElementStats();
        }
    }

    /// <summary>
    /// 背包物品数据（用于存档）
    /// </summary>
    [System.Serializable]
    public class InventoryItemData
    {
        public string itemId;
        public int count;
    }

    #endregion
}
