# DialogUI 使用指南

## 功能特性

✅ **逐字显示效果** - 对话文字逐字出现，增强代入感  
✅ **多页对话支持** - 长按 F 键翻页  
✅ **选项分支系统** - 最多 4 个选项，支持任务接取  
✅ **NPC 头像显示** - 左侧显示 NPC 肖像  
✅ **自动创建 UI** - 场景中无 Canvas 时自动创建  
✅ **键盘快捷键** - F 继续/翻页，ESC 关闭  

---

## 快速开始

### 方式 1：自动模式（推荐）

无需手动配置，`DialogUI` 会自动创建 Canvas 和 UI 元素：

```csharp
// 在任意脚本中调用
var dialogUI = DialogUI.Instance;
dialogUI.ShowDialog("你好，年轻的盘古。外面很危险，要小心。");
```

### 方式 2：手动配置

在 Unity 编辑器中配置 UI 引用，获得更好的视觉效果：

1. 创建 Canvas（或使用现有 Canvas）
2. 创建对话框面板（参考下方结构）
3. 将引用拖到 `DialogUI` 组件上

---

## API 参考

### 1. 简单对话（无选项）

```csharp
DialogUI.Instance.ShowDialog("你好，旅行者！");
```

### 2. 带 NPC 信息的对话

```csharp
DialogUI.Instance.ShowDialog("欢迎来到盘古村。", npc);
```

### 3. 多页对话

```csharp
string[] pages = new string[]
{
    "很久以前，混沌初开...",
    "盘古族在这片土地上建立了家园。",
    "但现在，原始兽开始入侵。"
};
DialogUI.Instance.ShowDialog(pages, npc);
```

### 4. 带选项的对话

```csharp
string text = "有什么我可以帮你的吗？";
string[] options = new string[] 
{
    "我想接取任务",
    "我想学习技能",
    "离开"
};
System.Action[] callbacks = new System.Action[]
{
    () => OpenQuestList(),
    () => OpenSkillTree(),
    () => { /* 离开，什么也不做 */ }
};

DialogUI.Instance.ShowDialogWithOptions(text, options, callbacks, npc);
```

---

## 与 QuestNPC 集成

`QuestNPC` 已自动集成 `DialogUI`，无需额外配置：

1. 在 NPC 游戏对象上添加 `QuestNPC` 组件
2. 配置 `availableQuests` 数组
3. 玩家靠近按 F 键，自动打开带选项的对话界面

---

## UI 结构（自动创建）

```
DialogCanvas (Canvas)
├── DialogPanel (对话框)
│   ├── NPCPortrait (NPC 头像)
│   │   └── NPCName (名字)
│   ├── DialogText (对话内容)
│   └── ContinueTip (继续提示)
└── OptionsPanel (选项面板)
    ├── Option1 (按钮)
    ├── Option2 (按钮)
    ├── Option3 (按钮)
    └── Option4 (按钮)
```

---

## 配置参数

| 参数 | 默认值 | 说明 |
|------|--------|------|
| `textSpeed` | 0.05 | 逐字显示速度（秒/字） |
| `maxOptions` | 4 | 最大选项数 |
| `interactKey` | F | 继续/翻页键 |
| `closeKey` | Escape | 关闭对话键 |

---

## 自定义外观

### 修改对话框背景颜色

```csharp
// 在 DialogUI.cs 的 CreateDialogPanel() 中
bg.color = new Color(0.05f, 0.05f, 0.1f, 0.95f); // 修改这里
```

### 修改文字颜色

```csharp
// 对话内容颜色
dialogText.color = new Color(0.95f, 0.95f, 0.95f, 1f);

// NPC 名字颜色
npcNameText.color = new Color(1f, 0.9f, 0.5f, 1f);
```

### 修改字体大小

```csharp
dialogText.fontSize = 16;  // 对话内容
npcNameText.fontSize = 18; // NPC 名字
```

---

## 进阶用法

### 1. 对话中播放动画

```csharp
public IEnumerator ShowDialogWithAnimation(string text, Animator animator)
{
    DialogUI.Instance.ShowDialog(text);
    
    // 等待对话显示完成
    while (DialogUI.Instance.isTyping)
    {
        yield return null;
    }
    
    // 播放 NPC 动画
    animator.SetTrigger("Talk");
}
```

### 2. 根据玩家选择改变剧情

```csharp
string[] options = new string[] { "帮助村民", "拒绝请求" };
System.Action[] callbacks = new System.Action[]
{
    () => StartHelpQuest(),
    () => 
    {
        DialogUI.Instance.ShowDialog("好吧，我理解你有自己的使命。");
        // 记录玩家选择了拒绝
        GameManager.Instance.SetFlag("rejectedVillagerRequest", true);
    }
};
```

### 3. 条件选项（根据玩家状态显示/隐藏）

```csharp
System.Collections.Generic.List<string> options = new System.Collections.Generic.List<string>();
System.Collections.Generic.List<System.Action> callbacks = new System.Collections.Generic.List<System.Action>();

options.Add("接取任务");
callbacks.Add(() => AcceptQuest());

// 只有在完成任务 1 后才显示第二个选项
if (QuestManager.Instance.IsQuestCompleted("quest_001"))
{
    options.Add("询问关于隐藏 Boss 的事");
    callbacks.Add(() => ShowSecretBossInfo());
}

DialogUI.Instance.ShowDialogWithOptions(
    "有什么我可以帮你的吗？",
    options.ToArray(),
    callbacks.ToArray()
);
```

---

## 注意事项

1. **单例模式**: `DialogUI.Instance` 确保场景中只有一个对话 UI
2. **Canvas 层级**: 对话框会覆盖在游戏画面上方（ScreenSpaceOverlay）
3. **输入锁定**: 对话期间建议暂停游戏或锁定玩家输入
4. **文本长度**: 单页对话建议不超过 200 字，过长请分页

---

## 调试技巧

### 1. 测试对话

在 Unity 中创建测试脚本：

```csharp
using UnityEngine;
using DaotuGame.UI;

public class DialogTest : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            DialogUI.Instance.ShowDialog("这是一段测试对话。\\n\\n按 F 继续，按 ESC 关闭。");
        }
    }
}
```

### 2. 查看日志

对话系统会输出调试信息：
```
[DialogUI] Canvas 和 UI 元素自动创建完成
[DialogUI] 对话已关闭
```

---

## 待完善功能

- [ ] 支持打字机音效
- [ ] 支持 NPC 表情变化
- [ ] 支持对话跳过（长按 F 立即显示下一页）
- [ ] 支持对话历史回顾
- [ ] 支持多语言（本地化）

---

**相关文件**:
- `Scripts/UI/DialogUI.cs` - 对话 UI 核心
- `Scripts/NPC/QuestNPC.cs` - 任务 NPC（已集成 DialogUI）
