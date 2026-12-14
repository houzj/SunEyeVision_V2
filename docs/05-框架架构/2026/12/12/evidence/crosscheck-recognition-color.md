# 原厂能力双向对照 · 识别/颜色/深度学习/拆分组合/采集族（23 模块）

> 取证范围：原厂 `C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\` 下 Recognition(4)/ColorProcessing(6)/DeepLearning(2)/SplitCombination(6)/Collection(5)，逐模块以 `ToolItemInfo.xml` 存在为计数口径（带 C 后缀且无 XML 的变体不另计）。
> 四路径查全：①工具卡库 `E:\逆向证据库\工具卡库\pages\` + 统一库；②本机 SDK；③`.testdata\rea\` + `docs/07-工具逆向/decompiled`；④IMVS*/Hik*/Vm* 全别名。
> 状态源：18 项直接复用 `.tmp/already-evidenced-baseline.md`（消费层 129 工具清单）；5 项"原厂有、基准无"为本次新增举证。未改产品码/已有清单，未跑 build，未 commit。
> 状态词：绿=逐行一致；绿*=合理偏差且有证据（C++→C#、.NET跨代、Halcon后端参数、改名四类豁免）；黄=证据不足；红=能照抄却换实现/能力缺失。

## 逐模块子矩阵

| 族 | 原厂模块（ToolItemInfo.xml） | 原厂能力面 / 工具卡 | 本仓对应（工程:file:line） | 状态 | 备注·改名映射 |
|---|---|---|---|---|---|
| Recognition | IMVS2dBcrModu | 二维码/条码解码；卡 `ResultView-IMVS2dBcrModu.html` | `tools/SunEyeVision.Tool.Bcr2d/Bcr2dAlgorithm.cs:1` | 绿* | 改名 IMVS2dBcr→Bcr2d；基准L16 |
| Recognition | IMVSBcrModu | 一维条码解码；`ResultView-IMVSBcrModu.html` | `tools/SunEyeVision.Tool.Bcr/BcrAlgorithm.cs:1` | 绿* | 改名 IMVSBcr→Bcr；基准L15 |
| Recognition | IMVSMachineLearningClassifierModu | 图像 ML 分类（PredictNum/LabelsIndex/LabelName+ROI）；`ResultView-IMVSMachineLearningClassifierModu.html`；原件带 `*Control.dll` | 主线 `tools/` 无；仅 `legacy/tools/SunEyeVision.MachineLearningClassifier/MachineLearningClassifierTool.cs:5-19`（UI 骨架、Session 明确"算法与模型格式待补证"）+ `controls/SunEyeVision.XmlUi/ModuleControls/IMVSMachineLearningClassifierModuControl/MLClassifyPanel.xaml.cs:1` | 黄 | **原厂有本仓主线无（遗漏）**。改名→ML分类；CURRENT_TASK T278 模型格式/训练链未取 |
| Recognition | IMVSOcrModu | OCR 字符识别，原件带 `Librarys.Config`；`ExtensionPanels-IMVSOcrModu.html` | 主线 `tools/` 无独立 OCR 工具；OCR 训练页散见 `controls/SunEyeVision.MarkInspUI/OCRModelTrainDialog.xaml.cs:11`、`controls/SunEyeVision.MarkInspVAUI/OCRModelTrainDialog.xaml.cs:1`（属 MarkInsp 字符训练，非独立工具） | 黄 | **原厂有本仓主线无（遗漏）**；CURRENT_TASK T279 OCR 模型格式/推理依赖未取 |
| ColorProcessing | IMVSColorExtractModu | 颜色通道抽取；`ResultView-IMVSColorExtractModu.html` | `tools/SunEyeVision.Tool.ColorExtract/ColorExtractAlgorithm.cs:1` | 绿* | 改名→ColorExtract；基准L36 |
| ColorProcessing | IMVSColorImageGenerationModu | 伪彩/颜色图像生成；`Unknown-IMVSColorImageGenerationModu.html` | `tools/SunEyeVision.Tool.ColorImageGeneration/ColorImageGenerationAlgorithm.cs:1` | 绿* | 改名→ColorImageGeneration；基准L37 |
| ColorProcessing | IMVSColorMeasureModu | 颜色/色度测量；`ResultView-IMVSColorMeasureModu.html` | `tools/SunEyeVision.Tool.ColorMeasure/ColorMeasureAlgorithm.cs:1` | 绿* | 改名→ColorMeasure；基准L38 |
| ColorProcessing | IMVSColorRecognitionModu | 颜色识别：.bin 模型训练+KNN 分类（KnnK/KnnDistanceType/FeatureType/SensitivityMode/Intensity+TopTypeName+RGB24）；`ResultView-IMVSColorRecognitionModu.html`（卡标"仅有清单"） | `tools/SunEyeVision.Tool.ColorRecognition/ColorRecognitionModule.cs:44-54`、`ColorRecognitionAlgorithm.cs:8-24,58-62` | 红 | 有工程但**运行时显式拒绝执行**；与 T86 取证矛盾见下节。改名→ColorRecognition；基准L39 |
| ColorProcessing | IMVSColorSegmentModu | 颜色分割+伪彩色板/孔洞杂斑；`ResultView-IMVSColorSegmentModu.html` | `tools/SunEyeVision.Tool.ColorSegment/ColorSegmentAlgorithm.cs:1` | 黄 | 改名→ColorSegment；基准L40。灰度公式 16n-1/交集归属无公式级证据（T85） |
| ColorProcessing | IMVSColorTransformModu | 色彩空间变换；`DeclarativeParameters-IMVSColorTransformModu.html` | `tools/SunEyeVision.Tool.ColorTransform/ColorTransformAlgorithm.cs:1` | 绿* | 改名→ColorTransform；基准L41 |
| DeepLearning | IMVSCnnFlawModu | 深度学习缺陷检测·图像分割 GPU（toolTip=GUID-BB019189…）；原件仅 `ToolItemInfo.xml`+dll+Cs.dll+Control.dll，**无主声明/Algorithm/Tab** | 主线 `tools/` 无；`controls/SunEyeVision.XmlUi/ModuleControls/FewShotCommonControl/FewShotPanel.xaml.cs:1`（少样本公共控件，非本工具） | 红 | **原厂有本仓无（遗漏）**，CURRENT_TASK T280 明确"排除、不实施"（无五件套无法交付） |
| DeepLearning | IMVSCnnFlawModuC | 同上 CPU 版（toolTip=深度学习图像分割CPU，同 helpUrl GUID-BB019189…） | 主线 `tools/` 无 | 红 | **原厂有本仓无（遗漏）**，CURRENT_TASK T281 排除、不实施；与 GPU 版同一能力面两种后端 |
| SplitCombination | IMVS2dArrayCorrectModu | 2D 阵列校正；`ResultView-IMVS2dArrayCorrectModu.html` | `tools/SunEyeVision.Tool.Array2dCorrect/Array2dCorrectAlgorithm.cs:1` | 绿* | 改名 IMVS2dArrayCorrect→Array2dCorrect；基准L14 |
| SplitCombination | IMVSBoxFilterModule | 框筛选；`ResultView-IMVSBoxFilterModule.html` | `tools/SunEyeVision.Tool.BoxFilter/BoxFilterAlgorithm.cs:1` | 绿* | 改名→BoxFilter；基准L19 |
| SplitCombination | IMVSBoxMergeModu | 框合并；`ResultView-IMVSBoxMergeModu.html` | `tools/SunEyeVision.Tool.BoxMerge/BoxMergeAlgorithm.cs:1` | 绿* | 改名→BoxMerge；基准L20 |
| SplitCombination | IMVSBoxOverlapCalculationModu | 框重叠计算；`ResultView-IMVSBoxOverlapCalculationModu.html` | `tools/SunEyeVision.Tool.BoxOverlapCalculation/BoxOverlapAlgorithm.cs:1` | 绿* | 改名→BoxOverlapCalculation；基准L21 |
| SplitCombination | IMVSDivideImageModu | 图像分块（ROI）；`ImageRoi-IMVSDivideImageModu.html` | `tools/SunEyeVision.Tool.DivideImage/DivideImageAlgorithm.cs:1` | 绿* | 改名→DivideImage；基准L51 |
| SplitCombination | IMVSMultiLabelFilterModu | 多标签筛选；`DeclarativeParameters-IMVSMultiLabelFilterModu.html` | `tools/SunEyeVision.Tool.MultiLabelFilter/MultiLabelFilterAlgorithm.cs:1` | 绿* | 改名→MultiLabelFilter；基准L106 |
| Collection | ImageAcquisitionModule | 图像采集/采集设备枚举；`ImageRoi-ImageAcquisitionModule.html` | 主线 `tools/` 无；`modules/Collection/` 未拷贝该包（仅 ImageBuffer/Light/SaveImage/ImageSource）；注册表第21行形态 IMAGE | 黄 | **原厂有本仓无（遗漏）**；CURRENT_TASK T191 等相机线、未实施 |
| Collection | ImageBufferModule | 图像缓冲（BufferCount 0..15/环状缓冲）；`ImageRoi-ImageBufferModule.html` | `tools/SunEyeVision.Tool.ImageBuffer/ImageBufferAlgorithm.cs:1` | 绿* | 同名；基准L76 |
| Collection | ImageSourceModule | 图像源；`ImageRoi-ImageSourceModule.html` | `tools/SunEyeVision.Tool.ImageSource/ImageSourceModule.cs:1` | 绿* | 同名；基准L87 |
| Collection | LightModule | 光源控制；`ImageRoi-LightModule.html` / `DeclarativeParameters-LightControl.html` | `tools/SunEyeVision.Tool.LightModule/LightModuleAlgorithm.cs:1` | 绿* | 同名；基准L94 |
| Collection | SaveImage | 条件存图/命名/时间叠加；`ExtensionPanels-SaveImage.html` | `tools/SunEyeVision.Tool.SaveImage/SaveImageModule.cs:1` | 绿* | 同名；基准L124 |

## 统计

| 合计 | 绿 | 绿* | 黄 | 红 |
|---|---|---|---|---|
| 23 | 0 | 16 | 4 | 3 |

- 绿*16：Recognition 2、ColorProcessing 4、SplitCombination 6、Collection 4。
- 黄4：ML分类器、OCR、ColorSegment、ImageAcquisition。
- 红3：ColorRecognition、CnnFlaw、CnnFlawC。
- 四类绿*豁免全部落在改名（IMVS*/Vm*→本仓中立名）+ C++→C# + Halcon 后端，无豁免掩盖语义错误。

## 「原厂有本仓无」遗漏清单（主线 tools/ 无对应工具，5 项）

1. `IMVSMachineLearningClassifierModu`（黄）— 仅 legacy UI 骨架 + 参数页控件，算法/模型格式待补证。
2. `IMVSOcrModu`（黄）— 无独立 OCR 工具，OCR 训练页仅作 MarkInsp 附属。
3. `IMVSCnnFlawModu`（红）— 深度学习缺陷检测 GPU，CURRENT_TASK 排除不实施。
4. `IMVSCnnFlawModuC`（红）— 同上 CPU 版，排除不实施。
5. `ImageAcquisitionModule`（黄）— 采集设备枚举，等相机线未实施。

## 重点核查：ColorRecognition 真实能力面与遗漏能力项

原厂能力面（T86 已证实，非仅卡库清单）：颜色模型为加密 `.bin`（头含 `ColorRecog` 标记+版本/日期校验）、训练 blob 布局（类别数→每类名 char[256]+样本数→每样本 8 整型+RGB24/Gray8）、KNN 五枚举取值与默认值、TopTypeName 输出、RGB24 渲染、ROI/屏蔽区/Fixture 透传。
本仓已落地：端口/参数声明、ROI/屏蔽区默认值与重开不覆盖、KNN 值域校验（`ValidateKnnK` 1..100、`GetKnnDistanceName` 1..4）、Fixture 连接检测。

**遗漏能力项**（=判红依据）：
- 运行时 KNN 分类与 `.bin` 模型解析全缺：`ColorRecognitionAlgorithm.cs:58-62` 的 `EnsureRuntimeSupported()` 一律 `throw NotSupportedException`，`ColorRecognitionModule.cs:53` 直接命中。
- FeatureType / SensitivityMode / Intensity 三枚举本仓未做值域校验或落地（仅实现 KnnK、KnnDistance 两项），原厂 `…Algorithm.xml` 与 `…AlgorithmTab.xml` 均有声明。
- Fixture 位置修正：`ColorRecognitionModule.cs:49-52` 连接即抛 NotSupportedException（ROI/屏蔽区透传已落地，唯 Fixture 未迁）。

**取证口径矛盾（提请 team-lead 裁决）**：CURRENT_TASK.md T86（`docs/collaboration/CURRENT_TASK.md:329-347`）已逐项"已证实"模型 `.bin` 格式、训练 blob 布局、模型头标记；而本仓代码 `ColorRecognitionAlgorithm.cs:8-14,21-24` 仍以"二进制格式无证据、按 rule-023 不猜测"为由拒绝执行。取证文档结论与代码拒绝理由不一致——模型格式证据可能已具备但未被主线代码采纳。若采纳 T86 证据，红判存在复议空间；在未改码前维持消费层红判，仅登记矛盾，不改状态。

## 别名映射速查

IMVS2dBcrModu→Bcr2d；IMVSBcrModu→Bcr；IMVSMachineLearningClassifierModu→ML分类(legacy)；IMVSColorExtract/ImageGeneration/Measure/Recognition/Segment/TransformModu→ColorExtract/ColorImageGeneration/ColorMeasure/ColorRecognition/ColorSegment/ColorTransform；IMVS2dArrayCorrectModu→Array2dCorrect；IMVSBoxFilterModule→BoxFilter；IMVSBoxMergeModu→BoxMerge；IMVSBoxOverlapCalculationModu→BoxOverlapCalculation；IMVSDivideImageModu→DivideImage；IMVSMultiLabelFilterModu→MultiLabelFilter；ImageBufferModule/ImageSourceModule/LightModule/SaveImage→同名；IMVSOcrModu、IMVSCnnFlawModu(C)、ImageAcquisitionModule→无主线对应。
