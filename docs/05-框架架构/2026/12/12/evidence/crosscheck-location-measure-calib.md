# 原厂能力双向对照子矩阵 — 定位 / 测量 / 标定族

> 队员：general-purpose-2　生成时间：2026-12-12　只取证，未改任何产品码。
> 原厂口径：`C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\{Location,Measurement,Calibration}\` 下**每个含 `ToolItemInfo.xml` 的子目录**一项，共 48 项（Location 27 / Measurement 11 / Calibration 10）。
> 本仓口径：当前交付态 `tools/SunEyeVision.Tool.*` 共 129 个 Runtime 工具工程（`SunEyeVision.slnx` 登记为准）；`legacy/` 旧工程、纯 UI 控件声明、语言资源、SDK 常量枚举**不计为 Runtime 实现**。

## 0. 判定口径与复用原则

- `绿`=能力逐项一致；`绿*`=四类豁免（C++→C#/.NET4.6.1→10/HALCON后端参数/Vm·Hik→Sev 改名）有证据，不算差异；`黄`=证据不足；`红`=能照抄却换实现或能力缺失。豁免只覆盖语言/运行时/后端/改名，不覆盖能力缺失。
- 已在消费层 129 工具清单逐项举证者，直接复用其状态与证据（依据 `.tmp/already-evidenced-baseline.md` 与 `docs/05-框架架构/2026/12/12/消费层举证清单-20261212-013726.md`），不重新取证；只对"原厂有、该清单无"的新增项做四路径新增举证。
- 取证四路径均查全：① `E:\逆向证据库\analysis\` + 工具卡库 `pages\`；② 本机 SDK `C:\Program Files\VisionMaster4.4.0\`（含 `Development\V4.x\Includes\IVm*.h`）；③ `.testdata\rea\` + `docs/07-工具逆向/decompiled`；④ `Hik*/Vm*/VM*/IMVS*` ↔ `Sev*/SunEyeVision*` 别名全组合。

## 1. 子矩阵（48 项逐行）

证据列中 `清单:Lxx` 指消费层举证清单 md 行号（该行含完整工程目录与关键 file:line）；`卡:xxx.html` 指 `E:\逆向证据库\工具卡库\pages\`。

### 1.1 Location 族（27 项：绿 0 / 绿* 13 / 黄 11 / 红 3）

| 原厂模块名 | 族 | 能力摘要（工具卡标题） | 本仓对应实现 | 状态 | 证据 | 备注 |
|---|---|---|---|---|---|---|
| IMVSAngleBisectorFindModu | Location | 角平分线查找 | `tools/SunEyeVision.Tool.AngleBisectorFind/` | 黄 | 卡:ResultView-IMVSAngleBisectorFindModu.html；清单:L33 | 自研库按语义重建 |
| IMVSBlobFindLabelsModu | Location | Blob标签分析 | `tools/SunEyeVision.Tool.BlobFindLabels/` | 黄 | 卡:ResultView-IMVSBlobFindLabelsModu.html；清单:L35 | 自研库不可反编译 |
| IMVSBlobFindModu | Location | Blob分析 | `tools/SunEyeVision.Tool.BlobFind/` | 黄 | 卡:ResultView-IMVSBlobFindModu.html；清单:L34 | 自研库按语义重建 |
| IMVSCaliperCornerModu | Location | 边缘交点 | `tools/SunEyeVision.Tool.CaliperCorner/` | 绿* | 卡:ResultView-IMVSCaliperCornerModu.html；清单:L37 | HALCON 后端参数偏差，豁免 |
| IMVSCaliperEdgeModu | Location | 边缘查找 | `tools/SunEyeVision.Tool.CaliperEdge/` | 黄 | 卡:ResultView-IMVSCaliperEdgeModu.html；清单:L38 | 关键公式未取证 |
| IMVSCaliperModu | Location | 卡尺工具 | `tools/SunEyeVision.Tool.Caliper/` | 绿* | 卡:ResultView-IMVSCaliperModu.html；清单:L36 | HALCON 后端偏差，豁免 |
| IMVSCircleFindModu | Location | 圆查找 | `tools/SunEyeVision.Tool.CircleFind/` | 黄 | 卡:ResultView-IMVSCircleFindModu.html；清单:L39 | 自研库按语义重建 |
| IMVSContourMatchModu | Location | 轮廓匹配 | `tools/SunEyeVision.Tool.ContourMatch/` | 黄 | 卡:ResultView-IMVSContourMatchModu.html；清单:L40 | 模型格式/训练窗 D 区阻塞 |
| IMVSEllipseFindModu | Location | 椭圆查找 | `tools/SunEyeVision.Tool.EllipseFind/` | 绿* | 卡:ResultView-IMVSEllipseFindModu.html；清单:L41 | HALCON 后端偏差，豁免 |
| IMVSFastFeatureMatchModu | Location | 快速匹配 | `tools/SunEyeVision.Tool.FastFeatureMatch/` | 绿* | 卡:ResultView-IMVSFastFeatureMatchModu.html；清单:L42 | 建模参数语义差异，豁免 |
| IMVSFixtureModu | Location | 位置修正 | `tools/SunEyeVision.Tool.Fixture/` | 绿* | 卡:ResultView-IMVSFixtureModu.html；清单:L43 | C# 等价实现，豁免 |
| **IMVSGluePathConductModu** | Location | 路径提取（胶路导通） | **无 Runtime 工具**（仅 UI 控件/语言资源/SDK 常量） | **红** | 原厂:`...\Location\IMVSGluePathConductModu\ToolItemInfo.xml`；卡:ResultView-IMVSGluePathConductModu.html；SDK:`IVmGluePathConduct.h`；四路径查无见 §2 | **原厂有本仓无**：SDK 头可照抄，当前 129 无对应 |
| IMVSGrayMatchModuVA | Location | 灰度匹配（VA） | `tools/SunEyeVision.Tool.GrayMatchVA/` | 绿* | 卡:ResultView-IMVSGrayMatchModuVA.html；清单:L45 | 非VA 版本仓另有 `GrayMatch/`(清单:L44，绿*)；原厂非VA目录无 ToolItemInfo，不在本次 27 项内 |
| IMVSHPFeatureMatchModu | Location | 高精度匹配 | `tools/SunEyeVision.Tool.HPFeatureMatch/` | 绿* | 卡:ResultView-IMVSHPFeatureMatchModu.html；清单:L46 | FeatureMatch 引擎绑定，豁免 |
| IMVSLineFindGroupModu | Location | 直线查找组合 | `tools/SunEyeVision.Tool.LineFindGroup/` | 黄 | 卡:CompoundControl-IMVSLineFindGroupModu.html；清单:L48 | 自研库不可反编译 |
| IMVSLineFindModu | Location | 直线查找 | `tools/SunEyeVision.Tool.LineFind/` | 黄 | 卡:ResultView-IMVSLineFindModu.html；清单:L47 | 自研库按语义重建 |
| **IMVSMarkFindModu** | Location | 图形定位 | **无 Runtime 工具**（legacy 有旧工程，未纳入 129） | **红** | 原厂:`...\Location\IMVSMarkFindModu\ToolItemInfo.xml`；卡:ResultView-IMVSMarkFindModu.html；SDK:`IVmMarkFind.h`；四路径查无见 §2 | **原厂有本仓无**；≠`MarkInsp`(对应原厂 `IMVSMarkInspModu`/缺陷检测族)；legacy/tools/SunEyeVision.MarkFind 旧工程未进交付 |
| IMVSMatrixCircleFindModu | Location | 阵列圆查找 | `tools/SunEyeVision.Tool.MatrixCircleFind/` | 黄 | 卡:ResultView-IMVSMatrixCircleFindModu.html；清单:L49 | 关键公式未取证 |
| IMVSMedianLineFindModu | Location | 中线查找 | `tools/SunEyeVision.Tool.MedianLineFind/` | 黄 | 卡:ResultView-IMVSMedianLineFindModu.html；清单:L50 | C# 等价，关键口径未对齐 |
| IMVSMultiLineFindModu | Location | 多直线查找 | `tools/SunEyeVision.Tool.MultiLineFind/` | 绿* | 卡:ResultView-IMVSMultiLineFindModu.html；清单:L51 | HALCON 后端偏差，豁免 |
| IMVSPairLineModu | Location | 平行线查找 | `tools/SunEyeVision.Tool.PairLine/` | 绿* | 卡:ResultView-IMVSPairLineModu.html；清单:L52 | HALCON 后端偏差，豁免 |
| IMVSParallelCalculateModu | Location | 平行线计算 | `tools/SunEyeVision.Tool.ParallelCalculate/` | 绿* | 卡:ResultView-IMVSParallelCalculateModu.html；清单:L53 | C# 等价实现，豁免 |
| IMVSPeakFindModu | Location | 顶点检测 | `tools/SunEyeVision.Tool.PeakFind/` | 绿* | 卡:ResultView-IMVSPeakFindModu.html；清单:L54 | HALCON 后端偏差，豁免 |
| IMVSQuadrangleFindModu | Location | 四边形查找 | `tools/SunEyeVision.Tool.QuadrangleFind/` | 黄 | 卡:ResultView-IMVSQuadrangleFindModu.html；清单:L55 | 关键公式未取证 |
| IMVSRectFindModu | Location | 矩形检测 | `tools/SunEyeVision.Tool.RectFind/` | 绿* | 卡:ResultView-IMVSRectFindModu.html；清单:L56 | HALCON 后端偏差，豁免 |
| IMVSTargetTrackModu | Location | 目标跟踪 | `tools/SunEyeVision.Tool.TargetTrack/` | 红 | 卡:ResultView-IMVSTargetTrackModu.html；清单:L57 | 已有实现但卡尔曼换常速外推，行为语义变更 |
| IMVSVerticalLineFindModu | Location | 垂线查找 | `tools/SunEyeVision.Tool.VerticalLineFind/` | 绿* | 卡:ResultView-IMVSVerticalLineFindModu.html；清单:L58 | C# 等价实现，豁免 |

### 1.2 Measurement 族（11 项：绿 0 / 绿* 3 / 黄 7 / 红 1）

| 原厂模块名 | 族 | 能力摘要（工具卡标题） | 本仓对应实现 | 状态 | 证据 | 备注 |
|---|---|---|---|---|---|---|
| IMVSC2CMeasureModu | Measurement | 圆圆测量 | `tools/SunEyeVision.Tool.C2CMeasure/` | 黄 | 卡:ResultView-IMVSC2CMeasureModu.html；清单:L108 | 内核未反编译，公式未取证 |
| IMVSEdgeWidthFindModu | Measurement | 间距检测 | `tools/SunEyeVision.Tool.EdgeWidthFind/` | 黄 | 卡:ResultView-IMVSEdgeWidthFindModu.html；清单:L109 | 关键公式未取证 |
| IMVSHistToolModu | Measurement | 直方图工具 | `tools/SunEyeVision.Tool.HistTool/` | 黄 | 卡:ResultView-IMVSHistToolModu.html；清单:L110 | 关键口径未取证 |
| IMVSIntensityMeasureModu | Measurement | 亮度测量 | `tools/SunEyeVision.Tool.IntensityMeasure/` | 黄 | 卡:ResultView-IMVSIntensityMeasureModu.html；清单:L111 | 关键公式未取证 |
| IMVSL2CMeasureModu | Measurement | 线圆测量 | `tools/SunEyeVision.Tool.L2CMeasure/` | 黄 | 卡:ResultView-IMVSL2CMeasureModu.html；清单:L112 | 内核未反编译 |
| IMVSL2LMeasureModu | Measurement | 线线测量 | `tools/SunEyeVision.Tool.L2LMeasure/` | 黄 | 卡:ResultView-IMVSL2LMeasureModu.html；清单:L113 | 内核未反编译 |
| IMVSP2CMeasureModu | Measurement | 点圆测量 | `tools/SunEyeVision.Tool.P2CMeasure/` | 绿* | 卡:ResultView-IMVSP2CMeasureModu.html；清单:L114 | C# 等价实现，豁免 |
| IMVSP2LMeasureModu | Measurement | 点线测量 | `tools/SunEyeVision.Tool.P2LMeasure/` | 绿* | 卡:ResultView-IMVSP2LMeasureModu.html；清单:L115 | C# 等价实现，豁免 |
| IMVSP2PMeasureModu | Measurement | 点点测量 | `tools/SunEyeVision.Tool.P2PMeasure/` | 绿* | 卡:ResultView-IMVSP2PMeasureModu.html；清单:L116 | C# 等价实现，豁免 |
| **IMVSPixelCountModu** | Measurement | 像素统计（非VA） | **无 Runtime 工具**（legacy 有旧工程，未纳入 129） | **红** | 原厂:`...\Measurement\IMVSPixelCountModu\ToolItemInfo.xml`；卡:ResultView-IMVSPixelCountModu.html；SDK:`IVmPixelCount.h`；四路径查无见 §2 | **原厂有本仓无**：本仓仅 `PixelCountVA/`(清单:L117，对应 `IMVSPixelCountModuVA`)；VA/非VA 为两个独立原厂模块，非改名；legacy/tools/SunEyeVision.PixelCount 旧工程未进交付 |
| IMVSPixelCountModuVA | Measurement | 像素统计（VA） | `tools/SunEyeVision.Tool.PixelCountVA/` | 黄 | 卡:ResultView-IMVSPixelCountModuVA.html；清单:L117 | 自研库按语义重建 |

### 1.3 Calibration 族（10 项：绿 0 / 绿* 0 / 黄 1 / 红 9）

| 原厂模块名 | 族 | 能力摘要（工具卡标题） | 本仓对应实现 | 状态 | 证据 | 备注 |
|---|---|---|---|---|---|---|
| CoordinateModule | Calibration | 坐标系 | **无 Runtime 工具** | **红** | 原厂:`...\Calibration\CoordinateModule\ToolItemInfo.xml`；卡:ResultView-CoordinateModule.html；SDK:`IVmCoordinate.h`；四路径查无见 §2 | **原厂有本仓无**；≠`CoordinateTransform`(清单:L150，对应 `CoordinateTransformCs`/`IVmCoordinateTransform.h`)；SDK 两头并存，非改名 |
| IMVSCalibBoardCalibModu | Calibration | 标定板标定 | **无 Runtime 工具** | **红** | 原厂:`...\Calibration\IMVSCalibBoardCalibModu\ToolItemInfo.xml`；卡:ResultView-IMVSCalibBoardCalibModu.html；SDK:`IVmCalibBoardCalib.h`；四路径查无见 §2 | **原厂有本仓无**；仅 CalibGuide/`.prc` 模板引用其名；`.csproj:17-19` 注明算法属工具线范围、以 HALCON 对标，但 tools/ 无工程 |
| IMVSCameraMapModu | Calibration | 相机映射 | `tools/SunEyeVision.Tool.CameraMap/` | 黄 | 卡:ExtensionPanels-IMVSCameraMapModu.html；清单:L165 | Calibration 族唯一有本仓 Runtime 对应者；鲁棒迭代公式未取证 |
| IMVSImageCalibModu | Calibration | 畸变标定 | **无 Runtime 工具** | **红** | 原厂:`...\Calibration\IMVSImageCalibModu\ToolItemInfo.xml`；卡:ResultView-IMVSImageCalibModu.html；SDK:`IVmImageCalib.h`；四路径查无见 §2 | **原厂有本仓无**；≠`ImageCorrectManual`(清单:L69，对应 `IVmImageCorrectManual.h`)；SDK `IVmImageCalib.h`/`IVmImageCorrectCalib.h` 并存，非改名 |
| IMVSMapCalibModu | Calibration | 映射标定 | **无 Runtime 工具** | **红** | 原厂:`...\Calibration\IMVSMapCalibModu\ToolItemInfo.xml`；卡:ResultView-IMVSMapCalibModu.html；SDK:`IVmMapCalib.h`；四路径查无见 §2 | **原厂有本仓无**；仅 CalibGuide `reflect.prc`/UI 引用其名，无 tools/ 工程 |
| IMVSNImageCalibModu | Calibration | N图像标定 | **无 Runtime 工具** | **红** | 原厂:`...\Calibration\IMVSNImageCalibModu\ToolItemInfo.xml`；卡:ResultView-IMVSNImageCalibModu.html；SDK:`IVmNImageCalib.h`；四路径查无见 §2 | **原厂有本仓无**；仅 CalibGuide `dynamic.prc`/UI 引用其名，无 tools/ 工程 |
| IMVSNPointCalibModu | Calibration | N点标定 | **无 Runtime 工具** | **红** | 原厂:`...\Calibration\IMVSNPointCalibModu\ToolItemInfo.xml`；卡:ResultView-IMVSNPointCalibModu.html；SDK:`IVmNPointCalib.h`；四路径查无见 §2 | **原厂有本仓无**；≠`MultiPointAlign`/`SinglePointAlign`(清单:L153/L156，对应 `IVmMultiPointAlign.h`/`IVmSinglePointAlign.h`)，非改名 |
| ReadCalibFileModu | Calibration | 标定加载 | **无 Runtime 工具** | **红** | 原厂:`...\Calibration\ReadCalibFileModu\ToolItemInfo.xml`；卡:ResultView-ReadCalibFileModu.html；SDK:`IVmReadCalibFile.h`；四路径查无见 §2 | **原厂有本仓无**；仅语言资源 + `ParamTemplates.FullCoverage.xaml:321` 等 UI 声明，无 tools/ 工程 |
| RotateCalibModu | Calibration | 旋转标定 | **无 Runtime 工具** | **红** | 原厂:`...\Calibration\RotateCalibModu\ToolItemInfo.xml`；卡:ResultView-RotateCalibModu.html；SDK:`IVmRotateCalib.h`；四路径查无见 §2 | **原厂有本仓无**；≠`RotateCalculate`(清单:L154，对应 `IVmRotateCalculate.h`)，非改名 |
| TranslationCalibModu | Calibration | 平移旋转标定 | **无 Runtime 工具** | **红** | 原厂:`...\Calibration\TranslationCalibModu\ToolItemInfo.xml`；卡:ResultView-TranslationCalibModu.html；SDK:`IVmTranslationCalib.h`；四路径查无见 §2 | **原厂有本仓无**；仅语言资源 + `ParamTemplates.FullCoverage.xaml:613` UI 声明，无 tools/ 工程 |

## 2. "原厂有本仓无"新增举证（12 项，四路径查全）

对下列 12 个模块逐一查全四路径，结论一致：**本仓当前交付态无对应 Runtime 工具工程**（`tools/`、`modules/` 下无同名 IToolDefinition/DLL 实现；`SunEyeVision.slnx` 无对应 `.csproj`）。SDK 侧 12 个 `IVm*.h` 算法头均在，具备照抄条件，故判红而非黄。

| 模块 | ①统一库/工具卡 | ②本机SDK | ③testdata/decompiled | ④别名全组合（Sev/SunEyeVision） |
|---|---|---|---|---|
| IMVSGluePathConductModu | 卡:ResultView-IMVSGluePathConductModu.html（"源码仅有清单"） | `IVmGluePathConduct.h` 存在 | decompiled 无实现 | 命中仅 `controls/.../IMVSGluePathConductModuControl/`(UI)、`host/.../Lang/*.xaml`、`framework/.../ImvsSdkPFDefine.cs` |
| IMVSMarkFindModu | 卡:ResultView-IMVSMarkFindModu.html；analysis 有 `markfind-*` 证据 | `IVmMarkFind.h` 存在 | decompiled 无实现 | 命中仅 `controls/.../IMVSMarkFindModuControl/`(UI)、CalibGuide、`host Lang`、`ImvsSdkPFDefine.cs`；`legacy/tools/SunEyeVision.MarkFind/` 旧工程未纳入 129 |
| IMVSPixelCountModu(非VA) | 卡:ResultView-IMVSPixelCountModu.html | `IVmPixelCount.h` 存在（与 `IVmPixelCountVA.h` 并存） | decompiled 无实现 | 命中落在本仓 `PixelCountVA/`(VA版)、`host Lang`、`ImvsSdkPFDefine.cs`；`legacy/tools/SunEyeVision.PixelCount/` 旧工程未纳入 129 |
| CoordinateModule | 卡:ResultView-CoordinateModule.html | `IVmCoordinate.h` 存在（与 `IVmCoordinateTransform.h` 并存） | decompiled 无实现 | 仅 UI/SDK 常量命中，无 tools/ 工程 |
| IMVSCalibBoardCalibModu | 卡:ResultView-IMVSCalibBoardCalibModu.html；analysis 有 `calibration-board/` | `IVmCalibBoardCalib.h` 存在 | decompiled 无实现 | 仅 CalibGuide `static.prc`/Lang/SDK 常量命中，无 tools/ 工程 |
| IMVSImageCalibModu | 卡:ResultView-IMVSImageCalibModu.html；analysis 有 `distortion-calibration/` | `IVmImageCalib.h` 存在 | decompiled 无实现 | 仅 Lang/SDK 常量/UI 命中，无 tools/ 工程 |
| IMVSMapCalibModu | 卡:ResultView-IMVSMapCalibModu.html；analysis 有 `camera-mapping/` | `IVmMapCalib.h` 存在 | decompiled 无实现 | 仅 CalibGuide `reflect.prc`/UI/Lang 命中，无 tools/ 工程 |
| IMVSNImageCalibModu | 卡:ResultView-IMVSNImageCalibModu.html | `IVmNImageCalib.h` 存在 | decompiled 无实现 | 仅 CalibGuide `dynamic.prc`/UI/Lang 命中，无 tools/ 工程 |
| IMVSNPointCalibModu | 卡:ResultView-IMVSNPointCalibModu.html | `IVmNPointCalib.h` 存在 | decompiled 无实现 | 仅 CalibGuide/UI/Lang/SDK 常量命中，无 tools/ 工程 |
| ReadCalibFileModu | 卡:ResultView-ReadCalibFileModu.html | `IVmReadCalibFile.h` 存在 | decompiled 无实现 | 仅 `ParamTemplates.FullCoverage.xaml:321/R1Batch3.xaml:45` UI 声明 + Lang，无 tools/ 工程 |
| RotateCalibModu | 卡:ResultView-RotateCalibModu.html | `IVmRotateCalib.h` 存在 | decompiled 无实现 | 仅 Lang/`ModulePathGenerate.txt`，无 tools/ 工程 |
| TranslationCalibModu | 卡:ResultView-TranslationCalibModu.html | `IVmTranslationCalib.h` 存在 | decompiled 无实现 | 仅 `ParamTemplates.FullCoverage.xaml:613,624` UI 声明 + Lang，无 tools/ 工程 |

**关键反证**：`controls/SunEyeVision.CalibGuide/SunEyeVision.CalibGuide.csproj:13-19` 自述"本程序集只做向导编排……AssemblyRef 无任何 MVD 算法 SDK。标定算法在 Calibration 工具包（IMVSCalibBoardCalibModu / IMVSNImageCalibModu / IMVSMapCalibModu……）……按项目原则以 HALCON 对标实现，属工具线范围"——即本仓已明确认知这些模块属工具线，但 `tools/` 中并无相应 Runtime 工程，构成能力缺失而非合理改名/豁免。

## 3. 统计

| 状态 | 数量 | 说明 |
|---|---|---|
| 绿 | 0 | — |
| 绿* | 16 | Location 13 + Measurement 3；四类豁免 |
| 黄 | 19 | Location 11 + Measurement 7 + Calibration 1；证据不足/关键公式未取证 |
| 红 | 13 | Location 3 + Measurement 1 + Calibration 9 |
| **合计** | **48** | Location 27 / Measurement 11 / Calibration 10 |

红 13 项分解：
- 已有实现但行为语义变更 1：`IMVSTargetTrackModu`（卡尔曼→常速外推，非遗漏）。
- **原厂有本仓无 12**：见下清单（Location 2 + Measurement 1 + Calibration 9）。

### 原厂有本仓无清单（12 项）

1. `IMVSGluePathConductModu`（Location · 路径提取）
2. `IMVSMarkFindModu`（Location · 图形定位）
3. `IMVSPixelCountModu`（Measurement · 像素统计非VA）
4. `CoordinateModule`（Calibration · 坐标系）
5. `IMVSCalibBoardCalibModu`（Calibration · 标定板标定）
6. `IMVSImageCalibModu`（Calibration · 畸变标定）
7. `IMVSMapCalibModu`（Calibration · 映射标定）
8. `IMVSNImageCalibModu`（Calibration · N图像标定）
9. `IMVSNPointCalibModu`（Calibration · N点标定）
10. `ReadCalibFileModu`（Calibration · 标定加载）
11. `RotateCalibModu`（Calibration · 旋转标定）
12. `TranslationCalibModu`（Calibration · 平移旋转标定）

> 说明：Calibration 族 10 个原厂模块中仅 `IMVSCameraMapModu` 有本仓 Runtime 对应，其余 9 个全部缺失；这是本次双向对照最大的遗漏集合。可用改名映射 trick 排除的候选（`CalibTransform`/`CoordinateTransform`/`ImageCorrectManual`/`RotateCalculate`/`SinglePointMapAlign`/`MultiPointAlign`/`ImageStitchCalib`）均对应原厂**另外的**模块，SDK 头并存，不能作为这 9 个的改名豁免。
