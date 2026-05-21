# Unity 场景创建指南 - 新手村

**适用版本**: Unity 2022.3 LTS  
**项目**: 道途 - 盘古纪  
**目标**: 创建可测试任务系统的新手村场景

---

## 方式一：手动创建（推荐初学者）

### 第 1 步：创建 Unity 项目

```
1. 打开 Unity Hub
2. 点击 "New Project"
3. 选择 "2D Core" 模板
4. 项目名称：DaotuPanguJi
5. 位置：/root/.openclaw/workspace/daotu-game/Unity
6. 点击 "Create Project"
```

### 第 2 步：导入脚本

```
1. 在 Project 窗口，找到 Assets 文件夹
2. 将 daotu-game/game/Scripts 文件夹拖入 Assets/_Project/
3. 等待 Unity 编译脚本（底部状态栏显示 "Compiling..."）
```

### 第 3 步：创建场景

```
1. File → New Scene → 2D
2. File → Save As...
3. 命名为：Scene_Village.unity
4. 保存到：Assets/_Project/Scenes/
```

### 第 4 步：设置场景层级

创建以下空对象作为父节点：

```
Hierarchy 窗口右键：
  - Create Empty → 命名为 "Managers"
  - Create Empty → 命名为 "Environment"
  - Create Empty → 命名为 "Characters"
  - Create Empty → 命名为 "UI"
```

### 第 5 步：创建地面

```
1. 右键 Environment → 2D Object → Sprites → Square
2. 重命名为 "Ground"
3. 设置 Transform:
   - Position: (0, 0, 0)
   - Scale: (20, 15, 1)
4. Sprite Renderer:
   - Color: (0.3, 0.5, 0.3, 1)  // 绿色草地
```

### 第 6 步：添加游戏管理器

```
1. 右键 Managers → Create Empty → 命名为 "GameManager"
2. 添加组件：GameManager (从 Scripts/Core/)
3. 添加组件：QuestManager (从 Scripts/Quest/)
4. 添加组件：QuestProgressSystem (从 Scripts/Systems/)
```

### 第 7 步：创建玩家

```
1. 右键 Characters → 2D Object → Sprites → Square
2. 重命名为 "Player"
3. Tag: 设置为 "Player"（重要！）
4. 添加组件：
   - Rigidbody2D (Body Type: Dynamic)
   - CircleCollider2D
   - PlayerController (从 Scripts/Player/)
   - PlayerStats (从 Scripts/Player/)
   - PlayerInventory (从 Scripts/Player/)
   - PlayerSkills (从 Scripts/Player/)
5. 设置 Transform:
   - Position: (0, 0, 0)
   - Scale: (1, 1, 1)
6. Sprite Renderer:
   - Color: (0.2, 0.5, 1, 1)  // 蓝色代表玩家
```

### 第 8 步：创建村长 NPC

```
1. 右键 Characters → 2D Object → Sprites → Circle
2. 重命名为 "NPC_VillageChief"
3. Tag: 设置为 "NPC"
4. 添加组件：
   - CircleCollider2D (Is Trigger: ✓)
   - QuestNPC (从 Scripts/NPC/)
5. 设置 Transform:
   - Position: (-5, 2, 0)
6. QuestNPC 组件配置:
   - npcName: 村长
   - greetingText: 欢迎来到盘古村，年轻的盘古。外面很危险，先帮我做点事吧。
   - interactionRange: 2
   - availableQuests: []（稍后创建任务数据）
7. Sprite Renderer:
   - Color: (1, 0.8, 0.2, 1)  // 金色代表 NPC
```

### 第 9 步：创建敌人（混沌兽）

