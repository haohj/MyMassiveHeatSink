# MyMassiveHeatSink

一个用于《Oxygen Not Included（缺氧）》的反熵热量中和器增强 Mod。

本 Mod 的目标是：在保留原版核心玩法的前提下，让建筑更可控、更稳定，并提供可配置能力。

## 功能概览

- 将 `MyMassiveHeatSink` 注入研究树（`PressureManagement`）和建造栏（`Utilities`）。
- 支持配置工作时吸/放热强度（`ExhaustKilowattsWhenActive`）。
- 支持配置最低工作温度（摄氏度）。
- 反熵热量中和器设置为：
  - 不可淹没（`Floodable = false`）
  - 不可掩埋（`Entombable = false`）
- 输入气体限制为**氢气**（Hydrogen only）。
- 支持建筑内参数调节（每台建筑实例独立设置，可复制设置）。
- 默认文案为中文，并提供多语言翻译文件（英文、日文、韩文、俄文、德文、法文）。

## 与原版差异

- 原版反熵热量中和器无法直接像普通建筑那样通过该 Mod 的方式进行可配置扩展。
- 本 Mod 提供了可调参数，并在实现中加入温度边界保护，避免极端配置导致模拟异常。

## 配置项说明

配置类：`Config.cs`

- `ExhaustKilowattsWhenActive`
  - 含义：建筑工作时额外吸/放热功率（kW），不含建筑固定的 -64 kW 制冷。
  - 默认值：`-64`。
  - 负值表示吸热（制冷），正值表示放热。
  - 当前限制：`[-64.0, 500.0]`（代码中仍会做安全钳制）。
- `minimumTemperature`（对应代码属性 `MinimumTemperatureC`，配置文件中只识别 `minimumTemperature`）
  - 含义：最低工作温度（单位：摄氏度）。
  - 低于该温度时建筑停止工作。
  - 默认值：`-173`。
  - 当前限制：`[-173.0, 200.0]`。
- 配置文件位置：`mods/config/MyMassiveHeatSink/config.json`（在游戏“Mod 选项”中保存后生成）
  - 与 Mod 安装目录分开存放，更新 Mod 不会覆盖玩家设置。
  - 文件缺失或读取失败时使用默认值。

## 建筑内调节（实例级）

组件：`SetMassiveHeatSinkConfig.cs`

- 通过滑条实现**每台建筑独立**的最低工作温度调节。
- 滑条范围：`-173` 到 `200`（摄氏度）。
- 调整结果直接写入当前建筑实例的 `MinimumOperatingTemperature`，不会污染全局配置。
- 支持“复制建筑设置”。

## 运行安全策略

为避免出现模拟温度断言（如 `final_temperature` 越界）：

- 对最低工作温度进行钳制（`-173` 到 `200` 摄氏度）。
- 对吸热下限进行保护（避免过强负值导致瞬时越界）。
- 管道短暂断气时继续使用内部存储的氢气（与原版一致），氢气耗尽后自动停机。

## 常见问题（FAQ）

### 1) 报错：`SimMessage: Assert failed: 0 <= final_temperature && final_temperature <= SIM_MAX_TEMPERATURE`

通常由极端配置导致（例如最低温度过低或热量参数过激）。

建议将配置调整到安全范围，例如：

```json
{"ExhaustKilowattsWhenActive":-64.0,"minimumTemperature":-173.0}
```

更保守配置：

```json
{"ExhaustKilowattsWhenActive":-16.0,"minimumTemperature":100.0}
```

### 2) 输入气体到底是不是只允许氢气？

当前实现是**只允许氢气**：

- `ElementConverter` 消耗项为 Hydrogen。
- `ConduitConsumer.capacityTag` 设为 Hydrogen。

### 3) 为什么我改了全局配置，但某台建筑表现不同？

因为启用了建筑内实例级调节。已经放置并单独调过参数的建筑，会优先使用该实例值。

## 项目结构（主要文件）

- `MyMassiveHeatSink.cs`：建筑定义与组件装配（核心逻辑）
- `Config.cs`：Mod 配置项定义
- `SetMassiveHeatSinkConfig.cs`：建筑内滑条与实例级参数同步
- `Patch.cs`：Mod 入口、PLib 初始化、本地化注册
- `Study.cs`：科技树注入
- `BuildingFence.cs`：建造栏注入
- `STRINGS.cs`：本地化字符串键定义
- `translations/`：多语言翻译文件（`zh/en/ja/ko/ru/de/fr`）
- `Utils.cs`：翻译文件加载工具

