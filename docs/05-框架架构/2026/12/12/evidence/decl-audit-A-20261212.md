# 消费层声明层盘点 — 队员 A（4+1 族）

> 真源：`docs/05-框架架构/2026/12/12/消费层举证清单-20261212-013726.md` §2；状态证据：`.builds/audit/module-packages.csv`；改名依据：`utilities/verify-module-packages.ps1:28-37`（`$renameMap`）。只读盘点，未改产品码、未改清单正文。

## 口径与范围

- 任务描述写「约79项」，但清单 §2 实际逐项列出 **71 项**：定位26 / 图像处理20 / 缺陷检测14 / 测量10 / 标定1。按用户「以清单 §2 实际列出为准」，本表覆盖 71 项，无遗漏。
- CSV `identical` = 脚本按 BOM/换行/脚本命名空间归一后逐字哈希一致（`verify-module-packages.ps1:43-58,95-110`），即 `迁移-逐字一致`。
- CSV 中命中 `$renameMap` 的列为本族工具的改名项，判 `迁移-改名一致`（当前目录名已是原厂名，故 CSV 亦显示 identical；改名事实见脚本映射行）。范围内命中 7 项；第 8 项 `ImageSource` 属采集族，不在本表。
- `content-diff`（Shell/PyShell）不在本表范围 → 有意适配 0 项。
- 本表只判**声明层状态与 UI 可打开性**。清单 §2 的「黄/红」是算法/公式/语义状态（如 TargetTrack 卡尔曼换常速判红），**不继承为 UI 打不开的依据**——声明包完整即参数页可渲染。

## 全局前提（采信任务给定，今日已修）

`try/catch` 回退、`Group.xml` 顶层、Apps.XmlUI 改名三项修复均已生效；所有 key XML 齐全；`ExternPanalFullName`/`ConfigPanalFullName` 声明经核实均为**注释态**（见证据节），不会触发外部面板加载。故声明包完整的工具 UI 预判统一为「应能打开」。

---

## 一、定位与匹配族（26 项）

