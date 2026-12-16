# 07 框架共享能力地图（做工具前先查这里）

> 目的：工具只写"这个工具特有的事"，其余一律用框架已有能力。**不重造、不绕过、不复制一份到自己工程里。**
> 这张表随迁移推进不断变化：实现状态会从"缺口"变成"已实现"，新能力会加进来。
> 每次工具迁移发现能力变化，按 §6 回填，**同一轮更新，不积压**。

## 1 工具能看见什么（编译边界）

`tools/*.csproj` 只引 `SunEyeVision.Core` / `SunEyeVision.Contracts` / `SunEyeVision.Data`，其余靠传递：

```
Core
 ├─ PlatformSDKCS    参数基类、ROI 管理器、全局变量管理、IMVS 枚举与结构
 ├─ Data             图像数据、ROI 模型、绑定/菜单等数据模型
 ├─ Log              日志（LogHelper）
 ├─ ErrorCode        错误码表
 ├─ Localization     多语言资源
 ├─ Utility / Util   SingleInstance、ActivatorWrap 等
 ├─ Identity / ExternalCall / VersionControl / UIHelper
 └─ Controls / Controls.BaseInterface / Controls.Interface（非 WPF）
```

**工具不可用（不要引）**：`controls/SunEyeVision.Controls.Wpf`、`host/SunEyeVision.Host`、`host/SunEyeVision.HostShell`。
需要这些层的能力时，说明该能力应放在框架层，由框架暴露给工具（属框架缺口，不是工具缺口）。

## 2 能力表

### 2.1 执行与生命周期

| 能力 | 入口 | 状态 |
|---|---|---|
| 执行入口 | `SevModule.ExecuteModule()`（`SevModule.cs:3876`） | 已实现；未实现必须抛异常 |
| 执行调度 | `SevExecutionEngine.ExecuteProcedure/ExecuteScope` | 已实现：连线依赖图 + 就绪并行波次 + 扇入等待 + 组递归作用域 |
| 禁用剪枝 | `SevExecutionEngine.CollectForbiddenSubtree`；`IMVS_EnableModule` | 已实现（禁用节点连同下游整支路跳过） |
| 连续执行 / 停止 | `SevPlatformHost.ContinousRunStart/StopExecute/SetContinuousInterval` | 已实现：固定周期（默认 100ms，起点到起点）、停止排空当前轮、间隔按流程可配 |
| 单次执行中断 | — | 未实现：单次执行在调用线程同步跑完，`StopExecute` 只作用于连续任务 |
| 执行计数 | `ExecuteProcedure`：`set.ExecuteCount + 1` | 已实现：**流程内**递增，不要用跨流程静态计数器 |
| 状态与结果回调 | 开始 `nWorkStatus=1`、结束 `nWorkStatus=0`、模块回调带 `bIsSelfExecute` | 已实现：参数页自执行必须 `bIsSelfExecute=1`，否则 UI 不做渲染交换 |
| 执行前校验 | `ISevSolution.CheckBeforeRun`（宿主 `CheckRun` 调用） | 已实现：空流程 / `IsReady=false` 模块拒绝执行 |
| 创建后钩子 | `OnModuleCreated()`（`SevModule.cs:1806`） | 已实现 |
| 参数写入钩子 | `OnParamChanged(key, value)`（`SevModule.cs:3930`） | 已实现 |
| 执行历史 | `ExecutionHistory`（`SevModule.cs:3885`）、`BuildResultSummary()`（`:3891`） | 已实现 |

### 2.2 端口与数据

