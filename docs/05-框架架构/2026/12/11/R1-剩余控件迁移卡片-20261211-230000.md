# R1 剩余 24 项工具 WPF 控件迁移卡片（只取证，不改产品码）

> 取证基准：原厂唯一基线，逐控件对齐反编译/BAML 解码产物；禁止自研或等价替代。
> 路径缩写（下文 file:line 均以此为准）：
> - `<F>` = `E:/逆向证据库/analysis/control-appearance-baml-fullinstall-20261027/decoded`（fullinstall BAML 解码集）
> - `<U>` = `E:/逆向证据库/analysis/control-appearance-baml-20261027-uncovered`（uncovered BAML/原始 payload）
> - `<D>` = `E:/逆向证据库/analysis/decompiled`（统一库反编译集）
> - `<L>` = `legacy/docs/07-工具逆向/decompiled`（本仓证据副本，与 `<D>` 同源）
> - 本仓产品层路径相对仓库根 `D:/MyWork/SunEyeVision_V2`。
> 取证顺序：`<F>`/`<U>`/`<D>` → `<L>` → 本仓产品层全仓检索（含 Hik*/别名变体）。

---

#### 卡片 1 · ButtonSelecter_CalculatorPro → `CalculatorModuleControl.CalculatorProPanel`
1. **原厂证据**：模板 `<F>/937734738df76232b07d5bc01e8e84a22b26fe91161fb6266947af0431625a15/paramusercontroldatatemplate.xaml:3-5`（`xmlns:local=clr-namespace:CalculatorModuleControl`）；类定义 `<L>/ModuleControls/CalculatorModuleControl/CalculatorModuleControl/CalculatorProPanel.xaml.cs:8`（ButtonEnable DP:10、ctor:26），XAML `:2`（255 行）；BAML `<U>/all-installation-baml-payloads/937734738df7/CalculatorModuleControl.calculatorpropanel.baml.baml:6`。
2. **本仓现状**：产品层缺（controls/ 无同类）；仅证据库有反编译件；无等价/别名类。
3. **依赖闭包**：`ExpressionEditor`（原厂 `CalculatorModuleControl/ExpressionEditor.xaml(.cs)`，本仓已迁 `controls/SunEyeVision.Frontend.Controls/Frontend.Controls/ExpressionEditor.xaml`）；样式 `RecScrollViewer`/`cbx`/`combobox`/`Orange_ButtonStyle`/`CategoryHeader`/`AddBtnStyle`/`DeleteBtnStyle`（Frontend.Controls 主题已覆盖）；`Lang_*`（Lang:ResourceBinding 覆盖）；图片 `combo_ic_triangle_normal.png`/`swith_off.png`（XmlUi Resources 已有）。
4. **落点与建议**：工具专用 Wpf，建议落 `controls/SunEyeVision.XmlUi/ModuleControls/CalculatorModuleControl/`（或新建 `controls/SunEyeVision.Tool.Calculator.Wpf`）。开工粒度：迁 `CalculatorProPanel.xaml(.cs)` + 回迁模板键，单卡可闭环。
5. **状态**：**可直接迁**（依赖已齐）。

#### 卡片 2 · ColorRecognitionData → `IMVSColorRecognitionModuControl.ColorDstgshPanel`
1. **原厂证据**：模板 `<F>/b0ec20f5a59335f4727db311b1b920d41f26d5b798ccb77a29b60c46dcb086df/paramusercontroldatatemplate.xaml:3-5`（local=IMVSColorRecognitionModuControl）；类 `<L>/ModuleControls/IMVSColorRecognitionModuControl/IMVSColorRecognitionModuControl/ColorDstgshPanel.xaml.cs:23,27,126`，XAML `:2`（142 行）；BAML `<U>/all-installation-baml-payloads/5fababf0aa00/IMVSColorRecognitionModuControl.colordstgshpanel.baml.baml:7`。
2. **本仓现状**：产品层缺；`tools/SunEyeVision.Tool.ColorRecognition/ColorRecognitionAlgorithm.cs:10` 仅算法类，非控件；无别名。
3. **依赖闭包**：`ItemsConverter`（原厂 `.../IMVSColorRecognitionModuControl/ItemsConverter.cs`，本仓仅 MarkInspUI/VAUI 有同名异程序集版本 `controls/SunEyeVision.MarkInspUI/ItemsConverter.cs`，禁直接替代）；`IconMenuItem`（已迁 `controls/SunEyeVision.Controls/SevControls/IconMenuItem.cs`）；样式 `BottomButtonStyle`/`RecScrollViewer`/`itemsCvt`/`sp1`；`Lang_*`。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/IMVSColorRecognitionModuControl/`；先迁原厂 `ItemsConverter.cs`，再迁面板，最后回迁键。
5. **状态**：**需先迁依赖**（ItemsConverter 原厂版缺）。

#### 卡片 3 · DataQueueData → `DataQueueModuleControl.DataQueuePanel`
1. **原厂证据**：模板 `<F>/2a74c3c74481e1ac76f0c65ceab8e1657097a840ad51542cd577af37131698c9/paramusercontroldatatemplate.xaml:3-5`（local=DataQueueModuleControl，同文件 `:6-8` 为 TriggerProcedureData）；类 `<L>/ModuleControls/DataQueueModuleControl/DataQueueModuleControl/DataQueuePanel.xaml.cs:25,43,45,47,49,151`，XAML `:2`（134 行）；BAML `<U>/.../63a8fc3e5967/DataQueueModuleControl.dataqueuepanel.baml.baml:7`。
2. **本仓现状**：产品层缺；无别名/Hik 变体命中。
3. **依赖闭包**：`SliderArrange`（原厂 HikPcUI.ListView 附加属性，本仓 `SunEyeVision.PcUi.ListView` 需核对同名成员）；主题 `CategoryHeader`/`addButton`/`ListViewComboBoxStyle`/`deleteButton`/`input`/`RecScrollViewer`/`label`（已覆盖）；`Lang_DataQueue*`/`Lang_ImageQueueRowCount`；图片资源。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/DataQueueModuleControl/`；先核对 `SliderArrange` 绑定是否可用，再迁面板。
5. **状态**：**需先迁依赖**（SliderArrange/HikPcUI.ListView 别名需核对；可与卡片 16 合批）。

