# R1 第一批 9 项工具 WPF 控件迁移报告（2026-12-11）

## 结论

9 项全部完成：控件按原厂反编译件逐控件照搬（含命名中立化改名），对应 DataTemplate key 全部补入字典，受影响两项目 `dotnet build` 均 **0 错误**。key 差集按同口径复算 **30 → 21**（md 记录基线 35 → 当前 26），9 个目标 key 全部从差集消除。

## 迁移方法

用 `utilities/migrate/control-rename-map.json`（ns/asm/type/member/resource 全段）机械替换原厂反编译源码，脚本落在 `.tmp/r1_batch1_transform.py` + `r1_batch1_fix_{xaml,cs,types,final}.py`（仅本目录辅助，未入产品码）。所有 XAML 布局、绑定路径、触发器、控件类型/顺序/显隐/文案保持原厂原样；只做改名表内的机械改名与编译所需的命名空间落点修正。

## 9 项逐项记录

| 项 | 原厂证据（`<L>` 相对路径，行号） | 本仓落点 | 改名映射/依赖处理 | 编译 |
|---|---|---|---|---|
| 17 IntegerValueConvert | `StringCompareModuleControl/Apps.XmlParser.ParamTab/IntegerValueConvert.cs:7` | `framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/IntegerValueConvert.cs:7` | `Apps.XmlParser.ParamTab`→`SunEyeVision.XmlParser.ParamTab`；无子控件 | 0 |
| 1 ButtonSelecter_CalculatorPro | `CalculatorModuleControl/.../CalculatorProPanel.xaml:2,254`；`:cs:8,26` | `controls/SunEyeVision.XmlUi/ModuleControls/CalculatorModuleControl/CalculatorProPanel.xaml.cs:8` | 闭包迁入 `CalculatorItem.cs`、`ButtonSelecter_CalculatorPro.cs`、`Helper.cs`；`Expression`→`ExpressionA`（本仓 ExpressionEditor DP）；`VmIOCollection/DynamicVmIO`→`SevIOCollection/DynamicSevIO`；`Apps.Json`→`Newtonsoft.Json` | 0 |
| 6 EnumerationLxN | `ImageCollectHikModuControl/.../EnumerationLxControl.xaml:2,19`；`:cs:9,11` | `.../ModuleControls/ImageCollectHikModuControl/EnumerationLxControl.xaml.cs:9` | 保留 Hik 别名来源（模板源为该版）；`OnReportDataToVM`→`OnReportDataToSev`；`LeftRightControl` 落 `SunEyeVision.XmlUi.ParamTab`（同程序集去 assembly） | 0 |
| 11 MarkFindConfigPanalData | `IMVSMarkFindModuControl/.../MarkFindConfigPanal.xaml:2,138`；`:cs:32,961` | `.../ModuleControls/IMVSMarkFindModuControl/MarkFindConfigPanal.xaml.cs:32` | 闭包迁入 `MarkFindDialogUI`、`MarkFindDialogData`、`FILTER_POINT_F/I`、`FILTER_LINE_I` 等 13 文件；`Apps.UIHelper.Extern`→`SunEyeVision.UIHelper.Extern`；`CompressMaskData` 保护成员改为 `this.` 访问 | 0 |
| 13 PathDrawingGuide | `IMVSGluePathConductModuControl/.../PathDrawPannel.xaml:2,134`；`:cs:25,362` | `.../ModuleControls/IMVSGluePathConductModuControl/PathDrawPannel.xaml.cs:25` | 闭包迁入 `PathDrawingDialog`、`PathDrawingGuide`、`PathGuidData` 等 10 文件；`HookHikImageView`→`HookSevImageView`；ROI 参数 `Hik*`→`Sev*`；`I:Interaction.Triggers` 改 `i:` 架构 URI；删除反编译生成的重复 `paramList` 字段 | 0 |
| 15 ThresholdAreaList | `IMVSBlobFindLabelsModuControl/.../ThresholdAreaPanel.xaml:2,78`；`:cs:21,249` | `.../ModuleControls/IMVSBlobFindLabelsModuControl/ThresholdAreaPanel.xaml.cs:21` | 闭包迁入 `ThresholdAreaItem.cs`；`Hik.Util`→`SunEyeVision.Util` | 0 |
| 14 ROISelecter_GroupControl | `DynamicObjectConfigControl/.../ModuleROIConfigControl.xaml:2,41`；`:cs:6` | `controls/SunEyeVision.DynamicObjectConfigControl/DynamicObjectConfigControl/ModuleROIConfigControl.xaml.cs:6` | 命名空间对齐宿主 `SunEyeVision.DynamicObjectConfigControl`；`RenderControlBase` 落 `SunEyeVision.Controls.Wpf` | 0 |
| 10 MLClassifyData | `IMVSMachineLearningClassifierModuControl/.../MLClassifyPanel.xaml:2,150`；`:cs:31,551` | `.../ModuleControls/IMVSMachineLearningClassifierModuControl/MLClassifyPanel.xaml.cs:31` | 闭包迁入 `MLImageDialog/Page`、`CategoryData`、`MLClassifyMgr` 等 22 文件；`SerializationUnit` 复用 XmlUi 已有本地实现；`DelegateCommand` 显式限定 `Mvvm.Commands`；交互触发器改 `i:` | 0 |
| 4 DynamicCameraParamList | `GlobalCameraModuleControl/.../DynamicCameraParamConfig.xaml:2,50`；`:cs:9,42` | `.../ModuleControls/GlobalCameraModuleControl/DynamicCameraParamConfig.xaml.cs:9` | 闭包迁入 `DynamicCameraConfigWindow`、`DynamicCameraParamConfigControl`、`DynamicCameraNameItemOfGroup(Category)`、`UIElementExtension` 等 13 文件；`ConfirmBaseWindow`→`SunEyeVision.PcUi.App.Common`；`DialogHandler`→`SunEyeVision.BaseData`；`ICameraDynamicParam` 就地迁入 | 0 |