| 能力 | 入口 | 状态 |
|---|---|---|
| 端口集合 | `SevModule.Inputs` / `Outputs`（`:356` / `:328`） | 已实现 |
| 取端口值 | `SevIO.GetValue(ExecuteCount, index)`（`SevIO.cs:978`） | 已实现；轮次错位时传 `uint.MaxValue` 取最新值 |
| 读输入图像（统一入口） | `SevModule.ReadInputImageValue(portName, imageLeaf, ...)`（`SevModule.cs`，2026-12-15 新增） | 已实现；兼容 ImageData/chunk + 轮次兜底，对标原厂 `VmModule.GetVmIOImageValue`；**工具读输入图像一律用它，禁止逐工具复制** |
| 结果回灌清累积 | `SevIO.ClearValueList()` + 静态 `SetValueFromServer` 写前调用（`SevIO.cs`，2026-12-15 新增） | 已实现；防二次回灌导致结果「1;1」双值 |
| 发布结果 | `SevModule.PublishOutputValue(io, values)`（`:3968`） | 唯一通道；空端口直接抛错 |
| 显示订阅 | `SevIO.ValueChanged` + `Display.xml` 的 `Mapping` | 已实现 |
| 图像数据 | `ImageData.ImageBuffer/Width/Height`（`ImageData.cs:31/35/37`） | 当前只验证过 `MONO8`；彩色/16 位待定 |
| 几何/结果数据接口 | `ISevLineData`、`ISevCircle`、`ISevEllipse`、`ISevRect`、`ISevPointData`、`ISevContourPoints` 等（`framework/SunEyeVision.Core/Sev.Core/ISev*.cs`） | 已定义，工具按原厂结果类型选用 |
| 图像共享/租约 | — | **未实现**（P1-3，见任务板） |

### 2.3 参数与订阅

| 能力 | 入口 | 状态 |
|---|---|---|
| 字符串参数 | `SevModule.Params` → `ModuleParam` 索引器（`ModuleParam.cs:20`） | 已实现 |
| 参数默认值注入 | `SevModuleDeclaration.GetDefaultParams`（`:32`）/ `GetDeclaredDefaults`（`:81`） | 已实现（Algorithm.xml + AlgorithmTab/Group.xml） |
| 二进制参数 | `CModuleParamBase.SetBinaryData/GetBinaryData`（`:88` / `:61`）；模块侧 `HasBinaryParam`（`:3943`）/ `SetBinaryParamDefault`（`:3952`） | 已实现 |
| ROI 管理 | 写入：`SetDrawRoi*` / `SetInheritRoi` / `SetInheritBlind` / `SetMaskImage`（`RoiManager.cs`）。**读取没有框架 API**：工具侧 `TryGetBinaryParam("RoiType")` 后按 `RoiBox`/`RoiLineCaliper` 结构解析（归一化坐标 × 当前图像宽高）；优先级约定：输入端口（继承）> 参数页绘制 > 整幅图 | 读写不对称：写入已实现，读取由工具侧解析（`ImageBinarizationModule.cs:190`、`ContourMatchModule.cs:293`、`LineFindModule.cs`）；`SetDrawRoi()` 仅在允许 IMAGE 时可用 |
| 参数绑定/订阅 | `SevParamSubManager`（`:12`；`SetModuleParamBinding` `:35`、`GetModuleParamBinding` `:76`、`DelModuleParamBinding` `:165`） | 已实现（参数页"继承/绑定"用） |
| 全局变量绑定 | `GlobalModuleManager`（`GlobalModuleManager.cs:8`；`BindGlobalVarParam` `:32`） | **部分缺口**（底层入口未全实现） |

### 2.4 声明、参数页与结果呈现

| 能力 | 入口 | 状态 |
|---|---|---|
| 端口声明解析 | `SevModuleDeclaration`（`SevModuleDeclaration.cs:18`） | 已实现 |
| 参数页生成 | `framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/` 行类 + `AlgorithmTab.xml` | 已实现；缺元素类型先补行类 |
| 结果显示 | `Display.xml` + `XmlParser/DisplayRoot` | 已实现 |
| 公共分组 | `Modules/Group.xml`（`GroupsRoot.cs:36` 加载） | 已实现 |
| 工具箱条目 | `ToolBoxData`（`ToolBoxData.cs:100/133`）+ `ToolBoxItemData.customInstanceFullName`（`:286`） | 已实现 |

