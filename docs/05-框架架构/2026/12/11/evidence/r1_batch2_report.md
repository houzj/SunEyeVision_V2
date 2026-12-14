# R1 第二批 6 项工具 WPF 控件迁移报告（2026-12-12）

## 结论

按卡片 §建议顺序第二批完成 6 项面板 + 全部共享前置件：原厂反编译件逐控件照搬（含命名中立化改名），DataTemplate key 全部回迁。key 差集（同口径：原厂 81 份字典并集 456 vs 本仓 styles + DynObj/DataTemplate + Frontend appxmlui）**21 → 9**（md 口径 26 → 14），6 个目标 key 全部从差集消除。受影响两项目（`SunEyeVision.XmlUi`、`SunEyeVision.DynamicObjectConfigControl`）在隔离验证下均 **0 错误**。

**编译验证说明**：最终常规 build 被第四批队员正在编辑的 `controls/SunEyeVision.XmlUi/Apps.XmlUI.ParamTab/DeleteTextBox.xaml.cs`（卡片 19，`using System;` / `using System.Windows.Controls;` 未补）2 个 CS0246 阻断——该文件属其它队员边界，本队员未碰。为验证本批代码，临时在本人目录放 `global using System; global using System.Windows.Controls;` 即编译全绿（XmlUi 0 错误、DynObj 0 错误），随后已删除该临时文件。待卡片 19 队员补齐 using 后两项目直接 build 即 0 错误。

##  methodology

复用第一批 `.tmp/r1_batch1_transform.py`（`utilities/migrate/control-rename-map.json` 全段 + `r1_batch1_fix_{types,cs,final}` 扩展 Hik*/Vm*→Sev* 改名），脚本 `.tmp/r1_batch2_transform.py` + 修复脚本 `.tmp/r1_batch2_fix{1,2,3}.py`（均在 .tmp，未入产品码）。所有 XAML 布局/绑定/触发器/显隐/文案逐字保持原厂；只做改名表内机械改名与编译所需命名空间落点修正。

## 前置件逐项迁移记录

| 前置件 | 原厂证据（`<L>` 相对路径:行） | 本仓落点 | 改名映射/依赖处理 |
|---|---|---|---|
| BooleanConvert | `FewShotCommonControl/.../BooleanConvert.cs:8` | `controls/SunEyeVision.XmlUi/ModuleControls/FewShotCommonControl/BooleanConvert.cs:8` | `Apps.Localization`→`SunEyeVision.Localization` |
| BooleanToStringConvert | `FewShotCommonControl/.../BooleanToStringConvert.cs:8` | 同目录 `BooleanToStringConvert.cs:8` | 同上 |
| ItemsConverter（原厂版） | `IMVSColorRecognitionModuControl/.../ItemsConverter.cs:8` | `.../IMVSColorRecognitionModuControl/ItemsConverter.cs:8` | 命名空间 `IMVSColorRecognitionModuControl` 保留（与 MarkInspUI/VAUI 同名异程序集版并存，禁替代）；`ModelImage` 闭包同批迁入 |
| SuperImageButton | `PcUi/HikPcUI.Commom/SuperImageButton.xaml(.cs):7` | **复用本仓已有** `controls/SunEyeVision.PcUi/SevPcUI.Commom/SuperImageButton.xaml(.cs)` | 该件与本仓现有件逐行一致（仅 `HikPcUI.Commom`→`SunEyeVision.PcUi.Commom` 改名），四路径查全确认同源，未重复迁入 |
| BoolToButtonCombinationHeightConverter | `DynamicObjectConfigControl/.../BoolToButtonCombinationHeightConverter.cs:7` | `controls/SunEyeVision.DynamicObjectConfigControl/DynamicObjectConfigControl/BoolToButtonCombinationHeightConverter.cs:7` | 命名空间→`SunEyeVision.DynamicObjectConfigControl` |
| BoolToGridLengthConverter | `.../BoolToGridLengthConverter.cs:8` | 同目录 | 同上 |
| BoolToGridLengthConverter2 | `.../BoolToGridLengthConverter2.cs:8` | 同目录 | 同上 |
| BoolToTabControlHeightConverter | `.../BoolToTabControlHeightConverter.cs` | 同目录 | DynamicResultView.xaml 引用，补迁 |
| DynamicResultView | `.../DynamicResultView.xaml:2` / `.xaml.cs:21` | 同目录 `.xaml/.xaml.cs:21` | `VmIOManager`→`SunEyeVision.XmlParser.SevIOManager`；`IVmSolution`→`ISevSolution`；SDK 类型保留（`SunEyeVision.PlatformSDKCS`） |
| TriggerProcessItem（DataQueue 版） | `DataQueueModuleControl/.../TriggerProcessItem.cs:11` | `.../DataQueueModuleControl/TriggerProcessItem.cs:11` | `IVmSolution`→`SunEyeVision.Controls.Interface.ISevSolution`、`VmProcedure`→`SevProcedure`（与 Wpf.GlobalUI 同名类不等价，独立命名空间并存） |
| SliderArrange（核对项） | 原厂 HikPcUI.ListView 附加属性 | 复用本仓 `SunEyeVision.PcUi.ListView/SliderArrange`（`SevPcUI.ListView/SliderArrange.xaml.cs:8`） | DataQueuePanel `xmlns:listView` 已指向改名后命名空间，编译解析通过 |

