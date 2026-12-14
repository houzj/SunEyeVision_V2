# R1 参数页模板对齐 — 实施交付报告

## 结论
按原厂 81 份字典把可照抄模板逐块迁入 `FullCoverage.xaml`，编译 0 错误。原厂 456 key vs 本仓 XmlUi/styles 并集：差集从 74 → 35（其中 34 个为硬约束标黄、1 个为命名中立化等价）。实际新增可用 key 39 个。

## 改动文件
- 唯一改动：`controls/SunEyeVision.XmlUi/styles/ParamTemplates.FullCoverage.xaml`（新增 16 条 xmlns + 39 个模板块 + 1 条 input 前缀；尾部追加 `{x:Type ComboBox}` 隐式样式）。
- 未改 tools/framework/host/其它 controls 子项目；未改主字典 `paramusercontroldatatemplate.xaml`（其 git diff 为既有工作区状态）。

## 一、已迁移（39 个，编译通过）
证据均为 `E:\逆向证据库\analysis\control-appearance-baml-fullinstall-20261027\decoded\<hash>\paramusercontroldatatemplate.xaml`，按源 hash 分组：
- 77f4e3529c73…：Button, Button_sub, CalculatorItemStyle, CalculatorItemsControl, CustomizeInputParamForVarCache, CustomizeInputParamStyleForVarCache, EnumerationNew, EnumerationStr, EnumerationWithSelfEnumEntrycs, Format, GlobalParamSet, GlobalParamSetStyle, Image, LinkToggleButton, MultilineString, TextCreationControl, VMGroupOutputParamExtra, VMGroupOutputParamStyleExtra, VarCacheOutputParam, VarCacheOutputParamStyle（20）
- 555cdee857f3…：ButtonSelecter_IOVar_Container, ButtonSelecter_IOVar_Item, InverseBoolConverter（3）
- 8475ac09ef85…：ButtonSelecter_IOVar_Container_Record, ButtonSelecter_IOVar_Item_Record（2）
- 02164c42cc85…：VMGroupOutputParam, VMGroupOutputParamStyle（2）
- 76e999ff032d…：EndSend, ProcedureComm_Container, RegularSend（3）
- 684a795cc901…：DynamicNameValueItemOfGroup（1）
- 05b8113fc881…：ComboxStyleBtn, TextBoxStyle1（2）
- 94f2175ffcd2…：BoxRoiBtnStyle；43d7cdffa6f3…：HPBottomCommand；f6afea59ec1a…：HPPyramidBottomCommand；2693547492ab…：TextBlockBold；0300f6bbcdf7…：bool2VisibilityConverter（5）
- 05b8113fc881:77：{x:Type ComboBox} 全局 ComboBox 隐式样式（1）
改名归一：HikContextMenu→SevContextMenu（SunEyeVision.Controls）、VmSolution→SevSolution（SunEyeVision.Core）、VmControls/VmCore/Lang/appslocal/VM.ModuleControl 前缀→本仓 Sev 程序集前缀。

## 二、标黄（34 个 + 1 等价，均未造实现）
按原因分三类：

### A. 本仓已有等价迁移（6）——仅 XmlUi 主字典未单独设键
GroupCommunicationParam / GroupDisplayParam / GroupInputParam / GroupRunParam（SunEyeVision.DynamicObjectConfigControl/DataTemplate/ParamUserControlDataTemplate.xaml）、MarkInspData（SunEyeVision.MarkInspUI）、MarkInspDataVA（SunEyeVision.MarkInspVAUI）。原文依赖本仓不存在的 `DynamicObjectConfigControl`/`IMVSMarkInspModuControl` 控件类。

### B. 本仓工具面板已在统一键 + DisplayType 机制覆盖（4）
FastFeaturepatMatchConfigPanalData / FeaturepatMatchConfigPanalData / GrayMatchConfigPanalData / GrayMatchVAConfigPanalData：数据类 DisplayType 均返回 `FeaturepatMatchConfigPanalData`，该键已在 FeatureMatchUI/DataTemplate/ParamUserControlDataTemplate.xaml:21 迁移；原文含本仓不存在的 `VM.ModuleControl/FeatureMatchConfigPanal.ParentNode` 附加属性（编译 MC3072）。

### C. 依赖本仓未迁移的工具 WPF 控件类 / converter / API（24）
ButtonSelecter_CalculatorPro, ColorRecognitionData, DataQueueData, DynamicCameraParamList, EdgeLearningModelData, EnumerationLxN, FewShotModelData, GlobalRunParam, LocalImageList, MLClassifyData, MarkFindConfigPanalData, ModelPanel, PathDrawingGuide, ROISelecter_GroupControl, ThresholdAreaList, TriggerProcedureData（面板控件类本仓无源码）；IntegerValueConvert（converter 类原厂仅 XAML 引用、无源码，禁自造）；InverseBooleanConverter（类本仓无，已有 InverseBoolConverter 等价类）；ParamTextBox（本仓 DeleteTextBox 无 IsOnFocused 属性）；ProtocolInputParam / ProtocolOutputParam / ProtocolOutputParam_Byte / ProtocolOutputParam_Shell（ProtocolIn/Out 控件类本仓无）；ReadFileConfigData（ReadFilePanel 本仓无）。
此类需工具 UI 迁移线补控件类后再回迁，或主对话裁决降级。

### D. 命名中立化等价（1，非真缺）
`{x:Type xmlUi:LeftRightControl}` == 本仓 `{x:Type localParamTab:LeftRightControl}`（FullCoverage.xaml:1895，样式内容逐字一致：Visibility=Visible + DataTrigger）。

## 三、本产品新增裁决（27 个本仓独有 key，全部保留）
- `SevGroupOutputParam` / `SevGroupOutputParamStyle`：framework/SunEyeVision.XmlParser/SevGroupOutputParam.cs 数据类对应模板，paramusercontroldatatemplate.xaml:1294 有 StaticResource 调用方 → 保留（本产品新增，非自研冗余）。
- 其余 25 个（AndLogicRow, BoolToVisibility, BranchRouteItem, BranchStringRouteItem, ClassificationConditionGroupItem/Item, CommEnumeration_Sub, CommFgConverter, CommTextLeft, DataClassificationField/Item, DataFilterConditionItem/GroupItem/InputItem, DataRecordItem, DataSetItem, DataSortField/Rule, FormatPortItem/RowItem, IfBranchConditionRow/ModuleDynamicIO, IfConditionRow/ModuleDynamicIO, StringCompareItem）：本仓 ParamTemplates.Branch/Comm/DataSortClassify/FormatSaveText/GraphicsPoint 等业务模板字典的自有子项键，主字典已有"本方扩展"注释与 ItemsControl 调用方 → 保留（本产品新增）。
- 未静默保留：均已有定义位置与调用方证据。

## 依赖核验结论
72 块共 81 种外部依赖：22 个 Lang_* 由本仓 Lang:ResourceBinding 机制覆盖；5 个 x:Static SystemColors 为正则误报；37 个 StaticResource 本仓全有（FX 按钮样式经 Frontend.Controls/themes/generic.xaml 主题机制、SunEyeVision.Style 合并链可解析）；4 个 DynamicResource（GlobalParamName / Incorrelation / Param Name / Params Subscribe）原厂自身也无 x:Key，属运行时动态资源，DynamicResource 缺失不抛 XamlParseException。

## 编译
`dotnet build controls/SunEyeVision.XmlUi/SunEyeVision.XmlUi.csproj -c Release --no-restore`：0 错误 0 警告（基线亦 0 错误）。
