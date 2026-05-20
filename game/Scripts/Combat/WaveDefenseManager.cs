using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using DaotuGame.Core;
using DaotuGame.Enemy;
using DaotuGame.Player;

namespace DaotuGame.Combat
{
    /// <summary>
    /// 波次数据 - 定义每波敌人的配置
    /// </summary>
    [System.Serializable]
    public class WaveData
    {
        [Header("基本信息")]
        public string waveName;             // 波次名称
        public string enemyTag;             // 敌人标签（用于对象池生成）
        public int enemyCount = 5;          // 本波敌人数量
        public float spawnInterval = 2f;    // 敌人生成间隔（秒）

        [Header("Boss波次")]
        public bool isBossWave = false;     // 是否为Boss波次
        public string bossTag;              // Boss标签（Boss波次时使用）
    }

    /// <summary>
    /// 波次防守管理器 - 管理波次防守玩法的整体流程
    /// 敌人分波次进攻，玩家需保护五行祭坛不被摧毁
    /// </summary>
    public class WaveDefenseManager : MonoBehaviour
    {
        public static WaveDefenseManager Instance { get; private set; }

        [Header("祭坛设置")]
        public GameObject altar;            // 五行祭坛游戏对象
        public int altarMaxHP = 1000;       // 祭坛最大生命值

        [Header("波次配置")]
        public List<WaveData> waves = new List<WaveData>(); // 所有波次数据

        [Header("生成点")]
        public List<Transform> spawnPoints = new List<Transform>(); // 敌人生成点列表

        [Header("当前状态")]
        public int currentWaveIndex = 0;    // 当前波次索引
        public int currentAltarHP;          // 祭坛当前生命值
        public bool isWaveActive = false;   // 是否有波次正在进行

        // 事件
        public UnityEvent<int> OnWaveStart;          // 波次开始时触发（波次索引）
        public UnityEvent<int> OnWaveComplete;       // 波次完成时触发（波次索引）
        public UnityEvent OnDefenseVictory;          // 所有波次通关时触发
        public UnityEvent OnDefenseFailed;           // 祭坛被摧毁时触发

        // 内部状态
        private int _spawnedCount = 0;        // 当前波次已生成敌人数量
        private int _killedCount = 0;         // 当前波次已击杀敌人数量
        private float _spawnTimer = 0f;       // 生成计时器
        private WaveData _currentWave;        // 当前波次数据缓存
        private bool _isDefenseStarted = false; // 防守是否已开始

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            // 初始化祭坛生命值
            currentAltarHP = altarMaxHP;
        }

        protected void Update()
        {
            if (!isWaveActive || _currentWave == null) return;

            // 管理敌人生成
            HandleSpawning();

            // 检查当前波次是否完成
            CheckWaveComplete();
        }

        /// <summary>
        /// 开始波次防守
        /// </summary>
        public void StartWaveDefense()
        {
            if (waves == null || waves.Count == 0)
            {
                Debug.LogWarning("波次数据为空，无法开始波次防守。");
                return;
            }

            _isDefenseStarted = true;
            currentWaveIndex = 0;
            currentAltarHP = altarMaxHP;

            Debug.Log("波次防守开始！");
            SpawnWave();
        }

        /// <summary>
        /// 生成当前波次的敌人
        /// </summary>
        public void SpawnWave()
        {
            if (currentWaveIndex >= waves.Count)
            {
                // 所有波次已完成
                EndWaveDefense(true);
                return;
            }

            _currentWave = waves[currentWaveIndex];
            _spawnedCount = 0;
            _killedCount = 0;
            _spawnTimer = 0f;
            isWaveActive = true;

            // 触发波次开始事件
            OnWaveStart?.Invoke(currentWaveIndex);

            Debug.Log($"第{currentWaveIndex + 1}波开始：{_currentWave.waveName}，敌人数量：{_currentWave.enemyCount}");

            // 如果是Boss波次，生成Boss
            if (_currentWave.isBossWave && !string.IsNullOrEmpty(_currentWave.bossTag))
            {
                SpawnBoss();
            }
        }

