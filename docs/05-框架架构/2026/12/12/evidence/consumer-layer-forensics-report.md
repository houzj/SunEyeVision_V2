# 消费层全量盘点与取证底账报告（2026-12-12）

> 只读取证，不改产品码。配套真源：`../消费层举证清单-20261212-013726.md`（状态判定只读该文件）；
> 人看视图：同名 `.html`。本报告记录取证路径、数量核对、全量枚举与判定依据。

## 1. 范围（用户确认口径，AGENTS.md:96）

消费层 = `tools/SunEyeVision.Tool.*`（129）+ 算法绑定工程（HALCON 建模引擎等，物理在 `framework/` 但语义属消费层）+ `algorithms/` + `modules/`（16 类声明）。
框架层只收原厂迁移件（ROI 类型/契约、绘制交互、训练窗与显示）；算法消费层自行把框架交付的数据转成自己算法的类型与参数，换库只替换该层。

## 2. 数量核对（交叉 slnx 与目录）

| 来源 | 数量 | 核对方法 |
|---|---|---|
| `tools/SunEyeVision.Tool.*` 目录 | 129 | `ls -d tools/SunEyeVision.Tool.* \| wc -l` |
| `tools/**/*.csproj` | 129 | `find tools -maxdepth 2 -name '*.csproj'` |
| slnx `tools/.../*.csproj` 行 | 129 | grep 计数，与上逐条一致 |
| slnx `tests/SunEyeVision.Tool.*.Tests/*.csproj` | 71 | grep 计数 |
| slnx `/Tools/` 合计登记 | 200 | 129 + 71 = 200 |
| 每工具 Wpf 独立项目 | 0 | 全仓搜 `*Tool.*Wpf*.csproj` 无果；参数页由 modules 声明 + controls/SunEyeVision.ModuleParamTool 公共承载 |

**差异说明（129 vs 200）**：用户所说 slnx「登记 200 处」= 129 个工具 Runtime 工程 + 71 个同名 `.Tests` 测试工程。测试工程是工具节点的测试侧，不是第 130~200 个工具。工具本体恰为 129，目录与 slnx 一一对应，无遗漏无重复。

## 3. 取证四路径（全库零命中项须附此四路径证据）

| 路径 | 位置 | 本轮使用 |
|---|---|---|
| ① 统一库 + 工具卡库 | `E:/逆向证据库/analysis/`、`E:/逆向证据库/工具卡库/{index.json,pages(162),tools}` | 129/129 工具命中工具卡（含别名映射）；index.json `generated=2026-11-07`，`counts.cards=162` |
| ② 本机 SDK | `C:/Program Files/VisionMaster4.4.0/Development/V4.x/Includes/`（191 个 `IVm*.h`） | 93/129 命中算法头文件；例 `IVmCircleFind.h:22-40` 定义 FindModeEnum/EdgePolarityEnum |
| ③ REA + 反编译 | `.testdata/rea/`、`docs/07-工具逆向/decompiled/`、`legacy/docs/07-工具逆向/decompiled/` | 逐工具 Module/Algorithm 源码头部注释引用反编译地址（如 P2PMeasure `0x18000aba0`、Trigger `0x18000a070`、ColorSegment `0x18004fa70` 等） |
| ④ 改名别名全组合 | `Hik*/Vm*/VM*` ↔ `SunEyeVision`/中立名 | 采用工具卡 `originalPlugin` + 本仓 AssemblyName（`IMVS*ModuCs`）双向映射，见 `../原厂名到中立名改名对照表`（12/11） |

工具卡证据状态分布（index.json `status`）：`inventory-only` 92 / `source-partial` 35 / `source-indexed` 2。
即 92 个工具卡仅完成库存编目、未做源码级闭环——这是本轮 34 项判「黄」的重要输入之一，但黄项主因仍是核心算法无源码级等价证据。

## 4. 逐族状态汇总（真源见 md §2）

| 族 | 项数 | 绿 | 绿* | 黄 | 红 |
|---|---|---|---|---|---|
| 定位与匹配族 | 26 | 0 | 14 | 11 | 1 |
| 图像处理族 | 20 | 0 | 18 | 2 | 0 |
| 缺陷检测族 | 14 | 0 | 7 | 7 | 0 |
| 测量族 | 10 | 0 | 3 | 7 | 0 |
| 逻辑与流程控制族 | 19 | 0 | 17 | 2 | 0 |
| 计算与坐标变换族 | 13 | 0 | 10 | 3 | 0 |
| 标定族 | 1 | 0 | 0 | 1 | 0 |
| 组合拆分族 | 6 | 0 | 6 | 0 | 0 |
| 颜色处理族 | 5 | 0 | 3 | 1 | 1 |
| 图像生成与拟合族 | 4 | 0 | 4 | 0 | 0 |
| 识别族 | 2 | 0 | 2 | 0 | 0 |
| 采集与光源族 | 4 | 0 | 4 | 0 | 0 |
| 通信族 | 4 | 0 | 4 | 0 | 0 |
| 全局与系统族 | 1 | 0 | 1 | 0 | 0 |
| **合计** | **129** | **0** | **93** | **34** | **2** |

