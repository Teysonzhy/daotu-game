using UnityEngine;
using System.Collections.Generic;

namespace DaotuGame.Map
{
    /// <summary>
    /// 第一单元地图配置
    /// 提供Unit 1中所有地图的静态配置
    /// 第一单元主题：盘古领地与混沌边缘，敌人是原始兽
    /// </summary>
    public static class Unit1MapConfigs
    {
        #region 常量定义

        // 地图ID
        public const string MAP_PANGU_TERRITORY = "unit1_pangu_territory";
        public const string MAP_CHAOS_EDGE = "unit1_chaos_edge";
        public const string MAP_CENTRAL_PLAZA = "unit1_central_plaza";

        // 怪物ID - 原始兽系列
        public const string MONSTER_PRIMAL_BEAST_YOUNG = "primal_beast_young";
        public const string MONSTER_PRIMAL_BEAST_ADULT = "primal_beast_adult";
        public const string MONSTER_PRIMAL_BEAST_WANDERER = "primal_beast_wanderer";
        public const string MONSTER_PRIMAL_BEAST_BERSERKER = "primal_beast_berserker";
        public const string MONSTER_PRIMAL_BEAST_KING = "primal_beast_king";
        public const string MONSTER_PRIMAL_BEAST_BOSS = "primal_beast_boss";

        #endregion

        #region 地图配置方法