## DataTemplate key 落点

- `controls/SunEyeVision.XmlUi/styles/ParamTemplates.R1Batch1.xaml`（新文件）：`IntegerValueConvert:20`、`ButtonSelecter_CalculatorPro:23`、`DynamicCameraParamList:28`、`EnumerationLxN:33`、`MLClassifyData:38`、`MarkFindConfigPanalData:43`、`PathDrawingGuide:48`、`ThresholdAreaList:53`。原厂块按「XML 元素名做 key + 同程序集实例化」照搬，逐条注释 hash:行号。
- 该文件由 `controls/SunEyeVision.XmlUi/styles/paramusercontroldatatemplate.xaml:20` 合并（StaticResource 依赖随 MergedDictionaries 解析，含 FullCoverage 与两份 FW ToggleButton 主题）。
- `ROISelecter_GroupControl` 因控件在 `SunEyeVision.DynamicObjectConfigControl` 程序集，key 落 `controls/SunEyeVision.DynamicObjectConfigControl/DataTemplate/ParamUserControlDataTemplate.xaml:232`，并更新文件头"未迁面板"说明。
- `ButtonSelecter_CalculatorPro` 的数据类落在 XmlUi（而非 XmlParser），避免与 `CalculatorItem` 形成反向依赖。

## key 差集对比（同口径：原厂 81 份字典并集 vs 本仓 styles + DynObj/DataTemplate + Frontend appxmlui）

- 迁移前实测：原厂 456 / 本仓 465 / **差集 30**（md 记录差集 35 为更早基线）
- 迁移后实测：原厂 456 / 本仓 474 / **差集 21**（对应 md 口径 35 → 26）
- 消除的 9 key：ButtonSelecter_CalculatorPro、DynamicCameraParamList、EnumerationLxN、MLClassifyData、MarkFindConfigPanalData、PathDrawingGuide、ROISelecter_GroupControl、ThresholdAreaList、IntegerValueConvert
- 剩余 21 属第二/三批或需裁决项（ColorRecognitionData、DataQueueData、GlobalRunParam、协议族、需裁决 4 项等），本批未动。

## 编译验证

- `dotnet build controls/SunEyeVision.XmlUi/SunEyeVision.XmlUi.csproj -c Debug --no-restore`：**0 错误**（10 警告，均为既有 ImgStitch CS4014 等）
- `dotnet build controls/SunEyeVision.DynamicObjectConfigControl/SunEyeVision.DynamicObjectConfigControl.csproj -c Debug --no-restore`：**0 错误**

## 边界与说明

- 未改 framework 算法/运行时代码（仅新增 `IntegerValueConvert.cs` 一个 converter，卡片 17 指定落点）；未改 host/tools 算法；未跑全量 slnx build；未 commit。
- 卡片称 9 项"可直接迁"，但其中 6 项 code-behind 实际带大型对话框/数据类闭包（共迁入约 68 个源文件）。闭包全部从 `<L>` 反编译件照搬并机械改名，无自研等价替代；`ParamTemplates.R1Batch1.xaml` 仅为原厂 BAML 模板块的容器。
- 无 Shared 前置件（SuperImageButton 等）被触及；未遇到需裁决情形。