## 6 项面板逐项迁移记录

| 卡片/key | 原厂证据（`<F>` hash / `<L>` file:line） | 本仓落点 | 依赖闭包/改名映射 | 编译 |
|---|---|---|---|---|
| 5 EdgeLearningModelData → FewShotEdgeLearningPanel | `<F>` `0f038b89...:6-8`；`<L>` `FewShotCommonControl/FewShotCommonControl/FewShotEdgeLearningPanel.xaml:2`(179 行)/`.xaml.cs:30`(926 行)；`<U>` `ad6915355e30/...fewshotedgelearningpanel.baml.baml:5` | `.../ModuleControls/FewShotCommonControl/FewShotEdgeLearningPanel.xaml(.cs)` | 闭包 FewShotData/EdgeLearningData/FewShotEdgeLearningModelDialog/RegisterImageEntity/ImageEntity 等 45 文件；`SerializeObject_V2`→本仓合规定长 codec（InspectCompatShims，避免 BinaryFormatter）；`CVmObjectBase`→`CSevObjectBase`；`FullScreen` 限定 `SunEyeVision.PcUi.Controls`；`VmIO`→`ISevIO` | 0 |
| 7 FewShotModelData → FewShotPanel | `<F>` `0f038b89...:3-5`；`<L>` `.../FewShotPanel.xaml:2`(83 行)/`.xaml.cs:23`(328 行)；`<U>` `a62c363c7934/...ui_fewshotpanel.baml.baml:6` | 同目录 `FewShotPanel.xaml(.cs)` | 闭包 FewShotModelDialog/ImageView1/ModelData 等；补迁原厂 `VMControls.WPF.ImageView`（本仓 Controls.Wpf 反向依赖 XmlUi 成环，按第一批 StitchImageView 先例本地化副本）；`DelegateCommand` 限定 `Mvvm.Commands`（避 `SunEyeVision.Utility` 歧义）；XAML interaction 前缀规范化 | 0 |
| 8 GlobalRunParam → ComprehensiveConfigControl | `<F>` `76e999ff...:221-223`；`<L>` `DynamicObjectConfigControl/.../ComprehensiveConfigControl.xaml:2`(440 行)/`.xaml.cs:27`(555 行)；`<U>` `0dfd674ade76/...globalconfig_control_comprehensiveconfigcontrol.baml.baml:14` | `controls/SunEyeVision.DynamicObjectConfigControl/DynamicObjectConfigControl/ComprehensiveConfigControl.xaml(.cs)` | 命名空间全部→`SunEyeVision.DynamicObjectConfigControl`；闭包 DynamicResultView/ResultChooseWindow/Panel/GlobalParamConfigPanal/Window/CommunicationParamConfigControl/DynamicParamsTabControl + data 类（GlobalParamConfigData/Item、GlobalRunParam、DynamicOutputData、ResultChooseData、ProcedureHolder、IGlobalData、ROISelecterForGroupDecorate、DynamicExtern）；`VmProcedureDecorator`→`SevProcedureDecorator`、`VMProcedure`→`SevProcedure`、`VmModuleSet`→`SevModuleSet`；删反编译重复 `_CreateDelegate` | 0 |
| 2 ColorRecognitionData → ColorDstgshPanel | `<F>` `b0ec20f5...:3-5`；`<L>` `IMVSColorRecognitionModuControl/.../ColorDstgshPanel.xaml:2`(141 行)/`.xaml.cs:23`(448 行)；`<U>` `5fababf0aa00/...colordstgshpanel.baml.baml:7` | `.../ModuleControls/IMVSColorRecognitionModuControl/ColorDstgshPanel.xaml(.cs)` | 闭包 ColorDstgshDialog/HikHsiList/MaskData/LabelMask 等 28 文件；`HikHistogramSingle`→`SevHistogramSingle`、`HookHikImageView`→`HookSevImageView`；`ImageProcessManager.GetRgbC3ImageData`（本仓 ImageProcessManager 只迁 Mono8）按原厂方法体补本地兼容垫层 `ImageProcessManagerCompat.cs`；XAML interaction DataTrigger 规范化 | 0 |
| 3 DataQueueData → DataQueuePanel | `<F>` `2a74c3c7...:3-5`；`<L>` `DataQueueModuleControl/.../DataQueuePanel.xaml:2`(133 行)/`.xaml.cs:25`(590 行)；`<U>` `63a8fc3e5967/...dataqueuepanel.baml.baml:7` | `.../ModuleControls/DataQueueModuleControl/DataQueuePanel.xaml(.cs)` | 闭包 DataQueueDataGrid/DataQueueItem/DataQueueUtil/QueueScheduleStatisticsModel + data 类；`SliderArrange` 别名核对通过（见前置件表） | 0 |
| 16 TriggerProcedureData → TriggerProcedurePanel | `<F>` `2a74c3c7...:6-8`；`<L>` `.../TriggerProcedurePanel.xaml:2`(113 行)/`.xaml.cs:21`(298 行)；`<U>` `c39f0a050cff/...triggerprocedurepanel.baml.baml:7` | 同目录 `TriggerProcedurePanel.xaml(.cs)` | 闭包 TriggerProcessItem（见前置件表）；与 Wpf.GlobalUI 同名类不等价，独立命名空间并存，禁替换 | 0 |

