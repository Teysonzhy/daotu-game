#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

namespace DaotuGame.Editor
{
    /// <summary>
    /// 场景构建工具 - 一键创建新手村场景
    /// 菜单：Tools → 道途游戏 → 创建新手村场景
    /// </summary>
    public class SceneBuilder : EditorWindow
    {
        [MenuItem("Tools/道途游戏/创建新手村场景")]
        public static void CreateVillageScene()
        {
            // 创建新场景
            Scene scene = SceneManager.CreateScene("Scene_Village");
            SceneManager.SetActiveScene(scene);

            // 创建场景层级
            CreateHierarchy();

            // 创建地面
            CreateGround();

            // 创建管理器
            CreateManagers();

            // 创建玩家
            CreatePlayer();

            // 创建 NPC
            CreateVillageChief();

            // 创建敌人
            CreateChaosBeast();

            // 创建主相机
            SetupCamera();

            // 保存场景
            string scenePath = "Assets/_Project/Scenes/Scene_Village.unity";
            
            // 确保目录存在
            string dir = System.IO.Path.GetDirectoryName(scenePath);
            if (!AssetDatabase.IsValidFolder("Assets/_Project"))
            {
                AssetDatabase.CreateFolder("Assets", "_Project");
            }
            if (!AssetDatabase.IsValidFolder("Assets/_Project/Scenes"))
            {
                AssetDatabase.CreateFolder("Assets/_Project", "Scenes");
            }

            SceneManager.SaveScene(scene, scenePath);

            Debug.Log("✅ 新手村场景创建完成！");
            Debug.Log($"📁 场景已保存到：{scenePath}");
        }

        [MenuItem("Tools/道途游戏/创建任务数据")]
        public static void CreateQuestData()
        {
            // 确保目录存在
            if (!AssetDatabase.IsValidFolder("Assets/_Project"))
            {
                AssetDatabase.CreateFolder("Assets", "_Project");
            }
            if (!AssetDatabase.IsValidFolder("Assets/_Project/ScriptableObjects"))
            {
                AssetDatabase.CreateFolder("Assets/_Project", "ScriptableObjects");
            }
            if (!AssetDatabase.IsValidFolder("Assets/_Project/ScriptableObjects/Quests"))
            {
                AssetDatabase.CreateFolder("Assets/_Project/ScriptableObjects", "Quests");
            }

            // 创建击杀任务
            var quest = ScriptableObject.CreateInstance<DaotuGame.Quest.QuestData>();
            quest.questId = "quest_village_001";
            quest.questName = "初出茅庐";
            quest.description = "村庄外出现了一些混沌兽，去消灭它们证明你的实力。";
            quest.questType = DaotuGame.Quest.QuestType.Kill;
            quest.targetCount = 5;
            quest.targetEnemyTag = "Enemy_ChaosBeast";
            quest.rewardExp = 100;

            // 保存为资产文件
            string path = "Assets/_Project/ScriptableObjects/Quests/Quest_KillChaos.asset";
            AssetDatabase.CreateAsset(quest, path);
            AssetDatabase.SaveAssets();

            Debug.Log($"✅ 任务数据已创建：{path}");
        }

        [MenuItem("Tools/道途游戏/完整设置向导")]
        public static void FullSetupWizard()
        {
            if (EditorUtility.DisplayDialog(
                "创建新手村场景",
                "这将创建完整的新手村场景，包括:\n\n" +
                "• 场景结构（地面、相机）\n" +
                "• 管理器（GameManager, QuestManager）\n" +
                "• 玩家（带所有组件）\n" +
                "• NPC（村长，可接任务）\n" +
                "• 敌人（混沌兽，可击杀）\n" +
                "• 任务数据（初出茅庐）\n\n" +
                "是否继续？",
                "确定", "取消"))
            {
                CreateVillageScene();
                CreateQuestData();
                
                // 配置 NPC 任务
                ConfigureNPCQuest();
                
                Debug.Log("🎉 完整设置完成！按 Play 开始测试。");
                Debug.Log("📖 操作指南:");
                Debug.Log("  1. WASD 移动玩家");
                Debug.Log("  2. 靠近村长 NPC（金色圆圈）");
                Debug.Log("  3. 按 F 键打开对话");
                Debug.Log("  4. 接取任务\"初出茅庐\"");
                Debug.Log("  5. 靠近敌人（红色方块）击杀");
                Debug.Log("  6. 按 Q 键查看任务进度");
                Debug.Log("  7. 完成后返回村长处置交付");
            }
        }

        /// <summary>
        /// 配置 NPC 的任务列表
        /// </summary>
        private static void ConfigureNPCQuest()
        {
            // 查找场景中的 NPC
            var npcObj = GameObject.Find("NPC_VillageChief");
            if (npcObj == null)
            {
                Debug.LogWarning("未找到 NPC_VillageChief，跳过任务配置");
                return;
            }

            var questNPC = npcObj.GetComponent<DaotuGame.NPC.QuestNPC>();
            if (questNPC == null)
            {
                Debug.LogWarning("NPC 没有 QuestNPC 组件，跳过任务配置");
                return;
            }

            // 加载任务数据
            var quest = AssetDatabase.LoadAssetAtPath<DaotuGame.Quest.QuestData>(
                "Assets/_Project/ScriptableObjects/Quests/Quest_KillChaos.asset");
            
            if (quest != null)
            {
                questNPC.availableQuests = new DaotuGame.Quest.QuestData[] { quest };
                EditorUtility.SetDirty(questNPC);
                Debug.Log("✅ NPC 任务配置完成");
            }
            else
            {
                Debug.LogWarning("未找到任务数据，手动拖拽到 NPC 组件上");
            }
        }

