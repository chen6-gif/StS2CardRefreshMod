# 快速开始

## 1️⃣ 配置游戏路径

```bash
# 复制配置文件
copy local.props.example local.props

# 用记事本打开 local.props，修改游戏路径
notepad local.props
```

修改为你的实际路径，例如：
```xml
<Project>
  <PropertyGroup>
    <STS2GamePath>D:\Steam\steamapps\common\Slay the Spire 2</STS2GamePath>
  </PropertyGroup>
</Project>
```

## 2️⃣ 编译mod

**方式A: 使用脚本（推荐）**
```bash
# Windows
build.bat

# Linux/Mac
./build.sh
```

**方式B: 使用Visual Studio**
1. 双击打开 `CardRefreshMod.csproj`
2. 按 `Ctrl+Shift+B` 编译
3. mod会自动复制到游戏目录

**方式C: 命令行**
```bash
dotnet build -c Release
```

## 3️⃣ 启动游戏

1. 正常启动杀戮尖塔2
2. 看到mod加载提示时选择 **"Yes"**
3. 进入战斗后胜利，在卡牌奖励界面会看到 **"刷新卡牌 (3/3)"**

## ⚠️ 重要提示

**当前版本为开发框架**，可能无法直接运行。需要：

1. **反编译游戏DLL** 找到正确的类名和方法
2. **修改Patch代码** 更新占位符
3. **测试调试** 查看游戏日志

详细调试步骤请查看 [DEBUG.md](DEBUG.md)

## 📋 文件说明

```
StS2CardRefreshMod/
├── ModEntry.cs                      # Mod入口
├── Patches/
│   ├── CardRewardRefreshPatch.cs   # 刷新逻辑
│   └── CardRewardUIPatch.cs        # UI添加
├── CardRefreshMod.csproj           # 项目配置
├── local.props.example             # 路径配置模板
├── README.md                       # 完整说明
├── DEBUG.md                        # 调试指南
├── QUICKSTART.md                   # 本文件
├── build.bat / build.sh            # 构建脚本
└── project.godot                   # Godot配置
```

## 🐛 遇到问题？

1. **编译错误**：检查 `local.props` 中的游戏路径是否正确
2. **mod不加载**：查看游戏日志 `%AppData%\Roaming\SlayTheSpire2\Player.log`
3. **功能不工作**：按照 `DEBUG.md` 的步骤进行调试

## 🎯 功能目标

- ✅ 项目结构搭建完成
- ✅ Harmony patch框架完成
- ✅ 刷新次数追踪完成
- ⚠️ 需要找到正确的UI类和方法
- ⚠️ 需要测试和调试

## 🔧 下一步

参考 [DEBUG.md](DEBUG.md) 使用 dnSpy 反编译游戏，找到正确的类名和方法名。