        /// <summary>
        /// 管理敌人生成逻辑
        /// </summary>
        private void HandleSpawning()
        {
            if (_currentWave == null) return;
            if (_currentWave.isBossWave) return; // Boss波次不需要持续生成小怪

            // 检查是否还需要生成敌人
            if (_spawnedCount >= _currentWave.enemyCount) return;

            // 累计生成计时器
            _spawnTimer += Time.deltaTime;
            if (_spawnTimer >= _currentWave.spawnInterval)
            {
                _spawnTimer = 0f;
                SpawnEnemy();
            }
        }

        /// <summary>
        /// 生成一个敌人
        /// 如果对象池中存在对应标签则从池中获取，否则直接实例化敌人
        /// </summary>
        private void SpawnEnemy()
        {
            if (spawnPoints == null || spawnPoints.Count == 0)
            {
                Debug.LogWarning("没有设置敌人生成点。");
                return;
            }

            // 随机选择一个生成点
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];
            Vector3 spawnPos = spawnPoint.position;

            // 尝试从对象池生成敌人
            GameObject enemy = null;
            if (Core.ObjectPool.Instance != null)
            {
                enemy = Core.ObjectPool.Instance.Spawn(_currentWave.enemyTag, spawnPos);
            }

            // 如果对象池中没有对应标签，直接实例化敌人
            if (enemy == null)
            {
                enemy = CreateEnemyDirectly(_currentWave.enemyTag, spawnPos, false);
            }