| 工具 | 族 | 声明层状态 | 证据(file:line/哈希) | UI可打开预判 | 理由 |
|---|---|---|---|---|---|
| AngleBisectorFind | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:30 (IMVSAngleBisectorFindModu=identical) | 应能打开 | 4 key XML+ToolItemInfo.xml 齐全，三全局修复已修；清单黄为算法公式态，不阻 UI |
| BlobFind | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:34 (IMVSBlobFindModu=identical) | 应能打开 | 声明包完整；清单黄=自研库不可反编译，属算法层，不阻 UI |
| BlobFindLabels | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:33 (IMVSBlobFindLabelsModu=identical) | 应能打开 | 声明包完整；算法层黄不阻 UI |
| Caliper | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:42 (IMVSCaliperModu=identical) | 应能打开 | 声明包完整，无外部面板声明 |
| CaliperCorner | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:40 (IMVSCaliperCornerModu=identical) | 应能打开 | 声明包完整，无外部面板声明 |
| CaliperEdge | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:41 (IMVSCaliperEdgeModu=identical) | 应能打开 | 声明包完整；清单黄为算法层 |
| CircleFind | 定位与匹配 | 迁移-改名一致 | module-packages.csv:46 (IMVSCircleFindModu=identical)；verify-module-packages.ps1:29 | 应能打开 | 目录/文件由 CircleFind 改名对齐原厂，内容 identical；声明包完整 |
| ContourMatch | 定位与匹配 | 迁移-改名一致 | module-packages.csv:54 (IMVSContourMatchModu=identical)；verify-module-packages.ps1:30 | 应能打开 | 改名一致；含外部面板声明行为注释态，不触发；建模走 FeatureMatch 引擎，不阻 UI |
| EllipseFind | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:63 (IMVSEllipseFindModu=identical) | 应能打开 | 声明包完整 |
| FastFeatureMatch | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:65 (IMVSFastFeatureMatchModu=identical) | 应能打开 | 声明包完整 |
| Fixture | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:66 (IMVSFixtureModu=identical) | 应能打开 | 声明包完整 |
| GrayMatch | 定位与匹配 | **自建-需核** | module-packages.csv:163 (IMVSGrayMatchModu=not-original)；目录实测缺 ToolItemInfo.xml | **存疑** | 原厂无同名模块，自建声明包；缺 ToolItemInfo.xml（工具箱项名称/图标/helpUrl 元数据缺失风险）；外部面板声明为注释态不触发。需实机确认工具箱是否注册该项。清单绿*仅指算法，不代表声明包原厂性 |
| GrayMatchVA | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:69 (IMVSGrayMatchModuVA=identical) | 应能打开 | 声明包完整（含 ToolItemInfo.xml）；与自建 GrayMatch 不同，此项原厂对齐 |
| HPFeatureMatch | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:72 (IMVSHPFeatureMatchModu=identical) | 应能打开 | 含 ExternPanalFullName/ConfigPanalFullName 但为注释态，不加载外部面板；依赖 FeatureMatchUI 工程存在且改名已修，不阻 UI |
| LineFind | 定位与匹配 | 迁移-改名一致 | module-packages.csv:93 (IMVSLineFindModu=identical)；verify-module-packages.ps1:31 | 应能打开 | 改名一致；声明包完整；清单黄为算法层 |
| LineFindGroup | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:92 (IMVSLineFindGroupModu=identical) | 应能打开 | 声明包完整；算法层黄不阻 UI |
| MatrixCircleFind | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:96 (IMVSMatrixCircleFindModu=identical) | 应能打开 | 声明包完整；关键公式未取证属算法层 |
| MedianLineFind | 定位与匹配 | 迁移-改名一致 | module-packages.csv:97 (IMVSMedianLineFindModu=identical)；verify-module-packages.ps1:32 | 应能打开 | 改名一致；声明包完整 |
| MultiLineFind | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:100 (IMVSMultiLineFindModu=identical) | 应能打开 | 声明包完整 |
| PairLine | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:105 (IMVSPairLineModu=identical) | 应能打开 | 声明包完整 |
| ParallelCalculate | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:106 (IMVSParallelCalculateModu=identical) | 应能打开 | 声明包完整 |
| PeakFind | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:107 (IMVSPeakFindModu=identical) | 应能打开 | 声明包完整 |
| QuadrangleFind | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:110 (IMVSQuadrangleFindModu=identical) | 应能打开 | 声明包完整；清单黄为算法层 |
| RectFind | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:111 (IMVSRectFindModu=identical) | 应能打开 | 声明包完整 |
| TargetTrack | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:118 (IMVSTargetTrackModu=identical) | 应能打开 | 声明包完整，**UI 能打开≠算法对齐**：清单红是卡尔曼→常速外推的算法语义问题，不在声明层判失败 |
| VerticalLineFind | 定位与匹配 | 迁移-逐字一致 | module-packages.csv:119 (IMVSVerticalLineFindModu=identical) | 应能打开 | 声明包完整 |

族小计（26）：逐字一致 21 / 改名一致 4 / 有意适配 0 / 自建-需核 1（GrayMatch）/ 缺声明包 0；UI 应能打开 25、存疑 1、可能失败 0。

## 二、图像处理族（20 项）

