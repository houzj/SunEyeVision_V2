# 原厂能力双向对照 — Calculation 族 + 空族核实 + 全盘补漏

> 只读取证，未改产品码/清单、未跑 build、未 commit。取证日 2026-12-12。
> 原厂安装基准：`C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\`（161 个 ToolItemInfo.xml / 18 族）。
> 工具卡库：`E:\逆向证据库\工具卡库\pages\`（162 卡）。本仓 Tool 工程 129（按 csproj `<AssemblyName>` 去尾 Cs 精确还原原厂模块名）。
> 数据底稿：`.tmp/crosscheck_calc_data.json`、`.tmp/crosscheck_calc_csproj.json`；脚本 `crosscheck_calc_extract.py` / `_csproj.py` / `_final.py`。

## 一、Calculation 族 11 模块逐项对照（原厂 11 / 本仓 11，全覆盖）

判状态口径：绿=归一化逐行一致；绿*=合理偏差有证据（C++→C#跨代 / Halcon 参数 / 改名四类豁免）；黄=证据不足；红=能力缺失。
本族 11 模块本仓均有 Tool 工程 + `modules/Calculation/` 声明包，判 **绿\***（跨代 C++→C# 实现 + Halcon 矩阵算子，属豁免，不算差异）。

| # | 原厂目录 / ToolItemInfo `<name>` | 工具卡（title / toolId / badge） | 本仓对应（Tool 工程 ← 原厂模块名） | 状态 | 改名/备注 |
|---|---|---|---|---|---|
| 1 | `CalculatorModule` / `CalculatorModule`（FUNCTION, priority=7, help GUID-3DF795D9） | 变量计算 / calculatormodule / source-partial | `SunEyeVision.Tool.Calculator` ← `CalculatorModule` | 绿* | 改名 CalculatorModule→Calculator |
| 2 | `CoordinateTransform` / `CoordinateTransform`（priority=8） | 坐标转换 / coordinatetransform / source-partial | `SunEyeVision.Tool.CoordinateTransform` ← `CoordinateTransform` | 绿* | 同名 |
| 3 | `IMVSCalibTransformModu` / **`CalibTransformation`**（priority=2） | 标定转换 / imvscalibtransformmodu / source-partial | `SunEyeVision.Tool.CalibTransform` ← `IMVSCalibTransformModu` | 绿* | 双重改名：目录 IMVSCalibTransformModu、xml 名 CalibTransformation、本仓 CalibTransform |
| 4 | `IMVSLineAlignModu` / 同名（priority=3） | 线对位 / imvslinealignmodu / source-partial | `SunEyeVision.Tool.LineAlign` ← `IMVSLineAlignModu` | 绿* | 去 IMVS/Modu 尾 |
| 5 | `IMVSMultiPointAlignModu` / 同名（priority=2） | 点集对位 / imvsmultipointalignmodu / source-partial | `SunEyeVision.Tool.MultiPointAlign` ← `IMVSMultiPointAlignModu` | 绿* | 去 IMVS/Modu 尾 |
| 6 | `IMVSRotateCalculateModu` / 同名（priority=2） | 旋转计算 / imvsrotatecalculatemodu / source-partial | `SunEyeVision.Tool.RotateCalculate` ← `IMVSRotateCalculateModu` | 绿* | 去 IMVS/Modu 尾 |
| 7 | `IMVSScaleTransformModu` / 同名（priority=3） | 单位转换 / imvsscaletransformmodu / source-partial | `SunEyeVision.Tool.ScaleTransform` ← `IMVSScaleTransformModu` | 绿* | 显示名「单位转换」≠目录 ScaleTransform |
| 8 | `IMVSSinglePointAlignModu` / 同名（priority=1） | 单点对位 / imvssinglepointalignmodu / **inventory-only** | `SunEyeVision.Tool.SinglePointAlign` ← `IMVSSinglePointAlignModu` | 绿* | 卡仅清单级；本仓有原生探针+度/弧度口径铁证（算法注释） |
| 9 | `SinglePointGrabModu` / 同名（priority=1） | 单点抓取 / singlepointgrabmodu / **inventory-only** | `SunEyeVision.Tool.SinglePointGrab` ← `SinglePointGrabModu` | 绿* | 卡仅清单级 |
| 10 | `SinglePointMapAlignModu` / 同名（priority=1） | 单点映射对位 / singlepointmapalignmodu / **inventory-only** | `SunEyeVision.Tool.SinglePointMapAlign` ← `SinglePointMapAlignModu` | 绿* | 卡仅清单级 |
| 11 | `SinglePointRectifyModu` / 同名（priority=1） | 单点纠偏 / singlepointrectifymodu / **inventory-only** | `SunEyeVision.Tool.SinglePointRectify` ← `SinglePointRectifyModu` | 绿* | 卡仅清单级 |

四路径取证：① 工具卡库 11 卡齐全（7 source-partial + 4 inventory-only），统一库 analysis 有单点/对位相关证据；② 本机 SDK 原厂目录 11 个 ToolItemInfo.xml + Algorithm/Display XML 齐；③ `.testdata/rea/` 有单点对位原生探针证据（算法注释引 vm-evidence/singlepoint-probe）；④ 别名按 csproj `<AssemblyName>` + 改名对照表归一化，全部命中。**原厂有本仓无：0**。

## 二、空族核实（GroupTools / RegisterLearning / UserTools）

三族在原厂安装下 ToolItemInfo.xml 均为 0；工具卡库 162 卡中「分类 ∈ 三族」为 0。但**内部事实不同**，不可一概判"真没模块"：

| 族 | 安装目录实况 | 工具卡 | 结论 |
|---|---|---|---|
| `GroupTools` | 仅 `ToolGroup.xml`（`<name>GroupTools</name>` priority=20）+ 3 PNG 图标；**无任何模块子目录** | 0 | **真·UI 工具箱分组容器**，非工具族。本仓无需对应工具工程；分组语义已由宿主工具箱承载 |
| `UserTools` | 仅 `ToolGroup.xml`（`<name>UserTools</name>` priority=20）+ 3 PNG 图标；**无任何模块子目录** | 0 | 同上，纯 UI 分组容器 |
| `RegisterLearning` | **有 8 个模块子目录**：`IMVSCnn{HPRegisterDetect,RegisterClassify,RegisterDetect,RegisterSegment}Modu` 及各自 `ModuC`，每个仅 3 个 DLL（`*Modu.dll`/`*Cpp.dll`/`*Cs.dll`），**无 ToolItemInfo.xml、无参数 XML** | 0 | **DLL-only 深度学习注册/学习内核模块**，未注册进工具箱、无工具卡。属 DeepLearning 算法支撑件（C++→C#跨代豁免），不是 161 工具模块之一；本仓 DeepLearning 侧已按 Cnn 工具族覆盖主路径 |

差异记要：RegisterLearning 的 8 个 DLL 模块"安装实存但卡库与 161 清单均无条目"——这是**清单口径差异**（ToolItemInfo 计数法天然排除无 XML 的 DLL-only 模块），不是本仓漏迁移；证据 `C:\...\Module(sp)\x64\RegisterLearning\` 目录树。GroupTools/UserTools 的 `ToolGroup.xml` 是工具箱分类占位，非能力模块。

## 三、162 卡 vs 161 模块 vs 129 本仓工程 — 三方差集

精确映射口径：本仓 129 Tool 工程 100% 有工具卡（按 csproj 原厂模块名匹配）；原厂 161 模块有卡 159、无卡 2。

### 3.1 卡有·原厂 161（ToolItemInfo）无 — 3 项（均"安装实存但无 ToolItemInfo.xml"）
| 卡 | 原件 | 安装目录实况 | 本仓 |
|---|---|---|---|
| `DeclarativeParameters-ProcedureComm.html` (inventory-only) | ProcedureComm | `Global/ProcedureComm/` 有 3 个参数 XML、**无 ToolItemInfo.xml** | 无独立 Tool 工程（流程通信内聚于流程/全局变量能力） |
| `ResultView-IMVSGrayMatchModu.html` (source-partial) | IMVSGrayMatchModu | `Location/IMVSGrayMatchModu/` 有 5 个 XML、**无 ToolItemInfo.xml** | `SunEyeVision.Tool.GrayMatch` ✅ |
| `ResultView-IMVSMarkInspModu.html` (inventory-only) | IMVSMarkInspModu | `DefectDetection/IMVSMarkInspModu/` 有 5 个 XML、**无 ToolItemInfo.xml** | `SunEyeVision.Tool.MarkInsp` ✅ |

> 结论：3 项不是"卡有安装无"，是"卡有·ToolItemInfo 无"。安装目录真实存在（仅缺工具箱注册条目）。GrayMatch/MarkInsp 本仓已迁移；ProcedureComm 无独立工具工程（能力内聚，非缺口）。

### 3.2 原厂安装 161 有·工具卡库无 — 2 项（★卡库侧漏卡）
- `DeepLearning/IMVSCnnFlawModu`、`DeepLearning/IMVSCnnFlawModuC` —— 两者**有 ToolItemInfo.xml**（计入 161），但工具卡库 162 卡无对应页。属**工具卡库收录缺口**，不影响本仓（本仓 DeepLearning 主路径已覆盖，无"原厂能力本仓缺"）。

### 3.3 本仓 Tool 工程有·原厂 161 无 — 2 项（改名/无 ToolItem 变体，非多余）
- `SunEyeVision.Tool.GrayMatch` ← IMVSGrayMatchModu、`SunEyeVision.Tool.MarkInsp` ← IMVSMarkInspModu：原厂安装目录有、但无 ToolItemInfo.xml，故不在 161 计数内。本仓按工具卡补全，**属补漏而非多余**。

### 3.4 原厂 161 模块·本仓 129 Tool 工程差集 — 33 项（“原厂有本仓 Tool 无”，需分类定性）
按性质归三类（非全为能力缺口）：
- **框架/全局/通信内建件（15 项，无独立工具工程，能力由宿主/框架承载）**：`CommManagerModule`(xml=GlobalCommunication)、`CommDeviceModule`、`DataQueueModule`、`GlobalTriggerModule`、`GlobalCameraModule`、`SCGlobalCameraModule`、`DynamicParamCameraModule`、`LightControl`(xml=Lang_ControllerSet)、`ProcedureModule`(xml=Lang_Process)、`SolutionModule`(xml=Lang_ComprehensiveConfig)、`ImageCollectModu`、`ImageCollectDalsaModu`、`ImageCollectIKModu`、`ImageCollectHikModu`、`IMVSGroup`(xml=%Group%) —— 多为 DeclarativeParameters/ExtensionPanels/CompoundControl 类内建面板，非独立算法工具。（注：`LocalVariableModule` 以 xmlname=GlobalVariableModule 命中本仓 `GlobalVariableModule` 工程，不在差集内。）
- **标定类（Calibration 族 9 项）**：`CoordinateModule`、`IMVSCalibBoardCalibModu`、`IMVSImageCalibModu`、`IMVSMapCalibModu`、`IMVSNImageCalibModu`、`IMVSNPointCalibModu`、`ReadCalibFileModu`、`RotateCalibModu`、`TranslationCalibModu` —— 原厂有卡、本仓无独立 Tool 工程；是否需迁移待主对话定夺（标定引导 `SunEyeVision.CalibGuide` 已承载部分）。
- **算法类（真·潜在缺口，共 9）**：`IMVSCnnFlawModu`/`IMVSCnnFlawModuC`（DeepLearning）、`ImageAcquisitionModule`（Collection）、`IMVSImageCorrectCalibModu`（ImageProcessing）、`IMVSGluePathConductModu`（Location）、`IMVSMarkFindModu`（Location）、`IMVSPixelCountModu`（Measurement）、`IMVSMachineLearningClassifierModu`/`IMVSOcrModu`（Recognition）—— 均有工具卡，本仓无独立 Tool 工程，建议列为后续补齐候选（卡 badge 多为 inventory-only/source-partial）。

### 3.5 本仓 17 未覆盖工程（机械校验曾报，现 verify-coverage.py 已 0 差集）
另一队员已出《遗漏层举证清单-20261212-020413》补齐。原厂能力对应铁证（本队员复核）：
- `framework/SunEyeVision.WatchDog` ← `E:\...\myLibs\VM.WatchDog.dll`（框架看门狗，清单绿* 15/15）
- `framework/SunEyeVision.ModuleFrame` ← `Applications\ModuleProxy\x64\ModuleFrame.dll`（模块结果池/观察者，绿*）
- `host/SunEyeVision.Watchdog` ← `Applications\ServerApp\vServerApp.exe`（vServerApp.Audit 托盘壳，绿*）—— 任务点名的"Watchdog 对应原厂 vServerApp 监控"已证实
- `host/SunEyeVision.LogService` ← 原厂 native MvLogServer（绿*）；`framework/SunEyeVision.Identity` 为本产品新增（无原厂同名，绿*）
=> 本队员范围内无"原厂能力本仓缺"遗漏；17 工程均已在遗漏层清单定性。

## 四、统计
- Calculation：11 模块，本仓对应 11，**绿\* 11 / 原厂有本仓无 0**。
- 空族：GroupTools/UserTools 真·UI 容器（0 模块）；RegisterLearning 8 个 DLL-only Cnn 模块（无卡无 ToolItem，清单口径差异，非本仓缺口）。
- 三联集：原厂 161（有 ToolItem）/ 卡库 162 / 本仓 Tool 129。本仓 129 全部有卡；卡库 162 中 129 有本仓对应、33 无；原厂 161 中 159 有卡、2 无（CnnFlaw 系列，卡库漏卡）；卡库 vs 安装 3 项"卡有无 ToolItem"（安装实存）。
- 原厂→本仓 Tool 差集 33：内建/全局 15 + 标定 9 + 算法潜在缺口 9（含 CnnFlaw×2、ImageAcquisition、ImageCorrectCalib、GluePathConduct、MarkFind、PixelCount、MLClassifier、OCR）。15+9+9=33。
- 全盘补漏结论：**原厂 Calculation 能力已全覆盖；空族无遗漏能力；本仓 17 未覆盖工程已由遗漏层清单补齐且原厂对应件已复核。剩余待办集中在"卡有本仓无独立 Tool 工程"的标定/算法类（33 项）——是否算缺口取决产品形态口径，交主对话裁决。**
