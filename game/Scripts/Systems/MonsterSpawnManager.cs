using UnityEngine;
using System.Collections.Generic;

namespace DaotuGame.Map
{
    using DaotuGame.Enemy;

    /// <summary>
    /// Vector2扩展方法
    /// </summary>
    public static class Vector2Extensions
    {
        /// <summary>
        /// Vector2转Vector3，Z值默认为0
        /// </summary>
        public static Vector3 ToVector3(this Vector2 v2)
        {
            return new Vector3(v2.x, v2.y, 0f);
        }

        /// <summary>
        /// Vector2转Vector3，指定Z值
        /// </summary>
        public static Vector3 ToVector3(this Vector2 v2, float z)
        {
            return new Vector3(v2.x, v2.y, z);
        }
    }

    /// <summary>
    /// 刷怪管理器 - 负责地图中的怪物刷新和管理
    /// </summary>
    public class MonsterSpawnManager : MonoBehaviour
    {
        public static MonsterSpawnManager Instance { get; private set; }

        [Header("配置")]
        public MapData currentMap;
        public MonsterDatabase monsterDatabase;

        // 运行时数据
        private Dictionary<string, List<GameObject>> activeMonsters = new Dictionary<string, List<GameObject>>();
        private Dictionary<string, float> spawnTimers = new Dictionary<string, float>();
        private Dictionary<string, MonsterSpawnData> spawnDataMap = new Dictionary<string, MonsterSpawnData>();

        #region 单例

        protected void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        protected void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        #endregion

        #region 地图管理

        /// <summary>
        /// 加载地图配置
        /// </summary>
        public void LoadMap(MapData mapData)
        {
            ClearAllMonsters();
            currentMap = mapData;
            InitializeSpawns();
            Debug.Log($"[MonsterSpawnManager] 加载地图: {mapData?.mapName}");
        }

        /// <summary>
        /// 初始化刷新配置
        /// </summary>
        private void InitializeSpawns()
        {
            if (currentMap == null || currentMap.zones == null) return;

            spawnDataMap.Clear();

            foreach (var zone in currentMap.zones)
            {
                if (zone.zoneType != ZoneType.MonsterArea && zone.zoneType != ZoneType.BossArea) continue;

                foreach (var spawn in zone.monsterSpawns)
                {
                    if (string.IsNullOrEmpty(spawn.monsterId)) continue;

                    if (!spawn.autoSpawn) continue;

                    if (!activeMonsters.ContainsKey(spawn.monsterId))
                    {
                        activeMonsters[spawn.monsterId] = new List<GameObject>();
                    }

                    if (!spawnTimers.ContainsKey(spawn.monsterId))
                    {
                        spawnTimers[spawn.monsterId] = 0f;
                    }

                    if (!spawnDataMap.ContainsKey(spawn.monsterId))
                    {
                        spawnDataMap[spawn.monsterId] = spawn;
                    }
                }
            }
        }

        #endregion

        #region 更新逻辑

        protected void Update()
        {
            UpdateSpawning();
        }

        /// <summary>
        /// 更新刷怪逻辑
        /// </summary>
        private void UpdateSpawning()
        {
            if (currentMap == null) return;

            foreach (var zone in currentMap.zones)
            {
                if (zone.zoneType == ZoneType.SafeArea) continue;

                foreach (var spawn in zone.monsterSpawns)
                {
                    if (!spawn.autoSpawn) continue;
                    if (!activeMonsters.ContainsKey(spawn.monsterId)) continue;

                    // 清理空引用
                    activeMonsters[spawn.monsterId].RemoveAll(m => m == null);
                    int currentCount = activeMonsters[spawn.monsterId].Count;

                    // 检查是否需要刷新
                    if (currentCount < spawn.maxCount)
                    {
                        if (!spawnTimers.ContainsKey(spawn.monsterId))
                        {
                            spawnTimers[spawn.monsterId] = 0f;
                        }

                        spawnTimers[spawn.monsterId] += Time.deltaTime;

                        if (spawnTimers[spawn.monsterId] >= spawn.spawnInterval)
                        {
                            spawnTimers[spawn.monsterId] = 0f;
                            SpawnMonster(spawn);
                        }
                    }
                }
            }
        }

        #endregion

        #region 刷怪

        /// <summary>
        /// 生成怪物
        /// </summary>
        private void SpawnMonster(MonsterSpawnData spawnData)
        {
            Vector3 spawnPos = GetSpawnPosition(spawnData);
            GameObject monster = CreateMonster(spawnData, spawnPos);

            if (monster != null && activeMonsters.ContainsKey(spawnData.monsterId))
            {
                activeMonsters[spawnData.monsterId].Add(monster);

                // 监听死亡事件
                var enemyBase = monster.GetComponent<EnemyBase>();
                if (enemyBase != null)
                {
                    enemyBase.OnDeath.AddListener(() => OnMonsterKilled(spawnData.monsterId, monster));
                }
            }
        }

        /// <summary>
        /// 根据刷新类型获取刷新位置
        /// </summary>
        private Vector3 GetSpawnPosition(MonsterSpawnData spawnData)
        {
            switch (spawnData.spawnType)
            {
                case SpawnType.Fixed:
                    if (spawnData.fixedSpawnPoints != null && spawnData.fixedSpawnPoints.Count > 0)
                    {
                        int index = Random.Range(0, spawnData.fixedSpawnPoints.Count);
                        return spawnData.fixedSpawnPoints[index].ToVector3();
                    }
                    return spawnData.spawnCenter.ToVector3();

                case SpawnType.RandomArea:
                    float angle = Random.Range(0f, Mathf.PI * 2f);
                    float dist = Random.Range(0f, spawnData.spawnRadius);
                    return spawnData.spawnCenter.ToVector3() +
                           new Vector3(Mathf.Cos(angle) * dist, Mathf.Sin(angle) * dist, 0f);

                case SpawnType.Patrol:
                    // 巡逻类型在中心点生成
                    return spawnData.spawnCenter.ToVector3();

                case SpawnType.Elite:
                case SpawnType.Boss:
                    // 精英和Boss在中心点生成
                    return spawnData.spawnCenter.ToVector3();

                default:
                    return spawnData.spawnCenter.ToVector3();
            }
        }