| 工具 | 族 | 声明层状态 | 证据(file:line/哈希) | UI可打开预判 | 理由 |
|---|---|---|---|---|---|
| AffineTransform | 图像处理 | 迁移-逐字一致 | module-packages.csv:29 (IMVSAffineTransformModu=identical) | 应能打开 | 声明包完整 |
| FrameMean | 图像处理 | 迁移-逐字一致 | module-packages.csv:67 (IMVSFrameMeanModu=identical) | 应能打开 | 声明包完整 |
| GeometricTransform | 图像处理 | 迁移-逐字一致 | module-packages.csv:68 (IMVSGeometricTransformModu=identical) | 应能打开 | 声明包完整 |
| ImageBinarization | 图像处理 | 迁移-改名一致 | module-packages.csv:32 (IMVSBinaryModu=identical)；verify-module-packages.ps1:35 | 应能打开 | 目录/文件由 ImageBinarization 改名对齐 IMVSBinaryModu，内容 identical |
| ImageCombineProcess | 图像处理 | 迁移-逐字一致 | module-packages.csv:73 (IMVSImageCombineProcessModu=identical) | 应能打开 | 声明包完整 |
| ImageCorrectManual | 图像处理 | 迁移-逐字一致 | module-packages.csv:74 (IMVSImageCorrectManualModu=identical) | 应能打开 | 声明包完整；清单黄为关键公式态（D区），不阻 UI |
| ImageEnhance | 图像处理 | 迁移-逐字一致 | module-packages.csv:75 (IMVSImageEnhanceModu=identical) | 应能打开 | 声明包完整 |
| ImageFilter | 图像处理 | 迁移-逐字一致 | module-packages.csv:76 (IMVSImageFilterModu=identical) | 应能打开 | 声明包完整 |
| ImageFixture | 图像处理 | 迁移-改名一致 | module-packages.csv:77 (IMVSImageFixtureModu=identical)；verify-module-packages.ps1:36 | 应能打开 | 改名一致；清单黄为按钮绑定值口径未确认，属算法层，不阻 UI |
| ImageMath | 图像处理 | 迁移-逐字一致 | module-packages.csv:78 (IMVSImageMathModu=identical) | 应能打开 | 声明包完整 |
| ImageMorph | 图像处理 | 迁移-逐字一致 | module-packages.csv:79 (IMVSImageMorphModu=identical) | 应能打开 | 声明包完整 |
| ImageNormalize | 图像处理 | 迁移-逐字一致 | module-packages.csv:80 (IMVSImageNormlizeModu=identical) | 应能打开 | 改名对齐原厂拼写 Normlize，内容 identical |
| ImageResize | 图像处理 | 迁移-逐字一致 | module-packages.csv:81 (IMVSImageResizeModu=identical) | 应能打开 | 声明包完整 |
| ImageSharpness | 图像处理 | 迁移-逐字一致 | module-packages.csv:82 (IMVSImageSharpnessModu=identical) | 应能打开 | 声明包完整 |
| ImageStitchCalib | 图像处理 | 迁移-逐字一致 | module-packages.csv:83 (IMVSImgStitchCalibModu=identical) | 应能打开 | 改名对齐原厂 ImgStitchCalib，内容 identical |
| InverseAffineTransform | 图像处理 | 迁移-逐字一致 | module-packages.csv:86 (IMVSInverseAffineTransformModu=identical) | 应能打开 | 声明包完整 |
| MultiImageFusion | 图像处理 | 迁移-逐字一致 | module-packages.csv:98 (IMVSMultiImageFusionModu=identical) | 应能打开 | 声明包完整 |
| PolarUnwarp | 图像处理 | 迁移-逐字一致 | module-packages.csv:109 (IMVSPolarUnwarpModu=identical) | 应能打开 | 声明包完整 |
| RegionCopy | 图像处理 | 迁移-逐字一致 | module-packages.csv:112 (IMVSRegionCopyModu=identical) | 应能打开 | 声明包完整 |
| ShadeCorrect | 图像处理 | 迁移-逐字一致 | module-packages.csv:115 (IMVSShadeCorrectModu=identical) | 应能打开 | 声明包完整 |

族小计（20）：逐字一致 18 / 改名一致 2（ImageBinarization、ImageFixture）/ 有意适配 0 / 自建-需核 0 / 缺声明包 0；UI 应能打开 20、存疑 0、可能失败 0。

## 三、缺陷检测族（14 项）

