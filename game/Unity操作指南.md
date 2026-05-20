# Unity 编辑器操作指南 -- 道图·盘古纪

本指南从零开始，详细说明如何在 Unity 编辑器中搭建「道图·盘古纪」项目。
预计总耗时：**约 85 分钟**（不含素材制作时间）。

---

## 第一步：创建项目（预计 10 分钟）

### 1.1 新建 Unity 项目

1. 打开 **Unity Hub**
2. 点击右上角 **「New Project」**（新建项目）按钮
3. 在模板选择页面，选择 **「2D」** 模板
4. 在 **「Project Name」** 输入框中输入：`DaotuPanguJi`
5. 在 **「Location」** 中选择你希望保存项目的文件夹路径
6. 点击 **「Create Project」**（创建项目）
7. 等待 Unity 编辑器加载完成（首次打开可能需要 1-3 分钟）

### 1.2 安装 Universal RP（URP）

1. 在 Unity 编辑器顶部菜单栏，点击 **Window** → **Package Manager**
2. 在 Package Manager 窗口左上角的下拉菜单中，选择 **「Unity Registry」**
3. 在搜索框中输入：`Universal RP`
4. 找到 **Universal RP** 包，点击右下角的 **「Install」** 按钮
5. 等待安装完成（可能需要 1-2 分钟）
6. 如果弹出重启提示，点击 **Restart**

### 1.3 创建 URP Asset

1. 在 Project 窗口中，右键点击 **Assets** 文件夹
2. 依次选择 **Create** → **Rendering** → **URP Asset (with 2D Renderer)**
3. 将新创建的资产重命名为 `URP2DAsset`
4. 双击打开该资产，确认 Renderer List 中包含一个 `2D Renderer` 数据

### 1.4 设置 Graphics 使用 URP

1. 在顶部菜单栏，点击 **Edit** → **Project Settings**
2. 在左侧列表中点击 **Graphics**
3. 找到 **Scriptable Render Pipeline Settings** 字段
4. 将刚才创建的 `URP2DAsset` 从 Project 窗口拖入该字段
5. 关闭 Project Settings 窗口

### 1.5 设置 Sorting Layers

1. 点击 **Edit** → **Project Settings**
2. 在左侧列表中点击 **Tags and Layers**
3. 展开 **Sorting Layers** 区域
4. 点击 **+** 按钮，依次添加以下层级（从上到下排列）：
   - `Background`
   - `Ground`
   - `Items`
   - `Enemies`
   - `Player`
   - `Effects`
   - `Foreground`
5. 添加完成后，确保层级顺序如上所示（可通过拖拽调整顺序）

### 1.6 设置 Tags

1. 仍在 **Tags and Layers** 设置页面
2. 展开 **Tags** 区域
3. 点击 **+** 按钮，依次添加以下 Tag：
   - `Player`
   - `Enemy`
   - `NPC`
   - `Item`
   - `Projectile`
   - `Interactable`
   - `Boss`

### 1.7 设置 Layers

1. 仍在 **Tags and Layers** 设置页面
2. 展开 **Layers** 区域（注意不是 Sorting Layers）
3. 在空的 Layer 槽位中依次输入以下名称：
   - Layer 8：`Player`
   - Layer 9：`Enemy`
   - Layer 10：`Item`
   - Layer 11：`Projectile`
   - Layer 12：`Obstacle`
   - Layer 13：`Interactable`
4. 关闭 Project Settings

### 常见问题排查

| 问题 | 解决方案 |
|------|----------|
| 找不到 URP Asset 选项 | 确认已安装 Universal RP 包；尝试重启 Unity |
| Graphics 设置中没有 SRP 字段 | 确认 Unity 版本为 2021.3 或更高 |
| Sorting Layers 无法添加 | 确保点击的是 `+` 按钮而非输入框 |
| Tags 添加后不生效 | 保存项目后重新加载场景 |

---

## 第二步：导入脚本（预计 5 分钟）

### 2.1 复制脚本文件

1. 打开系统的文件资源管理器
2. 将项目中的 `Scripts` 文件夹整体复制到 Unity 项目的 `Assets/_Project/Scripts/` 路径下
3. 回到 Unity 编辑器，等待右下角的加载进度条完成（Unity 会自动检测新文件并编译）