            if (enemy != null)
            {
                _spawnedCount++;

                // 监听敌人死亡事件
                var enemyBase = enemy.GetComponent<Enemy.EnemyBase>();
                if (enemyBase != null)
                {
                    enemyBase.OnDeath.AddListener(OnEnemyKilled);
                }
            }
        }

        /// <summary>
        /// 生成Boss
        /// 如果对象池中存在对应标签则从池中获取，否则直接实例化Boss
        /// </summary>
        private void SpawnBoss()
        {
            if (spawnPoints == null || spawnPoints.Count == 0) return;

            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];
            Vector3 spawnPos = spawnPoint.position;

            // 尝试从对象池生成Boss
            GameObject boss = null;
            if (Core.ObjectPool.Instance != null)
            {
                boss = Core.ObjectPool.Instance.Spawn(_currentWave.bossTag, spawnPos);
            }

            // 如果对象池中没有对应标签，直接实例化Boss
            if (boss == null)
            {
                boss = CreateEnemyDirectly(_currentWave.bossTag, spawnPos, true);
            }

            if (boss != null)
            {
                _spawnedCount++;

                var enemyBase = boss.GetComponent<Enemy.EnemyBase>();
                if (enemyBase != null)
                {
                    enemyBase.OnDeath.AddListener(OnEnemyKilled);
                }
            }
        }

        /// <summary>
        /// 直接创建敌人GameObject（不使用对象池）
        /// 根据标签创建不同类型的敌人
        /// </summary>
        /// <param name="tag">敌人标签（"ChaosBeast" 或 "Boss"）</param>
        /// <param name="position">生成位置</param>
        /// <param name="isBoss">是否为Boss</param>
        /// <returns>创建的敌人GameObject</returns>
        private GameObject CreateEnemyDirectly(string tag, Vector3 position, bool isBoss)
        {
            GameObject enemy = new GameObject(isBoss ? "Boss_WaveDefense" : "ChaosBeast_WaveDefense");
            enemy.transform.position = position;

            // 创建SpriteRenderer
            Texture2D tex = new Texture2D(100, 100);
            Color[] pixels = new Color[100 * 100];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
            tex.SetPixels(pixels);
            tex.Apply();
            tex.filterMode = FilterMode.Point;
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 100, 100), new Vector2(0.5f, 0.5f), 100f);

            SpriteRenderer sr = enemy.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerName = "Enemies";

            // 设置标签和层级
            enemy.tag = "Enemy";
            int enemyLayer = LayerMask.NameToLayer("Enemy");
            if (enemyLayer >= 0) enemy.layer = enemyLayer;

            // 添加物理组件
            BoxCollider2D col = enemy.AddComponent<BoxCollider2D>();
            Rigidbody2D rb = enemy.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            // 添加EnemyBase组件
            Enemy.EnemyBase eb = enemy.AddComponent<Enemy.EnemyBase>();

            if (isBoss)
            {
                // Boss属性
                sr.color = new Color(0.8f, 0.1f, 0.1f);
                enemy.transform.localScale = new Vector3(2.0f, 2.0f, 1f);
                eb.enemyName = "荒野守卫者";
                eb.maxHealth = 500;
                eb.attack = 30;
                eb.defense = 15;
                eb.expReward = 200;
                eb.enemyType = Enemy.EnemyType.Boss;
                eb.weakness = FiveElement.Metal;

                // 添加BossController
                Enemy.BossController bc = enemy.AddComponent<Enemy.BossController>();
                bc.phaseThresholds = new System.Collections.Generic.List<float> { 0.5f };
            }
            else
            {
                // 普通混沌兽属性
                sr.color = new Color(0.55f, 0f, 1f);
                enemy.transform.localScale = new Vector3(1.2f, 1.2f, 1f);
                eb.enemyName = "混沌兽_阴";
                eb.maxHealth = 30;
                eb.attack = 5;
                eb.defense = 2;
                eb.expReward = 15;
                eb.weakness = FiveElement.Metal;
            }

            // 添加EnemyAI
            Enemy.EnemyAI ai = enemy.AddComponent<Enemy.EnemyAI>();
            ai.detectionRange = 10f;
            ai.attackRange = 1.2f;
            ai.moveSpeed = isBoss ? 1.5f : 2f;
            ai.canPatrol = false;
            ai.playerLayer = LayerMask.GetMask("Player");

            return enemy;
        }

        /// <summary>
        /// 敌人被击杀时的回调
        /// </summary>
        private void OnEnemyKilled()
        {
            _killedCount++;
        }

        /// <summary>
        /// 检查当前波次是否完成
        /// </summary>
        public void CheckWaveComplete()
        {
            if (_currentWave == null) return;

            // 所有敌人都已生成且全部被击杀
            if (_spawnedCount >= _currentWave.enemyCount && _killedCount >= _currentWave.enemyCount)
            {
                CompleteCurrentWave();
            }
        }

        /// <summary>
        /// 完成当前波次
        /// </summary>
        private void CompleteCurrentWave()
        {
            isWaveActive = false;

            // 触发波次完成事件
            OnWaveComplete?.Invoke(currentWaveIndex);

            Debug.Log($"第{currentWaveIndex + 1}波完成！");

            // 进入下一波
            currentWaveIndex++;

            // 检查是否还有下一波
            if (currentWaveIndex >= waves.Count)
            {
                // 所有波次完成，防守胜利
                EndWaveDefense(true);
            }
            else
            {
                // 延迟后开始下一波
                Invoke(nameof(SpawnWave), 3f);
            }
        }

        /// <summary>
        /// 结束波次防守
        /// </summary>
        /// <param name="isVictory">是否胜利</param>
        public void EndWaveDefense(bool isVictory)
        {
            isWaveActive = false;
            _isDefenseStarted = false;

            if (isVictory)
            {
                Debug.Log("波次防守胜利！所有波次已清除！");
                OnDefenseVictory?.Invoke();
            }
            else
            {
                Debug.Log("波次防守失败！祭坛已被摧毁！");
                OnDefenseFailed?.Invoke();
            }
        }

        /// <summary>
        /// 祭坛受到伤害
        /// </summary>
        /// <param name="damage">伤害值</param>
        public void DamageAltar(int damage)
        {
            if (!_isDefenseStarted) return;

            currentAltarHP -= damage;

            // 更新祭坛血条
            var altarComponent = altar?.GetComponent<Altar>();
            if (altarComponent != null)
            {
                altarComponent.TakeDamage(damage);
            }

            // 检查祭坛是否被摧毁
            if (currentAltarHP <= 0)
            {
                currentAltarHP = 0;
                EndWaveDefense(false);
            }
        }

        /// <summary>
        /// 修复祭坛
        /// </summary>
        /// <param name="amount">修复量</param>
        public void RepairAltar(int amount)
        {
            currentAltarHP = Mathf.Min(altarMaxHP, currentAltarHP + amount);
        }
    }
}