## 安装方式

1. 在 Steam 创意工坊搜索并订阅本 Mod（关键词可用“反熵热量中和器”或项目名）。
2. 启动游戏并在 Mod 列表中启用。
3. 进入游戏后在研究与建造栏中确认建筑已注入。

## 开发构建与打包

### 1) 构建前准备

- 安装 .NET Framework 4.8.1 Developer Pack（Targeting Pack）。
- 若缺失会出现：
  - `error MSB3644: 找不到 .NETFramework,Version=v4.8.1 的引用程序集`

### 2) 编译 DLL

在项目根目录执行（任选其一）：

```powershell
msbuild .\MyMassiveHeatSink.csproj /t:Build /p:Configuration=Release
```

```powershell
dotnet build .\MyMassiveHeatSink.csproj -c Release
```

编译产物默认位于：

- `bin/Release/MyMassiveHeatSink.dll`

### 3) 组装 Mod 发布目录

建议打包目录结构如下（`<mod_root>` 为最终发布目录）：

```text
<mod_root>/
  MyMassiveHeatSink.dll
  PLib.dll
  mod.yaml
  mod_info.yaml
  README.md
  translations/
    zh.po
    en.po
    ja.po
    ko.po
    ru.po
    de.po
    fr.po
```

本仓库里元数据文件位于项目根目录：

- `mod.yaml`
- `mod_info.yaml`

打包时它们与 `MyMassiveHeatSink.dll` 保持同级即可。

`PLib.dll` 是运行依赖，必须一起打包（除非已合并进 `MyMassiveHeatSink.dll`），否则 Mod 无法加载。

配置文件注意事项：

- 不需要打包 `config.json`，默认值定义在 `Config.cs` 中。
- 玩家设置保存在 `mods/config/MyMassiveHeatSink/config.json`；1.1.0 之前保存在 Mod 根目录的旧设置不会自动迁移。
- 最低工作温度的键名是 `minimumTemperature`，写成 `MinimumTemperatureC` 会被忽略。

翻译文件注意事项：

- `translations` 目录必须与 `MyMassiveHeatSink.dll` 同级。
- 如果缺少某个语言的 `.po` 文件，该语言会回退到英文（`en.po`）；英文文件也缺失时使用代码默认文案（中文）。
- 不要把翻译文件放在 `mod-config/translations` 作为最终发布路径。

### 4) 本地安装测试（不经过工坊）

将 `<mod_root>` 复制到 ONI 本地 Mod 目录：

- `C:\Users\<你的用户名>\Documents\Klei\OxygenNotIncluded\mods\local\<mod_id>\`

其中 `<mod_id>` 推荐使用：

- `MyMassiveHeatSink`

启动游戏后在 Local Mods 中启用并验证。

## 上传到 Steam 创意工坊

推荐流程（使用 ONI 内置上传）：

1. 先按上面的“本地安装测试”准备好 `mods/local/<mod_id>`。
2. 启动游戏，进入 Mod 管理界面。
3. 在 Local Mods 中找到你的 Mod，点击 Upload/Update（上传/更新）。
4. 填写更新说明并确认上传。

上传前建议核对：

- `mod.yaml` 的 `staticID` 与目录名、项目 ID 一致（当前为 `MyMassiveHeatSink`）。
- `mod_info.yaml` 中 `version`、`minimumSupportedBuild` 已更新到目标版本。
- `README` 与工坊说明同步（功能、配置项、兼容说明）。

## 发布检查清单

- Release 编译成功（生成最新 `MyMassiveHeatSink.dll`）。
- `mod.yaml` / `mod_info.yaml` 位于包根目录且字段正确。
- 进游戏可见建筑、可研究、可建造、可运行。
- 气体输入确认为氢气、温度滑条可实例级调节。
- 极端配置不会再触发温度断言。

## 兼容与注意事项

- 建议与会修改同一建筑定义（`MassiveHeatSink`）的 Mod 错峰排查冲突。
- 若遇到异常，优先检查配置值是否超出合理范围、是否有其他温度系统改动 Mod 并存。
- 发布包中务必包含 `translations/` 目录（与 DLL 同级），否则本地化不会生效。

## 致谢

感谢 ONI 社区与 PLib/Harmony 生态提供的工具支持。
