using UnityEngine;
using UnityEngine.Events;
using DaotuGame.Enemy;

namespace DaotuGame.Systems
{
    /// <summary>
    /// 波次防守系统 - 混沌兽来袭事件
    /// 管理多波敌人进攻，保护指定目标
    /// </summary>
    public class WaveDefense : MonoBehaviour
    {
        [Header("防守目标")]
        public GameObject defenseTarget;    // 需要保护的目标（五行祭坛）
        public int targetMaxHealth = 1000;  // 目标最大生命值
        public int targetCurrentHealth;     // 目标当前生命值

        [Header("波次配置")]
        public WaveData[] waves;            // 波次数据数组
        public float waveInterval = 10f;    // 波次间隔时间

        [Header("生成配置")]
        public Transform[] spawnPoints;     // 敌人生成点
        public float spawnInterval = 2f;    // 生成间隔

        [Header("状态")]
        public int currentWave = 0;         // 当前波次
        public bool isDefenseActive = false; // 防守是否进行中
        public bool isDefenseComplete = false; // 防守是否完成

        [Header("事件")]
        public UnityEvent OnDefenseStart;           // 防守开始
        public UnityEvent<int> OnWaveStart;         // 波次开始（波次数）
        public UnityEvent<int, int> OnWaveComplete; // 波次完成（当前波次，总波次）
        public UnityEvent OnDefenseSuccess;         // 防守成功
        public UnityEvent OnDefenseFailed;          // 防守失败
        public UnityEvent<int> OnTargetHealthChanged; // 目标血量变化

        // 状态
        private int _enemiesRemaining = 0;
        private float _waveTimer = 0f;
        private float _spawnTimer = 0f;
        private int _currentSpawnIndex = 0;

        protected void Start()
        {
            if (defenseTarget != null)
            {
                targetCurrentHealth = targetMaxHealth;
            }
        }

        protected void Update()
        {
            if (!isDefenseActive) return;

            // 检查防守目标是否被摧毁
            if (defenseTarget == null || targetCurrentHealth <= 0)
            {
                DefenseFailed();
                return;
            }

            // 检查当前波次是否完成
            if (_enemiesRemaining <= 0 && currentWave > 0)
            {
                _waveTimer += Time.deltaTime;
                if (_waveTimer >= waveInterval)
                {
                    StartNextWave();
                }
            }

            // 生成敌人
            if (currentWave > 0 && _enemiesRemaining > 0 && _spawnTimer > 0)
            {
                _spawnTimer -= Time.deltaTime;
                if (_spawnTimer <= 0)
                {
                    SpawnEnemy();
                }
            }
        }

        /// <summary>
        /// 开始防守
        /// </summary>
        public void StartDefense()
        {
            if (isDefenseActive)
            {
                Debug.LogWarning("防守已在进行中");
                return;
            }

            if (waves == null || waves.Length == 0)
            {
                Debug.LogError("未配置波次数据");
                return;
            }

            if (spawnPoints == null || spawnPoints.Length == 0)
            {
                Debug.LogError("未配置生成点");
                return;
            }

            // 重置状态
            currentWave = 0;
            _enemiesRemaining = 0;
            _waveTimer = 0f;
            isDefenseActive = true;
            isDefenseComplete = false;

            if (defenseTarget != null)
            {
                targetCurrentHealth = targetMaxHealth;
                OnTargetHealthChanged?.Invoke(targetCurrentHealth);
            }

            Debug.Log("[混沌兽来袭] 防守开始！");
            OnDefenseStart?.Invoke();

            // 开始第一波
            StartNextWave();
        }

        /// <summary>
        /// 开始下一波
        /// </summary>
        private void StartNextWave()
        {
            currentWave++;
            _waveTimer = 0f;

            if (currentWave > waves.Length)
            {
                // 所有波次完成
                DefenseSuccess();
                return;
            }

            WaveData wave = waves[currentWave - 1];
            _enemiesRemaining = wave.enemyCount;
            _currentSpawnIndex = 0;
            _spawnTimer = spawnInterval;

            Debug.Log($"[混沌兽来袭] 第 {currentWave}/{waves.Length} 波开始！敌人数量：{wave.enemyCount}");
            OnWaveStart?.Invoke(currentWave);
        }