### 2.2 检查编译结果

1. 查看 Unity 编辑器底部的 **Console** 窗口（如果没有显示，点击顶部菜单 **Window** → **General** → **Console**）
2. 确认没有红色错误信息
3. 如果有黄色警告信息，暂时可以忽略

### 2.3 排查命名空间错误

如果 Console 中出现红色错误：

1. 检查错误信息中提到的命名空间（如 `DaotuGame.Player`、`DaotuGame.Enemy` 等）
2. 确认文件夹结构与命名空间一致：
   ```
   Scripts/
   ├── Combat/          → DaotuGame.Combat
   ├── Core/            → DaotuGame.Core
   ├── Enemy/           → DaotuGame.Enemy
   ├── Items/           → DaotuGame.Items
   ├── Player/          → DaotuGame.Player
   ├── Quest/           → DaotuGame.Quest
   ├── Stats/           → DaotuGame.Player（FiveElements.cs 在 DaotuGame.Player 命名空间中）
   └── UI/              → DaotuGame.UI
   ```
3. 如果路径不一致，调整文件夹结构使其匹配命名空间

### 常见问题排查

| 问题 | 解决方案 |
|------|----------|
| 大量红色编译错误 | 检查 Unity 版本是否支持 C# 特性（建议 2021.3 LTS 或更高） |
| 找不到命名空间 | 确认文件夹结构与脚本中的 `namespace` 声明一致 |
| 脚本图标显示为文本 | 脚本可能有语法错误，检查 Console 中的具体错误信息 |
| 编译卡住不动 | 关闭 Unity，删除 `Library` 文件夹，重新打开 Unity |

---

## 第三步：创建 Player 预制体（预计 15 分钟）

### 3.1 创建 Player 空物体

1. 在 Hierarchy 窗口空白处右键 → **Create Empty**
2. 将新物体重命名为 `Player`
3. 在 Inspector 窗口顶部，点击 **Tag** 下拉菜单 → 选择 `Player`
4. 点击 **Layer** 下拉菜单 → 选择 `Player`
5. 如果弹出「Change children too?」提示，点击 **Yes, change children」

### 3.2 添加 SpriteRenderer

1. 选中 `Player` 物体
2. 在 Inspector 中点击 **Add Component**
3. 搜索 `Sprite Renderer` 并添加
4. 在 SpriteRenderer 组件中：
   - **Sprite**：暂时留空或拖入一个占位 Sprite
   - **Sorting Layer**：设置为 `Player`
   - **Order in Layer**：设置为 `0`

### 3.3 添加 Rigidbody2D

1. 选中 `Player` 物体
2. 点击 **Add Component** → 搜索 `Rigidbody 2D` → 添加
3. 在 Rigidbody2D 组件中设置：
   - **Body Type**：`Dynamic`
   - **Gravity Scale**：`0`（2D 俯视角游戏不需要重力）
   - **Constraints** → 勾选 **Freeze Rotation Z**（防止角色旋转）

### 3.4 添加 BoxCollider2D

1. 选中 `Player` 物体
2. 点击 **Add Component** → 搜索 `Box Collider 2D` → 添加
3. 调整 **Size** 的 X 和 Y 值以匹配角色大小（例如 X=0.8, Y=0.8）

### 3.5 添加 PlayerController 脚本

1. 选中 `Player` 物体
2. 点击 **Add Component** → 搜索 `Player Controller` → 添加
3. 在 PlayerController 组件中设置：
   - **Move Speed**：`5`
   - **Sprint Multiplier**：`1.5`

### 3.6 添加 PlayerStats 脚本

1. 选中 `Player` 物体
2. 点击 **Add Component** → 搜索 `Player Stats` → 添加
3. 在 PlayerStats 组件中设置：
   - **Max Health**：`100`
   - **Level**：`1`
   - **Exp To Next Level**：`100`
   - **Realm**：`1`

### 3.7 添加 PlayerSkills 脚本

1. 选中 `Player` 物体
2. 点击 **Add Component** → 搜索 `Player Skills` → 添加
3. 脚本会在 Awake 时自动初始化 5 个五行技能，无需手动配置

