# R1 第三批 5 项通信协议族控件迁移报告（2026-12-11）

## 结论

卡片 20-24 共 5 项全部完成：5 个控件 XAML/code-behind 按原厂反编译件逐控件照搬（仅命名中立化/程序集落点机械改名），5 个主 DataTemplate key 回迁到新字典并由主字典合并。受影响 `SunEyeVision.XmlUi` 编译 **0 错误**。未跑全量 slnx build，未 commit。

## 一、5 项逐项迁移记录

| 卡片 | 原厂证据（hash / `<L>` file:line） | 本仓落点 | 闭包/改名与核查 |
|---|---|---|---|
| 20 ProtocolInputParam | `<F>/5e506a5c20567a30bedebe5f5c01bcc4cb6e0b0e557ed31ace986cdd35d94b74/paramusercontroldatatemplate.xaml:8-12`；`<L>/ModuleControls/DataAssembleModuleControl/DataAssembleModuleControl/ProtocolIn.xaml:2-53`、`:xaml.cs:8,10`；`<U>/.../52f3756cc351/DataAssembleModuleControl.protocolin.baml.baml:6` | `controls/SunEyeVision.XmlUi/ModuleControls/DataAssembleModuleControl/ProtocolIn.xaml(:cs)` | 子项键 `ProtocolInputParam_Item`/`_Container` 随控件照搬；`Apps.Style→SunEyeVision.Style`、`Apps.XmlUI→SunEyeVision.XmlUi`；图片 pack URI 同步改名（Style 程序集 resources 已确认存在）；`ButtonSelecter_sub`/`BaseImage_ButtonStyle`/`ScrollItemsControlStyle` 本仓已有 |
| 21 ProtocolOutputParam | `<F>/a53e563619742620c9002a9b201e487544cc09ad3f5e7793fa09be90b72ef87b/paramusercontroldatatemplate.xaml:78-82`；`<L>/ModuleControls/DataAnalysisModuleControl/DataAnalysisModuleControl/ProtocolOut.xaml:2-91`、`:xaml.cs:8,10,30`；`<U>/.../44619c52e8be/DataAnalysisModuleControl.protocolout.baml.baml:9` | `.../ModuleControls/DataAnalysisModuleControl/ProtocolOut.xaml(:cs)` | 子项键 `ProtocolOutputParam_Item`/`_Container`、`VarBasicType`、`normalLabel` 随控件照搬；`Apps.UIHelper.Extern→SunEyeVision.UIHelper.Extern`（`ParamsEventCommand` 本仓 `framework/SunEyeVision.UIHelper/Apps.UIHelper.Extern/ParamsEventCommand.cs` 同源）；`System.Windows.Interactivity→http://schemas.microsoft.com/xaml/behaviors`；`Lang:ResourceBinding` 落 `SunEyeVision.Localization`（同源） |
| 23 ProtocolOutputParam_Shell | `<F>/a53e5636...:83-87`；`<L>/.../DataAnalysisModuleControl/ProtocolOutShell.xaml:2-66`、`:xaml.cs:8,10`；`<U>/.../878675fbab3d/DataAnalysisModuleControl.protocoloutshell.baml.baml:7` | `.../ModuleControls/DataAnalysisModuleControl/ProtocolOutShell.xaml(:cs)` | 子项键 `ProtocolOutputParam_Shell_Item`/`_Container` 随控件照搬；仅 `Lang`/资源字典路径改名，无自定义子控件依赖 |
| 22 ProtocolOutputParam_Byte | `<F>/a53e5636...:88-92`；`<L>/.../DataAnalysisModuleControl/ProtocolOutByte.xaml:2-111`、`:xaml.cs:8,10,30`；`<U>/.../33399422cabc/DataAnalysisModuleControl.protocoloutbyte.baml.baml:10` | `.../ModuleControls/DataAnalysisModuleControl/ProtocolOutByte.xaml(:cs)` | `IntegerBettween_Sub_DataAnaly`、`ProtocolOutputByteParam_Container`、`ProtocolOutputParam_Item`、`VarBasicType` 随控件照搬；`PCListView:SliderArrange` 指向 `SunEyeVision.PcUi.ListView`（本仓主字典 `paramusercontroldatatemplate.xaml:675` 已有同源 `IntegerBettween_Sub` 写法，属性 `SliderType/IsNeedCheckExtremumByXML/MinimumLeft/...` 一致）；`OnStartValueChange/OnEndValueChange` 改 `i:InvokeCommandAction` |
| 24 ReadFileConfigData | `<F>/c0be2112fad68d38266c354a982096d6622c67c021bdfb529038081117c7cdf6/paramusercontroldatatemplate.xaml:11-13`；`<L>/ModuleControls/ReadCalibFileModuControl/ReadFileModuleControl/ReadFilePanel.xaml:2-23`、`:xaml.cs:6`；`<U>/.../2e8083a975be/ReadCalibFileModuControl.readfilepanel.baml.baml:7` | `.../ModuleControls/ReadCalibFileModuControl/ReadFilePanel.xaml(:cs)` | `UserTempConverter` 别名已核查（见下节），复用本仓同源 `SunEyeVision.XmlUi.UserTempConverter`；`InputParamStyle` 随控件照搬；XAML 内三个 xmlns 由 `assembly=Apps.XmlUI/ReadCalibFileModuControl` 改为本仓同程序集省略 assembly 写法（首次编译 MC3074，修正后 0 错误） |