        /// <summary>
        /// 获取盘古领地地图（新手村）
        /// 地图尺寸：40x30
        /// 3个区域：盘古营地（安全区）、营地外围、领地边缘
        /// </summary>
        public static MapData GetPanguTerritoryMap()
        {
            MapData mapData = ScriptableObject.CreateInstance<MapData>();

            mapData.mapId = MAP_PANGU_TERRITORY;
            mapData.mapName = "盘古领地";
            mapData.sceneName = "Unit1_PanguTerritory";
            mapData.mapSize = new Vector2(40f, 30f);

            // 玩家出生点
            mapData.playerSpawnPoint = new Vector3(0f, 0f, 0f);

            // 地图边界
            mapData.boundaryLeft = -20f;
            mapData.boundaryRight = 20f;
            mapData.boundaryTop = 15f;
            mapData.boundaryBottom = -15f;

            // 区域列表
            mapData.zones = new List<MapZone>();

            // 安全区 - 盘古营地
            MapZone safeZone = new MapZone
            {
                zoneName = "盘古营地",
                zoneType = ZoneType.SafeArea,
                zoneBounds = new Rect(-10f, -8f, 20f, 16f),
                monsterSpawns = new List<MonsterSpawnData>(),
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(safeZone);

            // 怪物区 - 营地外围（原始兽_幼体）
            List<MonsterSpawnData> youngSpawns = new List<MonsterSpawnData>
            {
                new MonsterSpawnData
                {
                    monsterId = MONSTER_PRIMAL_BEAST_YOUNG,
                    monsterName = "原始兽_幼体",
                    baseLevel = 1,
                    maxCount = 5,
                    spawnInterval = 30f,
                    spawnType = SpawnType.RandomArea,
                    spawnCenter = new Vector2(-15f, 0f),
                    spawnRadius = 6f,
                    autoSpawn = true,
                    fixedSpawnPoints = new List<Vector2>()
                }
            };

            MapZone youngZone = new MapZone
            {
                zoneName = "营地外围",
                zoneType = ZoneType.MonsterArea,
                zoneBounds = new Rect(-20f, -12f, 18f, 24f),
                monsterSpawns = youngSpawns,
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(youngZone);

            // 怪物区 - 领地边缘（原始兽_成年）
            List<MonsterSpawnData> adultSpawns = new List<MonsterSpawnData>
            {
                new MonsterSpawnData
                {
                    monsterId = MONSTER_PRIMAL_BEAST_ADULT,
                    monsterName = "原始兽_成年",
                    baseLevel = 3,
                    maxCount = 4,
                    spawnInterval = 35f,
                    spawnType = SpawnType.RandomArea,
                    spawnCenter = new Vector2(15f, 0f),
                    spawnRadius = 6f,
                    autoSpawn = true,
                    fixedSpawnPoints = new List<Vector2>()
                }
            };

            MapZone adultZone = new MapZone
            {
                zoneName = "领地边缘",
                zoneType = ZoneType.MonsterArea,
                zoneBounds = new Rect(2f, -12f, 18f, 24f),
                monsterSpawns = adultSpawns,
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(adultZone);

            // 恢复点
            mapData.recoveryPoints = new List<Transform>();

            return mapData;
        }

        /// <summary>
        /// 获取混沌边缘地图（精英/Boss区）
        /// 地图尺寸：50x40
        /// 3个区域：前沿哨站（安全区）、边缘地带、兽潮核心（Boss区）
        /// </summary>
        public static MapData GetChaosEdgeMap()
        {
            MapData mapData = ScriptableObject.CreateInstance<MapData>();

            mapData.mapId = MAP_CHAOS_EDGE;
            mapData.mapName = "混沌边缘";
            mapData.sceneName = "Unit1_ChaosEdge";
            mapData.mapSize = new Vector2(50f, 40f);

            // 玩家出生点
            mapData.playerSpawnPoint = new Vector3(0f, -18f, 0f);

            // 地图边界
            mapData.boundaryLeft = -25f;
            mapData.boundaryRight = 25f;
            mapData.boundaryTop = 20f;
            mapData.boundaryBottom = -20f;

            // 区域列表
            mapData.zones = new List<MapZone>();

            // 安全区 - 前沿哨站
            MapZone safeZone = new MapZone
            {
                zoneName = "前沿哨站",
                zoneType = ZoneType.SafeArea,
                zoneBounds = new Rect(-8f, -20f, 16f, 10f),
                monsterSpawns = new List<MonsterSpawnData>(),
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(safeZone);

            // 怪物区 - 边缘地带（原始兽_游荡者 + 原始兽_狂暴者）
            List<MonsterSpawnData> edgeSpawns = new List<MonsterSpawnData>
            {
                new MonsterSpawnData
                {
                    monsterId = MONSTER_PRIMAL_BEAST_WANDERER,
                    monsterName = "原始兽_游荡者",
                    baseLevel = 5,
                    maxCount = 6,
                    spawnInterval = 35f,
                    spawnType = SpawnType.RandomArea,
                    spawnCenter = new Vector2(-15f, 0f),
                    spawnRadius = 8f,
                    autoSpawn = true,
                    fixedSpawnPoints = new List<Vector2>()
                },
                new MonsterSpawnData
                {
                    monsterId = MONSTER_PRIMAL_BEAST_BERSERKER,
                    monsterName = "原始兽_狂暴者",
                    baseLevel = 7,
                    maxCount = 3,
                    spawnInterval = 60f,
                    spawnType = SpawnType.RandomArea,
                    spawnCenter = new Vector2(15f, 0f),
                    spawnRadius = 6f,
                    autoSpawn = true,
                    fixedSpawnPoints = new List<Vector2>()
                }
            };

            MapZone edgeZone = new MapZone
            {
                zoneName = "边缘地带",
                zoneType = ZoneType.MonsterArea,
                zoneBounds = new Rect(-23f, -8f, 46f, 20f),
                monsterSpawns = edgeSpawns,
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(edgeZone);

            // Boss区域 - 兽潮核心
            List<MonsterSpawnData> bossSpawns = new List<MonsterSpawnData>
            {
                new MonsterSpawnData
                {
                    monsterId = MONSTER_PRIMAL_BEAST_BOSS,
                    monsterName = "原始兽潮首领",
                    baseLevel = 10,
                    maxCount = 1,
                    spawnInterval = 300f,  // Boss刷新间隔较长
                    spawnType = SpawnType.Fixed,
                    spawnCenter = new Vector2(0f, 15f),
                    spawnRadius = 0f,
                    autoSpawn = true,
                    fixedSpawnPoints = new List<Vector2>
                    {
                        new Vector2(0f, 15f)
                    }
                }
            };

            MapZone bossZone = new MapZone
            {
                zoneName = "兽潮核心",
                zoneType = ZoneType.BossArea,
                zoneBounds = new Rect(-12f, 8f, 24f, 12f),
                monsterSpawns = bossSpawns,
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(bossZone);

            return mapData;
        }

        /// <summary>
        /// 获取中央广场地图（中转站）
        /// 连接盘古领地和混沌边缘的传送点
        /// </summary>
        public static MapData GetCentralPlazaMap()
        {
            MapData mapData = ScriptableObject.CreateInstance<MapData>();

            mapData.mapId = MAP_CENTRAL_PLAZA;
            mapData.mapName = "中央广场";
            mapData.sceneName = "Unit1_CentralPlaza";
            mapData.mapSize = new Vector2(40f, 30f);

            // 玩家出生点
            mapData.playerSpawnPoint = new Vector3(0f, 0f, 0f);

            // 地图边界
            mapData.boundaryLeft = -20f;
            mapData.boundaryRight = 20f;
            mapData.boundaryTop = 15f;
            mapData.boundaryBottom = -15f;

            // 区域列表
            mapData.zones = new List<MapZone>();

            // 安全区 - 中央广场
            MapZone safeZone = new MapZone
            {
                zoneName = "中央广场",
                zoneType = ZoneType.SafeArea,
                zoneBounds = new Rect(-15f, -10f, 30f, 20f),
                monsterSpawns = new List<MonsterSpawnData>(),
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(safeZone);

            // 特殊区域 - 传送门区域
            MapZone warpZone = new MapZone
            {
                zoneName = "传送区域",
                zoneType = ZoneType.Special,
                zoneBounds = new Rect(-18f, -12f, 36f, 24f),
                monsterSpawns = new List<MonsterSpawnData>(),
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(warpZone);

            // 恢复点
            mapData.recoveryPoints = new List<Transform>();

            return mapData;
        }

        #endregion

        #region 辅助方法

        /// <summary>
        /// 根据地图ID获取地图配置
        /// </summary>
        public static MapData GetMapById(string mapId)
        {
            switch (mapId)
            {
                case MAP_PANGU_TERRITORY:
                    return GetPanguTerritoryMap();
                case MAP_CHAOS_EDGE:
                    return GetChaosEdgeMap();
                case MAP_CENTRAL_PLAZA:
                    return GetCentralPlazaMap();
                default:
                    Debug.LogWarning($"[Unit1MapConfigs] 未知的地图ID: {mapId}");
                    return null;
            }
        }

        /// <summary>
        /// 获取地图的怪物类型列表
        /// </summary>
        public static List<string> GetMapMonsterIds(MapData mapData)
        {
            List<string> monsterIds = new List<string>();

            if (mapData == null || mapData.zones == null) return monsterIds;

            foreach (var zone in mapData.zones)
            {
                if (zone.monsterSpawns == null) continue;

                foreach (var spawn in zone.monsterSpawns)
                {
                    if (!string.IsNullOrEmpty(spawn.monsterId) && !monsterIds.Contains(spawn.monsterId))
                    {
                        monsterIds.Add(spawn.monsterId);
                    }
                }
            }

            return monsterIds;
        }

        /// <summary>
        /// 获取地图中Boss的怪物ID
        /// </summary>
        public static string GetMapBossId(MapData mapData)
        {
            if (mapData == null || mapData.zones == null) return null;

            foreach (var zone in mapData.zones)
            {
                if (zone.zoneType == ZoneType.BossArea && zone.monsterSpawns != null)
                {
                    foreach (var spawn in zone.monsterSpawns)
                    {
                        return spawn.monsterId;
                    }
                }
            }

            return null;
        }

        #endregion
    }
}