        /// <summary>
        /// 创建怪物GameObject
        /// </summary>
        private GameObject CreateMonster(MonsterSpawnData spawnData, Vector3 position)
        {
            // 查找怪物数据库
            var entry = monsterDatabase?.GetMonster(spawnData.monsterId);

            // 创建怪物GameObject
            GameObject monster = CreateMonsterSprite(spawnData.monsterName, position);

            // 添加基础组件
            monster.tag = "Enemy";
            monster.layer = LayerMask.NameToLayer("Enemy");

            // 添加Rigidbody2D
            var rb = monster.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            // 添加碰撞体
            var col = monster.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1f, 1f);

            // 添加EnemyBase组件
            var enemyBase = monster.AddComponent<EnemyBase>();
            enemyBase.enemyName = spawnData.monsterName;
            enemyBase.maxHealth = entry?.baseHealth ?? 30;
            enemyBase.currentHealth = enemyBase.maxHealth;
            enemyBase.attack = entry?.baseAttack ?? 10;
            enemyBase.defense = entry?.baseDefense ?? 5;
            enemyBase.expReward = entry?.baseExp ?? 15;
            enemyBase.enemyType = entry?.enemyType ?? EnemyType.Normal;

            if (entry != null)
            {
                enemyBase.weakness = entry.weakness;
                enemyBase.SetDropTable(entry.dropTable);
            }

            // 添加EnemyAI组件
            var enemyAI = monster.AddComponent<EnemyAI>();
            enemyAI.moveSpeed = 2f;
            enemyAI.detectionRange = 6f;
            enemyAI.attackRange = 1.2f;
            enemyAI.playerLayer = LayerMask.GetMask("Player");
            enemyAI.canPatrol = spawnData.spawnType == SpawnType.Patrol;

            // 设置颜色（根据怪物类型）
            var sr = monster.GetComponent<SpriteRenderer>();
            if (entry?.type == MonsterType.Elite)
            {
                sr.color = new Color(0.8f, 0.6f, 0f); // 橙色精英
            }
            else if (entry?.type == MonsterType.Boss)
            {
                sr.color = new Color(0.8f, 0f, 0f); // 红色Boss
            }
            else
            {
                sr.color = new Color(0.55f, 0f, 1f); // 紫色普通
            }

            sr.sortingLayerName = "Enemies";

            return monster;
        }

        /// <summary>
        /// 创建怪物精灵对象
        /// </summary>
        private GameObject CreateMonsterSprite(string name, Vector3 position)
        {
            GameObject go = new GameObject(name);
            go.transform.position = position;
            go.transform.localScale = new Vector3(1.2f, 1.2f, 1f);

            // 创建简单的白色方块纹理
            Texture2D tex = new Texture2D(100, 100);
            Color[] pixels = new Color[100 * 100];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
            tex.SetPixels(pixels);
            tex.Apply();

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, 100, 100), new Vector2(0.5f, 0.5f), 100f);

            return go;
        }

        #endregion

        #region 怪物死亡处理

        /// <summary>
        /// 怪物死亡回调
        /// </summary>
        private void OnMonsterKilled(string monsterId, GameObject monster)
        {
            if (activeMonsters.ContainsKey(monsterId))
            {
                activeMonsters[monsterId].Remove(monster);
            }
        }

        #endregion

        #region 清理

        /// <summary>
        /// 清除所有怪物
        /// </summary>
        public void ClearAllMonsters()
        {
            foreach (var pair in activeMonsters)
            {
                foreach (var monster in pair.Value)
                {
                    if (monster != null)
                    {
                        Destroy(monster);
                    }
                }
            }
            activeMonsters.Clear();
            spawnTimers.Clear();
            spawnDataMap.Clear();
        }

        /// <summary>
        /// 清除指定区域的怪物
        /// </summary>
        public void ClearZoneMonsters(string zoneName)
        {
            if (currentMap == null || currentMap.zones == null) return;

            foreach (var zone in currentMap.zones)
            {
                if (zone.zoneName == zoneName)
                {
                    foreach (var spawn in zone.monsterSpawns)
                    {
                        if (activeMonsters.ContainsKey(spawn.monsterId))
                        {
                            foreach (var monster in activeMonsters[spawn.monsterId])
                            {
                                if (monster != null) Destroy(monster);
                            }
                            activeMonsters[spawn.monsterId].Clear();
                        }
                    }
                    break;
                }
            }
        }

        #endregion

        #region 查询

        /// <summary>
        /// 获取当前存活的怪物数量
        /// </summary>
        public int GetActiveMonsterCount(string monsterId)
        {
            if (!activeMonsters.ContainsKey(monsterId)) return 0;
            activeMonsters[monsterId].RemoveAll(m => m == null);
            return activeMonsters[monsterId].Count;
        }

        /// <summary>
        /// 获取所有存活的怪物
        /// </summary>
        public List<GameObject> GetActiveMonsters()
        {
            List<GameObject> result = new List<GameObject>();
            foreach (var pair in activeMonsters)
            {
                foreach (var monster in pair.Value)
                {
                    if (monster != null) result.Add(monster);
                }
            }
            return result;
        }

        #endregion
    }
}