### 3.8 添加 PlayerInventory 脚本

1. 选中 `Player` 物体
2. 点击 **Add Component** → 搜索 `Player Inventory` → 添加

### 3.9 添加 Animator 组件

1. 选中 `Player` 物体
2. 点击 **Add Component** → 搜索 `Animator` → 添加
3. （PlayerController 脚本通过 `[RequireComponent(typeof(Animator))]` 要求此组件）

### 3.10 设置脚本引用

1. 选中 `Player` 物体
2. 在 Inspector 中找到 **PlayerController** 组件
3. 将 **Stats** 字段拖入 `Player` 物体上的 `PlayerStats` 组件（或直接拖拽 Player 物体到该字段）
4. 将 **Skills** 字段拖入 `Player` 物体上的 `PlayerSkills` 组件
5. 在 **PlayerSkills** 组件中，将 **Stats** 字段拖入 `PlayerStats` 组件

### 3.11 保存为预制体

1. 在 Project 窗口中，创建文件夹 `Assets/_Project/Prefabs/Player/`
2. 将 Hierarchy 中的 `Player` 物体拖入该文件夹
3. Hierarchy 中的 Player 图标会变成蓝色，表示已成为预制体实例
4. 保持 Hierarchy 中的 Player 实例（场景中需要它）

### 常见问题排查

| 问题 | 解决方案 |
|------|----------|
| Add Component 找不到脚本 | 确认脚本已正确导入且无编译错误 |
| PlayerController 报错缺少 Animator | 添加 Animator 组件即可 |
| Rigidbody2D 角色不受控制 | 确认 Gravity Scale 设为 0 |
| Stats/Skills 引用丢失 | 手动将对应组件拖入 Inspector 字段 |
| 预制体保存后修改不生效 | 需要在 Hierarchy 中双击预制体进入编辑模式，或使用 Overrides → Apply All |

---

## 第四步：创建 Enemy 预制体（预计 10 分钟）

以下以「混沌兽_阴」为例，其他敌人按相同步骤创建，仅修改属性值。

### 4.1 创建 Enemy 空物体

1. 在 Hierarchy 窗口空白处右键 → **Create Empty**
2. 重命名为 `Enemy_ChaosBeast_Yin`
3. 设置 **Tag** 为 `Enemy`
4. 设置 **Layer** 为 `Enemy`

### 4.2 添加 SpriteRenderer

1. 选中 `Enemy_ChaosBeast_Yin`
2. 点击 **Add Component** → `Sprite Renderer`
3. 设置：
   - **Sprite**：暂时留空或使用占位 Sprite
   - **Sorting Layer**：`Enemies`
   - **Order in Layer**：`0`

### 4.3 添加 Rigidbody2D

1. 点击 **Add Component** → `Rigidbody 2D`
2. 设置：
   - **Body Type**：`Dynamic`
   - **Gravity Scale**：`0`
   - **Constraints** → 勾选 **Freeze Rotation Z**

### 4.4 添加 BoxCollider2D

1. 点击 **Add Component** → `Box Collider 2D`
2. 设置：
   - **Is Trigger**：勾选（用于检测与玩家的碰撞）
   - **Size**：调整以匹配敌人大小

### 4.5 添加 EnemyBase 脚本

1. 点击 **Add Component** → 搜索 `Enemy Base` → 添加
2. 在 Inspector 中设置属性值（参照《数据定义说明.md》）：
   - **Enemy Name**：`混沌兽_阴`
   - **Max Health**：`30`
   - **Attack**：`8`
   - **Defense**：`2`
   - **Exp Reward**：`15`
   - **Enemy Type**：`Normal`
   - **Weakness**：`Fire`

### 4.6 添加 EnemyAI 脚本

1. 点击 **Add Component** → 搜索 `Enemy AI` → 添加
2. 在 Inspector 中设置：
   - **Detection Range**：`5`（检测玩家的范围）
   - **Attack Range**：`1`（攻击范围）
   - **Player Layer**：展开下拉菜单 → 勾选 `Player` 层
   - **Move Speed**：`2`（追击速度）
   - **Patrol Speed**：`1`（巡逻速度）
   - **Can Patrol**：勾选
   - **Patrol Radius**：`3`
   - **Patrol Wait Time**：`2`
   - **Attack Cooldown**：`1`