        /// <summary>
        /// 生成敌人
        /// </summary>
        private void SpawnEnemy()
        {
            if (_enemiesRemaining <= 0) return;

            WaveData wave = waves[currentWave - 1];
            if (wave.enemyPrefab == null)
            {
                Debug.LogError($"第{currentWave}波的敌人预制体未设置");
                return;
            }

            // 选择生成点（循环使用）
            Transform spawnPoint = spawnPoints[_currentSpawnIndex % spawnPoints.Length];
            _currentSpawnIndex++;

            // 生成敌人
            GameObject enemyObj = Instantiate(wave.enemyPrefab, spawnPoint.position, Quaternion.identity);
            
            // 设置敌人属性（如果是 Boss 波次）
            EnemyBase enemy = enemyObj.GetComponent<EnemyBase>();
            if (enemy != null && wave.isBoss)
            {
                enemy.maxHealth = wave.bossHealth;
                enemy.currentHealth = wave.bossHealth;
                enemy.attack = wave.bossAttack;
                enemy.enemyName = wave.bossName;
            }

            _enemiesRemaining--;
            _spawnTimer = spawnInterval;

            // 监听敌人死亡
            if (enemy != null)
            {
                enemy.OnDeath.AddListener(OnEnemyDeath);
            }
        }

        /// <summary>
        /// 敌人死亡
        /// </summary>
        private void OnEnemyDeath()
        {
            // 移除监听，避免重复触发
            // （实际应该更精确地管理监听）
        }

        /// <summary>
        /// 波次完成
        /// </summary>
        private void WaveComplete()
        {
            Debug.Log($"[混沌兽来袭] 第 {currentWave} 波完成！");
            OnWaveComplete?.Invoke(currentWave, waves.Length);
            _waveTimer = 0f;
        }

        /// <summary>
        /// 防守成功
        /// </summary>
        private void DefenseSuccess()
        {
            isDefenseActive = false;
            isDefenseComplete = true;
            currentWave = waves.Length + 1;

            Debug.Log("[混沌兽来袭] 防守成功！");
            OnDefenseSuccess?.Invoke();
        }

        /// <summary>
        /// 防守失败
        /// </summary>
        private void DefenseFailed()
        {
            isDefenseActive = false;
            isDefenseComplete = true;

            Debug.Log("[混沌兽来袭] 防守失败！目标被摧毁。");
            OnDefenseFailed?.Invoke();
        }

        /// <summary>
        /// 防守目标受到伤害
        /// </summary>
        public void TargetTakeDamage(int damage)
        {
            if (!isDefenseActive || defenseTarget == null) return;

            targetCurrentHealth -= damage;
            targetCurrentHealth = Mathf.Max(0, targetCurrentHealth);

            OnTargetHealthChanged?.Invoke(targetCurrentHealth);

            Debug.Log($"[防守目标] 受到 {damage} 点伤害，剩余：{targetCurrentHealth}/{targetMaxHealth}");

            if (targetCurrentHealth <= 0)
            {
                DefenseFailed();
            }
        }

        /// <summary>
        /// 获取当前波次信息
        /// </summary>
        public string GetWaveInfo()
        {
            if (!isDefenseActive) return "未开始";
            if (isDefenseComplete) return isDefenseSuccess ? "完成" : "失败";

            return $"第 {currentWave}/{waves.Length} 波 - 剩余敌人：{_enemiesRemaining}";
        }
    }

    /// <summary>
    /// 波次数据 - 配置每波敌人的信息
    /// </summary>
    [System.Serializable]
    public class WaveData
    {
        [Header("基本信息")]
        public string waveName;           // 波次名称
        public int enemyCount;            // 敌人数量
        public GameObject enemyPrefab;    // 敌人预制体

        [Header("Boss 波次")]
        public bool isBoss = false;       // 是否 Boss 波次
        public string bossName;           // Boss 名称
        public int bossHealth = 300;      // Boss 生命值
        public int bossAttack = 25;       // Boss 攻击力
    }
}