| 工具 | 族 | 声明层状态 | 证据(file:line/哈希) | UI可打开预判 | 理由 |
|---|---|---|---|---|---|
| CircleEdgeInsp | 缺陷检测 | 迁移-逐字一致 | module-packages.csv:44 (IMVSCircleEdgeInspModu=identical) | 应能打开 | 声明包完整 |
| CircleEdgePairInsp | 缺陷检测 | 迁移-逐字一致 | module-packages.csv:45 (IMVSCircleEdgePairInspModu=identical) | 应能打开 | 声明包完整 |
| EdgeFlawInsp | 缺陷检测 | 迁移-逐字一致 | module-packages.csv:56 (IMVSEdgeFlawInspModu=identical) | 应能打开 | 声明包完整；清单黄=T94 阻塞，属算法/建模层，不阻参数页渲染 |
| EdgeInspGroup | 缺陷检测 | 迁移-逐字一致 | module-packages.csv:57 (IMVSEdgeInspGroupModu=identical) | 应能打开 | 声明包完整 |
| EdgePairFlawInsp | 缺陷检测 | 迁移-逐字一致 | module-packages.csv:58 (IMVSEdgePairFlawInspModu=identical) | 应能打开 | 声明包完整；清单黄=T95 阻塞，属算法层 |
| EdgePairInspGroup | 缺陷检测 | 迁移-逐字一致 | module-packages.csv:59 (IMVSEdgePairInspGroupModu=identical) | 应能打开 | 声明包完整 |
| EdgePairPosTrendAnaly | 缺陷检测 | 迁移-逐字一致 | module-packages.csv:60 (IMVSEdgePairPosTrendAnalyModu=identical) | 应能打开 | 声明包完整；清单黄为关键公式态 |
| EdgePosTrendAnaly | 缺陷检测 | 迁移-逐字一致 | module-packages.csv:61 (IMVSEdgePosTrendAnalyModu=identical) | 应能打开 | 声明包完整；清单黄为关键公式态 |
| Inspect | 缺陷检测 | 迁移-逐字一致 | module-packages.csv:84 (IMVSInspectModu=identical) | 应能打开 | 声明包完整；清单黄=D区阻塞，属算法层；建模窗若依赖控件工程需实机确认，但参数页本体可渲染 |
| LineEdgeInsp | 缺陷检测 | 迁移-逐字一致 | module-packages.csv:90 (IMVSLineEdgeInspModu=identical) | 应能打开 | 声明包完整 |
| LineEdgePairInsp | 缺陷检测 | 迁移-逐字一致 | module-packages.csv:91 (IMVSLineEdgePairInspModu=identical) | 应能打开 | 声明包完整 |
| MarkInsp | 缺陷检测 | **自建-需核** | module-packages.csv:164 (IMVSMarkInspModu=not-original)；目录实测缺 ToolItemInfo.xml | **存疑** | 原厂无同名模块，自建声明包；缺 ToolItemInfo.xml（工具箱元数据风险）；依赖 controls/SunEyeVision.MarkInspUI 控件工程且清单黄=T93 阻塞。需实机确认工具箱注册与建模窗；参数页 key XML 齐全故可能仍可渲染 |
| MarkInspVA | 缺陷检测 | 迁移-逐字一致 | module-packages.csv:95 (IMVSMarkInspModuVA=identical) | 应能打开 | 声明包完整（含 ToolItemInfo.xml）；依赖 MarkInspVAUI 工程存在；清单黄=T93 属算法层，不阻 UI |
| SurfaceDefectFilter | 缺陷检测 | 迁移-逐字一致 | module-packages.csv:117 (IMVSSurfaceDefectFilterModu=identical) | 应能打开 | 声明包完整 |

族小计（14）：逐字一致 13 / 改名一致 0 / 有意适配 0 / 自建-需核 1（MarkInsp）/ 缺声明包 0；UI 应能打开 13、存疑 1、可能失败 0。

## 四、测量族（10 项）

| 工具 | 族 | 声明层状态 | 证据(file:line/哈希) | UI可打开预判 | 理由 |
|---|---|---|---|---|---|
| C2CMeasure | 测量 | 迁移-逐字一致 | module-packages.csv:38 (IMVSC2CMeasureModu=identical) | 应能打开 | 声明包完整；清单黄=内核未反编译，属算法层 |
| EdgeWidthFind | 测量 | 迁移-逐字一致 | module-packages.csv:62 (IMVSEdgeWidthFindModu=identical) | 应能打开 | 声明包完整；算法层黄不阻 UI |
| HistTool | 测量 | 迁移-逐字一致 | module-packages.csv:71 (IMVSHistToolModu=identical) | 应能打开 | 声明包完整；算法层黄不阻 UI |
| IntensityMeasure | 测量 | 迁移-逐字一致 | module-packages.csv:85 (IMVSIntensityMeasureModu=identical) | 应能打开 | 声明包完整；算法层黄不阻 UI |
| L2CMeasure | 测量 | 迁移-逐字一致 | module-packages.csv:87 (IMVSL2CMeasureModu=identical) | 应能打开 | 声明包完整；算法层黄不阻 UI |
| L2LMeasure | 测量 | 迁移-逐字一致 | module-packages.csv:88 (IMVSL2LMeasureModu=identical) | 应能打开 | 声明包完整；算法层黄不阻 UI |
| P2CMeasure | 测量 | 迁移-逐字一致 | module-packages.csv:102 (IMVSP2CMeasureModu=identical) | 应能打开 | 声明包完整 |
| P2LMeasure | 测量 | 迁移-逐字一致 | module-packages.csv:103 (IMVSP2LMeasureModu=identical) | 应能打开 | 声明包完整 |
| P2PMeasure | 测量 | 迁移-逐字一致 | module-packages.csv:104 (IMVSP2PMeasureModu=identical) | 应能打开 | 声明包完整 |
| PixelCountVA | 测量 | 迁移-改名一致 | module-packages.csv:108 (IMVSPixelCountModuVA=identical)；verify-module-packages.ps1:33 | 应能打开 | 目录/文件由 PixelCountVA 改名对齐原厂，内容 identical；声明包完整 |

