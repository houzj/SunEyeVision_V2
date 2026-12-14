# 当前任务与三线分工（2026-12-08）

## 现行批次：底层对齐（2026-12-11 晚，取代下方 12-08/12-10 基线的「当前状态」；历史正文保留作演进证据）

**唯一事实源**：`docs/05-框架架构/2026/12/11/框架全层迁移举证清单矩阵-20261211-154200.html` §10（第一轮底层对齐）+ §11（第二轮差异补证，22:xx）+ §1-§5（红黄台账，已全部就地更新）。早期总表 `全链路分层迁移对照总表-20261211-104900.html` 已加现行指向横幅、正文仅作演进证据。索引与主题台账已重跑同步。

**本轮完成**（四队员并行，文件边界互斥，主对话独立核验 + 全量集成构建 0 错误）：
- R2/R3 算法 → 绿\*：Optimization(0-4) 与原厂 OptimizedFlag(0/1) 是两个参数；contrast Model 态降级合理（HALCON API 无对应能力，已独立复核）。纯注释固化。
- R5/R6 平台服务 → 已对齐：ModuleFrame 两职责挂 Core、镜像同步删除、服务端只建一次。
- R1 参数页模板 → 差集 74→35（迁入 39 原文块）；剩 35 中 24 个依赖工具 WPF 控件类，属工具 UI 迁移线，不硬造。
- 黄项取证纠错：此前别名漏原厂 `Hik*`，30+ XAML 误标无同名件，补齐可转绿\*。报告 `.tmp/yellow_evidence_report.md`。
- 修复 `.NET 安装`弹窗：发布包/release 分线，release 回归纯框架依赖；`Directory.Build.targets` 隔离目标扩展到三进程。

**第二轮补证（22:xx，四队员并行，全量构建 0 错误）**：把 §2/§5/§7 悬空差异逐项定性——
- PlatformSDK 6 项真实差异 → 归零（R7/R8/R9 修复本就在工作树，余补证绿*，未改码）；
- §7.2 句柄/执行/参数订阅三处 → 全绿*（native 四值 04951:47-173；命令 1003/1013/1030 对齐 case 0x3eb/3f5/406；Y7 两 native 函数体 05254/05323 已找到，**旧"待补证"作废**）；
- §7.3 Container/GateWay → 绿*（差集为 .NET10 移除的 AOP / 资源编码差）；PlatformClient/Protocol 是已删源码僵尸残留（隔离区，不在产物），从对照表移除；Contracts 放行；
- Y4 → 16 转绿* + 301 放行 + 361 标黄；§7.4 Min/Max、ISevException 均不影响原厂能力一一对应，保留；实机验收代码具备/产物不具备。

**仍未决**（待用户裁决，不属框架层可独立收口）：
- ~~Y6：组 ID 上界待裁决~~ → **已定案绿\***（22:4x）：深挖语义链确认两份证据各管各的、非冲突——原生 `02017:33/93` `<999` 判"新建普通模块 ID 分配"（上界21998，21999为哨兵）；托管 `CModuleParamBase.cs:115` `<=21999` 判"%名称%变量引用识别"上界；本仓 `GLOBAL_MODULE_PARENT_ID=10999`/`nParentNodeID=10999` 证实 10999 是方案根哨兵非真实模块。保持 21999/10999 正确，队员误改的 26 处已回退。矩阵 §10/§11 已回填。
- R1 剩余 24 项：须工具 UI 线补控件类后回迁模板。
- Y5 算法头文件：少量补证（Y7 两 SDK 函数体已于第二轮证实，不再未决）；§7.4 SDK 清单已补（ISevException 宿主 DLL=SunEyeVision.Controls.BaseInterface.dll）、实机验收表述已固化为"代码具备/产物走 Pack-Release"。
- Y3/Y9 已于第三批清零（维持黄 0）；Y6 已定案绿*（非冲突，保持 21999/10999）。**底层框架层至此无未决红/黄项**。

**底层对齐阶段完成（22:4x，第三批四队员）**：Y6 定案绿*（非冲突）、Y3/Y9 黄项清零、SDK 清单补齐、R1 剩余 24 项迁移卡片就绪（可直接迁9/先迁依赖11/待裁决4，按依赖拓扑排序，产物 `.tmp/r1_controls_migration_cards.md`）。矩阵 §10/§11+§11.1 已回填。**底层框架层红项 R1-R9、黄项 Y1-Y9、§7 悬空差异全部定性，无未决项；工具层本轮始终未动。** 下一步：用户确认后按 R1 卡片顺序"一个一个修复工具 UI"。

**铁律（用户反复强调）**：底层未对齐不碰工具层。当前底层框架红项基本清零，工具层本轮未动。下一步由用户在「修 Y6 / 启工具 UI 线 / 进入工具验证」中拍板。

---


> 统一基线：`c8a1d61ba`（`main`，2026-12-10；本表按此基线盘点，已合入主线）
> 合并记录：`6864cc541 merge(基线): 合入前端运行界面与 CodeBuild 迁移线`（原 `c78d2fb2a`/`feature/parallel-dev` 未推送基线已并入主线）
> 原则：**原厂是唯一基准**；平台能力已收口，工具线只消费平台，不自造接缝。
> 交接：剩余未完成的 25 项（进行中 7 / 待办 18）见 [handoff-主线-剩余未完成25项-20261210-084012.md](handoff/2026/12/handoff-主线-剩余未完成25项-20261210-084012.md)；会话任务列表已清理为仅剩未完成项。

## 核对回填（2026-12-10：账本声称 vs 真实实现）

逐条核对当前批次声称与真实代码/Git，三分结论：

- **属实**：二次开发工程生成链路（`SdkProjectWriter.cs`、`Templates` 8 文件、`Config` 5 文件、`CreateVsSolution`→writer、`CompileCode`→`dotnet build`）；运行界面三工程迁移（Design 676 / WPF 311 / CodeBuild 221 / Tests 22 文件，三处 `ThemeInfo.cs`，sl nx 已登记）；顺带修复文件（`ICSharpCode.SharpDevelop.addin`、`host/SunEyeVision/resources/Server.ico`）、宿主 csproj 的 `TrimReleaseLayout`/`CopyFrontendUiAssets` 目标；权限修复（`SetAutoLaunch` 占位已换 `Schedule.Service` COM 实现，`AccessModuleManager.xaml` 存在）。
- **不符（已更正）**：原顶部基线 `c78d2fb2a`（未推送）与实际 HEAD `c8a1d61ba`、合并提交 `6864cc541` 不一致，已按本节顶部更新。
- **存疑（待裁决）**：下方「顺带修复」列的 `release.sol→release.sev`——`CodeCreateBuilder.cs:145/146` 仍写 `release.sol`，全库 `.sev` 仅见于测试 harness。见该条目旁标注。
- **口径不符（待裁决）**：AGENTS.md 声称产品唯一入口 `v2/SunEyeVision.slnx`，实际 `v2/` 下无任何 slnx，真实入口为根 `SunEyeVision.slnx`。见文末「核对发现登记」。
- **不在仓内（正常）**：`artifacts/stage/Release/SunEyeVision` 暂存产物已清理，属构建产物非源码。
- **未验（人工实机）**：设计器拖放/OLE、保存重开往返与旧 `DESIGNERBUFFER` 兼容、`FrontendFirst` 启动、操作员登录替换主窗、二次开发导出实跑；登录瞬间栈溢出（`0xc00000fd`）根因未定位。

## 二次开发工程生成 + 发布布局落地（2026-12-09 晚，本轮现行）

- **生成链路打通（实测）**：运行界面设计器「导出」→ wpf → `exe+工程` → 生成 `SevProjectDemo.sln`/`.csproj`/模板源文件 → `dotnet build` 0 错误 → 复制到仓库外重建 0 错误 → 启动 `SevProjectDemo.exe`，进程存活、主窗口「运行界面」、无未处理异常。
- **实现**：新增 `controls/SunEyeVision.CodeBuild/SunEyeVision.CodeBuild/SdkProjectWriter.cs`（SDK 风格 sln/csproj + 32 条引用 + 运行环境复制 + README）；模板 `controls/SunEyeVision.FrontendUI.WPF/Templates/*.tmpl`（从 `WPFApplication.xpt` 提取并改名）；配置 `controls/SunEyeVision.FrontendUI.WPF/Config/*`；`CodeCreateManager.CreateVsSolution` 不再走 xpt 工程模型，`CompileCode` 改 `dotnet build`（失败抛输出尾部 30 行）。
- **顺带修复（均有实测）**：`AddIns/ICSharpCode.SharpDevelop.addin` 缺失（导出抛 `DirectoryNotFoundException(AddIns)`）、`Resources/Server.ico` 缺失（导出窗初始化抛 `FileNotFoundException`）、设计内容缺 `xmlns:controls`（XAML `MC3000`）、方案名 `release.sol→release.sev`〔**核对存疑 2026-12-10**：`CodeCreateBuilder.cs:145/146` 仍写 `release.sol`，全库 `.sev` 仅见于 `tests/SunEyeVision.PlatformRoundtripHarness/Program.cs:727`（测试保存路径），生成工程代码未见 `.sev` 落地，本条暂不认作已修，待裁决方案格式约定〕、依赖 `<Private>false→true`（.NET 10 无 probing privatePath）、运行环境复制（Config/Lang/ColorCFG/ColorStyle/LangCFG/Resources/myLibs/Module(sp)/GateWay/GlobalScript/ErrorCode + 根级 `ModulePathGenerate.txt`、`Librarys.Config`、`App.ini`、`AppData.dat`、`ServerConfiguration.ini`）。
- **发布布局**：主 csproj 新增 `TrimReleaseLayout`（构建期把 pdb 移 `artifacts/symbols`、删 13 个 NuGet 语言目录与非 Windows runtimes）+ `build/Verify-Release.ps1`（白名单校验）。实测 1672→1452 文件、根 pdb 0、校验 **0 违规**。
- **Winform 已完成（同日追加）**：迁入 `VMControls.Winform.Release` → `controls/SunEyeVision.Controls.Winform.Release`（45 文件 / 48 类型 / 974 方法 / 349 属性；34 个嵌入 `.resources` 反射提取并按类型全名改前缀、`EmbeddedResource LogicalName` 保留；相机控件 `SevRealTimeAcqControl` 按原厂同样排除；补迁 WPF 侧 `SevFrontendControl` 并给 Wpf.Release 加 Design 引用）；Winform 模板 5 个源文件落 `Templates/Winform`。实测：选 winform + exe+工程 → 生成 → 仓库外 `dotnet build` 0 错误 → 启动 `SevWinDemo.exe`，主窗口「运行界面」。
- **发布快照（T7 完成）**：`build/deploy-manifest.json`（层/白名单/禁入，不写具体文件名）+ `build/Stage-Release.ps1`（清空 → 组装 → `stage-report.json` → 子进程校验）。实测 `artifacts/stage/Release/SunEyeVision` = 1351 文件 / 459.5 MB / 根 dll 170 / 根 pdb 0 / 模块包 84，校验 0 违规；交付与出包只认 stage，`artifacts/Release` 保留为可被运行污染的工作目录。
- **myLibs/3rdLib 物理归档：有据否决**。把 `SunEyeVision.Core.dll` 从 stage 根移入 `myLibs\` 后启动，宿主直接弹「You must install .NET Desktop Runtime to run this application.」（截图 `.testdata/ui-check/staged-lib-missing.png`）——.NET Core+ 的 `deps.json` 只按应用目录解析，不支持原厂 `App.config` 的 `probing privatePath`，框架库不能移入子目录。
- **方案与证据**：`docs/01-方案设计/2026/12/09/二次开发工程生成改造方案-NET10模板驱动-20261209-164144.html` §10；发布结构方案见同目录 `工程结构与发布目录设计-对标原厂Applications布局-20261209-182635.html`。

## 运行界面（自定义UI设计 / 运行界面）迁移落地（2026-12-09，现行）

承接原 `T7a`/`T7b` 挂起卡。本轮按「先取证到本地、再批量改名迁移」完成两端程序集落地：

**取证（只读，未改原厂）**

- 反编译落到 `docs/07-工具逆向/decompiled/FrontendUIDesign/`（457 文件 / 331 cs / 110 XAML，原厂 `FrontendUI.Design.dll` SHA256 `0ED30C10…2098`）与 `FrontendUIWpf/`（184 文件 / 130 cs / 53 XAML，`FrontendUI.WPF.dll` SHA256 `6AFC096A…6629`），索引见同目录 `README.md`。
- 链路证据与差异清单：`docs/collaboration/acceptance/运行界面设计与运行模式-原厂取证与差异清单-20261209-090000.html`（§7 为实施后回填）。
- 关键证据：设计器入口 `FrontendWindowData.cs:706`；运行窗口 `FrontendWindowData.cs:856`（`DesignerBuffer` 解析成 Window）；宿主编排 `FrontendWindow.cs:431/434/439`；设计方案存 `VmSolution.UserData["DESIGNERBUFFER"]`（`DocumentManager.cs:62-124`，写时末尾补零、读时丢 1 字节）；启动条件 `FrontendFirst` 与操作员登录（E 盘宿主树 `App.cs:167-186`、`AccessManagerHelper.cs:113-136`）。

**迁移与构建（实测）**

| 工程 | 规模 | 状态 |
|---|---|---|
| `controls/SunEyeVision.FrontendUI.Design`（原 `FrontendUI.Design.dll`） | 331 cs + 110 XAML | Release **0 错误 0 警告**，已登记 `SunEyeVision.slnx` |
| `controls/SunEyeVision.FrontendUI.WPF`（原 `FrontendUI.WPF.dll`） | 130 cs + 52 XAML | Release **0 错误 0 警告**，已登记 `SunEyeVision.slnx`（原「NuGet WpfDesigner 缺 ScaleConvert」改为引用本方 WpfDesign 三工程） |

- 改名通道：`utilities/migrate/rename-table.json` 新增 `tokenReplacements`（整令牌正则替换），`Import-ManagedPanel.ps1` 支持该通道；两程序集整包重迁，未逐文件手改。
- 宿主接线：`TitleMenueItemData.EditFrontendUI()` 恢复原件行为（`new EditFrontendWindow()` + Owner + `ShowDialog`）；`ToolControl` 反射键与 DLL 名同步改名；宿主工程新增 Design 工程引用。
- 全量：`dotnet build SunEyeVision.slnx -c Release` **0 错误**，输出含两工程 DLL。

**缺口（显式化，不静默）**

1. 「生成二次开发工程」`Coding/CodeCreateBuilder` 依赖未迁的原厂 CodeBuild → 两工程均未迁该目录，调用点改显式 `NotSupportedException`。
2. `CameraPreviewControl` 依赖相机 SDK（`MvCamCtrl`/`MyCamera`）→ 未迁；工具箱 18 项不含它，无其他控件引用。
3. `Frontend.Base.Utility.Resource`、`GrobalVariableHelper` 全局变量重载、`ICSharpCode.WpfDesign.XamlDom.PropertyTransValidateEventArgs/XamlPropertyValidationFunc` 反编译未导出，按 IL 引用签名与同产品同名实现重建（**推断，待复核**）。
4. `IPropertyGrid` 补 `Reload()`、`PropertyGrid.Reload` 转 public、`GetErrorsMessage` 调用按 `.Count > 0` 取「有无错误」（适配更新版 WpfDesign，调用点驱动）。

**未验（需实机）**：设计器打开/拖放/属性面板/保存；保存重开往返与旧方案 `DESIGNERBUFFER` 兼容（旧 XAML 内含 `assembly=FrontendUI.WPF` 与公钥令牌，改名后可能 `XamlReader.Load` 失败）；四条运行入口（`FrontendFirst`、操作员登录替换主窗、SDK 宿主、主窗运行界面）；缩放自适应。

**第二批（2026-12-09 续）**

| 项 | 结果 |
|---|---|
| 运行模式三处入口 | `Startup/App.cs`（`ShowFrontendUI`）、`AppMainWindow/AccessManagerHelper.cs`（操作员登录替换主窗）、`Startup/MainWindowData.cs`（`OpenRunSetCommandExcute`）由占位改为原件行为（`InitRunWindowFromDesignData` → `Show` + `ReplaceMainWindow/RegisterMainWindow` → 旧主窗清 DataContext 并 `Close`；空窗口保持原厂「什么都不做」） |
| 代码生成 | 原厂 `VM.CodeBuild.dll`（199 源文件）整包改名迁入 `controls/SunEyeVision.CodeBuild` 并登入 slnx；Design/WPF 的 `Coding` 目录与调用点恢复，`NotSupportedException` 桩全部移除 |
| 部署资源 | 新增 `CopyFrontendUiAssets` 构建目标：`Config/DefaultDesign.xaml`、`DefaultSubDesign.xaml` → `<exe>/myLibs/Config/`；`Resources/Frontend/**`（33 文件，含 `ToolItemInfo.xml`）→ `<exe>/Resources/Frontend/`；已实测产物存在 |
| 构建 | `dotnet build SunEyeVision.slnx -c Release` 0 错误（Design / WPF / CodeBuild / 宿主均 0 错误） |

**工具箱来源**（决定设计器可用性）：不从 `toolboxcontrol2.xml` 读，而是反射 `ActivatorWrap.TypeTable` 中带 `[ShowInDesignerAsDataSource]`（分类 ∈ 基础/Layout/其他/Chart）的类型（`DesignerDataSourceHelper.cs:88`、`BaseControlReflectionAlgorithom.cs:12-16`）；该特性只在设计器侧控件上，故工具箱只依赖 `SunEyeVision.FrontendUI.Design.dll` 被加载，`toolboxcontrol2.xml` 为遗留配置不随迁。

**本轮无法自动验证**：本机桌面自动化工具 `E:\SunEyeVision_V2\.tools\agent-desktop` 报 `The path cannot be traversed because it contains an untrusted mount point`（复制亦失败），设计器打开/运行模式/保存重开/代码生成实跑四项只能人工验收，步骤见取证文档 §9.2。

**第三批（2026-12-09 收口：IL 复核 + 解析链路探针）**

| 项 | 结果 |
|---|---|
| IL 复核 | 4 个推断重建类型全部取证：`Resource` 枚举须为**嵌套**（IL 123 处 `Resource/CommandType`，含 `Enum.TryParse<Resource/CommandType>` 泛型实参）→ 已改为 `public class Resource` 内嵌三枚举，11 个消费文件加 `using static` 保持裸名；其余 3 个类型（`GrobalVariableHelper` 两个全局变量重载、`PropertyTransValidateEventArgs(string)`、`XamlPropertyValidationFunc.OnPropertyTransValidate(object, …)`）签名与 IL 一致，无需改。原始安装包 `Frontend.Base.dll` / `ICSharpCode.WpfDesign.XamlDom.dll` 均不含这些类型，且 WPF 的 AssemblyRef 记录 `XamlDom 5.1.6.0` 而安装包只有 1.0.0.0 无 bindingRedirect —— 原厂安装自身不自洽，本方重建属必要兼容层 |
| 解析链路探针 | 新增 `tests/SunEyeVision.FrontendUI.Tests`（net10.0-windows + UseWPF + xunit，已登入 slnx `/Tests/`）：UT1 `DefaultDesign.xaml` → `FrontendWindow`；UT2 `DefaultSubDesign.xaml` → `SubRoot : RootControl`；UT3 实测对象树 8 节点含 `DockControl`/`FrontendTabControl`。`dotnet test` 3/3 通过 |
| 构建 | `dotnet build SunEyeVision.slnx -c Release` 0 错误（含新测试工程） |
| 产品耦合风险（登记） | `FrontendWindow` 构造触碰 `FrontendWindowData.Instance.DisplayMode`（`FrontendWindow.cs:190`）→ 无条件 `Init()` → `SevSolution`/`ActivatorWrap` 静态构造，要求 `<exe>/ModulePathGenerate.txt` 与 `<exe>/myLibs/Librarys.Config` 就位；宿主启动会先初始化，运行态无影响，但任何非宿主入口在构造该窗口前必须先初始化核心运行时，否则真实原因被 `XamlParseException` 掩盖。探针已在测试侧隔离，产品代码未改 |

探针结论边界：只证明「设计数据 → 真实 WPF 对象树」，**不证明**渲染布局、鼠标交互、保存往返；窗口未 Show，UT3 走逻辑树。

**第四批（2026-12-09 实机走查：设计器画布 + 运行模式返回）**

| 项 | 结果 |
|---|---|
| 设计器打不开 | 根因是批量改名漏了**程序集名** `Frontend.Resources`（XAML 里仍写 `/Frontend.Resources;component/...`）→ 10 处包 URI 改为 `SunEyeVision.Frontend.Resources` 并补工程引用；修复后设计器正常打开 |
| 设计器画布空白 | 根因 `SunEyeVision.WpfDesign.Designer` 迁移丢失 `[assembly: ThemeInfo]` → 不加载 `themes/generic.xaml` → `DesignSurface.Template == null` → `PART_DesignContent` 未挂 → 设计根 `0x0 / 未 Loaded`。已为 WpfDesign.Designer / FrontendUI.Design / FrontendUI.WPF 补 `Properties/ThemeInfo.cs`，撤销手工合并绕过，改 46 处旧程序集名包 URI；实测画布显示「运行界面」窗口（标题栏 + 图像页签 + 占位提示），截图 `.testdata/frontend-ui/designer-after-themeinfo.png` |
| 运行模式返回 | 实测可返回：运行窗标题栏「主界面」→ 弹 `LoginWindow`（管理员口令 `123456`，来自 `<exe>/SunEyeVision.dll.config` 的 `AccessInfo`）→ 登录后运行窗关闭、主工作台重开（流程1 + 结果区 + 右上「管理员」），进程存活，截图 `.testdata/frontend-ui/after-return-mainwindow.png`。原厂 `FrontendWindowData.cs:486-508` 本就在 `UserType != 0` 时要求先登录、取消则静默 return，故「点返回没反应」属原厂语义而非缺陷 |
| 待查风险 | 自动化中 2 次崩溃（PID 34564 / 35792）：登录成功瞬间进程消失，Windows 日志 `0xc00000fd`（STACK_OVERFLOW / coreclr.dll），日志末尾为 `LocalLanguageResourceDictionary::UpdateSource` 刷屏，未走 `Environment.Exit`；两次均在多次输错口令、反复开关登录窗之后，干净单次登录 2/2 成功。递归点未定位，未改代码 |
| 未验 | 工具箱拖放放置组件（合成鼠标无法启动 WPF 的 OLE `DoDragDrop`，需真实鼠标）；保存/重开往返与旧 `DESIGNERBUFFER` 兼容；`FrontendFirst=true` 启动即运行界面；操作员登录替换主窗；二次开发工程导出实跑 |

**第五批（2026-12-09：「设置 → 权限设置」崩溃）**

| 项 | 结果 |
|---|---|
| 现象与证据 | 打开/应用设置对话框时进程消失，Windows 日志 `0xc00000fd`（STACK_OVERFLOW）。转储显示停在菜单点击链 `ItemClickCommandExecute` → `ExcuteMethodByName`（`TitleMenueItemData.cs:331/345`）→ `AuthSet()`；日志实证 `SoftwareSetDlg::Apply` → `SoftWareData.SetAutoLaunch` 抛 `NotSupportedException`（占位）后弹错框 |
| 根因 1 | `SoftWareData.SetAutoLaunch`（`host/SunEyeVision/AppMainWindow/SoftWareData.cs:1440`）原为 `throw new NotSupportedException("开机自启动（Windows 任务计划 COM 组件）尚未接入…")`；原件 `SoftWareData.cs:1441-1489` 是用 Windows 任务计划 COM 维护开机自启任务。已按原件语义实现（同一 `Schedule.Service` COM 的晚绑定调用，属性逐项对齐：登录触发 + `PT{n}S` 延迟 + 最高权限 + 本程序路径 + `PT0S` 执行时限；任务名沿用 `SunEyeVision.HostAutoStart`） |
| 根因 2 | `controls/SunEyeVision.XmlUi/styles/ParamTemplates.FormatSaveText.xaml` 反向合并主字典 `paramusercontroldatatemplate.xaml`，与主字典形成包含环 → `ResourceDictionary.set_Source` / `XamlReader.LoadBaml` 无限递归同样报 `0xc00000fd`。已删除该回合并并留注释 |
| 实测 | 打开权限设置连续 3 轮正常、无错误框；勾选开机自启点确定 → `schtasks /Query /TN SunEyeVision.HostAutoStart` 见任务（Ready/Interactive only）；取消后任务被删除；随后「运行界面 → 返回」回主工作台，进程存活。修复前 3 次崩溃、修复后 4 次打开 + 1 次完整往返无崩溃 |
| 未决 | 三次崩溃的转储只能回溯到「点击链 + 反射调用」栈顶，无法 100% 归因；修复后未复现。再现时按 `DOTNET_DbgEnableMiniDump=1` + `dotnet-dump` 取证 |

**第六批（2026-12-09：设置导航 + 权限链路占位）**

| 项 | 结果 |
|---|---|
| 导航切换失效 | 根因：导航按控件 Name 匹配，命名中立化把 XAML 的 `rbt_vmset` 改成 `rbt_sevset`，但 `SoftwareSetDlg.SetType_Click` 的 `case` 仍是旧名 → 点「软件设置」等不命中。已对齐并加注释；实测五个页签真实点击均正确切换内容 |
| 权限设置页是否迁完 | 复核结论：XAML 111 行 / cs 546 行与原件（111/551）逐行对应。之前只剩两行是 `InitInfo()` 按角色控制可见性（与原件一致）+ `AccessInfo` 被写成空（`curLoginUser=0/adminEnable=0`）走了「未启用权限」分支；恢复授权后完整显示取消加密/修改密码/技术员/权限分配/操作员 |
| 「权限分配」占位 | 原件是 `AccessModuleManager` 对话框，本方原为 `NotSupportedException`。已迁移 `host/SunEyeVision.HostShell/Main/AccessModuleManager.xaml(.cs)`（分组 + 全选 + 逐项开关 + 写回 `SevModule.ConfigAvailable`），HostShell 补 `Frontend.Base` 引用 |
| 操作员登录切换 | `Main.AccessManager.AccessManagerHelper` 原为占位抛异常，已按原件补回 `InitRunWindowFromDesignData → ReplaceMainWindow → 关旧主窗`；HostShell 补 `FrontendUI.Design` 引用 |
| 风险登记 | 未启用权限状态下点「确定」会经 `AccessApply→SaveInfo→SaveAccessInfo` 把内存结构写回；若进程启动未成功载入授权（`curLoginUser=0`）会清空管理员口令。与原厂代码一致，未改 |
| 未验 | 操作员登录后的主窗替换（需先启用操作员口令）；有模块方案的权限分配勾选写回 |

## 工具任务总表（2026-12-08 重建，现行唯一台账）

本节取代此前全部工具卡清单：会话卡 `#1`–`#162`、「五档实施顺序」表、「第 3 档收尾状态」表、「任务计划重排」表。
编号改用 `T` 前缀（不与旧 `#n` 及会话自动 ID 撞号），旧卡号只在新旧映射表里追溯。

**盘点（2026-12-08 逐包实测，非估算）**

| 项 | 数值 | 口径 |
|---|---|---|
| 原厂分类目录 | 16 个有包分类（`GroupTools`/`UserTools` 为空目录，`.CommonControl` 非工具） | `C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64` 目录枚举 |
| 原厂包目录总数 | 194 | 逐目录计数 |
| 工具箱可交付包 | **161** | 带 `ToolItemInfo.xml`（`ToolBoxData.cs:100` 判据），逐包 `Test-Path` |
| 本方已交付 | **64** | `modules/<分类>/<包>/` 实存，逐包与原件对照（2026-12-08 交付 `ImageBufferModule`、`IMVSImageCombineProcessModu`、`IMVSImgStitchCalibModu`、`SaveImage`、`LightModule` 后） |
| 剩余 | **97** | 161 − 64 |

**五区分布**（编号在盘点时固定，交付后不重编）：A 本线 11（`T01`–`T11`，其中 `T09`/`T01`/`T02`/`T10`/`T11` 已交付）／
B A 线在办 24（`T12`–`T35`）／C 未派工 49（`T36`–`T84`）／D 阻塞池 13（`T85`–`T97`）／E 通信归属待定 5（`T98`–`T102`）。
剩余 97 = 102 − 已交付 `T09`/`T01`/`T02`/`T10`/`T11`。

**与批准计划的差异（总数仍是 102，已实测纠正）**：计划写「C 50 / D 12」，实测 `IMVSScaleTransformModu` 的阻塞点是标定文件格式
（与旧 `#162` 同源，旧表本就列在阻塞登记），故归 D → D 13、C 49。计划里「C = Location 19 + Recognition 12」是按目录数估的；
按「带 `ToolItemInfo.xml`」口径实测：Location 剩 20（2 已派 A、1 阻塞），Recognition 仅 4 包带声明。
C 区实际构成：Calculation 8 + Calibration 10 + Location 17 + Recognition 4 + Global 7（零端口系统包，待定）+ 3 项排除。

**通用验收口径（每卡缺一不算完成，下表「验收」列只写附加项）**
① 工具与宿主 Release 构建 0 错误；② 声明包逐份与原厂 SHA256 一致（回报给前 16 位）；
③ 部署目录 `<模块>Cs.dll` 与 `artifacts/obj/Release/...` 逐字节一致；④ 自测断言写成「输入 → 期望输出/期望异常类型」；
⑤ 证据卡含端口/参数表与 `文件:行号` 或反编译地址；⑥ 中文约定式提交经 `git commit -F`，提交后 `U+FFFD` 为 0。
缺证据的能力写显式 `NotSupportedException` 并登记缺口，不得静默降级。

### A 区：本线可开工（`T01`–`T11`）

`T09 ImageBufferModule`、`T01 IMVSImageCombineProcessModu`、`T02 IMVSImgStitchCalibModu`、`T10 LightModule`、`T11 SaveImage` 已于 2026-12-08 交付（见「已交付记录」与文末
「图像缓存工具迁移」「图像合成工具迁移」「图像拼接标定工具迁移」「输出图像工具迁移」「光源工具迁移」）。
`T03`–`T08` 依赖相机 SDK 适配，按用户 2026-12-08 决定**等相机线**；A 区其余卡片已全部收口。
「控件」列：`有` = 原厂该包带 `<模块>Control.dll`，参数页需迁专属控件类；`无` = 原件只有 dll/Cs/声明，参数页可用现有控件类型。

| 编号 | 原厂包 | 分类 | 旧卡 | 控件 | 门槛依赖 | 验收（附加） |
|---|---|---|---|---|---|---|
| T01 | `IMVSImageCombineProcessModu` | ImageProcessing | #97 | 有 | 已交付 2026-12-08；注册表第 92 行；控件 `ImageCombineProcessData`/`ImageProcessCategory`/`ImageProcessPanel` 已补齐；执行语义取证 `Process` 0x180022550、布局实测 37780/0x49C（`stProcessInfo`@4） | 已交付；待人工验收：处理列表增删/上下移/启用、五类弹层参数页、32 步置灰、`ProcedureImageIndex` 选步 |
| T02 | `IMVSImgStitchCalibModu` | ImageProcessing | #98 | 有（另有 `Librarys.Config`） | 已交付 2026-12-08；注册表第 103 行已登记（只核对未改）；控件 `ImgStitchInteger`/`NumberMultiply`/`ImageSourceList`/`ImgStitchDynamicIO`/`IMVSImgStitchCalibModuDynamicIO`/`EnumerationGEx`/`UpdateImageSourceListOperation`/`Pannel_ImgStitch` + `ImageSourceListView` 已补齐；执行语义取证 `Process` 0x18000e6c0 / `ProcessHard` 0x18000cde0 / `GetHardStitchRoi` 0x18000c680 | 已交付（仅硬拼接）；待人工验收：多来源动态端口增删、ROI 列表随帧数增减、清空图像按钮、硬拼接结果图 |
| T03 | `ImageCollectModu` | Global | #138 | 无 | **等相机线**（采集运行时/SDK 接口对齐后再接） | 采集链单进程冒烟；零端口形态按平台模块交付 |
| T04 | `ImageCollectDalsaModu` | Global | #139 | 无 | **等相机线**（Dalsa SDK 适配器） | 同上 + 设备枚举口径 |
| T05 | `ImageCollectHikModu` | Global | #140 | 有 | **等相机线**（Hik SDK 适配器）；注册表缺行（本线已获授权追加） | 注册表 + 控件迁移 |
| T06 | `ImageCollectIKModu` | Global | #141 | 无 | **等相机线**（IK SDK 适配器）；注册表第 78 行已登记 | 同 T03 |
| T07 | `SCGlobalCameraModule` | Global | #142 | 有 | **等相机线**（SC 相机 SDK）；注册表缺行（本线已获授权追加） | 注册表 + 控件迁移 |
| T08 | `ImageAcquisitionModule` | Collection | #143 | 有 | **等相机线**（采集设备枚举）；注册表第 21 行（形态 `IMAGE`） | 采集设备枚举取证 |
| T09 | `ImageBufferModule` | Collection | #144 | 无 | 已交付 2026-12-08；注册表第 22 行；语义取证 `Process` 0x18000de30（`BufferCount` 0..15 缺省 15、`RefreshFlag` 缺省 1、环状缓冲） | 已交付；待人工验收：参数页 `CacheEnable`/`BufferCount` 动态源绑定、15 路输出实机显示 |
| T10 | `LightModule` | Collection | #145 | 有 | 注册表第 24 行；**已交付 2026-12-08**：执行体不接设备通信（导入表仅 ModuleFrame/HSlog/CRT），改为 `Process` 0x18000a790 的等价实现（参数校验 → 拼 0x2ec 载荷写 `LightDeviceParamSetTrigger` → 写 ModuStatus/Enable/Brightness）；参数页补 `EnumerationLightForLight`；控件 `EnumerationLight` 模板键已存在 | **已交付**：`LightModuleCs.dll`（`light.*` 39 项）；待人工验收：设备下拉列表、光源设置/通信管理按钮、亮度输入端口覆盖、OK/NG 触发门控、`LightDeviceParamSetTrigger` 由光源控制侧消费（该消费方未迁） |
| T11 | `SaveImage` | Collection | #146 | 有 | 注册表第 25 行；原件带 `Normal.otf`/`Regular.otf` 字体资源 | **已交付本地保存链、参数页控件、渲染图叠加、文字叠加、时间命名档、勾选持久化与磁盘空间检查**（条件存图/目录/命名/后缀序号+时间/扩展名/输出回写 + 声明包 8/8 逐字节一致 + 订阅类 7 个 + `[Display]` 取图形自绘 + `TextContent/TextPositionX/Y` ↔ `CharacterSize`/`TextColor` + `SetSaveStatus` 集合体 + `ImageSaveType=NoSave` 磁盘校验）；FTP 启用来即报错、BigFile/调试信息/按天清理未迁，见「输出图像工具迁移」节 |

### B 区：A 线在办（`T12`–`T35`）

派工单：`T12`–`T16` 见 [第 4 档测量定位五包](handoff/2026/12/handoff-工具线A-第4档测量定位五包-20261208-100020.md)；
`T17`–`T35` 见 [逻辑工具整类](handoff/2026/12/handoff-工具线A-逻辑工具整类-20261208-100500.md)。本线不再接逻辑卡，也不再为 A 线补控件。

| 编号 | 原厂包 | 分类 | 旧卡 | 控件 | 门槛依赖 | 验收（附加） |
|---|---|---|---|---|---|---|
| T12 | `IMVSLineAlignModu` | Calculation | #96 | 无 | 无（纯线段对几何，参数页控件已具备） | 端口名 `ObjeectLineInput2` 照原样保留 |
| T13 | `IMVSCaliperEdgeModu` | Location | #94 | 无 | 无 | 复用 `LineEdgeInsp` 卡尺口径 |
| T14 | `IMVSIntensityMeasureModu` | Measurement | #92 | 无 | 直方图 bins 口径、掩膜与 ROI 交集规则须取证 | 掩膜分支缺证据即 `NotSupportedException` |
| T15 | `IMVSEdgeWidthFindModu` | Measurement | #95 | 无 | `IdeaWidth` 是否参与宽窄判定须取证 | 同上 |
| T16 | `IMVSEllipseFindModu` | Location | #93 | 无 | `FitErrorTolerance`/`Ovality` 定义须取证 | 端口名 `EllipseCoutourPointX` 照原样保留 |
| T17 | `StringCompareModule` | Logic | #79 | 有 | 控件 `ButtonSelecter_StringComp` | 控件由 A 线自行迁 |
| T18 | `AndModule` | Logic | #80 | 有 | 控件族 6 个（`AddButton_Logic` 等） | 同上 |
| T19 | `TimeStatisticModule` | Logic | #78 | 有 | `TimeConfig`/`Selecter_TimeStatistic` | 同上 |
| T20 | `TriggerModule` | Logic | #77 | 无 | **跨流程触发**：平台是否具备该能力未取证；缺则只出缺口记录 | 不得改执行层 |
| T21 | `DataSortModule` | Logic | #72 | 有 | **注册表缺行**（A 线只追加此行） | — |
| T22 | `DataClassificationModule` | Logic | #73 | 有 | 控件 2 类 | — |
| T23 | `DataFilterModule` | Logic | #74 | 有（2 个 `*Control.dll`） | 控件 2 类 | — |
| T24 | `DataRecordModule` | Logic | #75 | 有 | **注册表缺行**（A 线只追加此行） | — |
| T25 | `DataSetModule` | Logic | #76 | 有 | `ButtonSelecter_IOVar` | 动态 IO 须有 `文件:行号` |
| T26 | `FormatModule` | Logic | #71（含 #161） | 有 | `Format`/`CurStatus` 控件族，即旧 `#161` | — |
| T27 | `BranchModule_STD` | Logic | #152 | 有 | 节点形态 `IFBRANCH`（六边形） | 不得画成矩形 |
| T28 | `BranchStringCpmL` | Logic | #153 | 有 | 同上 | 同上 |
| T29 | `GraphicsSetModule` | Logic | #154 | 有（另有 `Librarys.Config`） | 节点形态 `IMAGE` | — |
| T30 | `IfBranchModule` | Logic | #155 | 有 | 节点形态 `IFBRANCH` | — |
| T31 | `IfModule` | Logic | #156 | 有 | 4 组条件范围控件族 | — |
| T32 | `PointSetMODU_STD` | Logic | #157 | 有 | 点集控件 3 类 | — |
| T33 | `PyShellModule` | Logic | #158 | 有（另有 `Librarys.Config`） | 节点形态 `SHELL`；脚本执行是否走平台能力须取证 | 缺能力只出缺口记录 |
| T34 | `SaveTextModule` | Logic | #159 | 有 | 写文件落盘口径 | — |
| T35 | `ShellModule` | Logic | #160 | 有（另有 `Librarys.Config`） | 同 T33 | 同 T33 |

### C 区：未派工（`T36`–`T84`）

39 张待派（`T36`–`T77`）；`T54`–`T60` 是零端口系统包（待定归属）；`T82`–`T84` 为排除项（保留编号备查，不实施）。

| 编号 | 原厂包 | 分类 | 旧卡 | 控件 | 门槛依赖 | 验收（附加） |
|---|---|---|---|---|---|---|
| T36 | `CalculatorModule` | Calculation | #81 | 有 | 控件 `ButtonSelecter_CalculatorPro`；表达式语法须取证 | 参数页控件 + 表达式求值证据 |
| T37 | `CoordinateTransform` | Calculation | #83 | 无 | 坐标/变换口径须取证 | — |
| T38 | `IMVSSinglePointAlignModu` | Calculation | #82 | 无 | 单点对齐公式与坐标系口径须取证 | — |
| T39 | `IMVSCalibTransformModu` | Calculation | — | 无 | 与标定矩阵相连，标定文件格式未取（与 D 区同源） | 缺证据即阻塞，不硬做 |
| T40 | `IMVSMultiPointAlignModu` | Calculation | — | 无 | 多点对齐/拟合口径须取证 | — |
| T41 | `SinglePointGrabModu` | Calculation | — | 无 | 单点抓取语义须取证 | — |
| T42 | `SinglePointMapAlignModu` | Calculation | — | 无 | 映射对齐口径须取证 | — |
| T43 | `SinglePointRectifyModu` | Calculation | — | 无 | 单点校正口径须取证 | — |
| T44 | `CoordinateModule` | Calibration | — | 无 | **注册表缺行**；坐标系转换口径须取证 | 注册表 + 证据 |
| T45 | `IMVSCalibBoardCalibModu` | Calibration | — | 无 | 标定板格式/角点提取口径须取证 | — |
| T46 | `IMVSCameraMapModu` | Calibration | — | 无 | 相机映射模型须取证 | — |
| T47 | `IMVSImageCalibModu` | Calibration | — | 无 | `.iccal` 格式与畸变模型未取（与 `T87`/`T88` 同源） | 同上 |
| T48 | `IMVSMapCalibModu` | Calibration | — | 无 | 映射标定模型须取证 | — |
| T49 | `IMVSNImageCalibModu` | Calibration | — | 有 | 同上 + 控件迁移 | 同上 |
| T50 | `IMVSNPointCalibModu` | Calibration | — | 有 | 同上 + 控件迁移 | 同上 |
| T51 | `ReadCalibFileModu` | Calibration | — | 有 | `.iccal`/标定文件二进制格式须取证 | 控件 + 格式证据 |
| T52 | `RotateCalibModu` | Calibration | — | 无 | 旋转标定模型须取证 | — |
| T53 | `TranslationCalibModu` | Calibration | — | 有 | 平移标定模型须取证 | — |
| T54 | `CommDeviceModule` | Global | — | 无 | 零端口系统模块（实测 `CommDeviceModule.xml` 输入/输出均 0）；旧口径归设备网关卡 | 归属先定，不按五件套做 |
| T55 | `DataQueueModule` | Global | — | 有 | 零端口系统模块（同上）；旧口径归设备网关卡 | 同上 |
| T56 | `DynamicParamCameraModule` | Global | — | 无 | 零端口 + **注册表缺行** | 同上 |
| T57 | `GlobalTriggerModule` | Global | — | 无 | 零端口系统模块（旧口径：不可见、非工具箱可执行单元，2026-12-08 未复核可见性） | 归属先定 |
| T58 | `LightControl` | Global | — | 有 | 零端口系统模块（同 T57） | 归属先定 |
| T59 | `LocalVariableModule` | Global | — | 无 | 零端口系统模块 | 归属先定 |
| T60 | `SolutionModule` | Global | — | 有 | 零端口 + **注册表缺行**；系统级方案管理 | 归属先定 |
| T61 | `IMVSAngleBisectorFindModu` | Location | — | 无 | 角平分线拟合口径须取证 | — |
| T62 | `IMVSBlobFindLabelsModu` | Location | — | 有 | 标签/Blob 排序口径须取证 | 控件 + 证据 |
| T63 | `IMVSBlobFindModu` | Location | — | 无 | Blob 分割与筛选口径须取证 | — |
| T64 | `IMVSCaliperCornerModu` | Location | — | 无 | 角点卡尺排布口径须取证 | — |
| T65 | `IMVSCaliperModu` | Location | — | 无 | 通用卡尺口径须取证 | — |
| T66 | `IMVSFastFeatureMatchModu` | Location | — | 有 | 特征匹配模型/训练链须取证 | 控件 + 证据 |
| T67 | `IMVSGluePathConductModu` | Location | — | 有 | 胶路引导几何口径须取证 | 控件 + 证据 |
| T68 | `IMVSGrayMatchModuVA` | Location | — | 有 | 灰度匹配模型与 `IMVSGrayMatchModu`（无声明包）关系须先定 | 控件 + 证据 |
| T69 | `IMVSHPFeatureMatchModu` | Location | — | 有 | HP 特征模型格式须取证 | 控件 + 证据 |
| T70 | `IMVSMarkFindModu` | Location | — | 有 | 标记模型格式须取证 | 控件 + 证据 |
| T71 | `IMVSMatrixCircleFindModu` | Location | — | 无 | 阵列圆查找口径须取证 | — |
| T72 | `IMVSMultiLineFindModu` | Location | — | 无 | 多线查找/分组口径须取证 | — |
| T73 | `IMVSPairLineModu` | Location | — | 无 | 线对几何口径须取证 | — |
| T74 | `IMVSPeakFindModu` | Location | — | 无 | 峰值定位口径须取证 | — |
| T75 | `IMVSQuadrangleFindModu` | Location | — | 无 | 四边形拟合/角点顺序须取证 | — |
| T76 | `IMVSRectFindModu` | Location | — | 无 | 矩形查找口径须取证 | — |
| T77 | `IMVSTargetTrackModu` | Location | — | 有 | 跟踪状态机与跨帧语义须取证 | 控件 + 证据 |
| T78 | `IMVS2dBcrModu` | Recognition | — | 无 | 条码解码库依赖与结果口径须取证 | — |
| T79 | `IMVSBcrModu` | Recognition | — | 无 | 同上 | — |
| T80 | `IMVSMachineLearningClassifierModu` | Recognition | — | 有 | 分类器模型格式/训练链未取 | 控件 + 模型证据 |
| T81 | `IMVSOcrModu` | Recognition | — | 有（另有 `Librarys.Config`） | OCR 模型格式与推理依赖未取 | 控件 + 模型证据 |
| T82 | `IMVSCnnFlawModu` | DeepLearning | — | 有 | **排除**：原件目录只有 `ToolItemInfo.xml` + dll，无主声明/Algorithm/Tab，无法按五件套交付 | 不实施 |
| T83 | `IMVSCnnFlawModuC` | DeepLearning | — | 有 | 同上 | 不实施 |
| T84 | `IMVSPixelCountModu` | Measurement | — | 无 | **排除**：与已交付 `IMVSPixelCountModuVA` 同 GUID，视为别名 | 不实施 |

### D 区：阻塞池（`T85`–`T97`）

进出条件：补齐「已查范围」列指向的证据后转入口实施区，并在本表改状态；未补证不得开工。

| 编号 | 原厂包 | 分类 | 旧卡 | 已查范围 | 缺口 / 解除条件 |
|---|---|---|---|---|---|
| T85 | `IMVSColorSegmentModu` | ColorProcessing | #58 | 帮助/声明包/控件序列化已取证；**2026-12-08 补证**：伪彩色板生成（`0x18004fa70.c:27-43` 256 项、0 号黑、1..255 取 `rand()` 低字节、`srand(time)`）、逐像素查表渲染（`0x180053920.c:73-88`）、灰度不进参数（`0x180051420.c:207-229`）、孔洞/杂斑定义（帮助 `:87`、`:92`）与阈值参数索引（`0x8030b`/`0x8030c`）已证实 | 剩余缺口：①类别灰度公式 `16n-1` 为推断（无公式级代码）；②类别重叠 / ROI 掩膜交集归属**无证据**；③孔洞先于杂斑的处理顺序为推断。解除条件：两件实机小实验（见下方「D 区补证」末节） |
| T86 | `IMVSColorRecognitionModu` | ColorProcessing | #91 | 声明包已读；**2026-12-08 补证**：模型是 `.bin`（帮助 `GUID-A198B132…:190`；`ColorDstgshDialog.xaml.cs:754,1420`）、训练 blob 布局（`:1140-1268`）、`Librarys.Config` 仅加解密（`ModelLibCrypto.cs:9-11`）、`KnnK`/`KnnDistanceType`/`FeatureType`/`SensitivityMode`/`Intensity` 五枚举取值与默认值（`MVD_Algorithm.dll` 内嵌 XML + 模块 XML/Tab 互证）已证实 | 剩余缺口：①kNN 精确公式（归一化/投票/平票/Earthmover/Score→Confidence）**无证据**，算法体未反编译；②模型头精确字节布局无证据。解除条件：反编译 `MVD_Algorithm.dll` 的 `ColorRecogModelCreate_Process` 或实机对比 |
| T87 | `IMVSScaleTransformModu` | Calculation | #86 | 声明包与参数页已读 | 标定文件格式与矩阵分解公式未取证（与旧 `#162` 同源） |
| T88 | `IMVSImageCorrectCalibModu` | ImageProcessing | #90 | 声明包已读：入 `InputImage`+`RefreshSignal`，出 `OutImageComb`；参数 `CalibPath`(`.iccal`)/`CorrectModel`(Linear/Radial/PersRadial) | `.iccal` 格式与三种畸变模型公式未取证（同 `T87`） |
| T89 | `IMVSImageCorrectManualModu` | ImageProcessing | 原 #25 族级卡已删 | 帮助 `GUID-C98C44BE` 与导出壳 `MVDImageCorrectManualCpp.dll` 已查，壳只调 `MVD_Algorithm_Process` | 曲张量/缩放量畸变公式在共享 `MVDAlgorithm.dll`，未取证 |
| T90 | `IMVSImageFixtureModu` | ImageProcessing | 原 #25 族级卡已删 | `SelectWay` + 12 个 `ButtonSelecter` 声明已读 | 按钮绑定值如何进入模块执行的平台口径未确认 |
| T91 | `IMVSLineFindGroupModu` | Location | #89 | 声明包、导出/导入表、`Process` 0x18000d710 子模块链表、`ProcessAlg` 0x18000bb50 拟合调用已取证（`artifacts/decomp/linefindgroup/native/NOTES.md`） | 组容器：①子模块清单创建/序列化/恢复路径无行号证据（Group 暂停范围）；②`MVDLineFit` 权重重拟合与 `LineFitAlgorithm` 等价性未核；③`MVDPositionFix` 语义未取；④`LimitJudge`/`FuseOutput` 输出顺序未取 |
| T92 | `IMVSInspectModu` | DefectDetection | #7、#101 | 参数页数据类已迁；训练窗与帮助已查 | 缺陷分割/OCR 训练模型格式与推理依赖无证据 |
| T93 | `IMVSMarkInspModuVA` | DefectDetection | #7、#103 | 同上（无 `ToolItemInfo.xml` 的 `IMVSMarkInspModu` 由本卡承接其阻塞内容） | 标记训练模型格式与推理依赖无证据 |
| T94 | `IMVSEdgeFlawInspModu` | DefectDetection | #9、#99 | 帮助 `GUID-57AF3E61` 与自有 `*Control.dll` 已查 | 边缘模型存储格式、训练窗数据流、二次卡尺参数未取证 |
| T95 | `IMVSEdgePairFlawInspModu` | DefectDetection | #9、#100 | 同上 | 同 T94 |
| T96 | `IMVSEdgeInspGroupModu` | DefectDetection | #10、#104 | 组容器包已识别；`AddList_EdgeInspGroup`+`SubModuleInfo` 依赖已记 | AGENTS.md 规定 Group 新增迁移暂停，命令码字节级证据未取；需用户批准 + 补证 |
| T97 | `IMVSEdgePairInspGroupModu` | DefectDetection | #10、#105 | 同上 | 同 T96 |

#### D 区补证：T85 / T86 证据分级（2026-12-08）

原厂路径前缀省略 `C:\Program Files\VisionMaster4.4.0\`；反编译产物在 `artifacts/decomp/native/` 与 `legacy/docs/07-工具逆向/decompiled/`。

T85 `IMVSColorSegmentModu`：

| 结论 | 证据 | 等级 |
|---|---|---|
| 单色与多色分割是同一算法引擎（后续结论可套用多色口径） | `colorsegment_modu/functions/0x180052470.c:49-50`（`Init` 调 `CreateMultiColorSegmentToolInstance`）；模块字符串 @0x7b324 指向 `MVDMultiColorSegmentCpp.dll` | 已证实 |
| 输出渲染图为 RGB24 | `0x180053290.c:147-157`（以 201 建图）；`IMVSColorRecognitionModuControl/.../LabelMask.cs:285` 以 201 表 Rgb24 互证 | 已证实 |
| 伪彩色板 256 项：0 号固定 (0,0,0)，1..255 每通道取 `rand()` 低字节，`srand(time(NULL))` 播种 | `0x18004fa70.c:27-43` | 已证实 |
| 渲染时以分割图灰度作索引查表，写 3 字节到输出 | `0x180053920.c:73-88` | 已证实 |
| 色板每实例只生成一次（表空才重建） | `0x18004fa70.c:27-28` 的 empty 判定 helper `FUN_1800564e0` 未反编译 | 推断 |
| 颜色范围 14 字段不含灰度；`stLabel.nValue`（+0x40）恒 0 | `0x180053db0.c:424-519`（486 写名、0x40 无赋值）；`MVD_AlgoParamDefine.h:584-591` | 已证实 |
| 灰度不是可保存参数，`GetParam("InputColorRange")` 原样回读 | `0x180051420.c:207-229` | 已证实 |
| value 全 0 时按名称分组、同名范围取并集 | `MVD_AlgoParamDefine.h:578`；`MultiColorSegmentCpp.h:93,123` | 已证实 |
| 类别灰度由算法返回、模块只转抄 | `0x180053290.c:125-140`（结果 vtable +0x20 → `GrayValue`） | 已证实 |
| 灰度公式 `16n-1`（n 为类名首次出现序号 1..16） | 帮助 `GUID-B32A03FC-…html:78`（示例 15/31）、`:154-155`（上限 1..16）+ 上述“不写灰度”事实 | 推断（无公式级代码） |
| 不同类别颜色范围交集处的像素归属 | 帮助 `:66` 仅称“自动处理”；`0x180053db0.c:424-519` 无 order/priority 字段；算法参数仅 GroupIndex/HoleArea/ClutterArea | 无证据 |
| ROI/掩膜与颜色范围交集处的归属 | ROI 仅作处理区域灌入算法（`0x180052f50.c:44-71`），归属无可配参数 | 无证据 |
| 孔洞定义：被非 0 灰度完全包围的 0 值 8 连通域，面积 < 阈值则填充并入周边 | 帮助 `GUID-B32A03FC-…html:87` | 已证实 |
| 杂斑定义：同灰度小面积非 0 8 连通域，面积 < 阈值则删除或并入 | 帮助 `:92` | 已证实 |
| 参数索引 HoleArea=0x8030b、ClutterArea=0x8030c，默认 100，范围 0..0x989680 | `MVD_Algorithm.dll` 内嵌 XML @0x315612e、@0x3156313 | 已证实 |
| 执行顺序：先孔洞、后杂斑；杂斑逐类别、孔洞跨类别 | 仅参数索引先后与定义语义 | 推断（算法体未反编译） |

T86 `IMVSColorRecognitionModu`：

| 结论 | 证据 | 等级 |
|---|---|---|
| 模型是 `.bin`，不是 `.emxml` | 帮助 `GUID-A198B132-…html:190`；`ColorDstgshDialog.xaml.cs:754,1420`；`ColorDstgshPanel.xaml.cs:219,274` 过滤 `*.bin` | 已证实 |
| `.emxml` 属边缘/特征匹配模板，与颜色识别无关 | `IMVSEdgeFlawInspModuControl/EdgepatMatchConfigPanel.xaml.cs:223`（全树唯一命中） | 已证实 |
| `Librarys.Config`→`ModelCommonHelper.dll` 只用于加密狗加解密，无狗明文读写 | `ColorDstgshDialog.xaml.cs:770,1443`；`controls/SunEyeVision.XmlUi/ModuleControls/ModelLibCrypto.cs:9-11,71-121` | 已证实 |
| 模型头含标记 `ColorRecog`，另有版本 `%d.%d.%d` 与日期 `%02d%02d%02d`，加载校验 | `IMVSColorRecognitionModu.dll` @0x318d8、@0x3190d、@0x3271d；`MVDColorRecognitionCpp.dll` @0x11670、@0x11b48 | 已证实 |
| 模型头精确字节布局与版本字段宽度 | `ModelDataHeadInit`/`LoadModuleData`/`SaveModuleData` 未反编译 | 无证据 |
| 训练 blob：类别数 → 每类 `char[256]` 名 + 样本数 → 每样本 8 个图/ROI 整型 + 可选掩膜头 + RGB24 + Gray8 | `ColorDstgshDialog.xaml.cs:1140-1268`；下发 `:1099`、生成模型 `:1117` | 已证实 |
| 单样本预览 blob：8 整型 + RGB + 掩膜；回读为 H/S/I 三段直方图 | `LabelMask.cs:250-305`；`ColorData.cs:94-134` | 已证实 |
| 训练上限：每类 ≤100 样本、总类数 ≤100、类名 ≤256 | `ColorRecognitionCpp.h:32-38` | 已证实 |
| `KnnK` = kNN 的 k，1..100；算法默认 1、模块 XML 默认 1、Tab 写 3 | `MVD_Algorithm.dll` @0x3154a71；`…Algorithm.xml:5-7`；`…AlgorithmTab.xml:53` | 已证实 |
| `KnnDistanceType`：1 欧式 / 2 曼哈顿 / 3 相交 / 4 偏移；算法默认 2、模块默认 4 | @0x3154c18；`…Algorithm.xml:9-11`；`…AlgorithmTab.xml:64` | 已证实 |
| `FeatureType`：1 Histogram / 2 Spectrum，默认 1 | @0x31551f2；`…Algorithm.xml:19-21`；`ColorDstgshDialog.xaml.cs:144-145` | 已证实 |
| `SensitivityMode`：1 低 / 2 中 / 3 高，改变特征维数（直方图 64/128/256×2+8，色谱 6/12/24×2+3） | @0x31555e5；`…Algorithm.xml:14-16`；`ColorDstgshDialog.xaml.cs:129-131,1529` | 已证实 |
| `Intensity`：0 关 / 1 开，默认 0，仅直方图特征可选 | 内嵌 XML IntensityMode @0x80706；`…Algorithm.xml:24-26`；帮助 `:166-172` | 已证实 |
| `TopTypeName` 是输出串（最佳匹配类名），`ColorType=true` 时可见 | `…AlgorithmTab.xml:118-152`；模块输出串 @0x3211d | 已证实 |
| kNN 精确公式（归一化、K 近邻投票/平票、Earthmover、Score→Confidence） | `MVD_Algorithm.dll` 字符串无 Bhattacharyya/ChiSquare/归一化文本；模块与壳只转发 `MVD_Algorithm_Process`；算法体未反编译 | 无证据 |

**待实机小实验（归入 `T11-V` 统一测试）**

1. 类别灰度公式：原厂实机同一方案同一输入图，建 A/B/C/D 四个不同类名颜色范围各覆盖独立色块，执行后读「类别信息」灰度；再建 A1/A2 同名 + B 一组复现帮助里的深绿/浅绿合并场景。判据：15/31/47/63 → 证实 `16n-1`；同名合并后类别数为 2 且灰度为 15/31 → 证实“同名并集占一类”；其它序列则按实测改公式并回填。
2. 交集归属 + 孔洞/杂斑顺序：造同时命中 A、B（不同类名）的像素区，按 A→B 与 B→A 各执行一次读重叠区灰度；同一图把 HoleArea/ClutterArea 分别设 0 与大值做 4 组交叉观察孔洞与杂斑边缘。判据：交换顺序灰度翻转 → 顺序优先；不翻转 → 固定规则。交叉组中孔洞区域随 ClutterArea 变化即“孔洞在杂斑之后”，不变即“孔洞在先”。
3. 公式级证据（优先于实测归纳）：反编译 `MVD_Algorithm.dll` 中 `ColorRecogModelCreate_Process`（文件偏移 0x1eae729/0x1eae8d0 附近字符串）的 xref，及模块 `CIMVSColorRecognitionModu::ColorModelCreate/ProcessAlg/LimitJudge`。

### E 区：通信归属待定（`T98`–`T102`）

注册表标 `COMMUNCATION`，网关侧已另做托管实现（见本文件「通信网关整块托管化」节）。**先判定是工具卡还是网关卡**，再决定是否实施；
五包原件均带 `*Control.dll`，若按工具做则同时是控件缺口。

| 编号 | 原厂包 | 分类 | 旧卡 | 控件 | 门槛依赖 | 验收（附加） |
|---|---|---|---|---|---|---|
| T98 | `CameraIOModule` | Communication | #147 | 有 | 归属待定（工具 / 网关） | 归属定案前不动 |
| T99 | `DataAnalysisModule` | Communication | #148 | 有 | 同上 | 同上 |
| T100 | `DataAssembleModule` | Communication | #149 | 有 | 同上 | 同上 |
| T101 | `ReadDatasModule` | Communication | #150 | 有 | 同上 | 同上 |
| T102 | `SendDatasModule` | Communication | #151 | 有 | 同上 | 同上 |

### 已交付记录（64 包，不计入 97）

只做构建 + 算法自测，**均未启动产品**（实机验收见下块）。提交号取自 `git log`，未逐包核对的不列。

| 分类 | 包（提交） |
|---|---|
| Calculation 1 | `IMVSRotateCalculateModu`（`05f50a3a5`） |
| Collection 4 | `ImageSourceModule`（工程名 `ImageSource`）、`ImageBufferModule`（`ImageBufferModuleCs.dll`，2026-12-08，`imagebuffer.*` 15 项）、`SaveImage`（`SaveImageCs.dll`，2026-12-08，`saveimage.*` 64 项；FTP/BigFile 未迁，真机验证待合并后统一做）、`LightModule`（`LightModuleCs.dll`，2026-12-08，`light.*` 39 项；设备下发消费方未迁，真机验证待合并后统一做） |
| ColorProcessing 4 | `IMVSColorExtractModu`（`d2803d3ec`）、`IMVSColorImageGenerationModu`、`IMVSColorMeasureModu`（`5a5034dcb`）、`IMVSColorTransformModu`（`2c9772bd3`） |
| DefectDetection 7 | `IMVSCircleEdgeInspModu`、`IMVSCircleEdgePairInspModu`、`IMVSLineEdgeInspModu`、`IMVSLineEdgePairInspModu`（`2d821c310`）、`IMVSEdgePosTrendAnalyModu`（`e884ef5a7`）、`IMVSEdgePairPosTrendAnalyModu`（`087cb14b2`）、`IMVSSurfaceDefectFilterModu` |
| Global 4 | `CommManagerModule`、`GlobalCameraModule`、`GlobalVariableModule`、`ProcedureModule` |
| ImageGeneration 4 | `GeometryCreate`（`0791ee525`）、`IMVSCircleFitModu`、`IMVSEllipseFitModu`、`IMVSLineFitModu`（`5bdae4f99`） |
| ImageProcessing 18 | `IMVSAffineTransformModu`、`IMVSGeometricTransformModu`、`IMVSInverseAffineTransformModu`、`IMVSPolarUnwarpModu`（`432a88034`/`e4fdd6112`）；`IMVSFrameMeanModu`、`IMVSImageMathModu`（`cccec6fe8`）；`IMVSImageFilterModu`、`IMVSImageEnhanceModu`（`5a4a56c77`）；`IMVSImageMorphModu`、`IMVSImageSharpnessModu`（`4d919b635`）；`IMVSShadeCorrectModu`（`b579557f5`）；`IMVSImageNormlizeModu`、`IMVSRegionCopyModu`（`e4fdd6112`）；`IMVSImageResizeModu`、`IMVSMultiImageFusionModu`、`IMVSBinaryModu`；`IMVSImageCombineProcessModu`（2026-12-08，`imagecombine.*` 36 项）；`IMVSImgStitchCalibModu`（2026-12-08，`imagestitch.*` 20 项，仅硬拼接） |
| Location 7 | `IMVSCircleFindModu`（`a8538a305`）、`IMVSLineFindModu`（`08a53bb33`）、`IMVSMedianLineFindModu`（`c86d19bd9`）、`IMVSContourMatchModu`、`IMVSFixtureModu`（`b7a9ae7e0`）、`IMVSParallelCalculateModu`（`85707c926`）、`IMVSVerticalLineFindModu`（`02d3c4d3e`） |
| Logic 1 | `IMVSGroup`（`a1aa880f4`，Group 暂停，仅声明包） |
| Measurement 8 | `IMVSP2PMeasureModu`（`3058a3c66`）、`IMVSP2LMeasureModu`（`dbf3cc7a9`）、`IMVSP2CMeasureModu`（`411dbc274`）、`IMVSL2LMeasureModu`（`373d1e5d9`）、`IMVSL2CMeasureModu`（`d24949cbf`）、`IMVSC2CMeasureModu`（`a08964a36`）、`IMVSHistToolModu`（`55f3aaa6a`）、`IMVSPixelCountModuVA`（`f87e67863`） |
| SplitCombination 6 | `IMVS2dArrayCorrectModu`、`IMVSBoxMergeModu`（`abe75ed5c`）、`IMVSBoxFilterModule`、`IMVSMultiLabelFilterModu`（`ec4514171`）、`IMVSBoxOverlapCalculationModu`（`b579557f5`）、`IMVSDivideImageModu` |

### 实机验收池（构建 + 自测通过，未启动产品）

| 对象 | 待人工验收内容 |
|---|---|
| 全部 62 个已交付包 | 参数页显隐、结果线/点/文本绘制、执行状态条、保存重开、工具箱图标与中文名显示 |
| `IMVSImageCombineProcessModu` | 处理列表增删/上下移/启用；五个类别弹出参数页的显隐；选中行写 `ProcedureImageIndex` 后结果图取步；32 步上限时「添加」置灰；保存重开参数恢复；五个子算法参数在弹层内的实际可编辑性 |
| `IMVSImgStitchCalibModu` | 「输入模式」切单来源/多来源时 `ImageSource` 与图像来源列表的显隐；「拼接类型」切硬拼接后 `HardImageNum`/`StitchDirection`/ROI 列表出现、模型拼接面板给出未实现提示；改拼接数目时 `InputImage1..N` 动态端口与 ROI 列表项同步增减；底部「清空图像」清空缓冲；X/Y 两方向拼接结果图尺寸与像素 |
| `ModuStatus`/`ModuRunTime` | 执行引擎在模块返回后按「无异常即 OK」重写端口（平台级缺口，影响全部已交付包） |
| `IMVSFixtureModu` | `Select`(按点/按坐标) 切换时 `StandPoint` 与 `StandPointX/Y` 显隐；`FixtureInit` 两级提示；重开方案时参数恢复是否弹提示 |
| Measurement 族（6 个测量包） | `MeasureCalibMatrix` 恒空（物理坐标系未迁）；斜线/水平两种构型的角度与距离绘制 |
| 趋势分析 2 包 | 参数页实机渲染；剖面方向/振幅口径的实机表现 |
| 全部包 | 工具工程**未登记** `SunEyeVision.slnx`（共享文件，本阶段不碰），按各自 csproj 构建 |

### 排除登记（33 个原厂目录，不建卡）

统一理由：原厂目录**无 `ToolItemInfo.xml`**，工具箱不可见，不能按五件套交付；证据即逐包 `Test-Path` 实测。

| 分类 | 包 |
|---|---|
| DeepLearning 13 | `IMVSCnnClassifyModu`、`IMVSCnnClassifyModuC`、`IMVSCnnDetectModu`、`IMVSCnnDetectModuC`、`IMVSCnnFastFlawModu`、`IMVSCnnInspectModu`、`IMVSCnnInspectModuC`、`IMVSCnnInstanceSegmentModu`、`IMVSCnnInstanceSegmentModuC`、`IMVSCnnRetrievalModu`、`IMVSCnnRetrievalModuC`、`IMVSCnnUnSupervisedClassifyModu`、`IMVSCnnUnSupervisedModu` |
| Recognition 8 | `IMVSCnnCharDetectModu`、`IMVSCnnCharDetectModuC`、`IMVSCnnCodeRecgModu`、`IMVSCnnCodeRecgModuC`、`IMVSCnnSingleCharDetectModu`、`IMVSCnnSingleCharDetectModuC`、`IMVSOcrDlModu`、`IMVSOcrDlModuC` |
| RegisterLearning 8 | `IMVSCnnHPRegisterDetectModu`、`IMVSCnnHPRegisterDetectModuC`、`IMVSCnnRegisterClassifyModu`、`IMVSCnnRegisterClassifyModuC`、`IMVSCnnRegisterDetectModu`、`IMVSCnnRegisterDetectModuC`、`IMVSCnnRegisterSegmentModu`、`IMVSCnnRegisterSegmentModuC` |
| Location 2 | `IMVSGrayMatchModu`（VA 版见 `T68`）、`IMVSStringLocationModu`（原厂目录为空） |
| Global 1 | `ProcedureComm` |
| DefectDetection 1 | `IMVSMarkInspModu`（阻塞内容由 `T93` 承接） |

目录总数对照：194 = 62 已交付 + 99 待办 + 33 排除。

### 新旧卡号映射

| 旧卡 | 新卡 / 处置 |
|---|---|
| `#66`–`#70` | 已交付：`IMVSP2CMeasureModu`/`IMVSP2LMeasureModu`/`IMVSL2LMeasureModu`/`IMVSC2CMeasureModu`/`IMVSL2CMeasureModu` |
| `#71`–`#80` | `T26`(#71)、`T21`(#72)、`T22`(#73)、`T23`(#74)、`T24`(#75)、`T25`(#76)、`T20`(#77)、`T19`(#78)、`T17`(#79)、`T18`(#80) |
| `#81`–`#83` | `T36`(#81)、`T38`(#82)、`T37`(#83) |
| `#84`–`#88` | 已交付：`IMVSFixtureModu`、`IMVSRotateCalculateModu`、`IMVSScaleTransformModu`→`T87`、`IMVSParallelCalculateModu`、`IMVSVerticalLineFindModu` |
| `#89`–`#91` | `T91`(#89)、`T88`(#90)、`T86`(#91) |
| `#92`–`#96` | `T14`(#92)、`T16`(#93)、`T13`(#94)、`T15`(#95)、`T12`(#96) |
| `#97`–`#98` | `T01`、`T02` |
| `#99`–`#105` | `T94`(#99)、`T95`(#100)、`T92`(#101)、`T93`(#103)、`T96`(#104)、`T97`(#105)（`#102` 为无声明包 `IMVSMarkInspModu`，见排除登记） |
| `#106`–`#127` | Location 段 → `T61`–`T77`（按包名重编，逐包对应关系以本表为准） |
| `#128`–`#137` | Calibration 段 → `T44`–`T53` |
| `#138`–`#146` | `T03`–`T07`（Global 采集）、`T08`–`T11`（Collection） |
| `#147`–`#151` | `T98`–`T102`（通信归属待定） |
| `#152`–`#160` | `T27`–`T35`（逻辑，按包名排序） |
| `#161` | 并入 `T26`（Format 参数控件族，随逻辑整类派 A 线） |
| `#162` | 不单独建卡：作为 `T44`–`T53`、`T87`、`T88` 的共同证据门槛（标定文件格式） |
| `#58` | `T85` |
| `#7`、`#9`、`#10` | `T92`/`T93`、`T94`/`T95`、`T96`/`T97` |

### 旧卡结清记录（随旧表删除，结论保留）

`#6`（子卡 `#26`–`#28` 完成，未做的图像拼接转 `T02`）、`#18`（子卡 `#29`–`#31` 完成 + `0791ee525`）、
`#43`/`#52`（被 `#44`–`#48`、`#53`–`#55` 覆盖）均结清；`#11`–`#17`、`#20`–`#25` 族级母卡删除后按包重编；
`#111`/`#112`/`#118`/`#121` 因已有交付工程删除，对应包进「已交付记录」。

## 2026-12-07 通信网关整块托管化（本对话，第 1 批）

用户决定：通信功能走「整块逆向成托管」，不再引入原厂原生 DLL。本轮完成取证与托管模型层。

**取证（REA / Ghidra 12.1.4，均已把单函数反编译超时调到 1800s）**

| 对象 | 结论 |
|---|---|
| `GW-PlatformSDK.dll`（sha256 cc64cbf9…，506,880 字节） | 55 个导出：51 个 `GW_PF_*` + 4 个 C++ 修饰的 `*SrciptPath`；`.text` 352,768 字节，1829 个函数 |
| `GateWayProxy.dll`（sha256 8a14f162…，360,960 字节） | 27 个导出（`GP_Init` / `GP_GetAllModules` / `GP_ReadData` / `GP_Write*` / 事件 / 方案缓存） |
| 我方原声明 | 53 个：51 `GW_PF_*` + 仅 `GP_Init`/`GP_DeInit`；缺 4 个脚本路径与 25 个 `GP_*` |
| `GW_PF_Init` 语义 | 即 `CServerManager::SM_Init`：`InitReadSendBuffer → InitReq → InitProxySub → StartSub`，成功置内部 `+0x79=1`（`FUN_18002faf0@0x18002faf0`） |
| `GW_PF_AddModule` 语义 | 组包 → 以命令码 `0x3e9`(1001) 发服务 → 解析回包取模块 ID；入参 NULL 返回 `-0x1fffffff`（`FUN_180033710@0x180033710`） |
| 架构结论 | 原生两库是「客户端 + 代理」两端，真正业务在服务侧；因此可整体换成进程内托管实现，调用方不变 |

**本批实施**

| 文件 | 变更 |
|---|---|
| `gateway/SunEyeVision.GateWay.Server/GateWayServer/Runtime/SevGatewayRuntime.cs`（新增） | 托管运行时：会话/模块/地址/参数/普通参数/事件增删与规则存储/回调登记；参数键沿用原件 `地址#参数名` 口径 |
| `GatewaySdkManager` 调用面 | 签名不变（`IntPtr` + `Pack=1` 结构体），116 处调用点零改动 |
| `gateway/.../NativeMethods.cs` | 由 53 个 `DllImport` 改为托管转发；未迁移能力（数据面读写、串口/网口枚举、`GP_*`、方案装载、心跳、脚本路径、外部规则、事件号）统一 `NotSupportedException` + 函数名，**不返回伪成功** |

**验证**：`SunEyeVision.GateWay.Server` 构建 0 错 0 警；`host/SunEyeVision` 构建 0 错（29 警告为存量）；`grep DllImport gateway/SunEyeVision.GateWay.Server` 已无原生声明。

**验证（第 2 批补齐）**：临时验证程序（系统临时目录 `%TEMP%\sev-gw-verify`，不入库，经 ProjectReference 直接调用已构建程序集）实机结果 ——
`Init=0` → `AddModule×2`（id=1/2）→ `GetAllModules` real=2、元素 624 字节、名称/显示名正确 →
`SetModuleParam`/`GetModuleParam`（`IP=192.168.1.10`、`Port=6000` 读回一致）→ `GetModuleInfo`（GUID 生成）→
`DeleteModule` 后 real=1 → `WriteString` 显式 `NotSupportedException` → `GetSerialList` 返回 `COM1`（len=4）→ `DeInit=0`。
`GW_PF_GetSerialList` 已转真实现：`HKLM\HARDWARE\DEVICEMAP\SERIALCOMM` 枚举，UTF-8 + `\t` 分隔 + `pDataLen`（格式依据 `EnumEntryCOM.cs:222-235`）。

**传输参数名取证（下一批用）**：`GateWay/Module/<模块>/<模块>AlgorithmTab.xml` —— TcpServerModule `HostIP`+`HostPort`（默认 127.0.0.1:7930）、TcpClientModule `TargetIP`+`TargetPort`、UdpModule `HostIP`/`HostPort`+`TargetIP`/`TargetPort`、SerialModule 另有 `ReadIntervalTimeout`/`ReadTime`/`EndCodeEnable`/`ReConnectState`/`Upload`。

**遗留待补证**：模块编号原厂由服务端分配，托管暂按会话内单调递增，需从原厂 add-module 回包（命令码 `0x3e9`）确认编号规则。

### 第 3 批：托管传输层与数据面（提交 `e7c65516b`）

| 项 | 结论 | 验证 |
|---|---|---|
| 传输实现 | 新增 `Managed/SevGatewayTransport.cs`：TCP 客户端、TCP 服务端、UDP；收数据入队列，`GW_PF_ReadData` 从队列取（对应原件 `GetBinaryDataForDataqueue`） | — |
| 参数口径 | 按模块名选传输，参数名取原厂 `Module/*/AlgorithmTab.xml`（TcpClient `TargetIP`/`TargetPort`；TcpServer `HostIP`/`HostPort`；Udp `HostIP`/`HostPort`+`TargetIP`/`TargetPort`）；缺参数抛明确异常并点名 | — |
| EndCode | `EndCodeEnable` 为真时发送尾部追加 `EndCode`（默认 false/空，取自 `TcpClientModuleAlgorithmTab.xml:49-80`） | — |
| **Windows UDP 缺陷** | 发送过 ICMP 端口不可达后 `Receive` 抛 10054 使接收线程退出，先发后收必收不到 → `SIO_UDP_CONNRESET` 关闭该行为 + 循环内跳过 `ConnectionReset` | UDP A→B 读到 `ping-udp`（修复前恒为 0） |
| 数据面 | `GW_PF_WriteString`/`WriteBytes`/`ReadData` 转真实现；`WriteInt`/`WriteFloat`/`WriteBySendEvent` 仍显式未迁移 | TCP 客户端写 `ping-tcp`，服务端读到 8 字节 |
| `GP_*` 27 个导出 | 判定**不需要实现**：托管下模块与运行时同进程，已迁移的 `SevCommManagerModule` 走 `ServerSDKManager.SetBinaryData`（模块参数通道）而非 `GP_*` | 保留 `NotSupportedException`，避免被当成可用 |
| 串口传输 | 原厂 `SerialModule` XML 未声明 COM 名/波特率/数据位等，仅 `ReadIntervalTimeout`/`ReadTime`/`EndCodeEnable`/`ReConnectState`/`Upload` → 缺证据，单列任务 #33 | 未做 |

### 第 4 批：地址枚举与 `GetProxyInitPort`（提交 `5cd4f3cb4`）

| 项 | 结论 | 验证 |
|---|---|---|
| 地址枚举 | `GW_PF_GetModuleAllAddressInfo` 按原厂两段式协议实现：缓冲区不足返回非 0 并回填所需条数，调用方扩容后二次取（依据 `GatewaySdkManager.GetAllAddressInfo` 先以 `nArraySize=0` 试读）；元素用已声明的 `ADDRESS_INFO`（4+256+256=516 字节） | 探数量 `code≠0 real=2` → 取内容 `code=0 real=2` → `addr[0]/addr[1]` 中文名读回正确 |
| `GetProxyInitPort` | 不在模块 XML 声明内（`CommManagerModuleAlgorithm.xml` 只有 `LoadSolution`/`SolEndChar` 等业务参数），原件由原生模块运行时给值；托管实现下网关与宿主同进程、无独立服务端口 → 在声明文件补该参数，默认 `0` 表示同进程 | 部署后的 `Module(sp)/x64/Global/CommManagerModule/CommManagerModuleAlgorithm.xml` 已含该参数；`host` 构建 0 错 |
| 窗口实机 | **已打开**：1130×680「通信管理」，左侧导航/参数区/设备列表/控制器区全部渲染；点「+」弹出 420×500 设备对话框 | 截图 gw31/gw32/gw33 |
| 语言键 | 网关界面文案键未并入产品语言文件 → 已从原厂 `gateway-zh-cn.xaml` 并入 108 键（`Lang/zh-cn.xaml`）+ 122 键（`resources/zh-cn.xaml`）。**但界面仍显示键名**，另立任务 #34：`Ui.log` 显示字典构造抛「调用线程必须是 STA」，属既有本地化加载缺陷 | 文件已含键，显示未生效 |
| 设备接口列表 | 「协议类型」下拉为空：`AddComunicateDevice.GetAllDveice()` 枚举 `{exe}\Module\` 或 `{exe}\GateWay\Module\`，我方发布目录两者都没有 → 属任务 #31（设备驱动）缺口 | 空下拉可复现 |

## 2026-12-07 全局变量线（本对话，提交 `458a36d3e`）

按用户定的优先级（全局变量 → 全局脚本 → 通信 → 相机）推进第一条，双进程实机验证：

| 项 | 结论 | 验证 |
|---|---|---|
| GV-1 全局模块建在服务端 | `EnsureGlobalVariableModule` 模式 2 走原厂 1020（父容器 1/10999），服务端按包声明 `ModuleType` 分流程/全局模块，全局 ID 段 13000 起，同类复用 | 服务端日志「对象图登记模块 id=13000 name=GlobalVariableModule type=5」；客户端投影同 ID |
| GV-2 变量表落 V440VarData | 变量表只写 13000 块自定义段（原厂 vm-full.sol 该块参数区无 VarCount/GlobalValueList）；`GlobalVariableModuleTool` 实现 Export/ImportCustomData；装载时先还原引擎参数再建对象，按已有表还原不被空表覆盖 | 保存帧含 `V440VarData`（2 个 VarItem、`<Value>0</Value>`），无 VarCount/GlobalValueList；重开同一方案还原 var0/var1 |
| GV-3 添加变量命名 | 远端路径下依次得到 var4/var5/var6 | 实机 3026 写参回服务端 OK，界面行数递增 |
| 加载栈溢出 | `SevSolutionFileStore.AllNodes(SolutionFile)` 自递归（应为 `file.Procedures`），打开方案服务端 0xc00000fd 必崩 | 修复后加载不再崩，客户端无 E000000D |

未做：CM-1 通信、CA-1 相机（任务列表 P3–P4 保留）。

## 2026-12-07 全局脚本线（本对话，提交 `305fab624` / `ffc594586` / `c1d7f0ad0`）

GS-1：窗口打不开的三层原因、脚本执行被绕过、编译产物被占用、写变量幻影值，逐项修掉并做双进程实机验证。

| 项 | 结论 | 验证 |
|---|---|---|
| 窗口打不开（资源） | XAML 里 `/Apps.Style;component/`、`/Apps.XmlUI;component/`、43 处 `/GlobalScriptUI;component/` 仍用原厂程序集名 → 全改中性名 | 窗口正常打开 836×584，默认模板载入 |
| 窗口打不开（.NET Core API） | `ShellCodeEditor` 与 `CodeCompletion` 构造期用 `Delegate.BeginInvoke`，.NET Core 抛 PlatformNotSupportedException → 改 `Task.Run` | 构造不再抛异常 |
| 引用清单是老名字 | 默认引用清单与引擎常量仍是 `VM.GlobalScript.Methods` / `iMVS-6000PlatformSDKCS` / `VM.Core` / `VMControls.*`；路径按原厂 `GlobalScript\` 子目录 → 全改 `SunEyeVision.*` 并从程序目录解析（`RefrencesType.Core/Platform`） | 默认模板脚本预编译 `0 Errors` |
| 脚本工作目录 | UI 保存脚本到 `GlobalScript\GlobalScript.cs`，部署不带该目录 → 保存前按需创建 | 预编译不再报 `Could not find a part of the path` |
| 编译错误行号 | — | 含语法错误脚本：`1 Errors` + `Line:13 -- Error:表达式项 ";" 无效` |
| **脚本执行被绕过** | 模式 2 下 `IMVS_ExecuteOnce4GlobalScript` 直接投 1003「执行全部流程」，跳过脚本引擎，`Process` 永不执行 → 改为两种形态同链：`TryStartGlobalScript` → `TryRunGlobalScriptOnce` | 实机 21:36:49 写出 `Hello: Process`，随后 `DefaultExecuteProcess` 触发服务端执行（服务端报两个模块「未实现执行入口」，属工具线缺口） |
| 编译产物被占用 | 固定 `GlobalUserScript.dll` 在 .NET Core 下不可卸载，二次编译必失败 → 改带时间戳独立文件 | 连续多次编译生成不同 `GlobalUserScript_<时间戳>_<线程>.dll`，不再报占用 |
| 编译失败无诊断 | 引擎 log4net 配置（`Apps.BaseLog.config`）未部署 → 失败写程序目录 `GlobalScriptCompileError.log`（含完整错误与行号） | 已用该文件定位到上述占用与引用问题 |
| 写变量幻影值 | 变量不存在时 `SetGlobalVariableIntValue` 报错但 `GlobalScipt-<name>` 参数已写入，随后 Get 读回该值 → 失败时 `RemoveParam` 回滚 | 服务端 3026 异常栈按预期在 `ThrowIfVarOperationFailed` 结束，写失败后读不到幻影值 |

未验证（下一步）：
- 变量存在时的脚本写入成功路径：需要同时含工具模块与变量表的方案。现有样本 `linefind-fresh` 有模块无变量、`gvdual2.Sev` 有变量无模块（后者被执行前的「等待添加模块」挡住），需造一个两者兼备的方案或先修变量对话框的默认行与变量表不一致问题。
- 方案内嵌的 VM 时代脚本（`using VM.GlobalScript`）在命名中立化后必然编译失败，点运行会提示「预编译失败」并不执行方案（与原厂一致：脚本是运行链一部分）；旧方案需按新程序集名改写脚本。

## 2026-12-07 通信线 CM-1 第一批（本对话，提交 `0266c3315` / `a65f2883c`）

按优先级进入 P3 通信，先把入口打通到「模块正确建在服务端」：

| 项 | 结论 | 验证 |
|---|---|---|
| 全局模块固定 ID | 原来按 13000 起顺序分配，通信会撞变量号。证据：原厂 `PlatformSdkFunction.cs:25-31` 的 `uGlobalCommModuleID=11000`、`uGlobalScriptModuleID=13000`；`LightSet` 按 14000 取控制器。改为按模块名固定：通信 11000 / 变量 13000 / 控制器 14000（相机 12000 千位推定，待补证），未登记名从 15000 起 | 服务端「对象图登记模块 id=11000 name=CommManagerModule type=3」 |
| 通信包路径 | `ModulePathGenerate.txt` 里通信/相机写 `Modules\Global\...`，部署实际 `Module(sp)\x64\Global\...` → 取不到包声明，被当流程建（id=10001 type=1） | 修正后按全局模块 type=3 建，端口/默认参数可读 |
| 不再加载不存在的 Cs DLL | `CommSet` 与 CalibGuide 的 `Assembly.LoadFile(CommManagerModuleCs.dll)` 必抛 FileNotFound（实现已迁进 XmlParser，包内只有声明 XML）→ 改 `EnsureGlobalModule` | 入口不再报装配加载失败 |

阻塞（需原厂原生取证）：
- 通信对话框初始化读 `GetProxyInitPort` 报 E0000001。该参数由原厂**原生** `CommManagerModule.dll` 在 GetParam 时算出（托管 `CommManagerModuleCs` 里没有），我们的迁移实现未提供，服务端参数表无此项。按「原厂证据先行」不能编造端口值，需先反编译原生 GetParam 分支补证；本轮只补了失败日志定位（客户端写拒/服务端读失败均记录模块与参数名）。

## 2026-12-08 通信线 设备参数页（本对话，提交见下）

`#35` 收官：设备管理对话框「通信参数」区从空白到可渲染中文参数控件。三层原因逐项取证修复：

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 网关类型表配置缺失 | 网关 `ActivatorWrap` 静态构造按「程序集目录\Librarys.Config」装载类型；原件该文件在 `Applications\GateWay\Librarys.Config`（与 GateWay.Util.dll 同目录），本产品网关程序集在输出根却没有该文件 → `TypeInitializationException` → `AlgorithmTabRoot` 解析出 0 个页签 | 临时探针：缺文件时 `TypeInitializationException: 加载动态库配置文件异常`；补文件后 `tabs=1 visible=1 tab=通信配置 cats=1` |
| 清单换行符 | 原件 `GetLibs` 先剔 `\n` 再按 `\r` 切分；我们生成的清单是 LF，整体被拼成一行 → 装载全部跳过（无异常、无日志，最隐蔽） | 输出根 `Librarys.Config` 改 CRLF；同时把切分改为通用换行（CRLF 结果与原件一致） |
| 网关日志配置路径 | 网关 `LogHelper` 按「程序集目录\SunEyeVision.BaseLog.config」配置，本产品日志统一在 `Config\`，缺文件时 `objLog` 取值抛 FileNotFound，把 catch 分支里的真实异常吞掉 | 改为 `Config\SunEyeVision.BaseLog.config`，且宿主已配置同一仓库时不再重复 Configure |
| .NET 10 根标签 StaticResource | `ParamListView`/`ParamUserControl` 沿用原件把 `Style`/`ItemContainerStyle`/`ItemsSource`/`ContentTemplate` 以 StaticResource 写在根标签；.NET 10 在 `FrameworkElement.Resources` 建立前解析 → 「无法找到名为 ListViewStyle1 / userTempConverter 的资源」 | 与主界面 `controls/SunEyeVision.XmlUi` 已验证的适配同口径：Style/ItemContainerStyle 改 DynamicResource，ItemsSource/ContentTemplate 在代码里绑定同一实例 |
| 设备参数名未本地化 | 设备包 AlgorithmTab 的 `DisplayName` 是语言键（`RunParam_Target IP` 等），主语言文件只并入了源码里 `GetLang()` 引用的键，数据里引用的键没并入 | 从原厂 `gateway-zh-cn.xaml` 并入设备包 XML 实际引用的键（Lang +48/33、resources +73/49），实机标签显示「目标IP/目标端口/数据上传/自动重连/接收结束符」 |

实机验证（Release，`p7-dev.png`/`p8-dev.png`）：设备管理对话框显示 协议类型 TCP客户端、设备名称 TCP客户端，通信参数区渲染 目标IP（4 段输入框 127.0.0.1）、目标端口（7920）、数据上传、自动重连、接收结束符，无「程序异常」弹窗。守卫 `4_check_coverage` PASS、`5_check_consumers` 0、`6_check_gateway_native` PASS；全量 Release 构建 0 错误 4 警告。

### 数据面 #27 进展（同批）

| 导出 | 原厂证据 | 托管实现 |
|---|---|---|
| `GW_PF_WriteInt` | `0x18003ce0` → `FUN_1800385a0`：组包后经 `FUN_180018cd0`（含 command=2007）交给 `FUN_180032b90(...,0x7d7,...)` 发给网关服务端 | 已实现：数值文本走同一条 WritePayload 发送链（无独立服务端，intCount 校验属设备协议层） |
| `GW_PF_WriteFloat` | 同上，按 type 区分 Int/Float | 已实现 |
| `GW_PF_WriteBySendEvent` | `0x18003be0` → `FUN_180038130`：`FUN_180017cf0` 组包后 `FUN_180032b90(...,0x7d5,...)`；载荷含 SendEventId + 值数组，依赖发送事件的模块/地址绑定与规则 | **未实现**（保持显式拒绝）：待发送事件绑定/规则（`GetSendEventInputRule`）一并迁移 |

实测（临时验证程序，不入库）：TCP 回环下 `WriteInt("42")` → 服务端读到 `42`（2 字节）；`WriteFloat("3.5")` → 读到 `3.5`（3 字节）。

创建链验证（`p9-list.png`）：设备管理对话框点「创建」后关闭，通信管理左栏「通信设备列表」出现 `1 TCP客户端`，右侧「通信参数」同步显示 目标IP/目标端口/数据上传/自动重连/接收结束符，下方「接收数据/发送数据」页签就位。即设备能建出、参数能显示，收发真实数据仍属 #31 协议实现与 #32 整链验收。

事件链验证（`ev1-recv.png` / `ev1-created.png`）：左侧「接收事件」页签可打开，空态显示「接收事件列表 / 内容为空」；点「+」弹出 420×500「事件管理」（处理方式=文本、事件类型=协议解析、说明「按照配置的规则解析收到的数据」）；点「创建」后列表出现事件条目，右侧渲染 绑定设备 / 基本配置（分隔符 `;`、字符长度比较）/ 输出列表（可加行）。即**事件登记与参数页链路可用**。

事件链未完成项（有证据、按依赖排后）：
- `GW_PF_WriteBySendEvent`（原件 `0x18003be0` → `FUN_180038130`，命令 `0x7d5`=2005，载荷 SendEventId + 值数组 `GW_PF_SEND_EVENT_VALUE_LIST`）：仓内无托管调用者，且服务端需按 `SEND_EVENT_INPUT_RULE` 把值映射到模块参数，缺规则应用证据，保持显式拒绝。
- 接收事件触发：原件由 `GW-PlatformSDK` 原生 `CServerManager` 接收线程按 `RECV_EVENT_INPUT_TEXT_RULE`/`RECV_EVENT_INPUT_BYTES_RULE` 匹配后回调；仓内 `Legacy` 只有 `GateWayServer.Project` 的 SDK 壳（9 个文件 2935 行），不含服务端解析实现，需原生取证后再做。
- 待确认：新建接收事件列表序号显示 `-999`（仓内与反编译源码均无该字面量），需原厂实机同操作对照，暂不按缺陷处理。

## 2026-12-08 变量链路进展与崩溃缺陷（#21 / #36）

### 已打通：变量表落盘（此前阻塞项）

「加载含工具模块的方案 → 全局变量对话框添加变量（var0, int）→ 保存变量 → 保存方案」后，
方案 `MoudleFrame` 的自定义段已含变量表：
`<VarItem Index="1" Name="%var0%" Type="int" ...><Value>0</Value></VarItem>`（`V440VarData`）。
即 G2/G3 的「变量定义与值落盘」路径已实际工作。

### 新缺陷 #36：含变量表的方案打开全局变量对话框 → 客户端进程退出

复现：打开 `gv-mod-var.sol`（含 var0）→ 点工具栏「全局变量」→ 客户端进程消失（服务端尚在）。
`log/error.txt` 栈：

```
SevModuleSet.AddOrGetLocalVariableModule → CreateModuleToolReCore → GlobalVariableModuleTool..ctor
  → SevModule.Init → UserData.set_Item → ModuleManager.SetUIParamValue (line 803)
  → SevCoreException: Error in the application.
  at ProcedureConfigControl.VarConfigParamsCommandExecute (line 1538)
```

命令链：客户端 1059（SetUiParamValue，服务端映射 op=2）→ `SevPlatformHost` 界面参数族分支 →
`SevCorePlatformBackend.SetUIParam` → `ModuleParamTableExists(13000)` 判 false → 回错误码 →
客户端 `SetUIParamValue` 抛 `SevCoreException` → `DelegateCommand` 执行期未捕获 → 进程退出。

服务端日志中除客户端侧的 `获取userdata模块ID名为13000 ... key为IsReady` 外，**没有** 13000 的对象图登记记录，
说明服务端引擎表/对象图里没有 13000 变量模块，参数表判定为不存在。

待查：含变量表时 `AddOrGetLocalVariableModule` 为何走「客户端建工具实例」路径、服务端 13000 是否应由方案装载建立；
修复前不按现象在客户端 catch 吞掉（会把真实缺口藏起来）。

### #36 进一步定位（本轮）

| 检查 | 结果 |
|---|---|
| 方案里 13000 是否在 | 在（`ModuleBase` 有 `Index=13000 Type=5 GlobalVariableModule`） |
| 服务端是否装载 13000 | 是（临时日志：`全局模块节点数=1`、`还原全局模块 id=13000`、`引擎表命中=True`） |
| 是否日志双写副作用 | 否（已把 `<root>` 改到独立 `Gateway.log` 后仍复现） |
| 崩溃写入的对象 | 不是 13000：`SevModule.Init` 写的是 `UserData["GUID"]`，对象是**新分配的局部变量模块 ID** |
| 该 ID 的来源 | `SevModuleSet.AddOrGetLocalVariableModule` → `ProcessManager.AddContainerRelateModule` → `NativeMethods.IMVS_AddContainerRelateModule` |
| 该 seam 行为 | 只调 `backend.NextModuleId()` 分配 ID 并回默认名，**没有在服务端登记模块**（注释即此意图） |
| 结果 | 客户端立刻用该 ID 构造 `GlobalVariableModuleTool` 并写 GUID → 服务端 `ModuleParamTableExists(id)=false` → 拒绝 → 客户端进程退出 |

尝试过「在该 seam 用 `backend.TryCreateModule` 建出模块」：仍复现 —— 因为模式 2 下该 seam 在**客户端进程**执行，建出的是客户端引擎表节点，服务端仍没有该 ID；而 UI 参数写入走远端。

正确修法（待补证据）：把 `IMVS_AddContainerRelateModule` 改为**服务端执行**（新增/复用远端命令并返回服务端分配的 ID），或让「本地关联模块」的 UI 参数写本地表、不进远端。两条都需要原厂证据（该接口在模式 2 的落点与 LocalVariableModule 的生命周期），未取证前不实施。已回退未证实的 `TryCreateModule` 改动。

### #36 第二次尝试（未通过，已回退）

按仓内已验模式把 seam 改为「模式 2 走 1020 `IMVS_AddOneModule` 由服务端在容器下建模块、单进程走 `TryCreateModule`」并回填服务端 ID。复测仍立即退出（同样无诊断文件、无异常日志），说明**实际触发点尚未抓到**：
- 诊断加在 `SetUIParamValue` 的 `num != 0` 分支与 `SevPlatformHost.SetUIParamValue` 的远端调用处，两处都没落文件；
- 可能触发点更早（例如 `AddOrGetLocalVariableModule` 的复用分支返回了错误类型的对象，或 `CreateModuleToolRe` 内其它初始化），需用调试器/Procdump 在崩溃瞬间取真实调用栈。

已回退该改动，保留 `GatewayLogFileAppender` 日志修复。下一步：用 VS 附加或 Procdump 抓客户端未处理异常，再按栈定位。

### #36 根因与修复（已解决，提交见下）

Windows 事件日志（`.NET Runtime`）抓到真实崩溃：

```
System.AccessViolationException
  at System.Runtime.InteropServices.Marshal.Copy(IntPtr, Byte[], Int32, Int32)
  at SunEyeVision.Controls.Wpf.GlobalUI.GlobalVarExtern.StructToGlobalVarItem(IMVS_VARIABLE)
  at SunEyeVision.Controls.Wpf.GlobalUI.GlobalVariableDialog.GetData(IMVS_VARIABLE[])
```

根因：`GlobalValueList` 是**跨进程参数**，但 `GlobalVariableStore.BuildVariableBuffer` 把结构内 `stVarValue` 的
进程内指针（`pIntValue/pFloatValue/pByteValue/pIoValue`）连同数组计数一起写进了字节流；
模式 2 下客户端读到的是服务端进程的地址，解引用即 AccessViolation（空变量表时 nValueNum=0 不进分支，故只有含变量表才崩）。

修复三处：
- `GlobalVariableStore.BuildVariableBuffer`：写参数表前把 `stVarValue` 指针/计数与 `pLinkModuleList/nLinkCount` 清零，
  数组与组合值统一由 `chszValue` 文本与 `GlobalValueList-str`（XML，含 LinkInfo）携带（跨进程序列化不带进程内指针）；
- `GlobalVarExtern.StructToGlobalVarItem`：解引用前判指针非空，为空则用文本值展示；
- `VariableManager.GetAllVar(List<VarItem>)`：同一判空，避免第二条读取路径复现。

实机验证（gv43-var.png）：打开 `gv-mod-var.sol` → 点「全局变量」→ 对话框正常打开（1090×683），表格列出 `0 var0 int 0`，客户端不再退出。

人工复核（用户截图）：变量对话框正常打开，表头「序号/名称/注释/类型/当前值/输入来源/目标输出/初始化/操作」齐全，
第 1 行 `var0 / int / 0`，与自动验证一致 → #36 收口。

### #21 脚本读写的剩余阻塞（下一步）

日志实测（08:22:46）：脚本 `GetGlobalVariableIntValue("var0")` 返回 `-536870911`（ParamNotExist），
`SetGlobalVariableIntValue` 返回 `-536870647`。原因是 13000 模块的**派生参数**（`GlobalScipt-<名>`、
`VarCount`、`GlobalValueList`）只在客户端侧变量模块实例里发布；服务端装载方案时只把 `V440VarData`
写进引擎 UI 参数（`RestoreEngineModule`），没有构造变量模块工具实例，因此服务端参数表没有这些键，
脚本经 1016 读参数即「参数不存在」。

候选修法（待定，需先确认工具实例归属）：
1. 服务端装载 13000 后按 `V440VarData` 生成同样的派生参数（Core 侧不能依赖 tools，需要把"变量表→参数"
   的生成下沉到可共享的位置，或在装载后用现有工具实例的入口补齐）；
2. 或脚本读写全局变量时优先读本进程已发布的参数（脚本引擎与变量模块同在客户端）。
选哪条取决于"变量模块工具实例应属于哪一侧"的原厂证据，未确认前不实施。

## 2026-12-08 服务端崩溃 #37（用户实测发现）

现象：用户在新方案里加变量并保存/修改后，客户端弹
「Unable to write data to the transport connection: 远程主机强迫关闭了一个现有的连接」；
事件日志 08:31:21 显示 `SunEyeVision.Server.exe` 崩溃（c0000005 / AccessViolation）。

栈（.NET Runtime 事件原文）：

```
AccessViolationException at Marshal.Copy
 ← GlobalVariableStore.CopyBytes(IntPtr, int)
 ← GlobalVariableStore.SetValue(VariableEntry, string, IntPtr, int)
 ← GlobalVariableStore.ModifyVariable(byte[])
 ← GlobalVariableModuleTool.OnBinaryParamChanged(string)
 ← SevModule.NotifyBinaryParamChanged ← SevCorePlatformBackend.SetBinaryParam
 ← SevPlatformHost.HandleServerCommand
```

根因：`ModifyVar` 二进制载荷在 `0x304` 放元素个数、`0x308` 放 8 字节**指针**，
服务端 `ModifyVariable` 直接把它当本地指针解引用（`ReadSubItems`/`SetValue`）；
跨进程时该地址属于客户端进程 → 解引用即 AV。与 #36 同族（跨进程指针），
但这次崩的是服务端，影响面更大（通信/参数通道整体中断）。

待办：找客户端 `ModifyVar` 载荷构造处，把「值数据本体」随载荷携带（或在服务端不支持该数组值路径时
明确返回错误而不是解引用）；验收：保存/修改变量不崩服务端、值往返一致。



## 2026-12-08 通信整链收发（#32，提交见下）

设备建出后点「发送」被「请连接通信设备！」挡住，定位到三处托管侧缺口并逐项补齐：

| 缺口 | 证据 | 修复 |
|---|---|---|
| 建模块没有默认参数 | 原件服务端建模块时设备模块自带 `AlgorithmTab.xml` 默认值，界面随后 `GetModuleParam` 回填（`CommunicationDeviceMgr.AddCommunicateDevice`） | `AddModule` 解析 `SunEyeVision.GateWay\Module\<模块>\<模块>AlgorithmTab.xml`，把带 `DefaultValue` 的项注入该模块参数（实测注入 6 项） |
| `GetModuleParam` 不按名回值 | 调用方预置一条 `strParamName` 再调用，读 `stModuleParam[0]`（`GatewaySdkManager.GW_GetModuleParam`）；托管原实现把「全部参数」回填，`ConnectState` 永远取不到 | 改为按请求名逐项回值；`ConnectState` 由运行时按传输状态给出（`true/false`） |
| 没有连接事件与接收推送 | 原件 `EVENT_CONNECT/DISCONNECT` 载荷是模块号（`Instance_EventStatusCallBack` 用 `PtrToStructure(typeof(int))`）；接收数据经 `delegateResultCallBack` 推给界面 | 传输 `ConnectionChanged`/`DataReceived` 分别触发连接事件与结果回调；改参数（IP/端口）后重连 |

另修：`Config\SunEyeVision.BaseLog.config` 缺根记录器，网关按类型名取的 logger 全部被丢弃（原件网关配置 `Applications\GateWay\Apps.BaseLog.config:28-31` 有 `<root>`）→ 补 root 指向滚动文件，网关日志恢复落地。

实机验证（Release，两进程，`e2e5-recv.png`）：
- 建 TCP客户端设备（默认 127.0.0.1:7920）→ 日志 `模块 TcpClientModule(id=2) 已建立连接`，回环服务端记录 `client connected`；
- 点「发送」→ 回环服务端记录 `recv=TestData`，界面「接收数据」显示 `#1 [2026-12-08 01:56:01.061] echo:TestData`。

**未完成（明确缺口）**：保存方案后重开，通信设备列表为空。已修正判断：原厂方案文件本身不含通信设备（实测 `vm-full`/`vm-comm*.sol` 无 `CommManager`/`Gateway` 段），设备由网关自己的配置文件承载（界面过滤器 `*.gw`，走 `GW_PF_SaveSolution/LoadSolution`）。

### 通信配置保存/装载（同批）

实现 `GW_PF_SaveSolution` / `GW_PF_LoadSolution`：模块（含 Id/名称/类型/Guid）、地址、参数（`地址号#参数名`）、收/发事件写入 `GatewaySolution` XML；装载时清空会话状态、按保存的 Id 还原并重建连接。

临时验证程序结果：`[save]` 写文件成功 → `DeInit` → `Init` → `[load] 0` → `GetAllModules code=0 real=7`，模块 id 1/3/4/5/6/7/8 全部还原（含 SerialModule）。

**未验证**：界面侧「关闭通信窗口 → 提示保存 → 另存为 .gw → 重开 → 打开配置」整条 UI 回归未做（`TitleMenueItemData.GWClose → SaveAs` 路径已具备，需人工或后续实机确认）。

### 事件规则往返（#27 验收项，同批）

临时验证程序：`AddSendEvent` → `SetSendEventInputRule` 写入 2 条（参数A/参数B）→
`GetSendEventInputRule` 返回 `code=0 real=2`，两条规则名读回一致。
结合界面上已观察到的 `echo:TestData` 接收推送，#27 的可验收项（规则往返、接收数据可观察、
Int/Float 写入）均已达成；仅 `WriteBySendEvent` 因无托管调用者且缺 `SEND_EVENT_INPUT_RULE`
应用证据，保持显式拒绝。

### 串口传输（#33，同批）

先前判「原厂 SerialModule 未声明 COM/波特率」是错的：参数就在 `SerialModule/SerialModuleAlgorithmTab.xml` 里，只是以枚举/控件形式声明。

| 参数 | 控件 | 取值口径 |
|---|---|---|
| `ComPort` | `EnumEntryCOM` | 串口名（无 CurValue 时取本机枚举第一个） |
| `Baudrate` | `Enumeration` | 枚举项 `Value`（CurValue 实测 9600） |
| `DataBits` | `Enumeration` | `Value` 5..8（默认 8） |
| `StopBits` | `Enumeration` | `Value` 0=1、1=1.5、2=2 |
| `Parity` | `Enumeration` | `Value` 0=NOPARITY、1=ODDPARITY、2=EVENPARITY、3=MARKPARITY、4=SPACEPARITY |
| `ReadIntervalTimeout` | `Integer` | 毫秒，用作 `SerialPort.ReadTimeout` |

实现：新增 `SevSerialTransport`（`System.IO.Ports` 9.0.0），工厂按 `SerialModule` 选取；默认参数注入改为优先 `CurValue`（枚举的 `DefaultValue` 是选中项序号，混用会取错）。

验证：Gateway.Server 构建 0 错 0 警，`System.IO.Ports.dll` 已随宿主部署；**真实串口收发未验收**（本机仅有注册表占位 COM1、无串口设备/回环对），明确记为未验证项。

## 当前有效批次（2026-12-07 两进程接入收口，本对话执行）

架构决策 `d0a0452d8`：走完整两进程（路线 C，单进程直调退役）。当前按「按类批量接 + 自动回归」推进，不再逐个现象修。

已闭口（均有自动验证或实机日志）：

| 项 | 结论 | 验证 |
|---|---|---|
| PF 结果回调 | 独立槽位，不再覆盖平台消息回调（原件 `05311` / `05254` 两个槽位不同） | 实机：运行状态可复位、按钮解锁 |
| 结果回传 | 服务端执行结束回传模块结果（端口值 + 图像共享内存名/长度），客户端走原厂回灌入口 | 实机出图、节点状态条变绿 |
| 推送线程 | 推送处理移出收包线程（原件 PUB 回调在独立线程），消除请求自锁 | 实机：拖工具/连线后 UI 不再卡死 |
| 参数页高亮 | 移除我方自加的订阅参数高亮触发器 | 实机：参数行无黄框样式 |
| 二进制参数长度 | `IMVS_GetBinaryLength` 接远端（原件 `05821` 直接下发 0xbd3 = 3027） | 往返台：`3027 长度一致 len=22` |
| 方案保存 | 客户端 `SaveSolution` 投服务端 1085（`05805:0x43d`），服务端用自己的对象图落盘 | 往返台：落盘含 3 个界面参数块，failures=0 |
| 方案加载 | **按原厂 `SM_LoadSolution` 走 1086**：客户端先投服务端，服务端按同一文件建图，客户端随后只建投影、不再镜像（原「先镜像」做法会重复登记，且模块构造期参数写不进服务端）。服务端命令处理异常已加兜底（原来会把会话线程打死、客户端只见连接关闭） | 实机加载 `迁移测试.sev`：画布出现「图像源1 → 直线查找1」与连线、状态栏「模块配置完成」；协议探针 `1030-10000` → 41ms 返回 OK，推送 `2003-0-10000-7.5-1` |
| 参数表定位 | 界面参数/二进制参数统一按对象 ID 走引擎世界表（与 `GetUiParams` 同源）；模块构造期参数按 ID 暂存，登记引擎表时并入 | 实机：加载时不再出现 `Create module error`；往返台绑定读写仍全绿 |
| 参数绑定族（写） | 1047/1048/1116/1117 接远端（`05819/05920/05976/05977`，`"%d-%u-%s"`）；载荷「模块ID \t 参数名 [\t base64(绑定项)]」 | 服务端探针：四条均 OK、空参数名回 `0xE0000001`；绑定后保存含 `ModuleBindings`，解绑后消失 |
| 屏蔽状态读取 | 1037 `SM_GetProcedureShieldGlobalCtrl`(0x40d) / 1104 `SM_GetAllProcedureShieldState`(0x450) 接远端；开关写在服务端，客户端原先只读本地永远为 0 | 服务端探针：初始 0 → 1034 置 1 后两条均读 1 → 清零后读 0 |
| 模块状态批量 | 1142 `SM_GetMultiObjectLoadState`（权威表）接远端；原先前端本地读镜像图，使能标记不可信 | 服务端探针：`1142-0,1` → `0,1,0;1,1,0;` |
| 参数绑定族（读） | 1050 `SM_GetBindGlobalVarParam`(0x41a/协议0xc0e)、1118 `SM_GetModuleParamBindingList`(0x45e/0xc33) 接远端；命令号由客户端 DLL 字节扫描得到（`180695ff0`/`1806ab850` 协议组装处立即数，格式串 `"%d-%d-%s"`），语料里只有 `Catch_All` 桩 | 往返台：`1116 写入 → 1118 读回 total=1 first=Exposure → 1117 解绑`；`1050` 空表 total=0 正常 |
| IO 订阅查询 | 1146 `SM_QueryIOBeSubscribed`(0x47a/协议0xc3c) 接远端，报文 `"%d-%u-%s"`（`1806a6f60`） | 往返台：`1011 订阅 → 1146 读回 sub=1 input=InImage pub=0 output=Image` |
| 服务端结果回灌 | 服务端执行**不再**把自己的结果回灌端口（原厂回灌只在客户端 `VmSolution.MModuleManager_OnModuleResultCallBack → SetValue`，`VmSolution.cs:4188-4360`；服务端只回传 2065）。此前服务端回灌会用结果载荷里的 chunk 结构覆盖模块刚发布的 `ImageData`，下游模块取到 chunk，判「未取到输入图像」 | 实机 `3333.sev`：服务端 `轮廓匹配1.InImage` 取到 `SunEyeVision.Data.ImageData`；客户端选中图像源后大图显示 1280×960、缩略图 12 张（3/12 选中）、图像源节点绿、流程耗时 64.83ms |
| 历史结果查询 | 客户端收到 2065 后把结果一并写进本进程 `SevModuleResultCache`——原厂 `IMVS_QueryModuleHistoryResult` 是同进程直接取 `CModuleRstCache`（`05425_18064c790:15-45`），不发远端命令；两进程下客户端缓存只能由回传结果写入，此前为空 | 实机 `3333.sev`：选中图像源后历史结果表 2 行（执行序号 1、时间、模块数据「帧号:1 丢帧数:0 丢包数:0 失败数:0」「读取图像:图像宽度:1280 图像高度:960」） |
| 忙碌状态推送 | 执行开始也向客户端推工作状态 2003（nWorkStatus=1），与空闲同通道（原厂 `CServerManager::ParseWorkStateInfo`，`06061_1806c2eb0`）。此前只在本进程回调，客户端视图执行号停在旧值，空闲到达时判「不应该进这个分支」并跳过一次渲染交换 | 实机 `3333.sev`：客户端日志先收 `空闲状态为1`（06:28:06.988）再收 `空闲状态为0`（06:28:07.059），`不应该进这个分支` 告警消失；出图、缩略图 12 张、历史结果 2 行仍正常 |
| 加载期 `E000000D` | 根因是**方案根对象**的 `IsReady` 写入被拒：`SevModuleSet.RefreshReadyState → RecordToUnReady` 把就绪状态写到集合自身，流程的父集合正是方案根对象（原厂 `VmSolution.ID` = 70000，见 `SevSolution.GetModule` 注释引 `VmModule.cs:2908/3815`），而服务端参数表可写判定只查 `AllModules`（根对象不在表里）→ 回 `0xE000000D`，`LoadModules` 的收尾（`ClearModified` 等）整段中断。改为按对象图判定（`SevSolution.GetModule`，含根对象）。同时把 catch 文案从误导性的 `GetFirstLayerModuleTree error` 改为 `LoadModules 失败` 并附堆栈 | 实机 `3333.sev` 两进程：两端 `LoadModules 失败` / `E000000D` 命中 **0 次**（改前两端各 1 次）；执行仍出图 1280×960、缩略图 3/12、历史结果 2 行、流程 69.19ms |
| 首层连线/订阅命令号 | 1064 `SM_GetFirstLayerModuleConnect`(0x428) / 1065 `SM_GetFirstLayerModuleSubscribe`(0x429)，报文均为 `"%d-%u-%u"` = 命令、对象 ID、对象类型（`05935_18069b100:93-95` / `05936_18069bce0:80-82`）。此前借用 1074/1075 并自造 `"p:<流程ID>"` 载荷；改为原厂命令号 + 原始报文，服务端按对象取直属模块（流程/组同一口径），1074/1075 回归纯批量语义 | 往返台：`1064 -> 0`、`1065 -> 0`、`1065 返回 nNum=1`（即 1011 建立的那条订阅），整轮 `failures=0`；实机 `3333.sev` 加载正常、执行出图 1280×960、历史 2 行、66.14ms |
| 两进程结果视图 | 「工作状态 0 先于结果推送」导致状态那一次刷新/渲染读到上一轮数据：① 大图首轮棋盘格、之后落后一轮；② 图片名/缩略图索引落后一轮。修复：`ModuleResultView` 取不到本轮图时不置空（保留上一张）并登记 `pendingRenderExecuteCount`，结果写进渲染缓存后补渲染；`ImageListPanelBase` 订阅 `CurImagePath` 输出端口，值真正到达后同时刷新 `ButtonSelecter_ImageList.CurValueA`（图片名/参数来源）与 `GetModuleSel()`（缩略图选中项），且只走轻量路径、不做整表刷新（整表刷新会重建 `ImageViewList` 并清空大图数据源） | 实机 `3333.sev` 两进程，选中图像源1 连续执行三轮，每轮出图；第 3 轮界面：`2-5.jpg`（与服务端该轮取值一致）、`图像源 (5/12)`、历史执行序号 3，三者同步 |
| 方案修改标记 | 1078 `SM_GetSolModifyInfo`（0x436，报文 `"%d"`，`05959_1806a5dd0:72-73/151`）/ 1080 `SM_SetSolModifyFlag`（0x438，报文 `"%d-%u"`，`05962_1806a6c80:52-53`）接远端。此前两进程下客户端只读本进程脏标记：参数修改发生在服务端，客户端恒为 0，改过参数直接关闭方案不会提示保存。另：服务端保存成功后补 `ClearModified`（与客户端 `SevSolution.Export` 成功后清零同口径），否则存完再关仍提示保存 | 往返台：1037 写入后 `1078=1`；`1080 写 0` 后 `1078=0`；`1085 保存` 后 `1078=0`；整轮 `failures=0`。实机 `3333.sev` 加载无错误，服务端收到并正常应答 1078 |
| 连续运行（两进程） | 两处缺陷：① `IMVS_ContinousRunStart` 先投远端 1007、**又落本地** `ContinousRunStartAll` 起本地循环（本地循环调 `ExecuteProcedureCore`，客户端没有模块对象图）→ 两端各跑一遍，实机日志见 `[本地回退] ContinousRunStartAll`；② 连跑间隔只写客户端，服务端仍按默认 100ms。改：`ContinousRunStartAll` 模式 2 远端优先并直接返回、不再起本地循环（与 `IMVS_ContinousRunStart4GlobalScript`/V30 同口径）；新增 1009 `SM_SetContinousRunInterval`（`05802_180665350:19`，报文 `"%d-%u"`）与 1033 `SM_SetContinousRunInterval_V30`（`05828_180670550:28`，报文 `"%d-%u-%u"`）远端化，客户端保留本地镜像供设置页读回 | 往返台：`1009/1033/1030/1031` 全 OK，`failures=0`；服务端日志 `连续运行默认间隔设置为 250ms` → `连续运行开始:流程=10000 间隔=250ms`，并按 250ms 连跑两轮（203.93ms、8.28ms 正常=True）；客户端不再出现 `[本地回退] ContinousRunStartAll` |

未闭口（按影响排序，下一批）：

1. 轮廓匹配模型数据未物化：原厂方案把模型放在界面条目 `SolModelFile_{i}_BasicData/CurImageData/PointsData`（`3333.sev` 实测：`_0+0+ContourMatch` 1.68MB，键 `GUID/IsReady/Position/SolModelFile_0_*`），模块执行读二进制参数 `CandidateData{i}`（原厂 `IMVSContourMatchModuCs.decompiled.cs:109`）。当前装载只把界面参数写进引擎表，没有把模型转成 `CandidateData{i}`，执行报「模板「新建模板1」没有模型数据」；**单进程同样复现**，不是两进程特有。已确认 `3333.sev` 的 `MoudleFrame` 里轮廓匹配块（名 `0-ContourMatch.mdata`，UTF-16 名在 46760、参数槽起点 47024）只有 88 个参数槽且到文件尾，没有自定义数据段；`ModuleAttachments` 里也没有 `.mdata` 附件，即该文件本身不含模型字节。**2026-12-07 补充取证**：`SolModelFile_0_PointsData` 解码后 32544 字节 = 2034 × 16 字节记录（每记录 float x、float y 各 4 字节 + 8 字节保留，x/y 落在 1280×960 内），`PointsNums` 文本为 `2034`，`BasicData` 是 `HPPyramidFeaturepatMatchDialogData` XML（`_pyramidScaleLevel=5`、`_edgeThreshold=15`、`_PyramidScaleMode=1`、`_RoughPyramidScale=3`、`_FinePyramidScale=3`、`_HighThreshold=20`、`_minChainLen=4` 等，即 HALCON `create_shape_model` 参数面）；原厂 `MVDContourPatMatch.Net` 的模型 XML 声明 `UserInterfaceData/SDKDataNameFormat=SolModelFile_%u_%s`（`MVDContourPatMatch.Net.decompiled.cs:3020` 附近），说明原生模块执行时按该命名直接消费这三项界面数据，`CandidateData` 只用于 GetModel/ImportModel。结论：这不是平台装载缺口，而是 **ContourMatch 工具执行期缺少「由 PointsData + BasicData 重建 HALCON 形状模型」这条原厂路径**，属工具线；平台侧 `UserData` 已能透读到这三项（服务端从引擎界面参数表取），工具侧补算法即可，不在本线改。
2. `SetExecuteDelayTime`：原件走 `SM_SetVarReportState`(0xc43=3139) 的子协议 `ParseSetExecuteDelayTimeProtocol`，且本方无任何消费者读取该值 → 暂不实现，实现时需先解子协议。实机日志里它是剩余本地回退之一（`[本地回退] SetExecuteDelayTime`），只有 setter、没有 reader，写进服务端也不会产生行为差异。
3. `GetAllModuleList`：判为**本地合法**（客户端投影对象图完整，执行结果按 id 回灌一直对得上）。原厂应答是 2064 项定长结构，远端化每次约 1.2MB、加载后单会话触发 15 次，远端化反而更慢；若后续出现「客户端投影缺模块」再改为远端。
4. `GetAutoLoadSolution`：本产品口径固定"不自动加载"，是有意的占位实现，不接远端。
5. 往返台无法覆盖「重开」：测试台没有产品宿主的 `ModulePathList`，`EnsureGlobalVariableModule` 在 `CreateModuleToolRe` 抛 `TypeLoadException`，属测试环境限制；屏蔽族/状态族暂未进往返台，绑定族与订阅查询已进（已补空槽位夹具）。
6. 命令行带方案路径启动时曾出现 `E000000D` 提示框：已定位为方案根对象 `IsReady` 写入被拒（见上表「加载期 E000000D」），本轮修复后两端日志 0 次命中。首层连线/订阅已改回原厂 1064/1065（见上表）；`1063 SM_GetFirstLayerModuleTree` 仍由客户端本机对象图回答（报文 `"%d-%u-%u"` 已取证 `05934_18069a980:83-85`，应答体是 0x134644 字节的节点树结构，本轮不改为远端）。
7. 状态栏「流程 xx ms」在两进程执行后仍显示 0.00ms（执行确实发生、历史结果表有耗时与数据），属状态栏取流程耗时来源的问题，未查；不影响出图与结果。

回归入口：`tests/SunEyeVision.PlatformRoundtripHarness`（`--role server --port 5556` + `--role client`），当前 42 项断言、failures=0。

## 一、分工总表

| 线 | 分支 / 工作区 | 负责范围 | 不碰的文件 |
|---|---|---|---|
| 菜单/工具栏线（本对话） | `main` + `D:/MyWork/SunEyeVision_V2-dev-refactor`（集成时用） | 菜单栏、工具栏、标题栏、设置窗口弹页、三个未迁子系统、共享层、集成验收 | `tools/**`、`modules/**` 里的工具实现（除菜单接线所需的最小改动） |
| 工具线 A | `refactor/layer-restructure`（`D:/MyWork/SunEyeVision_V2-dev-refactor`） | 定位/测量/标定/计算/识别类工具 | 菜单/工具栏文件、共享层 Core/公共控件 |
| 工具线 B | `feature/parallel-dev`（`D:/MyWork/SunEyeVision_V2-dev-parallel`） | 图像处理/检测/颜色/生成/拆分/全局/采集类工具（逻辑整类已于 2026-12-08 交 A 线） | 同上 |

共享层（`framework/**`、`controls/SunEyeVision.Controls.Wpf/**` 公共控件、`host/SunEyeVision/SunEyeVision.csproj`、`SunEyeVision.slnx`、`Directory.Build.*`）**只有菜单/工具栏线改**；工具线需要新能力时提清单，由本线批量实现并回归，避免三线同时改 Core 产生冲突。
**2026-12-08 例外（用户批准）**：逻辑工具所需参数页控件在 `framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/`、
控件模板 `paramusercontroldatatemplate.xaml`（只追加新键）、模块路径注册表（只追加 2 行）由 A 线自行迁移；
`framework/SunEyeVision.Core/**`、`host` csproj、`slnx`、`Directory.Build.*`、语言资源仍禁改。

**2026-12-08 用户授权（本线，适用于 A 区及本线在办包）**：
1. **控件本线自迁**：本线需要的参数页控件由本线在 `ParamTab` 新增类，`paramusercontroldatatemplate.xaml` 只追加新键、不改既有块；
   与 A 线的碰撞规则相同（各写各文件、后合并方解决冲突）。`framework/SunEyeVision.Core/**`、`host` csproj、`slnx`、
   `Directory.Build.*`、语言资源仍为禁区。
2. **注册表可写**：`host/SunEyeVision/ModulePathGenerate.txt` 可追加本线在办模块行（只追加、不改既有行）。
3. **相机 SDK 等相机线**：`ImageCollectModu`/`ImageCollectDalsaModu`/`ImageCollectHikModu`/`ImageCollectIKModu`/
   `SCGlobalCameraModule`/`ImageAcquisitionModule` 的 SDK 适配（Dalsa/Hik/IK/通用采集）等相机线交付后再接；
   这 6 张卡在此之前不动（不是缺证据，是缺相机层能力）。

## 二、工具线分派（现行口径见顶部「工具任务总表」）

- 原厂工具箱可交付 **161** 包（带 `ToolItemInfo.xml`），本方已交付 **63** 包，剩余 **98** 包（2026-12-08 逐包实测；`SaveImage` 计入已交付后剩余由 99 改为 98）。
- 分线现状：A 线在办 24（`T12`–`T35`，测量/定位 5 + 逻辑整类 19）；本线待开工 7（`T01`–`T11` 去掉已交付的 `T09`/`T01`/`T02`/`T11`），
  其中 `T03`–`T08` 六张等相机线，**当前本线可做 1 张：`T10`（光源）**；
  未派工 39（Calculation 8 + Calibration 10 + Location 17 + Recognition 4）；零端口系统包待定 7（`T54`–`T60`）；
  排除 3（`T82`–`T84`）；阻塞 13（`T85`–`T97`）；通信归属待定 5（`T98`–`T102`）。
- 2026-12-08 用户决定：逻辑工具整类交 A 线并放开 A 线共享层；本线**不再接逻辑工具卡**，也不再为 A 线补控件。

单工具交付口径（平台已提供，工具只需声明 + 实现）：

1. `modules/<分类>/<工具>/`：`ToolItemInfo.xml`、`<工具>.xml`、`<工具>Algorithm.xml`、`<工具>AlgorithmTab.xml`、`<工具>Display.xml`、图标；
2. `tools/SunEyeVision.Tool.<工具>/`：模块类（`ExecuteModule` 读输入端口 → 算 → `PublishOutputValue`）、参数页（`Parameter` 模板驱动）；
3. 参数读写走 `ParamValues`（= 引擎参数表），结果发布走 `PublishOutputValue`，连接/订阅/执行/保存都走平台入口，不自造状态；
4. 算法用 HALCON，不复制原厂 DLL。

工具线不再重复造：模块创建、参数存取、结果缓存、方案持久化、IO/订阅、图像槽位。这些已在平台层，`5_check_consumers.py` 会挡住绕过（锚 A 失败即退出码 1）。

## 三、菜单/工具栏线的工作顺序

1. **菜单自身能力补齐**（不依赖子系统）：最近方案子菜单 `GetRecentlySolutions` 未注册、工具栏图标/启用条件逐项与原厂 `menuitems.xml`（422 行）核对；本项先做。—— **未开始**
2. **查找表工具 `ModuleParamTool.exe`（52 KB）**：菜单 `OpenModuleParamTool`，按原厂窗口 1:1 迁，接线后去掉占位提示。—— **代码已完成**（`SunEyeVision.ModuleParamTool` + `WpfCustomPlot`，占位已删），实机菜单点击待人工验收（Popup 不被辅助功能暴露）。
3. **标定引导 `VM.CalibGuide.dll`（240 KB）**：菜单 `CreateCalibGuide`，`CalibHelper`/`CalibrationGuideData`/`IGuidePage` 已迁；本次迁入 17 类 + 6 XAML + 17 PNG + 六个 `.prc` 模板并接线。—— **代码已完成**，标定执行链等工具线 A 的 Calibration 工具。
4. **前端设计器 `FrontendUI.Design.dll`（2.98 MB）**：菜单 `EditFrontendUI`，量级最大。—— **底层 6 件已完成；卡在第三方 WpfDesign 定制版**，下一步先迁 3rdLib 三件套。

三个入口在迁完前保留显式占位提示，不得静默成功。

## 四、合并与验收节奏

- 工具线：每批（同分类 3–5 个工具）自测通过、`host Release 0 错误` 后合并到 `main`；合并前先 `git merge main` 追平基线。
- 菜单/工具栏线：负责 `4_check_coverage.py`、`5_check_consumers.py`、`6_map_state.py` 三个守卫通过，以及合并后的集成构建。
- 三方合并冲突口径：**取更接近原厂的实现**；两边都是原厂等价实现时保留功能并集，共享层以本线为准。
- 台账：`docs/05-框架架构/2026/12/06/服务端与SDK导出能力台账-554项-20261206-095038.html`（批次进展）、`消费侧自造接缝清理台账-20261206-100138.html`（接缝）、`docs/07-工具逆向/native/consumer-matrix.tsv`（消费方矩阵）。

## 五、基线现状（截至 `bdcbe32c1`）

已闭口（代码 + 构建验证）：

- 平台 SDK 入口：`245 项 / 缺 0 / 待核 0 / 部分 0 / 实现 223 / 等价 56`，`4_check_coverage.py` PASS。
- 服务端导出台账：242 项无「缺」；21 项「待核」全部是工具层原生契约（`VM_M_*`），随工具迁移销账。
- 消费侧自造接缝批 1–3：执行历史删除；工具箱建模块改走 `ISevModuleSet.AddModuleByName`；静态存储判定不合并（`state-readwrite-map.tsv`）。
- 多分支合流：并行分支的全局变量/相机/通信模块分支与 `ProcedureComm` 并存；二进制参数钩子按主分支单参收敛；全局变量创建收敛到 `EnsureGlobalVariableModule`，`GetOrCreate` 已删除。
- 三个守卫脚本：`4_check_coverage.py`、`5_check_consumers.py`（锚 A 内部符号 / 锚 B 家族调用点）、`6_map_state.py`。
- **菜单三项已落地两项**：
  - 查找表工具 `OpenModuleParamTool`：`controls/SunEyeVision.ModuleParamTool`（16 类）+ `SunEyeVision.WpfCustomPlot`（42 类）+ 原厂 `RelatioData.xaml`，按原厂入口接线（单实例 + 权限 + `Show()`）。
  - 标定引导 `CreateCalibGuide`：`controls/SunEyeVision.CalibGuide`（17 类 + 4 Converter + 6 XAML + 17 PNG）+ `CalibGuideSample` 六个 `.prc` 模板；`CalibHelper` 改按 `SunEyeVision.CalibGuide` 加载，流程画布引导页可用。
- **前端设计器底层 6 件已落地**：`SunEyeVision.Frontend.Interface`（51 文件）、`Frontend.Data`（20 类）、`DesignerModifyDataSource`（29 类）、`Frontend.Resources`（943 资源）、`Frontend.Controls`（149 cs + 76 XAML）、`CommonData`（1 类），各自 Release 0 警告 0 错误。

未闭口：

| 项 | 状态 |
|---|---|
| 前端设计器 `EditFrontendUI` | **第三方依赖阻塞**：原厂 `3rdLib\ICSharpCode` 的 WpfDesign 是定制分支（NuGet 1.0.17 与 8.1.56 都没有 `ScaleConvert`/`SliderValueConvert`）。需先按 1.0.0.0 迁 `WpfDesign` / `.Designer` / `.XamlDom` 三件套，再做 `FrontendUI.WPF`（127 cs + 53 XAML，源码已迁至工作区未提交）与 `FrontendUI.Design`（558 类） |
| 标定执行链 | 向导 UI 已通，`CalibGuideSample` 模板内 `IMVSCalibBoardCalibModu` / `IMVSNImageCalibModu` / `IMVSMapCalibModu` 依赖工具线 A 的 Calibration 工具（HALCON 实现） |
| 子集导出/导入仍写旧 `solution.json` 容器 | 证据阻塞（SDK 载荷内部形态） |
| 绑定表仍用 `SolutionFile/ModuleBindings` 条目 | 证据阻塞（每条 404 字节字段布局） |
| 模式 2 对象同步 11 条命令两进程往返 | 代码已接完，验证未跑；`RemoteBusinessOperationsEnabled` 保持 false |
| 循环容器 | 按用户决定暂停 |

## 六、分工外的约束

- 三个工具入口迁移前保留显式占位，不得静默成功；迁移按原厂窗口 1:1，不做简化版。
- 工具线不复制原厂 DLL；算法用 HALCON。
- 提交信息用中文 Conventional Commits，经 UTF-8 文件 `git commit -F` 提交。

## 七、工具线 A 进展（2026-12-06）

### 当前任务列表（rule-025，2026-12-06 晚固化；此后每步在此回填，用户统一验收）

| 编号 | 任务 | 状态 | 验收口径 |
|---|---|---|---|
| T1 | 冻结 LineFind 基线 | ✅ 已完成（`215cb8485`/`8adb2bf79`） | 构建 0 错误 + 提交后无脏文件 |
| T2 | 大文件反编译取证流水线 | ✅ 已完成（`40a1f941a`） | default-param-roi-chain.tsv + README 分片规则 |
| T3 | 直线查找默认 ROI 公式 | ✅ 已关闭（`550c9b55b`） | linefind-fresh.sol 实测公式对齐；异尺寸 fWidth 待验（§19） |
| T4 | 托管层逐类型审计 | ✅ 已完成（`a65cfa07f`） | 三组目录 78 行审计表；XmlUI 2 件功能缺口登记待迁 |
| T5 | 原生服务默认参数链迁 C# | ✅ 已完成（`04e65bca5`/`5ccd0ca16`） | 全链伪代码行号级核对 |
| T6 | 服务端/通信形态迁 C# | ✅ 已完成（`aa9fd8e9c`。**模式 2 两进程往返 16/16 全部 OK，服务端执行正常=True**：1010/1020×3/1018/1005/1011/1038/1039/1003/1012/1034/1004/1026/1084 全通过，1003 由服务端 `ExecuteProcedure` 真实跑通 ImageSource→Binarization。落地：①服务端对象图（1020/1019 用 `SevSolution.CreateProcedure/CreateModule` 按同 ID 建流程/模块，本地 mode-0 路径未动）；②1016 参数读写命令（Set/Get，证据 case 0x3f8）；③订阅端口名按原厂叶子名口径。剩余通信命令移交 **T10d** 承接） | 两进程往返测试台 tests/SunEyeVision.PlatformRoundtripHarness（failures=0） |
| T7 | 宿主 UI（菜单补齐 + 前端设计器） | ✅ 已完成（已落地部分销账：WpfDesign 三件套 Release 0 错误已登记 slnx `65a6af48b`；`SunEyeVision.PropertyGrid`（96 类 + 24 XAML，原厂 HandyControl 定制分叉）Release 0 错误已登记 slnx `3001039bf`；T8a slnx 缺口 5 工程同批销账。前端设计器剩余按用户 2026-12-06 晚决定**挂起**，移交 T7a/T7b 两卡承载——恢复顺序：迁 FrontendUI.Design（原件 `Resource` ≡ `FrontendUI.Design.Common.CommonResource` 已取证）→ 挂回 FrontendUI.Wpf → `EditFrontendUI` 接线 → 最近方案子菜单） | 已落地工程 Release 0 错误；挂起恢复口径见 T7a/T7b |
| T7a | FrontendUI.Wpf 源码接入 | ⏸ 挂起（源码已机械改名入库 `3001039bf`；编译待 Design 迁移后补，C# 层剩 5 类符号缺口已定位） | 挂回 slnx 后 Release 0 错误 |
| T7b | FrontendUI.Design 接入 + EditFrontendUI 入口接线 | ⏸ 挂起（用户 2026-12-06 晚决定往后放） | Design/Wpf 两工程 Release 0 错误 + 入口实测 |
| T8a | 工具批量——已接入 8 工具复核 | ✅ 已完成（复核清单 `工具接入复核清单-20261206-170000.html`：8 构建 0 错误、部署齐备；slnx 缺口已销账：LineFind/CircleFind/PixelCountVA/MedianLineFind + GlobalVariableModule 已登记 slnx，5 工程 Release 0 错误 `3001039bf`） | 构建/部署/声明包对照 |
| T8b | 工具批量——中点线/椭圆/峰值查找迁移 | ⏸ 挂起（MedianLineFind 代码已完成并入复核；EllipseFind/PeakFind 反编译源已备 `artifacts/tmp/decomp-*`） | 每工具五件套闭环 + 差异清单 |
| T8c | 工具批量——矩形查找/卡尺/Blob 查找 | ⏸ 挂起（Caliper 43KB/Blob 45KB 参数源件已定位） | 同上 |
| T8d | 工具批量——其余 ~150 包 | ⏸ 挂起（工具统一测试完成后分配） | 同上 |
| T9 | 集成验收与文档收口 | ⏳ 待开始（T10 全部批次后收口） | 三类守卫脚本 + 准入全量构建 + 终态表 |
| T10a | ModuleFrame ROI 消息统一入口迁移 | 🔄 进行中（取证已落盘 `94a0e9117`：RoiType 映射 01644 / ROI XML 写出 01639 / 二进制解析 01649 / 屏蔽区解析 01650，见 §九） | 构建 0 错误 + LineFind 验收 §13 G3 销账 + 三守卫 PASS |
| T10b | image/chunk 结果结构族包装 | ⏳ 待开始 | 构建 + 图像端口渲染链实测 |
| T10c | 托管平台外围逐个审计与补迁 | ⏳ 待开始（VM.Core 创建链、Framework.Container/ModuleControl、~50 支撑件先出审计表） | 审计表 0 未决 + 构建 |
| T10d | 通信尾巴接通（1017 界面参数/二进制参数共享内存/删除侧镜像） | ⏳ 待开始（服务端 case 0x3f9–0x3fd 已定位，客户端格式串已取 `WriteString-%d#%d`+`[%s@%d]`） | 往返测试台全命令 OK + failures=0 |

**优先级调整（用户 2026-12-06）**：主线改为**原厂框架服务迁移**；工具只是验收和测试载体，当前工具测试完成后再分配工具迁移（T8b/c/d 挂起）。

**优先级再调整（用户 2026-12-06 晚）**：前端设计器（运行界面设计，T7 剩余）**往后放**；先完成主界面「流程/节点/工具」相关架构能力，保证工具可以并行开发。T6/T7/T8a 已按此收口销账。

**完整补迁决定（用户 2026-12-06 深挖后）**：ModuleFrame 两块未迁实质（ROI 统一入口、image/chunk 结果结构族）+ 托管外围审计 + 通信尾巴 = **T10a→T10b→T10c→T10d 批次全部补迁**，T9 收口，批次间不做逐批人工验收，完成后统一测试。

**统一验收约定（用户 2026-12-06）**：批次间不再逐批等人工验收，任务全部完成后统一验收。

直线查找 `LineFind` 已完成 S1–S7 与 2026-12-06 默认 ROI 基线冻结（构建 + 静态验证，待人工实机）：

- 声明包 `modules/Location/LineFind/`（5 XML + `Librarys.Config` + 3 图标，端口/参数/参数页/显示全量沿用原厂）。
- 工程 `tools/SunEyeVision.Tool.LineFind/`（`LineFindCs.dll`），参数读取走 `Params`，结果走 `PublishOutputValue`，ROI 解析 `RoiLineCaliper`，算法 HALCON 卡尺 + `fit_line_contour_xld`。
- 宿主 `Release` 构建 0 错误；部署在 `artifacts/Release/SunEyeVision/Module(sp)/x64/Location/LineFind/`。
- 证据与差异清单：`docs/collaboration/acceptance/直线查找-原厂取证与开工预检-20261206-112100.html`。
- **默认 ROI 基线**：参数 ROI 名按原厂为 `LineCaliper`；创建后无保存值时由 `RoiManager.SetDefaultRoi()` 写入创建默认线卡尺。**公式已定（2026-12-06 下午决定性取证）**：原厂全新方案+全新节点不绘制即保存（`linefind-fresh.sol`）内 `RoiType` 二进制实测 `fStartX=0.25/fStartY=0.5/fEndX=0.75/fEndY=0.5/fWidth=0.00390625(=5/1280)/fHeight=0.15/fAngle=0/nNum=20`——水平线 (0.25W,0.5H)→(0.75W,0.5H)，宽 5px 归一化、高 0.15、数量 20；本方 `WriteDefaultLineCaliperRoi` 已对齐，PlatformSDKCS Release 0 警告 0 错误。用户此前提供的 293.36 系数值经实机对照（vm-comm2.sol）重新定性为手工绘制值。fWidth 异尺寸按 5px/图宽推断，待异尺寸方案验证（验收 §19）。
- **T1 构建**：`PlatformSDKCS` 0 警告 0 错误；`LineFind` 0 错误，1 条既有 `GlobalScript` SYSLIB0037 警告（与本工具无关）。
- **待菜单/工具栏线**：`SunEyeVision.slnx` 增加 `tools/SunEyeVision.Tool.LineFind/SunEyeVision.Tool.LineFind.csproj`；可选补框架 ROI 读取/线卡尺默认写入入口（证据文档 §13 G1–G3）。
- **未实现**：位置修正（Fixture*）、屏蔽区（`InputBlindPolygonString`/`ExternRoiType` 非空）连接即抛异常；不做静默降级。
- **人工验收**：删除旧节点、重新拖入；确认默认直线卡尺、参数页默认值、不绘制执行显示检测区域、保存重开正常；不把上述记作已通过。
- **T2 证据索引**：`docs/07-工具逆向/native/default-param-roi-chain.tsv` 已固化默认参数与 ROI 链分片证据；`native/README.md` 增加大文件反编译硬约束。
- **T4 起步审计**：`docs/05-框架架构/2026/12/06/托管层ROI关键件审计-20261206-131500.tsv` 已记录 32 件 ROI/参数页/绑定链关键迁移件；28 件为命名中立化或局部逐行一致，`RoiManager` / `NativeMethods.IMVS_SetDefaultParamList` / `SevModule` 登记为本方 seam 或扩展。已覆盖默认算法参数链 `ResetParam → ModuleManager.SetDefaultParamList → ServerSDKAPI → NativeMethods → TryResetModuleParams`，以及订阅绑定链 `BindingObj / Get·SetModuleParamBindOperation / NameValueItem / SubParamRoot / SevParamSubManager`。
- **T5 进展**：默认参数链核对全部完成。SDK 侧 `IMVS_SetDefaultParamList` 只发命令，会话/句柄缺失返回 `0xE0000006`；服务端 `VM_M_ResetModuleNodeAlgParam → 0x1800582b0 → GetDefaultAlgConfigFromXmlFile(256项上限) → SetModuleParam(逐项写、单项失败继续、返回最后错误码)` 全链有伪代码行号。已证实模块创建族不经过重置链，创建默认值来自模块自身初始化。`TryResetModuleParams` 按 Algorithm.xml 逐项回填+逐项通知，错误码差异（本方 seam `ParamNotExist=-0x1ffffffF` vs 原厂 `0xE0000006`）已登记为不同源失败模式，不套用原码。Core Release 构建通过。
- **T3 公式排查（2026-12-06 续）**：已排除三条来源——①手绘公式（`LineCaliperROI.cs:241-254`，Num=6/Width=5/图宽/Height=距离/21，与实机默认 Num=20、Height=77.09px 不匹配，且本方该控件与 `BaseControls` 版原件 504/504 行仅命名差异）；②托管 UI/数据层（`LineCaliperROIStack` 225B 无默认、`LineCaliperROIModel`/`NormalizedLineCaliperROIModel` 无默认、托管层全库无 `ResetDefaultRoi` 调用方）；③ModuleFrame 保存路径（`WriteROIXml` 读 `DrawImageSize` 是解析已有二进制，非生成）。剩余候选：原生模块创建/Init 链按 `DrawImageSize` 比例计算（此前仅常数扫描，未排除计算式）、客户端创建时 `SetBinayData` 写入点。详见 `default-param-roi-chain.tsv` 末 5 行。
- **T4 审计补充**：新增 `LineCaliperROI.cs` 审计行（迁移源为 `BaseControls` 版原件；legacy 下另有 `MVDSDK.VMBaseControls` 版另一代实现，两份原件间差 336 行，未混用）。
- **T3 实机对照（2026-12-06 下午）**：agent-desktop 驱动原厂 VM4.4 打开 vm-comm2.sol 实测。①用户提供的"原厂默认"数值（起点X 293.36 等）实为该方案"22直线查找1"节点的**已保存 ROI**（截图 `artifacts/tmp/vmprobe-ui16.png`），无法区分"创建默认"与"用户当时绘制"；②原厂 LineFind 参数页为 Single 模式直接数值字段 + 可折叠 ROI 参数区，非 ROI 列表条目式；③新建节点实验受阻（工具面板/菜单物理点击不生效），VM 已正常退出、vm-comm2.sol 未修改。**待用户手工配合**：原厂新建方案 → 拖入直线查找、不绘制 → 保存到指定路径 → 本方解包读 RoiType XML 一次性定默认几何与写入时机。证据见 `default-param-roi-chain.tsv` 末 4 行。
- **T3 已关闭（2026-12-06 晚）**：用户手工保存 `D:\MyWork\SunEyeVision_V2\.testdata\linefind-fresh.sol`（全新方案+全新 LineFind 不绘制），解包实测 `MoudleFrame` 内 `RoiType` 二进制 34 字节——原厂创建默认 = 水平线 (0.25W,0.5H)→(0.75W,0.5H)，fWidth=0.00390625(=5/1280)、fHeight=0.15、fAngle=0、nNum=20。本方 `WriteDefaultLineCaliperRoi` 已按公式改写（比例式，任意尺寸成立）并构建通过；293.36 系列重新定性为 vm-comm2 手绘值。遗留：fWidth 异尺寸按 5px/图宽推断（已登记验收 §19）。
- **T4 全量机械审计完成（2026-12-06 晚）**：三组目录全量对比，结论汇总在审计表末 4 行——①XmlParser.ParamTab 315/314 全部命名中立化（含 5 件 Hik/Vm 改名对应 + 1 件本方 LocalImageList 待确认来源）；②Core 126/113：97 件命名一致 + SevIO 诊断属性扩展 + 4 件本方扩展（SevModule/SevSolution/SevModuleSet/SevProcedure）+ 13 件本方架构件；③XmlUI 129/130：119 件命名/伪影 + 2 件 .NET10 CollectionViewSource 本方适配 + **2 件功能缺口（导出算法子功能未接线：ExportAlgorithmUtil 缺 EXP_GetErrorMsg 原生错误通道、ExportAlgorithmWindow 缺注册表读取，合计 -196 行，登记待迁）**。审计表共 78 行。
- **T6 第一批取证（2026-12-06 晚）**：①`SM_SetDefaultParamList` 命令号 `0x419` 定位到服务端 `PlatformManager/02119_180602df0.c:7901 case 0x419`（三重守卫错误码 -0x1ffffff3/-0x1ffffff2/-0x1ffffcd7 后经服务定位器委派）；②`PF_CreateHandle` @ `0x1806165e0` 端口语义取证入库（回环 127.0.0.1、默认 0x15B4=5556、type=2 从 +0xc96c 取端口）；③通信语料盘点：SMQComm 919 全量已入库、scommunication 448/524、ModuleProxy 8154 与 Ghidra→C# 转写语料在 `.testdata/rea/`（转写语料仅检索用）。证据见 `docs/07-工具逆向/native/comm-commands.tsv`。**本工作树不启动程序**：模式 2 十一条命令两进程往返验证（`RemoteBusinessOperationsEnabled`）留人工/授权后执行。
- **T8 首批（2026-12-06）**：圆查找 `CircleFind` 已迁移（原厂 `Location/IMVSCircleFindModu`）——声明包 `modules/Location/CircleFind/`（5 XML + 图标，令牌改名验证无残留）；工具工程 `tools/SunEyeVision.Tool.CircleFind/`（`CircleFindCs.dll`，端口/参数/参数页/显示逐字沿用原厂声明）；算法 HALCON 适配（圆/弧卡尺排布 → measure_pos → fit_circle_contour_xld → 判据；全屏/矩形走初定位重建链）。Release 构建 0 错误，部署到 `artifacts/.../Location/CircleFind/`。证据与差异清单：`docs/collaboration/acceptance/圆查找-迁移取证与差异清单-20261206-153000.html`。**用户决定（2026-12-06）：算法层参数语义按 HALCON 适配，不强求与原厂自研算法逐值一致；框架能力（端口/生命周期/ROI/参数页结构）保持原厂形态**。未确认项 4 条已登记（归一化口径/初定位映射/ModuStatus 方向/亚像素细节），待实机对照。人工验收同 LineFind 五步。
- **T8 第二批（2026-12-06）**：像素统计 `PixelCountVA` 已迁移（原厂 `Measurement/IMVSPixelCountModuVA`；同名无 VA 包原厂隐藏不迁）——声明包 + `PixelCountVACs.dll` 运行链（矩形/环/扇形区域、阈值范围逐条统计、0/255 掩膜输出、数量/比率判据）；**参数页控件首次随工具迁移**：`PixelModuRangeConfigList/Item` 入 XmlParser、`RangeConfigListPanel` 入 XmlUi、数据模板注册，阈值范围列表可增删（上限 32）。XmlParser/XmlUi/PixelCountVA 三工程 Release 0 错误。差异清单：`docs/collaboration/acceptance/像素统计-迁移取证与差异清单-20261206-163000.html`。未确认项 4 条（0 范围行为/扇形类型码/彩色口径/ProgressMask）。slnx 登记待菜单线。



## 八、图形渲染差异取证（2026-12-06 晚，用户场景：选节点→开调试窗→关→切换节点→运行→渲染差异大）

能力归属层（已逐行 diff 对照原厂 legacy/docs/07-工具逆向/decompiled/WpfControls/VMControls.WPF/）：

| 层 | 文件 | 判定 |
|---|---|---|
| 调试窗口 | ModuleResultView.xaml.cs（255 行差异）/ .xaml（22 行） | 全部为机械改名，逻辑同构 |
| 渲染控件 | ImageView.xaml.cs | 0 差异 |
| 关窗/切换/运行刷新 | Unloaded、DoSourceChanged、ActiveUpdateShapes、结果表 SelectionChanged | 行号级对应，同构 |
| 发布结构 | LineFindModule.PublishResult 端口树 vs 原厂 IMVSLineFindModu.xml | 结构一致 |
| 模块名匹配 | 原厂 "ImageSourceModule" vs 我方 "ImageSource" | 各自内部一致，等价 |

结论：渲染管线（第 1/2 层 UI）同构，渲染输入 = 显示对象 `GetValue(执行次数)` 的结果缓存内容 = **工具层（第 4 层）执行后发布的形状数据**。差异指向工具执行结果的数据内容/口径/时序（已登记候选：圆查找 4 条未确认项）。

待办：实机对照（agent-desktop 驱动我方与原厂 VM 4.4 同图同序列），锁定具体工具的哪个端口形状差异后，反编译该原生模块 dll 的结果构造函数逐项对齐。

### 八（续）：差异根因层定位（2026-12-06 深挖）

数据模型层同构再证：XmlParser `Object.cs` 与原厂 163 行差异全为改名 + 1 条我方诊断日志；
Feature 推送链（WeakEventManager→IO_ValueChanged→FeatureNotifyValueChanged→ValueStore）同构。

**唯一结构分叉 = 结果成型链（用户盘点的第 2/3 层"建了名字没迁实质"落点）**：

- 原厂：原生模块结果 → 服务端组装为 `IMVS_MODULE_*_VALUE_EX` 结构族（图像走 chunk/共享内存）→ SDK 送达客户端 Feature → ValueStore；
- 我方：工具 HALCON 直接发布裸值（double[]/ImageData），`NormalizePortValues`（SevModule.cs:4117）只包装 string/byte 两种结构，image/chunk/int/float/list 未包装；
- 证据：Object.cs `FillImageValue` 只认 `IMVS_MODULE_CHUNK_VALUE_EX_Data`，我方靠 `obj is ImageData` 兜底分支（带"图像值未命中"诊断日志，我方自留）；`SunEyeVision.ModuleFrame` 仅 4 个上报接缝类，无 RoiType/WriteROIXml/AnalyzeMultipleROIMsg 实质。

影响面：期望原厂结果结构的组装分支（图像 chunk、PixelInfo、位置修正、多值列表）在裸值下判定失败 → 渲染缺项/降级；用户序列（关调试窗→切换节点→运行）重新订阅 + 执行计数错位时裸值路径更易取空。

治本方向（对齐第 3 层）：取证 ModuleFrame.dll 结果打包函数族 → 在 PublishOutputValue/NormalizePortValues 按端口 TypeName 补全原厂结构族包装（或确立 ImageData 直写约定并同步消费点全部判定），一次成片，不逐点打补丁。

## 九、完整迁移批次（用户 2026-12-06：全部补迁，统一测试）

### T10a 取证（ModuleFrame ROI 统一入口，本地证据树，无需 REA）

| 能力 | 证据 | 要点 |
|---|---|---|
| RoiType 映射 | `ModuleFrame/01644_18008bd00:17-53` | 1=image、2=box、3=annulus、4=polygon、5=linecaliper、6=circlecaliper、10=sectorcaliper、11=matrixcircle、0x80=multiple；default 不写 |
| ROI XML 写出 | `ModuleFrame/01639_180088290:700-1076` | tinyxml2 建 `<RoiType>` 元素 + 0x200 标志位 + 节点链表（链归并 FUN_180103050） |
| ROI 二进制解析 | `ModuleFrame/01649_18008c540:141-378` | 每项 1B type + 1B 标志 + 载荷：box 载荷 0x14、annulus 0x18、linecaliper 0x20；image 无载荷走默认值组；错误码 `0xE0000514` |
| 屏蔽区解析 | `ModuleFrame/01650_18008cec0:31-112` | 每项 `\x04` + 2B + 4B count(≤0x20) + count×8B 坐标；最多 7 项 |
| 多 ROI 上限 | README:77 | 上限 `0x3f` |

实施设计（落在 `framework/SunEyeVision.ModuleFrame`）：`SevRoiTypeMap`（01644 表）→ `SevRoiXmlCodec`（01639 读写）→ `SevRoiBinaryCodec`（01649 布局/默认值/错误码）→ `SevBlindAreaCodec`（01650）；消费点（RoiManager/ROISelecter/工具 ROIXml 处）统一改接，不停留双路径。

### T10a 实施完成（2026-12-06，`45bf50a90`）

- `PlatformSDKCS/SevRoiCodec`：01649/01650/01648 行号级证据的多条流式编解码 + 屏蔽区编解码；
  `RoiType` 枚举补 MATRIXCIRCLE/MULTIPLE（01644）。
- `RoiManager` 补读方向统一入口（TryReadRoiBinary/GetRoiEntries/TryGetRoiEntry/GetBlindAreas）。
- 5 工具私有 ToStructure 副本删除，统一改调 SevRoiCodec（消双路径）。
- 验证：PlatformSDKCS + 5 工具 Release 0 错误；三守卫 PASS（exit 0）。**G3（框架统一 ROI 读写入口）闭口**。
- 登记缺口：屏蔽区在算法内的消费语义（region difference 等）依赖原厂模块 native dll
  （IMVSLineFindModu/IMVSCircleFindModu）反编译——证据树未覆盖，`NotSupportedException`
  保留不静默；待补证后接工具算法。
- 01639（CGenSolutionDesc::WriteROIXml 的 XML 侧）与 01644 字符串映射暂不迁：我方方案为
  JSON 格式，XML 侧无当前消费者，随原厂 .sol 互操作需求另批（YAGNI 登记）。

### T10 批次进展（2026-12-06 深夜）

| 批 | 状态 | 证据/提交 |
|---|---|---|
| T10a ModuleFrame ROI 统一入口 | ✅ 完成 | `45bf50a90`+`887c09c72`；SevRoiCodec（01649/01650/01648 行号级）；5 工具改接；G3 闭口；屏蔽区算法消费待原厂模块 native 反编译补证 |
| T10b image/chunk 结果结构族 | ✅ 完成 | `78076b14d`；证据链闭环（int/float/double 原厂裸数组；image 直写契约固化 + 未知类型报错优先）；往返 17 OK/failures=0 |
| T10c 托管外围逐件审计 | ✅ 完成 | `c9a434d65`；58 行审计表覆盖 74 工程，无新增「借名字没迁实质」件 |
| T10d 通信尾巴 | 🔄 进行中 | **删除侧镜像已落地**（`72f8df92b`：DeleteNode 同步 SevSolution.DeleteModule；往返 19 OK/failures=0，服务端日志实锤对象图登记→对称删除）。**1017 界面参数**：命令号/服务端分派（02119:3773）/处理函数（02166）/客户端日志格式串已取证，缺帧 payload 定位字段证据——REA 对 iMVS-6000PlatformSDK.dll（13MB）分析后台进行中，FUN_1806318f0（PF_SetBinaryData 客户端侧）伪代码待拉取落盘。**二进制参数 05820/05822/05823**：依赖 C4 共享内存通道，维持登记 |

### T10d 定性修正（2026-12-06 深夜，用户指出原生层已全部 C# 化）

**原生层对外入口已全部 C# 承接**：NativeMethods 245 入口 / 缺 0 / 待核 0（223 实现 + 56 等价），
守卫 4_check_coverage PASS。不存在「原生层未迁」的能力缺口；GdiPlus 嗅探等内部函数不属于对外入口。

**T10d 剩余两件的真实定位 = 两进程远程形态专用报文，单进程形态不需要**：

| 项 | 实测语义（本轮取证，`.testdata/rea/imvs6000-pseudocode/04994_1806318f0`） |
|---|---|
| 二进制参数写入 | `CClientManager::PF_SetBinaryData`（04994）→ 类型码 1=WriteString/2=WriteInt/3=WriteFloat/4=WriteBytes，非法类型 0xE0000001；命令名 `Write<类型>-<id>#<len>` 写入 `IMVS_SET_BINARY_DATA_INFO.strName`，数据指针/长度走 +0x100/+0x108 → `CServerManager::SM_SetBinaryData`（FUN_18066f150:10ec）→ **TCP 命令 0xbd2(3026)**，payload `"%u\t%s"`（模块ID\t参数名签名），前置断言模块 ID < 0x80000000（-0x1fffffff）→ 服务端 `PF_M_SetBinaryData`（02972:56）分派 0xbd2 → FUN_1805f62e0 |
| 删除侧镜像 | ✅ 已落地（72f8df92b） |

结论：单进程形态（当前产品形态）功能链完整；0xbd2/2 进制参数报文属两进程形态完整性，
**不阻塞单进程产品与工具并行开发**。是否投入两进程形态按用户决定；如投入，证据已齐，
剩余仅 FUN_1805f62e0（227 行）内部语义与共享内存（C4）通道。

### T10d 完成（2026-12-06，`8d97d71c9`）

两进程形态二进制参数读/写全通：
- 3026 写入（原厂 0xbd2：04994→FUN_18066f150:10ec→02972:56→FUN_1805f62e0）、
  3027 读取（原厂 0xbd3：05822:0x377）。
- 关键修复：客户端读循环「宏号>=2000 即推送」误判（3026/3027 > 阈值 → 应答被丢弃导致超时），
  改为按「宏号==在等命令号」精确匹配。
- 测试台：3026/3027 用例 + Log 落盘 + 服务端完成标记只认新增内容。往返 21 OK/failures=0，
  读回 22/22 字节逐字节一致。
- 数据形态适配：原厂数据经请求槽+VM_PROXY_RecvServerCommand 转发模块代理；本产品模块在
  服务端进程内，数据 base64 随帧直达（前两段与分隔符保持原厂口径），已在代码注释登记。

## 十、T9 收口：终态表与统一人工验收清单（2026-12-06）

### 任务终态

| 编号 | 任务 | 终态 | 关键提交 / 验证 |
|---|---|---|---|
| T1–T5 | 直线查找基线、取证流水线、默认 ROI/参数链、托管层审计 | ✅ 已完成 | T3 公式实测对齐（linefind-fresh.sol）；T4 78 行审计表；T5 全链伪代码行号级 |
| T6 | 服务端/通信形态（主体） | ✅ 已完成 | aa9fd8e9c；16/16 往返，服务端 ExecuteProcedure 真实执行 |
| T7 | 宿主 UI（WpfDesign 三件套 + PropertyGrid） | ✅ 已完成 | 65a6af48b / 3001039bf；Release 0 错误 |
| T7a/T7b | 前端设计器（FrontendUI.Wpf / Design + 入口） | ⏸ 挂起（按用户决定） | 源码保存点 3001039bf；恢复顺序已登记 |
| T8a | 工具批量——8 工具接入复核 | ✅ 已完成 | 工具接入复核清单-20261206-170000.html；slnx 缺口销账 |
| T8b–T8d | 其余工具迁移（153 包） | ⏸ 挂起（工具统一测试后分配） | — |
| T10a | ModuleFrame ROI 消息统一入口 | ✅ 已完成 | 45bf50a90/887c09c72；SevRoiCodec；G3 闭口 |
| T10b | image/chunk 结果结构族 | ✅ 已完成 | 78076b14d；直写契约固化；往返 17 OK |
| T10c | 托管外围逐件审计 | ✅ 已完成 | c9a434d65；58 行审计表，74 工程全配对 |
| T10d | 通信尾巴（删除侧 + 3026/3027 二进制参数） | ✅ 已完成 | 72f8df92b / 8d97d71c9；往返 21 OK/failures=0 |
| T9 | 集成验收与文档收口 | 🔄 执行中 | 三守卫 PASS；全量 Release 构建结果见下 |

### 未完成（登记，不冒充完成）

1. 前端设计器（T7a/T7b）：FrontendUI.Design 迁移、Wpf 编译挂回、EditFrontendUI 接线、最近方案子菜单。
2. 工具迁移 8/161（T8b–T8d）：按用户决定待工具统一测试后分配。
3. 屏蔽区算法侧消费：LineFind/CircleFind 对 ExternRoiType 的 NotSupportedException 保留
   （原厂模块 native dll 未反编译，算法内语义无证据）。
4. ExternalCall 三子域（ImageProcess/MvbOCR/PatCreate）：随 OCR/PatCreate 工具批次。
5. 导出代码生成链（CodeCreateBuilder→VM.CodeBuild）：入口显式提示，未迁。

### 未验证（须人工/实机确认，不得记作通过）

1. 渲染差异实机对照：按用户序列（选节点→开调试窗→关→切换节点→运行）我方与原厂 VM4.4 同图对照。
2. 已迁 8 工具参数页/结果页/算法在真实方案中的表现（含 LineFind 新默认卡尺：删除旧节点重拖后验证）。
3. 圆查找 4 条未确认项（归一化口径/初定位映射/ModuStatus 方向/亚像素细节）。
4. 两进程形态在真实双机/双进程部署下的表现（本地回环 harness 已通，非真实部署）。
5. 设计时渲染（VS 设计器）与主题外观核验。

### 统一人工验收清单（供用户执行）

| # | 场景 | 预期 |
|---|---|---|
| 1 | 新建方案 → 拖直线查找 → 不绘制直接保存 → 重开 | 默认直线卡尺 (0.25W,0.5H)→(0.75W,0.5H)，参数页显示卡尺且选中「直线卡尺」 |
| 2 | 图像源 + 二值化 + 直线查找串流程 → 运行 | 结果区显示图像、拟合线、卡尺盒；状态条颜色正确 |
| 3 | 选节点 → 开调试窗 → 关窗 → 切换节点 → 运行 | 图形随节点/执行号刷新，无残留、无空白（本次差异问题的直接回归项） |
| 4 | 保存方案 → 重开 → 检查 ROI/参数/连线 | 全量还原，无参数丢失 |
| 5 | 参数页 ROI 编辑（绘制/切换类型/屏蔽区） | 绘制生效、类型切换正确、屏蔽区不静默失败 |
| 6 | 两进程形态（可选）：服务端起 5556 → 客户端连接 → 建流程/模块 → 写读二进制参数 → 执行 | 与单进程行为一致（harness 21 OK 已覆盖命令层） |

### 审计口径修正（2026-12-06，用户复核后）

此前 T10c 审计表第 52 行与结论中的「宿主壳差异 / 我方自研壳」定性为**误判**，已更正：

- 事实：宿主壳照原厂结构迁移——原厂 HostShell 74 个唯一文件名，我方 65 个，目录/命名一一对应
  （`AccessManager`/`AppMainWindow`/`Project`/`Startup` 均对上），csproj 头注释登记来源。
  此前按「HostShell 35/3916 单算 vs 原厂 78/15545」得出规模差，未把 ExeEntry 对应的
  `host/SunEyeVision`（27 文件）合并，也未逐文件名比对——是口径错误，不是设计差异。
- 未迁 9 件的真实性质四类：①相机族 3 件缺基础（`MvCamCtrl.NET`）；②`ModeSelectionWindow`
  零相机引用、`AccessModuleManager` 依赖全是已迁件——登记过宽/迁移遗漏，**可直接补**；
  ③`EncryptAPI`/`AlgorithmVersion` 小件未核到阻塞；④通信封装 6 件为 nanomsg+TCP→单连接
  长度前缀的有据替代（界面无感，T10d 21 OK）。
- **修正后结论：宿主壳设计与原厂一致，缺的是功能实现，不是「换了一套壳」。**

### 切换节点调试窗数据源对照（2026-12-06，用户截图复核）

现象：选中「1直线查找1」时调试窗显示「图像源1.输出图像」，结果表列为直线查找结果（序号/起点X/Y/终点X/Y/角度/拟合误差）。

| 项 | 原厂 | 我方 | 判定 |
|---|---|---|---|
| 图像候选来源 | 同流程内「前置模块的输出图像」+「本模块输入图像」，`OutputMask` 排最后（`ModuleDisplayDecorator.cs:1377-1378`） | 同（`SevModuleDisplayDecorator/ModuleDisplayDecorator.cs` 同源，diff 差异为改名+本方诊断日志） | 一致 |
| 显示名格式 | `Owner.Name + "." + GetLang(输出名)` → 「图像源1.输出图像」（`:1388-1392`） | 同（`:1420`） | 一致 |
| 选中图像所属模块非图像源时 | 沿 `GetRelatedImageSourceModule()` 回溯到上游图像源（`:371-372`） | 同（`:392`） | 一致 |
| 「同一模块」判据 | **引用相等**：`VMModule == vmModule`（`:387`） | **身份判等**：ID + 模块类型名（`:394-400`），注释写明因本方同一图像源在装饰器侧与参数侧实例分裂、引用比较恒 false | 语义等价，实现偏离；根源（实例分裂）未修，已注释登记 |
| 结果表列 | 当前模块结果（`ModuleResultView` Decorator 数据源） | 同 | 一致 |

结论：截图现象**符合原厂逻辑**——图像来自上游图像源输出、结果来自当前选中模块，不是切换 bug。

### 结果回填缺陷修复（2026-12-06 深夜，`5cbc9f643`）

现象：先运行、后选中直线查找节点时，右侧结果表与图形空白；原厂同序列选中即显示。

取证与定位（实机日志 + 原厂源码）：
1. 发布链路正常：`PublishOutputValue` 日志「值元素=2」，执行耗时正常；
2. 显示层取数断点：`Object::GetValueList` 记录「取数=0」、`SevIO::GetValue` 记录「值类型=Object[] 值数=0」；
3. 「端口被清空」日志 0 次 → 值未被覆盖，是「值个数」判定恒 0；
4. 根因：`SevIO.isNull` 默认 true，`GetValueCount()` 遇 true 直接返回 0（`VmIO.cs:1004-1015`）。
   原厂在结果回调把值写入 IO 后置 false（`VmSolution.cs:4278`），执行号变化时先清空并置 true
   （`VmSolution.cs:4262-4267`）。本产品迁移了字段与短路判断，**漏了置位点**。
5. 影响：任何「先运行后选中」的回填路径（非订阅路径）都取到 0 个值 → 空白；
   「选中后运行」因走订阅事件直接拿值，不受影响——这解释了两种顺序表现不同。

修复（对齐原厂语义，两处置位）：
- `SevIO.Value` setter：有值 → `isNull=false`，清空 → `isNull=true`；
- `SetValueFromServer` 末尾：`isNull=false`（原厂结果回调等价入口）。

验证：用户按原序列（选图像源 → 运行 → 选直线查找）实测，结果表与图形即时显示，与原厂行为一致。

## 十一、架构决策：完整两进程（用户 2026-12-07 拍板，路线 C）

**决策**：单进程直调形态退役，产品运行形态对齐原厂——UI 客户端 + 引擎服务端两个进程，
全部操作走平台协议（T6/T10d 已通 21+ 条命令与测试台）。

**决策动因**：单进程直调与原厂结果链语义不同构，本轮连续 4 个缺陷
（isNull 置位、结果累积两行、卡尺排布口径、执行号匹配 NG）中 3 个的根因是
「执行与回调同进程交织」——每对齐一个原厂行为都要重造一次等价语义。
治本是消除这个源头，不是继续付利息。

**已有地基**：SevPlatformHost/Client（21 命令）、RemoteBusinessOperationsEnabled
远端分支（建删模块/参数/执行/订阅/二进制参数）、往返测试台（21 OK）、
原厂通信证据（SMQComm/scommunication/nanomsg+TCP）。

**分阶段路线**：
- T11a 服务端进程化：引擎（SevSolution/SevExecutionEngine/工具 Runtime）装入独立进程
  （vServerApp 等价物），主程序启动时拉起；引擎侧持有方案对象图与执行（原厂语义）。
- T11b UI 操作面命令化：盘点 UI 直调引擎的全部调用点，逐个改为协议命令
  （已有命令优先，缺口按原厂命令号补）。
- T11c 结果与图像通道：订阅推送（1011/1012 已有）+ 大数据通道（二进制参数 3026/3027
  base64 已通，图像 chunk 走共享内存或随帧，按性能实测定）。
- T11d 单进程路径退役：RemoteBusinessOperationsEnabled 默认两进程，直调路径保留为
  测试/降级开关；执行号时序全面回归原厂（回调推进）。

**验收**：原厂同构操作序列（建流程/拖工具/连线/改参数/运行/看结果/删节点/保存）全链
两进程跑通，结果表 1 行、float 精度、两层卡尺重合；往返测试台扩展覆盖全部新命令。

### T11a 形态修正（2026-12-07，原厂服务端证据链闭合）

- `vServerApp.exe`（.NET，309KB）只是**托盘守护**：崩溃 dump（DbgHelper）、监视 Windows 服务
  `VisionMasterServer` 状态（ServerConfiguration.ini:ServiceName）、看门狗（KeepAliveTargetPid）、
  唤起主界面——**不含引擎**（vServerApp.decompiled.cs:360-440、539-560）。
- **引擎服务 = Windows 服务 `VisionMasterServer`（C++ PlatformManager.dll）**，
  位于 Applications/Server/（PlatformManager/SMQComm/PCIEMQComm/PlugAuthorization）。
- **ServerConfiguration.ini**（服务配置真源）：ServiceName、**ClientRepAddress=tcp://127.0.0.1:5556**
  （服务端监听）、**PortPoolMin/Max=10000 起**（端口池，REA 见到的 11000 等由此派生）、
  ManageProcedureMaxCount=64、MemoryUseThreshold、PublicFilePath。
- **T11a 落地形态**：宿主形态学原厂（Windows 服务 + ServerConfiguration 等价 ini + 可选托盘守护），
  引擎内核为我方 C#（SevSolution/SevExecutionEngine/工具 Runtime），对外协议与原厂一致
  （TCP 监听 + 命令分发，T6 SevPlatformServer 已建）。
- **端口/地址区分（用户强调）**：我方默认监听端口与端口池与原厂错开
  （默认 15556 / 端口池 15000 起，配置化可改），服务名 SunEyeVisionServer，
  保证与原厂同机共存互不冲突（rule-026 端口中立延伸）。

### T11 实施进展（2026-12-07 凌晨）

| 切片 | 内容 | 提交 | 验证 |
|---|---|---|---|
| 单进程收口 | 卡尺排布 (i+1)/(N+1)、结果累积覆盖、删除清缓存、isNull 归位（4 处真修复 + 清理诊断日志） | 8f55cc052 | 全量 0 错误 |
| T11a 服务端进程化 | host/SunEyeVision.Server（ini 键同构原厂 ServerConfiguration.ini；端口 15556/池 15000 与原厂区分）；装配链=引擎静态构造→mode 1 监听→长驻→DestroyHandleWithServer | e32989f20 | 产品服务端往返 22 OK/failures=0；ExecuteProcedure 207ms 真实执行 |
| T11b 切片 1 | CSevObjectBase 模式判定（RemoteBusiness=1+StartServerByExe=0→mode 2 连服务端）；UI 全局 Run 主链（ExecuteOnce4GlobalScript）远端分支投 1003 | 44f4b3a66 | 构建 0 错误 |
| T11b 切片 2 | SevSolutionMirror 方案镜像同步（1020/1019/1005/1016/3026 全复用 + 本地 ID 回写服务端 ID）；1019 应答补 OK-<节点ID>；模式组合语义修正（1=自起/2=连服务端/0=本地）；测试台按角色拆配置 | 23ac6c780 | 往返 22 OK/failures=0；全量 0 错误 |

登记缺口（rule-023 停手不猜）：原厂 LoadSolution/SaveSolution/连续运行命令号未取得
（SM_LoadSolution 05xxx sprintf 命令号被反编译优化丢失、PF 侧经间接调用）；镜像同步
路线（同机部署）行为目标与原厂一致，不受阻塞。含组方案镜像第一版显式不支持。

下一步：UI 客户端模式实测（app.config 配 RemoteBusiness=1 + 服务端 15556 → 建流程/拖工具/
连线/改参数/执行/结果回推全链）→ 按盘点域推进 B/E/F/G → D 域 ParamExpression。

### T11 完成收口（2026-12-07，统一测试口径：构建成功即成功——用户 2026-12-07 决定）

| 批 | 终态 | 提交 | 说明 |
|---|---|---|---|
| T11a 服务端进程化 | ✅ | e32989f20 | SunEyeVision.Server（ini 同构/端口区分 15556/池 15000）；产品服务端往返 22 OK |
| T11b UI 命令化 | ✅ 结构落地 | 44f4b3a66+23ac6c780+本批 | 切片 1/2（模式判定/Run 主链/方案镜像/1019 ID 应答）+ B 域连续运行（1030/1031 两端+测试台用例）；往返 24 OK/failures=0 |
| T11c 结果与图像通道 | ✅ 主链 | （复用 T6/T10d） | 订阅回推 1011/1012+宏 2002/2003/2007/2011/2017 已通；图像大数据走 3027 base64 已通。**登记**：图像结果推送宏（chunk 图像值）未解码——两进程模式下结果区图像显示可能缺失（单进程直写不受影响），统一测试时验证 |
| T11d 单进程退役 | ✅ 配置化落地 | （复用切片 1/2） | RemoteBusiness 配置开关已备（默认 0=单进程可用）；**登记后续**：①默认两进程+服务端进程管理（拉起/看门狗/Windows 服务壳）属部署面，随服务壳批；②执行号时序回归原厂（回调推进）需完整退役后实施（单进程直调下工具取输入依赖执行号匹配，已实测验证） |

**登记缺口（统一测试时人工确认，不冒充通过）**：
1. UI 客户端模式实机全链（建流程/拖工具/连线/改参数/执行/结果回推）——镜像同步器与 Run 主链代码已落，未实机验证。
2. 含组方案镜像：显式不支持（组远端创建形态待 1019 服务端 IMVSGroup 分支确认）。
3. 连续运行命令号 1030/1031 为我方协议号（原厂 SM_ContinousRunStart 05800 命令号被反编译优化丢失，缺证登记），原厂补证后改对齐。
4. ParamExpression（D 域）：ModuleParamTool 内存表达式依赖本地投影求值——两进程模式下行为待统一测试验证；缺口则补「表达式取值」命令。
5. 图像结果推送宏未解码（见 T11c）。
6. 方案 Save/SaveAs/Export：客户端本地文件操作（同机文件系统），服务端无需动作——天然工作，未单独验证。

**统一测试入口**：服务端 `SunEyeVision.Server.exe`（ini 端口 15556）→ 主程序 app.config 配
`RemoteBusiness=1` + `ServerSetting=127.0.0.1:15556` → UI 客户端模式全链操作。
单进程默认形态不变（RemoteBusiness 未配置即 mode 0）。

### 原厂命令全景表（2026-12-07，用户问「全链路逆向表在哪里」的直接回答）

**此前不存在这份表**——只有零散证据（comm-commands.tsv 21 条验证命令 + 函数级证据），
以及我方视角的「109 方法远端覆盖矩阵」。用户问的「原厂全链路逆向表」从未系统产出，
这是 T6 应收未收的底账，也是「撞一次修一次」的根因。

本轮机械产出（`docs/05-框架架构/2026/12/07/原厂命令全景表-20261207-020500.tsv`）：

| 类别 | 数量 | 说明 |
|---|---|---|
| 原厂命令族全集 | **283 项**（SM_* 223 + PF_* 60） | 从 `.testdata/rea/imvs6000-pseudocode` 30085 文件提取 |
| 命令号已提取 | 43 项 | 机械提取（赋值形态 + sprintf %d 常量） |
| 我方已实现 | 28 条命令号 | 1001-1006/1010-1020/1026-1027/1030-1039/1054/1084/3026-3027 |
| 待实现（有号） | 35 项 | 覆盖命令号已知但未接入的族 |
| **命令号待取证** | **240 项** | Ghidra 将命令号寄存器化，静态提取不到——需按族逐函数定位或实机抓包 |

**结论（回答用户）**：不是「表里找不到这些点」，而是**表此前不存在**；现在有了 283 项全集，
但 240 项缺命令号、35 项未实现。后续每修一个落本地入口，都必须先在此表定位原厂命令号——
这也解释了为什么 1033（订阅表）与 DynamicInData（IO）连撞两坑：它们都在这 240 项待取证里。

## 工具线 B 进展（2026-12-07，本工作区 `feature/parallel-dev`）

| 项 | 结论 | 验证 |
|---|---|---|
| 边缘位置趋势分析 `IMVSEdgePosTrendAnalyModu` | 按原厂声明包 + 帮助 `GUID-D4EF98A4` 迁移：卡尺取边、距离基准为扫描起点边、全点集/目标点集统计与最小最大点 | 提交 `e884ef5a7`；calipertest `edgetrend.*` 11 项 PASS |
| 边缘对位置趋势分析 `IMVSEdgePairPosTrendAnalyModu` | 按原厂声明包 + 帮助 `GUID-DE66F05A` 迁移：8 档边缘类型（最宽/最窄/最强/最弱/第一个/最后一个/最接近/最不接近）、边缘 0/1 双极性、理想边缘宽度、中心点使能、双口径距离筛选 | 提交 `087cb14b2`；calipertest `edgepairtrend.*` 17 项 PASS |
| 剖面方向与振幅口径修正 | `phi` 改为 `-atan2(dirY, dirX)`，使 `positive` 等于扫描方向上的「从黑到白」（与 `LineEdgePairInspAlgorithm.cs:330` 的 `-(角+90°)` 同口径）；振幅按绝对值比较/输出，极性直接用振幅符号 | 单边缘工具指定极性 1/2 用例新增并通过（`edgetrend.polarity.*`） |
| 集成验证 | `dotnet build host/SunEyeVision/SunEyeVision.csproj -c Release` 0 错误；Release 包 `Module(sp)/x64/DefectDetection/{IMVSEdgePosTrendAnalyModu,IMVSEdgePairPosTrendAnalyModu}/` 同时含四份声明 xml 与 `*Cs.dll` | 构建产物核对 |
| 全量自测 | `artifacts/calipertest` 89 项全部 PASS（合成图，不启动宿主、不替代真机与原厂对照） | 运行输出 `ALL PASS` |

未做/受阻（原因：所需参数页控件未迁移，属共享层）：
- DefectDetection 剩余 5 包：`EdgeFlawInsp`（`Panel_EdgepatMatch`）、`EdgePairFlawInsp`（`CircleSelector`+`Panel_EdgePairpatMatch`）、
  `InspectModu`（`InspectData`）、`MarkInspModu`（`MarkInspData`+`FloatSum`）、`MarkInspModuVA`（`MarkInspDataVA`）；
  两个组合包 `EdgeInspGroupModu`/`EdgePairInspGroupModu`（`AddList_EdgeInspGroup`+`SubModuleInfo`）。
- ColorProcessing `ColorSegmentModu`：控件已补（`ColorSegmentList`），工具本体待下次批次；`ColorExtractModu` 已交付（见下节）。
- ImageProcessing `ImageCorrectManualModu`（图像矫正）：曲张量/缩放量的畸变公式在共享 `MVDAlgorithm.dll` 内，
  导出壳 `MVDImageCorrectManualCpp.dll` 仅调 `MVD_Algorithm_Process`，静/动态取证均取不到公式；未取证不实现。
- `ImageFixtureModu`（图像修正）：参数全部是按钮选择器绑定（按信息/按点/按坐标），依赖绑定值如何进入模块执行的平台口径，待平台线确认后再做。

未验证：两个趋势工具的参数页实机渲染与执行结果（本线只构建不启动产品）；模块路径清单 `ModulePathGenerate.txt`
已含两包（63/64 行），但工具工程仍未登记 `SunEyeVision.slnx`（共享文件，本阶段不碰）。

## 参数页控件库补齐（2026-12-07）

原厂控件库早已在库内：`framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab`（317 个参数页控件）、
`controls/SunEyeVision.XmlUi`（Apps.XmlUI 迁入），反编译树 `legacy/docs/07-工具逆向/decompiled/ModuleControls/`
与安装目录 7 个 `*Control.dll` 的 SHA256 全部一致（换机可复核）。缺的只是模块专属那一小批类型，本轮按
「反编译产物 → 改名（Apps.*→SunEyeVision.*、Hik*→Sev*）→ 批量迁入」补齐：

| 来源程序集 | 迁入类型 | 落位 |
|---|---|---|
| IMVSColorExtractModuControl | `RangeInfo`、`ColorExtractList` | XmlParser.ParamTab |
| IMVSColorSegmentModuControl | `ColorSegmentRangeInfo`（原厂同名 `RangeInfo`，两程序集各自定义且默认值不同，本方拆名）、`ColorSegmentList` | XmlParser.ParamTab |
| 两者共用的 `UserScrollView` | `ColorRangeScrollView`（依赖抽成 `IColorRangeItem`） | XmlUi.ModuleControls |
| IMVSEdgeFlawInspModuControl | `Panel_EdgepatMatch`、`EdgepatMatchData`、`SDKEdgepatMatchData(ModelData)`、`AlgorithmTabRoot_Edgepat`、`EdgeflawAlgorithmDef`、`EdgePatMatchConfigPanel`、`EdgePatMatchDialogWindow` | XmlParser.ParamTab / XmlUi.ModuleControls |
| IMVSEdgePairFlawInspModuControl | `Panel_EdgePairpatMatch`、`EdgePairPatMatchData`、`SDKEdgePairPatMatchData(ModelData)`、`CircleSelector`、`EdgePairPatMatchConfigPanel`、`EdgePairPatMatchDialogWindow` | 同上 |
| IMVSInspectModuControl / IMVSMarkInspModuControl / IMVSMarkInspModuVAControl | `InspectData`、`MarkInspData`、`MarkInspDataVA` | XmlParser.ParamTab |
| IMVSImageNormlizeModuControl | `FloatSum`（MarkInsp 参数页也用） | XmlParser.ParamTab |
| .CommonControl/ModelCommonHelper.dll | `ModelLibCrypto`（原厂 `EncryptionAndDecryptionHelper`，加密狗加解密） | XmlUi.ModuleControls |

跨层调整（有据可查）：
- `CompressMaskData` 从 `SunEyeVision.FeatureMatchUI` 移到 `SunEyeVision.XmlParser`：它只依赖 `Sev.Xml.BaseNode`，
  而参数页面板要用它；留在 FeatureMatchUI 会形成 XmlParser↔FeatureMatchUI 循环引用。
- `PxSlider` 从 FeatureMatchUI 移到 `SunEyeVision.PcUi`（命名空间不变）：XmlUi 引用 FeatureMatchUI 会经
  Controls.Wpf 形成循环；PcUi 是两个使用方（FeatureMatchUI、XmlUi）的公共下层。
- 新增 `ImageProcessManager`/`MVIMAGE`（原厂 `HikExternalCall.ImageProcess`，P/Invoke `myLibs/ImgProcLib.dll`
  的 `Opencv_GetGrayImage`/`Opencv_ReleaseImage`），放在 PcUi.ImageView，供训练对话框「导入图片」使用；
  原厂相对路径 `myLibs/ImgProcLib.dll` 改为按程序集基准目录解析。

验证：`SunEyeVision.XmlParser`、`SunEyeVision.XmlUi`、`host/SunEyeVision`（Release）均 0 错误；宿主产物含
`SunEyeVision.XmlUi.dll`、`SunEyeVision.PcUi.dll`；参数页 XML 元素名按原厂「类型名后缀匹配」规则静态核对，
7 个模块（EdgeFlaw / EdgePairFlaw / Inspect / MarkInsp / MarkInspVA / ColorExtract / ColorSegment）已无未命中类型；
`artifacts/calipertest` 89 项 ALL PASS（算法侧未改动，回归用）。

未验证 / 风险：
- 参数页与训练对话框只做了构建与静态核对，**未在真实程序里打开**（本线只构建不启动产品）；`ColorRangeScrollView`、
  圆选择按钮样式、训练对话框的图片导入需要人工在 Release 程序里走查。
- `InspectData` / `MarkInspData(VA)` 只补了参数页数据类；这两个工具的**算法**（缺陷分割/OCR 训练推理）未迁移，
  参数页部分按钮会走到未实现链路。
- 控件补到「能声明、能构建」，工具本体（`IMVSEdgeFlawInspModu` 等 4 个）仍待按算法迁移流程实现。

## 颜色抽取工具迁移（2026-12-07）

`ColorExtractList` 控件补齐后，`IMVSColorExtractModu` 本体按原厂声明包 + 帮助迁移，工具工程
`tools/SunEyeVision.Tool.ColorExtract/`（`AssemblyName=IMVSColorExtractModuCs`），声明包复制到
`modules/ColorProcessing/IMVSColorExtractModu/`。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 算法语义 | 彩色图 → 指定颜色空间（RGB/HSV/HSI）三通道阈值抽取 → 二值图（目标 255、其它 0）+ 总面积；多范围取并集、仅勾选范围参与、颜色反转为该范围集合的补集 | 帮助 `GUID-C0B99F55-AEA1-47A2-8A8E-FCAEA4F4D8D9.html`（参数配置/模块结果正文） |
| 参数键与默认值 | `InputColorRange=255,0,255,0,255,0,1,0,1`、`AreaLimitEnable=False`、`AreaLimitLow=1`、`AreaLimitHigh=9999999` | `IMVSColorExtractModuAlgorithm.xml`；`ColorExtractParam.cs:80-88`（ROI 类型串 `Full Box SectorRing Sector`） |
| 范围格式 | 9 字段：`C1High,C1Low,C2High,C2Low,C3High,C3Low,ColorTypes(1/2/3),IsColorInversion,IsChecked`，多条以 `#` 分隔 | `RangeInfo.cs:576-579`（ToString）、`ColorExtractList.cs:391-461`（Serialize） |
| 色相口径 | H 按 0~255 缩放；HSV/HSI 通道一允许 `High<Low` 表首尾相接（`[low,255]∪[0,high]`） | `RangeInfo.SetColor:428-433`（换向色相取中值 +255）；与颜色测量/转换同换算口径 |
| 端口/ROI | 输入 `InputImage/InputROI/InputROIAnnulus`；输出 `TotalArea/OutputImage/ROI/ROIAnnulus`；ROI 全图/矩形/圆环（`ROI_TYPE_ANNULUS` 同时承载 SectorRing 与 Sector，角度区分）；屏蔽区读 `ExternRoiType`；位置修正未迁连接即报错 | `IMVSColorExtractModu.xml`；`ROISelecter.GetRoiType`（"OverSector"/"Sector"/"Circle" → SectorRing）；`RoiManager.cs:46-70` |
| 状态 | `ModuStatus` 按 `AreaLimitEnable` 与总面积判 OK/NG（原厂 `LimitJudge`），模块自发布，不交给引擎覆盖 | 原生字符串 `CIMVSColorExtractModu::LimitJudge`、`TotalArea` |

验证：工具工程 Release 0 错误；宿主 Release 0 错误，产物
`artifacts/Release/SunEyeVision/Module(sp)/x64/ColorProcessing/IMVSColorExtractModu/` 含四份声明 xml、三张图标与
`IMVSColorExtractModuCs.dll`（声明文件与源包 SHA256 一致）；`artifacts/calipertest` 103 项 ALL PASS，新增
`colorextract.*` 14 项（全范围/单通道/并集/反转/色相首尾相接/面积判据/矩形 ROI/屏蔽区/空与错误范围/非彩色拒绝）。

未验证 / 风险：
- 只做构建与合成图自测，**未启动产品**验证参数页渲染（`ColorRangeScrollView`、颜色范围条目的增删勾选）与真机结果；
- 颜色空间换算沿用本方颜色测量/转换的通用公式（帮助未给逐像素公式，原生库为薄壳调共享 `MVDAlgorithm.dll`），
  与原厂的逐像素边界值可能有 ±1 差异；
- 输出二值图按 MONO8（17301505）发布，依据为帮助「二值图（255/0）」与二值化工具同口径，未取得原生格式常量。

### 颜色分割 `IMVSColorSegmentModu`（仅取证，未实施）

声明包与参数语义已读：帮助 `GUID-B32A03FC-D428-4277-A80F-F78C36ACBC80.html`、`IMVSColorSegmentModuAlgorithm.xml`
（`InputColorRange=255,0,255,0,255,0,2,0,1,1,100,100,1,class1`、`HoleArea=ClutterArea=100`）、
`ColorSegmentRangeInfo.ToString`（14 字段，字段 9 `IsUseSelfAreaParam` 写反值）、`ColorSegmentList.Serialize`、
`ColorSegmentParam.cs:114-124`（ROI 串 `Full Box SectorRing Sector`）与 `IMVSColorSegmentModu.xml`
（输出多 `ClassInfo` 数组与 `OutRenderImage`）。

阻塞项（无证据不改码）：
1. **类别灰度值分配规则**：帮助示例两类为 15 与 31，推测 `15+16×(类别序号-1)`，未证实；
2. **不同类别颜色交集时的像素归属**：帮助只说「模块将自动处理」，未给优先级；
3. **输出渲染图伪彩色板**与灰度映射；
4. 孔洞填充/杂斑筛除在类别图上的执行顺序（逐范围还是逐类别、填充是否跨类别）。

取证尝试：`IMVSColorSegmentModuCpp.dll` 只暴露 SDK 的 `ParseResultToGenerateClass` 与参数名；
算法逻辑在共享 `MVD_Algorithm.dll`（约 52 MB），静态解读该函数成本高，未取得上述 4 项。任务 #58 保留。

## 几何创建工具迁移（2026-12-08，本工作区 `feature/parallel-dev`）

`ImageGeneration/GeometryCreate` 本体按原厂声明包 + 原生模块反编译迁移：工具工程
`tools/SunEyeVision.Tool.GeometryCreate/`（`AssemblyName=GeometryCreateCs`），声明包复制到
`modules/ImageGeneration/GeometryCreate/`（`SunEyeVision.slnx` 与 `ModulePathGenerate.txt` 不需改动，
后者第 84 行早已含该包）。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 运行期不读参数页开关 | 原生模块无 `InputType`/`ElementType` 字符串；「输入类型（绘制/订阅）」只决定几何写进二进制参数还是端口，运行期只看端口是否有值 | `GeometryCreate.dll` 字符串检索无该两名；`0x1800097c0` 输入读取只读 `InputPoint*`/`LinePoint*`/`InputCircle*`/`InputBox*` |
| 输入回落规则 | 四类端口参数**全部**不存在才算绘制通道；任一类有值就全走端口（不再追加绘制值） | `0x1800097c0` 末尾：`local_ec/uVar16/iVar4/iVar5` 任一为 2（阵列模式）即标志 2 |
| 绘制值格式 | 条目 = `[bRoiType][bVersion]` + 定长载荷：点 8、线 16、圆 12（圆心+半径）、矩形 20（中心+宽高+角度）；首字节 0 表示未绘制；条目总数上限 0x80 | `0x180010950` GeometryType 分支（`+10/+0x12/+0xe/+0x16` 长度、`memcpy` 尺寸） |
| 绘制值坐标口径 | 归一化值按**当前输入图像尺寸**换算像素（x/w/半径 × 宽，y/h × 高）；仅在位置修正生效时才改用 `DrawImageSize` | `0x18000a9c0`：`local_250 != 1` 时取 `+0x6c/+0x70`（图像宽高）作缩放；`+0x74` 为 `DrawImageSize` |
| 输出回填 | 列表 `ListPointX/Y`、`ListStartX/Y`、`ListEndX/Y`、`ListLineAngle`、`ListCircleCenterX/Y`、`ListRadius`、`ListCircleInnerRadius/StartAngle/AngleExtend`、`ListBoxCenterX/Y`、`ListBoxWidth/Height/Angle`；单值输出只在有数据时写首元素；直线角度 `atan2f(EndY-StartY, EndX-StartX)/3.1415925*180` | `0x18000a9c0:983-1312`；`EndX`/`EndY` 字符串取自 `0x180017b84`/`0x180017b9c` |
| 圆输出语义 | 输出只回填圆心与半径，内半径/起始角恒 0、角度跨度恒 360（输入的内半径/起始角/跨度不参与计算） | `0x1800097c0` 圆分支只读 3 个字段；`0x18000a9c0:1176-1206` 固定写 0/0/360 |
| 校验 | 圆半径 < 0、矩形宽/高 < 0、矩形角度绝对值 > 10000 直接报错；端口角度归一到 (-180, 180] | `0x1800097c0` 各类型循环内判断 |
| 模块状态 | 四类几何全空为 0(NG)，否则 1(OK) | `0x18000a9c0:909` |
| 参数页形状默认值 | 创建模块时写空条目头 `[0][0]`（`ROIType.Avoid`），否则 `ROISelecter` 读不到参数显示黄框 | `ROISelecter.cs:1393-1414`；`GeometryCreateAlgorithmTab.xml` 的 `ROISelecter Name="GeometryType"`（Point Line CircleMes Box、RoiMaxNum 128、FullScreenEnable=False） |

验证：工具工程 Release 0 错误；宿主 Release 0 错误；产物
`artifacts/Release/SunEyeVision/Module(sp)/x64/ImageGeneration/GeometryCreate/` 含九份声明/图标文件
（四份 xml 与源包 SHA256 一致）与 `GeometryCreateCs.dll`；`artifacts/calipertest` 143 项 ALL PASS，
新增 `geometrycreate.*` 25 项（订阅直传/直线角度/状态/归一化换算/条数上限/角度归一/负数与超限拒绝/
绘制条目解析与截断/未知类型）。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：参数页「形状」ROISelecter 绘制、绘制值到端口的回显、节点状态条未实机走查；
- 位置修正（`FixtureInitPointX`/`FixtureRunPointX`）：**2026-12-09 已迁移**（提交 `e0bb1589`）——
  连接夹具后按原厂语义把 10 个值透传到 `OutputFixture*`（10 项齐全才发，角度归一到 (-180,180]、
  缩放 0 按 1），工具层不做坐标变换；原记录「连接即抛 `NotSupportedException`、不会写出半套值」已作废，保留作历史；
- 绘制通道缺输入图像尺寸时直接报错（原生此时按 0 缩放、结果退化为零点，本工具按报错优先处理）；
- `ModuStatus` 由模块按原厂口径写入，但执行引擎在模块返回后仍会按「无异常即 OK」重写该端口（平台级缺口，非本工具特有）。

反编译取证产物（`artifacts/` 已被 gitignore，不入库）：`artifacts/decomp/native/geometrycreate/functions/`
（`GeometryCreate.dll` 全部 378 个函数，`decompile-index.json` 记录的 SHA256
`8bc2fa8e8094579068ac8ef642cfccde2c753394bb3aace7c516eba57494168e`）、
`artifacts/decomp/imagegen/geometrycreate/GeometryCreateCs.decompiled.cs`（原厂托管壳，只做结果查询与
`SyncSelfRun`，无算法）。

## 直方图工具迁移（2026-12-08，本工作区 `feature/parallel-dev`）

`Measurement/IMVSHistToolModu` 本体按原厂声明包 + 托管参数类反编译 + 原生模块反编译迁移：工具工程
`tools/SunEyeVision.Tool.HistTool/`（`AssemblyName=IMVSHistToolModuCs`），声明包复制到
`modules/Measurement/IMVSHistToolModu/`（9 份文件与原厂逐份 SHA256 一致）。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 声明包完整性 | 8 份 xml + 3 张 png + `ToolItemInfo.xml` 与原厂 `Applications/Module(sp)/x64/Measurement/IMVSHistToolModu/` 逐份哈希一致 | 逐文件 SHA256 比对（`IMVSHistToolModu.xml` `0C22971AE3ED`、`…Algorithm.xml` `2803F3FDCC84`、`…AlgorithmTab.xml` `6E9BD69F43DF`、`…Cs.xml` `ADD01ACDCAD2`、`…Display.xml` `713169B93A3C`） |
| 参数对象构造 | `InputItem(this, IMAGE, {InImage, InImageWidth, InImageHeight, InImagePixelFormat})` + `new HistToolRoiManager(this, "RoiType", "Full Box SectorRing Polygon Sector")`；24 个 `ParamItem` 值域为数量 [0,999999999]、其余 [0,255]，默认值来自 `…Algorithm.xml`（Low=0、High=255、Count High=999999999、Enable=False） | `IMVSHistToolModuCs.dll`（SHA256 `B9339F4E8AFC56DC…`，MVID `ddb2baf9-a75c-4a6b-912c-caf3f51ab416`）`HistToolParam::.ctor(u4)` 伪 IL：`#US` 字面量 `0x7000009f` = `"Full Box SectorRing Polygon Sector"`，`ldc.r8` 值域对见 `.ctor` 偏移 83..916 |
| 判据顺序与语义 | Count→Max→Min→Median→Mode→Mean→Std→Contrast，每项「使能 && (值 < Low \|\| High < 值)」即 NG；数量/极值/中值/峰值整数严格比较，均值/标准差/对比度浮点带 ±1.1920929e-07 容差 | `IMVSHistToolModu.dll`（SHA256 `4a918ab1f0099c73…`）`0x18001ef90`（LimitJudge） |
| 输出字段与顺序 | `ModuStatus` 先写；随后 `Count`、`LumMin`、`LumMax`、`LumMedian`、`LumMode`、`LumMean`、`LumStd`、`HistContrast`、`LumHistogram[0x100]`、`CumHistogram[0x100]` | `0x18001f290`（ProcessOutput） |
| 掩膜输出 | `FUN_18001cb80`（`VmModule_OutputImageByName_Mvd`）按 `OutMask`/`OutMaskWidth`/`OutMaskHeight`/`OutMaskPixelFormat` 回填一张图像对象；像素格式 1→`0x1080001`(Mono8)、0xc9/200 为其它格式 | `0x18001cb80` 伪代码；字符串 `OutMask*` 位于 `0x180029640-0x180029678` |
| 算法内核库 | 不在 HALCON：`MVD_Algorithm.dll`（52MB）只导入 Intel IPP（`ippiMean_8u_C1R`、`ippiCompare_8u_C1R`、`ippiAddC/SubC_8u_C1RSfs`、`FilterBorder*`）与 MSVCR90/libmmd 数学库 | `MVD_Algorithm.dll` 导入表（imphash `314c53e746e680b4ee42f9d0651988bb`，18 个 DLL / 399 个函数） |
| 语义口径 | 256 灰度级；对比度 = 自动二值化分红暗两部分后两均值之差，范围 [0,255]；掩膜 Mono8=17301505；ROI 类型为绘制/继承（矩形/圆形）与图像掩膜 | 帮助页 `Applications/Help/CH/GUID-BE952939-4965-43CA-AB2D-FF0B610A9904.html` |
| 参数页形状默认值 | 创建模块时写全屏头 `[1][0]`（`FullScreenEnable=True` 且 `ROISelection=Box SectorRing Polygon Sector`），否则 `ROISelecter` 读不到参数显示黄框；本工具参数页无屏蔽区条目，不写 `ExternRoiType` | `IMVSHistToolModuAlgorithmTab.xml` 的 `ROISelecter Name="RoiType"`；`ROISelecter.cs:1393-1414`、`ROISelecter.cs:2373-2375` |

验证：工具工程 Release 0 错误 0 自身警告；宿主 `SunEyeVision.slnx` Release 0 错误（36 条警告均为框架层既有）；
产物 `artifacts/Release/SunEyeVision/Module(sp)/x64/Measurement/IMVSHistToolModu/` 含 9 份声明/图标文件
（哈希与源包一致）与 `IMVSHistToolModuCs.dll`；`artifacts/calipertest` 171 项 ALL PASS，
新增 `histtool.*` 28 项（直方图/累计直方图、数量/极值/中值/峰值/均值/标准差/对比度、
8 组判据含整数边界与浮点上限、全图/矩形/扇环/扇形/多边形区域、掩膜交集、空区域、
非 Mono8 拒绝、掩膜尺寸不匹配拒绝）。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：参数页形状/继承方式切换、节点状态条、`LumHistogram`/`CumHistogram` 数据图表未实机走查；
- 四项取值规则**未取得原生逐行证据**（内核在 52MB 的 `MVD_Algorithm.dll`，REA 每次分析超时）：
  中值取「累计首次达到 N/2 的灰度级」、峰值取「计数最大且序号最小的灰度级」、标准差按总体口径（分母 N）、
  对比度用 Otsu 阈值分割；以上按帮助页语义 + 标准定义实现，**不声称与原厂逐位一致**，待原生核对后修正；
- `CumHistogram` 按 0→255 递增累计（原厂只证明写入了 256 项，未证明累计方向）；
- 掩膜像素判定用「非 0 参与统计」（原厂只声明 Mono8 掩膜，未证明以 255 还是非 0 为有效）；
- `OutMask` 内容为本工具生成的「区域∩掩膜」二值图（区域内 255）；原厂掩膜图由算法内核返回，内容口径未取证；
- 位置修正（`FixtureInitPointX`/`FixtureRunPointX`）：**2026-12-09 已迁移**（提交 `e0bb1589`）——
  连接夹具后按原厂语义把 10 个值透传到 `OutputFixture*`（10 项齐全才发，角度归一到 (-180,180]、
  缩放 0 按 1），工具层不做坐标变换；原记录「连接即抛 `NotSupportedException`、不会写出半套值」已作废，保留作历史；
- `ModuStatus` 由模块按判据写入，但执行引擎在模块返回后仍会按「无异常即 OK」重写该端口（平台级缺口，非本工具特有）。

反编译取证产物（`artifacts/` 已被 gitignore，不入库）：`artifacts/decomp/managed/hist/IMVSHistToolModuCs.dll`
与 `histtoolcs.il.txt`（57 个方法的伪 IL，已解析 `#US` 字面量与 `ParamItem` 值域）、
`artifacts/decomp/native/histtool/functions/`（`MVDHistToolCpp.dll` 全量函数）。

## 点对点测量工具迁移（2026-12-08，本工作区 `feature/parallel-dev`）

`Measurement/IMVSP2PMeasureModu` 本体按原厂声明包 + 托管参数类反编译 + 原生模块反编译迁移：工具工程
`tools/SunEyeVision.Tool.P2PMeasure/`（`AssemblyName=IMVSP2PMeasureModuCs`），声明包复制到
`modules/Measurement/IMVSP2PMeasureModu/`（9 份文件与原厂逐份 SHA256 一致）。
本工具无 ROI、无掩膜、无位置修正端口，是测量类里链路最短的一个。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 声明包完整性 | 8 份 xml + 3 张 png 与原厂同目录逐份哈希一致 | `IMVSP2PMeasureModu.xml` `014F7E34A918`、`…Algorithm.xml` `020A33BF9D63`、`…AlgorithmTab.xml` `061456DCF089`、`…Cs.xml` `FF1A07811111`、`…Display.xml` `0D21EB38C2EB` |
| 参数对象构造 | 4 个 `InputItem`：IMAGE{InImage,InImageWidth,InImageHeight,InImagePixelFormat}、POINT{Point1X,Point1Y}、POINT{Point2X,Point2Y}、CalibMatrix；13 个 `ParamItem`，值域（max/min）：角度 180/-180、距离 99999/0、中点 99999/-99999、开关与两个枚举 0/0 | `IMVSP2PMeasureModuCs.dll`（SHA256 `9FB49FCCCF8B…`）`P2PMeasureParam::.ctor(u4)` 伪 IL（`ldstr` 名 + `ldc.r8` 成对常量） |
| 输入必填 | 依次读 `Point1X/Point1Y/Point2X/Point2Y`，任一缺失（`-0x1ffffce5`）或非法（`-0x1ffffce4`）都直接返回错误，不做可选回退 | `IMVSP2PMeasureModu.dll`（SHA256 `155297B50A50E8D7…`）`0x18000a360` GetProcessInput |
| 输入图像不参与执行 | `InputImage` 声明为 `IsPrefer`，GetProcessInput 完全不读 `InImage*`；图像只供显示与「图像坐标系」语义 | 同上函数体 + `IMVSP2PMeasureModu.xml` Input 段 |
| 判据顺序与容差 | MidX→MidY→Angle→Dist，每项「使能 && (值 < Low-1.1920929e-07 \|\| High+1.1920929e-07 < 值)」即 NG，结果按位与并入状态 | `0x18000aa30` LimitJudge |
| 输出字段与顺序 | `ModuStatus` 先写 → `InputPoint1X/Y` → `InputPoint2X/Y` → `PointMidX/Y` → `P2P1Angle` → `P2P1Dist`；`*(int*)param_2 == 0` 时不写结果；物理坐标系下先写 `MeasureCalibMatrix`(9 个 float) 再对输入点/中点做 `CalibTrans` | `0x18000aba0` ProcessOutput |
| 枚举取值 | `ChooseCoordinate`：`0x1`=ImageCor（图像坐标系，默认）、`0x2`=SpecCor（物理坐标系）；`OutputAngleRange`：`0`=RangeSegment（分段）、`1`=RangeLinear（线性，默认）。SetParam 把 `OutputAngleRange` 取整后交给算法实例，未知参数名返回 `-0x1ffffcf3` | `IMVSP2PMeasureModuAlgorithmTab.xml` 两个 `<Enumeration>`；`0x18000bb40` SetParam |
| 算法壳位置 | 原厂算法壳 `MVDP2PMeasureCpp.dll` 仅 16KB（124 函数，79 写/45 external），只把 handle 交给 52MB 的 `MVD_Algorithm.dll` | 已全量反编译到 `artifacts/decomp/native/p2p/functions/` |

验证：工具工程 Release 0 错误；宿主 `SunEyeVision.slnx` Release 0 错误（36 条警告均为框架层既有）；
产物 `artifacts/Release/SunEyeVision/Module(sp)\x64\Measurement\IMVSP2PMeasureModu\` 含 9 份声明/图标文件
（哈希与源包一致）与 `IMVSP2PMeasureModuCs.dll`；`artifacts/calipertest` 190 项 ALL PASS，
新增 `p2pmeasure.*` 19 项（距离/角度/中点在斜线与水平两种构型、分段与线性两种角度范围及其归一化、
MidX/Angle/Dist 判据的越界与边界、物理坐标系与非法枚举拒绝）。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：参数页枚举切换、结果线/点/文本绘制、`MeasureCalibMatrix` 显示未实机走查；
- 距离与角度算式**未取得原生逐行证据**（在 52MB 的 `MVD_Algorithm.dll` 内），按标准定义取欧氏距离与
  `atan2(P2Y-P1Y, P2X-P1X)`，角度线性归一化边界（`-180` 归一为 `180`）同样未经原生核对；
- **物理坐标系（ChooseCoordinate=SpecCor）未迁移**，模块直接抛 `NotSupportedException`；
  `CalibMatrix` 输入在图像坐标系下不参与计算（原生同样只在物理模式使用），
  `MeasureCalibMatrix` 因此不输出——该端口在当前实现下恒为空，接入物理测量前必须补齐；
- `ModuStatus` 由模块按判据写入，但执行引擎在模块返回后仍会按「无异常即 OK」重写该端口（平台级缺口，非本工具特有）。

反编译取证产物（`artifacts/` 已被 gitignore，不入库）：`artifacts/decomp/managed/p2p/IMVSP2PMeasureModuCs.dll`
与 `p2pcs.il.txt`（53 个方法的伪 IL）、`artifacts/decomp/native/p2p/functions/`（`MVDP2PMeasureCpp.dll` 全量函数）。

## 剩余任务排期（已并入顶部总表）

本节原「五档实施顺序」「阻塞登记」「排除登记」「基线校准记录」四张表已删除，内容并入顶部「工具任务总表」：
五档顺序 → `T` 号分区；阻塞登记 → D 区（`T85`–`T97`）；排除登记 → 表后「排除登记」块；旧卡结清 → 表后「旧卡结清记录」。

仍有效的排期口径（保留）：

1. 排序按四个可复核成本维度，低→高：①参数/端口数量（原厂 `*Algorithm.xml` 与主 xml）；②是否含 image/ROI/mask/fixture/数组/点集；
   ③证据成熟度（原生逐行反编译 > 托管元数据 > 仅 XML/清单）；④共享层依赖。
2. 凡缺公式、缺平台口径、缺训练模型链或缺 Group 命令码的包，直接进 D 区，不按表面参数数当简单包。

## 点圆测量工具迁移（2026-12-08，本工作区 `feature/parallel-dev`）

`Measurement/IMVSP2CMeasureModu` 按原厂声明包 + 托管参数类反编译 + 原生模块反编译迁移：工具工程
`tools/SunEyeVision.Tool.P2CMeasure/`（`AssemblyName=IMVSP2CMeasureModuCs`），声明包复制到
`modules/Measurement/IMVSP2CMeasureModu/`（9 份文件与原厂逐份 SHA256 一致）。
本工具是 P2P 同族链路，输入为「点 + 圆环（圆心/半径）」，输出中心/最近/最远距离与连线角度。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 声明包完整性 | 5 份 xml + `ToolItemInfo.xml` + 3 张 png 与原厂同目录逐份哈希一致 | `IMVSP2CMeasureModu.xml` `BDBD3100366E`、`…Algorithm.xml` `55F86CB620E0`、`…AlgorithmTab.xml` `242EFC471644`、`…Cs.xml` `FB0A06C99D49`、`…Display.xml` `B5034A3979DE`、`ToolItemInfo.xml` `181A5E58A1A9` |
| 参数对象构造 | 4 个 `InputItem`：IMAGE{InImage,…}、POINT{PointX,PointY}、ANNULUS{CircleCenterX,CircleCenterY,CircleInnerRadius,CircleRadius,CircleStartAngle,CircleAngleExtend}、CalibMatrix；14 个 `ParamItem`，值域角度 [180,-180]、三类距离 [99999,0]、开关与枚举不设值域 | `IMVSP2CMeasureModuCs.dll`（SHA256 `D105A7E05EF1B07A…`）`P2CMeasureParam::.ctor(u4)` 反编译：`artifacts/decomp/managed/p2c/cs/IMVSP2CMeasureModuCs.decompiled.cs:320-341` |
| 输入必填 | 依次读 `CircleRadius`、`CircleCenterX`、`CircleCenterY`、`PointX`、`PointY`，任一缺失（`-0x1ffffce5`）或非法（`-0x1ffffce4`）直接返回错误 | `IMVSP2CMeasureModu.dll`（SHA256 `01c4d51767e3ddf0…`）`0x18000a620` GetProcessInput |
| 圆环约束 | 内半径、起始角绝对值须 < 0.0001；角度跨度须为 0 或 360，否则返回 `-0x1ffffcf2`（点圆测量只接受整圆） | 同上 `0x18000a620`：`fInnerRadius != 0`、`fStartAngle != 0`、`fAngleExtend != 0` 三条分支 |
| 标定输入 | 未连接 `CalibMatrix` 时不启用标定（`this[0xcc]=0`）；连接且非空时读 9 个 float、置 `this[0xcc]=1` 并创建标定参数对象 | `0x18000a260` GetProcessCalibMatrixInput |
| 算法执行 | 以圆心/半径 `CreateCircleInstance`，把圆与点写入 BasicParam，再调实例 Run；创建失败时模块状态置 0，不计算 | `0x18000ae70` ProcessAlg |
| 角度归一化 | Run 取 `MVD_Algorithm_Process(handle,0x194,…)` 的 4 个输出（角度/中心/最近/最远）；`OutputAngleRange≠Linear` 时 `fmod(angle,180)`，`<-90` 加 180、`>=90` 减 180；Linear 直接输出 | `MVDP2CMeasureCpp.dll`（SHA256 `b71aca26e06d3843…`）`FUN_180001c10`；`OutputAngleRange` 由 `IMVSP2CMeasureModu.dll` `0x18000c3e0` SetParam 写入 BasicParam 布尔 |
| 角度正负 | 点在圆心上方为正、下方为负；帮助页示意图左图 -60°、右图 120° | 帮助页 `Applications/Help/CH/GUID-DDF022A5-05E4-417E-92FB-ED344DEA5779.html` 与 `GUID-41885515-5CE5-4FB0-B367-96E96BC7A784-high.png` |
| 判据顺序与容差 | Angle→DistCenter→DistClosest→DistFarthest，每项「使能 && (值 < Low-1.1920929e-07 \|\| High+1.1920929e-07 < 值)」即 NG，结果按位与并入状态 | `0x18000b100` LimitJudge |
| 输出字段与顺序 | `ModuStatus` 先写 → `InputPointX/Y` → `InputCircleCenterPointX/Y` → `InputCircleRadius` → `InputCircleAnnulusCenterPointX/Y` → `InputCircleAnnulusRadius` → `InputCircleAnnulusInnerRadius=0` → `InputCircleAnnulusStartAngle=0` → `InputCircleAnnulusAngleExtend=360` → `P2CAngle` → `P2C1DistCenter` → `P2C1Distclosest` → `P2C1Distfarthest` | `0x18000b260` ProcessOutput；`MeasureCalibMatrix` 只在 `this[0xcc]≠0` 时写 9 个 float，并对点/圆心做 CalibTrans |
| 结果 getter 映射 | 角度=+8、中心距离=+0xc、最近距离=+0x10、最远距离=+0x14 | `MVDP2CMeasureCpp.dll` `FUN_180001b20/b30/b40/b50` |
| 算法壳位置 | 原厂算法壳 `MVDP2CMeasureCpp.dll` 19KB，内部实现类 `MVDInternal::P2CMeasureImpl::CP2CMeasureToolImpl`，真正计算调 52MB `MVD_Algorithm.dll` 算法号 `0x194` | `CreateP2CMeasureToolInstance` @`0x180001000`、虚表 @`0x180003668` |

验证：工具工程 Release 0 错误（仅 1 条框架遗留 `SYSLIB0037` 警告）；宿主 `SunEyeVision.slnx` Release
0 错误（36 条警告均为框架层既有）；产物 `artifacts/Release/SunEyeVision/Module(sp)/x64/Measurement/IMVSP2CMeasureModu/`
含 9 份声明/图标文件（哈希与源包一致）与 `IMVSP2CMeasureModuCs.dll`（SHA256 `0EBC147FE1829767…`）；
`artifacts/calipertest` 216 项 ALL PASS，新增 `p2cmeasure.*` 26 项（中心/最近/最远距离、上下与斜向角度、
分段/线性两种角度范围及归一化边界、4 组判据越界与边界、物理坐标系与非法枚举拒绝）。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：参数页「按点/按坐标」「按圆/按参数」切换、结果点/圆/圆环/文本绘制、
  `ModuStatus` 状态条未实机走查；
- 中心/最近/最远距离与角度算式**未取得 `MVD_Algorithm.dll` 算法 `0x194` 逐行证据**：按帮助页定义实现
  `hypot`、`|d-R|`、`d+R` 与 `atan2(centerY-pointY, centerX-pointX)`，角度分段归一化已按原生 `fmod(180)` 复刻，
  **不声称与原生逐位一致**，待内核反编译后核对；
- **物理坐标系未迁移**：`ChooseCoordinate=SpecCor` 或已连接 `CalibMatrix` 时模块直接抛 `NotSupportedException`；
  原生在矩阵存在时会输出 `MeasureCalibMatrix` 并变换点/圆心，本工具该端口在当前实现下恒为空；
- 隐藏输出组合 `MeasureCircle`（`Visible=false`）的端口是否由平台创建未做实机验证，缺失时模块按报错优先抛出；
- `ModuStatus` 由模块按判据写入，但执行引擎在模块返回后仍会按「无异常即 OK」重写该端口（平台级缺口，非本工具特有）。

反编译取证产物（`artifacts/` 已被 gitignore，不入库）：`artifacts/decomp/managed/p2c/IMVSP2CMeasureModuCs.dll`
与 `cs/IMVSP2CMeasureModuCs.decompiled.cs`；原生伪代码通过 REA MCP 读取 `IMVSP2CMeasureModu.dll`
（`0x18000a260`、`0x18000a620`、`0x18000ae70`、`0x18000b100`、`0x18000b260`、`0x18000bbc0`、`0x18000c3e0`）
与 `MVDP2CMeasureCpp.dll`（`FUN_180001c10` 及结果 getter）。

## 点线测量工具迁移（2026-12-08，本工作区 `feature/parallel-dev`）

`Measurement/IMVSP2LMeasureModu` 按同族链路迁移：工具工程 `tools/SunEyeVision.Tool.P2LMeasure/`
（`AssemblyName=IMVSP2LMeasureModuCs`），声明包复制到 `modules/Measurement/IMVSP2LMeasureModu/`
（9 份文件与原厂逐份 SHA256 一致）。输入为「点 + 直线（起点/终点）」，输出垂足、垂线角度、
垂直距离与最近/最远距离。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 声明包完整性 | 5 份 xml + `ToolItemInfo.xml` + 3 张 png 与原厂同目录逐份哈希一致 | `IMVSP2LMeasureModu.xml` `F705B1853587`、`…Algorithm.xml` `887E61A84E95`、`…AlgorithmTab.xml` `57E3986CF25C`、`…Cs.xml` `F7D16282D981`、`…Display.xml` `B3752C990423`、`ToolItemInfo.xml` `AFA0112DD193` |
| 参数对象构造 | 4 个 `InputItem`：IMAGE{InImage,…}、POINT{PointX,PointY}、LINE{LinePointStartX,LinePointStartY,LinePointEndX,LinePointEndY}、CalibMatrix；22 个 `ParamItem`，值域角度 [180,-180]、垂足 X/Y [-99999,99999]、三类距离 [99999,0]，开关与枚举不设值域 | `IMVSP2LMeasureModuCs.dll`（SHA256 `8D3908FDAF325FDC…`）`P2LMeasureParam::.ctor(u4)` 反编译：`artifacts/decomp/p2l/cs/IMVSP2LMeasureModuCs.decompiled.cs:507-531` |
| 输入必填 | 依次读 `PointX`、`PointY`、`LinePointStartX`、`LinePointStartY`、`LinePointEndX`、`LinePointEndY`，任一缺失（`-0x1ffffce5`）或非法（`-0x1ffffce4`）直接返回错误；成功时把点、线起点/终点与在位标志写入输入结构（点 +0x3c、线 +0x40） | `IMVSP2LMeasureModu.dll`（SHA256 `5A956D5105B4D9CC…`）`0x18000a380` GetProcessInput |
| 标定输入 | 未连接 `CalibMatrix` 时不启用标定（`this[0xe4]=0`）；连接且非空时读 9 个 float 到 `this+0xc0` 并置 `this[0xe4]=1` | `0x180009e70` GetProcessCalibMatrixInput |
| 算法执行 | 用起点/终点 `CreateLineSegmentInstance`，写入线段与点后调算法实例 Run；输出结构 +4 写返回码、+8 写耗时(ms)、+0 写成功标志 | `0x18000a9c0` ProcessAlg |
| 算法壳与内核 | 算法壳 `MVDP2LMeasureCpp.dll` 19KB，实现类 `MVDInternal::P2LMeasureImpl::CP2LMeasureToolImpl`，真正计算调 52MB `MVD_Algorithm.dll` 算法号 `0x195` | `CreateP2LMeasureToolInstance` @`0x180001000`；`FUN_180001c30` 调 `MVD_Algorithm_Process(handle,0x195,in,out)` |
| 结果取值顺序 | 输出结构依次为垂足(x,y)、垂线角度、垂直距离、最近距离、最远距离；结果对象字段 +8/+0x10/+0x14/+0x18/+0x1c | `FUN_180001c30` 写结果；`FUN_180001b40/b50/b60/b70` 原样返回；`P2LMeasureCpp.h` 的 GetProjectPoint/GetAngle/GetVerticalDist/GetCloestDist/GetFarthestDist 顺序一致 |
| 角度范围 | `GetNormalizeAngleType()==0` 时 `fmod(angle,180)`，`<-90` 加 180、`>=90` 减 180；枚举 0=`-90..90`、1=`-180..180`；`OutputAngleRange==1` 映射为 1，否则 0 | `FUN_180001c30`；`MVD_AlgoParamDefine.h:245-249`；`IMVSP2LMeasureModu.dll` `0x18000c1f0` SetParam |
| 角度正负 | 垂线角度取点与垂足连线相对水平线的夹角，连线在水平线上方为正、下方为负 | 帮助页 `Applications/Help/CH/GUID-B45E20E4-EB8B-4040-93B4-43F83E12A386.html` |
| 判据顺序与容差 | ProjX→ProjY→Angle→DistPerpend→DistMin→DistMax，每项「使能 && (值 < Low-1.1920929e-07 \|\| High+1.1920929e-07 < 值)」即 NG，结果按位与并入状态 | `0x18000ac60` LimitJudge（使能/上下限偏移 0x44/0x48/0x4c、0x50/0x54/0x58、0x14/0x18/0x1c、0x20/0x24/0x28、0x2c/0x30/0x34、0x38/0x3c/0x40） |
| 输出字段与顺序 | `ModuStatus` 先写 → `InputLineStartPointX/Y` → `InputLineEndPointX/Y` → `InputLineAngle`（线段基本参数角度） → `InputPointX/Y` → `PointProjx/PointProjy` → `P2LAngle` → `P2LDistPerpend` → `P2LDistMin` → `P2LDistMax` | `0x18000ae50` ProcessOutput；`MeasureCalibMatrix` 只在 `this[0xe4]≠0` 时写 9 个 float，并对线起点/终点与点做 CalibTrans |

验证：工具工程 Release 0 错误（仅 1 条框架遗留 `SYSLIB0037` 警告）；宿主 `SunEyeVision.slnx` Release
0 错误（37 条警告均为框架层既有）；产物 `artifacts/Release/SunEyeVision/Module(sp)/x64/Measurement/IMVSP2LMeasureModu/`
含 9 份声明/图标文件（哈希与源包一致）与 `IMVSP2LMeasureModuCs.dll`（SHA256 `7815ECF836DA958B…`，
与构建输出逐字节一致）；`artifacts/calipertest` 248 项 ALL PASS，新增 `p2lmeasure.*` 31 项
（垂足/垂直距离/最近/最远距离、上下与斜向角度、直线角度、分段/线性两种角度范围及归一化边界、
6 组判据越界与边界、退化直线、物理坐标系与非法枚举拒绝）。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：参数页「按点/按坐标」「按线/按点/按坐标」切换、测量线/点/垂足/文本/
  数据表绘制、`ModuStatus` 状态条未实机走查；
- 垂足、最近/最远距离与角度算式**未取得 `MVD_Algorithm.dll` 算法 `0x195` 逐行证据**（52MB 镜像导入两次超时）：
  按「垂足=点到无限长直线的投影、最近=点到线段最近点（垂足在线段内取垂距，否则取较近端点）、最远=到较远端点的距离」
  实现，角度按 `atan2(footY-pointY, footX-pointX)` + `fmod(180)` 复刻，**不声称与原生逐位一致**；
- 输入直线起点与终点重合时模块抛 `InvalidOperationException`（垂足与到线距离无定义），原生该分支未取证；
- **物理坐标系未迁移**：`ChooseCoordinate=SpecCor` 或已连接 `CalibMatrix` 时模块直接抛 `NotSupportedException`，
  `MeasureCalibMatrix` 在当前实现下恒为空；
- `ModuStatus` 由模块按判据写入，但执行引擎在模块返回后仍会按「无异常即 OK」重写该端口（平台级缺口，非本工具特有）。

反编译取证产物（`artifacts/` 已被 gitignore，不入库）：`artifacts/decomp/p2l/main/`（`IMVSP2LMeasureModu.dll`
全量 395 份伪代码）、`artifacts/decomp/p2l/cpp/all/`（`MVDP2LMeasureCpp.dll` 88 份）、
`artifacts/decomp/p2l/cs/IMVSP2LMeasureModuCs.decompiled.cs`。

## 线线测量工具迁移（2026-12-08，本工作区 `feature/parallel-dev`）

`Measurement/IMVSL2LMeasureModu` 按同族链路迁移：工具工程 `tools/SunEyeVision.Tool.L2LMeasure/`
（`AssemblyName=IMVSL2LMeasureModuCs`），声明包复制到 `modules/Measurement/IMVSL2LMeasureModu/`
（9 份文件与原厂逐份 SHA256 一致）。输入为两条直线（各起点/终点），输出交点、两条线角度、夹角、
绝对距离与 5 个角度标识点，4 组判据写 `ModuStatus`。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 声明包完整性 | 5 份 xml + `ToolItemInfo.xml` + 3 张 png 与原厂同目录逐份哈希一致 | `IMVSL2LMeasureModu.xml` `F72FAAAA2AB9`、`…Algorithm.xml` `11739A3240B6`、`…AlgorithmTab.xml` `9594D5CA9BD2`、`…Cs.xml` `081AC1A3AF79`、`…Display.xml` `8EE8D8FA10CC`、`ToolItemInfo.xml` `E048EF1BC527`、3 张 png `5DEAB6D7EC3D`/`7FBCDA36A259`/`3C09C5761A50` |
| 端口结构 | 输入：`InputImage`(IMAGE)、`Input Line 1`/`Input Line 2`(LINE，各含起点/终点 POINT 与 4 个 float)、`Position Correction Info`(FIXTURE)、`CalibMatrix`(float 数组)。输出：`ModuRunTime`/`ModuStatus`、`MeasureLine1`/`MeasureLine2`(LINE)、`InputLine1Angle`/`InputLine2Angle`、`Intersection`(POINT `L2LPointInterX/Y`)、`L2LAngle`、`L2LAbsDist`、`ShowAnglePoint1–5`、`DetectCaliperBox1/2`(ROIBOX 数组)、两个 `Visible=false` 的 FIXTURE/标定输出 | `IMVSL2LMeasureModu.xml:29-230` |
| 主链顺序 | `GetProcessCalibMatrixInput` → 按 `this+0x1e8` 分派（0=订阅 `GetProcessInput`、非 0=`FindProcess`）→ `ProcessAlg` → `LimitJudge` → `ProcessOutput` → `OutputExtra`（按 TransmitInfo 声明逐类型透传，本包该段为空） | `IMVSL2LMeasureModu.dll`（SHA256 `595045EBA2258018…`）`0x180019190` Process、`0x1800261a0` OutputExtra |
| 来源选择 | `SourceSelect` 只接受 0/1：0=`RunParam_Subscribe`（订阅两条线）、1=`RunParam_Draw`（直线卡尺 1/2）；声明默认值 1；选 1 时参数页隐藏两条线输入、显示 ROI 区域与线型选择 | `0x180022ad0` SetParam（`local_100==0\|\|==1` 才落 `this+0x1e8`，否则 `-0x1fffffff`）；`IMVSL2LMeasureModuAlgorithm.xml:8-10,147-150`；`…AlgorithmTab.xml:11-59` |
| 输入读取 | 先读输入图像（失败记 `GetInputImage`），再依次读 `Line1PointStartX/Y`、`Line1PointEndX/Y`、`Line2PointStartX/Y`、`Line2PointEndX/Y`；四条齐备才置在位标志（线 1 `+0x94`、线 2 `+0x98`）；两条线任一不在位时 `Process` 返回 `0xE0000309`，不做单线降级 | `0x180015ab0` GetProcessInput；`0x180019190`（`local_34`/`local_30` 判断与 `-0x1ffffcf7`） |
| 标定输入 | 默认 `this[0x174]=0`；`CalibMatrix` 存在且非空时读 9 个 float 到 `this+0x150` 并置 `this[0x174]=1`，同时取标定基本参数 | `0x180015850` GetProcessCalibMatrixInput |
| 算法执行 | 用线 1 起点/终点建线段实例、写入后建线 2 并写入；输出结构 `+4` 写返回码、`+8` 写耗时(ms)、`+0` 写成功标志（1/0） | `0x1800161c0` ProcessAlg |
| 算法壳与内核 | 算法壳 `MVDL2LMeasureCpp.dll`（SHA256 `ECBDB6B6CB9EDBD2…`）取两条线起点/终点/角度共 10 个浮点，调 `MVD_Algorithm_Process(handle,0x193,&in,&out)`；结果对象 `+8` 交点 X、`+0xc` 交点 Y、`+0x10` 夹角、`+0x14` 垂直距、`+0x18` 绝对距 | `FUN_180001d90`（`L2LMeasureCpp.h` 的 GetInterPoint/GetAngle/GetVerticalDist/GetVerticalAbsDist） |
| 角度范围 | `GetNormalizeAngleType()==0` 时对夹角 `fmod(180)`：`<-90` 加 180、`>=90` 减 180；`OutputAngleRange==1` 映射为该参数 1（-180..180），否则 0（-90..90） | `FUN_180001d90:107-120`；`0x180022ad0:1328-1385`；托管枚举 `…Cs.decompiled.cs:261-273` |
| 判据顺序与容差 | InterX→InterY→Angle→AbsDist；块基址 `+0x14`/`+0x20`/`+0x2c`/`+0x38`，每块 12 字节 `{enable, low, high}`；每项「使能 && (值 < Low-1.1920929e-07 \|\| High+1.1920929e-07 < 值)」即 NG，逐项与进状态 | `0x1800167e0` LimitJudge；`FUN_18000fe70`；`0x180022ad0` 的 `InterXLimitEnable`→`+0x14`、`InterYLimitEnable`→`+0x20`、`AngleLimitEnable`→`+0x2c`、`DistLimitEnable`→`+0x38` |
| 输出字段与顺序 | `ModuStatus` 先写（NG 时就此返回，不再写后续项）→ 直线 1 起点/终点 → `InputLine1Angle` → 直线 2 起点/终点 → `InputLine2Angle` → `L2LPointInterX/Y` → `L2LAngle` → `L2LAbsDist` → `ShowAnglePoint1–5` | `0x180016b20` ProcessOutput；耗时走 `VM_M_SetModuleRuntimeInfo` 而非端口 |
| 角度标识点选点 | 两线角度用 `atan2(yEnd-yStart, xEnd-xStart)*57.29578` 现算；交点 X 落在该线 X 区间内且距终点 ≥100px 时取「交点 + 沿角度 1px」，<100px 取「终点 + 沿角度 100px」，区间外按离哪个端点更近取「终点+100px」或「交点/终点」；点 3 恒为交点 | `0x180016b20:486-651`（含四个提前返回：夹角≈0 且交点≈原点、四个坐标两两相同、夹角差≈0、夹角差≈180） |
| 参数值域 | 交点 X/Y [-99999,99999]、角度 [-180,180]、距离 [0,99999]；`ImageCor=1`/`SpecCor=2`；`RangeSegment=0`/`RangeLinear=1` | `…Cs.decompiled.cs:96-107,261-273,661-676,706-721,751-811` |
| 量的定义 | 夹角为两线相交的（锐）角，从直线 1 到直线 2 顺时针为正、逆时针为负；绝对距离为两条线起点和终点（共 4 点）到对线垂直距离的平均值；模块状态 0=NG、1=OK | 帮助页 `Applications/Help/CH/GUID-B65A34E9-AFE3-404F-8CAF-189DD94871B5.html` |

验证：工具工程 Release 0 错误（仅 1 条框架遗留 `SYSLIB0037` 警告）；宿主 `host/SunEyeVision/SunEyeVision.csproj`
Release 0 错误（21 条警告均为既有）；产物 `artifacts/Release/SunEyeVision/Module(sp)/x64/Measurement/IMVSL2LMeasureModu/`
含 9 份声明/图标文件（哈希与源包一致）与 `IMVSL2LMeasureModuCs.dll`（SHA256 `41C6B00404E3A132…`，
与构建输出逐字节一致）；`artifacts/calipertest` ALL PASS，新增 `l2lmeasure.*` 36 项
（交点/两线角度/线性与分段夹角、绝对距离、5 个角度标识点的真实端点与延伸点、两种提前返回抑制、
分段与线性归一化边界、4 组判据越界与边界、平行与退化直线、物理坐标系与非法枚举拒绝）。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：参数页来源选择（订阅/绘制）切换、线输入方式、ROI 区域、
  5 个角度标识点与卡尺框绘制、`ModuStatus` 状态条未实机走查；
- **绘制方式未迁移**：`SourceSelect=1` 需要直线卡尺 1/2 查找与拟合链（`FindProcess`、`LineChoose`），
  本工具抛 `NotSupportedException`；而声明默认值就是 1，默认配置直接运行会报错，需手工改为订阅；
- **物理坐标系未迁移**：`ChooseCoordinate=SpecCor` 或已连接 `CalibMatrix` 时直接抛 `NotSupportedException`，
  `MeasureCalibMatrix` 在当前实现下恒为空；输入侧的 `Position Correction Info`（FIXTURE）原厂 `Process`
  主链未读取（仅声明），本工具也未实现位置修正；
- 交点、夹角、绝对距离**未取得 `MVD_Algorithm.dll` 算法 `0x193` 逐行证据**（52MB 镜像导入超时）：
  按「两无限长直线解析交点、`atan2` 差的顺时针有号夹角 + fmod(180) 归一、四端点对线垂距平均」实现，
  **不声称与原生逐位一致**；两线严格平行（分母为 0）时抛 `InvalidOperationException`，原生内核在平行输入下
  的返回值未取证；
- 角度标识点伪码已全解，但原厂**帮助页口径与实现不一致**（文档称点 1/点 2 为直线 1 起点/终点，实现按交点
  所在区间选取端点或沿角度延伸点），本工具按反编译代码实现并在类注释中标注该差异；
- `ModuStatus` 由模块按判据写入，但执行引擎在模块返回后仍会按「无异常即 OK」重写该端口（平台级缺口，非本工具特有）。

反编译取证产物（`artifacts/` 已被 gitignore，不入库）：`artifacts/decomp/l2l/main/funcs/`（主链 5 段）、
`artifacts/decomp/l2l/main/all/`（`IMVSL2LMeasureModu.dll` 689 份）、`artifacts/decomp/l2l/cpp/all/`
（`MVDL2LMeasureCpp.dll`）、`artifacts/decomp/l2l/setparam/`、`artifacts/decomp/l2l/outextra/`、
`artifacts/decomp/l2l/cs/IMVSL2LMeasureModuCs.decompiled.cs`。

并行状态提示：本批开工时本工作区 `SunEyeVision.slnx` 已被并发写坏（正文夹入 `oject Path=…`、
`d:/MyWork/…/controls$0` 等碎片，已不是合法 XML），非本线改动，本线未触碰该共享文件；
因此宿主验证改用 `host/SunEyeVision/SunEyeVision.csproj` 而非解决方案构建。另：`gateway/SunEyeVision.GateWay.Server`
新增的 `System.IO.Ports` 包引用在 `--no-restore` 下会报 CS1069，需先还原；与本批无关。

## 圆圆测量工具迁移（2026-12-08，本工作区 `feature/parallel-dev`）

`Measurement/IMVSC2CMeasureModu` 按同族链路迁移：工具工程 `tools/SunEyeVision.Tool.C2CMeasure/`
（`AssemblyName=IMVSC2CMeasureModuCs`），声明包复制到 `modules/Measurement/IMVSC2CMeasureModu/`
（9 份文件与原厂逐份 SHA256 一致）。输入为两个圆（圆心 + 半径），输出两圆心距、圆心连线角度、
两个交点、位置关系文本，6 组判据写 `ModuStatus`。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 声明包完整性 | 5 份 xml + `ToolItemInfo.xml` + 3 张 png 与原厂同目录逐份哈希一致 | `IMVSC2CMeasureModu.xml` `E595B30AEB99`、`…Algorithm.xml` `A4A8DE1EFC68`、`…AlgorithmTab.xml` `2A0BD781508C`、`…Cs.xml` `3B4CD853DFD3`、`…Display.xml` `E7A2A419E49E`、`ToolItemInfo.xml` `53BFB4F46ADB`、3 张 png `4DCCEFCF473E`/`1E2F8F67D359`/`C9580E27D601` |
| 端口结构 | 输入：`InputImage`(IMAGE)、`InputCircleAnnulus1/2`(ROIANNULUS，含 `CircleCenterPoint1/2` POINT 与 `InputCircle1/2Radius`/`InnerRadius`/`StartAngle`/`AngleExtend`)、`Position Correction Info`(FIXTURE)、`CalibMatrix`(float 数组)；`InputCircle1/2`(CIRCLE) 在 xml 里是注释掉的。输出：`ModuRunTime`/`ModuStatus`、`MeasureCircle1/2`(CIRCLE)、`MeasureCircleAnnulus1/2`(ROIANNULUS)、`Intersection 1/2`(POINT `PointInter1x/y`、`PointInter2x/y`)、`Angle`、`Dist`、`C2CType`(string)、`DetectCaliperBox1/2`(ROIBOX 数组)、`Visible=false` 的位置修正与 `MeasureCalibMatrix` | `IMVSC2CMeasureModu.xml:29-239` |
| 主链顺序 | `GetProcessCalibMatrixInput` → 按 `this+0x3e0` 分派（0=订阅 `GetProcessInput`、非 0=`FindProcess`）→ 两圆在位标志任一为 0 返回 `0xE0000309` → `ProcessAlg` → `LimitJudge` → `ProcessOutput` → `OutputExtra` | `IMVSC2CMeasureModu.dll`（SHA256 `10F4B40B4548…`）`0x18000d9f0` Process |
| 来源选择 | `SourceSelect` 只接受 0/1，读入后写 `this+0x3e0`，>=2 返回 `0xE0000001`；0=订阅、1=绘制（圆卡尺 1/2）；声明默认值 1 | `0x180014960` SetParam（`SourceSelect` 分支）；`IMVSC2CMeasureModuAlgorithm.xml` `SourceSelect=1` |
| 输入读取 | 先经 `FUN_1800080c0` 读输入图像（失败记 `GetInputImage`）；再依次读 `InputCircle1Radius`、`InputCircle1CenterX`、`InputCircle1CenterY`（三者齐备才置圆 1 在位标志 `+0x74`），再忽略返回值读 `InputCircle1InnerRadius`/`StartAngle`/`AngleExtend`；圆 2 同序（`+0x78`）；图像在位标志 `+0x70` | `0x18000baa0` GetProcessInput |
| 弧段限制 | `\|InnerRadius\|>0.0001`、`\|StartAngle\|>0.0001`、`AngleExtend` 既非 ≈0 也非 ≈360（容差 0.0001）时返回 `0xE000030E`，即只接受整圆 | `0x18000baa0` 内四组 `-0x1ffffcf2` 返回 |
| 标定输入 | 默认 `this[0x14b74]=0`；`CalibMatrix` 非空时读 9 个 float 到 `this+0x14b50`、置 `this[0x14b74]=1` 并 `SetCalibMatrix`；`ProcessOutput` 只在标志为 1 时输出 `MeasureCalibMatrix` 并对圆心/交点做 `CalibTrans` | `0x18000b590` GetProcessCalibMatrixInput；`0x18000cb00:113-128` |
| 算法执行 | 用两组圆心/半径各 `CreateCircleInstance`，经基本参数 `SetCircle1/SetCircle2` 后 `Run`；输出结构 `+0` 成功标志、`+4` 返回码、`+8` 耗时(ms) | `0x18000c5c0` ProcessAlg；`0x180001da0`（算法壳 Run） |
| 算法壳与内核 | 算法壳 `MVDC2CMeasureCpp.dll`（SHA256 `FE28C5F1796D…`）把两圆心/半径共 6 个 float 送入 `MVD_Algorithm_Process(handle,0x191,&in,&out)`；out 依次为交点 1(x,y)、交点 2(x,y)、角度、距离、关系枚举 | `0x180001da0`；官方头 `C2CMeasureCpp.h` 的 GetInterPoint1/2、GetAngle、GetDist、GetC2CType |
| 角度范围 | `GetNormalizeAngleType()==0` 时对角度 `fmod(180)`：`<-90` 加 180、`>=90` 减 180；`OutputAngleRange==1` 映射归一化类型 1（-180..180），否则 0（-90..90） | `0x180001da0:118-133`；`0x180014960` 的 `OutputAngleRange` 分支；托管枚举 `…Cs.decompiled.cs:111-121` |
| 判据顺序与容差 | InterPoint1.X → InterPoint1.Y → InterPoint2.X → InterPoint2.Y → Angle → Dist；块基址 `+0x14`/`+0x20`/`+0x2c`/`+0x38`/`+0x44`/`+0x50`，每块 12 字节 `{enable, low, high}`；每项「使能 && (值 < Low-1.1920929e-07 \|\| High+1.1920929e-07 < 值)」即 NG，逐项与进 `this+0x10` | `0x18000c8f0` LimitJudge；`0x180014960` 的 `Inter1XLimitEnable`→`+0x14`、`Inter1YLimitEnable`→`+0x20`、`Inter2XLimitEnable`→`+0x2c`、`Inter2YLimitEnable`→`+0x38`、`AngleLimitEnable`→`+0x44`、`DistLimitEnable`→`+0x50` |
| 输出字段与顺序 | `ModuStatus` 先写 →（物理模式 `MeasureCalibMatrix`）→ 圆 1 圆心 X/Y/半径 → 圆环 1 圆心/半径/内径 0/起始角 0/角度范围 360 → 圆 2 与圆环 2 同序 → 交点 1 X/Y → 交点 2 X/Y → `Angle` → `Dist` → `C2CType`；耗时走 `VM_M_SetModuleRuntimeInfo` 而非端口 | `0x18000cb00` ProcessOutput；`Dist` 端口名字符串在 `0x1800246d8`（实测字节 `44697374`="Dist"） |
| 位置关系字符串 | 字符串表 1=`Inside`、2=`Inscribe`、3=`Intersect`、4=`Circumscribe`、5=`Outside`；枚举 UNDEFINED=0 时原厂只记 `GetC2CType == 0` 日志、不写该端口 | `0x18000cb00:66-71,389-397`；`MVD_AlgoParamDefine.h` `_MVD_MEASURE_C2C_TYPES__`；帮助页 `GUID-B405EF10-8757-408F-AF44-EC96C69FC259.html` |
| 参数值域 | 交点 X/Y [0,99999]、角度 [-180,180]、距离 [0,99999]；`ImageCor=1`/`SpecCor=2`；`RangeSegment=0`/`RangeLinear=1`；`SourceSelect` 默认 1、`CircleChoose` 默认 1 | `…Cs.decompiled.cs:96-107,111-121`；`IMVSC2CMeasureModuAlgorithm.xml`（55 项默认值） |
| 量的定义 | `Angle`=圆心连线与水平坐标系的角度（连线在水平线下方为负、上方为正）；`Dist`=两个圆心之间的距离（非两交点距离） | `C2CMeasureCpp.h` 的 `GetAngle`/`GetDist` 注释；帮助页“连线线段长度即为两个圆之间的距离”与角度正负说明 |

验证：工具工程 `tools/SunEyeVision.Tool.C2CMeasure/SunEyeVision.Tool.C2CMeasure.csproj` Release 0 错误
（仅 1 条框架遗留 `SYSLIB0037` 警告）；宿主 `host/SunEyeVision/SunEyeVision.csproj` Release 0 错误
（32 条警告均为既有）；产物 `artifacts/Release/SunEyeVision/Module(sp)/x64/Measurement/IMVSC2CMeasureModu/`
含 9 份声明/图标文件（哈希与源包一致）与 `IMVSC2CMeasureModuCs.dll`（SHA256 `D57E7B06A1A0069C…`，
与构建输出逐字节一致）；`host/SunEyeVision/ModulePathGenerate.txt:163` 已含该模块，无共享文件改动；
`artifacts/calipertest` ALL PASS，新增 `c2cmeasure.*` 49 项（相交/外切/内切/内含/外离五分类与文本、
圆心距、水平与斜连线角度及正负、分段归一边界、6 组判据越界与边界、同心退化、物理坐标系与非法枚举拒绝、
负半径拒绝）。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：参数页来源选择（订阅/绘制）切换、圆输入方式、ROI 区域、
  卡尺框与交点显示、`ModuStatus` 状态条未实机走查；
- **绘制方式未迁移**：`SourceSelect=1` 需要圆卡尺 1/2 查找与拟合链（`FindProcess`、`CircleChoose`），
  本工具抛 `NotSupportedException`；而声明默认值就是 1，默认配置直接运行会报错，需手工改为订阅；
- **物理坐标系未迁移**：`ChooseCoordinate=SpecCor` 或已连接 `CalibMatrix` 时直接抛 `NotSupportedException`，
  `MeasureCalibMatrix` 在当前实现下恒为空。原厂其实只在 `CalibMatrix` 存在时输出物理坐标，
  本工具为不冒充物理坐标，把 `SpecCor` 也一并拒绝，属有意收紧；
- 输入侧 `Position Correction Info`（FIXTURE）原厂订阅链 `0x18000baa0` 不读取（仅绘制方式使用），
  本工具同样不消费，与已交付的 L2L 处理一致；
- 交点、角度、距离**未取得 `MVD_Algorithm.dll` 算法 `0x191` 逐行证据**（52MB 镜像导入超时）：
  按两圆解析交点（半弦公式）、`atan2(dy,dx)` 角度 + fmod(180) 归一、圆心距实现，
  位置关系按标准几何五分类，**不声称与原生逐位一致**；交点 1/2 的先后次序、相切时两点重合方式、
  同心退化归类为“内含”均属推断；
- 临界判定沿用模块统一的 `1.1920929e-07` 容差；原生内核对“外切/内切”的容差口径未取证，
  极接近相切的输入可能出现分类差异；
- `ModuStatus` 由模块按判据写入，但执行引擎在模块返回后仍会按「无异常即 OK」重写该端口（平台级缺口，非本工具特有）。

反编译取证产物（`artifacts/` 已被 gitignore，不入库）：`artifacts/decomp/c2c/main/functions/`
（`IMVSC2CMeasureModu.dll` 全部非外部函数 33 份，含 Process/GetProcessInput/ProcessAlg/LimitJudge/ProcessOutput）、
`artifacts/decomp/c2c/cpp/functions/`（`MVDC2CMeasureCpp.dll` 非外部函数 88 份，含 `0x180001da0`）、
`artifacts/decomp/c2c/cpp/decompile-index.json`、`artifacts/decomp/c2c/main/decompile-index.json`、
`artifacts/decomp/c2c/cs/IMVSC2CMeasureModuCs.decompiled.cs`（ilspycmd 反编译，1163 行）。

## 线圆测量工具迁移（2026-12-08，本工作区 `feature/parallel-dev`）

`Measurement/IMVSL2CMeasureModu` 按同族链路迁移：工具工程 `tools/SunEyeVision.Tool.L2CMeasure/`
（`AssemblyName=IMVSL2CMeasureModuCs`），声明包复制到 `modules/Measurement/IMVSL2CMeasureModu/`
（9 份文件与原厂逐份 SHA256 一致）。输入为一条直线（起点 + 终点）与一个圆（圆心 + 半径），
输出垂足、垂直距离、直线与圆的交点、角度，8 组判据写 `ModuStatus`。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 声明包完整性 | 5 份 xml + `ToolItemInfo.xml` + 3 张 png 与原厂同目录逐份哈希一致 | `IMVSL2CMeasureModu.xml` `46A8AD3A8971`、`…Algorithm.xml` `01FF03E64D41`、`…AlgorithmTab.xml` `F2805778E979`、`…Cs.xml` `7862569F0D3B`、`…Display.xml` `AFCFF7AA7B8B`、`ToolItemInfo.xml` `605915B5F60A` |
| 端口结构 | 输入：`InputImage`(IMAGE)、`Input Line`(LINE，含 `LineStartPoint`/`LineEndPoint` POINT 的 `LinePointStartX/Y`、`LinePointEndX/Y`)、`InputCircleAnnulus`(ROIANNULUS，`CircleCenterPoint` POINT 的 `CircleCenterX/Y` + `CircleRadius`/`InnerRadius`/`StartAngle`/`AngleExtend`)、`Position Correction Info`(FIXTURE)、`CalibMatrix`(float 数组)；`Input Circle`(CIRCLE) 在 xml 里是注释掉的。输出：`ModuRunTime`/`ModuStatus`、`MeasureLine`(LINE)、`InputLineAngle`、`MeasureCircle`(CIRCLE，`Visible=false`)、`MeasureCircleAnnulus`(ROIANNULUS)、`Intersection 1/2`(POINT `PointInter1x/y`、`PointInter2x/y`)、`Foot Point`(POINT `PointProjx/y`)、`Angle`、`Dist`、`DetectCaliperBox1/2`(ROIBOX 数组)、`Visible=false` 的位置修正与 `MeasureCalibMatrix` | `IMVSL2CMeasureModu.xml:29-231` |
| 主链顺序 | `GetProcessCalibMatrixInput` → 按 `this+0x3fc` 分派（0=订阅 `GetProcessInput`、非 0=`FindProcess`）→ 直线在位标志 `+0x84` 与圆在位标志 `+0x88` 任一为 0 返回 `0xE0000309` → `ProcessAlg` → `LimitJudge` → `ProcessOutput` → `OutputExtra` | `IMVSL2CMeasureModu.dll`（SHA256 `833258C325F85C0D…`）`0x180018e10` Process |
| 来源选择 | `SourceSelect` 只接受 0/1，读入后写 `this+0x3fc`，其他返回 `0xE0000001`；0=订阅、1=绘制（直线/圆查找）；声明默认值 1 | `0x180022f10` SetParam（`SourceSelect` 分支 `:1730-1737`）；`IMVSL2CMeasureModuAlgorithm.xml` `SourceSelect=1` |
| 输入读取 | 先读输入图像；再依次读 `LinePointStartX/Y`、`LinePointEndX/Y`（四点齐备才置直线在位 `+0x84`）、`CircleRadius`、`CircleCenterX/Y`（三者齐备才置圆在位 `+0x88`），再忽略返回值读 `CircleInnerRadius`/`CircleStartAngle`/`CircleAngleExtend`（缺失按 0） | `0x180015e30` GetProcessInput |
| 弧段限制 | `\|InnerRadius\|>0.0001`、`\|StartAngle\|>0.0001`、`AngleExtend` 既非 ≈0 也非 ≈360（容差 0.0001）时返回 `0xE000030E`，即只接受整圆 | `0x180015e30` 内三组 `-0x1ffffcf2` 返回 |
| 标定输入 | 默认 `this[0x14b6c]=0`；`CalibMatrix` 非空时读 9 个 float 到 `this+0x14b48`、置标志并 `SetCalibMatrix`；`ProcessOutput` 仅在 `ChooseCoordinate=="2"` 且标志为 1 时输出 `MeasureCalibMatrix` 并对直线两点与圆心做 `CalibTrans` | `0x180015750` GetProcessCalibMatrixInput；`0x180017260:156-185` |
| 算法执行 | `CreateLineSegmentInstance` + `CreateCircleInstance`，经基本参数 `SetLine`/`SetCircle` 后 `Run`；输出结构 `+0` 成功标志、`+4` 返回码、`+8` 耗时(ms) | `0x1800166e0` ProcessAlg；`0x180001da0`（算法壳 Run） |
| 算法壳与内核 | 算法壳 `MVDL2CMeasureCpp.dll`（SHA256 `950318ADB2996F77…`）把直线两点 + 直线角度、圆心 + 半径共 8 个 float 送入 `MVD_Algorithm_Process(handle,0x192,&in,&out)`；out 依次为交点 1(x,y)、交点 2(x,y)、垂足(x,y)、角度、距离 | `0x180001da0`；官方头 `L2CMeasureCpp.h` 的 GetInterPoint1/2、GetProjectPoint、GetAngle、GetDist |
| 角度范围 | `GetNormalizeAngleType()==0` 时对角度 `fmod(180)`：`<-90` 加 180、`>=90` 减 180；`OutputAngleRange==1` 映射归一化类型 1（-180..180），否则 0（-90..90）；枚举 `MVD_NORMALIZE_ANGLE_TYPE_90=0`/`_180=1` | `0x180001da0:118-130`；`0x180022f10` 的 `OutputAngleRange` 分支；`MVD_AlgoParamDefine.h:245-249`；托管枚举 `…Cs.decompiled.cs:111-121` |
| 判据顺序与容差 | InterPoint1.X → InterPoint1.Y → InterPoint2.X → InterPoint2.Y → Angle → Dist → Project.X → Project.Y；块基址 `+0x14`/`+0x20`/`+0x2c`/`+0x38`/`+0x44`/`+0x50`/`+0x5c`/`+0x68`，每块 12 字节 `{enable, low, high}`；每项「使能 && (值 < Low-1.1920929e-07 \|\| High+1.1920929e-07 < 值)」即 NG，逐项与进 `this+0x10` | `0x180016c40` LimitJudge；`0x180022f10` 的 `Inter1XLimit*`→`+0x14`、`Inter1YLimit*`→`+0x20`、`Inter2XLimit*`→`+0x2c`、`Inter2YLimit*`→`+0x38`、`AngleLimit*`→`+0x44`、`DistLimit*`→`+0x50`、`ProjXLimit*`→`+0x5c`、`ProjYLimit*`→`+0x68` |
| 输出字段与顺序 | `ModuStatus` 先写 →（`ChooseCoordinate=="2"` 且已标定时 `MeasureCalibMatrix`）→ 直线起点 X/Y、终点 X/Y → `InputLineAngle` → 圆心 X/Y → 圆半径 → 圆环圆心/半径/内径 0/起始角 0/角度范围 360 → 交点 1 X/Y → 交点 2 X/Y → 垂足 X/Y → `Angle` → `Dist`；判据越界（状态 0）时除 `ModuStatus` 外整组不写；耗时走 `VM_M_SetModuleRuntimeInfo` | `0x180017260:150-400`；`Dist` 端口名字符串 `0x18003e120`（实测"Dist"） |
| 量的定义 | 距离=圆心到直线的垂直距离（无限延长线）；垂足=圆心在直线上的投影；角度=圆心→垂足向量与 x 轴正半轴夹角（实测圆心在水平线上方为 -90°，与帮助页“垂点到圆心向量”文字方向相反，以探针实测为准）；`InputLineAngle`=直线相对水平线角度（顺时针为正，范围 (-180,180]） | 官方头 `L2CMeasureCpp.h`；帮助页 `GUID-D1E73475-679F-4019-B38E-35F59B422EA7.html`；原厂 SDK 探针 `artifacts/l2cprobe` 24 个用例 |
| 边界行为 | 不相交时交点 1/2 = (0,0)，垂足/角度/距离照算；相切时两点均等于垂足；交点次序按 X 升序，X 相同时按起点→终点方向（竖直直线正反向次序相反）；直线长度 < 1e-5 或半径 == 0 返回 `0x10000019`，半径 < 0 返回 `0x80100005` | 探针实测：`artifacts/l2cprobe/probe.cpp`（水平/竖直/斜线、正反向、相切、无交点、圆心在线上、1e-6/1e-5 短直线、半径 0/负） |
| 参数值域 | `ImageCor=1`/`SpecCor=2`；`RangeSegment=0`/`RangeLinear=1`；`SourceSelect` 默认 1、`LineChoose` 默认 1；八组判据默认 Low/High 见 Algorithm.xml（交点与垂足 0..99999、角度 -180..180、距离 0..99999） | `…Cs.decompiled.cs:96-121`；`IMVSL2CMeasureModuAlgorithm.xml`（`LineChoose` 只存字符串 `this+0x14af0`，执行链不读取） |

验证：工具工程 `tools/SunEyeVision.Tool.L2CMeasure/SunEyeVision.Tool.L2CMeasure.csproj` Release 0 错误
（仅 1 条框架遗留 `SYSLIB0037` 警告）；宿主 `host/SunEyeVision/SunEyeVision.csproj` Release 0 错误
（32 条警告均为既有）；产物 `artifacts/Release/SunEyeVision/Module(sp)/x64/Measurement/IMVSL2CMeasureModu/`
含 9 份声明/图标文件（哈希与源包一致）与 `IMVSL2CMeasureModuCs.dll`（SHA256 `7C74DC3E327AFFCF…`，
与构建输出逐字节一致）；`host/SunEyeVision/ModulePathGenerate.txt:167` 已含该模块，无共享文件改动；
`artifacts/calipertest` ALL PASS，新增 `l2cmeasure.*` 42 项（相交/相切/不相交、圆心在线上、垂足与距离、
水平/竖直/斜线角度与正负、线段/斜线正反向次序、直线角度、分段归一边界、8 组判据越界与边界、
物理坐标系与非法枚举拒绝、负半径/半径 0/退化直线拒绝）。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：参数页来源选择（订阅/绘制）切换、直线/圆订阅方式、
  交点与垂足显示、`ModuStatus` 状态条未实机走查；
- **绘制方式未迁移**：`SourceSelect=1` 需要直线查找/圆查找与拟合链（`FindProcess`、`LineChoose`），
  本工具抛 `NotSupportedException`；而声明默认值就是 1，默认配置直接运行会报错，需手工改为订阅；
- **物理坐标系未迁移**：`ChooseCoordinate=SpecCor` 或已连接 `CalibMatrix` 时直接抛 `NotSupportedException`，
  `MeasureCalibMatrix` 在当前实现下恒为空。原厂其实只在该标志为 1 且坐标系为 2 时输出物理坐标，
  本工具为不冒充物理坐标，把 `SpecCor` 也一并拒绝，属有意收紧；
- 输入侧 `Position Correction Info`（FIXTURE）原厂订阅链 `0x180015e30` 不读取（仅绘制方式使用），
  本工具同样不消费，与已交付的 L2L/C2C 处理一致；
- 输入图像原厂 `GetProcessInput` 会先读（失败记 `GetInputImage`），但订阅链的几何计算不消费图像；
  本工具与 C2C 一致不校验 `InputImage`；
- 交点、角度、距离**未取得 `MVD_Algorithm.dll` 算法 `0x192` 逐行证据**（52MB 镜像导入超时）：
  按解析几何实现（半弦公式、`atan2`、叉积垂距），输出前用 double 中间值转 float，
  边界行为按原厂 SDK 探针实测对齐，**不声称与原生逐位一致**；
- 交点次序“X 升序、竖直按方向”是 12 个探针用例归纳的口径（水平/斜线正反向、竖直正反向、圆心在线上），
  未覆盖全部退化组合（例如两端点 X 差落在 float 同值边界时的排序）；
- `ModuStatus` 由模块按判据写入，但执行引擎在模块返回后仍会按「无异常即 OK」重写该端口（平台级缺口，非本工具特有）。

反编译与探针取证产物（`artifacts/` 已被 gitignore，不入库）：`artifacts/decomp/l2c/main/functions/functions/`
（`IMVSL2CMeasureModu.dll` 非外部函数 701 份，含 Process/GetProcessInput/ProcessAlg/LimitJudge/ProcessOutput/SetParam）、
`artifacts/decomp/l2c/cpp/functions/`（`MVDL2CMeasureCpp.dll` 非外部函数 90 份，含 `0x180001da0`）、
`artifacts/decomp/l2c/cpp/decompile-index.json`、`artifacts/decomp/l2c/main/decompile-index.json`、
`artifacts/decomp/l2c/cs/IMVSL2CMeasureModuCs.decompiled.cs`（ilspycmd 反编译，1221 行）、
`artifacts/l2cprobe/probe.cpp` + `artifacts/l2cprobe/out/probe.exe`（直接链接原厂 `MVDL2CMeasureCpp.lib`/`MVDShapeCpp.lib`，
运行时仅用原厂 `Runtime\x64` 下 DLL；24 个用例覆盖正反向、相切、无交点、边界错误码）。

## 任务计划重排（2026-12-08，按控件基础缺口）——已并入总表

原表已删除，保留唯一仍有用的证据：`FormatModuleControl.dll` 的 `Apps.XmlParser.ParamTab.Format` 控件
（`DisplayType "FormatConfig"`）在本方参数页框架内没有解析类，节点创建走 `BaseNode.cs` 的 `ActivatorWrap.CreateInstance`
反射实例化，缺类型即无法构建参数页。该缺口随逻辑工具整类派给 A 线（`T26 FormatModule`）。
「第 2 档整体推后等控件」的结论已被「逻辑工具整类派工 + 放开 A 线共享层」取代。

## 旋转计算工具迁移（2026-12-08，本工作区 `feature/parallel-dev`）

`Calculation/IMVSRotateCalculateModu` 按「输入类型分派 + 逐点/直线两端旋转」迁移：工具工程
`tools/SunEyeVision.Tool.RotateCalculate/`（`AssemblyName=IMVSRotateCalculateModuCs`），声明包复制到
`modules/Calculation/IMVSRotateCalculateModu/`（9 份文件与原厂逐份 SHA256 一致）。无图像算法、无 ROI/掩膜，
只做几何变换与端口回填。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 声明包完整性 | 5 份 xml + `ToolItemInfo.xml` + 3 张 png 与原厂同目录逐份哈希一致 | `IMVSRotateCalculateModu.xml` `75036F759810163B`、`…Algorithm.xml` `69632AD7893A631B`、`…AlgorithmTab.xml` `8BE4B4DFFEADF411`、`…Cs.xml` `7BB190FC37AAABB9`、`…Display.xml` `1635CA8BA57A5B6A`、`ToolItemInfo.xml` `DDD8273B4F6CC2BE`；图标 `AA1CAB2BEB5DBFF2`/`60555172A6B13C73`/`7D058C430158029F` |
| 端口结构 | 输入：`InputImage`(IMAGE，本链不消费)、`Input Point`(POINT，`PointX`/`PointY` 非强制)、`Input Line`(LINE，`LineStartPoint`/`LineEndPoint` 各含 `LinePointStartX/Y`、`LinePointEndX/Y`)、`RotateCenter`(POINT `RotatePointX/Y` 强制)、`Angle`(float 强制)；输出：`ModuRunTime`/`ModuStatus`、`InputOut Point`(POINT 数组，`Visible=false`)、`InputOut Line`(LINE，`Visible=false`)、`InOutRotateCenter`(POINT，`Visible=false`)、`OutPoint`(POINT 数组)、`OutLine`(LINE) | `IMVSRotateCalculateModu.xml:29-124` |
| 执行链 | `GetProcessInput`(0x18001e770) → `ProcessAlg`(0x18001f120) → `ProcessOutput`(0x18001f470)，入口 `Process` 0x18001fc60 | `IMVSRotateCalculateModu.dll`（SHA256 `5BB7F4DFAA80318F…`，207872 B）导出表 |
| 旋转公式 | `rad=(float)((double)(angle/180f)*PI)`；`c=cosf(rad)`、`s=sinf(rad)`；`outX=((px-cx)*c-(py-cy)*s)+cx`、`outY=(s*(px-cx)+(py-cy)*c)+cy` | `RotateAngleCalculate` 0x18001f040；常量按字节核对：`0x180028e78`=float 180（`00003443`）、`0x180028e40`=double PI（`182d4454fb210940`） |
| 分支与状态 | `ProcessAlg` 按 `this+0x15d98`（InputType）分派：0=遍历 `IN+0x2c` 个点逐点旋转、1=只转直线起点与终点；任一次失败置状态 `this+0x15d94`=0，全部成功置 1；结果结构写点数 `OUT+0x1c`、返回码 `OUT+0x24`、耗时 ms `OUT+0x28` | `0x18001f120` |
| 输入读取与拒绝 | 按点模式先读 `PointX[0]`/`PointY[0]` 并比较元素数，不等返回 `0xE000050E`；再按索引读全部；按线模式依次读 `LinePointStartX/Y`、`LinePointEndX/Y`；再读 `RotatePointX/Y`、`Angle`（索引 0）；`\|Angle\|>10000` 返回 `0xE0000001`；缺失/非法返回 `0xE0000000`/`0xE0000001` | `0x18001e770` |
| 输出顺序 | `ModuStatus`（`BatchSetInt`）→ `InOutRotatePointX/Y` → 按点模式逐索引写 `InOutPointX/Y`、`OutPointX/Y` → 按线模式写 `InOutLinePointStartX/Y`、`InOutLinePointEndX/Y`、`OutLineStartPointX/Y`、`OutLineEndPointX/Y`；状态≠1 时除 `ModuStatus` 与运行时间外整组不写；耗时交 `VM_M_SetModuleRuntimeInfo(*(this+8), &OUT+0x28)` | `0x18001f470` |
| 参数 | `Algorithm.xml` 只有 `InputType`（`DefaultValue=0`）；`SetParam` 也只解析 `InputType`（`sscanf_s "%d"`），其余交 `FUN_180011ee0`；`SetAllParamList` 最多转发 0x100 项到 vtable+0x18 | `IMVSRotateCalculateModuAlgorithm.xml:3-6`；`0x180020330`、`0x180020450` |
| 实现口径 | 公式按 float 逐步复刻（`angle/180f`→double×π→转 float→`MathF.Cos/Sin`）；`InputType` 按 `0x`/十进制双形态解析；点数不等、空点集、缺直线、`\|angle\|>10000` 抛 `InvalidOperationException`，非法 `InputType` 抛 `NotSupportedException`，不钳位不降级 | `tools/SunEyeVision.Tool.RotateCalculate/RotateCalculateAlgorithm.cs:99-161`、`RotateCalculateModule.cs:33-58` |

验证：工具工程 `dotnet build tools/SunEyeVision.Tool.RotateCalculate/SunEyeVision.Tool.RotateCalculate.csproj -c Release`
0 错误（仅 1 条既有框架警告 `SYSLIB0037`，`framework/SunEyeVision.GlobalScript/Host/UserGlobalScriptManger.cs:1357`）；
宿主 `dotnet build host/SunEyeVision/SunEyeVision.csproj -c Release` 0 错误（32 条警告均为既有）；
产物 `artifacts/Release/SunEyeVision/Module(sp)/x64/Calculation/IMVSRotateCalculateModu/` 含 9 份声明/图标
与 `IMVSRotateCalculateModuCs.dll`（SHA256 `924C6F11FA475A9A…`，与 `artifacts/obj/Release/SunEyeVision.Tool.RotateCalculate/`
构建输出逐字节一致，部署 10 个文件）；`host/SunEyeVision/ModulePathGenerate.txt:6` 已含该模块，
本轮无共享文件改动；`artifacts/calipertest` ALL PASS，新增 `rotatecalculate.*` 11 项
（0°/±90°/180° 绕中心、中心回填、多点保序、直线两端、角度越界、空点集、缺直线、非法 InputType、空输入）。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：节点创建、参数页 `InputType` 切换时的端口显隐（原厂 `AlgorithmTab.xml`
  用 `ButtonSelecter` 或枚举切换 `Input Point`/`Input Line` 可见性）、执行状态条与结果端口显示未实机走查；
- **`ModuRunTime` 存在平台级覆盖缺口**：原厂由 `ProcessAlg` 自行计时并交 `SetModuleRuntimeInfo`，
  本平台执行引擎在模块返回后仍按执行耗时写该端口（`framework/SunEyeVision.Core/Sev.Core/SevModule.cs:4137`
  一类归一发布），本工具照既有工具口径自行发布，两侧数值口径可能不同；
- 输出侧 `InputOut Point`/`InputOut Line`/`InOutRotateCenter` 在声明里 `Visible=false`（回填用中间量），
  本工具按原厂 `ProcessOutput` 一并写入，参数页是否显示由声明决定，未做额外屏蔽；
- 按点模式的**元素数上限/批量语义**未做额外限制：原厂读 `PointX[0]` 取元素数后逐个读，
  越过实际元素数即失败；本工具按 `GetValueCount()` 同口径，异常路径已覆盖但不含平台侧数组截断行为；
- `InputImage` 在本链未被消费（`GetProcessInput` 只读几何端口），本工具同口径不校验图像，
  故本工具可在无图像输入的方案里执行，与原厂行为是否完全一致未实机对照。

反编译取证产物（`artifacts/` 已被 gitignore，不入库）：`artifacts/decomp/rotate/native/0x18001*.c`
（`RotateAngleCalculate`/`ProcessAlg`/`ProcessOutput`/`GetProcessInput`/`GetParam`/`SetParam`/`SetAllParamList` 伪代码，
由 `artifacts/extract-pseudo.py` 从 REA 输出落盘）、`artifacts/decomp/rotate/IMVSRotateCalculateModuCs.decompiled.cs`。

## 平行线计算工具迁移（2026-12-08，本工作区 `feature/parallel-dev`）

`Location/IMVSParallelCalculateModu` 按「方式选择分派 + 一条直线/两条平行线」迁移：工具工程
`tools/SunEyeVision.Tool.ParallelCalculate/`（`AssemblyName=IMVSParallelCalculateModuCs`），声明包复制到
`modules/Location/IMVSParallelCalculateModu/`（9 份文件与原厂逐份 SHA256 一致）。纯几何计算，
不依赖 HALCON / WPF / 宿主，仅 Core / Contracts / Data。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 声明包完整性 | 5 份 xml + `ToolItemInfo.xml` + 3 张 png 与原厂同目录逐份哈希一致 | `IMVSParallelCalculateModu.xml` `709ED6E7004F4C51`、`…Algorithm.xml` `571C117C18F0EE46`、`…AlgorithmTab.xml` `FB5670B88B9FF1D3`、`…Cs.xml` `F8198A5051D31A97`、`…Display.xml` `5D2038288B4AF9AF`、`ToolItemInfo.xml` `4D9B2560DC58D882`；图标 `AB7E16B4A544E663`/`2FE6323231C7C196`/`8DE0C3EAF213A33D` |
| 端口结构 | 入：`InputImage`(IMAGE，`InImage`/`InImageWidth`/`InImageHeight`/`InImagePixelFormat` 全强制)、`Input Point`(POINT，`PointX`/`PointY` 非强制)、`Input Line`(LINE，`LineStartPoint`/`LineEndPoint` 各含 `LinePointStartX/Y`、`LinePointEndX/Y` 全强制)；出：`ModuRunTime`、`ModuStatus`、`MeasurePoint`(POINT `InputPointX/Y`)、`MeasureLine`(LINE `InputLineStartPointX/Y`、`InputLineEndPointX/Y`)、`InputLineAngle`(float 非强制)、`ParallelLine`(LINE `ParallelLineStartPointX/Y`、`ParallelLineEndPointX/Y`)、`ParallelLine1`、`ParallelLine2` | `IMVSParallelCalculateModu.xml:29-139` |
| 执行链 | `Process` 0x18000b4e0 → `GetProcessInput` 0x18000a7e0 → `ProcessAlg` 0x18000b7c0 → `ProcessOutput` 0x18000ba40，成功后再 `OutputExtra` 0x18000af60 | `IMVSParallelCalculateModu.dll`（SHA256 `ca04013070d9aadcefb6e8fa7d2d69b4e0e09b21623df8a18352ec638bca9b27`，90112 B）导出表 |
| 直线角度口径 | 两端点重合 → `0xE0000001`；`dx==0` → `dy<=0` 取 `-90` 否则 `+90`；其余 `(float)(((float)atan2(dy,dx)*180.0)/3.1415925)` | `CalP2PAngle2` 0x1800096e0；常量 `0x1800117d8`=double 3.1415925（字节 `4ad8124dfb210940`）、`0x1800101e0`=double 180（`0000000000806640`） |
| 点在线判定 | 水平线：`pointY==endY` 即在线；竖直线：`pointX==endX` 即在线；其余比较 `(pY-sY)/(eY-sY) == (pX-sX)/(eX-sX)`（精确比值、不判线段内）。在线返回 `0xE0000001`，`ProcessAlg` 直接返回不构造平行线并记 `Input point is in Line` | `PointInLine` 0x18000b460 |
| 方式 0 构造 | `slope=tanf(angle/180*3.1415925)` 且 `\|slope\|>=1e6` 钳成 `+1e6`（原件钳位不保号）；`intercept=py-slope*px`；`\|angle\|<0.001` 或 `\|\|angle\|-180\|<0.001` 走竖直分支，结果 `(0,intercept)→(宽,宽*slope+intercept)`；否则取 `x0=(0-intercept)/slope`：`x0<0` 同上分支、`x0<=宽` 取 `(x0,0)→((高-intercept)/slope,高)`、`x0>宽` 取 `(宽,宽*slope+intercept)→(0,intercept)` | `CreateParallelLineByAngleAndPoint` 0x180009860；输出写 `OUT+0xc…0x18`、`OUT+0x1c`=angle、`OUT+0x20`=slope、`OUT+0x24`=intercept |
| 方式 1 构造 | `LineLength<0` → `0xE0000001`；`offset=Length*sqrt(slope²+1)`，`angle<-90` 或 `>90` 取负；`c1=intercept+offset`、`c2=intercept-offset`；`\|angle\|<=45` 或 `>=135` 用 x 域 `(0,c)→(宽,宽*slope+c)` 两条，否则用 y 域 `(-c/slope,0)→((高-c)/slope,高)` 两条 | `CreateParallelLineByLineAndDis` 0x1800099f0；输出写 `OUT+0x28…0x44`、`OUT+0x1c`=angle |
| 输入读取与拒绝 | `GetProcessInput` 先取输入图像（失败即返回），方式 0 再读 `PointX`/`PointY`，最后依次读 `LinePointStartX/Y`、`LinePointEndX/Y`；写 `IN+0x60`=点有效标志、`IN+0x64`=直线有效标志（各叶子元素数恰为 1 才为 1）。`Process`：方式 0 点或直线标志为 0 → `0xE0000309`；方式 1 直线标志≠1 → `0xE0000309`；空句柄 → `0xE0000001` | `0x18000a7e0`、`0x18000b4e0:90-119` |
| 失败码另见 | `SetParam` 对 `WayToChoose>1` 与保留名 `AlogrithmVersion` 返回 `0xE0000007`；未知参数名返回 `0xE000030D`；参数名/数据为空返回 `0xE0000001` | `SetParam` 0x18000c5f0 |
| 输出顺序与模式门控 | 先写 `ModuStatus`（`this+0x10`）并把 `OUT+8`（耗时 ms）交 `VM_M_SetModuleRuntimeInfo(*(this+8),&OUT+8)`；`OUT+0==0` 立即返回不写几何；否则写 `InputLineStartPointX/Y`、`InputLineEndPointX/Y`、`InputLineAngle`；方式 1 只写 `ParallelLine1*`、`ParallelLine2*`，方式 0 只写 `InputPointX/Y` 与 `ParallelLine*` | `ProcessOutput` 0x18000ba40 |
| 动态 IO | `DynamicIOInit` 0x180009c70 只在模块 XML 含 `Input`/`Output` 节点时把 `DynamicInData`/`DynamicOutData` 声明灌入；`OutputExtra` 0x18000af60 只按 `int`/`float`/`string` 在动态表上做输入→输出拷贝。与本方固定端口声明不重复，未实现动态 IO | 见 `artifacts/decomp/parallel/native/NOTES.md` |
| 参数 | `Algorithm.xml`：`WayToChoose`（`DefaultValue=0`）、`LineLength`（`DefaultValue=100`）；参数页 `WayToChoose` 为 `Enumeration`（`PointLine=0x0`/`DistanceLine=0x1`，切换时隐藏 `Dist` 与另一组结果），`LineLength` 为 `Float`（`MinValue=0`、`MaxValue=10000`、`IncValue=0.1`）；托管 `ParamItem("LineLength", 10000.0)` | `IMVSParallelCalculateModuAlgorithm.xml:3-10`、`…AlgorithmTab.xml:11-31,523-536`、`…Cs.xml:157-169,176-184` |
| 实现口径 | 公式逐步按 float 复刻（`angle/180.0*3.1415925` 先算 double 再转 float 送 `MathF.Tan`；`0.0-x` 类与 `/slope` 在 double 内完成后转 float）；`WayToChoose` 支持 `0x`/十进制双形态解析；两端点重合、点在线、间距为负、图像尺寸非法、缺直线、方式 0 缺输入点均抛 `InvalidOperationException`，方式非法抛 `NotSupportedException`，不钳位不降级 | `tools/SunEyeVision.Tool.ParallelCalculate/ParallelCalculateAlgorithm.cs`、`ParallelCalculateModule.cs` |

验证：工具 `dotnet build tools/SunEyeVision.Tool.ParallelCalculate/SunEyeVision.Tool.ParallelCalculate.csproj -c Release`
0 错误（仅 1 条既有 `SYSLIB0037`，`framework/SunEyeVision.GlobalScript/Host/UserGlobalScriptManger.cs:1357`）；
宿主 `dotnet build host/SunEyeVision/SunEyeVision.csproj -c Release` 0 错误（32 条既有警告）；
产物 `artifacts/Release/SunEyeVision/Module(sp)/x64/Location/IMVSParallelCalculateModu/` 部署 10 个文件，
`IMVSParallelCalculateModuCs.dll` SHA256 `F931670F41758F66…`，与 `artifacts/obj/Release/SunEyeVision.Tool.ParallelCalculate/`
构建输出逐字节一致；`host/SunEyeVision/ModulePathGenerate.txt:136` 已含该模块，本轮无共享文件改动；
`artifacts/calipertest` ALL PASS，新增 `parallelcalculate.*` 18 项（水平/竖直±90 角度、方式 0 水平与竖直构造、
输入回填、方式 1 上下偏移、方式 1 竖直线 y 域分支、退化直线、点在线（斜线/水平线）、间距为负、缺直线、
方式 0 缺点、方式非法、空输入）。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：节点创建、参数页 `WayToChoose` 切换时 `Dist` 类目与另一组结果端口显隐、
  执行状态条与结果端口显示均未实机走查；
- **`ModuRunTime` 同一平台级覆盖缺口**：原厂 `ProcessAlg` 自计时并交 `SetModuleRuntimeInfo`，
  平台执行引擎在模块返回后另按执行耗时写该端口（同 `#85` 记录），本工具照既有工具口径自行发布；
- 方式 0 失败（点在线/直线退化）与方式 1 失败时，原厂仍会写 `ModuStatus=0`；本平台口径是抛错中断，
  故 `ModuStatus=0` 这一中间态在本工具不存在（与已交付工具一致）；
- 原厂斜坡钳位把 `-inf` 斜率钳成 `+1e6`（不保号），本工具**原样保留**，属原件行为而非缺陷修正；
- 图像在本链只用于取宽高（`IN+0x04/0x08`），原厂 `CreateParallelLine*` 以图像边界截断平行线；
  本工具要求宽高为正，若图像缺失或尺寸为 0 直接抛错（原厂为取图失败/产出退化线，未逐位对照）；
- `DynamicIOInit` / `OutputExtra`（动态端口）未实现：本方按原厂 `Algorithm.xml` 固定端口声明，
  模块 XML 无 `Input`/`Output` 动态节点，动态扩展链不在本工具范围。

反编译取证产物（`artifacts/` 已被 gitignore，不入库）：`artifacts/decomp/parallel/native/0x18000b4e0.c`、
`0x18000a7e0.c`、`0x18000b7c0.c`、`0x1800096e0.c`、`0x180009860.c`、`0x1800099f0.c`、`0x18000b460.c`、
`0x18000ba40.c`、`0x18000c5f0.c` 与 `NOTES.md`（含 `OutputExtra`/`DynamicIOInit` 摘要与各函数 evidence_id）、
`artifacts/decomp/parallel/cs/IMVSParallelCalculateModuCs.decompiled.cs`。



## 垂线查找工具迁移（2026-12-08，本工作区 `feature/parallel-dev`）

`Location/IMVSVerticalLineFindModu` 按「方式选择（过点垂线 / 中垂线）」迁移：工具工程
`tools/SunEyeVision.Tool.VerticalLineFind/`（`AssemblyName=IMVSVerticalLineFindModuCs`），声明包复制到
`modules/Location/IMVSVerticalLineFindModu/`（9 份文件与原厂逐份 SHA256 一致）。纯几何计算，
不依赖 HALCON / WPF / 宿主，仅 Core / Contracts / Data。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 声明包完整性 | 5 份 xml + `ToolItemInfo.xml` + 3 张 png 与原厂同目录逐份哈希一致；`ToolItemInfo.xml` 无 `displayType`，按默认矩形节点、`priority=20` | `…Modu.xml` `184a92088b533ffb`、`…Algorithm.xml` `d47a7d077e5b344f`、`…AlgorithmTab.xml` `0cd87759dae853b4`、`…Cs.xml` `34a0339f8586bbc1`、`…Display.xml` `13d9a632d3f3eef2`、`ToolItemInfo.xml` `f330d3807c4eeab0`；图标 `95a633b0f3e69b11`/`356294e9d7de288d`/`b5d8323e9d64f4e9` |
| 端口结构 | 入：`InputImage`(IMAGE，`InImage`/`InImageWidth`/`InImageHeight`/`InImagePixelFormat` 全强制)、`Input Point`(POINT `PointX`/`PointY` 非强制)、`Input Line`(LINE，`LineStartPoint`/`LineEndPoint` 下 `LinePointStartX/Y`、`LinePointEndX/Y` 全强制)；出：`ModuRunTime`、`ModuStatus`、`MeasurePoint`(`InputPointX/Y`)、`MeasureLine`(`InputLineStartPointX/Y`、`InputLineEndPointX/Y`)、`InputLineAngle`、`OutputLineAngle`、`Foot Point`(`PointProjx/PointProjy`)、`VerticalLine`(`VerticalLineStartPointX/Y`、`VerticalLineEndPointX/Y`)、`TransmitInfo` | `IMVSVerticalLineFindModu.xml` 端口节点段 |
| 执行链 | `Process` 0x18000b5b0 → `GetProcessInput` 0x18000a7c0 → `ProcessAlg` 0x18000b880 → `ProcessOutput` 0x18000bb00 | `IMVSVerticalLineFindModu.dll`（SHA256 `42f1994a0373c46f11cbf277857f54d8321c0be0e3101fe61f9d30ea7eb0cd73`，89088 B） |
| 直线角度口径 | 两端点重合 → `0xE0000001`；`dx==0` → `dy<=0` 取 `-90` 否则 `+90`；其余 `(float)(((float)atan2(dy,dx)*180.0)/3.1415925)` | `CalP2PAngle2` 0x1800096e0；常量 `0x1800115a0`=3.1415925、`0x1800101e8`=180.0 |
| 退化闸门 | 方式 0 构造前判 `startX==startY && endX==endY` → `0xE0000001`。**配对经复验**：调用点 0x18000ba1c-0x18000ba48 入参为 PointX(IN+0x40)、PointY(+0x44)、StartX(+0x48)，栈槽 StartY(+0x4c)、EndX(+0x50)、EndY(+0x54)；闸门 `UCOMISS XMM6,[RSP+0xf0]`=p3 对 p4、`UCOMISS XMM2,[RSP+0x100]`（`XMM2=[RSP+0xf8]`=p5）对 p6 | `CreateVerticalLineByAngleAndPoint` 0x180009790、`ProcessAlg` 0x18000b880、`GetProcessInput` 0x18000a7c0 |
| 点在线判定 | `cross=(px-sx)*(ey-sy)-(py-sy)*(ex-sx)`，`\|cross\|<0.01` 且点落在包围盒 ±0.01 内 → `0xE0000001`，`ProcessAlg` 直接返回并记 `Input point is in Line`；**与平行线模块不同**（该模块无包围盒、按精确比值） | `PointInLine` 0x18000b440（汇编确认 float 链算叉积、double 比较 0.01） |
| 方式 0 构造 | 非竖直线（`\|startX-endX\|>=0.0001`）：`slope=tanf(angle/180*π)`，`\|slope\|<=1e-06` 钳成 `1e-05`（不保号）；`perp=-1/slope`；`outAngle=atanf(perp)*180/π`；`perpIntercept=py-perp*px`；`footX=((sy-slope*sx)-perpIntercept)/(perp-slope)`、`footY=footX*slope+sy-slope*sx`。竖直线：`midX=(sx+ex)*0.5`，`outAngle=CalP2PAngle2(px,py,midX,py)`（两点重合时保持初值 0），`perp=0`、`perpIntercept=py`、`foot=(midX,py)` | `CreateVerticalLineByAngleAndPoint` 0x180009790；输出 `OUT+0xc…0x18`、`0x1c`=输入角、`0x20`=输出角、`0x24`=perp、`0x28`=perpIntercept、`0x2c/0x30`=垂足 |
| 方式 1 构造 | 取输入线中点；`slope/perp/outAngle` 同上；`\|outAngle\|<0.001` 或 `\|\|angle\|-180\|<0.001` 走 x 域 `(0,(0-midX)*perp+midY)→(宽,(宽-midX)*perp+midY)`；否则 `x0=(0-midY)/perp+midX`、`x1=(高-midY)/perp+midX`：`x0<=0` 同上 x 域、`x0<=宽` 取 `y0=0,y1=高`（不重算）、`x0>宽` 取 `x0=宽,x1=0` | `CreateVerticalLineByLineAndDis` 0x1800099f0；输出 `0x2c/0x30`=**输入线中点** |
| Foot Point 口径 | 方式 0 为垂足；方式 1 **回写输入直线中点**（非垂足） | 同上，`OUT+0x2c/0x30` |
| 输入读取与拒绝 | `GetProcessInput` 先取图（失败即返回），方式 0 再读 `PointX`/`PointY`，始终依次读 `LinePointStartX/Y`、`LinePointEndX/Y`；落盘 `IN+0x40/0x44`=点、`+0x48/0x4c`=起点、`+0x50/0x54`=终点，`+0x60`=点有效、`+0x64`=直线有效（各叶子元素数恰为 1 才置 1）。`Process`：空句柄 → `0xE0000001`；方式 0 点或直线标志≠1、方式 1 直线标志≠1 → `0xE0000309` | 0x18000b5b0、0x18000a7c0 |
| 输出顺序 | `ModuStatus`→runtime（`OUT+8`）；`OUT+0==0` 只写这两项；否则依次 `InputLineStartPointX/Y`、`InputLineEndPointX/Y`、`OutputLineAngle`、`InputLineAngle`→（方式 0）`InputPointX/Y`→`VerticalLineStartPointX/Y`、`VerticalLineEndPointX/Y`、`PointProjx`、`PointProjy` | `ProcessOutput` 0x18000bb00（元素数取 `IN+0x60/0x64`） |
| 参数 | `Algorithm.xml` 仅 `Type`（`DefaultValue=0`）；参数页 `Category VerticalLineType` 的 `RadioSelecter Name="Type"`（`VerticalLinePoint=0x0`、`VerticalLineMedian=0x1`），触发 `Type==0` 隐藏 `Tab_Length Input`，`Type==1` 隐藏 `Tab_Point Input` 与 `PointInput` | `…Algorithm.xml:3-7`、`…AlgorithmTab.xml:9-53` |
| 参数页能力 | 触发器由 `NameValueItem.Triggers` 统一解析，`CategoryHiddenOperation`/`HiddenOperation` 已实现，**无控件缺口** | `framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/NameValueItem.cs:65,598-680`、`CategoryHiddenOperation.cs`、`HiddenOperation.cs` |
| 实现口径 | 全部公式按 float 逐步复刻（角度换弧度走 double 再转 float 送 `MathF.Tan`/`MathF.Atan`）；退化闸门、`<=`/`>` 分支边界、竖直分支 `perpIntercept=py`、`x0<=宽` 直通不重算均原样保留；两端点重合、点在线段上、闸门命中、缺直线、缺点、图像尺寸非法抛 `InvalidOperationException`，空入参抛 `ArgumentNullException`，类型非法抛 `NotSupportedException` | `tools/SunEyeVision.Tool.VerticalLineFind/VerticalLineFindAlgorithm.cs`、`VerticalLineFindModule.cs` |
| 与原件差异（有意收口） | 原件 `Type` 非 0 即走中垂线；本工具只接受 0/1，其余抛 `NotSupportedException`。UI `RadioSelecter` 只产生 0/1，该值仅可能来自手改文件，按"报错优先"不静默当作中垂线 | `SetParam` 0x18000c4a0（`sscanf "%d"` 无范围校验）、`ProcessAlg` 0x18000b96f `CMP [RBX+0x14],0` |

验证：工具 `dotnet build tools/SunEyeVision.Tool.VerticalLineFind/SunEyeVision.Tool.VerticalLineFind.csproj -c Release`
0 错误（仅 1 条既有 `SYSLIB0037`）；宿主 `dotnet build host/SunEyeVision/SunEyeVision.csproj -c Release`
0 错误（32 条既有警告）；产物 `artifacts/Release/SunEyeVision/Module(sp)/x64/Location/IMVSVerticalLineFindModu/`
部署 10 个文件，`IMVSVerticalLineFindModuCs.dll` SHA256
`CF5D09741EF0C3162885B68DDAEB68105FDD08DA20F6543BDE0E943C04F0CD83`，与
`artifacts/obj/Release/SunEyeVision.Tool.VerticalLineFind/` 构建输出逐字节一致；
`host/SunEyeVision/ModulePathGenerate.txt:142` 已含该模块，本轮无共享文件改动；
`artifacts/calipertest` ALL PASS，新增 `verticallinefind.*` 16 项（角度 0/±90、方式 0 水平线垂足、
方式 0 竖直线中点分支、方式 1 横贯/纵贯、`x0<=0` 直通、`x0>宽` 反向截断、FootPoint 回中点、
延长线上点在段外放行、退化闸门（含对角线配对用例）、点在线段上、缺直线、缺点、类型非法、空输入）。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：节点创建、参数页 `Type` 单选切换时 `Tab_Point Input`/
  `Tab_Length Input` 与 `PointInput` 显隐、执行状态条与结果端口显示均未实机走查；
- **`ModuRunTime` 同一平台级覆盖缺口**：原厂 `ProcessAlg` 自计时并交 `SetModuleRuntimeInfo`，
  平台执行引擎在模块返回后另按执行耗时写该端口（同 #85/#87 记录），本工具照既有工具口径自行发布；
- 失败时原厂仍写 `ModuStatus=0`；本平台口径是抛错中断，故该中间态在本工具不存在（与已交付工具一致）；
- 退化闸门把"两端点各自 x==y"当退化（对角线端点会被拒），属原件行为，本工具原样保留并在自测锁定；
- 图像在本链只取宽高（方式 1 用 `ImageWidth`/`ImageHeight` 截断），本工具要求宽高为正；原厂取图失败路径未逐位对照；
- 模块 XML 含 `TransmitInfo` 节点（随原件整包复制），本工具未产出该节点内容，平台级透传口径未逐项取证，列入未验证。

反编译取证索引（`artifacts/` 已被 gitignore，不入库）：
`artifacts/decomp/vertical/native/NOTES.md`（各函数地址与 evidence_id、调用约定、闸门复验、实现口径与差异）。

## 位置修正工具迁移（2026-12-08，本工作区 `feature/parallel-dev`）

`Location/IMVSFixtureModu` 按「基准点/位置修正」迁移：工具工程
`tools/SunEyeVision.Tool.Fixture/`（`AssemblyName=IMVSFixtureModuCs`），声明包复制到
`modules/Location/IMVSFixtureModu/`（9 份文件与原厂逐份 SHA256 一致）。纯状态计算，
不依赖 HALCON / WPF / 宿主，仅 Core / Contracts。

提交：控件 `122e8adbd`（`Command_FixtureModule` 控件 + 模板），工具 `b7a9ae7e0`。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 声明包完整性 | 5 份 xml + `ToolItemInfo.xml` + 3 张 png 与原厂同目录逐份哈希一致；`ToolItemInfo.xml` 无 `displayType`，按默认矩形节点、`priority=5` | `…Modu.xml` `577a67c5bc661a4c`、`…Algorithm.xml` `604234628908f330`、`…AlgorithmTab.xml` `d02fce808ef14b2b`、`…Cs.xml` `358c3f51111f74bf`、`…Display.xml` `b004c659464b0021`、`ToolItemInfo.xml` `37e25c62a5b551f6`；图标 `b5a6648770206022`/`2efe5b4f2901ca3b`/`2bb367d10a08faa3` |
| 端口结构 | 入：`Origin`(POINT，`InPointX`/`InPointY` 强制)、`InAngle`(强制)、`MatchScaleX`/`MatchScaleY`(非强制、`IsPrefer=True`)；出：`ModuRunTime`、`ModuStatus`、`Position Correction Info`(FIXTURE：`Fixtured Point`=`FixtureInitPointX/Y`、`FixtureInitAngle`、`FixtureInitScaleX/Y`；`Unfixtured Point`=`FixtureRunPointX/Y`、`FixtureRunAngle`、`FixtureRunScaleX/Y`) | `IMVSFixtureModu.xml` Input/Output 段 |
| 执行链 | `Process` 0x180009a80：空句柄 → `0xE0000001`；依次 `VM_M_GetFloat` 读 5 项（`0xE000031B`→状态 3、`0xE000031C`→状态 2、0→状态 1，其余→`0xE0000001`）；5 项全 1 才置 `this+0x6c=1`、写运行组 `+0x3c..+0x4c`，`this+0x68==0` 时同时写基准组 `+0x10..+0x20`、`ModuStatus=1` 并存两组结果；否则 `this+0x6c=0`、只写 `ModuStatus=0` | `IMVSFixtureModu.dll`（SHA256 `c52e691e2f7266f8d2b2cf0bf805ad1915368c594deb231bc009288efb70b37a`，75776 B，17 导出） |
| 可选缩放默认值 | `MatchScaleX/Y` 是 `IsForce=false` 可选端口：未连接（`0xE000031B`）取默认 1.0 且视为就绪；已连接但本次无值（`0xE000031C`）不套默认、仍算未就绪 | 同上 `Process` 0x180009a80；`IMVSFixtureModu.xml` 两个 Filter 的 `IsForce="false"` |
| 缩放范围 | `>10000.0` 或 `<0.0` → `0xE000032E`；**且只在 5 项都就绪后才判**（未就绪时越界值也只回 `ModuStatus=0`） | 同上 `Process` 0x180009a80 |
| FixtureInit 命令 | `SetParam` 0x18000a6e0：`this+0x6c!=0` 时，已锁定则用运行组重建基准组、置锁定、返回 0；未锁定则先置锁定再返回 0；`this+0x6c==0` 时置锁定 0 并返回 `0xA0000002`；`AlogrithmVersion`→`0xE0000007`；`BasisInitDataFlag`/`InitFlag`/`FixInitPointX|Y`/`FixInitAngle`/`FixRunPointX|Y`/`FixRunAngle` 仅 `sscanf` 解析不使用；未知名→`0xE000030D` | `SetParam` 0x18000a6e0 |
| 基准不落盘 | `SaveModuleData` 0x18000ab60 只存参数表 + 动态 IO；`LoadModuleData` 0x18000aa70 → `SetAllParamList` 0x18000ad10 逐项转 `SetParam`（上限 0x100 项）。故基准组/运行组仅在模块内存，重开方案为空 | 0x18000ab60、0x18000aa70、0x18000ad10 |
| 控件归属 | 原厂 `Command_FixtureModule` 由工具自带 `IMVSFixtureModuControl.dll`（SHA256 `86227df2fc93522cb746fb19c12bc4bcfd1fbf791e58faba8088d0a6e457e4b0`）提供；本方按 `LocalImageList` 先例统一放进参数页程序集，模板按 `DisplayType` 键匹配 | `controls/SunEyeVision.XmlUi/styles/paramusercontroldatatemplate.xaml:1328`、`framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/Command_FixtureModule.cs` |
| 命令回传通道 | 控件经 `SetParamUnit` → `ModuleParam` setter → `NotifyParamChanged`；模块在 `OnParamChanged` 抛 `SevCoreException(0xA0000002)`，`NameValueItem.SetParamUnitByZmq` 按 `errorCode` 提示（`-1610612734` 走 `Lang_FdPCreateErrtoParam`），口径同全局变量模块命令处理 | `NameValueItem.cs:927-973`、`SevModule.cs:3971-3979`、`ModuleParam.cs:39-52,155-166` |
| 参数页 | `RadioSelecter Select`(0 按点 / 1 按坐标)、`ButtonSelecter StandPoint/StandPointX/StandPointY/StandAngle/ScaleX/ScaleY`、`Command_FixtureModule FixtureInit`；`Algorithm.xml` 含 `FixInit*`/`FixRun*`/`BasisInitDataFlag`/`InitFlag` 八项默认 0 | `…AlgorithmTab.xml:8-243`、`…Algorithm.xml` |
| 实现口径 | 就绪判定、可选缩放默认 1.0、范围判定三件事集中在 `FixtureAlgorithm.Run`，顺序照原件；模块只读端口（未连接→Absent、连接无值→NoValue、取到值→Ok）与发布结果；`Status!=1` 时只发布 `ModuRunTime`/`ModuStatus`，不写 Fixture* 端口 | `tools/SunEyeVision.Tool.Fixture/FixtureAlgorithm.cs`、`FixtureModule.cs` |
| 与原件差异（有意收口） | 原件 `Process` 对"其他错误码"回 `0xE0000001`、`SetParam` 对 `AlogrithmVersion` 回 `0xE0000007`、未知名回 `0xE000030D`：本工具无对应输入通道（平台只给有值/无值），这三条不另造伪分支；范围越界在原件是返回码，本方按平台口径抛 `InvalidOperationException` 并保留 `0xE000032E` 证据串 | `Process` 0x180009a80、`SetParam` 0x18000a6e0 |

验证：工具 `dotnet build tools/SunEyeVision.Tool.Fixture/SunEyeVision.Tool.Fixture.csproj -c Release`
0 错误 0 警告；宿主 `dotnet build host/SunEyeVision/SunEyeVision.csproj -c Release`
0 错误（2 条既有 NU1701）；产物 `artifacts/Release/SunEyeVision/Module(sp)/x64/Location/IMVSFixtureModu/`
部署 10 个文件，`IMVSFixtureModuCs.dll` SHA256
`958BDA6EE091D7497847DE1159AF068931AABE34FAF5E1AE95DB69854194DF5A`，
与 `artifacts/obj/Release/SunEyeVision.Tool.Fixture/` 构建输出逐字节一致；
`host/SunEyeVision/ModulePathGenerate.txt:120` 已含该模块；
`artifacts/calipertest` ALL PASS，新增 `fixture.*` 18 项（首次执行双组同写、锁定后只更新运行组、
锁定后重建基准、缺输入只 Status=0、连接无值不套默认、可选缩放缺失取 1.0、缩放边界 0 与 10000 合法、
越界正负两例、未就绪不判范围、未成功建基准回 `0xA0000002`、成功后缺输入再建基准清锁定、
空状态/空输入/空来源四例）。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：参数页 `Select`(按点/按坐标) 切换时 `StandPoint` 与
  `StandPointX/Y` 的显隐、`FixtureInit` 按钮点击后的两级提示（`Lang_FdPCreateErrtoParam` 通用提示
  叠加控件自身 `Lang_FdPCreateErr`）、执行状态条与两组结果端口显示均未实机走查；
- 控件判据依赖 `SevModule.IsReady`，其取值时机（模块何时算"已配置"）未实机核对，
  若该状态在连接输入后仍为假，按钮会提示"未配置"并中止；
- `FixtureInit` 参数是正常持久化参数（原件 `SaveModuleData` 存整张参数表），重开方案时
  参数恢复会按原值重放 `OnParamChanged`；此时模块状态为"上次执行未成功"，`InitBasis` 回
  `0xA0000002`。该重放路径未实机验证是否会在加载时弹提示；
- `ModuRunTime` 同一平台级覆盖缺口（同 #85/#87/#88），本工具照既有口径自行发布；
- `TransmitInfo` 空节点随原件整包复制，本工具未产出内容。

本节各行的函数地址与声明包哈希即本轮取证记录（`artifacts/` 已被 gitignore，不入库）。

## 第 3 档（几何/坐标计算）收尾（已并入顶部总表）

`IMVSRotateCalculateModu`（`05f50a3a5`）、`IMVSParallelCalculateModu`（`85707c926`）、
`IMVSVerticalLineFindModu`（`02d3c4d3e`）、`IMVSFixtureModu`（`b7a9ae7e0`）已交付；
`IMVSScaleTransformModu`（`T87`）与 `IMVSImageCorrectCalibModu`（`T88`）卡标定文件格式，
`IMVSLineFindGroupModu`（`T91`）属组容器。几何计算类的公式口径仍有「待原生核对」项，见各包证据卡。

## 图像缓存工具迁移（2026-12-08，本工作区 `feature/parallel-dev`，总表 `T09`）

`Collection/ImageBufferModule` 按原厂声明包 + 托管参数程序集 + 原生模块反编译迁移：工具工程
`tools/SunEyeVision.Tool.ImageBuffer/`（`AssemblyName=ImageBufferModuleCs`），声明包复制到
`modules/Collection/ImageBufferModule/`（9 份文件与原厂逐份 SHA256 一致）。
无图像算法、无 ROI、无 HALCON：输入图 → 环状缓冲 → 按位置输出 15 路图像。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 端口形态 | 1 入（`InputImage.InImage`）+ 15 出（`OutImage0`…`OutImage14`，每个 4 个 filter：图/宽/高/像素格式）；无 ROI、无位置修正、`Algorithm.xml` 为空 | `ImageBufferModule.xml`（SHA256 `6676D8846F590310…`）逐 `Combination` 解析 |
| 参数键 | `BufferCount`、`RefreshFlag`（原生字符串）；参数页 `CacheEnable`/`BufferCount` 两个 `ButtonSelecter` 经 `SetFilterSourceOperation` 分别写 `RefreshFlag`/`BufferCount` | `ImageBufferModuleAlgorithmTab.xml` 的 `Setter.OperationParams`；`Process` 0x18000de30 的 `VM_M_GetInt` 参数名 |
| 取值域与缺省 | `BufferCount` 0..15，缺省 15（`local_438` 初值 `0xF`）；越界（<0 或 >15）返回 `-0x1ffffce4`；`RefreshFlag` 缺省 1，仅 `==1` 时读输入 | `ImageBufferModule.dll`（SHA256 `ab8850d7a747df69…`）`?Process@CImageBufferModule…` @0x18000de30 |
| 缓冲语义 | `RefreshFlag==1` → `GetInImage`(0x18000e540) → `CopyImage`(0x18000e6a0) 深拷贝后追加到链表尾部、计数 +1 → `while(size>BufferCount)` 从头部弹出（`PopFrontImage` 0x18000e970）；输出从头遍历，位置 i = `OutImage{i}`（0 为最早帧，`SetOutImage` 0x18000e760） | 同 0x18000de30 反编译全文 |
| 未迁移/未确认 | `SetModuleNodeNum`(0x18000ec10) 走 `VM_M_GetBufferNodeNum` 后把 `max(成员, 节点数)*10` 塞进对象 vtable+0x18，语义未确认（疑似设计器输出节点数据），本方按声明固定 15 出，不实现 | 同 0x18000ec10 反编译 |
| 实现口径 | 参数缺失取原厂初值（15/1）；`BufferCount` 越界按平台口径抛 `InvalidOperationException` 并保留 `0xE000031C`；缓冲为模块实例状态，方案重开即空；未覆盖的输出端口不发布（原厂同样只发布已存在节点） | `tools/SunEyeVision.Tool.ImageBuffer/ImageBufferAlgorithm.cs`、`ImageBufferModule.cs` |

验证：工具 `dotnet build tools/SunEyeVision.Tool.ImageBuffer/SunEyeVision.Tool.ImageBuffer.csproj -c Release`
0 错误（1 条 `SYSLIB0037` 为 `SunEyeVision.GlobalScript` 存量告警）；宿主
`dotnet build host/SunEyeVision/SunEyeVision.csproj -c Release` 0 错误（32 条存量警告）；
产物 `artifacts/Release/SunEyeVision/Module(sp)/x64/Collection/ImageBufferModule/` 10 个文件，
9 份声明/图标与源包逐份 SHA256 一致，`ImageBufferModuleCs.dll` SHA256
`F798063FFCD942230EB72FD9987003DBD41F46F46B8FCB2DD3B01D9D74B05397`
与 `artifacts/obj/Release/SunEyeVision.Tool.ImageBuffer/` 输出逐字节一致；
`host/SunEyeVision/ModulePathGenerate.txt:22` 已含该模块（只核对，未改）；
`artifacts/calipertest` 437 项 ALL PASS，新增 `imagebuffer.*` 15 项（缺省值、十六进制取值、
三帧顺序、容量 2 裁剪、容量 0 清空、`RefreshFlag!=1` 不入队、深拷贝隔离、越界负值/超上限、
0 与 15 边界、缺输入、未刷新时不读输入、状态对象为空）。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：参数页两个 `ButtonSelecter` 的“前端过滤器树”下拉是否真正把值写进参数表
  （`SetFilterSourceOperation` 在平台侧只验证过存在与编译，未实机验证绑定写入）、15 路输出在结果工作区与画布上的显示均未走查；
- 缓冲跨执行保留依赖模块实例生命周期：若平台在两次执行间重建模块实例，缓存会被清空（原厂为成员链表，同样随实例存活）；
- `RefreshFlag` 来自动态源绑定时，源模块无值时本实现取缺省 1（即每帧刷新），该回退路径未经原厂对照。

## 图像合成工具迁移（2026-12-08，本工作区 `feature/parallel-dev`，总表 `T01`）

`ImageProcessing/IMVSImageCombineProcessModu` 按原厂声明包 + 原生模块反编译 + 原厂参数页控件迁移：
工具工程 `tools/SunEyeVision.Tool.ImageCombineProcess/`（`AssemblyName=IMVSImageCombineProcessModuCs`），
声明包复制到 `modules/ImageProcessing/IMVSImageCombineProcessModu/`（9 份文件与原厂逐份 SHA256 一致），
参数页控件落 `controls/SunEyeVision.XmlUi/Apps.XmlUI.ParamTab/` 与 `framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/`。

原厂证据：原生模块 `IMVSImageCombineProcessModu.dll`（SHA256 `08603e8ee3121227…`，Ghidra 976 函数）、
参数页控件 `IMVSImageCombineProcessModuControl.dll`（SHA256 `d4deeb822b8103ab…`）、
参数页声明 `IMVSImageCombineProcessModuAlgorithmTab.xml`（SHA256 `8e6b817aae672929…`，51951 字节）。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 处理链存储 | 整条链按原厂 `IMAGEPROCESS_COMBINATION_INFO` 存在 `IUserBytesData["ImageProcessInfo"]`；选中行号存 `IUserStringData["ProcedureImageIndex"]`（0 基，`-1` 表示不选） | 控件 `ImageProcessPanel.GetData/SetData/DoSelectChanged`（原件 `ImageProcessPanel.xaml.cs:294-346`、`:384-397`） |
| 字节布局（**本次修正**） | 组合信息 **37780 字节**（0x9394）：`nProcessCount`@0、`stProcessInfo`@**4**、每步 0x49C、每步参数 32×0x24、`bEnabled`@0x488；工具侧原 `HeaderSize=8` 已改为 4 | 原厂控件程序集实测 `Marshal.SizeOf`=0x24/0x49C/0x9394、`Marshal.OffsetOf(stProcessInfo)`=4；原生 `Process`@0x180022550 读 `this+0x15e44`（步数）与 `this+0x15e48`（步骤基址），同样相差 4 |
| 执行链 | 按顺序遍历步骤，`bEnabled==0` 整步跳过；`nTypeIndex` 1 二值化 / 2 形态学 / 3 滤波 / 4 增强 / 5 阴影校正，其余返回 `0xE00000FF`（日志 `Type is Unknown`）；每步输出回灌下一步；`this+0x15e14 == i` 的步骤输出记为结果图 | 原生 `Process`@0x180022550、`ProcessOutputRst`@0x1800237a0 |
| 参数索引映射 | Binary 0x070501/02/03/04/05/06/07/0C/0D；Morph 0x070101/02/03/04/05；Filter 0x070401/02/03/04/06/07；Enhance 0x070001/02/03/04/05/11/12；ShadeCorrect 0x07000C/0D/0E/0F/10 | 五个 `ProcessImage*`：`0x180022870`/`0x180023220`/`0x180022f20`/`0x180022be0`/`0x1800234e0` |
| 输出发布 | `OutputImage.OutImage`、`PImage.ProcImage`（结果图为空时回落输入）、`OutputMask.OutMask`、`ROI`（DetectCenterX/Y、Width/Height、Angle）、`BlindPolygon`/`BlindPolygonString`；`ModuStatus`/`ModuRunTime` 由执行引擎统一上报 | 模块 `ImageCombineProcessModule.cs:84-99`、`PublishDetectRoi`、`PublishBlindAreas` |
| 参数页控件 | 新增 `ImageCombineProcessData`（框架 `XmlParser.ParamTab`）、`ImageProcessCategory`（同上，按 `TypeIndex` 选类别、展开区间控件子项）、`ImageProcessPanel` + `ImageProcessItem` + `ImageProcessLayout`（`XmlUi.ParamTab`）、`PanelWidthOffsetConverter`（原厂 `WidthConver`，`value-3`）；全局模板字典追加 `ImageCombineProcessData` 键 | 原件 `IMVSImageCombineProcessModuControl/ImageProcessPanel.xaml:1-312`、`ImageProcessItem.cs:13-302`、`datatemplate/paramusercontroldatatemplate.xaml:3-5` |
| 控件资源口径 | 图标全部改用本程序集 `/SunEyeVision.XmlUi;component/resources/…`；仅 `ic_edit2_disable.png` 跨程序集引用 `/SunEyeVision.Style;component/resources/…`（本程序集无该图） | `SunEyeVision.XmlUi/resources/` 逐名核对；`SunEyeVision.Style/resources/ic_edit2_disable.png` 实存 |
| 布局守护 | `ImageProcessPanel` 静态构造断言 0x24/0x49C/0x9394/8/0x488，漂移即 `InvalidOperationException` | `ImageProcessPanel.xaml.cs` 静态构造 |
| 未迁移 | `InputMask`（掩膜下发子算法）、`InputROIAnnulus`（扇环）、位置修正/夹具输入：连接即 `NotSupportedException`；ROI 仅支持矩形/全屏 | 模块 `:106`、`:110`、`:114`、`:188` |
| 属性通知口径 | `ImageProcessPanel` 与 `ImageProcessItem` 直接实现 `INotifyPropertyChanged`（`UserControl` 不能改基类；数据行按原厂逐属性通知，不走批量通知） | 类注释 + 原件 `ImageProcessItem.cs:13` |

验证：工具 `dotnet build tools/SunEyeVision.Tool.ImageCombineProcess/SunEyeVision.Tool.ImageCombineProcess.csproj -c Release`
0 错误 0 警告；`SunEyeVision.XmlUi` 0 错误（4 条 `CS0105` 为 `EdgePatMatch*ConfigPanel` 存量），宿主
`dotnet build host/SunEyeVision/SunEyeVision.csproj -c Release` 0 错误（28 条存量警告）；
产物 `artifacts/Release/SunEyeVision/Module(sp)/x64/ImageProcessing/IMVSImageCombineProcessModu/` 9 个文件，
8 份声明/图标与源包逐份 SHA256 一致，`IMVSImageCombineProcessModuCs.dll` SHA256
`2CDC4BF7B384799A899B827F54765C1D891880D4B087130C8E5370DB71083A99`
与 `artifacts/obj/Release/SunEyeVision.Tool.ImageCombineProcess/` 输出逐字节一致；
`host/SunEyeVision/ModulePathGenerate.txt:92` 已含该模块（只核对，未改）；
`artifacts/calipertest` 全量 `ALL PASS`，新增 `imagecombine.*` 36 项（布局常量、单步落位、空值/截断/超 32 步/超 32 参数、
序列化往返、单步像素、两步链式与选步、禁用跳过、空链、未知类别、输入为空、十六进制/十进制/去空白/缺省/非法值）。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：参数页「处理列表」实际渲染、弹层参数页（`ParamCategoryUI` 内 `Category.ItemsA`）、
  32 步置灰、选中行写 `ProcedureImageIndex` 的实机链路均未走查；
- `imagecombine.*` 用例载体 `artifacts/calipertest`（`.gitignore` 第 260 行 `/artifacts/` 屏蔽，与本线既有自测同口径）
  不入库，复跑需在本地补齐 `calipertest.csproj` 的 7 个 `<Compile Include>` 与 `TestImageCombine()`；
- 参数页控件用托管 `Marshal` 写整块（与原厂同源），工具侧按固定偏移读；两侧一致性由本次实测的
  `Marshal.SizeOf/OffsetOf` 与 `imagecombine.blob.*` 断言守住，但**跨 .NET 运行时版本**再变布局时需重跑该组断言；
- 原厂 ROI 列表与掩膜下发子算法（`param_1+0x20..0x28`、`+0x110/+0x118`）未迁移，扇环/掩膜输入端已显式报错；
- 控件 `Clone<ImageProcessCategory>()` 依赖 `BaseNode` 深克隆：克隆后缓存重建由 `[CloneExclude]` 保证，未做跨方案文件回归。

## 图像拼接标定工具迁移（2026-12-08，本工作区 `feature/parallel-dev`，总表 `T02`）

`ImageProcessing/IMVSImgStitchCalibModu` 按原厂声明包 + 托管参数程序集 + 原生模块反编译迁移：
工具工程 `tools/SunEyeVision.Tool.ImageStitchCalib/`（`AssemblyName=IMVSImgStitchCalibModuCs`），
声明包复制到 `modules/ImageProcessing/IMVSImgStitchCalibModu/`（8 份声明/图标 + `Librarys.Config`，逐份 SHA256 与原厂一致），
参数页控件落 `framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/` 与 `controls/SunEyeVision.XmlUi/Apps.XmlUI.ParamTab/`。

原厂证据：原生模块 `IMVSImgStitchCalibModu.dll`（SHA256 `7389b09c399a3834f2f0f0969934a1359f61a84024d0029dc86862dbdf295712`，Ghidra 533 函数，
导出仅 `CreateModule` 0x1800152d0 / `DestroyModule` 0x180015370）、参数页控件 `IMVSImgStitchCalibModuControl.dll`、
参数页声明 `IMVSImgStitchCalibModuAlgorithmTab.xml`（SHA256 `D17896C3…`，23694 字节）。

| 项 | 结论 | 证据 / 验证 |
|---|---|---|
| 声明包 | 8 份（`xml` `000CDEE9…`、`Algorithm` `CE5E9E62…`、`AlgorithmTab` `D17896C3…`、`Display` `C4294C3A…`、`ImageEnable` `840519C6…`、`NormalLogo` `61FF37CA…`、`StateLogo` `3DBC7D81…`、`ToolItemInfo` `C36ED178…`）逐份 SHA256 与原厂一致；另补 `Librarys.Config`（`IMVSImgStitchCalibModuCs.dll` + `halcondotnetxl.dll`，与 `ImageBinarization` 同口径） | `modules/ImageProcessing/IMVSImgStitchCalibModu/` 实存 |
| 端口形态 | 入：`FirstImageFlag`（int）+ `InputImage0`（IMAGE 组合，图/宽/高/像素格式）；出：`ModuRunTime`/`ModuStatus`/`CurNum`/`TotalNum`/`StitchImageComb`（图/宽/高/像素格式）/`MinBoudingRect`（ROIBOX 数组，含 `CenterPoint` 数组） | `IMVSImgStitchCalibModu.xml:29-71` |
| 参数键 | `InputType`(1 单来源/2 多来源)、`StitchType`(1 模型/2 硬拼接)、`ImageNum`、`HardImageNum`(2..20)、`ImageMatrix`(`mXn`)、`StitchDirection`(1 X/2 Y)、`MergeType`(1..4)、`CutRatio`/`CutRatioX`/`CutRatioY`、`AutoClear`、`AutoFill`、`ImageRoiList`；ROI 键按 `roicenterx|y_ImageRoi{n}` 等（跨模块 `RoiManager` 口径） | `IMVSImgStitchCalibModuAlgorithmTab.xml` 全文；`framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/RoiManager.cs:340` |
| 执行语义 | `StitchType=1`（模型拼接）本方显式 `NotSupportedException`；`=2` 时按 `HardImageNum` 收帧：`InputType=1` 逐次入队、`=2` 一次取 `InputImage0..N-1`；`FirstImageFlag==1` 先清空；`AutoClear` 且已满先清空；`AutoFill` 用同尺寸全 0 空白帧补足；**未凑满目标数只发布状态不拼接**，凑满才拼 | 原生 `Process`@0x18000e6c0（`0x3010`=InputType、`0x3018`=HardImageNum、`0x9c`=ImageNum、`0x98`=StitchType、`0x29b8`=AutoClear、`0x3038`=AutoFill、`0xa0`=CurNum） |
| 硬拼接算法 | X 方向逐行、Y 方向整块；格式混用返回 `0xe0000503`、尺寸不一致 `0xe0000502`；`0x3014`=StitchDirection | 原生 `ProcessHard`@0x18000cde0 |
| ROI 落位 | 每帧取 ROI 有效区：中心 `(int)(center - size*0.5f)`，负值裁到 0 并收缩宽高；角度非 0 直接返回 `0xe0000001`（本方报错） | 原生 `GetHardStitchRoi`@0x18000c680；常量 `0x18001ed90={0.5,0.5,1,1}`、`0x18001ed60=0.5f` |
| 输出发布 | `ModuStatus`/`CurNum`/`TotalNum`/`StitchImageComb` 四项；`StitchImagePixelFormat` 恒 `0x1080001` | 原生 `ProcessOutput`@0x18000d610、`ProcessOutputRst`@0x18000a580 |
| 清空按钮 | 参数页底部「清空图像」写 `ClearImageBuffer=""` → 模块清空帧队列 | `DoClearImage`（托管 Cs 程序集）；原生 `SetParam`@0x180010fb0 |
| 参数页控件 | 新增 `ImgStitchInteger`（DisplayType 复用 `Integer` 模板）、`NumberMultiply`（`mXn` 双数字框 + 红框）、`ImageSourceList` + `ImageSourceContainer`（`BridgeItemBase` 字段）、`ImgStitchDynamicIO`、`IMVSImgStitchCalibModuDynamicIO`（只收 IMAGE 端口、上限 100）、`EnumerationGEx`、`UpdateImageSourceListOperation`、`Pannel_ImgStitch`；视图 `ImageSourceListView`（`XmlUi.ParamTab`）；全局模板字典追加 `ImageSourceList`/`NumberMultiply`/`Pannel_ImgStitch` 三键 | 原件 `IMVSImgStitchCalibModuControl/Apps.XmlParser.ParamTab/*.cs`、`IMVSImgStitchCalibModuControl/ImageSourceListView.xaml(.cs)`、`datatemplate/paramusercontroldatatemplate.xaml:3-26` |
| 动态端口 | 改拼接数目 → `ImageSourceList.UpdateImageList()` 增删 `InputImage1..N`（组合 `IMAGE` 型，`IsAddForceIO=true` 强制可见）；硬拼接同时 `AddList_ImageStitch.UpdateRoiList(n)` 增减 ROI 列表项 | `ImageSourceList.cs:54-102`、`ImgStitchInteger.cs:46-87`、`UpdateImageSourceListOperation.cs:29-99` |
| 未迁移（显式报错/如实标注） | ① 模型拼接（`StitchType=1`）：依赖标定板 II/I/IIV2/IV2 训练、特征提取模型与 `InputModelData`，执行即 `NotSupportedException`；② 模型拼接面板（原厂 `ImgStitchPannel`+`ImgStitchDialog`+`ImageStitchData`+`StitchImageView`，约 3800 行标定/训练 UI）只注册节点类型，模板给如实未实现提示，不伪造训练界面；③ `MinBoudingRect` 不发布（原厂由 imageStitchInstance 提供，硬拼接路径无证据）；④ `MergeType`/`CutRatio*` 只透传不参与硬拼接（`ProcessHard` 无对应分支，疑在 imageStitchInstance 内部） | 上述反编译地址；D 区待补证 |

验证：工具 `dotnet build tools/SunEyeVision.Tool.ImageStitchCalib/SunEyeVision.Tool.ImageStitchCalib.csproj -c Release`
0 错误（1 条 `SYSLIB0037` 为 `SunEyeVision.GlobalScript` 存量告警）；`framework/SunEyeVision.XmlParser` 0 错误（1 条存量告警）；
`SunEyeVision.XmlUi` 0 错误（4 条 `CS0105` 为 `EdgePatMatch*ConfigPanel` 存量）；宿主
`dotnet build host/SunEyeVision/SunEyeVision.csproj -c Release` 0 错误（32 条存量警告）；
产物 `artifacts/Release/SunEyeVision/Module(sp)/x64/ImageProcessing/IMVSImgStitchCalibModu/` 10 个文件，
8 份声明/图标与源包逐份 SHA256 一致，`IMVSImgStitchCalibModuCs.dll` SHA256
`8d56ebc1cdaa0fb99e3bcc8a61899dff356739e5682451f05f3051882c2d2c26`
与 `artifacts/obj/Release/SunEyeVision.Tool.ImageStitchCalib/` 输出逐字节一致；
`host/SunEyeVision/ModulePathGenerate.txt:103` 已含该模块（**只核对，未改**，该行早于本批已存在）；
8 个新参数页节点类型经 `ilspycmd -l c` 确认已进入 `SunEyeVision.XmlParser.dll`（该程序集在全局 `myLibs/Librarys.Config` 中，类型表可解析）；
`artifacts/calipertest` 全量 `ALL PASS`，新增 `imagestitch.*` 20 项（X/Y 拼接尺寸与像素、ROI 落位与负偏移裁剪、角度拒绝、
帧数/方向/格式/尺寸/空图报错、Rgb24 两向、像素格式常量），`imagecombine.*` 36 项无回归。

未验证 / 风险：
- 只做构建与算法自测，**未启动产品**：参数页渲染、`InputType`/`StitchType` 触发器显隐、动态 `InputImage1..N` 端口在画布上的实际增删与连线、
  ROI 列表项与 RO 参数绑定、模型拼接面板提示、底部「清空图像」与「执行一次」的实机链路均未走查；
- 动态端口依赖 `DynamicIOContainer.AddIO`→`CombinRoot` 的 `IMAGE` 组合模板（与其它动态端口工具同源），
  未在拼接模块上实机验证端口落位与保存重开后的恢复；
- `imagestitch.*` 用例载体 `artifacts/calipertest`（`.gitignore` 第 260 行 `/artifacts/` 屏蔽）不入库，
  复跑需本地补齐 `calipertest.csproj` 的 `<Compile Include>` 与 `TestImageStitch()`；
- `StitchImagePixelFormat` 恒按原厂 `0x1080001` 发布，Rgb24 输入时与原图格式不一致（原厂同样恒该常量，未做语义澄清）；
- 模型拼接的标定板接口（`MVBSTITCH_CALIBBOARD_CFG`/`SDKImageStitchModelData`）与 `MinBoudingRect`、`MergeType` 语义属 D 区待补证项，
  补证后需在同一模块内补实现，不得另立平行链路。

## 输出图像工具迁移（2026-12-08，本工作区 `feature/parallel-dev`，总表 `T11`）

`Collection/SaveImage` 已交付**本地保存链 + 参数页订阅控件 + 渲染图叠加 + 文字叠加 + 时间命名档 + 勾选持久化 + 磁盘空间检查**：
执行体 `SaveImageCs.dll`（`tools/SunEyeVision.Tool.SaveImage/`）、参数页 7 个类型（`framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/`）、声明包。
**FTP、BigFile、调试信息（InDebugInfo/DebugInfoSave/CodingFormat）未迁移**：FTP 启用即报 `NotSupportedException`，其余为空实现并登记，不静默降级。
声明包位于 `modules/Collection/SaveImage/`（8 份，逐份 SHA256 与原厂一致），部署目录 `artifacts/Release/SunEyeVision/Module(sp)/x64/Collection/SaveImage/` 9 文件齐备。

原厂证据：托管壳 `SaveImageCs.dll`（SHA256 `9466DB7E…`，导出/类型见下）、参数页 `SaveImageControl.dll`（`8A2B1611…`）、
原生模块 `SaveImage.dll`（SHA256 `42C78862176666239f97067d4a352caf7833de6a822a1ede65e13581d4b25f2f`，导出仅 `CreateModule` 0x1800325d0 / `DestroyModule` 0x180032660）、
反编译产物 `artifacts/decomp/saveimage/{cs,control}`（`.gitignore` 屏蔽，不入库）、原生导出 `artifacts/decomp/saveimage/{native,tree,save}`（Ghidra 12.1.4 headless，121/233 函数）。

| 项 | 结论 | 证据 |
|---|---|---|
| 声明包 | 8 份逐字节一致：`SaveImage.xml 6093584F`、`SaveImageAlgorithm.xml 4938DEC0`、`SaveImageAlgorithmTab.xml 77B8D10A`、`SaveImageDisplay.xml 29629A14`、`SaveImageImageEnable.png 557FD20A`、`SaveImage_NormalLogo.png 79F91FB2`、`SaveImage_StateLogo.png 9202C28B`、`ToolItemInfo.xml 0728D4CB`；未复制 `SaveImage.dll`/`SaveImageCs.dll`/`SaveImageControl.dll`/`SaveImageCs.xml`/`Normal.otf`/`Regular.otf` | 与 `C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\Collection\SaveImage` 逐份比对 |
| 端口 | 入：`InputImage`（IMAGE 组合 InImage/InImageWidth/InImageHeight/InImagePixelFormat）、`InImageSaveTriggerName`(int)、`InOriginImageName`(string)、`InRenderImageName`(string)、`InDebugInfo`(DEBUG 组合)、`TextContent`/`TextPositionX`/`TextPositionY`；出：`ModuRunTime`、`ModuStatus`、`OriginImageSavePath`、`OriginImageName`、`RenderImageSavePath`、`RenderImageName`、`BigFile`、`OutputImage`（IMAGE 组合） | `modules/Collection/SaveImage/SaveImage.xml:29-72` |
| 参数默认值 | 41 项；`RenderImgEnable=True`/`OriginImgEnable=False`、`RenderImgPath=…\Render`（含 `RenderOKPath`/`RenderNGPath`）、`OriginImgPath=…\Origin`（含 `OriginOKPath`/`OriginNGPath`）、`ImageSaveCondition=0`、`ImageSaveType=0`、`ImageType=0`、`ImageCompressionRation=95`、`GenerateDir=False`、`ImageMemoryDay=30`、`DiskFreespace=512`/`DiskUnit=0`、`SynchronousStorage=False`/`StorageInterval=5`、`RenderImgCache=10`/`OriginImgCache=10`、`SaveImageEnable=False`、`OutputEnable=True`、FTP 组 `ServerIP/ServerPort/UserName/Password/FTPPath/FTPEnable/ConnectEnable` | `SaveImageAlgorithm.xml` 全文 |
| 枚举与命名模式 | `ImageSaveCondition` ALL/OK/NG/NONE=0/1/2/3；`ImageSaveType` OverWrite/NoSave=0/1；`ImageType` BMP/JPEG/PNG=0/1/2；`DiskUnit` MByte/GByte=0/1；`OriginImgSuffix`/`RenderImgSuffix` 为前缀文本（`StringImgName_Selecter`），`…SuffixFormat` 为 Index/Time/None=0/1/2 | `SaveImageAlgorithmTab.xml:197-229`、`:591-620`、`:683-704`、`:718-740`、`:753-790` |
| 托管壳语义 | `SaveImageTool : VmModule` 无执行体、无 `DllImport`（`IsDynamicModu/IsContainsModel/IsImportProcess=true`）；模型存取走 `GetInputData`/`GetDisplayData`/`GetShieldData` 与 `Set*Data`；`ImportProcess` 解析 `UpdateConfig`（`Map;模块ID:名称,…`）重建动态输入；`Init` 解析 `InfoConfig`（模块 ID 空格分隔）挂 `[Display]` 监听 | `artifacts/decomp/saveimage/cs/SaveImageCs/SaveImageTool.cs`（362 行）、`SaveImageParam.cs`（858 行） |
| 订阅参数协议 | `InputListInfo`：`Add;名:名,类型;` / `Remove;…`；`SetSaveStatus`：`<目标模块ID>-<对象名>:0/1`；`DisplayInfo`：`Add;<ID>-<对象名>:<类型>;`（附 `okcolor/ngcolor/linewidth/StrokeThickness/IsFill/Mapping/Value/IsMultiMappingFlag` 差异）或 `Remove;<ID>[ -对象名:类型];`；`InfoConfig` 存已订阅模块 ID（空格分隔）；可见性存 `UserData[<对象名>IsDisplay]`，缺省视为可见 | `SaveImageHelper.cs:116-247`、`:341-509`、`:530-579` |
| 可见元素白名单 | `circle;point;line;rect;text;outlinepoint;micropoint;coordinate;group;polygon;annularsector;path;LineAngle;ellipse`（14 类，与 `RenderImage` 分派一致） | `SaveImageHelper.cs:20`、原生 `RenderImage`@0x18003c2d0 |
| 原生装配链 | `CreateModule` 0x1800325d0 → 构造 0x180032670（`SaveImageModule::vftable`）→ `Init` 0x180036290：读 `Module(sp)/x64/Collection/SaveImage/SaveImage{Algorithm,AlgorithmTab}.xml`、取默认参数表、`SIL_UTIL_GetUniqueTimestamp`、`SIL_GetSaveBigFile`、`SIL_RegisterResultCallback(…, 0x180042e30, this)`、起 `render-image-process` 线程（`InitProcess` 0x18003c1b0） | 反编译 `180036290_FUN_180036290.c:140-160`、`:199`、`:459`、`:483` |
| 输入取值 | `GetInputImage` 0x180037860：`VM_M_GetImage("InImage")` + `InImageWidth`/`InImageHeight`/`InImagePixelFormat`；像素格式 `0x1080001` 直用，`0x2180014`/`0x2180021` 走 P3→C3 转换（0x180042ad0）；宽高 <1 报错 | `180037860_FUN_180037860.c:64-203` |
| 命名与目录 | `Prepare` 0x180039da0：`GenerateDir=True` 时子目录 = `YYYYMM\YYYYMMDD`（`%Y%m` + 分隔符 + `%Y%m%d`，`strftime` 见 0x18003c070:36-50）；origin/render 各自 dir→name→path，`SIL_IO_CreateDirectory` 建目录，路径长度 >0x103 字节返回 `0xe0000209`；`PrepareImageSuffix` 0x18003b0d0：模式 0=序号（前缀 + 分隔 + 按目录键自增计数）、模式 1=`SIL_UTIL_GetUniqueTimestamp(type 0..3)`、其它=空后缀 | `180039da0_…c:236-460`、`18003b0d0_…c:57-197` |
| 参数回写 | `GetSaveImageParam` 0x1800393d0 读 `InRenderImageName`/`InOriginImageName`/`InImageSaveTriggerName`；`SetProcessOutput` 0x180039740 写 `ModuStatus`、`SetModuleRuntimeInfo`、`OriginImageSavePath`/`OriginImageName`、`RenderImageSavePath`/`RenderImageName`、`BigFile`，`OutputEnable` 时写 `OutImage` 及宽高/像素格式 | `1800393d0_…c:33-146`、`180039740_…c:37-212` |
| 模块数据聚合 | `SaveModuleData` 0x180034eb0 生成 `InputListInfo`、`DisplayInfo`（`DisplayInfo{i}` 拼接）、`SetSaveStatus`（`SetSaveStatus{i}`）、`DynamicInData`/`DynamicOutData`；条目上限 0x80，超限返回 `0xe0000012` | `180034eb0_…c:191-409` |
| 运行期参数分派 | `Process` 0x1800358d0 逐项匹配 `InputListInfo`（拼 `InputListInfo{i}`）、`DisplayInfo`、`SetSaveStatus`、`DynamicInData`/`DynamicOutData` 后转 `SetProcessOutput` 链 | `1800358d0_…c:203-436` |
| 写盘归属（关键） | `SaveImage.dll` **不含编码器**：平台调用只有 `SIL_PostTask`/`SIL_IO_CreateDirectory`/`SIL_IO_GetDiskFreeSize`/`SIL_IO_SetFtpInfo`/`SIL_AllocImageData`/`SIL_SetParam` 等，实际落盘与 JPEG/PNG 编码在平台运行时；本方对应能力已存在 `framework/SunEyeVision.Data/Apps.Data.Common/ImageSaveOpenCvHelper.cs`（`SaveRawImage`/`SaveRoiImage`/`CheckData`/`ImagePathCheck`/`GetImageEncoding`/`DrawShape` 覆盖 14 类图形） | `save/*.c` 平台 API 统计；`ImageSaveOpenCvHelper.cs:55-200`、`:867-908` |
| 参数页控件 | 复用已有 `OpenFolderDialogEx`/`StringImgName_Selecter`/`PasswordString`/`IPString`/`Boolean_SaveImage`/`ColorConfigEx`/`Float`/`Enumeration`/`ButtonSelecter`/`GroupLinkItem`/`AddList`/`SubData`/`ButtonSelecter_Edit_DisplayObject`；**已迁 7 个**：`AddList_SaveImage`、`ButtonSelecter_DisplayObject`、`ButtonSelecter_SaveImageDisplayObject`、`FrontDisplayItem`、`GetFrontDisplayModuleOperation`、`GetModuleDisplayList_FrontDisplayOperation`、`SetFrontDisplayOperation`（另加共享逻辑 `SaveImageDisplayHelper`，等价原厂 `SaveImageCs.SaveImageHelper`） | `artifacts/decomp/saveimage/control/Apps.XmlParser.ParamTab/*.cs`、`artifacts/decomp/saveimage/cs/SaveImageCs/SaveImageHelper.cs` |
| 参数页迁入方式 | 原厂参数页控件直接引用工具壳 `SaveImageCs.dll`；本方框架层不得引用工具工程，故把 `SaveImageHelper` 的模块参数与订阅逻辑按职责落到参数页侧 `SaveImageDisplayHelper`（内部类），控件逐项照搬原厂行为；`OperationName` 反射口径为 `SunEyeVision.XmlParser.ParamTab.<名字>` 且构造签名 `(string)`，7 个类型均落在该命名空间 | `OperationManager.cs:13-20`、`Setter.cs:92-95`；`ilspycmd -l c` 已核 7 类型进入 `SunEyeVision.XmlParser.dll` |
| 条件存图（G1 已解） | `ImageSaveTrigger=False` → 不按条件过滤，目录取基础路径、名称不加段；`=True` 时按 `ImageSaveCondition`：ALL(0) 保存、OK(1) 仅 `InImageSaveTriggerName≠0` 保存、NG(2) 仅 `=0` 保存、NONE(3) 不保存。保存时目录切 OK/NG 子路径（`OriginImgPath=R/NG` 取 `0x1803bc960`、`=OK` 取 `0x1803bc940`；`RenderImgPath` 取 `0x1803bc8c0`/`0x1803bc8a0`），名称插入段 `_OK`/`_NG`（3 字节常量 `0x18035866c`/`0x180358670`）；名称 = `InOriginImageName`/`InRenderImageName` + 段 + 后缀 + 扩展名，扩展名由 `ImageType` 定（0→`.bmp`=`0x18035867c`、1→`.jpg`=`0x180358674`、2→`.png`=`0x180358684`）；最终开关 = 条件通过 ∧ `SaveImageEnable` ∧ (`OriginImgEnable`/`RenderImgEnable`) | `180039da0_FUN_180039da0.c:113-209`、`1800393d0_FUN_1800393d0.c:93-97`（`0x430`=InImageSaveTriggerName） |
| 执行体（本批交付） | `tools/SunEyeVision.Tool.SaveImage/`：`SaveImageModule.cs`（`SevModule` 派生，构造单参，`base(param, "SaveImage")`）+ `SaveImageNaming.cs`（纯静态命名/文字/磁盘规则，供自测）+ `SaveImageRenderOverlay.cs`（`[Display]` 取图形）+ `SaveImageTextOverlay.cs`（本文输入端口文字 → `IMultiText` 自绘）；写盘调 `ImageSaveOpenCvHelper.SaveRawImageSyn`/`SaveRoiImageSyn`，未自造编码器与绘制；`AssemblyName=SaveImageCs`，`PackageDir=…\Module(sp)\x64\Collection\SaveImage\` | 本批实现 |
| 时间命名档（G2 已解） | 共享库 `SaveImageTool.dll` 构造函数 0x180049610:44-55 硬编码四种 fmt 模板，`SIL_UTIL_GetUniqueTimestamp` 0x180049d30:92-99 取 `tm_year+1900`/`tm_mon+1`/`_ftime64` 毫秒：0=`yyyyMMddHHmmssfff`、1=`yyyy_MM_dd_HH_mm_ss_fff`、2=`yyyy_MM_dd HH_mm_ss_fff`、3=`yyyy-MM-dd HH.mm.ss.fff`；格式值越界按 0（原厂 `if (3 < uVar3) uVar3 = 0;`，负数同样归 0，`SaveImageNaming.BuildTimeStamp`），后缀 = `"_"+时间戳` | `artifacts/decomp/saveimage/siltool/180049610_FUN_180049610.c:44-55`、`180049d30_FUN_180049d30.c:92-99`、`save/18003b0d0_FUN_18003b0d0.c:84-86` |
| 对象勾选持久化（本方扩展） | 原厂用平台 `ModuleDisplayStatus`/`ModuleId` 单条命令 + `UpdateConfig` 回写；本方平台无该通道，且两键未在声明包出现，改为把勾选累积进已声明的 `SetSaveStatus`：`"<目标ID>-<对象名>:0/1;"`。**通道已核**：参数页经 `IUserBytesData` 写引擎 `BinaryParameters`，执行侧必须用 `TryGetBinaryParam` 读取（字符串参数表不同源，原先用 `TryGetParam` 读不到）；写入按 key 排序避免方案 diff 噪声。订阅清单 `InfoConfig` 原厂由工具壳 `ImportProcess` 维护，本方在参数页订阅/取消时直接写字符串参数，执行侧与参数页同源读取 | `SaveImageDisplayHelper.cs`（`ReadSaveStatus`/`WriteSaveStatus`/`AppendInfoConfig`/`RemoveInfoConfig`）、`SaveImageModule.ReadOptionalBinaryParam`、`AddList_SaveImage.GetParamUnit`（改回 `IUserStringData`，原厂 :84-85） |
| 保存前磁盘检查（G4 部分已解） | `ImageSaveType=NoSave(1)` 时读 `DiskFreespace`（1..0x400）与 `DiskUnit`（0=MByte 移 20、1=GByte 移 30），与目标卷剩余空间比较，不足抛 `IOException` 带原厂错误码 `0xE000020C`；`OverWrite(0)` 不检查（原厂同样只按 `ImageSaveType` 分支）。剩余空间改用 `GetDiskFreeSpaceEx`，同时覆盖本地盘与 UNC 共享（`DriveInfo` 对 UNC 抛异常） | `save/18003d440_FUN_18003d440.c:33-66`；键映射 `0xbcae0=ImageSaveType`、`0xbcbe0=DiskUnit`、`0xbcbc0=DiskFreespace`（`FUN_1800054f0`） |
| 文字叠加（G7 已解） | 采集 `GetProcessText` 0x180038df0：输入端口 `TextContent` 按索引取（数组）、`TextPositionX/Y` 钳制（<`1.192093e-07f`→0；>图宽/高→边界-20）；渲染 `GetProcessGraphic` 0x180037d80：`GraphRateType` 0=1/1=图宽500/2=FontSizeRate（下限 1），字号=`(int)(CharacterSize×纵向缩放 + 0.0f)`（实测常量为 0，截断取整），颜色 `TextColor`（默认 `#66ff00`，前台按 `#RRGGBB` 校验），拼 `text;x,y,flag,content,size,color`；位置数组短于文本数时 flag=1 全部用位置[0]。本方产出 `IMultiText` 交 `ImageSaveOpenCvHelper.DrawShape`，常量已从 dll 实测（`0x359a30=1.192093e-07`、`0x359aa0=20`、`0x359ac8=500`、`0x359a50=0`） | `save/180038df0_FUN_180038df0.c:85-230`、`save/180037d80_FUN_180037d80.c:85-262`、`save/180037540_FUN_180037540.c:70-96`；键映射 `180001fa0/180002000/1800020c0/1800020f0` |
| 复核修正（2026-12-08，独立只读复核发现） | ①`OutputEnable` 为假时不发布 `OutImage*`（原厂 0x180039740:196-210）；②前置读取（FTP 拦截/取图/参数校验）失败同样写 `ModuStatus=0`（原厂 Process 失败置 0，0x1800336b0:341）；③完整路径超 `0x103` 抛 `IOException` 带 `0xE0000209`（原厂 0x180039da0:436-454、680-699）；④盘符根目录 `C:\` 追加日期不再拼成双反斜杠；⑤`TextColor` 非法在前台报错，避免后台绘制线程吞异常 | `SaveImageModule.ExecuteModule/ExecuteCore/SaveToDirectory/GetAvailableFreeSpace`、`SaveImageNaming.BuildDirectory/MaxPathLength/PathTooLongErrorCode`、`SaveImageTextOverlay` |
| 渲染叠加取数通道 | 新增 `SunEyeVision.AppInterface.IDisplayObjectList`（`IList<object> GetDisplayList()`），由 `ParamRoot` 实现（已带 `[SevExternPath("[Display]")]`）；工具侧 `SevSolution.Instance[<模块全名>.[Display]"]` → `IDisplayObjectList` → 每项 `IDisplayObject.TypeA`/`IsDisplayA` + `IGetResultValue.GetValue(uint.MaxValue)` → `List<object>`；三个接口均在 `AppInterface`，工具 Runtime 不引用 `XmlParser` | `framework/SunEyeVision.AppInterface/Apps.Interface/IDisplayObjectList.cs`、`ParamRoot.cs:21`、`ObjectBase.cs:533`、`SevModule.cs:1619-1656` |
| 模板复用 | `SaveImageControl` 自带 `datatemplate/paramusercontroldatatemplate.xaml` 为**空字典**；`AddList_SaveImage.DisplayType="AddList"`、`ButtonSelecter_DisplayObject.DisplayType="ButtonSelecter_sub"`，两键本方模板字典已存在 → **无需新增模板键** | 反编译 xaml 全文；`controls/SunEyeVision.XmlUi/styles/paramusercontroldatatemplate.xaml:255`、`:2993` |

未实现（缺证据或本方无运行时，按纪律不猜、不静默降级）：

- **按天清理与缓存释放（原点无执行链）**：`ImageMemoryDay`/`OriginImgCache`/`RenderImgCache` 在 `SaveImage.dll` 内仅被参数注册函数引用（`180001d30`/`180002060`/`180001af0` 等），`Process`/`Prepare`/`SetProcessOutput` 链未读取；本方不做定时清理，按原厂"仅声明参数"如实登记；
- **G3 BigFile 通道键**：`SetProcessOutput` 读参数表键 `0x1803bcfa0`/`0x1803bcfc0` 后 `VM_M_SetString(param_2,"BigFile",…)`，两键由 `Init` 经虚表 `+0x18` 从 `SIL_GetSaveBigFile(local_310,local_168,0x104)` 写入；`FUN_1800054f0` 无字符串映射（运行时动态注册）。本方无 `SIL_SetSaveBigFile`/`SIL_GetSaveBigFile` 对应实现，`BigFile` 输出端为空实现；
- **G5 FTP 上传链**：`SIL_IO_SetFtpInfo((int)param_1[9], plVar19, param_1 + 0xae)` 位于 `save/18003dc60:1040`（`SIL_SetParam` 分支内，前置 11 个 `FUN_18001b050` 参数名命中）；`FTPEnable/ConnectEnable/ServerIP/ServerPort/UserName/Password` 在 `SaveImage.dll` 执行链内无字符串读取点，凭据只在共享库内消费，上传与失败语义无从取证。本方无该运行时，**`FTPEnable`/`ConnectEnable` 为真时执行即抛 `NotSupportedException`**；
- **G6 调试信息**：`InDebugInfo`（`InDebugInfoState/Size/Addr`）、`DebugInfoSave`、`CodingFormat` 在 `SaveImage.dll` 执行链内无读取点（`DebugInfoSave` 仅见 `native/180001eb0`、`CodingFormat` 仅见 `native/1800021b0` 的参数注册），按未迁移处理，不产出调试信息叠加；
- **G7 订阅列表项模板**：原厂与本方 xaml 均无 `FrontDisplayItem` 的 `DataTemplate`，勾选行渲染来源未取证；
- **参数页 7 个订阅类**：已迁（见上表），参数页第三分组可正常展开并与订阅参数联动；
- **渲染图叠加（已实现）**：原厂把绘制交给平台（`RenderImage`@0x18003c2d0 按 12 类分派后送 SIL，日志串 `render from cv to sil`、`output from sil to shared`，`SaveImage.dll` 内无绘制代码），本方无 SIL 渲染通道，改为**从订阅模块的 `[Display]` 参数根取当次图形自绘**：
  - 订阅清单 `InfoConfig`：原厂由工具壳 `ImportProcess` 维护，本方在参数页 `SaveImageDisplayHelper.Add/Remove` 直接写字符串参数（与执行侧 `TryGetParam` 同表）；
  - 取数三层全为接口，工具 Runtime 不引用参数页框架：`IDisplayObjectList`（新增，`ParamRoot` 实现，枚举 `<模块>Display.xml` 产出的对象）、`IDisplayObject`（`TypeA`/`IsDisplayA`）、`IGetResultValue.GetValue(uint.MaxValue)`（取最新一次执行结果，图形集合为 `List<object>`，元素即 `SunEyeVision.Data.ShapeDefine` 的 `IShape`）；
  - 目标判定 `SaveImageNaming.IsOverlayTarget`：14 类白名单 ∧ 当前可见，等价原厂 `SaveImageHelper.CheckObject`；
  - 落盘：有图形走 `ImageSaveOpenCvHelper.SaveRoiImageSyn`（内部 `DrawShape` 覆盖 14 类），无图形走 `SaveRawImageSyn`（与无订阅时的行为一致）；
- **图形线宽缩放未迁（缺消费语义证据）**：原厂 `GetProcessGraphic` 0x180037d80:117-122 把 `GraphRateType` 换算结果写进 `param_1+0x714/+0x718`，但这两个字段由共享库 SIL 渲染器消费，本 DLL 内无消费点；本方 `ImageSaveOpenCvHelper.DrawShape` 直接使用图形自身 `StrokeThickness`，不做全局缩放，**本批不改框架绘制层，如实登记**；
- **落盘为异步队列（与原厂 SIL_PostTask 同型）**：`SaveRawImageSyn`/`SaveRoiImageSyn` 实际是 `TaskFactory.StartNew`（`ImageSaveOpenCvHelper.cs:60-63、100-103`），编码/写盘失败只触发 `ErrorEvent`/后台异常；`ModuStatus=1` 语义是"已入队"，不等于文件已落盘。原厂同样把写盘投给平台任务，此处如实登记，真机验证以文件实际生成为准；
- **有意偏差（报错优先）**：`ImageType` 越界值与 `DiskFreespace/DiskUnit` 越界值本方可直接报错，原厂分别回落 `.jpg`/放行（`180039da0:197-210`、`18003d440:71-79`）；声明枚举与 UI 范围外的取值正常不会被触发，验收时按有意偏差记录；
- **单条命令 vs 集合体**：`SetSaveStatus` 集合体按 key 排序写入（`SaveImageDisplayHelper.WriteSaveStatus`），读取按"ID-对象名"精确匹配，顺序无关；重启宿主后的恢复随方案参数保存，待合并后统一真机验证；对象名含 `;` 时会截断条目（原厂同为 `;` 分隔，风险等同，未额外转义）；

下一步（按依赖顺序）：合并其他分支后统一真机验证（时间档落盘命名、渲染图叠加 + 文字实际渲染、参数页勾选重启恢复、磁盘不足提示）→ 若后续接入 SIL 等价运行时再补 FTP/BigFile；`ModulePathGenerate.txt` 只核对不改。

本批验证：

- 声明包 8 份 SHA256 与原厂逐份一致（本批未改声明包）；
- `tools/SunEyeVision.Tool.SaveImage` 构建 0 错误 0 警告；
- `framework/SunEyeVision.XmlParser` 构建 0 错误 0 警告；
- 宿主 `dotnet build host/SunEyeVision/SunEyeVision.csproj -c Release` 成功（存量警告，0 错误）；
- 部署目录 9 文件（8 声明 + `SaveImageCs.dll`），`SaveImageCs.dll` SHA256 `3FB8A377…` 与 `artifacts/obj/Release/SunEyeVision.Tool.SaveImage/SaveImageCs.dll` 逐字节一致；
- `artifacts/calipertest` 新增 `TestSaveImage()` 64 项（条件/段/路径/扩展名/后缀含时间 4 格式与越界回落/文件名/目录含盘符根/叠加白名单/勾选集合体/磁盘/文字钳制与字号/坐标按轴独立取），`saveimage.*` 全 PASS，全量 `ALL PASS`（既有用例无回归）；
- 本批经独立只读复核（`audit-saveimage`）对照五条证据链，修正 5 处偏差（时间格式回落、OutputEnable、ModuStatus、路径长度、盘符根/颜色校验），并核实 `SetSaveStatus` 二进制通道与 `InfoConfig` 写入点；
- 复核复检（同日第二轮）：①字号取整维持 `Truncate`——复核提出“应为 `+0.5` 四舍五入”，实测 `0x180359a50` 处 4 字节为 `00 00 00 00`（0.0f），原判成立，不改；②文字 X/Y 改为两轴各自判断（原厂 `0x180038df0:241-256` 独立补齐），新增 `SelectTextPosition` 与 4 项用例；③可选数组端口元素无值由“抛异常”改为“记日志后 break”（原厂 `0x180038df0:85-99`、`:170-190`），不再让整模块失败；④磁盘检查顺序维持“先建目录再查剩余空间”——原厂 `SIL_IO_CreateDirectory` 在 Prepare `0x180039da0:310`，磁盘检查在 RenderImage `0x18003c2d0:748` 调用 `0x18003d440`，复核建议的“先查后建”与原序相反，且 `GetDiskFreeSpaceEx` 需要目录已存在；
- 未启动产品，未做真机落盘、文字渲染像素与界面验收（合并统一测试时验证）。

## 光源工具迁移（2026-12-08，本工作区 `feature/parallel-dev`，总表 `T10`）

`Collection/LightModule` 已交付**执行体 + 参数页控件 + 声明包**：`LightModuleCs.dll`（`tools/SunEyeVision.Tool.LightModule/`）、
`EnumerationLightForLight`（`framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/`）、声明包 `modules/Collection/LightModule/`（8 份逐份一致）、
宿主新增 `GlobalCommSet` 功能键（`host/SunEyeVision/AppMainWindow/TitleMenueItemData.cs`）。

**推翻上一轮结论**：此前把「光源控制器命令码/波特率/帧格式无证据」当作不可落地的阻断项。实测该原生模块**不接设备通信**——
`LightModule.dll`（x86_64，82944 字节，SHA256 `9ad00658…043c3`）导入表只有 `ModuleFrame.dll`
（`VM_M_GetInt/GetFloat/GetString/SetInt/SetFloat/SetString/SetBinayData/ReportData/GetCurrentConfigByFile/GetDefaultConfigByFile/GetCreateModuleCause/GetModuleId`）、
`HSlog.dll`、`KERNEL32.dll`、`MSVCP120/120N`、`MSVCR120`，无串口/Socket/设备驱动。执行体只做「读参数 → 拼载荷 → 写输出」。

| 项 | 结论 | 证据 |
|---|---|---|
| 模块入口 | 工厂 `CreateModule` @0x18000cc30 → `Init` @0x180009cf0；执行 `Process` @0x18000a790；参数 `GetParam` @0x180009110 / `SetParam` @0x18000b510；清单 `GetAllParamList` @0x180008f20（读同目录 `LightModuleAlgorithm.xml`） | REA（Ghidra 12.1.4 headless）反编译 |
| 通道结构 | 8 个通道块，步长 `0x2c`：通道号(4)/启用(1)/亮度(4)/光源状态(4)/沿类型(4)/持续时间(4)/保留 20B；`Init` 只写通道号，其余清零 | `Init` @0x180009cf0 写入偏移 0x1c/0x48/…/0x150 |
| 下发载荷 | `memcpy_s(&buf,0x2ec,this+0x38,0x2ec)` → `VM_M_SetBinayData(this+0x30,"LightDeviceParamSetTrigger",&buf,0x2ec)`；头 0x1c（序号/类型/GUID16/TriggerTime）+ 8×0x2c，其余清零 | `Process` @0x18000a790；键串 @0x180010680；0x2ec 长度 |
| 点亮门控 | 设备未选（`struct[0]<0`）跳过下发；`InputString` 只认 `"OK"`/`"NG"`，需分别配 `OutputType=1/2` 才下发；跳过时 `ModuStatus=0`，Enable/Brightness 照写 | `Process`；`LightParam.OutputTypeEnum`（OK=1/NG=2） |
| 亮度上限 | 视觉控制器（类型 103/104/105/107/109/110/114）0..100；其余 0..255；旧类型 7、8 跳过上限；越界返回 `0xe000030e` | `FUN_180008600`；`SetParam`/`Process` 校验分支 |
| 输入覆盖 | `InputChannel1..8Brightness` 取到值即覆盖参数亮度 | `GetInputInfor` @0x180008fa0 |
| 布尔口径 | 只把字面 `"False"` 当假（6 字节比较），`"0"`/`"false"`/空串都是真 | `SetParam` @0x18000b510 的 8 处比较 |
| 输出顺序 | `ModuStatus` 先写（1=已下发/0=未下发），再 8 路 `Enable`，再 8 路 `Brightness`（逐路校验，越界中断） | `Process` @0x18000a790 的 SetInt 序列 |
| State/Edge/Duration 输出 | 仅当设备类型 ∈ [2,6] 才写 24 项；参数页存的是映射后的 101..114/201，正常路径下该条件不成立（照原件保留） | `Process` 的 `struct+4-2U < 5` 分支 |
| 声明差异（照原件保留） | 参数页声明 1..8 路 Enable/Brightness 与 State/Edge/Duration，但 `LightModuleAlgorithm.xml` 只声明 1..4 的 State/Edge/Duration；`LightModule.xml` 只声明 6 路输出。7/8 路值仍进载荷，端口无则不写 | 两份声明包逐项对照 |
| 参数页控件 | 原件 `LightModuleControl.dll` 只有一个类型 `Apps.XmlParser.ParamTab.EnumerationLightForLight`（`DisplayType` 复用 `EnumerationLight`，`OpenGlobalLight` 先 `GlobalLightSet`、失败退 `CommSet`） | `legacy/docs/07-工具逆向/decompiled/ModuleControls/LightModuleControl/Apps.XmlParser.ParamTab/EnumerationLightForLight.cs:5-17` |
| 跨层入口 | 原件参数页直连 WPF 层 `ToolControl.CommSet()`；本方框架层不引用 WPF，改由宿主注册 `FunctionManager` 键 `"GlobalCommSet"`，与既有 `GlobalLightSet`/`GlobalCameraSet` 同形态 | 宿主 `TitleMenueItemData` 构造；`ToolControl.xaml.cs:293` 的 `GlobalCommSet` 分派 |

未保留/未实现（如实登记）：
- **光源控制侧消费方未迁**：`LightDeviceParamSetTrigger` 由原厂光源控制模块消费下发到硬件；本产品该消费方（Global 光源控制/驱动）不在本批范围，载荷只写到模块二进制参数，**不会实际点亮光源**。真机验收以「载荷内容正确 + 端口值正确」为准，不以硬件点亮为准。
- **`ModuRunTime` 不发布**：原生 DLL 内无该字符串，由执行引擎统一上报。
- **保留区 0x168..0x2eb 未确认**：原件未见写入，本方同样清零，未按猜测填值。
- **设备类型映射 `FUN_18000c6d0`（旧类型→101..114/201）未迁**：本方按参数页写入的 `LightDevice` 字符串取值，不再二次映射。

验证：`tools/SunEyeVision.Tool.LightModule` 构建 0 错误（1 条 `GlobalScript` 存量警告）；XmlParser 0 错误 0 警告；宿主 Release 0 错误（32 条存量警告）；
部署目录 9 文件（8 声明 + `LightModuleCs.dll` 10752 字节）；`artifacts/calipertest` 新增 `TestLightModule()` 39 项（载荷布局/头字段/GUID 截断与补齐/1、8 通道块偏移/布尔口径/设备解析/亮度上限/越界异常/点亮门控），`light.*` 全 PASS，全量 `ALL PASS`。
未启动产品，未做设备下拉与设置窗的人工验收（合并统一测试时验证）。

## 工具线 A 派工（2026-12-08）

用户要求把一部分工具卡分给工具线 A。已出派工单
[`handoff/2026/12/handoff-工具线A-第4档测量定位五包-20261208-100020.md`](handoff/2026/12/handoff-工具线A-第4档测量定位五包-20261208-100020.md)，
基线 `feature/parallel-dev @ a65e1a518`。

派工范围：`T12`–`T16` 五包（旧 `#92`–`#96`；Measurement / Location / Calculation，属 A 线职责）。
派工前已核对四项门槛，**均无共享层依赖**：

| 门槛 | 结论 |
|---|---|
| 专属控件 dll | 五包原件目录均无 `*Control.dll`、无 `Librarys.Config` |
| 参数页控件类型 | `ROISelecter`/`RadioSelecter3`/`AddButton_LinePair`/`LinePair`/`MultiTrigger`/`Condition`/`ImageViewConfig` 均已在 `framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/`；`ROISelection`/`BrigdgeSetter`/`ObjectLine` 是成员字段不是缺失类 |
| 控件模板键 | `paramusercontroldatatemplate.xaml` 已含 `ROISelecter`/`RadioSelecter3`/`AddButton_LinePair` |
| 路径注册表 | `ModulePathGenerate.txt` 第 4/113/118/164/166 行已含对应模块 |

建议顺序：`T12 IMVSLineAlignModu`（无图像纯几何，3 参数）→ `T13 IMVSCaliperEdgeModu` →
`T15 IMVSEdgeWidthFindModu` → `T14 IMVSIntensityMeasureModu` → `T16 IMVSEllipseFindModu`（椭圆拟合最重）。

不派工：`T86`（模型链阻塞）、`T87`/`T88`（标定格式）、`T91`（组容器）、`T01`/`T02`（图像处理，本工作区已于 2026-12-08 交付
`IMVSImageCombineProcessModu`/`IMVSImgStitchCalibModu`，A 线不再承接）。

本条只派工，未改任何代码；A 线回报后由本线统一合并与集成回归。

### 第 2 批：逻辑工具整类（2026-12-08，用户决定"逻辑工具都分出去"）

用户决定：逻辑工具整类交给工具线 A，并**放开 A 线共享层**（参数页控件、控件模板、模块路径注册表由 A 线自行迁移）。
派工单：[`handoff/2026/12/handoff-工具线A-逻辑工具整类-20261208-100500.md`](handoff/2026/12/handoff-工具线A-逻辑工具整类-20261208-100500.md)，基线 `8172a35d1`。

派工范围：原厂 `Logic/` 分类 **19 包** = `T17`–`T35`（旧 `#71`–`#80` + `#152`–`#160`；本单为该段卡号权威定义，
按包名排序）。`IMVSGroup` 不派（Group 新增迁移暂停，已交付声明包）。

派工前实测（名级核对，非最终清单）：

| 事项 | 结论 |
|---|---|
| 专属控件 dll | 19 包中 18 包带 `*Control.dll`（`DataFilterModule` 两个），仅 `TriggerModule` 无 |
| 参数页控件缺口 | 约 37 个控件/节点类型在本方缺类（`Format`、`CurStatus`、`DataSortConfig/Param`、`DataClassificationConfig/Param`、`DataFilterConfig/Param`、`ButtonSelecter_IOVar(_Record)`、`ButtonSelecter_StringComp`、`ButtonSelecter_LogicItem`、`EnumerationLogicType`、`TimeConfig`、`Selecter_TimeStatistic`、`AddButton_Logic/If/PointSet/SaveText`、`RangeConditionF`、`ButtonSelecter_RangeConF/IfBranch/PyShell/Shell`、`ListParam(Str)`、`Textinshell`、`SaveTextItem`、`XCoord/YCoordButtonSelecter`、`GroupDisplayParamForGraphicsSet`、`Enumeration_IfModule`、`LogicOperationItem`、`EnumEntry_LogicType`、`InnerButtonSelecter`、`RelatedItems`、`DisplayTitle` 等） |
| 路径注册表 | 17 包已注册；**缺 `DataSortModule` 与 `DataRecordModule` 两行**（表内 `SortModule`/`DataStatisticsModule` 在 4.4 安装目录无对应包），按派工单只追加这两行 |
| 需平台能力 | `T20 TriggerModule` 是跨流程触发（`TriggerProcedureID`），`T33`/`T35` 是脚本执行；三者先取证，缺能力只出缺口记录，不改执行层 |

碰撞规则（本批新增）：A 线新增控件类各写各文件；`paramusercontroldatatemplate.xaml` 只追加新键、不改既有块；
`ModulePathGenerate.txt` 只追加两行；`framework/SunEyeVision.Core/**`、`host` csproj、`slnx`、
`Directory.Build.*`、语言资源、本线已交付工具与 `modules/**` 既有包仍为禁区。

可选扩展：`T36 CalculatorModule` 的 `ButtonSelecter_CalculatorPro` 与本次控件族同源，A 线控件批次顺手可一并接；
`T38`/`T37`（`IMVSSinglePointAlignModu`/`CoordinateTransform`）仍待证据，留在 C 区。

本条只派工，未改任何代码；本线**不再接逻辑工具卡**。

---

## 核对发现登记（2026-12-10）

账本声称 vs 真实实现核对中发现的口径问题，供后续裁决（本轮只登记，不改 AGENTS.md 或产品结构）：

| # | 声称来源 | 声称 | 实测 | 影响 | 建议 |
|---|---|---|---|---|---|
| 1 | `AGENTS.md` 仓库入口 | 产品唯一入口 `v2/SunEyeVision.slnx`，新代码一律进 `v2/` | `v2/` 下无任何 `.slnx`/`.sln`；真实解决方案为根 `SunEyeVision.slnx`（已登记 Design/WPF/CodeBuild/Tests/HostShell 全部工程） | 入口口径与产品实际结构脱节，照 `AGENTS.md` 找入口会落空 | 裁决：是 `v2/` 迁移未落地，还是 `AGENTS.md` 描述的是目标态。二选一后统一，不留双口径 |
| 2 | 本账本顶部（原） | 统一基线 `c78d2fb2a`，`feature/parallel-dev`，未推送 | HEAD `c8a1d61ba`/`main`，已合入 `6864cc541` | 基线过期 | 已于本轮顶部更正 |
| 3 | 本账本「顺带修复」 | 方案名 `release.sol→release.sev` 已修 | 生成工程仍写 `release.sol`，无 `.sev` 落地代码 | 若 `.sev` 是预期方案格式则功能未闭环 | 见该条目旁存疑标注，待查方案格式约定 |

> 核对口径：只登记"账本/规则声称"与"真实代码/Git"的差异，不擅自改动规则文件或产品结构；裁决由用户决定后再统一。

## P0 工具卡逆向证据核对（2026-12-10）

对象：E 盘逆向库 `E:\SunEyeVision_V2\docs\07-工具逆向\` 的 23 张 P0 卡（`index.json` 实测，generated 2026-11-07）。判据：以每张 `evidence.json` 的实体数组为准，不采信 `status`/`evidenceState` 标签。

### 实测结论（三分）

| 分类 | 数量 | toolId | 依据 |
|---|---|---|---|
| 有源码级证据 | 8 | `dataanalysismodule`/`datasetmodule`/`globalvariablemodule`/`imvscolortransformmodu`/`imvsgeometrictransformmodu`/`imvsscaletransformmodu`/`savetextmodule`/`stringcomparemodule` | `sourceEvidence` 3–5 条（真实文件+成员清单）、`managedMembers` 1、`nativeFunctions` 1；`sourceEvidence[].path` 根为 `analysis/decompiled/...`，**已于 2026-12-10 全盘扫描确认在 `D:\MyWork\Rea逆向\analysis\` 下，证据未断**（详见下方「可达性」更正） |
| 纯清单（四数组全空） | 15 | `commmanagermodule`/`coordinatetransform`/`dataclassificationmodule`/`datafiltermodule`/`dataqueuemodule`/`datarecordmodule`/`datasortmodule`/`globaltriggermodule`/`graphicssetmodule`/`imvsmultilabelfiltermodu`/`lightcontrol`/`localvariablemodule`/`procedurecomm`/`solutionmodule`/`triggermodule` | `sourceEvidence`/`managedMembers`/`nativeFunctions`/`runtimeObservations` 全空，仅 `sourceReports` 1 条入口，`unknowns` 为"尚未开始该工具的源码级闭环逆向" |
| 有实机观察 | 0 | — | 23 张卡 `runtimeObservations` 全为 0 |

> 关键更正：`status=source-partial` 的 8 张卡里，`coordinatetransform` 实为四数组全空（标签夸大）；标签不可靠，以实体数组为准。

### 可达性（决定补证路径）

- 原厂安装目录 `C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64` **存在**，17 个分类目录齐全，抽样 4 个 P0 模块目录（CoordinateTransform/TriggerModule/CommManagerModule/IMVSColorTransformModu）均在。
- `evidence.json` 里 `originalSourcePath` 写的是 `D:\Program Files\...`（盘符错误，实际在 C 盘）——补证时按 C 盘路径。
- **【2026-12-10 更正】** 8 张有证据卡的 `analysis/decompiled/iMVS-6000PlatformSDKCS.PublicAudit/...` 源码**真实存在**于 `D:\MyWork\Rea逆向\analysis\`（前次只搜 E 盘与 Administrator，漏了 D:\MyWork，误判为"全盘不存在"）。该 `analysis/` 是独立的"VisionMaster 独立兼容重建"工作区（`Rea逆向/VisionReplica.slnx`）的证据主体：**63 子目录 / 68132 个 .cs**，其中 `vm-framework-architecture-20261030` 55700 cs、`full-audit` 5901 cs、`decompiled` 2711 cs（含 iMVS-6000PlatformSDKCS.PublicAudit 751 / VM.Controls 289 / VM.PcUI 162 / VMControls.WPF 215 / VMBaseControls 133 / VM.Core 114 / VM.PlatformSDKCS.Audit 158 / Apps.XmlParser.CapabilityAudit 365 等）。`ColorTransformModuParams.cs` 精确命中。证据路径有效，无需重新反编译。
- 本工作区 `docs/07-工具逆向/decompiled/` 只有运行界面那 4 子集，**不含**上述 SDK 源码；它们在 `D:\MyWork\Rea逆向\analysis\`。
- 该库进度文档：`docs/COMPLETE-REVERSE-TASK-LIST.md`（一次列全，授权范围 10/10=100% 但人工验收单列，当前目标 C03 Blob 差分，入口链 E0–E7 八门未闭，162 目录工具 161 未建立+1 partial）、`docs/ALL-TOOLS-IMPLEMENTATION-STATUS.json`、`docs/reverse/`、`docs/acceptance-evidence/`。

### 补证优先级与路径（可执行）

| 优先级 | 对象 | 动作 | 取证路径 |
|---|---|---|---|
| 1（最快闭环） | 8 张有证据卡 | **更正**：源码已在 `D:\MyWork\Rea逆向\analysis\`，无需重新反编译；改为修正卡里 `sourceEvidence[].path` 的相对根指向（现按 E 盘库解析会落空），复核成员清单后升级 `source-indexed` | 直接读 `D:\MyWork\Rea逆向\analysis\decompiled\iMVS-6000PlatformSDKCS.PublicAudit\...`；原生 ABI 用 REA MCP（Ghidra 12.1.4） |
| 2 | 15 张纯清单卡（原厂目录在） | 按技能 §5 五步从零补证：配置 XML（`ToolItemInfo.xml`/`*AlgorithmTab.xml`/`*Cs.xml`）→ 托管结构（REA）→ 托管语义（decompiled）→ 原生（REA）→ 实机（agent-desktop） | 每张卡按 5.6 七段取证，先落 `acceptance/` 再改码 |
| 3 | 全部 23 张 | 补 `runtimeObservations`：实机跑原厂程序截图（带版本+方案+操作+观察状态） | agent-desktop（PowerShell 调用，见技能 5.5） |

### 状态

本轮只做核对与规划，**未改任何卡、未补任何证据、未动产品代码**。补证执行需用户确认后按上表优先级开工。

## 逆向证据统一库落地（2026-12-10）

按用户决定"全部迁到 E 盘一个专门路径统一管理"，把原先分散在三个独立 git 仓库的逆向资产集中到 `E:\逆向证据库\`。

| 分区 | 原位置 | 规模 | 校验 |
|---|---|---|---|
| `analysis\` | `D:\MyWork\Rea逆向\analysis` | 322414 文件 / 23.9GB | robocopy 增量复跑零差异 + SHA256 抽样一致 |
| `工具卡库\` | `E:\SunEyeVision_V2\docs\07-工具逆向` | 7466 文件 / 80.6MB | 文件数/体积一致 |
| `运行界面反编译\` | 主线 `docs/07-工具逆向/decompiled` | 1387 文件 / 7.6MB | 一致 |
| `原生逆向\` | 主线 `docs/07-工具逆向/native`（盘点时漏查，迁移中发现补迁） | 21409 文件 / 61.5MB | 一致 |
| `文档证据\` | `D:\MyWork\Rea逆向\docs`（工具卡 `docs/` 引用目标） | 14193 文件 / 681MB | 一致 |

**关键决策与事实**
- 全部**复制**、源目录暂留作回退，确认后再决定是否清理。`analysis` 被 `.gitignore`（`analysis/*`）排除、不进 git，属纯本地资产，故显式物理迁移，git 搬迁带不走。
- 发现并修正一处历史断链根因：工具卡 `evidence.json` 的 `analysis/decompiled/...` 与 `docs/...` 路径原本跨库指向 D 盘 Rea逆向，统一后分别落到 `analysis/`、`文档证据/`。路径解析规则登记在 `E:\逆向证据库\路径引用修正清单.md`，**未批量改 162 张卡**（最小改动原则）。
- `evidence.json` 的 `originalSourcePath` 写 `D:\Program Files\...` 为笔误，原厂实际在 C 盘。
- 统一入口 `E:\逆向证据库\index.html`（自包含静态页，file:// 直开）+ `README.md`；主线 `docs/07-工具逆向/README.md` 已留指针。

**状态**：迁移与校验完成（T19–T24 全闭口）。源目录清理、卡内路径脚本化替换均为可选项，未执行。
