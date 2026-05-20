using UnityEngine;
using System.Collections.Generic;

namespace DaotuGame.Map
{
    /// <summary>
    /// 第一单元地图配置（修正版）
    /// 盘古营地（30x20）：营地中心、灵泉、铁匠铺、村口、采集区
    /// 包含采集点位置、NPC位置、怪物刷新点
    /// </summary>
    public static class Unit1Maps
    {
        #region 常量定义

        // 地图ID
        public const string MAP_PANGU_CAMP = "unit1_pangu_camp";

        // 地图特殊点ID
        public const string POINT_CAMP_CENTER = "camp_center";
        public const string POINT_SPIRIT_SPRING = "spirit_spring";
        public const string POINT_BLACKSMITH = "blacksmith";
        public const string POINT_VILLAGE_ENTRANCE = "village_entrance";
        public const string POINT_GATHERING_AREA = "gathering_area";

        // NPC ID
        public const string NPC_VILLAGE_CHIEF = "village_chief";
        public const string NPC_BLACKSMITH_NPC = "blacksmith_npc";
        public const string NPC_HEALER = "healer";
        public const string NPC_MERCHANT = "merchant";
        public const string NPC_QUEST_GIVER = "quest_giver";

        // 采集点ID
        public const string GATHER_HERB_1 = "herb_1";
        public const string GATHER_HERB_2 = "herb_2";
        public const string GATHER_ORE_1 = "ore_1";
        public const string GATHER_ORE_2 = "ore_2";
        public const string GATHER_WOOD_1 = "wood_1";

        // 怪物ID（引用Unit1MapConfigs中的定义）
        public const string MONSTER_SLIME = "slime";
        public const string MONSTER_WILD_BOAR = "wild_boar";

        #endregion

        #region 地图配置