```
1. 右键 Characters → 2D Object → Sprites → Square
2. 重命名为 "Enemy_ChaosBeast"
3. Tag: 设置为 "Enemy_ChaosBeast"（重要！用于任务识别）
4. 添加组件：
   - Rigidbody2D (Body Type: Dynamic)
   - CircleCollider2D
   - EnemyBase (从 Scripts/Enemy/)
   - EnemyAI (从 Scripts/Enemy/)
5. 设置 Transform:
   - Position: (8, 0, 0)
6. EnemyBase 组件配置:
   - enemyName: 混沌兽
   - maxHealth: 50
   - attack: 10
   - defense: 5
   - expReward: 20
   - enemyType: Normal
   - canRespawn: ✓
   - respawnDelay: 5
7. Sprite Renderer:
   - Color: (0.8, 0.2, 0.2, 1)  // 红色代表敌人
```

### 第 10 步：创建主相机

```
1. 选中 Main Camera
2. 设置 Transform:
   - Position: (0, 0, -10)
3. Camera 组件:
   - Background: (0.1, 0.1, 0.1, 1)  // 深色背景
   - Orthographic Size: 8
```

### 第 11 步：添加 UI 系统

```
1. 右键 UI → Create Empty → 命名为 "UI_Manager"
2. 添加组件：
   - UIManager (从 Scripts/UI/)
   - DialogUI (从 Scripts/UI/)
   - QuestTrackerUI (从 Scripts/UI/)
3. DialogUI 组件：
   - 留空（会自动创建）
4. QuestTrackerUI 组件:
   - 留空（会自动创建）
```

### 第 12 步：创建任务数据

```
1. Project 窗口右键 → Create → Daotu → Quest → QuestData
2. 命名为：QuestData_KillChaosBeast
3. 配置字段:
   - questId: quest_village_001
   - questName: 初出茅庐
   - description: 村庄外出现了一些混沌兽，去消灭它们证明你的实力。
   - questType: Kill
   - targetCount: 5
   - targetEnemyTag: Enemy_ChaosBeast
   - rewardExp: 100
   - nextQuest: (留空)
```

### 第 13 步：配置 NPC 任务

```
1. 选中 NPC_VillageChief
2. QuestNPC 组件:
   - availableQuests: 点击 + 号
   - 拖入刚才创建的 QuestData_KillChaosBeast
```

### 第 14 步：设置光照（可选）

```
1. 删除默认 Directional Light（2D 项目不需要）
2. 或者保留用于简单照明
```

### 第 15 步：测试场景

```
1. 点击 Unity 编辑器顶部的 ▶ Play 按钮
2. 按 WASD 移动玩家
3. 靠近村长 NPC（2 米内）
4. 按 F 键打开对话
5. 点击"接取：初出茅庐"
6. 移动到敌人附近
7. 按 J 键攻击（如果实现了技能系统）
8. 击杀 5 只敌人后，任务进度自动更新
9. 返回村长处置交付任务
```

---

## 方式二：使用编辑器脚本自动创建（推荐）

创建一个编辑器脚本，一键生成场景：

### 创建编辑器脚本

```
1. 在 Project 窗口创建文件夹：Assets/_Project/Editor/
2. 右键 → Create → C# Script
3. 命名为：SceneBuilder.cs
4. 粘贴下方代码
```

### SceneBuilder.cs 代码

