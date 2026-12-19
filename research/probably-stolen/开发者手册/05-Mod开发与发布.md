# 第五篇　Mod 开发与发布

## 23. 从一个最小 Mod 开始

在项目工作目录建立空文件夹，把以下 C# 保存为 `DayTraceMod.cs`。样例在开店来客生成的最后阶段记录当时的队列长度。 [官方中文快速开始](https://github.com/dragonpan2/probably-stolen-modding/blob/main/README.zh-CN.md)

```csharp
namespace HandbookDayTrace;

public sealed class DayTraceMod : IMod
{
    private ModLog log;

    public void Init(ModManifest manifest)
    {
        log = new ModLog(manifest);
    }

    public void OnEnable()
    {
        ModHook.OnGenerateCustomerVeryLate += LogQueue;
    }

    public void OnDisable()
    {
        ModHook.OnGenerateCustomerVeryLate -= LogQueue;
    }

    private void LogQueue(StoreClientManager manager)
    {
        log.Log($"Day {StoreStation.GetDayCounter()} queue at generation end: {manager.clientStack.Count}");
    }
}
```

将 `HandbookDayTrace.dll` 和下面的 `manifest.xml` 置于同一个打包目录。`Assemblies` 必须列出入口 DLL，`Capabilities` 即使为空也要存在。该样例适用本机 Rev13。版本字段在此示例留空，发布版本时按目标游戏分支填并实测。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Manifest>
  <ID>handbook.day_trace</ID>
  <Name>Handbook Day Trace</Name>
  <Author>Local developer</Author>
  <ModVersion>0.1.0</ModVersion>
  <Description>Logs the customer queue at the end of customer generation.</Description>
  <Assemblies>
    <Assembly>HandbookDayTrace.dll</Assembly>
  </Assemblies>
  <Capabilities />
</Manifest>
```

用下面的 `HandbookDayTrace.csproj` 编译。若安装路径变化，改 `HintPath`。涉及更多 Unity API 时，按代码所用类型添加对应模块引用，保持 `Private=false`，编译结果就不会把游戏依赖一起复制到输出目录。

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.1</TargetFramework>
    <LangVersion>latest</LangVersion>
    <AssemblyName>HandbookDayTrace</AssemblyName>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="Assembly-CSharp">
      <HintPath>E:/steam/steamapps/common/Probably Stolen/Probably Stolen_Data/Managed/Assembly-CSharp.dll</HintPath>
      <Private>false</Private>
    </Reference>
  </ItemGroup>
</Project>
```

```powershell
dotnet build .\HandbookDayTrace.csproj -c Release
```

从 `bin/Release/netstandard2.1/` 取编译好的 `HandbookDayTrace.dll`。把 DLL 和 `manifest.xml` 放进同一个包目录。

开发副本部署时将包置于 `Mods/` 的独立子目录，在主菜单启用后重启，进入测试档并开一次卷帘。F8 或 `Player.log` 应看到当天日期和来客生成末尾的队列长度。`OnShutterOpened` 随后还会处理未来来客和空项，故日志标注的是该钩子所处时点。样例的编译、扫描与游戏内验证状态见附录。 [ModLoader.cs](<D:/probably stolen code/Assembly-CSharp/ModLoader.cs:1086>) · [StoreClientManager.cs](<D:/probably stolen code/Assembly-CSharp/StoreClientManager.cs:149>) · [PlayerStore.cs](<D:/probably stolen code/Assembly-CSharp/PlayerStore.cs:1289>)

## 24. 原生 API、常用钩子与资产

| 需求 | 原生接入与时点 |
| --- | --- |
| 自定义物品 | 在 `OnModItemDirectoryInit` 注册工厂，构造时使用稳定 ID，读档也会调用工厂 |
| 纹理、声音、文本 | `Textures/Items`、`Textures/Paper`、`Sounds`、本地化文件按 Loader 读法放置。依赖资产时等 `OnModAssetsLoaded` 并核对 `modId` |
| 抽取项目 | `RegisterLootTable/Group` 与表修改方法，或用 Mod 掉落文件。完整表就绪 `OnLootTablesLoaded`，结算时 `OnLootRolled` |
| 扩充开局 | `AddStartingScenario`、`AddStartingPerk`、`AddDifficulty`。职业初始化、特质效果与难度应用分别接入 |
| 升级与鉴定 | `AddNetworkUpgrade` 设置前置、费用、冷却和效果，`OnNetworkUpgradeUnlocked` 在效果后触发。`AddAppraisalItem` 注册鉴定类型和估价回调 |
| 新地点与夜间事件 | `AddAfterhourLocation` 或地点类，`AddAfterhourEvent` 定义触发、持续和效果。抵达、离开和事件开始结束均有钩子 |
| UI、设置、书和机器窗口 | `CustomUIBuilder`、`AddGameOption*`、`ModConfig`、`PaperBookRegistry`、`Machinery*`。确认窗口标识、输入焦点、关闭清理及语言刷新 |
| 与其他 Mod 协作 | manifest 的 `Prerequisites`，`ModHelper.Expose/Lookup` 和消息接口；缺失依赖时显示降级路径 |
| 异步任务 | `StartCoroutine` 或 `RunInBackground` 与 `RunOnMainThread`。Unity 对象读取写入放主线程，禁用时处理取消 |