族小计（10）：逐字一致 9 / 改名一致 1（PixelCountVA）/ 有意适配 0 / 自建-需核 0 / 缺声明包 0；UI 应能打开 10、存疑 0、可能失败 0。

## 五、标定族（1 项）

| 工具 | 族 | 声明层状态 | 证据(file:line/哈希) | UI可打开预判 | 理由 |
|---|---|---|---|---|---|
| CameraMap | 标定 | 迁移-逐字一致 | module-packages.csv:43 (IMVSCameraMapModu=identical) | 应能打开 | 声明包完整；清单黄=鲁棒迭代公式未取证，属算法层，不阻 UI |

族小计（1）：逐字一致 1 / 改名一致 0 / 自建-需核 0 / 缺声明包 0；UI 应能打开 1。

---

## 总计（71 项）

| 声明层状态 | 数量 |
|---|---|
| 迁移-逐字一致 | 62 |
| 迁移-改名一致 | 7 |
| 有意适配 | 0（Shell/PyShell 不在本表范围） |
| 自建-需核 | 2（GrayMatch、MarkInsp） |
| 缺声明包 | 0 |

UI 可打开预判：应能打开 69 / 存疑 2 / 可能失败 0。

## 存疑 / 红项单列

| 工具 | 状态 | 风险点 | 建议 |
|---|---|---|---|
| GrayMatch | 自建-需核 / UI存疑 | CSV not-original（原厂无同名模块）；声明包缺 ToolItemInfo.xml，工具箱项名称/图标/helpUrl 元数据缺失；外部面板声明注释态不触发 | 实机确认工具箱是否注册该项、参数页能否渲染；若需对齐原厂，补 ToolItemInfo.xml 或改用原厂灰度匹配模块名 |
| MarkInsp | 自建-需核 / UI存疑 | CSV not-original；声明包缺 ToolItemInfo.xml；依赖 controls/SunEyeVision.MarkInspUI 控件工程；清单黄=T93 阻塞 | 实机确认工具箱注册与建模窗；核对 MarkInspUI 工程编译与改名后命名空间 |

> 关注项（非存疑，已核实无风险）：HPFeatureMatch / ContourMatch / GrayMatch 的 `ExternPanalFullName`/`ConfigPanalFullName` 均为**注释态**（`IMVSHPFeatureMatchModuAlgorithmTab.xml:53-54`、`IMVSContourMatchModuAlgorithmTab.xml:53-54`、`IMVSGrayMatchModuAlgorithmTab.xml:50-56`），不会触发外部面板加载；Apps.XmlUI 改名已修，不构成 UI 阻断。

## 证据补充

- 声明包目录实测：`modules/{Location,ImageProcessing,DefectDetection,Measurement,Calibration}/` 下 71 项全部存在；4 个 key XML（`{N}.xml`/`{N}Algorithm.xml`/`{N}AlgorithmTab.xml`/`{N}Display.xml`）逐项齐全。
- `ToolItemInfo.xml` 缺失仅 2 项：Location/IMVSGrayMatchModu、DefectDetection/IMVSMarkInspModu（与 not-original 判定一致），其余 69 项齐全。
- CSV 中 `missing-package` 30 项均为「原厂有、本仓无」且不在清单 §2 的 129 工具内，按既有口径属本产品未做工具，范围外、不判红；本族 71 工具无「tools 有项目但 modules 无声明包」情形。
- CSV `not-original` 第三项 `Module`（:165）为顶层目录误命中，非清单工具，范围外。