### 2.5 持久化与撤销重做

| 能力 | 入口 | 状态 |
|---|---|---|
| 方案保存/加载 | `SevSolutionFileStore.Save`（`:70`）/ `Load`（`:132`）/ `Validate`（`:163`）；`SchemaVersion = 1`（`:31`） | 已实现（参数、二进制参数、UI 参数随模块入文件） |
| 模型数据入文件 | 模型类工具的模型参数 | **工具侧未做**（轮廓匹配每次重建） |
| 撤销重做 | `UnRedo_*` 数据类 + `*UnRedoOperation`（`framework/SunEyeVision.Core/Sev.Core/`） | 已实现；工具自定义操作要复用现成 Operation，不自建栈 |

### 2.6 日志、错误码、多语言

| 能力 | 入口 | 约束 |
|---|---|---|
| 日志 | `LogHelper`（`SunEyeVision.Log`） | 禁止 `Console.WriteLine`/`Debug.WriteLine`（rule-003）；日志带上下文（模块名、端口、参数） |
| 错误码 | `ErrorCodeInfo`（`framework/SunEyeVision.ErrorCode/SunEyeVision.ErrorCode/ErrorCodeInfo.cs:12`）+ `host/SunEyeVision.Host/ErrorCode/zh-cn.xaml` | 工具抛异常时优先复用既有错误码；新增码要同时补三语 xaml |
| 多语言 | `AppLocalizationService`、`LangResource`（`framework/SunEyeVision.Localization`）+ `host/.../Lang/*.xaml` | 显示名走语言包，不把中文写进代码 |

## 3 状态口径（迁移期必读）

- 本表"已实现"指**代码里有实现且被工具实际调用过**；只编译不调用不算。
- "部分缺口"指调用点存在但底层未实现（会抛异常），使用前先确认是否触发。
- 已知缺口汇总与按用户操作排序：`docs/collaboration/acceptance/同步合并影响面与残留接缝-20261203-121150.md`。

## 4 使用原则

1. **先查后写**：动手前在 §2 找到对应能力；找不到再考虑是不是框架缺口。
2. **缺口先补框架**：确实缺的能力补在框架层（Core/PlatformSDKCS/Controls 非 WPF），工具里只调用。
   不许在工具内写"等价小实现"绕过（会造成两份语义、下次迁移再返工）。
3. **不复制框架代码**：`RoiManager`、声明解析、参数页、结果显示都有现成实现，抄一份进工具即违规。
4. **发现能力变化必须回填本表**：实现状态变了、入口换了、新增了能力，都在同一轮更新。

## 5 查法（不要凭记忆）

```bash
# 某能力是否存在
grep -rn "class <类型>" --include=*.cs framework contracts
# 工具可见程序集
grep -n "ProjectReference" tools/SunEyeVision.Tool.ContourMatch/SunEyeVision.Tool.ContourMatch.csproj
# 执行入口与发布通道
grep -n "ExecuteModule()\|PublishOutputValue" framework/SunEyeVision.Core/Sev.Core/SevModule.cs
```

## 6 回填规则

| 何时 | 填什么 |
|---|---|
| 工具迁移用到一个此前未登记的能力 | 新增一行（能力 / 入口 / 状态 / 来源工具） |
| 发现"以为是缺口、其实已有" | 修正状态，并在分类卡"陷阱"记一条（避免下次又判断错） |
| 框架侧补上了缺口 | 状态改"已实现"，注明提交或日期 |
| 能力被替换/删除 | 直接删行，不留旧入口说明（rule-008） |

回填与 `09-evolution.md` 的收口检查表同步执行；本表是"框架能力"的唯一索引，**不要**在分类卡里重复维护一份。
