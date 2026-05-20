using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using DaotuGame.Player;
using DaotuGame.Items;
using DaotuGame.Quest;

namespace DaotuGame.Systems
{
    /// <summary>
    /// 存档数据 - 保存游戏的所有关键数据
    /// </summary>
    [Serializable]
    public class SaveData
    {
        [Header("玩家等级")]
        public int playerLevel = 1;              // 玩家等级
        public int playerExp = 0;                // 玩家当前经验值
        public int expToNextLevel = 100;         // 升级所需经验值

        [Header("玩家生命")]
        public int currentHealth = 100;          // 当前生命值
        public int maxHealth = 100;              // 最大生命值

        [Header("五行属性")]
        public int metal = 0;                    // 金属性值
        public int wood = 0;                     // 木属性值
        public int water = 0;                    // 水属性值
        public int fire = 0;                     // 火属性值
        public int earth = 0;                    // 土属性值
        public int attributePoints = 0;          // 未分配的属性点

        [Header("战斗属性")]
        public int baseAttack = 10;              // 基础攻击力
        public int physicalAttack;               // 物理攻击
        public int magicAttack;                  // 法术攻击
        public int defense;                      // 防御
        public int controlPower;                 // 控制力
        public int healPower;                    // 治疗力

        [Header("境界")]
        public int realm = 1;                    // 当前境界
        public int[] realmAttributeRequirements; // 境界属性需求

        [Header("背包物品")]
        public List<InventorySaveItem> inventoryItems = new List<InventorySaveItem>(); // 背包物品列表

        [Header("任务数据")]
        public List<string> completedQuests = new List<string>(); // 已完成的任务ID列表
        public string currentQuestId = "";       // 当前任务ID
        public int questKillCount = 0;           // 当前任务击杀计数
        public int questCollectCount = 0;        // 当前任务收集计数

        [Header("当前位置")]
        public float playerPosX = 0f;            // 玩家X坐标
        public float playerPosY = 0f;            // 玩家Y坐标
        public string currentRegion = "";        // 当前所在区域/场景名称

        [Header("教程状态")]
        public bool tutorialCompleted = false;   // 教程是否已完成
        public int tutorialStepIndex = 0;        // 教程当前步骤索引

        [Header("存档信息")]
        public string saveTime = "";             // 存档时间
        public int saveVersion = 1;              // 存档版本号
    }

    /// <summary>
    /// 存档系统 - 负责游戏的保存、加载和删除
    /// 支持自动保存（每60秒）和手动保存
    /// 绑定 PlayerStats, PlayerInventory, QuestManager
    /// </summary>
    public class SaveSystem : MonoBehaviour
    {
        public static SaveSystem Instance { get; private set; }

        // 存档文件名
        private const string SAVE_FILE_NAME = "save.json";
        private const string AUTO_SAVE_FILE_NAME = "autosave.json";

        // 自动保存间隔（秒）
        [Header("自动保存设置")]
        public float autoSaveInterval = 60f;
        public bool enableAutoSave = true;

        // 自动保存计时器
        private float _autoSaveTimer = 0f;

        // 缓存引用
        private PlayerStats _playerStats;
        private PlayerInventory _playerInventory;
        private QuestManager _questManager;

        // 事件
        public event Action OnGameSaved;
        public event Action OnGameLoaded;
        public event Action<bool> OnSaveFailed;

        /// <summary>
        /// 获取存档文件的完整路径
        /// </summary>
        public static string SaveFilePath
        {
            get { return Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME); }
        }

