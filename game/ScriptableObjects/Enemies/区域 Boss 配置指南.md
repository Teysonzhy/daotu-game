# 区域 Boss 配置指南

**区域**: 东部荒野  
**Boss 名称**: 荒野守卫者  
**推荐等级**: 5 级  
**位置**: 荒野深处

---

## 一、Boss 属性配置

### 基础属性

| 属性 | 数值 | 说明 |
|------|------|------|
| 生命值 | 500 | Boss 血量 |
| 攻击力 | 30 | Boss 攻击伤害 |
| 防御力 | 10 | Boss 防御减伤 |
| 经验奖励 | 300 | 击杀获得经验 |
| 等级 | 5 | Boss 等级 |

### 五行属性

| 属性 | 数值 | 说明 |
|------|------|------|
| 金 | 10 | 物理攻击加成 |
| 木 | 0 | - |
| 水 | 0 | - |
| 火 | 5 | 法术攻击加成 |
| 土 | 15 | 防御加成 |

**弱点**: 木（木克土）  
**抗性**: 火（火生土）

---

## 二、Boss 技能配置

### 技能 1：重击

| 参数 | 数值 |
|------|------|
| 伤害倍率 | 150% |
| 冷却时间 | 3 秒 |
| 攻击范围 | 2.0 |
| 效果 | 普通攻击的 1.5 倍伤害 |

### 技能 2：大地冲击

| 参数 | 数值 |
|------|------|
| 伤害倍率 | 100% |
| 冷却时间 | 8 秒 |
| 攻击范围 | 5.0（圆形 AOE） |
| 效果 | 范围伤害 + 击退 |

### 技能 3：岩石护盾

| 参数 | 数值 |
|------|------|
| 持续时间 | 10 秒 |
| 冷却时间 | 20 秒 |
| 效果 | 防御力 +50% |

---

## 三、掉落配置

### 掉落表

| 物品 | 品质 | 掉落概率 | 数量 |
|------|------|----------|------|
| 荒野守卫者之心 | 稀有（蓝） | 100% | 1 |
| 精钢长剑 | 稀有（蓝） | 50% | 1 |
| 锁子甲 | 稀有（蓝） | 50% | 1 |
| 大型生命药水 | 优秀（绿） | 80% | 2-3 |
| 中型强化石 | 优秀（绿） | 60% | 1-2 |

### 任务物品

| 物品 | 用途 |
|------|------|
| 荒野守卫者之心 | 任务"击败精英"交付物品 |
| 荒野守卫者之心 | 解锁南部森林区域 |

---

## 四、Unity 配置步骤

### 步骤 1：创建 Boss 预制体

```
1. 在 Hierarchy 中创建空对象
   名称：Boss_WildernessGuardian

2. 添加组件:
   - SpriteRenderer（红色方块或 Boss 精灵图）
   - CircleCollider2D
   - Rigidbody2D（Body Type: Dynamic）
   - EnemyBase
   - EnemyAI
   - BossController（如果有 Boss 专属逻辑）

3. 设置 Tag:
   Tag = "Boss_WildernessGuardian"
```

### 步骤 2：配置 EnemyBase 组件

```csharp
// 在 Inspector 中配置 EnemyBase 组件

[Header("Stats")]
enemyName: 荒野守卫者
maxHealth: 500
attack: 30
defense: 10
expReward: 300

[Header("Type")]
enemyType: Boss
weakness: Wood（木）

[Header("Drop")]
dropTable: (创建并拖入 DropTable_Boss_Wilderness 资产)

[Header("重生设置")]
canRespawn: false（Boss 不重生）
```

### 步骤 3：配置 EnemyAI 组件

```csharp
// 在 Inspector 中配置 EnemyAI 组件

[Header("巡逻")]
patrolPoints: [点 1, 点 2, 点 3]（Boss 区域巡逻点）
patrolSpeed: 1.5

[Header("追击")]
chaseSpeed: 3.0
chaseRange: 15.0

[Header("攻击")]
attackRange: 2.5
attackCooldown: 2.0
```

### 步骤 4：创建掉落表

```
1. Project 窗口右键 → Create → Daotu → Items → DropTable
2. 命名为：DropTable_Boss_Wilderness
3. 配置掉落条目:

dropEntries:
  - itemData: (荒野守卫者之心)
    weight: 100
    minCount: 1
    maxCount: 1
  - itemData: (精钢长剑)
    weight: 50
    minCount: 1
    maxCount: 1
  - itemData: (锁子甲)
    weight: 50
    minCount: 1
    maxCount: 1
  - itemData: (大型生命药水)
    weight: 80
    minCount: 2
    maxCount: 3
  - itemData: (中型强化石)
    weight: 60
    minCount: 1
    maxCount: 2
```

