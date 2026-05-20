using UnityEngine;
using System.Collections.Generic;

namespace DaotuGame.Map
{
    /// <summary>
    /// 第二单元地图配置 - 五行之地
    /// 包含5张五行属性地图：
    /// 金戈荒原（40x30）、青木林海（40x30）、玄水冰原（40x30）、
    /// 赤火熔岩（40x30）、厚土丘陵（40x30）
    /// 每张地图包含：安全区（灵泉+NPC）、野怪区（五行混沌兽刷新）、
    /// 关卡点（完成解锁下一张）、传送门（连接下一张地图）
    /// </summary>
    public static class Unit2Maps
    {
        #region 常量定义

        // 地图ID
        public const string MAP_METAL_WASTELAND = "unit2_metal_wasteland";    // 金戈荒原
        public const string MAP_WOOD_FOREST = "unit2_wood_forest";            // 青木林海
        public const string MAP_WATER_GLACIER = "unit2_water_glacier";        // 玄水冰原
        public const string MAP_FIRE_VOLCANO = "unit2_fire_volcano";          // 赤火熔岩
        public const string MAP_EARTH_HILLS = "unit2_earth_hills";            // 厚土丘陵

        // 地图名称
        public const string NAME_METAL_WASTELAND = "金戈荒原";
        public const string NAME_WOOD_FOREST = "青木林海";
        public const string NAME_WATER_GLACIER = "玄水冰原";
        public const string NAME_FIRE_VOLCANO = "赤火熔岩";
        public const string NAME_EARTH_HILLS = "厚土丘陵";

        // 场景名称
        public const string SCENE_METAL_WASTELAND = "Unit2_MetalWasteland";
        public const string SCENE_WOOD_FOREST = "Unit2_WoodForest";
        public const string SCENE_WATER_GLACIER = "Unit2_WaterGlacier";
        public const string SCENE_FIRE_VOLCANO = "Unit2_FireVolcano";
        public const string SCENE_EARTH_HILLS = "Unit2_EarthHills";

        // 怪物ID
        public const string MONSTER_CHAOS_METAL = "chaos_beast_metal";
        public const string MONSTER_CHAOS_WOOD = "chaos_beast_wood";
        public const string MONSTER_CHAOS_WATER = "chaos_beast_water";
        public const string MONSTER_CHAOS_FIRE = "chaos_beast_fire";
        public const string MONSTER_CHAOS_EARTH = "chaos_beast_earth";
        public const string MONSTER_CHAOS_KING = "chaos_beast_king";

        // NPC ID
        public const string NPC_METAL_ELDER = "metal_elder";
        public const string NPC_WOOD_ELDER = "wood_elder";
        public const string NPC_WATER_ELDER = "water_elder";
        public const string NPC_FIRE_ELDER = "fire_elder";
        public const string NPC_EARTH_ELDER = "earth_elder";

        // 地图尺寸
        public const float MAP_WIDTH = 40f;
        public const float MAP_HEIGHT = 30f;

        #endregion

        #region 地图配置方法

        /// <summary>
        /// 获取金戈荒原地图（40x30）
        /// 金属性地图，安全区在左下，野怪区在中央和右侧
        /// </summary>
        public static MapData GetMetalWastelandMap()
        {
            MapData mapData = CreateBaseMap(
                MAP_METAL_WASTELAND, NAME_METAL_WASTELAND, SCENE_METAL_WASTELAND,
                new Vector3(-16f, -12f, 0f)
            );

            // 安全区 - 金灵泉营地
            AddSafeZone(mapData, "金灵泉营地", new Rect(-20f, -15f, 10f, 8f));

            // 野怪区 - 荒原外围（混沌兽·金）
            AddMonsterZone(mapData, "荒原外围", new Rect(-18f, -5f, 16f, 14f),
                MONSTER_CHAOS_METAL, "混沌兽·金", 10, 6, 30f,
                new Vector2(-10f, 2f), 6f);

            // 野怪区 - 荒原深处（混沌兽·金 + 混沌兽·土）
            AddMonsterZone(mapData, "荒原深处", new Rect(0f, -5f, 18f, 14f),
                MONSTER_CHAOS_METAL, "混沌兽·金", 12, 4, 35f,
                new Vector2(10f, 2f), 6f);

            // 关卡点 - 金之试炼
            AddBossZone(mapData, "金之试炼", new Rect(12f, 6f, 8f, 8f),
                MONSTER_CHAOS_METAL, "混沌兽·金(精英)", 15, 1, 120f,
                new Vector2(16f, 10f));

            return mapData;
        }