### 4.7 保存为预制体

1. 在 Project 窗口中，创建文件夹 `Assets/_Project/Prefabs/Enemies/`
2. 将 `Enemy_ChaosBeast_Yin` 拖入该文件夹保存为预制体
3. 从 Hierarchy 中删除该物体（稍后通过 EnemySpawner 生成）

### 4.8 创建其他敌人预制体

重复以上步骤创建以下敌人，仅修改 EnemyBase 中的属性值：

**混沌兽_阳（Enemy_ChaosBeast_Yang）：**
- Enemy Name: `混沌兽_阳`, Max Health: `25`, Attack: `10`, Defense: `1`, Exp Reward: `15`, Enemy Type: `Normal`, Weakness: `Earth`

**原始兽（Enemy_OriginalBeast）：**
- Enemy Name: `原始兽`, Max Health: `150`, Attack: `25`, Defense: `10`, Exp Reward: `80`, Enemy Type: `Elite`, Weakness: `Metal`

**原始兽首领（Enemy_OriginalBeastBoss）：**
- Enemy Name: `原始兽首领`, Max Health: `500`, Attack: `50`, Defense: `20`, Exp Reward: `300`, Enemy Type: `Boss`, Weakness: `Metal`
- 建议将 Detection Range 设为 `8`，Attack Range 设为 `2`，Move Speed 设为 `1.5`

### 常见问题排查

| 问题 | 解决方案 |
|------|----------|
| EnemyAI 的 Player Layer 无法选择 | 确认已在 Project Settings → Tags and Layers 中添加 Player Layer |
| 敌人不动 | 确认 Rigidbody2D 的 Body Type 为 Dynamic 且 Gravity Scale 为 0 |
| 敌人穿过玩家 | 检查 Collider 设置；如果需要物理碰撞，取消勾选 Is Trigger |
| Scene 视图中看不到检测范围 | 选中敌人后在 Scene 视图中可看到 Gizmos 绘制的检测圈 |

---

## 第五步：创建场景（预计 20 分钟）

### 5.1 创建新场景

1. 在 Project 窗口中，创建文件夹 `Assets/_Project/Scenes/`
2. 右键点击该文件夹 → **Create** → **Scene**
3. 将新场景重命名为 `Region_PanguTerritory`
4. 双击打开该场景
5. 如果弹出「Save current scene?」提示，点击 **Save**

### 5.2 设置 Main Camera

1. 在 Hierarchy 中选中 **Main Camera**
2. 在 Inspector 中设置：
   - **Position**：X=`0`, Y=`0`, Z=`-10`
   - **Background**：选择深色（如 `#1A1A2E`）
   - **Size**（Camera 组件中的 Orthographic Size）：`5`（控制可视范围大小）

**可选：添加 Cinachine 虚拟摄像机**

1. 安装 Cinemachine：Window → Package Manager → 搜索 `Cinemachine` → Install
2. Hierarchy 右键 → **Cinemachine** → **2D Camera**
3. 选中生成的 `CM vcam1`
4. 在 Inspector 中找到 **Follow** 字段，将 `Player` 物体拖入
5. 设置 **Body** → **Composer** 参数：
   - **Tracked Object Offset**：X=`0`, Y=`1`
   - **Lookahead Time**：`0.5`
   - **Damping**：`1`

### 5.3 创建地面（Tilemap）