#### 卡片 4 · DynamicCameraParamList → `GlobalCameraModuleControl.DynamicCameraParamConfig`
1. **原厂证据**：模板 `<F>/05b8113fc881fb86f5d269a384d66ae89bd6c843fb23d64cc310c0974c358db6/paramusercontroldatatemplate.xaml:298-300`；类 `<L>/ModuleControls/GlobalCameraModuleControl/GlobalCameraModuleControl/DynamicCameraParamConfig.xaml.cs:9,38`，XAML `:2`（51 行）；BAML `<U>/.../6541b231dd14/GlobalCameraModuleControl.dynamiccameraparamconfig.baml.baml:14`。
2. **本仓现状**：产品层缺同名控件；但依赖资源键已迁：`GlobalParamTreeViewStyle`（`controls/SunEyeVision.Style/treeviewstyle/treeviewstyle.xaml`）、`ParamItemTemplate`（`controls/SunEyeVision.XmlUi/resourcedictionaries/globalresources.xaml`）、`ItemCheckConverter`（`controls/SunEyeVision.XmlUi/Apps.XmlUI/ItemCheckConverter.cs`）。
3. **依赖闭包**：`ItemCheckConverter`（已迁）、`GlobalParamTreeViewStyle`/`ParamItemTemplate`/`BottomButtonStyle`/`CommandWithTip_sub_Min`/`TitleTextBlock`（已有）；`DynamicCameraParamConfigControl`/`DynamicCameraConfigWindow`（窗口类，仅在使用时连带，非面板依赖）；`Lang_*`。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/GlobalCameraModuleControl/`；单卡迁 `DynamicCameraParamConfig.xaml(.cs)` + 回迁键。
5. **状态**：**可直接迁**。

#### 卡片 5 · EdgeLearningModelData → `FewShotCommonControl.FewShotEdgeLearningPanel`
1. **原厂证据**：模板 `<F>/0f038b898ab945035d01e02a8ad7ed83c787d6cda76c25cb6971cf91bbea5fc2/paramusercontroldatatemplate.xaml:6-8`；类 `<L>/ModuleControls/FewShotCommonControl/FewShotCommonControl/FewShotEdgeLearningPanel.xaml.cs:30,40,64,298,898`，XAML `:2`（180 行）；BAML `<U>/.../ad6915355e30/FewShotCommonControl.ui_fewshotedgelearningpanel.baml.baml:5`。
2. **本仓现状**：产品层缺；无别名。
3. **依赖闭包**：`SuperImageButton`（原厂 `Apps.PcUI.Common/SuperImageButton.xaml(.cs)`，本仓产品层缺，仅证据库 `legacy/.../Managed/Apps.PcUI.Full/Apps.PcUI.Common/SuperImageButton.cs`）；`BooleanConvert`/`BooleanToStringConvert`（原厂 `<L>/ModuleControls/FewShotCommonControl/FewShotCommonControl/BooleanConvert.cs`、`BooleanToStringConvert.cs`，产品层缺）；`RecScrollViewer`/`Add_ButtonStyle`/`ParamNameStyle`；`Lang_*`。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/FewShotCommonControl/`；开工顺序：SuperImageButton → 两个 converter → 面板 → 模板键。
5. **状态**：**需先迁依赖**（3 项前置）。