        /// <summary>
        /// 获取青木林海地图（40x30）
        /// 木属性地图，安全区在左下，野怪区遍布林中
        /// </summary>
        public static MapData GetWoodForestMap()
        {
            MapData mapData = CreateBaseMap(
                MAP_WOOD_FOREST, NAME_WOOD_FOREST, SCENE_WOOD_FOREST,
                new Vector3(-16f, -12f, 0f)
            );

            // 安全区 - 木灵泉营地
            AddSafeZone(mapData, "木灵泉营地", new Rect(-20f, -15f, 10f, 8f));

            // 野怪区 - 密林外围（混沌兽·木）
            AddMonsterZone(mapData, "密林外围", new Rect(-18f, -5f, 16f, 14f),
                MONSTER_CHAOS_WOOD, "混沌兽·木", 10, 6, 30f,
                new Vector2(-10f, 2f), 6f);

            // 野怪区 - 密林深处
            AddMonsterZone(mapData, "密林深处", new Rect(0f, -5f, 18f, 14f),
                MONSTER_CHAOS_WOOD, "混沌兽·木", 12, 4, 35f,
                new Vector2(10f, 2f), 6f);

            // 关卡点 - 木之试炼
            AddBossZone(mapData, "木之试炼", new Rect(12f, 6f, 8f, 8f),
                MONSTER_CHAOS_WOOD, "混沌兽·木(精英)", 15, 1, 120f,
                new Vector2(16f, 10f));

            return mapData;
        }

        /// <summary>
        /// 获取玄水冰原地图（40x30）
        /// 水属性地图，安全区在左下，野怪区在冰原上
        /// </summary>
        public static MapData GetWaterGlacierMap()
        {
            MapData mapData = CreateBaseMap(
                MAP_WATER_GLACIER, NAME_WATER_GLACIER, SCENE_WATER_GLACIER,
                new Vector3(-16f, -12f, 0f)
            );

            // 安全区 - 水灵泉营地
            AddSafeZone(mapData, "水灵泉营地", new Rect(-20f, -15f, 10f, 8f));

            // 野怪区 - 冰原外围（混沌兽·水）
            AddMonsterZone(mapData, "冰原外围", new Rect(-18f, -5f, 16f, 14f),
                MONSTER_CHAOS_WATER, "混沌兽·水", 10, 6, 30f,
                new Vector2(-10f, 2f), 6f);

            // 野怪区 - 冰原深处
            AddMonsterZone(mapData, "冰原深处", new Rect(0f, -5f, 18f, 14f),
                MONSTER_CHAOS_WATER, "混沌兽·水", 12, 4, 35f,
                new Vector2(10f, 2f), 6f);

            // 关卡点 - 水之试炼
            AddBossZone(mapData, "水之试炼", new Rect(12f, 6f, 8f, 8f),
                MONSTER_CHAOS_WATER, "混沌兽·水(精英)", 15, 1, 120f,
                new Vector2(16f, 10f));

            return mapData;
        }