1. Hierarchy 右键 → **2D Object** → **Tilemap** → **Rectangular**
2. 这会自动创建一个 Grid 物体，下面包含 Tilemap 子物体
3. 选中 `Tilemap` 子物体
4. 设置 **Sorting Layer** 为 `Ground`，**Order in Layer** 为 `0`
5. 创建 Tile 调色板：
   - Window → **2D** → **Tile Palette** → 点击 **Create New Palette**
   - 命名为 `GroundTiles`，点击 **Create`
   - 选择保存位置为 `Assets/_Project/Art/Tiles/`
6. 创建简单地面 Tile：
   - 在 Tile Palette 窗口中，点击 **Draw** 工具（画笔图标）
   - 使用默认的白色方块 Tile 绘制一块地面区域（约 20x20 格子）
7. 调整 Grid 的 Cell Size 以匹配游戏比例（默认 1x1 即可）

### 5.4 放置 Player

1. 将 Project 窗口中 `Assets/_Project/Prefabs/Player/Player.prefab` 拖入 Hierarchy
2. 设置 Player 的 **Position**：X=`0`, Y=`0`, Z=`0`

### 5.5 放置 EnemySpawner

1. Hierarchy 右键 → **Create Empty**
2. 重命名为 `EnemySpawner`
3. 点击 **Add Component** → 搜索 `Enemy Spawner` → 添加
4. 在 Inspector 中配置 Spawn Points：
   - 点击 **Spawn Points** 列表中的 **+** 按钮添加生成点
   - 为每个生成点创建位置标记：
     - Hierarchy 右键 → Create Empty → 命名为 `SpawnPoint_01`
     - 设置 Position（如 X=`8`, Y=`5`）
     - 将 `SpawnPoint_01` 拖入 Spawn Point 的 **Location** 字段
     - 设置 **Enemy Tag**：`Enemy`
     - 设置 **Max Count**：`5`
     - 设置 **Spawn Interval**：`5`
     - 设置 **Spawn Radius**：`2`
   - 添加 2-3 个生成点，分布在地图不同位置
5. 配置 Boss 生成：
   - 创建空物体 `BossSpawnPoint`，设置 Position（如 X=`15`, Y=`10`）
   - 拖入 EnemySpawner 的 **Boss Spawn Point** 字段
   - 设置 **Boss Tag**：`Boss`

### 5.6 创建区域出口

1. Hierarchy 右键 → **Create Empty**
2. 重命名为 `AreaExit_ToChaosEdge`
3. 设置 Position 到地图边缘（如 X=`18`, Y=`0`）
4. 点击 **Add Component** → `Box Collider 2D`
5. 设置：
   - **Is Trigger**：勾选
   - **Size**：X=`1`, Y=`4`（出口宽度）
6. 创建出口触发脚本（如果项目中有的话），或添加以下逻辑：
   - 点击 **Add Component** → `Scene Loader`
   - 设置场景名称用于跳转

### 5.7 添加背景

1. Hierarchy 右键 → **2D Object** → **Sprite**
2. 重命名为 `Background`
3. 设置 **Position**：X=`0`, Y=`0`, Z=`1`
4. 在 SpriteRenderer 中：
   - **Sprite**：拖入背景图（或暂时留空使用默认白色）
   - **Sorting Layer**：`Background`
   - **Order in Layer**：`0`
   - **Color**：设置为暗色调（如 `#0D1117`）
5. 调整 Sprite 的 **Draw Mode** 为 `Tiled`，**Size** 设为 `40 x 40` 以覆盖整个场景

### 5.8 添加 GameManager

1. Hierarchy 右键 → **Create Empty**
2. 重命名为 `GameManager`
3. 点击 **Add Component** → 搜索 `Game Manager` → 添加

### 常见问题排查

| 问题 | 解决方案 |
|------|----------|
| Tilemap 绘制不显示 | 确认 Tilemap 的 Sorting Layer 设置正确，且 Camera 的 Size 足够大 |
| Player 不在视野内 | 调整 Main Camera 的 Position 或使用 Cinemachine 跟随 |
| EnemySpawner 不生成敌人 | 确认 ObjectPool 已正确初始化，且预制体已注册到对象池 |
| 区域出口无法触发 | 确认 BoxCollider2D 的 Is Trigger 已勾选，且触发脚本逻辑正确 |
| 背景遮挡其他物体 | 检查 Background 物体的 Z 坐标是否大于其他物体 |

---

## 第六步：创建 UI（预计 15 分钟）

### 6.1 创建 Canvas

1. Hierarchy 右键 → **UI** → **Canvas**
2. 选中 `Canvas` 物体，在 Inspector 中设置：
   - **Render Mode**：`Screen Space - Overlay`
   - **Canvas Scaler** 组件：
     - **UI Scale Mode**：`Scale With Screen Size`
     - **Reference Resolution**：X=`1920`, Y=`1080`
     - **Screen Match Mode**：`Match Width or Height`
     - **Match**：`0.5`