## 二、UserTempConverter 别名核查结论（卡片 24）

**结论：原厂 `ReadFilePanel.xaml:8` 的 `<local:UserTempConverter>` 属于 `Apps.XmlUI` 命名空间（模板字典查找 DataTemplate），不是卡片文字所记 `HikPcUI.ListView` 版；本仓 `controls/SunEyeVision.XmlUi/Apps.XmlUI/UserTempConverter.cs`（namespace `SunEyeVision.XmlUi`）与原厂 `Apps.XmlUI` 版同源等价，直接复用，未新迁、未盲替。**

- 原厂 `<L>/decompiled/XmlUi/Apps.XmlUI/UserTempConverter.cs:8-41`：namespace `Apps.XmlUI`，`Convert` 按 `DisplayType` 在 `ParamUserControlDataTemplate.xaml` 查 `DataTemplate`，未命中回 `Default`；`ExternAssembly` 静态表；与 ReadFilePanel 的 `local=clr-namespace:Apps.XmlUI` 完全对应。
- 卡片文字所指 `<L>/decompiled/PcUi/HikPcUI.ListView/UserTempConverter.cs:5-24`：namespace `HikPcUI.ListView`，`Convert` 为 `((double)value).ToString("F3")`，`ConvertBack` 为 `Convert.ToDouble`——语义完全不同，不可替代。
- 本仓 `controls/SunEyeVision.Frontend.Controls/Frontend.Controls/UserTempConverter.cs:6-37`：同类模板查找但字典指向 `UtilityStyles/AppXmlUI/ParamUserControlDataTemplate.xaml`（另一程序集），非 ReadFilePanel 原厂落点，未采用。
- 本仓 `controls/SunEyeVision.PcUi/SevPcUI.ListView/UserTempConverter.cs:5-24`：F3 格式化版（HikPcUI.ListView 别名），不等价，未采用。

四路径取证：① 统一库 `E:/逆向证据库/analysis/decompiled`：`Apps.XmlUI/Apps.XmlUI/UserTempConverter.cs`（模板查找版）、`VM.PcUI/HikPcUI.ListView/UserTempConverter.cs`（F3 版）均命中；② 本机 `C:\Program Files\VisionMaster4.4.0\`：`find -iname '*UserTempConverter*'` 0 命中（无同名源码文件）；③ 本仓 `.testdata/rea`：`find -iname '*UserTempConverter*'` 0 命中；④ 本仓 Hik*/Vm* 别名全量 grep：上述 3 个同名类全部命中。结论不属三库零命中，无需附零命中裁决。

## 三、key 差集前后

- 迁移前（同口径 `.tmp/r1_analyze.py`，原厂 456 / 本仓 458）：差集 **27**，含本批 5 key（ProtocolInputParam、ProtocolOutputParam、ProtocolOutputParam_Byte、ProtocolOutputParam_Shell、ReadFileConfigData）。
- 迁移后（原厂 456 / 本仓 463）：差集 **22**，本批 5 key 全部消除；剩余 22 属第二/四批或伪 key（`{x:Type xmlUi:LeftRightControl}`）。
- md 卡片基线口径为迁移前 26（第一批后）；按该口径本批后为 21。脚本口径与 md 基线相差的 6 项因 `ROISelecter_GroupControl`（已落 DynObj 字典但脚本只统计 styles）等统计口径差异，非本批改动。

## 四、受影响项目编译

- `dotnet build controls/SunEyeVision.XmlUi/SunEyeVision.XmlUi.csproj -c Debug --no-restore`：**0 错误**（首次 1 错误为 ReadFilePanel 同程序集 xmlns 写法，已修；日志 `.tmp/r1_batch3_build1.log`、`.tmp/r1_batch3_build2.log`）。
- 未改 `SunEyeVision.DynamicObjectConfigControl`（本批 5 key 全落 XmlUi styles），未跑全量 slnx build，未 commit。

## 五、遗留项与边界

- 5 个原厂参数数据类（`Apps.XmlParser.ParamTab` 下 ProtocolInputParam、ProtocolOutputParam、ProtocolOutputParam_Byte、ProtocolOutputParam_Shell、ReadFileConfigData）本仓 `framework/`+`controls/` 全量 grep `class <名>` 均 0 命中，属运行期参数数据模型；因本批边界禁改 `framework/**`，未迁，需主 agent 决策是否另开任务落 `framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/`。
- 仅改：XmlUi `ModuleControls/{DataAssembleModuleControl,DataAnalysisModuleControl,ReadCalibFileModuControl}/**（10 文件）` + `styles/ParamTemplates.R1Batch3.xaml`（新建）+ `styles/paramusercontroldatatemplate.xaml`（合并一行）。未碰第二批边界目录、framework/host/tools/docs 正文。