        /// <summary>
        /// 获取自动存档文件的完整路径
        /// </summary>
        public static string AutoSaveFilePath
        {
            get { return Path.Combine(Application.persistentDataPath, AUTO_SAVE_FILE_NAME); }
        }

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
            // 绑定各系统引用
            BindReferences();
        }

        protected void Update()
        {
            // 自动保存计时
            if (enableAutoSave)
            {
                _autoSaveTimer += Time.deltaTime;
                if (_autoSaveTimer >= autoSaveInterval)
                {
                    _autoSaveTimer = 0f;
                    AutoSave();
                }
            }
        }

        /// <summary>
        /// 绑定 PlayerStats, PlayerInventory, QuestManager 引用
        /// </summary>
        public void BindReferences()
        {
            // 绑定 PlayerStats
            _playerStats = FindObjectOfType<PlayerStats>();
            if (_playerStats == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    _playerStats = player.GetComponent<PlayerStats>();
                }
            }

            // 绑定 PlayerInventory
            _playerInventory = FindObjectOfType<PlayerInventory>();
            if (_playerInventory == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    _playerInventory = player.GetComponent<PlayerInventory>();
                }
            }

            // 绑定 QuestManager（单例）
            _questManager = QuestManager.Instance;

            Debug.Log("SaveSystem 引用绑定完成：" +
                $"PlayerStats={(_playerStats != null)}, " +
                $"PlayerInventory={(_playerInventory != null)}, " +
                $"QuestManager={(_questManager != null)}");
        }

        /// <summary>
        /// 保存游戏（手动保存）
        /// 从当前游戏状态中收集数据并序列化为JSON文件
        /// </summary>
        public void SaveGame()
        {
            SaveGame(SaveFilePath);
        }

        /// <summary>
        /// 保存游戏到指定路径
        /// </summary>
        /// <param name="filePath">存档文件路径</param>
        public void SaveGame(string filePath)
        {
            SaveData data = CollectSaveData();

            // 记录存档时间
            data.saveTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // 序列化为JSON
            string json = JsonUtility.ToJson(data, true);

            // 写入文件
            try
            {
                // 确保目录存在
                string directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(filePath, json);
                Debug.Log($"游戏已保存到：{filePath}");
                OnGameSaved?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError($"保存游戏失败：{e.Message}");
                OnSaveFailed?.Invoke(false);
            }
        }

        /// <summary>
        /// 加载游戏
        /// 从存档文件中读取数据并恢复游戏状态
        /// </summary>
        /// <returns>是否加载成功</returns>
        public bool LoadGame()
        {
            return LoadGame(SaveFilePath);
        }

        /// <summary>
        /// 从指定路径加载游戏
        /// </summary>
        /// <param name="filePath">存档文件路径</param>
        /// <returns>是否加载成功</returns>
        public bool LoadGame(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Debug.LogWarning("没有找到存档文件。");
                return false;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                SaveData data = JsonUtility.FromJson<SaveData>(json);

                if (data == null)
                {
                    Debug.LogError("存档数据解析失败。");
                    return false;
                }

                // 确保引用已绑定
                BindReferences();

                // 恢复游戏状态
                ApplySaveData(data);
                Debug.Log($"游戏已加载（存档时间：{data.saveTime}）");
                OnGameLoaded?.Invoke();
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"加载游戏失败：{e.Message}");
                return false;
            }
        }

        /// <summary>
        /// 删除存档文件
        /// </summary>
        public void DeleteSave()
        {
            try
            {
                if (File.Exists(SaveFilePath))
                {
                    File.Delete(SaveFilePath);
                    Debug.Log("存档已删除。");
                }
                else
                {
                    Debug.LogWarning("存档文件不存在，无需删除。");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"删除存档失败：{e.Message}");
            }
        }

        /// <summary>
        /// 检查是否存在存档文件
        /// </summary>
        /// <returns>是否存在存档</returns>
        public static bool HasSaveFile()
        {
            return File.Exists(SaveFilePath);
        }

        /// <summary>
        /// 检查是否存在自动存档文件
        /// </summary>
        /// <returns>是否存在自动存档</returns>
        public static bool HasAutoSaveFile()
        {
            return File.Exists(AutoSaveFilePath);
        }

        /// <summary>
        /// 获取存档数据（不应用到游戏状态）
        /// </summary>
        /// <returns>存档数据，如果不存在返回null</returns>
        public static SaveData GetSaveData()
        {
            if (!HasSaveFile()) return null;

            try
            {
                string json = File.ReadAllText(SaveFilePath);
                return JsonUtility.FromJson<SaveData>(json);
            }
            catch (Exception e)
            {
                Debug.LogError($"读取存档数据失败：{e.Message}");
                return null;
            }
        }

        /// <summary>
        /// 自动存档 - 定时自动调用，保存到单独的自动存档文件
        /// </summary>
        public void AutoSave()
        {
            SaveGame(AutoSaveFilePath);
            Debug.Log("自动存档完成。");
        }

        /// <summary>
        /// 加载自动存档
        /// </summary>
        /// <returns>是否加载成功</returns>
        public bool LoadAutoSave()
        {
            return LoadGame(AutoSaveFilePath);
        }

        /// <summary>
        /// 重置自动保存计时器
        /// </summary>
        public void ResetAutoSaveTimer()
        {
            _autoSaveTimer = 0f;
        }

        /// <summary>
        /// 从当前游戏状态收集存档数据
        /// 绑定 PlayerStats, PlayerInventory, QuestManager 收集所有数据
        /// </summary>
        /// <returns>存档数据对象</returns>
        private SaveData CollectSaveData()
        {
            SaveData data = new SaveData();

            // 收集玩家属性数据（PlayerStats）
            if (_playerStats != null)
            {
                data.playerLevel = _playerStats.level;
                data.playerExp = _playerStats.currentExp;
                data.expToNextLevel = _playerStats.expToNextLevel;
                data.currentHealth = _playerStats.currentHealth;
                data.maxHealth = _playerStats.maxHealth;
                data.attributePoints = _playerStats.attributePoints;
                data.baseAttack = _playerStats.baseAttack;
                data.physicalAttack = _playerStats.physicalAttack;
                data.magicAttack = _playerStats.magicAttack;
                data.defense = _playerStats.defense;
                data.controlPower = _playerStats.controlPower;
                data.healPower = _playerStats.healPower;
                data.realm = _playerStats.realm;
                data.realmAttributeRequirements = _playerStats.realmAttributeRequirements;

                // 收集五行属性
                data.metal = _playerStats.fiveElements.Get(FiveElement.Metal);
                data.wood = _playerStats.fiveElements.Get(FiveElement.Wood);
                data.water = _playerStats.fiveElements.Get(FiveElement.Water);
                data.fire = _playerStats.fiveElements.Get(FiveElement.Fire);
                data.earth = _playerStats.fiveElements.Get(FiveElement.Earth);

                // 收集玩家位置
                data.playerPosX = _playerStats.transform.position.x;
                data.playerPosY = _playerStats.transform.position.y;
            }

            // 收集背包物品（PlayerInventory）
            if (_playerInventory != null)
            {
                data.inventoryItems = _playerInventory.GetSaveItems();
            }

            // 收集任务数据（QuestManager）
            if (_questManager != null)
            {
                data.completedQuests = _questManager.GetCompletedQuestIds();
                data.questKillCount = _questManager.killCount;
                data.questCollectCount = _questManager.collectCount;

                if (_questManager.currentQuest != null)
                {
                    data.currentQuestId = _questManager.currentQuest.questId;
                }
            }

            // 收集当前区域
            data.currentRegion = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

            // 收集教程状态
            var tutorial = Tutorial.TutorialManager.Instance;
            if (tutorial != null)
            {
                data.tutorialCompleted = !tutorial.isTutorialActive;
                data.tutorialStepIndex = tutorial.currentStepIndex;
            }

            return data;
        }

        /// <summary>
        /// 将存档数据应用到游戏状态
        /// 绑定 PlayerStats, PlayerInventory, QuestManager 恢复所有数据
        /// </summary>
        /// <param name="data">存档数据</param>
        private void ApplySaveData(SaveData data)
        {
            // 恢复玩家属性数据（PlayerStats）
            if (_playerStats != null)
            {
                _playerStats.level = data.playerLevel;
                _playerStats.currentExp = data.playerExp;
                _playerStats.expToNextLevel = data.expToNextLevel;
                _playerStats.currentHealth = data.currentHealth;
                _playerStats.maxHealth = data.maxHealth;
                _playerStats.attributePoints = data.attributePoints;
                _playerStats.baseAttack = data.baseAttack;
                _playerStats.physicalAttack = data.physicalAttack;
                _playerStats.magicAttack = data.magicAttack;
                _playerStats.defense = data.defense;
                _playerStats.controlPower = data.controlPower;
                _playerStats.healPower = data.healPower;
                _playerStats.realm = data.realm;

                if (data.realmAttributeRequirements != null)
                {
                    _playerStats.realmAttributeRequirements = data.realmAttributeRequirements;
                }

                // 恢复五行属性
                _playerStats.fiveElements.Set(FiveElement.Metal, data.metal);
                _playerStats.fiveElements.Set(FiveElement.Wood, data.wood);
                _playerStats.fiveElements.Set(FiveElement.Water, data.water);
                _playerStats.fiveElements.Set(FiveElement.Fire, data.fire);
                _playerStats.fiveElements.Set(FiveElement.Earth, data.earth);

                // 触发生命值变化事件以更新UI
                _playerStats.OnHealthChanged?.Invoke(_playerStats.currentHealth, _playerStats.maxHealth);

                Debug.Log("玩家属性数据已恢复。");
            }

            // 恢复背包物品（PlayerInventory）
            if (_playerInventory != null)
            {
                _playerInventory.LoadSaveItems(data.inventoryItems);
                Debug.Log("背包物品已恢复。");
            }

            // 恢复任务数据（QuestManager）
            if (_questManager != null)
            {
                _questManager.LoadCompletedQuestIds(data.completedQuests);
                _questManager.killCount = data.questKillCount;
                _questManager.collectCount = data.questCollectCount;
                Debug.Log("任务数据已恢复。");
            }

            // 恢复教程状态
            var tutorial = Tutorial.TutorialManager.Instance;
            if (tutorial != null && data.tutorialCompleted)
            {
                tutorial.SkipTutorial();
            }
        }

        /// <summary>
        /// 快速保存 - 静态方法，可直接调用
        /// </summary>
        public static void QuickSave()
        {
            if (Instance != null)
            {
                Instance.SaveGame();
            }
            else
            {
                Debug.LogWarning("SaveSystem 实例不存在，无法快速保存。");
            }
        }

        /// <summary>
        /// 快速加载 - 静态方法，可直接调用
        /// </summary>
        /// <returns>是否加载成功</returns>
        public static bool QuickLoad()
        {
            if (Instance != null)
            {
                return Instance.LoadGame();
            }
            else
            {
                Debug.LogWarning("SaveSystem 实例不存在，无法快速加载。");
                return false;
            }
        }
    }
}