3. 选中 `EventSystem` 物体（Canvas 创建时自动生成），确认存在

### 6.2 创建 HUD 面板

1. 选中 `Canvas`，右键 → **UI** → **Panel**
2. 重命名为 `HUDPanel`
3. 设置 Rect Transform：
   - **Anchors**：点击 Anchor Presets 框 → 按住 **Alt** 点击 **top-left**（左上角拉伸）
   - **Left / Top / Right**：`0`
   - **Height**：`200`

### 6.3 创建血条

1. 选中 `HUDPanel`，右键 → **UI** → **Slider**
2. 重命名为 `HealthBar`
3. 设置位置：
   - **Pos X**：`100`, **Pos Y**：`-30`
   - **Width**：`200`, **Height**：`20`
4. 展开 Slider 下的 **Background** 子物体：
   - 设置 **Color**：`#333333`（深灰底色）
5. 展开 **Fill Area** → **Fill**：
   - 设置 **Color**：`#FF4444`（红色）
   - 设置 **Image** 组件的 **Color**：`#FF4444`
6. 展开 **Handle Slide Area**，可以删除或隐藏 Handle（不需要拖拽）

### 6.4 创建经验条

1. 选中 `HUDPanel`，右键 → **UI** → **Slider**
2. 重命名为 `ExpBar`
3. 设置位置：
   - **Pos X**：`100`, **Pos Y**：`-60`
   - **Width**：`200`, **Height**：`12`
4. 设置 Fill 颜色为 `#44AAFF`（蓝色）

### 6.5 创建等级文字

1. 选中 `HUDPanel`，右键 → **UI** → **Text**（Legacy）
2. 重命名为 `LevelText`
3. 设置位置：
   - **Pos X**：`-20`, **Pos Y**：`-30`
   - **Width**：`60`, **Height**：`30`
4. 在 Text 组件中：
   - **Text**：`Lv.1`
   - **Font Size**：`18`
   - **Color**：`#FFFFFF`
   - **Alignment**：居中

### 6.6 创建五行属性显示

1. 选中 `HUDPanel`，右键 → **UI** → **Panel**
2. 重命名为 `FiveElementsPanel`
3. 设置位置（左下角）：
   - **Anchors**：按住 Alt 点击 **bottom-left**
   - **Pos X**：`10`, **Pos Y**：`10`
   - **Width**：`150`, **Height**：`120`
4. 在该面板下创建 5 个 Text：
   - 右键 FiveElementsPanel → UI → Text（Legacy）
   - 分别命名为 `MetalText`、`WoodText`、`WaterText`、`FireText`、`EarthText`
   - 依次设置 Text 内容为：`金: 0`、`木: 0`、`水: 0`、`火: 0`、`土: 0`
   - Font Size：`16`，Color：`#FFFFFF`
   - 垂直排列，间距 20px

### 6.7 创建背包面板

1. 选中 `Canvas`，右键 → **UI** → **Panel**
2. 重命名为 `InventoryPanel`
3. 设置：
   - **Anchors**：居中（Center）
   - **Width**：`400`, **Height**：`500`
   - 取消勾选该物体名称旁的复选框（**默认隐藏**）
4. 在 InventoryPanel 下添加背景：
   - 右键 → UI → Image
   - 重命名为 `Background`
   - 设置 Anchors 为 stretch-all（按住 Alt 点击右下角预设）
   - **Color**：`#1A1A2E`（深蓝背景，半透明效果可设置 Alpha）
5. 添加标题文字：
   - 右键 InventoryPanel → UI → Text
   - Text：`背包`，Font Size：`24`，居中
6. 添加物品格子区域：
   - 右键 InventoryPanel → UI → **Panel**
   - 重命名为 `GridPanel`
   - 添加 **Grid Layout Group** 组件：
     - **Cell Size**：X=`60`, Y=`60`
     - **Spacing**：X=`5`, Y=`5`
     - **Constraint**：`Fixed Column Count`
     - **Constraint Count**：`5`
   - 在 GridPanel 下创建 20 个格子（4行5列）：
     - 可手动创建或通过脚本动态生成
     - 每个格子是一个 UI → Image，命名为 `Slot_01` 到 `Slot_20`