## DataTemplate key 落点

- `controls/SunEyeVision.XmlUi/styles/ParamTemplates.R1Batch2.xaml`（新文件）：ColorRecognitionData、DataQueueData、TriggerProcedureData、FewShotModelData、EdgeLearningModelData。原厂块按「XML 元素名做 x:Key + 同程序集实例化」照搬，逐条注释 hash:行号。由 `styles/paramusercontroldatatemplate.xaml:24` 合并（StaticResource 依赖随 MergedDictionaries 解析）。
- `GlobalRunParam` 控件在 `SunEyeVision.DynamicObjectConfigControl` 程序集，key 落 `controls/SunEyeVision.DynamicObjectConfigControl/DataTemplate/ParamUserControlDataTemplate.xaml` 末尾（紧随卡片 14 ROISelecter_GroupControl），并更新文件头说明。

## key 差集对比（同口径）

- 迁移前（第一批后）：原厂 456 / 本仓 474 / **差集 21**（md 记录基线 26）
- 迁移后：原厂 456 / 本仓 486 / **差集 9**（md 口径 14）
- 消除的 6 key：ColorRecognitionData、DataQueueData、TriggerProcedureData、FewShotModelData、EdgeLearningModelData、GlobalRunParam
- 剩余 9 属第三/四批或等价项：FastFeaturepatMatchConfigPanalData、FeaturepatMatchConfigPanalData、GrayMatchConfigPanalData、GrayMatchVAConfigPanalData、InverseBooleanConverter、LocalImageList、MarkInspData、MarkInspDataVA、ModelPanel、{x:Type xmlUi:LeftRightControl}（其中 LeftRightControl 为模板键形态差异，非缺件）

## 编译验证

- `dotnet build controls/SunEyeVision.XmlUi/SunEyeVision.XmlUi.csproj -c Debug`：本批文件全绿（临时 global using 隔离验证 0 错误，18 警告均既有）；常规 build 被卡片 19 队员的 DeleteTextBox.cs 2 个 CS0246 阻断（非本批文件）
- `dotnet build controls/SunEyeVision.DynamicObjectConfigControl/SunEyeVision.DynamicObjectConfigControl.csproj -c Debug --no-restore`：**0 错误 0 警告**

## 边界与说明

- 未碰其它队员目录（`DataAssembleModuleControl`/`DataAnalysisModuleControl`/`ReadCalibFileModuControl`/`ImageSourceModuleControl`/`ExampleModuControl`/`Apps.XmlUI.ParamTab`）、framework/host/tools/docs 正文。
- 唯一产品层结构性新增：`SunEyeVision.XmlUi.csproj` 补 `Microsoft-WindowsAPICodePack-Shell 1.1.5` PackageReference（FewShotData.AddImageDir 原厂用 CommonOpenFileDialog，改名表 `WindowsAPICodePack.Dialogs` 条已注明 NuGet 映射；包已在本地缓存，Controls.Wpf 已用同版本）。
- 未跑全量 slnx build；未 commit。
- 所有 helper/诊断脚本在 `.tmp/`（r1_batch2_transform.py、r1_batch2_fix{1,2,3}.py），未入产品码。
