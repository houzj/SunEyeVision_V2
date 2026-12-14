# 原厂能力双向对照 — Logic / Communication / Global 族（原厂 41 模块）

> 只读取证，未改产品码/清单、未跑 build、未 commit。取证日 2026-12-12。
> 原厂基准：`C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\`（本轮 41 个 ToolItemInfo.xml：Logic 20 / Communication 5 / Global 16）。
> 工具卡库：`E:\逆向证据库\工具卡库\pages\`（本轮 41 卡全命中）。状态口径：绿=归一化逐行一致；绿*=合理偏差有证据（C++→C# / .NET 跨代 / Halcon 后端参数 / 改名四类豁免）；黄=证据不足或等价实现非逐行；红=能力缺失。
> 状态复用：26 项沿用 `.tmp/already-evidenced-baseline.md`（129 工具消费层举证）；15 项本轮新增取证。

## 取证四路径（均查全）
1. **统一库 + 工具卡库**：41 卡全部命中；徽章 8 source-partial / 2 source-confirmed(源码已定位) / 31 inventory-only(仅有清单)。卡附 `tools/<id>/evidence.json` 等逆向记录，Global 内建件多为 `inventory-only / evidenceState=unknown`。
2. **本机 SDK**：41 个 ToolItemInfo.xml + Algorithm/Display/Cs XML 齐全；发现 9 项 `<name>`≠目录名（见改名映射）。
3. **`.testdata\rea\` + `docs/07-工具逆向/`**：`legacy/docs/07-工具逆向/tools/` 有全部 Global 内建件的逆向目录（evidence.json/ui-preview.json）；Core 反编译注释见 `SevGlobalCameraModule.cs:9-12`（原件 DLL sha256 逐语句迁移）。
4. **别名全组合**：ToolItemInfo `<name>` / 目录名 / Tool 工程名 / config ini 键四组交叉（如 `CameraIOModule`→`CameraIOOutput`→`SunEyeVision.Tool.CameraIO`；`LocalVariableModule`→`GlobalVariableModule`）。

## 一、Logic 族 20 模块

| # | 原厂目录 / ToolItemInfo `<name>` | 工具卡（title / badge） | 本仓对应（工程 + file:line） | 状态 | 改名/备注 |
|---|---|---|---|---|---|
| 1 | AndModule / AndModule（pri=5） | 逻辑 / 仅有清单 | `SunEyeVision.Tool.AndModule` → `tools/SunEyeVision.Tool.AndModule/AndLogic.cs:20`；`modules/Logic/AndModule` | 绿* | 跨代 C++→C#，豁免 |
| 2 | BranchModule_STD / 同名（disp=IFBRANCH, pri=1） | 分支模块 / 源码部分恢复 | `SunEyeVision.Tool.BranchModule_STD` → `BranchModule_STDModule.cs:22` | 绿* | 同名 |
| 3 | BranchStringCpmL / **BranchStringCpm**（disp=IFBRANCH, pri=3） | 分支字符 / 仅有清单 | `SunEyeVision.Tool.BranchStringCpmL` → `BranchStringCpmLModule.cs:19` | 绿* | 改名去 L 尾；卡仅清单级 |
| 4 | DataClassificationModule / 同名（pri=100） | 数据分类 / 仅有清单 | `SunEyeVision.Tool.DataClassificationModule` → `DataClassificationLogic.cs:8` | 绿* | 同名 |
| 5 | DataFilterModule / 同名（pri=100） | 数据筛选 / 仅有清单 | `SunEyeVision.Tool.DataFilterModule` → `DataFilterAlgorithm.cs:15` | 绿* | 同名 |
| 6 | DataRecordModule / 同名（pri=17） | 数据记录 / 仅有清单 | `SunEyeVision.Tool.DataRecordModule` → `DataRecordLogic.cs:8` | 绿* | 同名 |
| 7 | DataSetModule / 同名（pri=13） | 数据集合 / 源码部分恢复 | `SunEyeVision.Tool.DataSetModule` → `DataSetLogic.cs:8` | 绿* | 同名 |
| 8 | DataSortModule / 同名（pri=100） | 数据排序 / 仅有清单 | `SunEyeVision.Tool.DataSortModule` → `DataSortLogic.cs:8` | 绿* | 同名 |
| 9 | FormatModule / 同名（pri=6） | 格式化 / 仅有清单 | `SunEyeVision.Tool.FormatModule` → `FormatLogic.cs:19` | 绿* | 同名 |
| 10 | GraphicsSetModule / 同名（disp=IMAGE, pri=18） | 图形收集 / 仅有清单 | `SunEyeVision.Tool.GraphicsSetModule` → `GraphicsSetLogic.cs:15` | 绿* | 同名 |
| 11 | **IMVSGroup** / **%Group%**（disp=GROUP, pri=10） | Group / 源码部分恢复 | 框架承载：`framework/SunEyeVision.Core/Sev.Core/IMVSGroup.cs:20`、`SevModuleSet.cs:1652`（AddModuleByName 命中 IMVSGroup）；无独立 Tool 工程 | 绿* | 改名 IMVSGroup→%Group%；组类型由 Core 承接，非缺口 |
| 12 | IfBranchModule / 同名（disp=IFBRANCH, pri=0） | 条件分支 / 仅有清单 | `SunEyeVision.Tool.IfBranchModule` → `IfBranchModuleModule.cs:22` | 绿* | 同名 |
| 13 | IfModule / 同名（pri=0） | 条件检测 / 源码已定位 | `SunEyeVision.Tool.IfModule` → `IfConditionLogic.cs:8` | 绿* | 同名；卡 badge=源码已定位 |
| 14 | PointSetMODU_STD / 同名（pri=11） | 点集 / 仅有清单 | `SunEyeVision.Tool.PointSetMODU_STD` → `PointSetLogic.cs:16` | 绿* | 去 MODU_STD 尾 |
| 15 | PyShellModule / 同名（isVisible=true, disp=SHELL, pri=9） | Python脚本 / 仅有清单 | `SunEyeVision.Tool.PyShellModule` → `PyGlobalVariableBridge.cs:21`；桥接 `SevScriptVariableChannel.cs:9` | 黄 | 脚本宿主等价实现非逐行（消费层口径） |
| 16 | SaveTextModule / 同名（pri=4） | 文本保存 / 源码部分恢复 | `SunEyeVision.Tool.SaveTextModule` → `SaveTextLogic.cs:41` | 绿* | 同名 |
| 17 | ShellModule / 同名（disp=SHELL, pri=9） | 脚本 / 仅有清单 | `SunEyeVision.Tool.ShellModule` → `ShellModuleModule.cs:21` | 黄 | 脚本宿主等价实现非逐行（消费层口径） |
| 18 | StringCompareModule / 同名（pri=8） | 字符比较 / 源码部分恢复 | `SunEyeVision.Tool.StringCompareModule` → `StringCompareAlgorithm.cs:13` | 绿* | 同名 |
| 19 | TimeStatisticModule / 同名（disp=TIMER, pri=12） | 耗时统计 / 仅有清单 | `SunEyeVision.Tool.TimeStatisticModule` → `TimeStatisticAlgorithm.cs:16` | 绿* | 同名 |
| 20 | TriggerModule / 同名（pri=17） | 触发模块 / 仅有清单 | `SunEyeVision.Tool.TriggerModule` → `TriggerModuleModule.cs:18` | 绿* | 同名 |

## 二、Communication 族 5 模块

| # | 原厂目录 / ToolItemInfo `<name>` | 工具卡（title / badge） | 本仓对应（工程 + file:line） | 状态 | 改名/备注 |
|---|---|---|---|---|---|
| 1 | CameraIOModule / **CameraIOOutput**（disp=COMMUNCATION, pri=2） | 相机IO通信 / 源码部分恢复 | `SunEyeVision.Tool.CameraIO` → `CameraIOLogic.cs:31`；`modules/Communication/CameraIOModule` | 绿* | 双重改名：目录 CameraIOModule→xml CameraIOOutput→工程 CameraIO |
| 2 | DataAnalysisModule / 同名（pri=14） | 协议解析 / 源码部分恢复 | `SunEyeVision.Tool.DataAnalysis` → `DataAnalysisLogic.cs:29` | 绿* | 改名去 Module；模块目录仍全名 |
| 3 | DataAssembleModule / 同名（pri=15） | 协议组装 / 源码部分恢复 | `SunEyeVision.Tool.DataAssemble` → `DataAssembleLogic.cs:18` | 绿* | 改名去 Module |
| 4 | ReadDatasModule / 同名（disp=COMMUNCATION, pri=0） | 接收数据 / 仅有清单 | `SunEyeVision.Tool.ReadDatas` → `ReadDatasLogic.cs:17` | 绿* | 改名去 Module |
| 5 | SendDatasModule / 同名（disp=COMMUNCATION, pri=1） | 发送数据 / 仅有清单 | `SunEyeVision.Tool.SendDatas` → `SendDatasLogic.cs:44` | 绿* | 改名去 Module |

## 三、Global 族 16 模块

> 固定 ID 证据（本轮核对）：`framework/SunEyeVision.Core/Sev.Core/SevSolution.cs:1624-1635`（变量 13000 / 通信 11000 / 相机 12000 / 光源控制器 14000），`SevCorePlatformBackend.cs:817-838`（PreferredGlobalModuleId 开关），`SevEngineWorld.cs:235-237`。多数 Global 件 `isVisible=false / displayType=NONE`，是服务端内建单例而非用户工具，本仓按"框架/托管类承载同一模块身份"口径对照。

| # | 原厂目录 / ToolItemInfo `<name>` | 工具卡（title / badge） | 本仓对应（工程 + file:line） | 状态 | 改名/备注 |
|---|---|---|---|---|---|
| 1 | CommDeviceModule / 同名（pri=2） | CommDeviceModule / 仅有清单 | **无独立模块工程**；仅脚本 API 触及：`framework/SunEyeVision.GlobalScript/Methods/UserGlobalMethods.cs:283`（SendCommDeviceData） | 黄 | 原厂有本仓无独立模块；通信外设设置能力仅脚本 API 侧可见 |
| 2 | CommManagerModule / **GlobalCommunication**（isVisible=false, NONE, pri=0） | CommManagerModule / 仅有清单 | `framework/SunEyeVision.XmlParser/Apps.XmlParser.GlobalModules/SevCommManagerModule.cs:15`（原厂 CommManagerModuleCs.dll 逐语句迁移）；`SevModuleSet.cs:872`；`modules/Global/CommManagerModule` | 绿* | 改名 GlobalCommunication；ID 11000 |
| 3 | DataQueueModule / 同名（pri=2） | DataQueueModule / 仅有清单 | **无独立模块工程**；UI `controls/SunEyeVision.XmlUi/ModuleControls/DataQueueModuleControl/DataQueueDataGrid.xaml:2`；回调 `framework/SunEyeVision.Core/Sev.Core/SevSolution.cs:4523`（DataQueueReportData） | 黄 | 原厂有本仓无独立模块；UI/数据队列回调内聚于框架 |
| 4 | DynamicParamCameraModule / 同名（pri=100） | DynamicParamCameraModule / 仅有清单 | **无独立模块工程**；并入全局相机：`controls/SunEyeVision.XmlUi/ModuleControls/GlobalCameraModuleControl/DynamicCameraConfigWindow.xaml:12` | 黄 | 原厂有本仓无独立模块；能力折叠入 GlobalCameraModule 面板 |
| 5 | GlobalCameraModule / 同名（pri=2） | GlobalCameraModule / 仅有清单 | `framework/SunEyeVision.XmlParser/Apps.XmlParser.GlobalModules/SevGlobalCameraModule.cs:16`（原厂 DLL sha256 ac55d46c… 逐语句迁移）；`SevModuleSet.cs:865`；`modules/Global/GlobalCameraModule` | 绿* | ID 12000 |
| 6 | GlobalTriggerModule / 同名（isVisible=false, NONE, pri=0） | GlobalTriggerModule / 仅有清单 | **无独立模块工程**；UI 对话框 `host/SunEyeVision/AppMainWindow/TitleMenueItemData.cs:124`（GloablTriggleConfigUI） | 黄 | 原厂有本仓无独立模块；仅配置对话框层可见 |
| 7 | GlobalVariableModule / 同名（isVisible=false, NONE, pri=0） | GlobalVariableModule / 源码部分恢复 | `SunEyeVision.Tool.GlobalVariableModule` → `GlobalVarInfo.cs:3`；`modules/Global/GlobalVariableModule`；`SevSolution.cs:1624`(ID 13000)；`SevModuleSet.cs:859` | 绿* | 同名；局部变量目录复用本工程（见 #13） |
| 8 | ImageCollectDalsaModu / 同名（pri=100） | ImageCollectDalsaModu / 仅有清单 | **无独立模块工程**；本地化 `host/SunEyeVision/Lang/en-us.xaml:3900` | 黄 | 原厂有本仓无独立模块；采集主路径由全局相机/ImageSource 承载 |
| 9 | ImageCollectHikModu / 同名（pri=2） | ImageCollectHikModu / 仅有清单 | **无独立模块工程**；本地化 `host/SunEyeVision/Lang/en-us.xaml:10901`（HKR Frame Grabber） | 黄 | 原厂有本仓无独立模块；海康采集卡适配未见本仓实现 |
| 10 | ImageCollectIKModu / **ImageCollectDalsaModu**（pri=100） | ImageCollectIKModu / 仅有清单 | **无独立模块工程**；本地化 `host/SunEyeVision/Lang/zh-cn.xaml:9821`（IK图像采集） | 黄 | 原厂 `<name>` 误写为 Dalsa（与 #8 同名） |
| 11 | ImageCollectModu / 同名（pri=8） | ImageCollectModu / 仅有清单 | **无独立模块工程**；本地化 `host/SunEyeVision/Lang/en-us.xaml:3907`；采集路径 `framework/SunEyeVision.XmlParser/Apps.XmlParser.GlobalModules/SevGlobalCameraModule.cs:150`（ImageAcquisitionModule） | 黄 | 原厂有本仓无独立模块；通用采集由全局相机承载 |
| 12 | LightControl / **Lang_ControllerSet**（isVisible=false, NONE, pri=0） | LightControl / 仅有清单 | 框架光源控制器：`framework/SunEyeVision.Core/Sev.Core/SevSolution.cs:1635`(ID 14000)、`SevCorePlatformBackend.cs:837`、`controls/SunEyeVision.Controls.Wpf/SevControls.WPF.GlobalUI/LightSourceManager.cs:69`；光源模块本体 `SunEyeVision.Tool.LightModule/LightModuleAlgorithm.cs:23` | 绿* | 改名 Lang_ControllerSet；14000 控制器设置由框架承接 |
| 13 | LocalVariableModule / **GlobalVariableModule**（isVisible=false, NONE, pri=0） | LocalVariableModule / 仅有清单 | **与 #7 同一 ToolItemInfo `<name>`**；`framework/SunEyeVision.Core/Sev.Core/SevModuleSet.cs:855-859`（LocalVariableModule→SevGlobalVariableModule，含 Process/GroupLocalVariableModule 改名分支） | 绿* | 原厂两目录共用注册名；本仓同一实现，非缺口 |
| 14 | ProcedureModule / **Lang_Process**（disp=PROCESS, pri=0） | ProcedureModule / 仅有清单 | `framework/SunEyeVision.Core/Sev.Core/SevModuleSet.cs:842-845`（ProcedureModule→SevProcedure）；`modules/Global/ProcedureModule` | 绿* | 改名 Lang_Process；流程容器由 Core 承接 |
| 15 | SCGlobalCameraModule / 同名（pri=2） | SCGlobalCameraModule / 仅有清单 | **无独立模块工程**；本地化 `host/SunEyeVision/Lang/en-us.xaml:11538`（GlobalEdgeSCModule） | 黄 | 原厂有本仓无独立模块；边缘 SC 相机管理 |
| 16 | SolutionModule / **Lang_ComprehensiveConfig** | SolutionModule / 仅有清单 | **无独立模块工程**；`framework/SunEyeVision.Core/Sev.Core/SevSolution.cs:714`（_StrModuleName="SolutionModule"）、`:4076`（ComprehensiveConfigManager） | 黄 | 改名 Lang_ComprehensiveConfig；方案级配置由 SevSolution 承载 |

> 附注（非本 41，但与 Global 内建件同批）：`ProcedureComm`（`Global/ProcedureComm/` 有参数 XML、**无 ToolItemInfo.xml**，卡 inventory-only）本仓有 `framework/SunEyeVision.Core/Sev.Core/SevProcedureCommModule.cs:30` 托管承载，`SevModuleSet.cs:877-881` 命中，非缺口。

## 四、改名映射汇总（9 项 ToolItemInfo `<name>`≠目录名 + 工程别名）
| 原厂目录 | xml `<name>` | 本仓工程/类 |
|---|---|---|
| BranchStringCpmL | BranchStringCpm | Tool.BranchStringCpmL |
| IMVSGroup | %Group% | Core.IMVSGroup（框架） |
| CameraIOModule | CameraIOOutput | Tool.CameraIO |
| CommManagerModule | GlobalCommunication | XmlParser.GlobalModules.SevCommManagerModule |
| ImageCollectIKModu | ImageCollectDalsaModu | 无（与 Dalsa 同名） |
| LightControl | Lang_ControllerSet | Tool.LightModule / LightSourceManager（14000） |
| LocalVariableModule | GlobalVariableModule | Tool.GlobalVariableModule |
| ProcedureModule | Lang_Process | Core.SevProcedure |
| SolutionModule | Lang_ComprehensiveConfig | Core.SevSolution |

## 五、统计
| 族 | 模块数 | 绿 | 绿* | 黄 | 红 | 原厂有本仓无（独立实现） |
|---|---|---|---|---|---|---|
| Logic | 20 | 0 | 18 | 2（PyShellModule / ShellModule 脚本宿主） | 0 | 0 |
| Communication | 5 | 0 | 5 | 0 | 0 | 0 |
| Global | 16 | 0 | 6 | 10 | 0 | 10（见下） |
| **合计** | **41** | **0** | **29** | **12** | **0** | **10** |

- 绿* 豁免应用：29 项全部落在四类豁免内（C++→C# / .NET 跨代 / Halcon 后端参数 / 改名），不计差异；Global 的 CommManager/GlobalCamera 有"逐语句迁移"原厂 DLL sha256 铁证。
- 黄 12 项 = 脚本宿主等价 2 + Global 内建件证据不足 10；均非语义错误，为证据面/独立实现缺失。
- 红 0：本轮 41 模块未发现"原厂有、本仓能力完全缺失"的确证项。

## 六、"原厂有本仓无（独立模块实现）"清单 — 10 项（Global 内建件，交主对话裁决）
1. CommDeviceModule — 仅脚本 API SendCommDeviceData，无模块本体
2. DataQueueModule — 仅 UI 控件 + DataQueueReportData 回调
3. DynamicParamCameraModule — 折叠入 GlobalCameraModule 动态相机参数面板
4. GlobalTriggerModule — 仅 GloablTriggleConfigUI 对话框
5. ImageCollectDalsaModu — 仅本地化，通用采集由全局相机承载
6. ImageCollectHikModu — 仅本地化，海康采集卡适配未见
7. ImageCollectIKModu — 仅本地化（原厂 xml 名误写 Dalsa）
8. ImageCollectModu — 仅本地化，采集主路径由 ImageAcquisitionModule 承载
9. SCGlobalCameraModule — 仅本地化（GlobalEdgeSCModule）
10. SolutionModule — 方案配置由 SevSolution/ComprehensiveConfigManager 承载，无独立模块

> 定性：10 项均为原厂 Global 族 `isVisible=false`/内建面板类单例（多数卡 badge=仅有清单、evidenceState=unknown），非独立算法工具；本仓由框架/全局相机/光源控制器等承载主要能力。是否需补建独立模块工程，取决产品形态口径，建议主对话结合"黄"级逐项裁决，不宜直接判红。