### 步骤 5：放置 Boss

```
1. 将 Boss 预制体拖入场景
2. 位置：东部荒野深处（推荐坐标：(15, 0, 0)）
3. 添加 Boss 战触发器（可选）
```

---

## 五、Boss 战触发器（可选）

### 创建触发区域

```csharp
// 新建脚本：Scripts/Systems/BossTrigger.cs

using UnityEngine;

namespace DaotuGame.Systems
{
    /// <summary>
    /// Boss 战触发器 - 玩家进入区域后触发 Boss 战
    /// </summary>
    public class BossTrigger : MonoBehaviour
    {
        [Header("Boss 引用")]
        public GameObject bossPrefab;
        public Transform bossSpawnPoint;

        [Header("配置")]
        public bool onceOnly = true; // 是否只触发一次

        // 状态
        private bool _hasTriggered = false;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_hasTriggered) return;
            if (!other.CompareTag("Player")) return;

            // 生成 Boss
            if (bossPrefab != null && bossSpawnPoint != null)
            {
                Instantiate(bossPrefab, bossSpawnPoint.position, Quaternion.identity);
                Debug.Log("[Boss 战] 荒野守卫者已生成！");
            }

            // 关闭门或封锁出口（可选）
            // CloseArenaGates();

            if (onceOnly)
            {
                _hasTriggered = true;
                Destroy(gameObject);
            }
        }
    }
}
```

### 配置触发器

```
1. 在 Boss 区域入口创建空对象
2. 添加 BoxCollider2D（Is Trigger: ✓）
3. 添加 BossTrigger 脚本
4. 配置:
   - bossPrefab: (拖入 Boss 预制体)
   - bossSpawnPoint: (Boss 生成点)
   - onceOnly: ✓
```

---

## 六、Boss 战 UI（可选）

### Boss 血条显示

```csharp
// HUDManager.cs 中已包含 Boss 血条支持
// 在 Boss 生成时显示 Boss 血条

public void ShowBossHealthBar(string bossName, int current, int max)
{
    if (bossHealthPanel != null)
    {
        bossHealthPanel.SetActive(true);
        bossNameText.text = bossName;
        bossHealthSlider.maxValue = max;
        bossHealthSlider.value = current;
        bossHealthText.text = $"{current}/{max}";
    }
}
```

---

## 七、测试建议

### 测试流程

```
1. 玩家达到 5 级
   ↓
2. 前往东部荒野深处
   ↓
3. 触发 Boss 战（或 Boss 已存在）
   ↓
4. Boss 战开始
   - Boss 使用技能
   - 玩家躲避和攻击
   ↓
5. Boss 血量降低
   - 50% 血量时可能进入狂暴（可选）
   ↓
6. Boss 死亡
   - 播放死亡动画
   - 生成掉落物
   - 发放经验奖励
   ↓
7. 拾取掉落物
   - 荒野守卫者之心（任务物品）
   - 装备和药水
   ↓
8. 任务完成
   - 解锁南部森林区域
```

### 平衡性调整

如果 Boss 太强：
- 降低攻击力（30 → 25）
- 降低防御力（10 → 8）
- 增加弱点伤害倍率（1.5x → 2.0x）

如果 Boss 太弱：
- 增加生命值（500 → 600）
- 增加技能伤害倍率
- 添加第二阶段（50% 血量后狂暴）

---

## 八、ScriptableObject 数据资产

### Boss 数据配置

```
文件名：Assets/_Project/ScriptableObjects/Enemies/Boss_WildernessGuardian.asset

[Header("基本信息")]
enemyName: 荒野守卫者
enemyType: Boss
weakness: Wood

[Header("属性")]
maxHealth: 500
attack: 30
defense: 10
expReward: 300

[Header("技能")]
skills:
  - skillName: 重击
    damageMultiplier: 1.5
    cooldown: 3
    skillType: Melee
  - skillName: 大地冲击
    damageMultiplier: 1.0
    cooldown: 8
    skillType: AOE
    isAOE: true
    aoeRadius: 5.0
  - skillName: 岩石护盾
    cooldown: 20
    skillType: Buff
    buffDuration: 10
```

---

**创建时间**: 2026-05-21  
**适用区域**: 东部荒野  
**Boss 类型**: 区域 Boss