#### 卡片 6 · EnumerationLxN → `ImageCollectHikModuControl.EnumerationLxControl`（Hik 别名核对项）
1. **原厂证据**：模板 `<F>/00ab8e36c10a679366b1bce50e6f955539cfce384d77d07aa77eef9411631cb0/paramusercontroldatatemplate.xaml:12-14`（local=**ImageCollectHikModuControl**，非 GlobalCameraModuleControl）；类 `<L>/ModuleControls/ImageCollectHikModuControl/ImageCollectHikModuControl/EnumerationLxControl.xaml.cs:9,11,14,17,25`，XAML `:2`（20 行）；BAML `<U>/.../aa747a8e510d/ImageCollectHikModuControl.enumerationlxcontrol.baml.baml:6`；三套解码集交叉验证 `E:/逆向证据库/analysis/control-appearance-baml-20261026/decoded-all/aa747a8e510d27fb/enumerationlxcontrol.xaml:2`。
2. **本仓现状**：产品层缺；Hik 别名 `ImageCollectHikModuControl` 与 `GlobalCameraModuleControl`/`SCGlobalCameraModuleControl` 三份同名类，`<L>` 三份 XAML/.cs 仅命名空间差异（diff 已核），模板源为 ImageCollectHik 版，禁止错用其它版本。
3. **依赖闭包**：`LeftRightControl`/`TextLeft`/`EnumerationLx_sub`（均在 `controls/SunEyeVision.XmlUi/styles/paramusercontroldatatemplate.xaml` 与 FullCoverage 已迁）；`Lang_*`。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/ImageCollectHikModuControl/`（保留 Hik 别名来源标识）；单卡迁类 + 回迁键。
5. **状态**：**可直接迁**（须以 ImageCollectHik 版为源）。

#### 卡片 7 · FewShotModelData → `FewShotCommonControl.FewShotPanel`
1. **原厂证据**：模板 `<F>/0f038b898ab945035d01e02a8ad7ed83c787d6cda76c25cb6971cf91bbea5fc2/paramusercontroldatatemplate.xaml:3-5`；类 `<L>/ModuleControls/FewShotCommonControl/FewShotCommonControl/FewShotPanel.xaml.cs:23,25,27,63`，XAML `:2`（83 行）；BAML `<U>/.../a62c363c7934/FewShotCommonControl.ui_fewshotpanel.baml.baml:6`。
2. **本仓现状**：产品层缺；无别名。
3. **依赖闭包**：`SuperImageButton`（产品层缺，同卡片 5）；`Add_ButtonStyle`/`RecScrollViewer`；导入/导出/清空图片 10+ PNG（XmlUi Resources 已迁）；`Lang_*`。
4. **落点与建议**：与卡片 5 合并批次但保留独立卡：先 SuperImageButton，再面板 + 键。
5. **状态**：**需先迁依赖**（SuperImageButton）。

#### 卡片 8 · GlobalRunParam → `DynamicObjectConfigControl.ComprehensiveConfigControl`
1. **原厂证据**：模板 `<F>/76e999ff032dd3e46bde6e07fbaf2262dbd2acd265bdb03f58e25d739e8772ba/paramusercontroldatatemplate.xaml:221-223`（local=DynamicObjectConfigControl）；类 `<L>/ModuleControls/DynamicObjectConfigControl/DynamicObjectConfigControl/ComprehensiveConfigControl.xaml.cs:27,161`，XAML `:2`（440 行）；BAML `<U>/.../0dfd674ade76/DynamicObjectConfigControl.globalconfig_control_comprehensiveconfigcontrol.baml.baml:14`。
2. **本仓现状**：派生类 `ComprehensiveConfigControl` 产品层缺；**基类已迁** `controls/SunEyeVision.Controls.Wpf/SevControls.WPF/ComprehensiveConfigControlBase.xaml(.cs)`、`ComprehensiveConfigWithRenderControlBase.xaml`（原厂 `<D>/VMControls.WPF/...` 对应）。
3. **依赖闭包**：converter `BoolToButtonCombinationHeightConverter`/`BoolToGridLengthConverter`/`BoolToGridLengthConverter2`（原厂 `<L>/ModuleControls/DynamicObjectConfigControl/DynamicObjectConfigControl/*.cs`，产品层缺）；`DynamicResultView.xaml(.cs)`（同目录，产品层缺）；`LongTextConvert`（已迁 `controls/SunEyeVision.Controls/SevUtility.Convert/LongTextConvert.cs`）、`TextLengthConverter`（已迁 `controls/SunEyeVision.Controls.Wpf/SevControls.WPF/TextLengthConverter.cs`）、`HeadReNameTextBox`（已迁 `controls/SunEyeVision.PcUi.App/Apps.PcUI/HeadReNameTextBox.cs`）、`bool2VisibilityConverter`（FullCoverage 已迁）；基类已迁。
4. **落点与建议**：落 `controls/SunEyeVision.DynamicObjectConfigControl/DynamicObjectConfigControl/`（已有同名程序集）；开工序：3 个 converter + DynamicResultView → 派生面板 → 键。
5. **状态**：**需先迁依赖**（4 项前置，基类可复用）。

#### 卡片 9 · LocalImageList → `ImageSourceModuleControl.LocalImageListView`
1. **原厂证据**：模板 `<F>/626027939217b9c000800c457ddd459cded14a70c318beca91bc84adf847d2b5/paramusercontroldatatemplate.xaml:8-10`（xmlns:imagesource=ImageSourceModuleControl，`DataType=imagesource:LocalImageList`，`bool2VisibilityConverter`）；类 `<L>/ModuleControls/ImageSourceModuleControl/ImageSourceModuleControl/LocalImageListView.xaml.cs:15,63,65,67,183,210`，XAML `:2`；BAML `<U>/.../fd5747f44704/ImageSourceModuleControl.localimagelistview.baml.baml:11`。
2. **本仓现状**：产品层**有同名但不等价类** `controls/SunEyeVision.Controls.Wpf/SevControls.WPF/LocalImageListView.xaml(.cs)`（源自 VMControls.WPF 版）。diff 核实：XAML 主体布局不同，code-behind 缺少 `CustomTabWidth`（Language==English?680:420，原厂 `:80`），故非等价替代；禁直接改键指向该类。
3. **依赖闭包**：原厂 ImageSourceModuleControl 版 `ImageListPanel`、`LocalImageList`（`framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/LocalImageList.cs:13` 已有数据类）、`bool2VisibilityConverter`（已迁）；`HikPcUI.ListView` 别名需核对。
4. **落点与建议**：若用户裁决照抄原厂，则落独立 `controls/SunEyeVision.XmlUi/ModuleControls/ImageSourceModuleControl/` 并保留双类并存；若裁决降级复用现类，需显式签字。
5. **状态**：**需用户裁决降级**（同名不等价，禁止静默替换）。

#### 卡片 10 · MLClassifyData → `IMVSMachineLearningClassifierModuControl.MLClassifyPanel`
1. **原厂证据**：模板 `<F>/f35426c9b2a024305d5326d0d64f251d5709af2c6c88d0bea308e2b16e879bdc/paramusercontroldatatemplate.xaml:3-5`；类 `<L>/ModuleControls/IMVSMachineLearningClassifierModuControl/IMVSMachineLearningClassifierModuControl/MLClassifyPanel.xaml.cs:31,41,109`（XAML `:2`，151 行）；BAML `<U>/all-installation-baml-payloads/83f4374a4bcb/IMVSMachineLearningClassifierModuControl.mlclassifypanel.baml.baml:6`。
2. **本仓现状**：产品层缺；无 Hik 别名。
3. **依赖闭包**：`IconMenuItem`（已迁 `controls/SunEyeVision.Controls/SevControls/IconMenuItem.cs`、`controls/SunEyeVision.Frontend.Controls/Frontend.Controls/IconMenuItem.cs`）；`BottomButtonStyle`/`BaseImage_ButtonStyle`/`sp1`/`RecScrollViewer`；`Lang_*`；图片 `pic_颜色识别.png` 等。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/IMVSMachineLearningClassifierModuControl/`；单卡迁面板 + 键。
5. **状态**：**可直接迁**。

#### 卡片 11 · MarkFindConfigPanalData → `IMVSMarkFindModuControl.MarkFindConfigPanal`
1. **原厂证据**：模板 `<F>/5f7224d03cd52b1fb38b1ad57b0e4eafa80a215e2ca92ccbc44336766a77f09d/paramusercontroldatatemplate.xaml:3-5`（另一 hash `756a1fd4b5fb...` 为同源副本）；类 `<L>/ModuleControls/IMVSMarkFindModuControl/IMVSMarkFindModuControl/MarkFindConfigPanal.xaml.cs:32,34,36,74,94,107`，XAML `:2`（139 行）；数据类 `<L>/ModuleControls/IMVSMarkFindModuControl/Apps.XmlParser.ParamTab/MarkFindConfigPanalData.cs:3`。
2. **本仓现状**：产品层缺原厂面板；`legacy/tools/SunEyeVision.MarkFind/...` 为自研 UI，禁作等价替代；无别名。
3. **依赖闭包**：仅 `bool2VisibilityConverter`（FullCoverage 已迁）、`BottomButtonStyle`、图片与 `Lang_*`；无自定义子控件。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/IMVSMarkFindModuControl/`；单卡迁面板 + 键。
5. **状态**：**可直接迁**。

#### 卡片 12 · ModelPanel → `ExampleModuControl.ModelPanelControl`
1. **原厂证据**：模板 `<F>/64d08768579634b36c5c4a70fadea0cf1b249ca2c8365ea97dba7e4de7ec190e/paramusercontroldatatemplate.xaml:3-5`（local=ExampleModuControl）；控件 XAML BAML `<F>/326af13b8f97091ce12299808534662f468da9941cd83169e4f24bf10db00fdf/modelpanelcontrol.xaml:2`；`<U>/all-installation-baml-payloads/326af13b8f97/ExampleModuControl.modelpanelcontrol.baml.baml:4`。
2. **本仓现状**：产品层缺；**`<D>` 与 `<L>` 均无 `ExampleModuControl` 反编译源码**（已全仓 grep `class ModelPanelControl` = 0 命中），仅有 BAML 解码 XAML 壳。
3. **依赖闭包**：`ParentNode`/`TabSource` 绑定（`SubAlgorithmTabRootA.TabsA[0]`）；无法从解码壳还原 code-behind 行为与子控件闭包。
4. **落点与建议**：需用户裁决：① 按 BAML 仅恢复可见 XAML 骨架并降级；② 提供 ExampleModuControl.dll 反编译源后再迁。
5. **状态**：**需用户裁决降级**（原厂源码缺失）。

#### 卡片 13 · PathDrawingGuide → `IMVSGluePathConductModuControl.PathDrawPannel`
1. **原厂证据**：模板 `<F>/2a0b133a47c6bcfe172c59f32fdfbefdb2de840a8b59765dd711dbb3d5e1c546/paramusercontroldatatemplate.xaml:3-5`；类 `<L>/ModuleControls/IMVSGluePathConductModuControl/IMVSGluePathConductModuControl/PathDrawPannel.xaml.cs:25,27,29,33,98`，XAML `:2`（135 行）；BAML `<U>/.../0d88ffcae08d/IMVSGluePathConductModuControl.pathdrawpannel.baml.baml:6`。
2. **本仓现状**：产品层缺；无别名。
3. **依赖闭包**：仅 `bool2VisibilityConverter`（已迁）、`BottomButtonStyle`、图片与 `Lang_*`；无自定义子控件。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/IMVSGluePathConductModuControl/`；单卡迁面板 + 键。
5. **状态**：**可直接迁**。

#### 卡片 14 · ROISelecter_GroupControl → `DynamicObjectConfigControl.ModuleROIConfigControl`
1. **原厂证据**：模板 `<F>/684a795cc901aec4d4ce38557355eacac6d7a0415674c5d41703180af09da585/paramusercontroldatatemplate.xaml:35-37`；类 `<L>/ModuleControls/DynamicObjectConfigControl/DynamicObjectConfigControl/ModuleROIConfigControl.xaml.cs:6,8`，XAML `:2`（42 行）；BAML `<U>/.../4bcb1f159eda/DynamicObjectConfigControl.ui_displayforgroupcontrol_moduleroiconfigcontrol.baml.baml:16`。
2. **本仓现状**：产品层缺该类；依赖已大量迁移：`RoiSelectControl`（`controls/SunEyeVision.XmlUi/Apps.XmlUI.ParamTabControl/RoiSelectControl.xaml(.cs)`）、`RenderControlBase`（`controls/SunEyeVision.Controls.Wpf/SevControls.WPF/...`）、`LeftRightControl`/`ParamUserControl`（XmlUi 已有）。
3. **依赖闭包**：`LeftRightControl`/`ParamUserControl`/`RoiSelectControl`/`RenderControlBase`（均已迁）；`BottomButtonStyle`；无自定义 converter。
4. **落点与建议**：落 `controls/SunEyeVision.DynamicObjectConfigControl/DynamicObjectConfigControl/`；单卡迁类 + 键。
5. **状态**：**可直接迁**。

#### 卡片 15 · ThresholdAreaList → `IMVSBlobFindLabelsModuControl.ThresholdAreaPanel`
1. **原厂证据**：模板 `<F>/77bb33f8042cecb18d0fc72d0ca84ff6efd6f2347c46dc73192c7ca149ec4033/paramusercontroldatatemplate.xaml:3-5`；类 `<L>/ModuleControls/IMVSBlobFindLabelsModuControl/IMVSBlobFindLabelsModuControl/ThresholdAreaPanel.xaml.cs:21,31,33,98`，XAML `:2`（79 行），同目录 `ThresholdAreaItem.cs:130`；BAML `<U>/.../6df73d1eefb2/IMVSBlobFindLabelsModuControl.thresholdareapanel.baml.baml:6`。
2. **本仓现状**：产品层缺；`legacy/tools/SunEyeVision.BlobLabels/Editor/Views/BlobLabelsThresholdAreaPanel.cs` 为自研，禁替代。
3. **依赖闭包**：模板键 `Integer_Sub`（`controls/SunEyeVision.DynamicObjectConfigControl/DataTemplate/ParamUserControlDataTemplate.xaml`）、`IntegerBettween_Sub`（`FullCoverage.xaml` 已迁）、`CheckBoxStyle1`/`delete`/`addButton`/`CategoryHeader`/`NormalTextBoxStyle`（主题已覆盖）；`Lang_*`。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/IMVSBlobFindLabelsModuControl/`；单卡迁面板(+ThresholdAreaItem.cs) + 键。
5. **状态**：**可直接迁**。

#### 卡片 16 · TriggerProcedureData → `DataQueueModuleControl.TriggerProcedurePanel`
1. **原厂证据**：模板 `<F>/2a74c3c74481e1ac76f0c65ceab8e1657097a840ad51542cd577af37131698c9/paramusercontroldatatemplate.xaml:6-8`；类 `<L>/ModuleControls/DataQueueModuleControl/DataQueueModuleControl/TriggerProcedurePanel.xaml.cs:21,35,37,132`，XAML `:2`（114 行）；BAML `<U>/.../c39f0a050cff/DataQueueModuleControl.triggerprocedurepanel.baml.baml:7`。
2. **本仓现状**：产品层**有同名不等价类** `controls/SunEyeVision.Controls.Wpf/SevControls.WPF.GlobalUI/TriggerProcedurePanel.xaml(.cs)`（VMControls.WPF/GlobalUI 版）。diff 核实：列定义、绑定字段（原厂 `ProcessList`/`TriggerProcessID` vs 本仓 `InputIOList`/`InputIONum`/`TriggerSignal`）、布局均不同，禁替换。
3. **依赖闭包**：`TriggerProcessItem`（原厂 DataQueueModuleControl 命名空间，产品层缺）；`ListViewComboBoxStyle`/`Boolean_sub`/`BaseImage_ButtonStyle`/`categoryHeader`/`addButton`/`delete`/`label`/`RecScrollViewer`/`Lang_*`（已覆盖）；HikPcUI.ListView 别名需核对。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/DataQueueModuleControl/`（与卡片 3 同程序集）；先迁 DataQueueModuleControl 版面板类 + `TriggerProcessItem`，再回迁键。
5. **状态**：**需先迁依赖**（面板类与数据项缺，现成同名类不等价）。

#### 卡片 17 · IntegerValueConvert（converter）
1. **原厂证据**：模板 `<F>/6e7e86863c07b9ed7f14cba285c1898e9278efc682426bb6a281daff56099149/paramusercontroldatatemplate.xaml:47`（`xmlns:local1=clr-namespace:Apps.XmlParser.ParamTab`）；类 `<L>/ModuleControls/StringCompareModuleControl/Apps.XmlParser.ParamTab/IntegerValueConvert.cs:7`（`Convert` 转字符串/`ConvertBack` int.TryParse）；BAML `<U>/.../6e7e86863c07/StringCompareModuleControl.datatemplate_paramusercontroldatatemplate.baml.baml:18`。
2. **本仓现状**：产品层缺（R1 报告称"无源码"有误——`<L>` 已存原厂源码，可直接照抄）；无等价类。
3. **依赖闭包**：无子控件；仅 `System.Globalization.CultureInfo`/`IValueConverter`；模板键 `StringCompareUpTemplate` 等已迁。
4. **落点与建议**：落 `framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/IntegerValueConvert.cs`（与数据类同层）；单文件 + 回迁资源声明。
5. **状态**：**可直接迁**（原厂源码已取证，纠正报告误判）。

#### 卡片 18 · InverseBooleanConverter（converter）
1. **原厂证据**：模板 `<F>/cbc17d023221be7fcda5bce832ec36b6e913f13ba48019c11ccb23c5e65a53d2/paramusercontroldatatemplate.xaml:7`（`xmlns:Local=clr-namespace:Apps.XmlParser.ParamTab`）；类 `<L>/ModuleControls/ImageAcquisitionModuleControl/Apps.XmlParser.ParamTab/InverseBooleanConverter.cs:7`（`ConvertBack` 抛 NotSupportedException）；BAML `<U>/.../cbc17d023221/ImageAcquisitionModuleControl.datatemplate_paramusercontroldatatemplate.baml.baml:15`。
2. **本仓现状**：`framework/SunEyeVision.UIHelper/Apps.UIHelper.Converter/InverseBooleanConverter.cs:8` 同名但**命名空间与语义不同**（支持 bool?、ConvertBack 亦取反，原厂 ConvertBack 抛异常）；另有 `InverseBoolConverter`（R1 已迁）。按铁律不可当等价替代。
3. **依赖闭包**：无子控件；仅 `IValueConverter`；模板中 `Local:InverseBooleanConverter` 需用 `Apps.XmlParser.ParamTab` 对应本仓命名空间解析。
4. **落点与建议**：落 `framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/InverseBooleanConverter.cs`；或由用户裁决允许复用 UIHelper 版本（需签字）。
5. **状态**：**需用户裁决降级**（同名异语义；原厂源码已取证可直接迁，但需确认是否与 UIHelper 版并存）。

#### 卡片 19 · ParamTextBox（Style → `Apps.XmlUI.ParamTab.DeleteTextBox`）
1. **原厂证据**：模板 `<F>/520f34f22d6ed196537b7c7915e312c743dd23c1fdea1b20113ddaba2badba4c/paramusercontroldatatemplate.xaml:216-300`，关键行 `:227` `Setter Property="localParamTab:DeleteTextBox.IsOnFocused" Value="{Binding IsFocused}"`；目标类反编译 `<L>/Managed/Apps.XmlUI/Apps.XmlUI.ParamTab/DeleteTextBox.xaml.cs:10`（继承 HikTextBox；另一副本 `<L>/XmlUi/Apps.XmlUI.ParamTab/DeleteTextBox.xaml.cs:10`）。
2. **本仓现状**：目标类 `controls/SunEyeVision.XmlUi/Apps.XmlUI.ParamTab/DeleteTextBox.xaml.cs:10` 存在（继承 `SevTextBox`），但**无 `IsOnFocused` 依赖属性**（全仓 grep 仅 `controls/SunEyeVision.Frontend.Controls/Frontend.Controls/DeleteTextBox.xaml.cs:28,90` 另有同名属性，属不同类，禁替）；其基类 `controls/SunEyeVision.PcUi.App/Apps.PcUI.Controls/SevTextBox.cs:6` 也无该属性；原厂反编译同样未给出定义（疑在 HikTextBox 运行时程序集）。
3. **依赖闭包**：`IsOnFocused` DP（缺定义）、`input:Stylus.IsFlicksEnabled`、`OrderCommand`/`OrderSuccessed` 绑定、图片 `combo_ic_关联_*.png`、`Col_Theme`、`{x:Static SystemColors.InactiveSelectionHighlightBrushKey}`。
4. **落点与建议**：在 `controls/SunEyeVision.XmlUi/Apps.XmlUI.ParamTab/DeleteTextBox.xaml.cs` 按原厂 HikTextBox 语义补 `IsOnFocused` DP（需补原厂定义证据）后回迁 Style；或用户裁决改用 Frontend.Controls 版并接受差异。
5. **状态**：**需用户裁决降级**（缺原厂 DP 定义源，禁止用异类属性顶替）。

#### 卡片 20 · ProtocolInputParam → `DataAssembleModuleControl.ProtocolIn`
1. **原厂证据**：模板 `<F>/5e506a5c20567a30bedebe5f5c01bcc4cb6e0b0e557ed31ace986cdd35d94b74/paramusercontroldatatemplate.xaml:8-12`；类 `<L>/ModuleControls/DataAssembleModuleControl/DataAssembleModuleControl/ProtocolIn.xaml.cs:8,10`，XAML `:2`（53 行）；数据类 `Apps.XmlParser.ParamTab/ProtocolInputParam.cs:9`；BAML `<U>/.../52f3756cc351/DataAssembleModuleControl.protocolin.baml.baml:6`。
2. **本仓现状**：产品层缺控件类；`modules/Communication/DataAssembleModule/DataAssembleModuleAlgorithmTab.xml:125,135` 仅参数配置引用；无别名。
3. **依赖闭包**：模板键 `ProtocolInputParam_Item`、`ProtocolInputParam_Container`（仅存在于 `<L>/ModuleControls/DataAssembleModuleControl/datatemplate/paramusercontroldatatemplate.xaml`，本仓 FullCoverage 未迁）；`bool2VisibilityConverter`/`ButtonSelecter_sub`/`BaseImage_ButtonStyle`/`ScrollItemsControlStyle`（已覆盖）。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/DataAssembleModuleControl/`；开工序：ProtocolIn.xaml(.cs) → 两个子项模板键 → 主模板键。
5. **状态**：**需先迁依赖**（控件类 + 2 个子项键）。

#### 卡片 21 · ProtocolOutputParam → `DataAnalysisModuleControl.ProtocolOut`
1. **原厂证据**：模板 `<F>/a53e563619742620c9002a9b201e487544cc09ad3f5e7793fa09be90b72ef87b/paramusercontroldatatemplate.xaml:78-82`；类 `<L>/ModuleControls/DataAnalysisModuleControl/DataAnalysisModuleControl/ProtocolOut.xaml.cs:8,10`，XAML `:2`（91 行）；数据类 `.../ProtocolOutputParam.cs:11`；BAML `<U>/.../44619c52e8be/DataAnalysisModuleControl.protocolout.baml.baml:9`。
2. **本仓现状**：产品层缺；`tools/SunEyeVision.Tool.DataAnalysis/DataAnalysisModule.cs:198` 仅算法引用。
3. **依赖闭包**：`ProtocolOutputParam_Item`/`ProtocolOutputParam_Container`（原厂同 hash xaml，本仓缺）；`ParamsEventCommand`（原厂 UIHelper，本仓对应机制需核对）、`bool2VisibilityConverter`/`ListViewComboBoxStyle`/`VarBasicType`/`BaseImage_ButtonStyle`/`RecScrollViewer`；`Lang_*`。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/DataAnalysisModuleControl/`；与卡片 22/23 共用子项字典，可一批三卡。
5. **状态**：**需先迁依赖**（控件类 + 2 个子项键）。

#### 卡片 22 · ProtocolOutputParam_Byte → `DataAnalysisModuleControl.ProtocolOutByte`
1. **原厂证据**：模板 `<F>/a53e563619742620c9002a9b201e487544cc09ad3f5e7793fa09be90b72ef87b/paramusercontroldatatemplate.xaml:88-92`；类 `<L>/ModuleControls/DataAnalysisModuleControl/DataAnalysisModuleControl/ProtocolOutByte.xaml.cs:8,10`，XAML `:2`（111 行）；BAML `<U>/.../33399422cabc/DataAnalysisModuleControl.protocoloutbyte.baml.baml:10`。
2. **本仓现状**：产品层缺；无别名。
3. **依赖闭包**：`ProtocolOutputParam_Item`、`ProtocolOutputByteParam_Container`（本仓缺）；`IntegerBettween_Sub_DataAnaly`（本仓缺，需从原厂 DataAnalysisModuleControl 字典迁）、`SliderArrange`（HikPcUI.ListView 别名核对）、`ParamsEventCommand`；`bool2VisibilityConverter` 等已覆盖。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/DataAnalysisModuleControl/`；先迁 `IntegerBettween_Sub_DataAnaly` 与容器键。
5. **状态**：**需先迁依赖**（3 项前置）。

#### 卡片 23 · ProtocolOutputParam_Shell → `DataAnalysisModuleControl.ProtocolOutShell`
1. **原厂证据**：模板 `<F>/a53e563619742620c9002a9b201e487544cc09ad3f5e7793fa09be90b72ef87b/paramusercontroldatatemplate.xaml:83-87`；类 `<L>/ModuleControls/DataAnalysisModuleControl/DataAnalysisModuleControl/ProtocolOutShell.xaml.cs:8,10`，XAML `:2`（66 行）；BAML `<U>/.../878675fbab3d/DataAnalysisModuleControl.protocoloutshell.baml.baml:7`。
2. **本仓现状**：产品层缺；无别名。
3. **依赖闭包**：`ProtocolOutputParam_Shell_Item`、`ProtocolOutputParam_Shell_Container`（本仓缺）；`bool2VisibilityConverter`/`normalLabel`/`RecScrollViewer`（已覆盖）；无自定义子控件。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/DataAnalysisModuleControl/`；与卡片 21/22 一批。
5. **状态**：**需先迁依赖**（控件类 + 2 个子项键）。

#### 卡片 24 · ReadFileConfigData → `ReadFileModuleControl.ReadFilePanel`
1. **原厂证据**：模板 `<F>/c0be2112fad68d38266c354a982096d6622c67c021bdfb529038081117c7cdf6/paramusercontroldatatemplate.xaml:11-13`（local=ReadFileModuleControl）；类 `<L>/ModuleControls/ReadCalibFileModuControl/ReadFileModuleControl/ReadFilePanel.xaml.cs:6,8`，XAML `:2`（23 行）；BAML `<U>/.../2e8083a975be/ReadCalibFileModuControl.readfilepanel.baml.baml:7`。
2. **本仓现状**：产品层缺；`legacy/docs/07-工具逆向/progress.md:216` 仅为取证笔记；无别名。
3. **依赖闭包**：`UserTempConverter`（原厂 `<L>/.../PcUi/HikPcUI.ListView/UserTempConverter.cs`，本仓仅异程序集 `controls/SunEyeVision.Frontend.Controls/Frontend.Controls/UserTempConverter.cs`，需核对等价性/禁盲替）；`InputParamStyle`（XmlUi 已有）；无自定义子控件。
4. **落点与建议**：落 `controls/SunEyeVision.XmlUi/ModuleControls/ReadCalibFileModuControl/`；先确认 UserTempConverter 来源后再迁面板 + 键。
5. **状态**：**需先迁依赖**（converter 别名核对）。

---

## 汇总

- **可直接开工 9 项**：卡片 1（CalculatorPro）、4（DynamicCameraParamList）、6（EnumerationLxN，Hik 别名版）、10（MLClassifyData）、11（MarkFindConfigPanalData）、13（PathDrawingGuide）、14（ROISelecter_GroupControl）、15（ThresholdAreaList）、17（IntegerValueConvert）。
- **需先迁依赖 11 项**：卡片 2（ItemsConverter）、3（SliderArrange 核对）、5（SuperImageButton+2 converter）、7（SuperImageButton）、8（3 converter+DynamicResultView）、16（面板类+TriggerProcessItem）、20/21/22/23（控件类+子项模板键）、24（UserTempConverter 核对）。
- **需用户裁决 4 项**：卡片 9（LocalImageList，同名不等价）、12（ModelPanel，原厂无源码）、18（InverseBooleanConverter，同名异语义）、19（ParamTextBox，缺 IsOnFocused 定义源）。

### 建议“一个一个修”顺序（先易后难，按依赖拓扑）
1. 第一批（无前置，直接闭环）：17 → 1 → 6 → 11 → 13 → 15 → 14 → 10 → 4。
2. 第二批（共享前置件）：先迁 `SuperImageButton` + `BooleanConvert`/`BooleanToStringConvert` → 5、7；先迁 3 个 BoolTo*Converter + `DynamicResultView` → 8；先迁 `ItemsConverter` 原厂版 → 2；先迁 DataQueueModuleControl 版面板 + `TriggerProcessItem` → 3、16。
3. 第三批（通信协议族）：以卡片 20 为首，迁 `ProtocolIn` + 子项键；再 21 → 23 → 22（共用 DataAnalysisModuleControl 字典与 `IntegerBettween_Sub_DataAnaly`）。最后 24（converter 别名核对后）。
4. 第四批（用户裁决后再动）：18 → 9 → 19 → 12。裁决项为“是否允许降级/复用异类”，未签字不迁。

### 纠偏记录（相对 r1_delivery_report.md §二 C 类）
- `IntegerValueConvert`：报告称“原厂仅 XAML 引用、无源码”，实际 `<L>/ModuleControls/StringCompareModuleControl/Apps.XmlParser.ParamTab/IntegerValueConvert.cs:7` 有完整源码 → 改判“可直接迁”。
- `InverseBooleanConverter`：报告称“类本仓无”，实际 `framework/SunEyeVision.UIHelper/Apps.UIHelper.Converter/InverseBooleanConverter.cs:8` 有同名异语义类；原厂源在 `<L>/.../ImageAcquisitionModuleControl/Apps.XmlParser.ParamTab/InverseBooleanConverter.cs:7` → 改判“需裁决”。
- `LocalImageList`/`TriggerProcedureData`：报告未标注本仓已有 VMControls.WPF 同名类；经 diff 核实均不等价（CustomTabWidth 缺失 / 绑定字段与布局不同），保持禁替代。
- `EnumerationLxN`：模板源为 Hik 别名 `ImageCollectHikModuControl`（非 GlobalCameraModuleControl），三份同名类仅命名空间差异；已按 Hik 别名口径查全。
