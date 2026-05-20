using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Player;
using DaotuGame.Enemy;
using DaotuGame.Items;
using DaotuGame.UI;
using DaotuGame.Tutorial;
using DaotuGame.NPC;
using DaotuGame.Systems;
using DaotuGame.Quest;
using DaotuGame.Combat;
using DaotuGame.Map;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaotuGame.Core
{
    /// <summary>
    /// 场景生成器 - 一键生成游戏场景
    /// 在编辑器模式下使用，生成地图、玩家、敌人等所有物体
    /// 支持第一单元（盘古营地，1-8级）和第二单元（五行之地，8-25级）
    /// </summary>
    public class SceneGenerator : MonoBehaviour
    {
        [Header("地图设置")]
        public float groundWidth = 40f;
        public float groundHeight = 30f;
        public Color groundColor = new Color(0.18f, 0.35f, 0.15f);
        public Color wallColor = new Color(0.36f, 0.23f, 0.12f);
        public float wallThickness = 2f;

        [Header("玩家设置")]
        public float playerMoveSpeed = 5f;
        public int playerMaxHealth = 100;

        [Header("敌人设置")]
        public int enemyCount = 4; // 默认4只原始兽
        public int enemyHealth = 30;
        public int enemyAttack = 5;
        public int enemyDefense = 2;
        public int enemyExpReward = 15;
        public Color enemyColor = new Color(0.55f, 0.4f, 0.25f); // 原始兽棕色

        [Header("摄像机设置")]
        public float cameraSize = 18f;

        [Header("地图设置")]
        public bool useMapSystem = true;
        public MapData currentMapData;
        public MonsterDatabase currentMonsterDatabase;

        [Header("单元选择")]
        public int currentUnit = 1;  // 1=第一单元，2=第二单元

        [Header("第一单元地图")]
        public MapData panguCampMap;

        [Header("第二单元地图")]
        public MapData metalWastelandMap;
        public MapData woodForestMap;
        public MapData waterGlacierMap;
        public MapData fireVolcanoMap;
        public MapData earthHillsMap;

        [Header("教程设置")]
        public Vector3 tutorialMoveTarget = new Vector3(5f, 0f, 0f); // 教程移动目标位置

#if UNITY_EDITOR
        [ContextMenu("生成完整场景")]
        public void GenerateScene()
        {
            ClearScene();
            CreateGameManager();
            CreateObjectPool();

            if (currentUnit == 1)
            {
                // 第一单元：盘古营地场景（1-8级）
                CreateUnit1Scene();
            }
            else if (currentUnit == 2)
            {
                // 第二单元：五行之地场景（8-25级）
                CreateUnit2Scene();
            }

            // 生成完成后绑定 GameManager 的 Player 引用
            var playerObj = GameObject.Find("Player");
            if (playerObj != null)
            {
                var gm = GameManager.Instance;
                if (gm != null)
                {
                    gm.Player = playerObj.GetComponent<PlayerController>();
                }
            }

            // 绑定 SaveSystem 引用
            var saveSystem = FindObjectOfType<SaveSystem>();
            if (saveSystem != null)
            {
                // 延迟一帧绑定，确保所有对象已初始化
                EditorApplication.delayCall += () =>
                {
                    saveSystem.BindReferences();
                };
            }

            Debug.Log($"场景生成完成！（单元 {currentUnit}）");
        }

        [ContextMenu("清空场景")]
        public void ClearScene()
        {
            var allObjects = FindObjectsOfType<GameObject>();
            foreach (var obj in allObjects)
            {
                if (obj.CompareTag("MainCamera")) continue;
                if (obj == this.gameObject) continue; // 保留 SceneGenerator 自身
                DestroyImmediate(obj);
            }
            Debug.Log("场景已清空");
        }

        #region 第一单元：盘古营地（1-8级）

        /// <summary>
        /// 创建第一单元场景 - 盘古营地
        /// 地图：30x20，玩家出生点(0,2,0)
        /// 包含：NPC、采集点、原始兽、波次防守、教程系统
        /// </summary>
        private void CreateUnit1Scene()
        {
            // 创建盘古营地地图
            CreatePanguCampMap();
            CreatePlayer();
            CreateGatheringNodes();
            CreatePrimalBeasts(); // 创建原始兽（村口4只）
            CreateWaveDefenseManager();
            CreateAltar();
            CreateSpawnPoints();
            SetupWaveData();
            CreateWaveDefenseUI();
            CreateWaveTrigger();
            CreateHUD();
            CreateDialogueUI();
            CreateQuestTrackerUI();
            CreatePauseMenu();
            CreateInventoryUI();
            CreateTutorialManager();
            CreateStepTutorial();
            CreateCraftingSystem();
            CreateExperienceReward();
            CreateSaveSystem();
            CreateQuestManager();
            CreateNPCs();
            SetupCamera();

            // 地图系统初始化
            if (useMapSystem)
            {
                CreateMonsterSpawnManager();
                CreateMapBoundaries();
            }
        }

        /// <summary>
        /// 创建盘古营地地图（30x20）
        /// </summary>
        private void CreatePanguCampMap()
        {
            // 盘古营地地面（30x20）
            GameObject ground = Create2DSprite("Ground", Vector3.zero,
                new Vector3(30f, 20f, 1f), new Color(0.2f, 0.35f, 0.18f), "Ground");

            // 创建边界墙
            CreatePanguCampWalls();

            Debug.Log("盘古营地地图创建完成（30x20）");
        }

        /// <summary>
        /// 创建盘古营地边界墙（30x20）
        /// </summary>
        private void CreatePanguCampWalls()
        {
            float width = 30f;
            float height = 20f;
            float thickness = 2f;

            CreateWall("Wall_Top", new Vector3(0, height / 2, 0),
                new Vector3(width + thickness * 2, thickness, 1f));
            CreateWall("Wall_Bottom", new Vector3(0, -height / 2, 0),
                new Vector3(width + thickness * 2, thickness, 1f));
            CreateWall("Wall_Left", new Vector3(-width / 2, 0, 0),
                new Vector3(thickness, height + thickness * 2, 1f));
            CreateWall("Wall_Right", new Vector3(width / 2, 0, 0),
                new Vector3(thickness, height + thickness * 2, 1f));

            Debug.Log("盘古营地边界墙创建完成");
        }

        /// <summary>
        /// 创建NPC - 第一单元NPC：村长、铁匠、治疗师、商人、任务发布者
        /// 使用 Unit1Maps.GetNPCPositions() 获取固定位置
        /// </summary>
        private void CreateNPCs()
        {
            if (currentUnit == 1)
            {
                // 第一单元：盘古营地NPC
                var npcPositions = Unit1Maps.GetNPCPositions();
                Debug.Log($"[CreateNPCs] NPC位置数据加载完成，共{npcPositions.Count}个NPC");

                // 创建任务链（村长主线）
                var questChain = CreateUnit1QuestChain();

                // 村长（任务NPC）- 营地中心，持有主线任务
                if (npcPositions.TryGetValue(Unit1Maps.NPC_VILLAGE_CHIEF, out Vector3 chiefPos))
                {
                    try
                    {
                        var chiefObj = NPCFactory.CreateNPC("村长", NPCType.Quest, chiefPos);
                        var chiefQuest = chiefObj.GetComponent<QuestNPC>();
                        if (chiefQuest != null && questChain.Count > 0)
                        {
                            chiefQuest.availableQuests.Add(questChain[0]);
                            chiefQuest.questAvailableDialogue = CreateDialogue("chief_quest",
                                "村长", $"年轻的守护者，欢迎来到盘古营地！\n\n{questChain[0].description}",
                                new string[] { "我愿意帮忙！" }, new DialogueAction[] { DialogueAction.AcceptQuest });
                            chiefQuest.defaultDialogue = CreateDialogue("chief_default",
                                "村长", "营地的一切都还好，继续努力吧！");
                            Debug.Log($"村长已配置任务：{questChain[0].questName}");
                        }
                    }
                    catch (System.Exception e) { Debug.LogError($"创建村长失败: {e.Message}"); }
                }

                // 任务发布者 - 村口，持有击杀任务
                if (npcPositions.TryGetValue(Unit1Maps.NPC_QUEST_GIVER, out Vector3 questGiverPos))
                {
                    try
                    {
                        var questGiverObj = NPCFactory.CreateNPC("任务发布者", NPCType.Quest, questGiverPos);
                        var questGiverNpc = questGiverObj.GetComponent<QuestNPC>();
                        if (questGiverNpc != null && questChain.Count > 1)
                        {
                            questGiverNpc.availableQuests.Add(questChain[1]);
                            questGiverNpc.questAvailableDialogue = CreateDialogue("questgiver_quest",
                                "任务发布者", $"守卫者，村口最近不太平！\n\n{questChain[1].description}",
                                new string[] { "交给我吧！" }, new DialogueAction[] { DialogueAction.AcceptQuest });
                            questGiverNpc.defaultDialogue = CreateDialogue("questgiver_default",
                                "任务发布者", "村口暂时安全，感谢你的守护！");
                            Debug.Log($"任务发布者已配置任务：{questChain[1].questName}");
                        }
                    }
                    catch (System.Exception e) { Debug.LogError($"创建任务发布者失败: {e.Message}"); }
                }

                // 铁匠 - 铁匠铺
                if (npcPositions.TryGetValue(Unit1Maps.NPC_BLACKSMITH_NPC, out Vector3 blacksmithPos))
                {
                    try
                    {
                        var smithObj = NPCFactory.CreateNPC("铁匠", NPCType.Blacksmith, blacksmithPos);
                        var smithNpc = smithObj.GetComponent<NPCBase>();
                        if (smithNpc != null)
                        {
                            smithNpc.defaultDialogue = CreateDialogue("blacksmith_default",
                                "铁匠", "我是营地的铁匠，有什么需要锻造的尽管说！\n采集灵草和矿石可以制作药水和装备。");
                        }
                        Debug.Log("铁匠创建完成");
                    }
                    catch (System.Exception e) { Debug.LogError($"创建铁匠失败: {e.Message}"); }
                }

                // 治疗师 - 灵泉旁
                if (npcPositions.TryGetValue(Unit1Maps.NPC_HEALER, out Vector3 healerPos))
                {
                    try
                    {
                        var healerObj = NPCFactory.CreateNPC("治疗师", NPCType.Heal, healerPos);
                        var healerNpc = healerObj.GetComponent<NPCBase>();
                        if (healerNpc != null)
                        {
                            healerNpc.defaultDialogue = CreateDialogue("healer_default",
                                "治疗师", "灵泉的力量可以治愈你的伤痛。\n靠近灵泉就能恢复体力。");
                        }
                        Debug.Log("治疗师创建完成");
                    }
                    catch (System.Exception e) { Debug.LogError($"创建治疗师失败: {e.Message}"); }
                }

                // 商人 - 营地中心
                if (npcPositions.TryGetValue(Unit1Maps.NPC_MERCHANT, out Vector3 merchantPos))
                {
                    try
                    {
                        var merchantObj = NPCFactory.CreateNPC("商人", NPCType.Shop, merchantPos);
                        var merchantNpc = merchantObj.GetComponent<NPCBase>();
                        if (merchantNpc != null)
                        {
                            merchantNpc.defaultDialogue = CreateDialogue("merchant_default",
                                "商人", "欢迎光临！我是营地的商人。\n以后会有更多商品出售，敬请期待！");
                        }
                        Debug.Log("商人创建完成");
                    }
                    catch (System.Exception e) { Debug.LogError($"创建商人失败: {e.Message}"); }
                }

                Debug.Log($"第一单元NPC创建完成（{npcPositions.Count}个NPC）");
            }
            else if (currentUnit == 2)
            {
                // 第二单元：五行之地NPC（当前地图的长老）
                var npcPositions = Unit2Maps.GetNPCPositions();

                // 根据当前地图创建对应长老
                string elderNpcId = "";
                string elderName = "";
                switch (currentMapData?.mapId)
                {
                    case Unit2Maps.MAP_METAL_WASTELAND:
                        elderNpcId = Unit2Maps.NPC_METAL_ELDER;
                        elderName = "金长老";
                        break;
                    case Unit2Maps.MAP_WOOD_FOREST:
                        elderNpcId = Unit2Maps.NPC_WOOD_ELDER;
                        elderName = "木长老";
                        break;
                    case Unit2Maps.MAP_WATER_GLACIER:
                        elderNpcId = Unit2Maps.NPC_WATER_ELDER;
                        elderName = "水长老";
                        break;
                    case Unit2Maps.MAP_FIRE_VOLCANO:
                        elderNpcId = Unit2Maps.NPC_FIRE_ELDER;
                        elderName = "火长老";
                        break;
                    case Unit2Maps.MAP_EARTH_HILLS:
                        elderNpcId = Unit2Maps.NPC_EARTH_ELDER;
                        elderName = "土长老";
                        break;
                    default:
                        // 默认创建金长老
                        elderNpcId = Unit2Maps.NPC_METAL_ELDER;
                        elderName = "金长老";
                        break;
                }

                if (npcPositions.TryGetValue(elderNpcId, out Vector3 elderPos))
                {
                    NPCFactory.CreateNPC(elderName, NPCType.Lore, elderPos);
                }

                Debug.Log($"第二单元NPC创建完成（{elderName}）");
            }
        }

        #endregion

        #region 第二单元：五行之地（8-25级）

        /// <summary>
        /// 创建第二单元场景 - 五行之地
        /// 5张地图：金戈荒原、青木林海、玄水冰原、赤火熔岩、厚土丘陵
        /// 包含：五行技能系统、迷雾系统、传送门系统
        /// </summary>
        private void CreateUnit2Scene()
        {
            // 检查是否完成第一单元
            if (!IsUnit1Completed())
            {
                Debug.LogWarning("需完成第一单元Boss战才能进入第二单元！");
                EditorUtility.DisplayDialog("区域锁定", "需完成第一单元Boss战才能进入第二单元！", "确定");
                return;
            }

            // 默认加载金戈荒原作为初始地图
            currentMapData = Unit2Maps.GetMetalWastelandMap();

            // 创建五行之地地图
            CreateFiveElementMap();

            // 创建玩家（含五行技能系统）
            CreatePlayer();
            AddFiveElementSystems();

            // 创建迷雾系统
            CreateFogOfWarSystem();

            // 创建传送门
            CreateMapTransitionGates();

            // 创建NPC
            CreateNPCs();

            // 创建UI
            CreateHUD();
            CreateDialogueUI();
            CreateQuestTrackerUI();
            CreatePauseMenu();
            CreateInventoryUI();
            CreateFiveElementUI();
            CreateSkillBarUI();

            // 创建系统
            CreateSaveSystem();
            CreateQuestManager();
            CreateMonsterSpawnManager();
            CreateExperienceReward();

            // 设置摄像机
            SetupCamera();

            // 创建地图边界
            CreateMapBoundaries();

            Debug.Log("第二单元五行之地场景创建完成");
        }

        /// <summary>
        /// 创建五行之地地图（40x30）
        /// </summary>
        private void CreateFiveElementMap()
        {
            if (currentMapData == null)
            {
                Debug.LogError("currentMapData 未配置，无法创建地图");
                return;
            }

            // 根据地图属性设置地面颜色
            Color mapGroundColor = GetMapGroundColor(currentMapData.mapId);

            // 创建地面（40x30）
            GameObject ground = Create2DSprite("Ground", Vector3.zero,
                new Vector3(40f, 30f, 1f), mapGroundColor, "Ground");

            // 创建安全区灵泉标识
            CreateSpiritSpring();

            Debug.Log($"五行之地地图创建完成：{currentMapData.mapName}（40x30）");
        }

        /// <summary>
        /// 根据地图ID获取地面颜色
        /// </summary>
        private Color GetMapGroundColor(string mapId)
        {
            switch (mapId)
            {
                case Unit2Maps.MAP_METAL_WASTELAND:
                    return new Color(0.35f, 0.3f, 0.25f);   // 金戈荒原：黄褐色
                case Unit2Maps.MAP_WOOD_FOREST:
                    return new Color(0.15f, 0.3f, 0.12f);    // 青木林海：深绿色
                case Unit2Maps.MAP_WATER_GLACIER:
                    return new Color(0.2f, 0.3f, 0.4f);      // 玄水冰原：蓝灰色
                case Unit2Maps.MAP_FIRE_VOLCANO:
                    return new Color(0.35f, 0.15f, 0.1f);    // 赤火熔岩：暗红色
                case Unit2Maps.MAP_EARTH_HILLS:
                    return new Color(0.3f, 0.25f, 0.15f);    // 厚土丘陵：土黄色
                default:
                    return new Color(0.2f, 0.25f, 0.2f);
            }
        }

        /// <summary>
        /// 创建安全区灵泉
        /// </summary>
        private void CreateSpiritSpring()
        {
            // 灵泉（蓝色圆形，在安全区左下角）
            Color springColor = new Color(0.3f, 0.6f, 0.9f);
            GameObject spring = Create2DSprite("SpiritSpring", new Vector3(-16f, -12f, 0f),
                new Vector3(3f, 3f, 1f), springColor, "Items");

            // 灵泉发光效果
            GameObject glow = Create2DSprite("SpringGlow", Vector3.zero,
                new Vector3(4f, 4f, 1f), new Color(0.3f, 0.6f, 0.9f, 0.3f), "Effects");
            glow.transform.SetParent(spring.transform, false);

            // 添加碰撞器（触发器）用于恢复
            BoxCollider2D col = spring.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(3f, 3f);

            Debug.Log("灵泉创建完成");
        }

        /// <summary>
        /// 为玩家添加五行技能系统
        /// 在10级解锁
        /// </summary>
        private void AddFiveElementSystems()
        {
            var playerObj = GameObject.Find("Player");
            if (playerObj == null)
            {
                Debug.LogError("找不到Player对象，无法添加五行技能系统");
                return;
            }

            // 添加五行技能系统到玩家
            FiveElementSkillSystem skillSystem = playerObj.AddComponent<FiveElementSkillSystem>();

            Debug.Log("FiveElementSkillSystem 已添加到玩家（10级解锁）");
        }

        /// <summary>
        /// 创建五行技能UI（独立UI物体）
        /// </summary>
        private void CreateFiveElementUI()
        {
            GameObject fiveElementUIObj = new GameObject("FiveElementUI");
            fiveElementUIObj.AddComponent<FiveElementUI>();

            Debug.Log("FiveElementUI 创建完成");
        }

        /// <summary>
        /// 创建技能栏UI（独立UI物体）
        /// </summary>
        private void CreateSkillBarUI()
        {
            GameObject skillBarUIObj = new GameObject("SkillBarUI");
            skillBarUIObj.AddComponent<SkillBarUI>();

            Debug.Log("SkillBarUI 创建完成");
        }

        /// <summary>
        /// 创建迷雾系统（FogOfWar + FogOfWarManager）
        /// </summary>
        private void CreateFogOfWarSystem()
        {
            // 创建 FogOfWarManager 单例
            GameObject fogManagerObj = new GameObject("FogOfWarManager");
            fogManagerObj.AddComponent<FogOfWarManager>();

            // 注册所有第二单元地图
            FogOfWarManager.Instance.RegisterMap(Unit2Maps.MAP_METAL_WASTELAND, true);  // 金戈荒原默认解锁
            FogOfWarManager.Instance.RegisterMap(Unit2Maps.MAP_WOOD_FOREST, false);     // 青木林海需解锁
            FogOfWarManager.Instance.RegisterMap(Unit2Maps.MAP_WATER_GLACIER, false);   // 玄水冰原需解锁
            FogOfWarManager.Instance.RegisterMap(Unit2Maps.MAP_FIRE_VOLCANO, false);    // 赤火熔岩需解锁
            FogOfWarManager.Instance.RegisterMap(Unit2Maps.MAP_EARTH_HILLS, false);     // 厚土丘陵需解锁

            // 创建当前地图的 FogOfWar 组件
            if (currentMapData != null)
            {
                GameObject fogObj = new GameObject("FogOfWar");
                FogOfWar fogOfWar = fogObj.AddComponent<FogOfWar>();
                fogOfWar.InitializeFog(currentMapData.mapSize.x, currentMapData.mapSize.y);
            }

            Debug.Log("迷雾系统创建完成（FogOfWar + FogOfWarManager）");
        }

        /// <summary>
        /// 创建地图传送门（MapTransitionGate）
        /// 根据当前地图配置创建对应的传送门
        /// </summary>
        private void CreateMapTransitionGates()
        {
            if (currentMapData == null)
            {
                Debug.LogWarning("currentMapData 未配置，无法创建传送门");
                return;
            }

            // 获取当前地图的传送门配置
            List<Unit2Maps.GateConfig> gates = Unit2Maps.GetGatesForMap(currentMapData.mapId);

            foreach (var gateConfig in gates)
            {
                CreateMapTransitionGate(
                    gateConfig.targetMapId,
                    gateConfig.targetMapName,
                    gateConfig.targetSceneName,
                    gateConfig.requiredLevel,
                    gateConfig.requiredQuest,
                    gateConfig.gatePosition,
                    GetGateColor(gateConfig.targetMapId)
                );
            }

            // 如果是金戈荒原，添加返回第一单元的传送门
            if (currentMapData.mapId == Unit2Maps.MAP_METAL_WASTELAND)
            {
                CreateMapTransitionGate(
                    Unit1Maps.MAP_PANGU_CAMP,
                    "盘古营地",
                    "Unit1_PanguCamp",
                    1,
                    "",
                    new Vector3(-18f, -12f, 0f),
                    new Color(0.5f, 0.8f, 0.5f)
                );
            }

            Debug.Log($"传送门创建完成（{gates.Count}个）");
        }

        /// <summary>
        /// 根据目标地图ID获取传送门颜色
        /// </summary>
        private Color GetGateColor(string targetMapId)
        {
            switch (targetMapId)
            {
                case Unit2Maps.MAP_METAL_WASTELAND:
                    return new Color(0.85f, 0.75f, 0.4f);   // 金色
                case Unit2Maps.MAP_WOOD_FOREST:
                    return new Color(0.3f, 0.7f, 0.3f);     // 绿色
                case Unit2Maps.MAP_WATER_GLACIER:
                    return new Color(0.4f, 0.6f, 0.9f);     // 蓝色
                case Unit2Maps.MAP_FIRE_VOLCANO:
                    return new Color(0.9f, 0.3f, 0.2f);     // 红色
                case Unit2Maps.MAP_EARTH_HILLS:
                    return new Color(0.6f, 0.45f, 0.25f);   // 土黄色
                case Unit1Maps.MAP_PANGU_CAMP:
                    return new Color(0.5f, 0.8f, 0.5f);     // 绿色（返回）
                default:
                    return new Color(0.5f, 0.5f, 0.5f);
            }
        }

        /// <summary>
        /// 创建单个地图传送门（MapTransitionGate）
        /// </summary>
        /// <param name="targetMapId">目标地图ID</param>
        /// <param name="targetMapName">目标地图名称</param>
        /// <param name="targetSceneName">目标场景名称</param>
        /// <param name="requiredLevel">需要等级</param>
        /// <param name="requiredQuest">需要任务</param>
        /// <param name="position">传送门位置</param>
        /// <param name="gateColor">传送门颜色</param>
        private void CreateMapTransitionGate(string targetMapId, string targetMapName,
            string targetSceneName, int requiredLevel, string requiredQuest,
            Vector3 position, Color gateColor)
        {
            // 创建传送门物体（2x2大小）
            GameObject gateObj = new GameObject($"Gate_{targetMapId}");
            gateObj.transform.position = position;

            // 添加 MapTransitionGate 组件
            MapTransitionGate gate = gateObj.AddComponent<MapTransitionGate>();
            gate.targetMapId = targetMapId;
            gate.targetMapName = targetMapName;
            gate.targetSceneName = targetSceneName;
            gate.requiredLevel = requiredLevel;
            gate.requiredQuest = requiredQuest;
            gate.gateColor = gateColor;

            Debug.Log($"传送门创建完成：{targetMapName} -> {targetMapId}（需要等级：{requiredLevel}）");
        }

        /// <summary>
        /// 检查是否完成第一单元
        /// </summary>
        private bool IsUnit1Completed()
        {
            // 通过 PlayerPrefs 检查第一单元完成状态
            bool unit1Completed = PlayerPrefs.GetInt("Unit1Completed", 0) == 1;

            // 也可以通过 SaveSystem 检查
            var saveSystem = FindObjectOfType<SaveSystem>();
            if (saveSystem != null)
            {
                // 检查存档中是否击败第一单元Boss
                unit1Completed |= PlayerPrefs.GetInt("Boss_PrimalBeastBoss_Defeated", 0) == 1;
            }

            return unit1Completed;
        }

        #endregion

        #region 通用创建方法

        /// <summary>
        /// 创建一个2D Sprite方块物体（1x1单位大小）
        /// </summary>
        private GameObject Create2DSprite(string name, Vector3 position, Vector3 scale, Color color, string sortingLayer)
        {
            GameObject go = new GameObject(name);
            go.transform.position = position;
            go.transform.localScale = scale;

            // 创建100x100白色纹理，pixelsPerUnit=100使其在scale=1时为1x1世界单位
            Texture2D tex = new Texture2D(100, 100);
            Color[] pixels = new Color[100 * 100];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
            tex.SetPixels(pixels);
            tex.Apply();
            tex.filterMode = FilterMode.Point;

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 100, 100), new Vector2(0.5f, 0.5f), 100f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingLayerName = "Default";
            sr.sortingOrder = 0; // 地面在最底层

            return go;
        }

        private void CreateGameManager()
        {
            GameObject gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
            Debug.Log("GameManager 创建完成");
        }

        private void CreateObjectPool()
        {
            GameObject pool = new GameObject("ObjectPool");
            var objectPool = pool.AddComponent<ObjectPool>();
            objectPool.pools = new List<ObjectPool.Pool>();
            Debug.Log("ObjectPool 创建完成");
        }

        /// <summary>
        /// 创建对话数据（辅助方法）
        /// </summary>
        private DialogueData CreateDialogue(string id, string speaker, string content,
            string[] choiceTexts = null, DialogueAction[] choiceActions = null)
        {
            DialogueData dialogue = ScriptableObject.CreateInstance<DialogueData>();
            dialogue.dialogueId = id;
            dialogue.lines = new System.Collections.Generic.List<DialogueLine>();

            DialogueLine line = new DialogueLine
            {
                speaker = speaker,
                content = content,
                choices = new System.Collections.Generic.List<DialogueChoice>()
            };

            if (choiceTexts != null && choiceActions != null)
            {
                for (int i = 0; i < choiceTexts.Length && i < choiceActions.Length; i++)
                {
                    line.choices.Add(new DialogueChoice
                    {
                        choiceText = choiceTexts[i],
                        action = choiceActions[i]
                    });
                }
            }
            else
            {
                // 默认选项：关闭对话
                line.choices.Add(new DialogueChoice
                {
                    choiceText = "再见",
                    action = DialogueAction.Close
                });
            }

            dialogue.lines.Add(line);
            return dialogue;
        }

        /// <summary>
        /// 创建对话UI（DialogueUI单例）
        /// </summary>
        private void CreateDialogueUI()
        {
            // 创建EventSystem（UI按钮点击必需）
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject eventSystemObj = new GameObject("EventSystem");
                eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
                Debug.Log("EventSystem 创建完成");
            }

            GameObject dialogueUIObj = new GameObject("DialogueUI");
            dialogueUIObj.AddComponent<DialogueUI>();
            Debug.Log("DialogueUI 创建完成");
        }

        /// <summary>
        /// 创建任务追踪UI（右上角任务面板，Q键切换）
        /// </summary>
        private void CreateQuestTrackerUI()
        {
            GameObject questTrackerObj = new GameObject("QuestTrackerUI");
            questTrackerObj.AddComponent<QuestTrackerUI>();
            Debug.Log("QuestTrackerUI 创建完成");
        }

        private void CreateHUD()
        {
            GameObject hud = new GameObject("HUD");
            hud.AddComponent<HUDManager>();
            Debug.Log("HUD 创建完成");
        }

        /// <summary>
        /// 创建暂停菜单（PauseMenu）
        /// 包含：背景遮罩、标题、继续/保存/加载/退出按钮
        /// </summary>
        private void CreatePauseMenu()
        {
            // 创建Canvas（如果不存在）
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObj = new GameObject("UI Canvas");
                canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<CanvasScaler>();
                canvasObj.AddComponent<GraphicRaycaster>();
            }

            // 创建暂停菜单面板
            GameObject pausePanel = new GameObject("Pause Menu");
            pausePanel.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = pausePanel.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.sizeDelta = Vector2.zero;

            // 半透明背景遮罩
            GameObject maskObj = new GameObject("Background Mask");
            maskObj.transform.SetParent(pausePanel.transform, false);
            RectTransform maskRect = maskObj.AddComponent<RectTransform>();
            maskRect.anchorMin = Vector2.zero;
            maskRect.anchorMax = Vector2.one;
            maskRect.sizeDelta = Vector2.zero;
            Image maskImg = maskObj.AddComponent<Image>();
            maskImg.color = new Color(0f, 0f, 0f, 0.7f);

            // 暂停标题
            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(pausePanel.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.sizeDelta = new Vector2(300f, 60f);
            titleRect.anchoredPosition = new Vector2(0f, 100f);
            titleRect.anchorMin = new Vector2(0.5f, 0.5f);
            titleRect.anchorMax = new Vector2(0.5f, 0.5f);
            Text titleText = titleObj.AddComponent<Text>();
            titleText.text = "暂停";
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleText.fontSize = 32;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = Color.white;
            titleText.alignment = TextAnchor.MiddleCenter;
            Shadow titleShadow = titleObj.AddComponent<Shadow>();
            titleShadow.effectColor = Color.black;
            titleShadow.effectDistance = new Vector2(2f, -2f);

            // 创建按钮
            CreatePauseButton(pausePanel.transform, "Continue Button", "继续游戏", new Vector2(0f, 30f), () =>
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.ResumeGame();
                }
                pausePanel.SetActive(false);
            });

            CreatePauseButton(pausePanel.transform, "Save Button", "保存游戏", new Vector2(0f, -30f), () =>
            {
                if (SaveSystem.Instance != null)
                {
                    SaveSystem.Instance.SaveGame();
                }
            });

            CreatePauseButton(pausePanel.transform, "Load Button", "加载游戏", new Vector2(0f, -90f), () =>
            {
                if (SaveSystem.Instance != null)
                {
                    SaveSystem.Instance.LoadGame();
                }
            });

            CreatePauseButton(pausePanel.transform, "Quit Button", "退出游戏", new Vector2(0f, -150f), () =>
            {
#if UNITY_EDITOR
                EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            });

            // 初始隐藏
            pausePanel.SetActive(false);

            // 绑定到 UIManager
            var uiManager = FindObjectOfType<UIManager>();
            if (uiManager != null)
            {
                uiManager.pausePanel = pausePanel;
            }

            Debug.Log("PauseMenu 创建完成");
        }

        /// <summary>
        /// 创建暂停菜单按钮
        /// </summary>
        private void CreatePauseButton(Transform parent, string name, string label, Vector2 anchoredPos, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);

            RectTransform btnRect = btnObj.AddComponent<RectTransform>();
            btnRect.sizeDelta = new Vector2(200f, 45f);
            btnRect.anchoredPosition = anchoredPos;
            btnRect.anchorMin = new Vector2(0.5f, 0.5f);
            btnRect.anchorMax = new Vector2(0.5f, 0.5f);

            Image btnImg = btnObj.AddComponent<Image>();
            btnImg.color = new Color(0.2f, 0.2f, 0.3f, 0.9f);

            Button btn = btnObj.AddComponent<Button>();
            btn.onClick.AddListener(onClick);

            // 按钮文字
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform, false);
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            Text btnText = textObj.AddComponent<Text>();
            btnText.text = label;
            btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            btnText.fontSize = 18;
            btnText.color = Color.white;
            btnText.alignment = TextAnchor.MiddleCenter;
        }

        /// <summary>
        /// 创建背包UI（InventoryUI）
        /// 包含：背景面板、标题、背包格子区域、关闭按钮
        /// </summary>
        private void CreateInventoryUI()
        {
            // 创建Canvas（如果不存在）
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObj = new GameObject("UI Canvas");
                canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<CanvasScaler>();
                canvasObj.AddComponent<GraphicRaycaster>();
            }

            // 创建背包面板
            GameObject inventoryPanel = new GameObject("Inventory Panel");
            inventoryPanel.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = inventoryPanel.AddComponent<RectTransform>();
            panelRect.sizeDelta = new Vector2(500f, 400f);
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);

            // 背景图片
            Image panelImg = inventoryPanel.AddComponent<Image>();
            panelImg.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);

            // 标题栏背景
            GameObject titleBgObj = new GameObject("Title Bar");
            titleBgObj.transform.SetParent(inventoryPanel.transform, false);
            RectTransform titleBgRect = titleBgObj.AddComponent<RectTransform>();
            titleBgRect.anchorMin = new Vector2(0f, 1f);
            titleBgRect.anchorMax = new Vector2(1f, 1f);
            titleBgRect.sizeDelta = new Vector2(0f, 40f);
            titleBgRect.pivot = new Vector2(0.5f, 1f);
            Image titleBgImg = titleBgObj.AddComponent<Image>();
            titleBgImg.color = new Color(0.15f, 0.15f, 0.2f, 1f);

            // 标题文字
            GameObject titleObj = new GameObject("Title Text");
            titleObj.transform.SetParent(titleBgObj.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = Vector2.zero;
            titleRect.anchorMax = Vector2.one;
            titleRect.sizeDelta = new Vector2(-60f, 0f);
            titleRect.pivot = new Vector2(0f, 0.5f);
            titleRect.anchoredPosition = new Vector2(10f, 0f);
            Text titleText = titleObj.AddComponent<Text>();
            titleText.text = "背包";
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleText.fontSize = 20;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = new Color(1f, 0.95f, 0.7f);
            titleText.alignment = TextAnchor.MiddleLeft;

            // 关闭按钮
            GameObject closeBtnObj = new GameObject("Close Button");
            closeBtnObj.transform.SetParent(titleBgObj.transform, false);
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
            closeBtn.onClick.AddListener(() =>
            {
                inventoryPanel.SetActive(false);
            });

            // 背包格子区域（6列5行 = 30格）
            GameObject slotsArea = new GameObject("Slots Area");
            slotsArea.transform.SetParent(inventoryPanel.transform, false);
            RectTransform slotsRect = slotsArea.AddComponent<RectTransform>();
            slotsRect.anchorMin = new Vector2(0f, 0f);
            slotsRect.anchorMax = new Vector2(1f, 1f);
            slotsRect.sizeDelta = new Vector2(-20f, -50f);
            slotsRect.pivot = new Vector2(0.5f, 0.5f);
            slotsRect.anchoredPosition = new Vector2(0f, -25f);

            // 创建背包格子
            int columns = 6;
            int rows = 5;
            float slotSize = 60f;
            float slotPadding = 5f;
            float totalWidth = columns * (slotSize + slotPadding) - slotPadding;
            float totalHeight = rows * (slotSize + slotPadding) - slotPadding;
            float startX = -totalWidth / 2f + slotSize / 2f;
            float startY = totalHeight / 2f - slotSize / 2f;

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    GameObject slotObj = new GameObject($"Slot_{row}_{col}");
                    slotObj.transform.SetParent(slotsArea.transform, false);

                    RectTransform slotRect = slotObj.AddComponent<RectTransform>();
                    slotRect.sizeDelta = new Vector2(slotSize, slotSize);
                    slotRect.pivot = new Vector2(0.5f, 0.5f);
                    slotRect.anchoredPosition = new Vector2(
                        startX + col * (slotSize + slotPadding),
                        startY - row * (slotSize + slotPadding)
                    );

                    Image slotImg = slotObj.AddComponent<Image>();
                    slotImg.color = new Color(0.2f, 0.2f, 0.25f, 0.8f);
                }
            }

            // 初始隐藏
            inventoryPanel.SetActive(false);

            // 绑定到 UIManager
            var uiManager = FindObjectOfType<UIManager>();
            if (uiManager != null)
            {
                uiManager.inventoryPanel = inventoryPanel;
            }

            Debug.Log("InventoryUI 创建完成");
        }

        /// <summary>
        /// 创建教程管理器（TutorialManager）
        /// </summary>
        private void CreateTutorialManager()
        {
            GameObject tutorialObj = new GameObject("TutorialManager");
            TutorialManager tm = tutorialObj.AddComponent<TutorialManager>();

            // 设置教程移动目标位置
            tm.moveTargetPosition = tutorialMoveTarget;

            Debug.Log("TutorialManager 创建完成");
        }

        /// <summary>
        /// 创建第一单元任务链
        /// 任务1（村长）：探索营地 - 与3个NPC对话
        /// 任务2（任务发布者）：消灭原始兽 - 击杀5只原始兽幼体
        /// </summary>
        private List<QuestData> CreateUnit1QuestChain()
        {
            var quests = new List<QuestData>();

            // 任务1：探索营地 - 与NPC对话
            QuestData quest1 = ScriptableObject.CreateInstance<QuestData>();
            quest1.questId = "unit1_explore_camp";
            quest1.questName = "探索盘古营地";
            quest1.description = "欢迎来到盘古营地！请去认识一下营地的伙伴们。\n与铁匠、治疗师、商人分别对话。";
            quest1.questType = QuestType.Talk;
            quest1.targetCount = 3;
            quest1.rewardExp = 50;
            Debug.Log("创建任务：探索盘古营地");

            // 任务2：消灭原始兽
            QuestData quest2 = ScriptableObject.CreateInstance<QuestData>();
            quest2.questId = "unit1_kill_primal_beasts";
            quest2.questName = "消灭原始兽";
            quest2.description = "村口出现了原始兽幼体，威胁着营地的安全！\n请消灭5只原始兽幼体。";
            quest2.questType = QuestType.Kill;
            quest2.targetCount = 5;
            quest2.targetEnemyTag = "Enemy";
            quest2.rewardExp = 100;
            Debug.Log("创建任务：消灭原始兽");

            // 任务3：采集材料
            QuestData quest3 = ScriptableObject.CreateInstance<QuestData>();
            quest3.questId = "unit1_gather_materials";
            quest3.questName = "采集材料";
            quest3.questName = "收集灵草和矿石";
            quest3.description = "营地的物资有些紧缺，请帮忙采集一些材料。\n采集3株灵草和2块铁矿石。";
            quest3.questType = QuestType.Collect;
            quest3.targetCount = 5;
            quest3.rewardExp = 80;
            Debug.Log("创建任务：收集灵草和矿石");

            // 串联任务链
            quest1.nextQuest = quest2;
            quest2.nextQuest = quest3;

            quests.Add(quest1);
            quests.Add(quest2);
            quests.Add(quest3);

            return quests;
        }

        /// <summary>
        /// 创建分步引导系统（StepTutorial）
        /// </summary>
        private void CreateStepTutorial()
        {
            GameObject stepTutorialObj = new GameObject("StepTutorial");
            stepTutorialObj.AddComponent<StepTutorial>();

            Debug.Log("StepTutorial 创建完成");
        }

        /// <summary>
        /// 创建制作系统（CraftingSystem）
        /// </summary>
        private void CreateCraftingSystem()
        {
            GameObject craftingObj = new GameObject("CraftingSystem");
            craftingObj.AddComponent<CraftingSystem>();

            // 创建制作界面UI
            GameObject craftingUIObj = new GameObject("CraftingUI");
            craftingUIObj.AddComponent<CraftingUI>();

            Debug.Log("CraftingSystem + CraftingUI 创建完成");
        }

        /// <summary>
        /// 创建经验奖励管理器（ExperienceReward）
        /// </summary>
        private void CreateExperienceReward()
        {
            GameObject expRewardObj = new GameObject("ExperienceReward");
            expRewardObj.AddComponent<ExperienceReward>();

            Debug.Log("ExperienceReward 创建完成");
        }

        /// <summary>
        /// 创建采集点 - 西侧3个灵草 + 2个矿石
        /// </summary>
        private void CreateGatheringNodes()
        {
            // 分散采集点，避免重叠
            // 3个灵草（绿色）- 分布在不同区域
            CreateGatheringNode("HerbNode_1", GatheringType.Herb, "灵草", new Vector3(-8f, 6f, 0f));
            CreateGatheringNode("HerbNode_2", GatheringType.Herb, "灵草", new Vector3(5f, 7f, 0f));
            CreateGatheringNode("HerbNode_3", GatheringType.Herb, "灵草", new Vector3(-6f, -6f, 0f));

            // 2个矿石（灰色）- 分布在不同区域
            CreateGatheringNode("OreNode_1", GatheringType.Ore, "铁矿石", new Vector3(7f, -5f, 0f));
            CreateGatheringNode("OreNode_2", GatheringType.Ore, "铁矿石", new Vector3(4f, 5f, 0f));

            Debug.Log("采集点创建完成（分散分布：3个灵草 + 2个矿石）");
        }

        /// <summary>
        /// 创建单个采集点
        /// </summary>
        private void CreateGatheringNode(string name, GatheringType type, string itemName, Vector3 position)
        {
            // 创建采集点Sprite
            Color nodeColor = type == GatheringType.Herb
                ? new Color(0.2f, 0.75f, 0.2f)   // 灵草绿色
                : new Color(0.55f, 0.55f, 0.6f);   // 矿石灰色

            GameObject nodeObj = Create2DSprite(name, position,
                new Vector3(0.8f, 0.8f, 1f), nodeColor, "Items");
            
            // 确保采集点在地面之上
            SpriteRenderer sr = nodeObj.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = 3;

            // 添加碰撞器（触发器）
            BoxCollider2D col = nodeObj.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.2f, 1.2f);

            // 添加GatheringNode组件
            GatheringNode gatheringNode = nodeObj.AddComponent<GatheringNode>();
            gatheringNode.gatheringType = type;
            gatheringNode.itemName = itemName;
            gatheringNode.gatherTime = 2f;
            gatheringNode.respawnTime = type == GatheringType.Herb ? 30f : 45f;
        }

        /// <summary>
        /// 创建存档系统（SaveSystem）
        /// </summary>
        private void CreateSaveSystem()
        {
            GameObject saveSystemObj = new GameObject("SaveSystem");
            saveSystemObj.AddComponent<SaveSystem>();
            Debug.Log("SaveSystem 创建完成");
        }

        /// <summary>
        /// 创建任务管理器（QuestManager）
        /// </summary>
        private void CreateQuestManager()
        {
            GameObject questObj = new GameObject("QuestManager");
            questObj.AddComponent<QuestManager>();
            Debug.Log("QuestManager 创建完成");
        }

        private void CreateWall(string name, Vector3 position, Vector3 scale)
        {
            GameObject wall = Create2DSprite(name, position, scale, wallColor, "Foreground");
            wall.AddComponent<BoxCollider2D>();
        }

        private void CreatePlayer()
        {
            GameObject player = Create2DSprite("Player", new Vector3(0, 2, 0),
                new Vector3(1f, 1f, 1f), Color.white, "Player");
            player.tag = "Player";
            player.layer = LayerMask.NameToLayer("Player");

            BoxCollider2D col = player.AddComponent<BoxCollider2D>();

            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            PlayerController pc = player.AddComponent<PlayerController>();
            PlayerStats ps = player.AddComponent<PlayerStats>();
            PlayerSkills pSkills = player.AddComponent<PlayerSkills>();
            player.AddComponent<PlayerInventory>();

            // 设置攻击层
            pc.enemyLayer = LayerMask.GetMask("Enemy");

            pc.Stats = ps;
            pc.Skills = pSkills;

            ps.maxHealth = playerMaxHealth;

            Debug.Log("Player 创建完成");
        }

        /// <summary>
        /// 创建原始兽敌人
        /// 第一单元敌人：原始兽系列
        /// </summary>
        private void CreatePrimalBeasts()
        {
            // 村口原始兽幼体（4只，分布在村口区域）
            Vector3[] positions = new Vector3[]
            {
                new Vector3(8f, 5f, 0f),
                new Vector3(10f, 3f, 0f),
                new Vector3(12f, -5f, 0f),
                new Vector3(9f, -3f, 0f),
            };

            int count = Mathf.Min(enemyCount, positions.Length);
            for (int i = 0; i < count; i++)
            {
                CreatePrimalBeast($"PrimalBeast_{i}", positions[i]);
            }

            Debug.Log($"创建了 {count} 个原始兽（村口）");
        }

        /// <summary>
        /// 创建单个原始兽敌人
        /// </summary>
        private void CreatePrimalBeast(string name, Vector3 position)
        {
            // 使用棕色/灰色系颜色
            Color primalBeastColor = new Color(0.55f, 0.4f, 0.25f);

            GameObject enemy = Create2DSprite(name, position,
                new Vector3(1.2f, 1.2f, 1f), primalBeastColor, "Enemies");
            
            // 确保原始兽在地面之上
            SpriteRenderer sr = enemy.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = 5;
            
            enemy.tag = "Enemy";
            enemy.layer = LayerMask.NameToLayer("Enemy");

            BoxCollider2D col = enemy.AddComponent<BoxCollider2D>();

            Rigidbody2D rb = enemy.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            EnemyBase eb = enemy.AddComponent<EnemyBase>();
            eb.enemyName = "原始兽_幼体";
            eb.maxHealth = enemyHealth;
            eb.attack = enemyAttack;
            eb.defense = enemyDefense;
            eb.expReward = enemyExpReward;
            eb.weakness = FiveElement.Fire; // 原始兽弱火

            EnemyAI ai = enemy.AddComponent<EnemyAI>();
            ai.detectionRange = 6f;
            ai.attackRange = 1.2f;
            ai.moveSpeed = 2f;
            ai.canPatrol = true;
            ai.patrolRadius = 3f;

            // 设置 EnemyAI 的 playerLayer
            ai.playerLayer = LayerMask.GetMask("Player");

            // 设置 EnemyBase 的 DropTable（默认掉落：原始兽材料、新手装备）
            SetupEnemyDropTable(eb);

            Debug.Log($"原始兽 {name} 创建完成（playerLayer已设置，DropTable已配置）");
        }

        /// <summary>
        /// 设置敌人的默认掉落表
        /// 默认掉落：原始兽材料、新手装备
        /// </summary>
        private void SetupEnemyDropTable(EnemyBase enemy)
        {
            // 创建默认的 DropTable ScriptableObject 实例
            DropTable dropTable = ScriptableObject.CreateInstance<DropTable>();
            dropTable.name = $"DefaultDropTable_{enemy.enemyName}";

            // 创建原始兽材料掉落条目
            ItemData primalMaterial = Resources.Load<ItemData>("Items/PrimalMaterial");
            if (primalMaterial != null)
            {
                dropTable.dropEntries.Add(new DropEntry
                {
                    itemData = primalMaterial,
                    weight = 50,
                    minCount = 1,
                    maxCount = 2
                });
            }

            // 创建新手装备掉落条目
            ItemData starterEquip = Resources.Load<ItemData>("Items/StarterSword");
            if (starterEquip != null)
            {
                dropTable.dropEntries.Add(new DropEntry
                {
                    itemData = starterEquip,
                    weight = 10,
                    minCount = 1,
                    maxCount = 1
                });
            }

            // 如果没有找到资源文件，创建临时的 ItemData 用于测试
            if (dropTable.dropEntries.Count == 0)
            {
                // 创建原始兽材料 ItemData
                ItemData primalMaterialData = ScriptableObject.CreateInstance<ItemData>();
                primalMaterialData.name = "PrimalMaterial";
                primalMaterialData.itemId = "primal_material";
                primalMaterialData.itemName = "原始兽皮";
                primalMaterialData.description = "原始兽的皮毛，可用于制作装备";
                primalMaterialData.itemType = ItemType.Material;
                primalMaterialData.rarity = Rarity.Common;
                primalMaterialData.stackable = true;
                primalMaterialData.maxStack = 99;

                dropTable.dropEntries.Add(new DropEntry
                {
                    itemData = primalMaterialData,
                    weight = 50,
                    minCount = 1,
                    maxCount = 2
                });

                // 创建新手装备 ItemData
                ItemData starterEquipData = ScriptableObject.CreateInstance<ItemData>();
                starterEquipData.name = "StarterSword";
                starterEquipData.itemId = "starter_sword";
                starterEquipData.itemName = "新手木剑";
                starterEquipData.description = "初入修途的弟子使用的木剑";
                starterEquipData.itemType = ItemType.Equipment;
                starterEquipData.rarity = Rarity.Common;
                starterEquipData.stackable = false;
                starterEquipData.maxStack = 1;

                dropTable.dropEntries.Add(new DropEntry
                {
                    itemData = starterEquipData,
                    weight = 10,
                    minCount = 1,
                    maxCount = 1
                });
            }

            // 将 DropTable 保存为资产（编辑器模式）
#if UNITY_EDITOR
            string assetPath = $"Assets/GeneratedAssets/DropTables/{dropTable.name}.asset";
            string directory = System.IO.Path.GetDirectoryName(assetPath);
            if (!System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }
            AssetDatabase.CreateAsset(dropTable, assetPath);
            AssetDatabase.SaveAssets();
#endif

            // 设置敌人的掉落表引用
            enemy.SetDropTable(dropTable);
        }

        private void SetupCamera()
        {
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                Debug.LogError("找不到 Main Camera！");
                return;
            }

            mainCam.orthographic = true;
            mainCam.orthographicSize = cameraSize;
            mainCam.transform.position = new Vector3(0, 0, -10f);

            CameraFollow follow = mainCam.GetComponent<CameraFollow>();
            if (follow == null) follow = mainCam.gameObject.AddComponent<CameraFollow>();
            follow.smoothSpeed = 5f;
            follow.offset = new Vector3(0, 0, -10f);

            Debug.Log("摄像机设置完成");
        }

        /// <summary>
        /// 创建五行祭坛 - 波次防守模式中需要保护的核心建筑
        /// </summary>
        private void CreateAltar()
        {
            // 创建祭坛物体（较大方块，金色）
            Color altarColor = new Color(1f, 0.843f, 0f); // #FFD700
            GameObject altarObj = Create2DSprite("Altar", Vector3.zero,
                new Vector3(2f, 2f, 1f), altarColor, "Items");

            // 添加 Altar 组件
            Altar altar = altarObj.AddComponent<Altar>();
            altar.maxHP = 500;

            // 添加 BoxCollider2D（触发器）
            BoxCollider2D col = altarObj.AddComponent<BoxCollider2D>();
            col.isTrigger = true;

            // 添加 AltarHealthBar（自动创建的祭坛血条UI）
            GameObject healthBarObj = new GameObject("AltarHealthBar");
            healthBarObj.transform.SetParent(altarObj.transform, false);
            healthBarObj.AddComponent<AltarHealthBar>();

            // 绑定到 WaveDefenseManager 的 altar 字段
            var waveManager = FindObjectOfType<WaveDefenseManager>();
            if (waveManager != null)
            {
                waveManager.altar = altarObj;
                waveManager.altarMaxHP = 500;
            }

            Debug.Log("五行祭坛创建完成");
        }

        /// <summary>
        /// 创建敌人生成点 - 在地图四角创建4个生成点
        /// </summary>
        private void CreateSpawnPoints()
        {
            Vector3[] positions = new Vector3[]
            {
                new Vector3(18f, 13f, 0f),
                new Vector3(-18f, 13f, 0f),
                new Vector3(18f, -13f, 0f),
                new Vector3(-18f, -13f, 0f),
            };

            // 绑定到 WaveDefenseManager 的 spawnPoints 列表
            var waveManager = FindObjectOfType<WaveDefenseManager>();
            if (waveManager == null)
            {
                Debug.LogWarning("找不到 WaveDefenseManager，无法绑定生成点。");
                return;
            }

            waveManager.spawnPoints.Clear();

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject spawnPoint = new GameObject($"SpawnPoint_{i}");
                spawnPoint.transform.position = positions[i];
                waveManager.spawnPoints.Add(spawnPoint.transform);
            }

            Debug.Log($"创建了 {positions.Length} 个敌人生成点");
        }

        /// <summary>
        /// 配置波次数据 - 设置3波敌人数据
        /// 第一单元：原始兽波次
        /// </summary>
        private void SetupWaveData()
        {
            var waveManager = FindObjectOfType<WaveDefenseManager>();
            if (waveManager == null)
            {
                Debug.LogWarning("找不到 WaveDefenseManager，无法配置波次数据。");
                return;
            }

            waveManager.waves.Clear();

            // 第1波：8个原始兽_幼体，间隔2秒
            waveManager.waves.Add(new WaveData
            {
                waveName = "兽潮初现",
                enemyTag = "PrimalBeast",
                enemyCount = 8,
                spawnInterval = 2f,
                isBossWave = false,
                bossTag = ""
            });

            // 第2波：5个原始兽_成年，间隔1.5秒
            waveManager.waves.Add(new WaveData
            {
                waveName = "兽潮涌动",
                enemyTag = "PrimalBeast",
                enemyCount = 5,
                spawnInterval = 1.5f,
                isBossWave = false,
                bossTag = ""
            });

            // 第3波：3个原始兽_成年 + 1个原始兽精英，间隔1.5秒
            waveManager.waves.Add(new WaveData
            {
                waveName = "兽潮首领降临",
                enemyTag = "PrimalBeast",
                enemyCount = 4, // 3个成年 + 1个精英 = 4
                spawnInterval = 1.5f,
                isBossWave = true,
                bossTag = "Boss"
            });

            Debug.Log("波次数据配置完成（3波）- 幼体x8、成年x5、成年x3+精英x1");
        }

        /// <summary>
        /// 创建 WaveDefenseManager - 波次防守管理器
        /// </summary>
        private void CreateWaveDefenseManager()
        {
            GameObject waveManagerObj = new GameObject("WaveDefenseManager");
            WaveDefenseManager wdm = waveManagerObj.AddComponent<WaveDefenseManager>();

            Debug.Log("WaveDefenseManager 创建完成");
        }

        /// <summary>
        /// 创建 WaveDefenseUI - 波次防守界面
        /// </summary>
        private void CreateWaveDefenseUI()
        {
            GameObject waveUIObj = new GameObject("WaveDefenseUI");
            waveUIObj.AddComponent<WaveDefenseUI>();

            Debug.Log("WaveDefenseUI 创建完成");
        }

        /// <summary>
        /// 创建 WaveTrigger - 波次触发器
        /// </summary>
        private void CreateWaveTrigger()
        {
            GameObject triggerObj = new GameObject("WaveTrigger");
            triggerObj.transform.position = new Vector3(0, 3f, 0); // 在祭坛附近
            triggerObj.AddComponent<WaveTrigger>();

            Debug.Log("WaveTrigger 创建完成");
        }

        /// <summary>
        /// 创建怪物生成管理器 - MonsterSpawnManager
        /// </summary>
        private void CreateMonsterSpawnManager()
        {
            GameObject managerObj = new GameObject("MonsterSpawnManager");
            MonsterSpawnManager spawnManager = managerObj.AddComponent<MonsterSpawnManager>();

            // 根据当前单元加载对应的地图和怪物数据
            if (currentUnit == 1)
            {
                // 第一单元：盘古营地地图和原始兽
                if (currentMapData == null)
                {
                    // 尝试从 Resources 加载第一单元地图配置
                    MapData[] mapConfigs = Resources.LoadAll<MapData>("MapConfigs/Unit1");
                    if (mapConfigs != null && mapConfigs.Length > 0)
                    {
                        currentMapData = mapConfigs[0];
                        Debug.Log($"已从 Resources 加载第一单元地图：{currentMapData.mapName}");
                    }
                    else
                    {
                        // 使用代码生成的地图配置
                        currentMapData = Unit1Maps.GetPanguCampMap();
                        Debug.Log("已使用代码生成的盘古营地地图配置");
                    }
                }

                if (currentMonsterDatabase == null)
                {
                    // 尝试从 Resources 加载第一单元怪物数据库
                    currentMonsterDatabase = Resources.Load<MonsterDatabase>("MonsterDatabase/Unit1Monsters");
                    if (currentMonsterDatabase == null)
                    {
                        Debug.LogWarning("未找到第一单元怪物数据库，尝试从 Unit1MonsterDatabase 获取...");
                        // 尝试通过代码获取第一单元怪物数据库
                        currentMonsterDatabase = Unit1MonsterDatabase.GetUnit1Database();
                    }
                    else
                    {
                        Debug.Log("已加载第一单元怪物数据库");
                    }
                }
            }
            else if (currentUnit == 2)
            {
                // 第二单元：五行之地地图和五行混沌兽
                // currentMapData 已在 CreateUnit2Scene 中设置
                if (currentMapData == null)
                {
                    currentMapData = Unit2Maps.GetMetalWastelandMap();
                }

                if (currentMonsterDatabase == null)
                {
                    // 尝试从 Resources 加载第二单元怪物数据库
                    currentMonsterDatabase = Resources.Load<MonsterDatabase>("MonsterDatabase/Unit2Monsters");
                    if (currentMonsterDatabase == null)
                    {
                        Debug.LogWarning("未找到第二单元怪物数据库，尝试从 Unit2Monsters 获取...");
                        // 使用 Unit2Monsters 获取第二单元怪物数据库
                        currentMonsterDatabase = Unit2Monsters.GetUnit2Database();
                    }
                    else
                    {
                        Debug.Log("已加载第二单元怪物数据库");
                    }
                }
            }

            // 绑定数据到管理器
            spawnManager.currentMap = currentMapData;
            spawnManager.monsterDatabase = currentMonsterDatabase;

            Debug.Log($"MonsterSpawnManager 创建完成（单元 {currentUnit}）");
        }

        /// <summary>
        /// 创建地图边界 - 根据 MapData 配置更新地面大小和边界墙
        /// </summary>
        private void CreateMapBoundaries()
        {
            if (currentMapData == null)
            {
                Debug.LogWarning("currentMapData 未配置，跳过地图边界创建");
                return;
            }

            Vector2 mapSize = currentMapData.mapSize;

            // 更新地面大小
            var groundObj = GameObject.Find("Ground");
            if (groundObj != null)
            {
                groundObj.transform.localScale = new Vector3(mapSize.x, mapSize.y, 1f);
                Debug.Log($"地面大小已更新为：{mapSize}");
            }

            // 始终创建边界墙
            float wHalf = mapSize.x / 2 + wallThickness;
            float hHalf = mapSize.y / 2 + wallThickness;

            CreateWall("MapBoundary_Top", new Vector3(0, mapSize.y / 2, 0),
                new Vector3(mapSize.x + wallThickness * 2, wallThickness, 1f));
            CreateWall("MapBoundary_Bottom", new Vector3(0, -mapSize.y / 2, 0),
                new Vector3(mapSize.x + wallThickness * 2, wallThickness, 1f));
            CreateWall("MapBoundary_Left", new Vector3(-mapSize.x / 2, 0, 0),
                new Vector3(wallThickness, mapSize.y + wallThickness * 2, 1f));
            CreateWall("MapBoundary_Right", new Vector3(mapSize.x / 2, 0, 0),
                new Vector3(wallThickness, mapSize.y + wallThickness * 2, 1f));

            Debug.Log("地图边界墙创建完成");
        }

        /// <summary>
        /// 加载指定地图
        /// </summary>
        /// <param name="mapId">地图ID</param>
        public static void LoadMap(string mapId)
        {
            // 查找 MonsterSpawnManager
            var spawnManager = Object.FindObjectOfType<MonsterSpawnManager>();
            if (spawnManager != null && spawnManager.currentMap != null)
            {
                Debug.Log($"[SceneGenerator] 加载地图: {mapId}, 当前地图: {spawnManager.currentMap.mapName}");
            }
            else
            {
                Debug.LogWarning("场景中未找到 MonsterSpawnManager 或当前地图未配置，无法加载地图");
            }
        }

        #endregion
#endif
    }
}
