# 开发者调试说明

## ⚠️ 当前状态

这是一个**框架性实现**，需要进一步调试和完善。主要问题：

### 待确认的类名和方法

由于杀戮尖塔2尚未公开完整的modding API文档，以下内容需要通过反编译游戏DLL确认：

1. **CardReward的UI显示方法**
   - 当前假设：`CardReward._Ready()` 或类似的Godot生命周期方法
   - 需要确认：实际的UI初始化方法名

2. **CardReward的Populate方法**
   - 当前假设：存在一个`Populate()`方法用于生成卡牌
   - 需要确认：方法签名和参数

3. **UI节点结构**
   - 需要确认卡牌显示的Godot场景结构
   - 找到正确的容器节点路径

## 如何调试

### 方法1: 使用dnSpy反编译游戏DLL

1. 下载 [dnSpy](https://github.com/dnSpy/dnSpy)
2. 打开游戏目录下的 `Slay the Spire 2.dll`
3. 搜索关键类：
   - `CardReward`
   - `Reward`
   - 查看继承关系和方法列表
4. 找到UI相关的方法（可能包含 `Show`, `Display`, `Present` 等关键词）

### 方法2: 运行时日志调试

在mod代码中添加更多日志：

```csharp
// 列出CardReward的所有方法
var methods = typeof(CardReward).GetMethods();
foreach (var method in methods)
{
    UnityEngine.Debug.Log($"[调试] CardReward方法: {method.Name}");
}

// 列出Godot节点树
if (reward is Node node)
{
    PrintNodeTree(node, 0);
}

void PrintNodeTree(Node node, int depth)
{
    UnityEngine.Debug.Log($"{"  ".Repeat(depth)}[节点] {node.Name} ({node.GetType().Name})");
    foreach (Node child in node.GetChildren())
    {
        PrintNodeTree(child, depth + 1);
    }
}
```

### 方法3: 参考BaseLib的实现

查看 `BaseLib-StS2` 项目中：
- `Patches/Fixes/CardRewardSerializationPatches.cs` - CardReward的序列化逻辑
- `Patches/UI/` 目录下的其他UI修改示例

## 修改建议

### 如果CardReward不是Godot Node

CardReward可能只是一个纯数据类，UI由其他类负责显示。需要找到：
- 显示卡牌奖励的UI类（可能叫 `NCardRewardScreen`, `RewardScreen` 等）
- Patch该UI类的显示方法

### 如果找到了正确的方法名

替换 `CardRewardUIPatch.cs` 中的：
```csharp
[HarmonyPatch("_Ready", MethodType.Normal)]  // 改为实际方法名
```

替换 `CardRewardRefreshPatch.cs` 中的：
```csharp
[HarmonyPatch(typeof(CardReward), "Populate")]  // 确认Populate是否正确
```

## 游戏日志位置

编译并运行mod后，查看游戏日志：
- Windows: `%AppData%\Roaming\SlayTheSpire2\Player.log`
- 搜索 `[卡牌刷新]` 查看mod的输出

## 已知的工作原理

✅ 已确认可用的部分：
- Harmony patch机制
- `ConditionalWeakTable` 存储每个CardReward的状态
- `CardCreationOptions` 和 `Player` 作为构造参数

❓ 需要确认的部分：
- UI节点结构
- Populate方法是否存在
- 如何触发UI刷新

## 下一步

1. 使用dnSpy反编译 `Slay the Spire 2.dll`
2. 查找CardReward相关的准确类名和方法
3. 更新patch中的占位符
4. 编译测试
5. 根据游戏日志调整代码

## 社区资源

- [BaseLib-StS2](https://github.com/Alchyr/BaseLib-StS2) - 标准化的mod基础库
- [spire-codex](https://github.com/ptrlrd/spire-codex) - 游戏反编译项目（目前是空的）
- Steam社区的mod开发讨论