`OnNewGameStarted` 发生在初始存档前。续档时用 `OnGameLoadedLate` 读取恢复后的库存。睡前早晚钩子覆盖不同的过夜阶段，醒来钩子发生在自动保存后的晨报 UI。开门、关门、离店、返店及地点抵达和离开分别观察。保证 `OnEnable` 注册和 `OnDisable` 撤销成对，场景对象在使用时重新查找。 [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs>) · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs>) · [官方中文指南](https://github.com/dragonpan2/probably-stolen-modding/blob/main/ModdingGuide.zh-CN.md) · [Rev13 声明与回调索引](附录-Mod接口索引.md)

## 25. 原生事件覆盖之外的扩展

先从界面操作找到真正改变状态的业务方法，然后检查相邻原生钩子。需要 Harmony 时按本机签名确定补丁目标。观察结果通常用 Postfix，需要改变入参时用 Prefix，并覆盖原方法已经失败或提前退出的情形。精确修改实现时先确认版本、声明和 IL，并用独立测试档验证不同补丁顺序和异常处理。Loader 会自动对入口程序集执行 `PatchAll`，避免在 `OnEnable` 再应用同一批补丁。即时 UI、常驻回调、资源对象及自定义订阅都要显式清理。 [ModLoader.cs](<D:/probably stolen code/Assembly-CSharp/ModLoader.cs:1585>) · [官方 Harmony 指南](https://github.com/dragonpan2/probably-stolen-modding/blob/main/ModdingGuide.md#harmony-patches)

| 想扩展的内容 | 建议接入路径 |
| --- | --- |
| 开局、升级、地点、日志、掉落 | 核对本机原生注册方法和生命周期，优先使用对应 API |
| 一位新来客或新的剧情定义 | 原生生成钩子提供队列时点。角色定义、报价、状态和对白需对照原版类型并独立验证 |
| 区域事件与派系变更 | 复用有明确支持的夜间事件。日间市场、地区行为和声望分别核对原版所有者与保存字段 |
| 新全屏行动场景 | 验证资源装载、场景流程和输入所有权。可先用原生地点面板证明逻辑，再决定表现形式 |
| 自定义结局和窗口控制 | Rev14 测试分支文档有对应接口。Rev13 必须以本机声明为准 |

## 26. Mod 数据、审批和发布

一局的状态用 `SetModData`，它写入已加载 run 的字典，由游戏随后保存。全局设置用 `ModConfig`，本机独立文件可经 `ModHelper` 的专属目录 API 存放。数据加 `schemaVersion`，字段迁移应可重复执行，退回旧版时保留原记录。内容 ID 在发布后保持稳定，替换和卸载各测带有该物品、地点、职业或进度的旧档。 [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:938>) · [官方存档说明](https://github.com/dragonpan2/probably-stolen-modding/blob/main/ModdingGuide.md#saving-mod-data)

发布包使用独立 Mod ID。核对声明的程序集、依赖、能力和资源，跑 `mod-scan` 并查看指纹及扫描结果。用目标分支测试本地与 Workshop 安装，确保依赖顺序正确，再测版本升级和卸载。Rev13 的版本提示依据 `Application.version` 和旧匹配逻辑，Rev14 测试分支引入新的版本匹配接口。官方对 12 月安全更新的部分条目有修订，发布时要查看对应分支的最新变更。 [ModUIManager.cs](<D:/probably stolen code/Assembly-CSharp/ModUIManager.cs:873>) · [Workshop 发布指南](https://github.com/dragonpan2/probably-stolen-modding/blob/main/ModdingGuide.md#steam-workshop) · [官方 API 变更](https://github.com/dragonpan2/probably-stolen-modding/blob/main/APIChanges.md)

## 27. Crime Expansion 的端到端接入图

这里的实现路线来自当前项目设计稿，功能命名以本机术语键和策划原词对照。首个纵切可以落在“白天解锁 → 打烊后到一个地点 → 原版物品入库 → 次日成交 → 从存档恢复”。这条路线先验证一个真实闭环，再展开生产商、委托和人员。 [项目策划稿](<../../../design/Design Document - 框架重设临时稿 v2.md>) · [本地化术语与键索引](附录-本地化术语与键.md)

| 需求 | 可复用的节点与验收结果 |
| --- | --- |
| 开局或索耶来访 | `AddStartingScenario` 提供独立职业路径，`OnGenerateCustomer*` 提供来客时机。已有角色和自定义剧情用不同状态键。确认解锁只发生一次，第一天可保存 |
| 生产商与工厂 | 原版产品制造商先从 `GameItem` 的制造商标签与 `corpo_name_*` 定位。Mod 维护生产商 ID → 地点 ID → 内容 ID 的引用 |
| 夜间行动 | `AddAfterhourLocation` 承载面板，条件回调用解锁与次数判断，抵达与离开走原版地图时序。完成后结算并记录地点、日期与结果 |
| 赃物、情报和交易 | 数据记录来源和所有权，使用原版物品工厂、容器和入库规则。分别验证满仓、返回、读档、成交和声望 |
| 雇佣与委托 | Mod 自有人员、工作和回报记录。采用稳定任务 ID 与结算标记，比较留在本局、睡觉、读档和中途禁用后的行为 |
| 声望、派系和后续事件 | 原版派系与项目自有生产商关系分别更新。相关行为在成功交割或跨日结算之后触发，以事件 ID 防止重复入账 |

Mod 自有最小存档可包含 `schemaVersion`、已解锁地、任务记录、未领取结果和已经结算的记录。验证至少覆盖正常完成、背包满而暂存、同一天重复触发、睡觉存档、次日重载以及从未触发过的旧档。仅在游戏内输入与上下文存在时打开面板。地点或 Mod 禁用后应保留可恢复的数据。