        /// <summary>
        /// 获取赤火熔岩地图（40x30）
        /// 火属性地图，安全区在左下，野怪区在熔岩地带
        /// </summary>
        public static MapData GetFireVolcanoMap()
        {
            MapData mapData = CreateBaseMap(
                MAP_FIRE_VOLCANO, NAME_FIRE_VOLCANO, SCENE_FIRE_VOLCANO,
                new Vector3(-16f, -12f, 0f)
            );

            // 安全区 - 火灵泉营地
            AddSafeZone(mapData, "火灵泉营地", new Rect(-20f, -15f, 10f, 8f));

            // 野怪区 - 熔岩外围（混沌兽·火）
            AddMonsterZone(mapData, "熔岩外围", new Rect(-18f, -5f, 16f, 14f),
                MONSTER_CHAOS_FIRE, "混沌兽·火", 10, 6, 30f,
                new Vector2(-10f, 2f), 6f);

            // 野怪区 - 熔岩深处
            AddMonsterZone(mapData, "熔岩深处", new Rect(0f, -5f, 18f, 14f),
                MONSTER_CHAOS_FIRE, "混沌兽·火", 12, 4, 35f,
                new Vector2(10f, 2f), 6f);

            // 关卡点 - 火之试炼
            AddBossZone(mapData, "火之试炼", new Rect(12f, 6f, 8f, 8f),
                MONSTER_CHAOS_FIRE, "混沌兽·火(精英)", 15, 1, 120f,
                new Vector2(16f, 10f));

            return mapData;
        }