注：计算与坐标变换族 13 = 工具卡 category=Calculation 的工具 + 无分类但语义归此的 `Calculator`/`ColorImageGeneration`/`DataAssemble`；`CameraMap` 单列为标定族。逐工具归属以 md §2 行逐条为准，汇总口径与 md 完全一致（129 项全覆盖，13 族合计 129）。

## 5. 算法语义差异（C++→C# + HALCON 适配，判绿*有证据）

- 定位/测量/缺陷族主流以 HALCON `HImage/HObject` 承接框架 `ImageData`：42 工具引用 HALCON；证据 `CaliperAlgorithm.cs`、`CircleFindAlgorithm.cs`、`LineEdgeInspModule.cs` 等头部注释。
- 建模绑定：`framework/SunEyeVision.FeatureMatch.Halcon/HalconFeatureMatchEngine.cs:20-24,314-466` 把框架 ROI 契约（IRectROI/ICircleROI/ISectorROI/IPolygonROI）转 HALCON 区域；`:378/:472` 按 INormalizedROI 判归一化/像素；`:292` ImageData→HObject；`:52` ReduceDomain 限域；`:48-50` 灰度 VA 走 NCC。
- 参数语义差异（框架矩阵 §2 R2/R3 + 头文件）：Optimization（HALCON 点数优化）vs 原厂 OptimizedFlag（导出带原图，由 IncludeImageFlag 承载）；contrast Model 态降级（HALCON 不返回）；Polarity 2/3=HALCON metric 扩展（原厂仅 0/1，`IVmFastFeatureMatch.h:24-32`）。均有证据，判绿*。

## 6. 重点能力缺失 / 自研清单

**红（2）**
- `ColorRecognition`：主线拒绝执行——颜色模型加密 `.bin` 格式无原厂证据（`ColorRecognitionAlgorithm.cs:20-24`、`ColorRecognitionModule.cs:51`），KNN 精确公式算法体未反编译；CURRENT_TASK T86 阻塞池。
- `TargetTrack`：能照抄却换实现——原厂矩阵卡尔曼（`MVDTrackCpp core.txt:227-265 → 0x180822xxx`）换“上一帧位移×方向速度”常速外推（`TargetTrackStateMachine.cs:104-110` 自认差异）。

**黄·D 区阻塞（T85-T97）**：`ColorSegment`（灰度公式 16n-1 推断、交集归属无证据）、`ColorRecognition`、`ImageCorrectManual`（畸变公式未取）、`ImageFixture`（按钮绑定口径未确认）、`EdgeFlawInsp`/`EdgePairFlawInsp`（模型格式/训练窗未取）、`Inspect`（比对公式无证据）、`MarkInsp`/`MarkInspVA`（训练模型格式未取）、`ContourMatch`（模型序列化布局未取）。

**黄·自研库不可反编译按语义重建**：`BlobFind`、`BlobFindLabels`、`CircleFind`、`LineFind`、`LineFindGroup`、`PixelCountVA`、`MedianLineFind`。

**黄·关键公式未取证**：`C2CMeasure`/`L2CMeasure`/`L2LMeasure`（MVD_Algorithm.dll 0x191/192/193 内核未反编译）、`EdgeWidthFind`、`EdgePosTrendAnaly`、`EdgePairPosTrendAnaly`、`MatrixCircleFind`、`QuadrangleFind`、`HistTool`、`IntensityMeasure`、`AngleBisectorFind`、`CaliperEdge`、`LineAlign`、`CameraMap`、`CalibTransform`。

**黄·自研脚本宿主**：`ShellModule`、`PyShellModule`、`Calculator`（脚本/表达式引擎等价实现，非逐行复刻）。

**绿*·已登记能力缺口（不降状态，rule-015 显式拒绝不静默降级）**：多个工具的 `InputMask`/`Fixture*` 位置修正以 `NotSupportedException` 拒绝；`ImageStitchCalib` 仅硬拼接（模型拼接未迁）；`ImageSource` 仅本地图像；`SaveImage` FTP/BigFile 未迁。这些主线能力按原厂交付、缺口显式登记，故仍判绿*。

## 7. 边界声明

- 本轮只做只读取证 + 写两份文档及 evidence 报告，未改任何产品码、未改框架层既有矩阵（12/11 那份）。
- 未跑 build、未 commit。
- 状态词固定 绿/绿*/黄/红；写不出 file:line 的核算法判黄，未发现需判绿（逐行一致）的项——C++ 原生库 → C#/HALCON 重写不存在逐行一致。