        /// <summary>
        /// 获取盘古营地地图（30x20）
        /// 包含：营地中心、灵泉、铁匠铺、村口、采集区
        /// </summary>
        public static MapData GetPanguCampMap()
        {
            MapData mapData = ScriptableObject.CreateInstance<MapData>();

            mapData.mapId = MAP_PANGU_CAMP;
            mapData.mapName = "盘古营地";
            mapData.sceneName = "Unit1_PanguCamp";
            mapData.mapSize = new Vector2(30f, 20f);

            // 玩家出生点 - 营地中心
            mapData.playerSpawnPoint = new Vector3(0f, 0f, 0f);

            // 地图边界（30x20）
            mapData.boundaryLeft = -15f;
            mapData.boundaryRight = 15f;
            mapData.boundaryTop = 10f;
            mapData.boundaryBottom = -10f;

            // 区域列表
            mapData.zones = new List<MapZone>();

            // ===== 安全区 - 营地中心 =====
            MapZone campCenter = new MapZone
            {
                zoneName = "营地中心",
                zoneType = ZoneType.SafeArea,
                zoneBounds = new Rect(-6f, -5f, 12f, 10f),
                monsterSpawns = new List<MonsterSpawnData>(),
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(campCenter);

            // ===== 安全区 - 灵泉 =====
            MapZone spiritSpring = new MapZone
            {
                zoneName = "灵泉",
                zoneType = ZoneType.SafeArea,
                zoneBounds = new Rect(5f, 2f, 5f, 5f),
                monsterSpawns = new List<MonsterSpawnData>(),
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(spiritSpring);

            // ===== 安全区 - 铁匠铺 =====
            MapZone blacksmith = new MapZone
            {
                zoneName = "铁匠铺",
                zoneType = ZoneType.SafeArea,
                zoneBounds = new Rect(-12f, 2f, 4f, 4f),
                monsterSpawns = new List<MonsterSpawnData>(),
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(blacksmith);

            // ===== 怪物区 - 营地外围（史莱姆） =====
            List<MonsterSpawnData> slimeSpawns = new List<MonsterSpawnData>
            {
                new MonsterSpawnData
                {
                    monsterId = MONSTER_SLIME,
                    monsterName = "史莱姆",
                    baseLevel = 1,
                    maxCount = 5,
                    spawnInterval = 25f,
                    spawnType = SpawnType.RandomArea,
                    spawnCenter = new Vector2(-10f, -6f),
                    spawnRadius = 4f,
                    autoSpawn = true,
                    fixedSpawnPoints = new List<Vector2>()
                }
            };

            MapZone outerArea = new MapZone
            {
                zoneName = "营地外围",
                zoneType = ZoneType.MonsterArea,
                zoneBounds = new Rect(-14f, -10f, 20f, 8f),
                monsterSpawns = slimeSpawns,
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(outerArea);

            // ===== 怪物区 - 采集区外围（野猪） =====
            List<MonsterSpawnData> boarSpawns = new List<MonsterSpawnData>
            {
                new MonsterSpawnData
                {
                    monsterId = MONSTER_WILD_BOAR,
                    monsterName = "野猪",
                    baseLevel = 2,
                    maxCount = 4,
                    spawnInterval = 30f,
                    spawnType = SpawnType.RandomArea,
                    spawnCenter = new Vector2(10f, -5f),
                    spawnRadius = 4f,
                    autoSpawn = true,
                    fixedSpawnPoints = new List<Vector2>()
                }
            };

            MapZone gatheringZone = new MapZone
            {
                zoneName = "采集区外围",
                zoneType = ZoneType.MonsterArea,
                zoneBounds = new Rect(6f, -10f, 8f, 10f),
                monsterSpawns = boarSpawns,
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(gatheringZone);

            // ===== 特殊区域 - 采集区 =====
            MapZone gatherArea = new MapZone
            {
                zoneName = "采集区",
                zoneType = ZoneType.Special,
                zoneBounds = new Rect(8f, 0f, 6f, 8f),
                monsterSpawns = new List<MonsterSpawnData>(),
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(gatherArea);

            // ===== 特殊区域 - 村口 =====
            MapZone villageEntrance = new MapZone
            {
                zoneName = "村口",
                zoneType = ZoneType.Special,
                zoneBounds = new Rect(-14f, -2f, 3f, 6f),
                monsterSpawns = new List<MonsterSpawnData>(),
                npcPositions = new List<Transform>()
            };
            mapData.zones.Add(villageEntrance);

            // 恢复点
            mapData.recoveryPoints = new List<Transform>();

            return mapData;
        }

        #endregion

        #region 特殊点位置数据

        /// <summary>
        /// 获取营地中心位置
        /// </summary>
        public static Vector3 GetCampCenterPosition()
        {
            return new Vector3(0f, 0f, 0f);
        }

        /// <summary>
        /// 获取灵泉位置
        /// </summary>
        public static Vector3 GetSpiritSpringPosition()
        {
            return new Vector3(7f, 4f, 0f);
        }

        /// <summary>
        /// 获取铁匠铺位置
        /// </summary>
        public static Vector3 GetBlacksmithPosition()
        {
            return new Vector3(-10f, 4f, 0f);
        }

        /// <summary>
        /// 获取村口位置
        /// </summary>
        public static Vector3 GetVillageEntrancePosition()
        {
            return new Vector3(-13f, 1f, 0f);
        }

        /// <summary>
        /// 获取采集区位置
        /// </summary>
        public static Vector3 GetGatheringAreaPosition()
        {
            return new Vector3(11f, 4f, 0f);
        }

        #endregion

        #region NPC位置数据

        /// <summary>
        /// 获取所有NPC位置配置
        /// 返回NPC ID和对应的世界坐标
        /// </summary>
        public static Dictionary<string, Vector3> GetNPCPositions()
        {
            return new Dictionary<string, Vector3>
            {
                // 村长 - 营地中心（玩家出生点旁边）
                { NPC_VILLAGE_CHIEF, new Vector3(3f, 2f, 0f) },
                // 铁匠 - 营地中心右侧
                { NPC_BLACKSMITH_NPC, new Vector3(6f, 0f, 0f) },
                // 治疗师 - 营地中心左侧
                { NPC_HEALER, new Vector3(-4f, 0f, 0f) },
                // 商人 - 营地中心上方
                { NPC_MERCHANT, new Vector3(0f, 4f, 0f) },
                // 任务发布者 - 营地中心下方
                { NPC_QUEST_GIVER, new Vector3(0f, -4f, 0f) }
            };
        }

        #endregion

        #region 采集点位置数据

        /// <summary>
        /// 获取所有采集点位置配置
        /// 返回采集点ID和对应的世界坐标
        /// </summary>
        public static Dictionary<string, Vector3> GetGatherPointPositions()
        {
            return new Dictionary<string, Vector3>
            {
                // 草药采集点
                { GATHER_HERB_1, new Vector3(9f, 2f, 0f) },
                { GATHER_HERB_2, new Vector3(12f, 6f, 0f) },
                // 矿石采集点
                { GATHER_ORE_1, new Vector3(10f, 1f, 0f) },
                { GATHER_ORE_2, new Vector3(13f, 3f, 0f) },
                // 木材采集点
                { GATHER_WOOD_1, new Vector3(11f, 5f, 0f) }
            };
        }

        #endregion

        #region 怪物刷新点数据

        /// <summary>
        /// 获取所有怪物固定刷新点
        /// </summary>
        public static Dictionary<string, List<Vector2>> GetMonsterFixedSpawnPoints()
        {
            return new Dictionary<string, List<Vector2>>
            {
                // 史莱姆刷新点（营地外围）
                {
                    MONSTER_SLIME,
                    new List<Vector2>
                    {
                        new Vector2(-12f, -7f),
                        new Vector2(-8f, -8f),
                        new Vector2(-10f, -5f),
                        new Vector2(-6f, -7f),
                        new Vector2(-9f, -9f)
                    }
                },
                // 野猪刷新点（采集区外围）
                {
                    MONSTER_WILD_BOAR,
                    new List<Vector2>
                    {
                        new Vector2(8f, -7f),
                        new Vector2(11f, -6f),
                        new Vector2(10f, -9f),
                        new Vector2(13f, -7f)
                    }
                }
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
                case MAP_PANGU_CAMP:
                    return GetPanguCampMap();
                default:
                    Debug.LogWarning($"[Unit1Maps] 未知的地图ID: {mapId}");
                    return null;
            }
        }

        /// <summary>
        /// 获取所有第一单元地图ID
        /// </summary>
        public static List<string> GetAllMapIds()
        {
            return new List<string>
            {
                MAP_PANGU_CAMP
            };
        }

        #endregion
    }
}
