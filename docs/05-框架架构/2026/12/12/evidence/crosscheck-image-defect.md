# 原厂能力双向对照 — 图像处理 / 图像生成 / 缺陷检测族（38 模块）

> 方向：原厂能力面 → 本仓对应（每个有 ToolItemInfo.xml 的子目录一项）。只取证，不改码、不跑 build、不 commit。
> 原厂根：`C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\`；本仓根：`D:/MyWork/SunEyeVision_V2`。
> 状态词：绿=逐行一致；绿*=合理偏差且有证据（C++→C# / .NET跨代 / Halcon后端参数 / 改名 四类豁免）；黄=证据不足或主线能力缺失待补；红=能照抄却换实现/主线能力缺失。豁免不掩盖语义错误或能力缺失。
> 统计口径：原厂 ImageProcessing 21 + ImageGeneration 4 + DefectDetection 13 = **38 模块**（均含 ToolItemInfo.xml；DefectDetection 的 `IMVSMarkInspModu` 无 ToolItemInfo.xml，按 team-lead 规则不计，其能力由 `IMVSMarkInspModuVA` 覆盖）。

## 逐模块子矩阵

| 原厂模块（ToolItemInfo.xml） | 族 | 原厂能力摘要 / 工具卡 | 本仓对应（工程 + file:line） | 状态 | 证据 | 备注·改名映射 |
|---|---|---|---|---|---|---|
| IMVSAffineTransformModu | ImageProcessing | 仿射变换/平移缩放旋转镜像；卡 `ResultView-IMVSAffineTransformModu.html` | `tools/SunEyeVision.Tool.AffineTransform/AffineTransformAlgorithm.cs:1`；基准L64 | 绿* | SDK头 IVmAffineTransform.h；消费层基准L64 | 改名 IMVSAffineTransform→AffineTransform；C++→C# |
| IMVSBinaryModu | ImageProcessing | 图像二值化（多种阈值+Sauvola/高斯）；卡 `ResultView-IMVSBinaryModu.html` | `tools/SunEyeVision.Tool.ImageBinarization/ImageBinarizationAlgorithm.cs:1`；基准L67 | 绿* | 卡库 tools/imvsbinarymodu；基准L67 | 改名 IMVSBinary→ImageBinarization |
| IMVSFrameMeanModu | ImageProcessing | 帧平均（ProcStep）；卡 `ResultView-IMVSFrameMeanModu.html` | `tools/SunEyeVision.Tool.FrameMean/FrameMeanAlgorithm.cs:1`；基准L65 | 绿* | SDK头 IVmFrameMean.h；基准L65 | 改名 FrameMean |
| IMVSGeometricTransformModu | ImageProcessing | 几何变换（镜像/旋转角）；卡 `DeclarativeParameters-IMVSGeometricTransformModu.html` | `tools/SunEyeVision.Tool.GeometricTransform/GeometricTransformAlgorithm.cs:1`；基准L66 | 绿* | SDK头；基准L66 | 同名去掉 IMVS 前缀 |
| IMVSImageCombineProcessModu | ImageProcessing | 图像组合/合并处理；卡 `ResultView-IMVSImageCombineProcessModu.html` | `tools/SunEyeVision.Tool.ImageCombineProcess/ImageCombineProcessAlgorithm.cs:1`；基准L68 | 绿* | SDK头；基准L68 | 改名 ImageCombineProcess；含近似口径注释（Algorithm.cs） |
| **IMVSImageCorrectCalibModu** | ImageProcessing | **畸变校正**：入 InputImage+RefreshSignal，出 OutImageComb；参数 CalibPath(`.iccal`)/CorrectModel(Linear/Radial/PersRadial)；卡 `ImageRoi-IMVSImageCorrectCalibModu.html`（标题「畸变校正」） | **主线 tools/ 无工程、modules/ImageProcessing 无声明包**；仅原生 SDK 导出 `GetImageCorrectCalibToolInstance`（`utilities/imvs-sdkgen/imvs-sdk/NativeMethods.cs:536`），Release 与 legacy 有原厂包拷贝 | **红** | 四路径见下节「遗漏清单」；CURRENT_TASK T88(`docs/collaboration/CURRENT_TASK.md:293`) | **原厂有本仓无（遗漏）**；与 ImageCorrectManual 是不同工具（后者手动畸变，参数 WarpPara/ZoomPara），不可互相顶替 |
| IMVSImageCorrectManualModu | ImageProcessing | 图像矫正/手动畸变（WarpPara/ZoomPara，范围±25600）；卡 `ImageRoi-IMVSImageCorrectManualModu.html` | `tools/SunEyeVision.Tool.ImageCorrectManual/ImageCorrectManualAlgorithm.cs:1`、`ImageCorrectManualModule.cs:13-15`；基准L69 | 黄 | 卡库 tools/imvsimagecorrectmanualmodu；基准L69 | 改名 ImageCorrectManual；曲张/缩放畸变公式在共享 MVDAlgorithm.dll 内，本仓 HALCON 径向映射为「本仓口径」，无逐像素等价证据（Algorithm.cs:40-46） |
| IMVSImageEnhanceModu | ImageProcessing | 图像增强（增益/偏置/对比度/Gamma/锐化）；卡 `ResultView-IMVSImageEnhanceModu.html` | `tools/SunEyeVision.Tool.ImageEnhance/ImageEnhanceAlgorithm.cs:1`；基准L70 | 绿* | SDK头；基准L70 | 改名 ImageEnhance |
| IMVSImageFilterModu | ImageProcessing | 图像滤波（高斯/边缘等）；卡 `ResultView-IMVSImageFilterModu.html` | `tools/SunEyeVision.Tool.ImageFilter/ImageFilterAlgorithm.cs:1`；基准L71 | 绿* | SDK头；基准L71 | 改名 ImageFilter |
| IMVSImageFixtureModu | ImageProcessing | 图像修正/图像定位（SelectWay+12 ButtonSelector）；卡 `ImageRoi-IMVSImageFixtureModu.html` | `tools/SunEyeVision.Tool.ImageFixture/ImageFixtureAlgorithm.cs:1`；基准L72 | 黄 | 卡库；基准L72；CURRENT_TASK T90(`docs/collaboration/CURRENT_TASK.md:295`) | 改名 ImageFixture；按钮绑定值如何进入执行的平台口径未确认 |
| IMVSImageMathModu | ImageProcessing | 图像运算（加减乘除/加权/常量）；卡 `ImageRoi-IMVSImageMathModu.html` | `tools/SunEyeVision.Tool.ImageMath/ImageMathAlgorithm.cs:1`；基准L73 | 绿* | SDK头；基准L73 | 改名 ImageMath |
| IMVSImageMorphModu | ImageProcessing | 形态学（腐蚀膨胀/开闭，核尺寸/迭代）；卡 `ResultView-IMVSImageMorphModu.html` | `tools/SunEyeVision.Tool.ImageMorph/ImageMorphAlgorithm.cs:1`；基准L74 | 绿* | SDK头；基准L74 | 改名 ImageMorph |
| IMVSImageNormlizeModu | ImageProcessing | 图像归一化（灰度映射/裁剪百分比/均值方差）；卡 `ResultView-IMVSImageNormlizeModu.html` | `tools/SunEyeVision.Tool.ImageNormalize/ImageNormalizeAlgorithm.cs:1`；基准L75 | 绿* | SDK头；基准L75 | 改名 IMVSImageNormlize→ImageNormalize（拼写归一） |
| IMVSImageResizeModu | ImageProcessing | 图像缩放（插值/抗锯齿/宽高）；卡 `ResultView-IMVSImageResizeModu.html` | `tools/SunEyeVision.Tool.ImageResize/ImageResizeAlgorithm.cs:1`；基准L76 | 绿* | SDK头；基准L76 | 改名 ImageResize |
| IMVSImageSharpnessModu | ImageProcessing | 清晰度评估（NoiseLevel/SharpnessMode）；卡 `ResultView-IMVSImageSharpnessModu.html` | `tools/SunEyeVision.Tool.ImageSharpness/ImageSharpnessAlgorithm.cs:1`、`:70`；基准L77 | 绿* | SDK头；基准L77 | 改名 ImageSharpness；算法数值公式无源码级证据，按参数语义实现（Algorithm.cs:70） |
| IMVSImgStitchCalibModu | ImageProcessing | 图像拼接（标定/融合/裁切）；卡 `ResultView-IMVSImgStitchCalibModu.html` | `tools/SunEyeVision.Tool.ImageStitchCalib/ImageStitchAlgorithm.cs:1`；基准L78 | 绿* | SDK头；基准L78 | 改名 IMVSImgStitchCalib→ImageStitchCalib |
| IMVSInverseAffineTransformModu | ImageProcessing | 逆仿射变换（Aspect/Scale）；卡 `ResultView-IMVSInverseAffineTransformModu.html` | `tools/SunEyeVision.Tool.InverseAffineTransform/InverseAffineTransformAlgorithm.cs:1`；基准L79 | 绿* | SDK头；基准L79 | 改名 InverseAffineTransform |
| IMVSMultiImageFusionModu | ImageProcessing | 多图融合（亮度/对比度/方向增强/去光晕）；卡 `ResultView-IMVSMultiImageFusionModu.html` | `tools/SunEyeVision.Tool.MultiImageFusion/MultiImageFusionAlgorithm.cs:1`；基准L80 | 绿* | SDK头；基准L80 | 改名 MultiImageFusion |
| IMVSPolarUnwarpModu | ImageProcessing | 圆环展开（极坐标变换/方向/插值）；卡 `ResultView-IMVSPolarUnwarpModu.html` | `tools/SunEyeVision.Tool.PolarUnwarp/PolarUnwarpAlgorithm.cs:1`；基准L81 | 绿* | SDK头；基准L81 | 改名 PolarUnwarp |
| IMVSRegionCopyModu | ImageProcessing | 拷贝填充（区域类型/填充值）；卡 `ResultView-IMVSRegionCopyModu.html` | `tools/SunEyeVision.Tool.RegionCopy/RegionCopyAlgorithm.cs:1`；基准L82 | 绿* | SDK头；基准L82 | 改名 RegionCopy |
| IMVSShadeCorrectModu | ImageProcessing | 阴影校正（方向/增益/偏置/噪声）；卡 `ResultView-IMVSShadeCorrectModu.html` | `tools/SunEyeVision.Tool.ShadeCorrect/ShadeCorrectAlgorithm.cs:1`；基准L83 | 绿* | SDK头；基准L83 | 改名 ShadeCorrect |
| GeometryCreate | ImageGeneration | 几何创建（图形对象生成）；卡 `ResultView-GeometryCreate.html` | `tools/SunEyeVision.Tool.GeometryCreate/GeometryCreateAlgorithm.cs:1`；基准L190 | 绿* | SDK头 IVmGeometryCreate.h；基准L190 | 同名；非 IMVS 前缀 |
| IMVSCircleFitModu | ImageGeneration | 圆拟合（InitType/WeightFunc/MaxIters/Reject，中心/半径限制）；卡 `ResultView-IMVSCircleFitModu.html` | `tools/SunEyeVision.Tool.CircleFit/CircleFitAlgorithm.cs:1,12-20,101-122`；基准L189 | 绿* | SDK头；基准L189 | 改名 CircleFit；拟合三法（最小二乘/Huber/Tukey）已落地，非「仅类名」 |
| IMVSEllipseFitModu | ImageGeneration | 椭圆拟合（中心限制/误差容限/点数）；卡 `ResultView-IMVSEllipseFitModu.html` | `tools/SunEyeVision.Tool.EllipseFit/EllipseFitAlgorithm.cs:1`；基准L191 | 绿* | SDK头；基准L191 | 改名 EllipseFit |
| IMVSLineFitModu | ImageGeneration | 直线拟合（InitType/WeightFunc/角度/剔除）；卡 `ResultView-IMVSLineFitModu.html` | `tools/SunEyeVision.Tool.LineFit/LineFitAlgorithm.cs:1`；基准L192 | 绿* | SDK头；基准L192 | 改名 LineFit |
| IMVSCircleEdgeInspModu | DefectDetection | 圆边缘检测（卡尺/极性/拟合剔除/瑕疵）；卡 `ResultView-IMVSCircleEdgeInspModu.html` | `tools/SunEyeVision.Tool.CircleEdgeInsp/CircleEdgeInspAlgorithm.cs:1`；基准L89 | 绿* | SDK头；基准L89 | 改名 CircleEdgeInsp |
| IMVSCircleEdgePairInspModu | DefectDetection | 圆边缘对检测（同心度/双极性/卡尺）；卡 `ResultView-IMVSCircleEdgePairInspModu.html` | `tools/SunEyeVision.Tool.CircleEdgePairInsp/CircleEdgePairInspAlgorithm.cs:1`；基准L90 | 绿* | SDK头；基准L90 | 改名 CircleEdgePairInsp |
| IMVSEdgeFlawInspModu | DefectDetection | 边缘瑕疵检测（裂纹/梯度/灰度跟踪，训练模型）；卡 `ResultView-IMVSEdgeFlawInspModu.html` | `tools/SunEyeVision.Tool.EdgeFlawInsp/EdgeFlawInspAlgorithm.cs:1`、EdgeFlawInspTrainer.cs；基准L91 | 黄 | 卡库；基准L91；CURRENT_TASK T94(`docs/collaboration/CURRENT_TASK.md:299`) | 改名 EdgeFlawInsp；模型存储格式/训练窗数据流/二次卡尺未取证 |
| IMVSEdgeInspGroupModu | DefectDetection | 边缘检测组（复合控件/聚合判定）；卡 `CompoundControl-IMVSEdgeInspGroupModu.html` | `tools/SunEyeVision.Tool.EdgeInspGroup/EdgeInspGroupAggregation.cs:1`；基准L92 | 绿* | SDK头；基准L92 | 改名 EdgeInspGroup |
| IMVSEdgePairFlawInspModu | DefectDetection | 边缘对瑕疵检测（自动轨迹/平滑/双极性，训练模型）；卡 `ResultView-IMVSEdgePairFlawInspModu.html` | `tools/SunEyeVision.Tool.EdgePairFlawInsp/EdgePairFlawInspAlgorithm.cs:1`、Trainer.cs；基准L93 | 黄 | 卡库；基准L93；CURRENT_TASK T95(`docs/collaboration/CURRENT_TASK.md:300`) | 改名 EdgePairFlawInsp；同 T94 缺口；近似面积注释（Algorithm.cs:556） |
| IMVSEdgePairInspGroupModu | DefectDetection | 边缘对检测组（复合控件/中点开关）；卡 `CompoundControl-IMVSEdgePairInspGroupModu.html` | `tools/SunEyeVision.Tool.EdgePairInspGroup/EdgePairInspGroupAggregation.cs:1`；基准L94 | 绿* | SDK头；基准L94 | 改名 EdgePairInspGroup |
| IMVSEdgePairPosTrendAnalyModu | DefectDetection | 边缘对位置趋势分析（卡尺数/朝向/间距阈值/中点）；卡 `ResultView-IMVSEdgePairPostrendAnalyModu.html` | `tools/SunEyeVision.Tool.EdgePairPosTrendAnaly/EdgePairPosTrendAnalyAlgorithm.cs:1`；基准L95 | 黄 | SDK头；基准L95 | 改名 EdgePairPosTrendAnaly；趋势分析公式语义未达源码级确认 |
| IMVSEdgePosTrendAnalyModu | DefectDetection | 边缘位置趋势分析（投影长度/朝向/距离阈值）；卡 `ResultView-IMVSEdgePostrendAnalyModu.html` | `tools/SunEyeVision.Tool.EdgePosTrendAnaly/EdgePosTrendAnalyAlgorithm.cs:1`；基准L96 | 黄 | SDK头；基准L96 | 改名 EdgePosTrendAnaly；同上 |
| IMVSInspectModu | DefectDetection | 图像检测/特征比对（FeatureType/MatchMinScore/InspectScore/AutoBlockFlag）；卡 `ResultView-IMVSInspectModu.html` | `tools/SunEyeVision.Tool.Inspect/InspectAlgorithm.cs:1,53-63`；基准L97 | 黄 | SDK头；基准L97；CURRENT_TASK T92(`docs/collaboration/CURRENT_TASK.md:297`) | 改名 Inspect；比对公式无证据，FeatureMatch 引擎绑定 |
| IMVSLineEdgeInspModu | DefectDetection | 线边缘检测（卡尺/裂纹尺寸/拟合剔除）；卡 `ResultView-IMVSLineEdgeInspModu.html` | `tools/SunEyeVision.Tool.LineEdgeInsp/LineEdgeInspAlgorithm.cs:1`；基准L98 | 绿* | SDK头；基准L98 | 改名 LineEdgeInsp |
| IMVSLineEdgePairInspModu | DefectDetection | 线边缘对检测（角度公差/裂纹/拟合）；卡 `ResultView-IMVSLineEdgePairInspModu.html` | `tools/SunEyeVision.Tool.LineEdgePairInsp/LineEdgePairInspAlgorithm.cs:1`；基准L99 | 绿* | SDK头；基准L99 | 改名 LineEdgePairInsp；近似面积注释（Algorithm.cs:556） |
| IMVSMarkInspModuVA | DefectDetection | 标记点检测 VA（二值化/亮暗阈值/边缘/Blob面积）；卡 `ResultView-IMVSMarkInspModuVA.html` | `tools/SunEyeVision.Tool.MarkInspVA/MarkInspVAAlgorithm.cs:1`；基准L101 | 黄 | 卡库；基准L101；CURRENT_TASK T93(`docs/collaboration/CURRENT_TASK.md:298`) | 改名 MarkInspVA；训练模型格式/推理依赖未取证；同名非VA `MarkInsp` 在基准L100 亦黄 |
| IMVSSurfaceDefectFilterModu | DefectDetection | 表面缺陷滤除（FilterMode/核权重/offset/sigma）；卡 `ResultView-IMVSSurfaceDefectFilterModu.html` | `tools/SunEyeVision.Tool.SurfaceDefectFilter/SurfaceDefectFilterAlgorithm.cs:1`；基准L102 | 绿* | SDK头；基准L102 | 改名 SurfaceDefectFilter |

## 统计

| 合计 | 绿 | 绿* | 黄 | 红 |
|---|---|---|---|---|
| 38 | 0 | 29 | 8 | 1 |

- 绿*29：ImageProcessing 20（ImageCorrectCalib 除外全部）、ImageGeneration 4、DefectDetection 7（CircleEdgeInsp/CircleEdgePairInsp/EdgeInspGroup/EdgePairInspGroup/LineEdgeInsp/LineEdgePairInsp/SurfaceDefectFilter）。
- 黄8：ImageCorrectManual、ImageFixture（ImageProcessing 2）；EdgeFlawInsp、EdgePairFlawInsp、EdgePairPosTrendAnaly、EdgePosTrendAnaly、Inspect、MarkInspVA（DefectDetection 6）。均为「有工程+算法实现但公式/模型/平台口径未取证」，非能力缺失。
- 红1：IMVSImageCorrectCalibModu（ImageProcessing），即唯一「原厂有本仓无」。
- 四类绿*豁免全部落在改名（IMVS*/ImgStitch/Normlize→本仓中立名）+ C++→C# + Halcon 后端，无豁免掩盖语义错误。

## 「原厂有本仓无」遗漏清单（1 项）

1. `IMVSImageCorrectCalibModu`（畸变校正，红）— 四路径查全证据：
   - ① 统一库/工具卡库：卡 `ImageRoi-IMVSImageCorrectCalibModu.html`（标题「畸变校正」）；逆向主文档 `E:/逆向证据库/工具卡库/tools/imvsimagecorrectcalibmodu/imvsimagecorrectcalibmodu-reverse.md:1-20`（C0 标定链，声明包 LoadCalibPath/CorrectModel=Linear/Radial/PersRadial，ImageCorrectResult 从原生结构复制图像缓冲）；参数页 `parameters.json`（CorrectModel）。
   - ② 本机 SDK：`C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\ImageProcessing\IMVSImageCorrectCalibModu\` 下有 DLL+五件套 XML；原生导出 `GetImageCorrectCalibToolInstance`（伪代码 `.testdata/rea/pseudocode-sdk/312_GetImageCorrectCalibToolInstance.pseudo.txt`，导出序号 312）与 `utilities/imvs-sdkgen/imvs-sdk/NativeMethods.cs:536` P/Invoke 声明。
   - ③ `.testdata/rea/` + decompiled：`legacy/docs/07-工具逆向/tools/imvsimagecorrectcalibmodu/` 全套（reverse/parameters/evidence/ui-preview）；`.testdata/rea/pseudocode-sdk/312_GetImageCorrectCalibToolInstance.pseudo.txt`；`legacy/docs/07-工具逆向/pages/ImageRoi-IMVSImageCorrectCalibModu.html`。
   - ④ 别名全组合：源码全库 grep `ImageCorrectCalib|畸变校正|DistortionCorrect|LensDistortion|CorrectCalib|Undistort` 命中 `tools/SunEyeVision.Tool.ImageCorrectManual/ImageCorrectManualModule.cs:13`（注释明确只对应 IMVSImageCorrectManualModu）、`framework/.../ImvsSdkDefine.cs:14559`（错误码/字符串）、`utilities/imvs-sdkgen/imvs-sdk/NativeMethods.cs:536`（仅原生声明）、`host/SunEyeVision/Lang/zh-cn.xaml:8228`（UI 词条）、`host/SunEyeVision/ModulePathGenerate.txt:93`（注册表第93行 NORMAL）——**主线 tools/ 与 modules/ImageProcessing 均无对应工程/声明包**（`ls modules/ImageProcessing/` 20 项无 CorrectCalib；`ls tools/` 无 `*CorrectCalib*`）。`Release/SunEyeVision_v1.0.0/.../IMVSImageCorrectCalibModu/` 与原厂同资源拷贝，仅 XML/PNG，无 Cs.dll，加载退化成普通 SevModule（见 `framework/SunEyeVision.Core/Sev.Core/SevModuleSet.cs:840-883`）。
   - 结论：原厂独立畸变校正工具（基于 `.iccal` 标定文件 + Linear/Radial/PersRadial 模型）主线无实现；`ImageCorrectManual`（WarpPara/ZoomPara 手动畸变）是不同工具，不能视为覆盖。CURRENT_TASK T88 列为「声明包已读、公式未取证」，未列入实施区。

## 特别提醒复核：BlobFind / CircleFind / LineFind（Location 族，不在 38 内）

按 team-lead 提醒，从原厂工具卡重新核能力面（不只看类名）：三者在卡库均有完整参数集（BlobFind：BlobArea/Num/AxisRatio/Angle 限制等；CircleFind：CCDCircleThresh/EdgePolarity/CenterX-YLimit/CoarseDetectFlag 等；LineFind：FitFun/InitType/ExpectAngle/KernelSize/FitPointsLimit 等），本仓均有实质实现而非空壳：
- `tools/SunEyeVision.Tool.BlobFind/BlobFindAlgorithm.cs:24,28`、`CircleFindAlgorithm.cs:57,126`、`LineFindAlgorithm.cs:35,87,132`。
- 消费层基准 L34/L39/L47 标黄理由是「原厂自研库不可反编译、按语义重建」，属证据不足（公式层），不是「本仓无对应实现」。本轮从工具卡确认能力面已对齐，维持黄判，不判红。
- 说明：此三工具属 Location 族（由另一队员范围），本轮只做能力面复核，未纳入本子矩阵计数。

## 别名映射速查

IMVSAffineTransformModu→AffineTransform；IMVSBinaryModu→ImageBinarization；IMVSFrameMeanModu→FrameMean；IMVSGeometricTransformModu→GeometricTransform；IMVSImageCombineProcessModu→ImageCombineProcess；**IMVSImageCorrectCalibModu→无主线对应（遗漏）**；IMVSImageCorrectManualModu→ImageCorrectManual；IMVSImageEnhanceModu→ImageEnhance；IMVSImageFilterModu→ImageFilter；IMVSImageFixtureModu→ImageFixture；IMVSImageMathModu→ImageMath；IMVSImageMorphModu→ImageMorph；IMVSImageNormlizeModu→ImageNormalize；IMVSImageResizeModu→ImageResize；IMVSImageSharpnessModu→ImageSharpness；IMVSImgStitchCalibModu→ImageStitchCalib；IMVSInverseAffineTransformModu→InverseAffineTransform；IMVSMultiImageFusionModu→MultiImageFusion；IMVSPolarUnwarpModu→PolarUnwarp；IMVSRegionCopyModu→RegionCopy；IMVSShadeCorrectModu→ShadeCorrect；GeometryCreate→GeometryCreate；IMVSCircleFitModu→CircleFit；IMVSEllipseFitModu→EllipseFit；IMVSLineFitModu→LineFit；IMVSCircleEdgeInspModu→CircleEdgeInsp；IMVSCircleEdgePairInspModu→CircleEdgePairInsp；IMVSEdgeFlawInspModu→EdgeFlawInsp；IMVSEdgeInspGroupModu→EdgeInspGroup；IMVSEdgePairFlawInspModu→EdgePairFlawInsp；IMVSEdgePairInspGroupModu→EdgePairInspGroup；IMVSEdgePairPosTrendAnalyModu→EdgePairPosTrendAnaly；IMVSEdgePosTrendAnalyModu→EdgePosTrendAnaly；IMVSInspectModu→Inspect；IMVSLineEdgeInspModu→LineEdgeInsp；IMVSLineEdgePairInspModu→LineEdgePairInsp；IMVSMarkInspModuVA→MarkInspVA；IMVSSurfaceDefectFilterModu→SurfaceDefectFilter。