### 6.8 创建暂停面板

1. 选中 `Canvas`，右键 → **UI** → **Panel**
2. 重命名为 `PausePanel`
3. 设置：
   - **Anchors**：stretch-all（覆盖全屏）
   - 取消勾选复选框（**默认隐藏**）
4. 添加半透明背景：
   - 子物体 Image → Color：`#000000`，Alpha：`128`
5. 添加标题文字：`游戏暂停`
6. 添加按钮：
   - 右键 PausePanel → UI → Button → Text
   - 重命名为 `ResumeButton`
   - 设置 Text：`继续游戏`
   - 按钮位置居中偏上

### 6.9 挂载 HUD 和 UIManager

1. 选中 `Canvas` 物体
2. 点击 **Add Component** → 搜索 `UI Manager` → 添加
3. 在 UIManager 组件中拖拽引用：
   - **HUD Panel**：拖入 `HUDPanel`
   - **Inventory Panel**：拖入 `InventoryPanel`
   - **Pause Panel**：拖入 `PausePanel`
4. 选中 `HUDPanel` 物体
5. 点击 **Add Component** → 搜索 `HUD` → 添加
6. 在 HUD 组件中拖拽引用：
   - **Health Bar**：拖入 `HealthBar`（Slider 组件）
   - **Exp Bar**：拖入 `ExpBar`（Slider 组件）
   - **Level Text**：拖入 `LevelText`
   - **Metal Text**：拖入 `MetalText`
   - **Wood Text**：拖入 `WoodText`
   - **Water Text**：拖入 `WaterText`
   - **Fire Text**：拖入 `FireText`
   - **Earth Text**：拖入 `EarthText`
7. 回到 UIManager，将 HUD 组件拖入 **HUD** 字段

### 常见问题排查

| 问题 | 解决方案 |
|------|----------|
| UI 元素在 Game 视图中看不到 | 确认 Canvas 的 Render Mode 为 Screen Space - Overlay |
| UI 元素位置不对 | 检查 Anchors 和 Pivot 设置；使用 Anchor Presets 快速对齐 |
| Slider 不显示进度条 | 确认 Fill 的 Image 组件 Color 不是透明色 |
| Text 显示为方框 | 确认字体支持中文；可更换为支持中文的字体（如思源黑体） |
| 点击按钮没有反应 | 确认 EventSystem 存在；检查 Button 的 OnClick 事件是否绑定 |
| 背包面板一直显示 | 取消勾选物体名称旁的复选框来隐藏 |

---

## 第七步：测试运行（预计 10 分钟）

### 7.1 保存场景

1. 按 **Ctrl + S**（Windows）或 **Cmd + S**（Mac）保存场景
2. 确认 Console 中无错误信息

### 7.2 点击 Play 运行

1. 点击 Unity 编辑器顶部的 **Play** 按钮（或按 **Ctrl + P**）
2. 观察 Game 视图中的运行情况

### 7.3 测试 WASD 移动

1. 按下 **W/A/S/D** 键
2. 预期结果：Player 物体在场景中移动
3. 按住 **Shift** + 移动键，预期移动速度加快（冲刺）
4. 如果角色不移动：
   - 检查 PlayerController 脚本是否正确挂载
   - 检查 Rigidbody2D 是否存在且 Gravity Scale 为 0
   - 检查 Input Manager 中 Horizontal/Vertical 轴是否配置（默认已配置）

### 7.4 测试技能按键

1. 按 **J** 键 → 预期：Console 输出「释放技能: 金刃斩」
2. 按 **K** 键 → 预期：Console 输出「释放技能: 藤蔓缠绕」
3. 按 **L** 键 → 预期：Console 输出「释放技能: 治愈之泉」（需要水属性 >= 5 才能解锁）
4. 按 **U** 键 → 预期：Console 输出「释放技能: 烈焰冲击」（需要火属性 >= 5 才能解锁）
5. 按 **I** 键 → 预期：Console 输出「释放技能: 岩石护盾」（需要土属性 >= 5 才能解锁）