        /// <summary>
        /// 获取厚土丘陵地图（40x30）
        /// 土属性地图，安全区在左下，野怪区在丘陵地带
        /// 包含五行混沌兽王Boss
        /// </summary>
        public static MapData GetEarthHillsMap()
        {
            MapData mapData = CreateBaseMap(
                MAP_EARTH_HILLS, NAME_EARTH_HILLS, SCENE_EARTH_HILLS,
                new Vector3(-16f, -12f, 0f)
            );

            // 安全区 - 土灵泉营地
            AddSafeZone(mapData, "土灵泉营地", new Rect(-20f, -15f, 10f, 8f));

            // 野怪区 - 丘陵外围（混沌兽·土）
            AddMonsterZone(mapData, "丘陵外围", new Rect(-18f, -5f, 16f, 14f),
                MONSTER_CHAOS_EARTH, "混沌兽·土", 10, 6, 30f,
                new Vector2(-10f, 2f), 6f);

            // 野怪区 - 丘陵深处
            AddMonsterZone(mapData, "丘陵深处", new Rect(0f, -5f, 18f, 14f),
                MONSTER_CHAOS_EARTH, "混沌兽·土", 12, 4, 35f,
                new Vector2(10f, 2f), 6f);

            // 关卡点 - 土之试炼
            AddBossZone(mapData, "土之试炼", new Rect(12f, 6f, 8f, 8f),
                MONSTER_CHAOS_EARTH, "混沌兽·土(精英)", 15, 1, 120f,
                new Vector2(16f, 10f));

            // Boss区 - 五行混沌兽王（需要完成所有五行试炼后解锁）
            List<MonsterSpawnData> kingSpawns = new List<MonsterSpawnData>
            {
                new MonsterSpawnData
                {
                    monsterId = MONSTER_CHAOS_KING,
                    monsterName = "五行混沌兽王",
                    baseLevel = 20,
                    maxCount = 1,
                    spawnInterval = 300f,
                    spawnType = SpawnType.Boss,
                    spawnCenter = new Vector2(0f, 12f),
                    spawnRadius = 0f,
                    autoSpawn = false,
                    fixedSpawnPoints = new List<Vector2>
                    {
                        new Vector2(0f, 12f)
                    }
                }
            };

            MapZone bossZone = new MapZone
            {
                zoneName = "混沌兽王巢穴",
                zoneType = ZoneType.BossArea,
                zoneBounds = new Rect(-6f, 8f, 12f, 6f),
                monsterSpawns = kingSpawns,
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(bossZone);

            return mapData;
        }

        #endregion

        #region 地图创建辅助方法

        /// <summary>
        /// 创建基础地图框架（40x30）
        /// </summary>
        private static MapData CreateBaseMap(string mapId, string mapName, string sceneName, Vector3 spawnPoint)
        {
            MapData mapData = ScriptableObject.CreateInstance<MapData>();

            mapData.mapId = mapId;
            mapData.mapName = mapName;
            mapData.sceneName = sceneName;
            mapData.mapSize = new Vector2(MAP_WIDTH, MAP_HEIGHT);

            mapData.playerSpawnPoint = spawnPoint;

            // 地图边界（40x30）
            mapData.boundaryLeft = -20f;
            mapData.boundaryRight = 20f;
            mapData.boundaryTop = 15f;
            mapData.boundaryBottom = -15f;

            mapData.zones = new List<MapZone>();
            mapData.recoveryPoints = new List<Transform>();

            return mapData;
        }

        /// <summary>
        /// 添加安全区（灵泉+NPC）
        /// </summary>
        private static void AddSafeZone(MapData mapData, string zoneName, Rect bounds)
        {
            MapZone safeZone = new MapZone
            {
                zoneName = zoneName,
                zoneType = ZoneType.SafeArea,
                zoneBounds = bounds,
                monsterSpawns = new List<MonsterSpawnData>(),
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(safeZone);
        }

        /// <summary>
        /// 添加野怪区
        /// </summary>
        private static void AddMonsterZone(MapData mapData, string zoneName, Rect bounds,
            string monsterId, string monsterName, int baseLevel, int maxCount,
            float spawnInterval, Vector2 spawnCenter, float spawnRadius)
        {
            List<MonsterSpawnData> spawns = new List<MonsterSpawnData>
            {
                new MonsterSpawnData
                {
                    monsterId = monsterId,
                    monsterName = monsterName,
                    baseLevel = baseLevel,
                    maxCount = maxCount,
                    spawnInterval = spawnInterval,
                    spawnType = SpawnType.RandomArea,
                    spawnCenter = spawnCenter,
                    spawnRadius = spawnRadius,
                    autoSpawn = true,
                    fixedSpawnPoints = new List<Vector2>()
                }
            };

            MapZone monsterZone = new MapZone
            {
                zoneName = zoneName,
                zoneType = ZoneType.MonsterArea,
                zoneBounds = bounds,
                monsterSpawns = spawns,
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(monsterZone);
        }

        /// <summary>
        /// 添加关卡点（精英怪/Boss区域）
        /// </summary>
        private static void AddBossZone(MapData mapData, string zoneName, Rect bounds,
            string monsterId, string monsterName, int baseLevel, int maxCount,
            float spawnInterval, Vector2 spawnCenter)
        {
            List<MonsterSpawnData> spawns = new List<MonsterSpawnData>
            {
                new MonsterSpawnData
                {
                    monsterId = monsterId,
                    monsterName = monsterName,
                    baseLevel = baseLevel,
                    maxCount = maxCount,
                    spawnInterval = spawnInterval,
                    spawnType = SpawnType.Boss,
                    spawnCenter = spawnCenter,
                    spawnRadius = 0f,
                    autoSpawn = true,
                    fixedSpawnPoints = new List<Vector2>
                    {
                        spawnCenter
                    }
                }
            };

            MapZone bossZone = new MapZone
            {
                zoneName = zoneName,
                zoneType = ZoneType.BossArea,
                zoneBounds = bounds,
                monsterSpawns = spawns,
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(bossZone);
        }

        #endregion

        #region 传送门配置

        /// <summary>
        /// 获取传送门配置列表
        /// 定义每张地图的传送门连接关系
        /// </summary>
        public static List<GateConfig> GetGateConfigs()
        {
            return new List<GateConfig>
            {
                // 金戈荒原 -> 青木林海
                new GateConfig
                {
                    fromMapId = MAP_METAL_WASTELAND,
                    targetMapId = MAP_WOOD_FOREST,
                    targetMapName = NAME_WOOD_FOREST,
                    targetSceneName = SCENE_WOOD_FOREST,
                    requiredLevel = 10,
                    requiredQuest = "",
                    gatePosition = new Vector3(18f, 0f, 0f)
                },
                // 青木林海 -> 玄水冰原
                new GateConfig
                {
                    fromMapId = MAP_WOOD_FOREST,
                    targetMapId = MAP_WATER_GLACIER,
                    targetMapName = NAME_WATER_GLACIER,
                    targetSceneName = SCENE_WATER_GLACIER,
                    requiredLevel = 12,
                    requiredQuest = "",
                    gatePosition = new Vector3(18f, 0f, 0f)
                },
                // 玄水冰原 -> 赤火熔岩
                new GateConfig
                {
                    fromMapId = MAP_WATER_GLACIER,
                    targetMapId = MAP_FIRE_VOLCANO,
                    targetMapName = NAME_FIRE_VOLCANO,
                    targetSceneName = SCENE_FIRE_VOLCANO,
                    requiredLevel = 14,
                    requiredQuest = "",
                    gatePosition = new Vector3(18f, 0f, 0f)
                },
                // 赤火熔岩 -> 厚土丘陵
                new GateConfig
                {
                    fromMapId = MAP_FIRE_VOLCANO,
                    targetMapId = MAP_EARTH_HILLS,
                    targetMapName = NAME_EARTH_HILLS,
                    targetSceneName = SCENE_EARTH_HILLS,
                    requiredLevel = 16,
                    requiredQuest = "",
                    gatePosition = new Vector3(18f, 0f, 0f)
                }
            };
        }

        /// <summary>
        /// 获取指定地图的传送门配置
        /// </summary>
        public static List<GateConfig> GetGatesForMap(string mapId)
        {
            List<GateConfig> gates = new List<GateConfig>();
            foreach (var gate in GetGateConfigs())
            {
                if (gate.fromMapId == mapId)
                {
                    gates.Add(gate);
                }
            }
            return gates;
        }

        #endregion

        #region NPC位置配置

        /// <summary>
        /// 获取所有五行之地NPC位置
        /// </summary>
        public static Dictionary<string, Vector3> GetNPCPositions()
        {
            return new Dictionary<string, Vector3>
            {
                // 金长老 - 金灵泉营地
                { NPC_METAL_ELDER, new Vector3(-17f, -12f, 0f) },
                // 木长老 - 木灵泉营地
                { NPC_WOOD_ELDER, new Vector3(-17f, -12f, 0f) },
                // 水长老 - 水灵泉营地
                { NPC_WATER_ELDER, new Vector3(-17f, -12f, 0f) },
                // 火长老 - 火灵泉营地
                { NPC_FIRE_ELDER, new Vector3(-17f, -12f, 0f) },
                // 土长老 - 土灵泉营地
                { NPC_EARTH_ELDER, new Vector3(-17f, -12f, 0f) }
            };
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
                case MAP_METAL_WASTELAND:
                    return GetMetalWastelandMap();
                case MAP_WOOD_FOREST:
                    return GetWoodForestMap();
                case MAP_WATER_GLACIER:
                    return GetWaterGlacierMap();
                case MAP_FIRE_VOLCANO:
                    return GetFireVolcanoMap();
                case MAP_EARTH_HILLS:
                    return GetEarthHillsMap();
                default:
                    Debug.LogWarning($"[Unit2Maps] 未知的地图ID: {mapId}");
                    return null;
            }
        }

        /// <summary>
        /// 获取所有第二单元地图ID
        /// </summary>
        public static List<string> GetAllMapIds()
        {
            return new List<string>
            {
                MAP_METAL_WASTELAND,
                MAP_WOOD_FOREST,
                MAP_WATER_GLACIER,
                MAP_FIRE_VOLCANO,
                MAP_EARTH_HILLS
            };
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
        /// 获取地图顺序（解锁顺序）
        /// </summary>
        public static List<string> GetMapOrder()
        {
            return new List<string>
            {
                MAP_METAL_WASTELAND,
                MAP_WOOD_FOREST,
                MAP_WATER_GLACIER,
                MAP_FIRE_VOLCANO,
                MAP_EARTH_HILLS
            };
        }

        #endregion

        #region 传送门配置数据结构

        /// <summary>
        /// 传送门配置数据
        /// </summary>
        [System.Serializable]
        public class GateConfig
        {
            public string fromMapId;          // 来源地图ID
            public string targetMapId;        // 目标地图ID
            public string targetMapName;      // 目标地图名称
            public string targetSceneName;    // 目标场景名称
            public int requiredLevel;         // 需要等级
            public string requiredQuest;      // 需要完成的任务
            public Vector3 gatePosition;      // 传送门位置
        }

        #endregion
    }
}