        #region 场景构建辅助方法

        private static void CreateHierarchy()
        {
            CreateEmptyObject("Managers", null);
            CreateEmptyObject("Environment", null);
            CreateEmptyObject("Characters", null);
            CreateEmptyObject("UI", null);
        }

        private static void CreateGround()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Quad);
            ground.name = "Ground";
            ground.transform.SetParent(GameObject.Find("Environment").transform);
            ground.transform.position = new Vector3(0, 0, 0);
            ground.transform.localScale = new Vector3(20, 15, 1);

            // 设置绿色草地材质
            Renderer renderer = ground.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Sprites/Default"));
            if (mat != null)
            {
                mat.color = new Color(0.3f, 0.5f, 0.3f, 1f);
                renderer.sharedMaterial = mat;
            }

            // 移除 3D 碰撞体（2D 游戏不需要）
            Object.DestroyImmediate(ground.GetComponent<Collider>());
        }

        private static void CreateManagers()
        {
            GameObject managers = GameObject.Find("Managers");

            // GameManager
            GameObject gameManager = new GameObject("GameManager");
            gameManager.transform.SetParent(managers.transform);
            gameManager.AddComponent<DaotuGame.Core.GameManager>();
            gameManager.AddComponent<DaotuGame.Quest.QuestManager>();
            gameManager.AddComponent<DaotuGame.Systems.QuestProgressSystem>();
        }

        private static void CreatePlayer()
        {
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Quad);
            player.name = "Player";
            player.tag = "Player";
            player.transform.SetParent(GameObject.Find("Characters").transform);
            player.transform.position = new Vector3(0, 0, 0);
            player.transform.localScale = new Vector3(1, 1, 1);

            // 添加组件
            player.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            player.AddComponent<CircleCollider2D>();
            player.AddComponent<DaotuGame.Player.PlayerController>();
            player.AddComponent<DaotuGame.Player.PlayerStats>();
            player.AddComponent<DaotuGame.Player.PlayerInventory>();
            player.AddComponent<DaotuGame.Player.PlayerSkills>();

            // 设置蓝色
            Renderer renderer = player.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Sprites/Default"));
            if (mat != null)
            {
                mat.color = new Color(0.2f, 0.5f, 1f, 1f);
                renderer.sharedMaterial = mat;
            }

            // 移除默认 3D Collider
            Object.DestroyImmediate(player.GetComponent<Collider>());
        }

        private static void CreateVillageChief()
        {
            GameObject npc = GameObject.CreatePrimitive(PrimitiveType.Circle);
            npc.name = "NPC_VillageChief";
            npc.tag = "NPC";
            npc.transform.SetParent(GameObject.Find("Characters").transform);
            npc.transform.position = new Vector3(-5, 2, 0);

            // 添加组件
            CircleCollider2D collider = npc.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            QuestNPC questNPC = npc.AddComponent<QuestNPC>();

            // 配置 NPC
            questNPC.npcName = "村长";
            questNPC.greetingText = "欢迎来到盘古村，年轻的盘古。外面很危险，先帮我做点事吧。";
            questNPC.interactionRange = 2f;

            // 设置金色
            Renderer renderer = npc.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Sprites/Default"));
            if (mat != null)
            {
                mat.color = new Color(1f, 0.8f, 0.2f, 1f);
                renderer.sharedMaterial = mat;
            }

            Object.DestroyImmediate(npc.GetComponent<Collider>());
        }

        private static void CreateChaosBeast()
        {
            GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Quad);
            enemy.name = "Enemy_ChaosBeast";
            enemy.tag = "Enemy_ChaosBeast";
            enemy.transform.SetParent(GameObject.Find("Characters").transform);
            enemy.transform.position = new Vector3(8, 0, 0);
            enemy.transform.localScale = new Vector3(1.2f, 1.2f, 1);

            // 添加组件
            enemy.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            enemy.AddComponent<CircleCollider2D>();
            DaotuGame.Enemy.EnemyBase enemyBase = enemy.AddComponent<DaotuGame.Enemy.EnemyBase>();
            enemy.AddComponent<DaotuGame.Enemy.EnemyAI>();

            // 配置敌人属性
            enemyBase.enemyName = "混沌兽";
            enemyBase.maxHealth = 50;
            enemyBase.attack = 10;
            enemyBase.defense = 5;
            enemyBase.expReward = 20;
            enemyBase.canRespawn = true;
            enemyBase.respawnDelay = 5f;

            // 设置红色
            Renderer renderer = enemy.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Sprites/Default"));
            if (mat != null)
            {
                mat.color = new Color(0.8f, 0.2f, 0.2f, 1f);
                renderer.sharedMaterial = mat;
            }

            Object.DestroyImmediate(enemy.GetComponent<Collider>());
        }

        private static void SetupCamera()
        {
            if (Camera.main != null)
            {
                Camera.main.transform.position = new Vector3(0, 0, -10);
                Camera.main.orthographicSize = 8;
                Camera.main.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 1f);
            }
        }

        private static void CreateEmptyObject(string name, Transform parent)
        {
            GameObject obj = new GameObject(name);
            if (parent != null)
            {
                obj.transform.SetParent(parent);
            }
        }

        #endregion
    }
}
#endif