> 注意：技能需要对应五行属性达到 5 点才会解锁。初始状态下所有属性为 0，技能不会释放。可通过 Inspector 临时调高 `PlayerStats` 中的 `fiveElements` 值来测试。

### 7.5 测试敌人 AI

1. 如果已配置 EnemySpawner，等待敌人自动生成
2. 或手动将敌人预制体拖入场景
3. 将 Player 移动到敌人附近（检测范围内）
4. 预期结果：
   - 敌人从巡逻状态切换为追击状态
   - 敌人向 Player 移动
   - 进入攻击范围后，敌人开始攻击
5. 如果敌人不追击：
   - 检查 EnemyAI 的 Player Layer 是否正确设置
   - 在 Scene 视图中确认黄色检测范围 Gizmo 是否显示
   - 确认 Player 物体的 Layer 确实为 `Player`

### 7.6 测试伤害和死亡

1. 让敌人攻击 Player → 预期：HUD 血条减少
2. 让 Player 靠近敌人（如果实现了近战攻击）→ 预期：敌人血量减少
3. 将敌人 currentHealth 设为 1，再让 Player 攻击一次 → 预期：敌人死亡，Console 输出经验增加
4. 如果血条不更新：
   - 检查 HUD 脚本中的 Slider 引用是否正确拖入
   - 检查 PlayerStats 的 OnHealthChanged 事件是否被 UI 订阅

### 7.7 检查 Console 错误

1. 停止 Play 模式
2. 打开 Console 窗口（Window → General → Console）
3. 点击 Console 左上角的过滤按钮，只显示红色错误
4. 逐个排查错误：
   - **NullReferenceException**：检查 Inspector 中是否有未赋值的字段引用
   - **MissingReferenceException**：检查是否有被删除的预制体或物体引用
   - **IndexOutOfRangeException**：检查数组或列表访问是否越界

### 常见问题排查

| 问题 | 解决方案 |
|------|----------|
| Play 后画面全黑 | 检查 Camera Position 和 Background 颜色；确认场景中有可见物体 |
| 角色移动但画面不跟随 | 检查 Camera 位置或 Cinachine 的 Follow 目标 |
| 技能按键无反应 | 五行属性不足时技能不释放；在 Inspector 中临时调高属性值测试 |
| 敌人穿过墙壁 | 需要给墙壁添加 Collider 并设置正确的 Layer 碰撞矩阵 |
| UI 按钮点击穿透 | 检查 GraphicRaycaster 组件是否存在于 Canvas 上 |
| 性能低下 | 检查 EnemySpawner 的 Max Count 是否过高；使用 Profiler 分析性能瓶颈 |

---

## 附录：快捷键参考

| 快捷键 | 功能 |
|--------|------|
| `Ctrl + S` | 保存场景 |
| `Ctrl + P` | 播放/停止 |
| `Ctrl + Z` | 撤销 |
| `Ctrl + Shift + Z` | 重做 |
| `F` | 聚焦选中物体 |
| `W/E/R/T` | 切换移动/旋转/缩放/矩形工具 |
| `Ctrl + D` | 复制选中物体 |
| `Delete` | 删除选中物体 |
| `Ctrl + Shift + B` | 打开 Build Settings |

---

## 附录：项目检查清单

完成以上所有步骤后，确认以下内容：

- [ ] Unity 项目使用 2D 模板创建
- [ ] URP 已安装并配置
- [ ] Sorting Layers 包含 7 个层级
- [ ] Tags 包含 7 个标签
- [ ] Layers 包含 6 个自定义层
- [ ] 所有脚本编译无错误
- [ ] Player 预制体包含所有必要组件和脚本引用
- [ ] 4 种敌人预制体已创建并配置属性值
- [ ] 场景包含地面、Player、EnemySpawner、区域出口
- [ ] HUD 显示血条、经验条、等级、五行属性
- [ ] 背包面板和暂停面板已创建（默认隐藏）
- [ ] UIManager 和 HUD 脚本引用已正确拖拽
- [ ] Play 模式下移动和技能按键正常工作