```csharp
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

namespace DaotuGame.Editor
{
    /// <summary>
    /// 场景构建工具 - 一键创建新手村场景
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
            SceneManager.SaveScene(scene, scenePath);

            Debug.Log("✅ 新手村场景创建完成！");
            Debug.Log($"📁 场景已保存到：{scenePath}");
        }

        private static void CreateHierarchy()
        {
            CreateEmptyObject("Managers");
            CreateEmptyObject("Environment");
            CreateEmptyObject("Characters");
            CreateEmptyObject("UI");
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
            mat.color = new Color(0.3f, 0.5f, 0.3f, 1f);
            renderer.sharedMaterial = mat;

            // 移除碰撞体（2D 游戏不需要 3D 碰撞）
            Object.Destroy(ground.GetComponent<Collider>());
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
            mat.color = new Color(0.2f, 0.5f, 1f, 1f);
            renderer.sharedMaterial = mat;

            // 移除默认 Collider（已有 2D 碰撞体）
            Object.Destroy(player.GetComponent<Collider>());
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
            mat.color = new Color(1f, 0.8f, 0.2f, 1f);
            renderer.sharedMaterial = mat;

            Object.Destroy(npc.GetComponent<Collider>());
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
            mat.color = new Color(0.8f, 0.2f, 0.2f, 1f);
            renderer.sharedMaterial = mat;

            Object.Destroy(enemy.GetComponent<Collider>());
        }

        private static void SetupCamera()
        {
            Camera.main.transform.position = new Vector3(0, 0, -10);
            Camera.main.orthographicSize = 8;
            Camera.main.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 1f);
        }

        private static void CreateEmptyObject(string name)
        {
            GameObject obj = new GameObject(name);
            // 根据名称设置父对象
            if (name != "Managers" && name != "Environment" && 
                name != "Characters" && name != "UI")
            {
                // 顶层对象
            }
        }

        [MenuItem("Tools/道途游戏/创建任务数据")]
        public static void CreateQuestData()
        {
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
                Debug.Log("🎉 完整设置完成！按 Play 开始测试。");
            }
        }
    }
}
```

### 使用编辑器脚本

```
1. 保存 SceneBuilder.cs
2. 返回 Unity，等待编译完成
3. 顶部菜单：Tools → 道途游戏 → 完整设置向导
4. 点击"确定"
5. 场景自动创建完成！
```

---

## 方式三：使用命令行（高级）

如果需要在服务器或 CI/CD 中创建场景，可以使用 Unity 命令行：

```bash
# 在 Unity 项目中执行
unity -batchmode -quit -projectPath /path/to/project \
  -executeMethod DaotuGame.Editor.SceneBuilder.CreateVillageScene
```

---

## 场景配置检查清单

创建完成后，检查以下项目：

- [ ] 场景已保存到 `Assets/_Project/Scenes/`
- [ ] Player 的 Tag 设置为 "Player"
- [ ] Enemy 的 Tag 设置为 "Enemy_ChaosBeast"
- [ ] GameManager、QuestManager、QuestProgressSystem 已添加
- [ ] Player 有 PlayerInventory 组件
- [ ] NPC 有 QuestNPC 组件并配置了任务
- [ ] UI 管理器有 DialogUI 和 QuestTrackerUI
- [ ] 任务数据资产已创建

---

## 常见问题

### Q: 编译错误 "Namespace not found"
**A**: 确保 Scripts 文件夹结构正确：
```
Assets/_Project/Scripts/Core/
Assets/_Project/Scripts/Player/
Assets/_Project/Scripts/Enemy/
...
```

### Q: NPC 按 F 没反应
**A**: 检查：
1. 玩家和 NPC 距离是否 < 2 米
2. Player 的 Tag 是否为 "Player"
3. QuestNPC 组件是否已添加

### Q: 任务进度不更新
**A**: 检查：
1. Enemy 的 Tag 是否与任务配置的 targetEnemyTag 一致
2. QuestProgressSystem 组件是否存在于场景中
3. 查看 Console 是否有错误日志

### Q: UI 没有显示
**A**: 检查：
1. Canvas 是否存在
2. DialogUI 和 QuestTrackerUI 组件是否已添加
3. 按 Q 键切换任务追踪 UI
4. 按 F 键打开对话 UI

---

## 下一步

场景创建完成后：

1. **测试任务流程**: 接任务 → 打怪 → 交付
2. **添加更多 NPC**: 铁匠、长老
3. **创建更多任务**: 收集任务、对话任务
4. **添加美术资源**: 替换方块为精灵图
5. **添加音效**: BGM、技能音效

---

**创建时间**: 2026-05-21  
**适用项目**: daotu-game  
**Unity 版本**: 2022.3 LTS
