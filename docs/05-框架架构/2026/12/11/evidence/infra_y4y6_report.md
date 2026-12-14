# Y4 基础设施补证 + Y6 off-by-one 修复报告

日期：2026-12-11｜执行范围：framework 基础设施（只取证）+ Y6 合法上界（改码）。

## A. Y4 三分结论表

### A.0 取证口径与目录清单（每项结论均以此为准）

| 层级 | 目录 | 源码文件数 | 说明 |
|---|---|---:|---|
| ① 统一库 | `E:/逆向证据库/analysis/decompiled/` | 2711 | 26 子集，优先 |
| ② 主线 | `.testdata/rea/` | 1098 | 次级 |
| ③ 文档反编译 | `docs/07-工具逆向/decompiled/` | 1193 | 次级 |
| 本仓 | AppInterface 43 / Framework.Container 258 / Util 114 / Utility 83 / Data 125（.cs，非 obj） | 623 | 被审对象 |

检索方法：逐文件抽取 `class/interface/struct/enum/delegate NAME` 声明（跳过注释），按 `NAME` 在三库做同名声明精确匹配；命中后再逐对核对命名空间、成员函数与正文。扫描明细：`.tmp/y4_type_scan.json`。

### A.1 ① 找到原厂对应件 → 可转绿*（16 件）

| 本仓类型 | 本仓声明 | 原厂/原库对应件 | 同源证据 |
|---|---|---|---|
| `Util/ByteUtil` | `framework/SunEyeVision.Util/Sev.Util/ByteUtil.cs:8` | `DOC:docs/07-工具逆向/decompiled/FrontendUIDesign/FrontendUI.Design.Extension/ByteUtil.cs:8` | 4 个同名方法（GetBytes/GetBytesWithLen/GetStringFromByte/Nums2bytes） |
| `Util/StringUtil` | `framework/SunEyeVision.Util/Sev.Util/StringUtil.cs:10` | `U26:E:/逆向证据库/analysis/decompiled/VM.PlatformSDKCS.Audit/VM.PlatformSDKCS/StringUtil.cs:8` | UTF8GetFixLenBytes/UTF8GetString/UTF8GetBytesPadZero 三处同名实现；原厂 :42/:60 |
| `Utility/DependencyPropertyExtensions` | `framework/SunEyeVision.Utility/Sev.Utility/DependencyPropertyExtensions.cs:7` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.Commom/DependencyPropertyExtensions.cs:7` | GetDependencyProperty 扩展实现逐行同源 |
| `Utility/IPAddrConvert` | `framework/SunEyeVision.Utility/Sev.Utility/IPAddrConvert.cs:5` | `U26:E:/逆向证据库/analysis/decompiled/VM.PlatformSDKCS.Audit/VM.PlatformSDKCS/IPAddrConvert.cs:5` | IntToString/StringToInt 两方法逐行同源 |
| `Utility/MemoryHelper` | `framework/SunEyeVision.Utility/Sev.Utility/MemoryHelper.cs:8` | `U26:E:/逆向证据库/analysis/decompiled/VM.PlatformSDKCS.Audit/VM.PlatformSDKCS/MemoryHelper.cs:10` | MapAccess 枚举值 1/2/4/31 与 9 个方法同名 |
| `Utility/MemoryNativeMethods` | `framework/SunEyeVision.Utility/Sev.Utility/MemoryNativeMethods.cs:6` | `U26:E:/逆向证据库/analysis/decompiled/VM.PlatformSDKCS.Audit/VM.PlatformSDKCS/MemoryNativeMethods.cs:6` | CreateFile/CreateFileMapping/MapViewOfFile 等 P/Invoke 同名 |
| `Data/AttachBinding` | `framework/SunEyeVision.Data/Apps.Data.Common/AttachBinding.cs:9` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.Commom/AttachBinding.cs:9` | AttachedProperty 注册与 GetFieldByName/SetBindingString 同源；仅 Length==2 与 >1 之差 |
| `Data/DependencyPropertyExtensions` | `framework/SunEyeVision.Data/Apps.Data.Common/DependencyPropertyExtensions.cs:7` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.Commom/DependencyPropertyExtensions.cs:7` | GetDependencyProperty 扩展实现逐行同源 |
| `Data/IndexConverter` | `framework/SunEyeVision.Data/Apps.Data.Common/IndexConverter.cs:8` | `U26:E:/逆向证据库/analysis/decompiled/Apps.XmlUI/Apps.XmlUI.ParamTabControl/IndexConverter.cs:7` | IMultiValueConverter 的 Convert(object[]...) 实现同源（Apps.XmlUI 件） |
| `Data/NegateConverter` | `framework/SunEyeVision.Data/Apps.Data.Common/NegateConverter.cs:7` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.Commom/NegateConverter.cs:7` | Convert/ConvertBack 逐行同源 |
| `Data/NegateDoubleConverter` | `framework/SunEyeVision.Data/Apps.Data.Common/NegateDoubleConverter.cs:7` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.Commom/NegateDoubleConverter.cs:7` | Convert/ConvertBack 逐行同源 |
| `Data/NegateThicknessConverter` | `framework/SunEyeVision.Data/Apps.Data.Common/NegateThicknessConverter.cs:8` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.Commom/NegateThicknessConverter.cs:8` | Convert/ConvertBack 逐行同源 |
| `Data/Thickness2DoubleConverter` | `framework/SunEyeVision.Data/Apps.Data.Common/Thickness2DoubleConverter.cs:8` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.Commom/Thickness2DoubleConverter.cs:8` | Convert/ConvertBack 逐行同源 |
| `Data/ResourceBinding` | `framework/SunEyeVision.Data/Apps.Data/ResourceBinding.cs:10` | `DOC:docs/07-工具逆向/decompiled/FrontendUIDesign/FrontendUI.Design.Helper/ResourceBinding.cs:11` | MarkupExtension + 内嵌 HelperConverter 逐行同源 |
| `Data/NotifyPropertyChangedBase` | `framework/SunEyeVision.Data/Apps.Data/NotifyPropertyChangedBase.cs:7` | `DOC:docs/07-工具逆向/decompiled/Managed/VM.CommonData.Project/VM.CommonData/NotifyPropertyChangedBase.cs:5` | PropertyChanged 事件与 OnPropertyChanged 同源；本仓多 SetProperty |
| `Data/IMVS_PATMATCH_POINT_INFO`（嵌套 struct） | `framework/SunEyeVision.Data/Apps.Data.Common/ImageSaveHelper.cs:20` | `U26:E:/逆向证据库/analysis/decompiled/iMVS-6000PlatformSDKCS.PublicAudit/iMVS_6000PlatformSDKCS/ImvsSdkPFDefine.cs:2189`；`U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.ImageView/IMVS_PATMATCH_POINT_INFO.cs:3` | 四字段同名，原厂 `fMatchOutlineX/Y/Score`、`iMatchOutlineIndex` 去前缀改名 |

> `*`：仅表示“同名同源证据成立，可申请转绿”，不等于发言权裁决；仍需主对话按 Y4 裁决口径确认。

### A.2 ② 非原厂缺件 → 放行（2 组，301 个 .cs）

| 组 | 数量 | 证据 | 结论 |
|---|---:|---|---|
| `framework/SunEyeVision.Framework.Container/**` Unity IoC 容器移植 | 258 文件 / 279 唯一声明 | `framework/SunEyeVision.Framework.Container/Sev.Framework.Container/UnityContainer.cs:13-25` 连续 `SunEyeVision.Framework.Container.*` 子命名空间，`:33` 声明 `UnityContainer : IUnityContainer, IDisposable`（Unity IoC 移植）；三库零同名声明（10 处同名如 `Node/Entry/Resources/ReflectionHelper` 均属 Newtonsoft.Json / VM.Controls 无关件） | 第三方移植，**非原厂迁移缺件**，放行 |
| `framework/SunEyeVision.AppInterface/Apps.Interface/**` 产品接口层 | 43 文件 / 40 唯一声明（如 `IAccessMode.cs:3`、`ISelectable.cs:3`、`IGetResultValue.cs:5`） | 三库 `interface I…` 声明零命中；命名空间 `SunEyeVision.AppInterface`（例 `IAccessMode.cs:1`），原厂承担者不存在 | 本产品抽象层新增（**推断**，非原厂件）→ 放行；如要求“已证实”级别仍需人工裁决 |

### A.3 ③ 证据不足 → 标黄（逐项，含查过的目录）

下列每项均已按 A.0 三目录做同名声明检索且零命中（或仅同名巧合、正文不同源）。“本产品新增”无法从正证据证实，按判定口径标黄。

| 组 | 类型 | 本仓声明 | 备注 |
|---|---|---|---|
| `AppInterface` | `IAccessMode` | `framework/SunEyeVision.AppInterface/Apps.Interface/IAccessMode.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `ICanTriggerExecute` | `framework/SunEyeVision.AppInterface/Apps.Interface/ICanTriggerExecute.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IContainerRun` | `framework/SunEyeVision.AppInterface/Apps.Interface/IContainerRun.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `ICustomFilter` | `framework/SunEyeVision.AppInterface/Apps.Interface/ICustomFilter.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IDelete` | `framework/SunEyeVision.AppInterface/Apps.Interface/IDelete.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IDisplayObject` | `framework/SunEyeVision.AppInterface/Apps.Interface/IDisplayObject.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IDisplayObjectList` | `framework/SunEyeVision.AppInterface/Apps.Interface/IDisplayObjectList.cs:12` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IDynamicItemOfGroup` | `framework/SunEyeVision.AppInterface/Apps.Interface/IDynamicItemOfGroup.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IDynamicParamSetting` | `framework/SunEyeVision.AppInterface/Apps.Interface/IDynamicParamSetting.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IFeature` | `framework/SunEyeVision.AppInterface/Apps.Interface/IFeature.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IFilter` | `framework/SunEyeVision.AppInterface/Apps.Interface/IFilter.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IFixSize` | `framework/SunEyeVision.AppInterface/Apps.Interface/IFixSize.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IGetDataPath` | `framework/SunEyeVision.AppInterface/Apps.Interface/IGetDataPath.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IGetProcessID` | `framework/SunEyeVision.AppInterface/Apps.Interface/IGetProcessID.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IGetResultValue` | `framework/SunEyeVision.AppInterface/Apps.Interface/IGetResultValue.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IImageBox` | `framework/SunEyeVision.AppInterface/Apps.Interface/IImageBox.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IIsVisible` | `framework/SunEyeVision.AppInterface/Apps.Interface/IIsVisible.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IItemsRoot` | `framework/SunEyeVision.AppInterface/Apps.Interface/IItemsRoot.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `INameValueRoot` | `framework/SunEyeVision.AppInterface/Apps.Interface/INameValueRoot.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IObjectCollection` | `framework/SunEyeVision.AppInterface/Apps.Interface/IObjectCollection.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IOpenParamsWindow` | `framework/SunEyeVision.AppInterface/Apps.Interface/IOpenParamsWindow.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IOwner` | `framework/SunEyeVision.AppInterface/Apps.Interface/IOwner.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IParamItem` | `framework/SunEyeVision.AppInterface/Apps.Interface/IParamItem.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IProgressBar` | `framework/SunEyeVision.AppInterface/Apps.Interface/IProgressBar.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IPropertyChanged` | `framework/SunEyeVision.AppInterface/Apps.Interface/IPropertyChanged.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IRect` | `framework/SunEyeVision.AppInterface/Apps.Interface/IRect.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IReset` | `framework/SunEyeVision.AppInterface/Apps.Interface/IReset.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IRoot` | `framework/SunEyeVision.AppInterface/Apps.Interface/IRoot.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IRunCommand` | `framework/SunEyeVision.AppInterface/Apps.Interface/IRunCommand.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IRunService` | `framework/SunEyeVision.AppInterface/Apps.Interface/IRunService.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `ISaveNode` | `framework/SunEyeVision.AppInterface/Apps.Interface/ISaveNode.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `ISelectable` | `framework/SunEyeVision.AppInterface/Apps.Interface/ISelectable.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `ISpecialParam` | `framework/SunEyeVision.AppInterface/Apps.Interface/ISpecialParam.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IStandValue` | `framework/SunEyeVision.AppInterface/Apps.Interface/IStandValue.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `ITag` | `framework/SunEyeVision.AppInterface/Apps.Interface/ITag.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IValueType` | `framework/SunEyeVision.AppInterface/Apps.Interface/IValueType.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IValve` | `framework/SunEyeVision.AppInterface/Apps.Interface/IValve.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `IValveTrigger` | `framework/SunEyeVision.AppInterface/Apps.Interface/IValveTrigger.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `AppInterface` | `NodePathType` | `framework/SunEyeVision.AppInterface/Apps.Interface/NodePathType.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `APIConstants` | `framework/SunEyeVision.Util/Sev.Util/APIConstants.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `APIErrors` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/APIErrors.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ASCII` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/ASCII.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ActivatorWrap` | `framework/SunEyeVision.Util/Sev.Util/ActivatorWrap.cs:11` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `AesCryptHelper` | `framework/SunEyeVision.Util/Sev.Util.Security/AesCryptHelper.cs:9` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `AppEvents` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/AppEvents.cs:11` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `AppEvents_Event` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/AppEvents_Event.cs:10` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `Application` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/Application.cs:11` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ApplicationException` | `framework/SunEyeVision.Util/Sev.Util.Exeptions/ApplicationException.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `BasicPortSettings` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/BasicPortSettings.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `BaudRates` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/BaudRates.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `BinSerializer` | `framework/SunEyeVision.Util/Sev.Util.Serialize/BinSerializer.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `BitUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/BitUserType.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `BracketBitUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes.BracketUserTypes/BracketBitUserType.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `BracketIntUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes.BracketUserTypes/BracketIntUserType.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `BracketLongUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes.BracketUserTypes/BracketLongUserType.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `BracketUIntUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes.BracketUserTypes/BracketUIntUserType.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `BracketULongUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes.BracketUserTypes/BracketULongUserType.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ByteUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/ByteUserType.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `CommErrorFlags` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/CommErrorFlags.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `CommEscapes` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/CommEscapes.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `CommEventFlags` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/CommEventFlags.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `CommModemStatusFlags` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/CommModemStatusFlags.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `CommStat` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/CommStat.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `CommTimeouts` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/CommTimeouts.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `CompressUtil` | `framework/SunEyeVision.Util/Sev.Util.Compress/CompressUtil.cs:10` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `CryptForm` | `framework/SunEyeVision.Util/Sev.Util.Security.UI/CryptForm.cs:11` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `DCB` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/DCB.cs:9` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `DTRControlFlows` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/DTRControlFlows.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `DataBits` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/DataBits.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `DataConverter` | `framework/SunEyeVision.Util/Sev.Util.Converter/DataConverter.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `DataExportUtil` | `framework/SunEyeVision.Util/Sev.Util/DataExportUtil.cs:9` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `DateUtil` | `framework/SunEyeVision.Util/Sev.Util/DateUtil.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `DetailedPortSettings` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/DetailedPortSettings.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `DtrControlFlags` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/DCB.cs:11` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ErrorException` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/ErrorException.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `EventFlags` | `framework/SunEyeVision.Util/Sev.Util/EventFlags.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ExitWindows` | `framework/SunEyeVision.Util/Sev.Util/ExitWindows.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ExpEvaluator` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/ExpEvaluator.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ExpParser` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/ExpParser.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ExpTreeNode` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/ExpTreeNode.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `FileUtil` | `framework/SunEyeVision.Util/Sev.Util.FileUtils/FileUtil.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `FillDirection` | `framework/SunEyeVision.Util/Sev.Util/GradientFill.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `FloatUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/FloatUserType.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `FuncSortType` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/MatlabFunc.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `GRADIENT_RECT` | `framework/SunEyeVision.Util/Sev.Util/Win32Helper.cs:39` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `GradientFill` | `framework/SunEyeVision.Util/Sev.Util/GradientFill.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `GradientFilledButton` | `framework/SunEyeVision.Util/Sev.Util/GradientFilledButton.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `Handshake` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/Handshake.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `HandshakeCtsRts` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/HandshakeCtsRts.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `HandshakeDsrDtr` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/HandshakeDsrDtr.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `HandshakeNone` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/HandshakeNone.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `HandshakeXonXoff` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/HandshakeXonXoff.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `IDataConvertable` | `framework/SunEyeVision.Util/Sev.Util.Converter/IDataConvertable.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `IEncrypt` | `framework/SunEyeVision.Util/Sev.Util.Security/IEncrypt.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `INaming` | `framework/SunEyeVision.Util/Sev.Util.Interfaces/INaming.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `IOperatorImp` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/IOperatorImp.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `IParser` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/IParser.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `IXmlEncrypt` | `framework/SunEyeVision.Util/Sev.Util.Security/IXmlEncrypt.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `Image` | `framework/SunEyeVision.Util/Sev.Util/WindowsController.cs:12` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ImageUtil` | `framework/SunEyeVision.Util/SevUtil.Util/ImageUtil.cs:14` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `IntUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/IntUserType.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `LUID` | `framework/SunEyeVision.Util/Sev.Util/LUID.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `LUID_AND_ATTRIBUTES` | `framework/SunEyeVision.Util/Sev.Util/LUID_AND_ATTRIBUTES.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ListUtil` | `framework/SunEyeVision.Util/Sev.Util/ListUtil.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `LogicSevMatrix` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/LogicSevMatrix.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `LogicSevVector` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/LogicSevVector.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `LongUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/LongUserType.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `MSG` | `framework/SunEyeVision.Util/Sev.Util/MSG.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `MathTool` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/MathTool.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `MatlabFunc` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/MatlabFunc.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `Matrix` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/MathTool.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `MatrixException` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/MatrixException.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `NodeType` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/ExpTreeNode.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `OVERLAPPED` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/OVERLAPPED.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `POINTAPI` | `framework/SunEyeVision.Util/Sev.Util/POINTAPI.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `Parity` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/Parity.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `PlatformException` | `framework/SunEyeVision.Util/Sev.Util.Exeptions/PlatformException.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `PrivilegeException` | `framework/SunEyeVision.Util/Sev.Util/PrivilegeException.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `RTSControlFlows` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/RTSControlFlows.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `Range` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/Range.cs:12` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ReflectionExplore` | `framework/SunEyeVision.Util/Sev.Util.Reflection/ReflectionExplore.cs:9` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ReflectionHelper` | `framework/SunEyeVision.Util/Sev.Util.Reflection/ReflectionHelper.cs:9` | 同名但为 VM.Controls 内部 DEBUG 校验器（U26/VM.Controls/VM.Controls.Core.Utilities/ReflectionHelper.cs:9），正文不同源 |
| `Util` | `ReleaseHelper` | `framework/SunEyeVision.Util/SevUtil.Release/ReleaseHelper.cs:10` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `RestartOptions` | `framework/SunEyeVision.Util/Sev.Util/RestartOptions.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `RsaCryptHelper` | `framework/SunEyeVision.Util/Sev.Util.Security/RsaCryptHelper.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `RtsControlFlags` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/DCB.cs:18` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `SerializationUnit` | `framework/SunEyeVision.Util/Sev.Util.Model/SerializationUnit.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `SevException` | `framework/SunEyeVision.Util/Sev.Util.Exeptions/SevException.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `SevMatrix` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/SevMatrix.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `SevVector` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/SevVector.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ShutdownReason` | `framework/SunEyeVision.Util/Sev.Util/ShutdownReason.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `StopBits` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/StopBits.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `StringParser` | `framework/SunEyeVision.Util/Sev.Util/StringParser.cs:7` | 同名但为 VM.CodeBuild 字符串标签解析（DOC/CodeBuild/VM.CodeBuild/StringParser.cs:11），正文不同源 |
| `Util` | `StringUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/StringUserType.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `Sundry` | `framework/SunEyeVision.Util/Sev.Util/Sundry.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `SyncWaitor` | `framework/SunEyeVision.Util/Sev.Util/SyncWaitor.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `SystemTime` | `framework/SunEyeVision.Util/Sev.Util/SystemTime.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `TOKEN_PRIVILEGES` | `framework/SunEyeVision.Util/Sev.Util/TOKEN_PRIVILEGES.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `TRIVERTEX` | `framework/SunEyeVision.Util/Sev.Util/Win32Helper.cs:9` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `Token` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/Token.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `TreeStack` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/TreeStack.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `UIntUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/UIntUserType.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ULongUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/ULongUserType.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `UnReverseDataConverter` | `framework/SunEyeVision.Util/Sev.Util.Converter/UnReverseDataConverter.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `UserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/UserType.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ValidateUtil` | `framework/SunEyeVision.Util/Sev.Util/ValidateUtil.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `VectorType` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/VectorType.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `Win32Helper` | `framework/SunEyeVision.Util/Sev.Util/Win32Helper.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `WinApi` | `framework/SunEyeVision.Util/Sev.Util/WinApi.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `WinApiWrapper` | `framework/SunEyeVision.Util/Sev.Util/WinApiWrapper.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `WindowsController` | `framework/SunEyeVision.Util/Sev.Util/WindowsController.cs:10` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `Workbook` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/Workbook.cs:11` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `WorkbookEvents` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/WorkbookEvents.cs:11` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `WorkbookEvents_Event` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/WorkbookEvents_Event.cs:10` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `Workbooks` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/Workbooks.cs:13` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `XmlUtil3D` | `framework/SunEyeVision.Util/SevUtil.Util/XmlUtil3D.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `_Application` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/_Application.cs:12` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `_Workbook` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/_Workbook.cs:10` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `commFlags` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/CommStat.cs:11` | 三库零同名声明；见 A.0 目录清单 |
| `Util` | `ctrlBit` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/DCB.cs:27` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `AppVersionInfo` | `framework/SunEyeVision.Utility/Sev.Utility/AppVersionInfo.cs:13` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `ApplicationDispatcherInvoker` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance.Wpf/ApplicationDispatcherInvoker.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `ApplicationInstanceAlreadyExistsException` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/ApplicationInstanceAlreadyExistsException.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `ArgumentsDeliveryStrategy` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/ArgumentsDeliveryStrategy.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `Base64Helper` | `framework/SunEyeVision.Utility/Sev.Utility/Base64Helper.cs:9` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `BindingHelper` | `framework/SunEyeVision.Utility/Sev.Utility/BindingHelper.cs:6` | 同名但方法名为 BindingPath（U26/VM.PcUI/HikPcUI.Controls/BindingHelper.cs:6），正文不同源 |
| `Utility` | `BrowserUtil` | `framework/SunEyeVision.Utility/Sev.Utility/BrowserUtil.cs:12` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `CallToPostExecute` | `framework/SunEyeVision.Utility/Sev.Utility/CallToPostExecute.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `CallerThreadContext` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/CallerThreadContext.cs:13` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `CanceledWorkItemsGroup` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/CanceledWorkItemsGroup.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `CheckAdditionManager` | `framework/SunEyeVision.Utility/Sev.Utility/CheckAdditionManager.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `ChoiceIndex` | `framework/SunEyeVision.Utility/Sev.Utility/SmartThreadPool.cs:14` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `CommonHelper` | `framework/SunEyeVision.Utility/Sev.Utility/CommonHelper.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `CompanionProcessLauncher` | `framework/SunEyeVision.Utility/Sev.Utility/CompanionProcessLauncher.cs:12` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `ConfigurationHelper` | `framework/SunEyeVision.Utility/Sev.Utility/ConfigurationHelper.cs:14` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `CreatModel` | `framework/SunEyeVision.Utility/Sev.Utility/CreatModel.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `CurrentPathHelper` | `framework/SunEyeVision.Utility/Sev.Utility.SingleInstance/CurrentPathHelper.cs:12` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `DelegateCommand` | `framework/SunEyeVision.Utility/Sev.Utility/DelegateCommand.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `DeliveryStrategyFactory` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/DeliveryStrategyFactory.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `EventWaitHandleFactory` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/EventWaitHandleFactory.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `IArgumentsHandlerInvoker` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/IArgumentsHandlerInvoker.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `IHasWorkItemPriority` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/IHasWorkItemPriority.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `IInternalWaitableResult` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/IInternalWaitableResult.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `IInternalWorkItemResult` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/IInternalWorkItemResult.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `IPCRemoteService` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance.Remoting/RemotingStrategy.cs:15` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `ISTPInstancePerformanceCounters` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/ISTPInstancePerformanceCounters.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `ISTPPerformanceCountersReader` | `framework/SunEyeVision.Utility/Sev.Utility/ISTPPerformanceCountersReader.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `IWaitableResult` | `framework/SunEyeVision.Utility/Sev.Utility/IWaitableResult.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `IWorkItemResult` | `framework/SunEyeVision.Utility/Sev.Utility/IWorkItemResult.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `IWorkItemsGroup` | `framework/SunEyeVision.Utility/Sev.Utility/IWorkItemsGroup.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `InstanceNotificationOption` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/InstanceNotificationOption.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `LocalSTPInstancePerformanceCounters` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/LocalSTPInstancePerformanceCounters.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `MapAccess` | `framework/SunEyeVision.Utility/Sev.Utility/MemoryHelper.cs:10` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `MiniDumpExceptionInformation` | `framework/SunEyeVision.Utility/Sev.Utility/MiniDumpUtil.cs:10` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `MiniDumpType` | `framework/SunEyeVision.Utility/Sev.Utility/MiniDumpType.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `MiniDumpUtil` | `framework/SunEyeVision.Utility/Sev.Utility/MiniDumpUtil.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `MulticastIP` | `framework/SunEyeVision.Utility/Sev.Utility/MulticastIP.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `NullSTPInstancePerformanceCounters` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/NullSTPInstancePerformanceCounters.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `PipeArgumentsDeliveryStrategy` | `framework/SunEyeVision.Utility/Sev.Utility.SingleInstance/PipeDeliveryStrategy.cs:16` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `PipeDeliveryStrategyFactory` | `framework/SunEyeVision.Utility/Sev.Utility.SingleInstance/PipeDeliveryStrategy.cs:110` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `PriorityQueue` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/PriorityQueue.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `PriorityQueueEnumerator` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/PriorityQueue.cs:9` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `QueueRejectedException` | `framework/SunEyeVision.Utility/Sev.Utility/QueueRejectedException.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `ReleaseHelper` | `framework/SunEyeVision.Utility/Sev.Utility/ReleaseHelper.cs:11` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `RemoteOperate` | `framework/SunEyeVision.Utility/Sev.Utility.SingleInstance/RemoteOperate.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `RemotingStrategy` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance.Remoting/RemotingStrategy.cs:13` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `RemotingStrategyFactory` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance.Remoting/RemotingStrategyFactory.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `ResourceHelper` | `framework/SunEyeVision.Utility/Sev.Utility/ResourceHelper.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `STPEventWaitHandle` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/STPEventWaitHandle.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `STPInstanceNullPerformanceCounter` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/STPInstanceNullPerformanceCounter.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `STPInstancePerformanceCounter` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/STPInstancePerformanceCounter.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `STPInstancePerformanceCounters` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/STPInstancePerformanceCounters.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `STPPerformanceCounter` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/STPPerformanceCounter.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `STPPerformanceCounterType` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/STPPerformanceCounterType.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `STPPerformanceCounters` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/STPPerformanceCounters.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `STPStartInfo` | `framework/SunEyeVision.Utility/Sev.Utility/STPStartInfo.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `SerializationHelper` | `framework/SunEyeVision.Utility/Sev.Utility/SerializationHelper.cs:10` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `SingleInstanceManager` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/SingleInstanceManager.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `SingleInstanceManagerSetup` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/SingleInstanceManagerSetup.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `SmartThreadPool` | `framework/SunEyeVision.Utility/Sev.Utility/SmartThreadPool.cs:12` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `Stopwatch` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/Stopwatch.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `SynchronizedDictionary` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/SynchronizedDictionary.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `TerminationOption` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/TerminationOption.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `ThreadEntry` | `framework/SunEyeVision.Utility/Sev.Utility/SmartThreadPool.cs:19` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `ThreadPoolInvoker` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/ThreadPoolInvoker.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `ThreadService` | `framework/SunEyeVision.Utility/Sev.Utility/ThreadService.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WIGStartInfo` | `framework/SunEyeVision.Utility/Sev.Utility/WIGStartInfo.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WaiterEntry` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItemsQueue.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WorkItem` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItem.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WorkItemCancelException` | `framework/SunEyeVision.Utility/Sev.Utility/WorkItemCancelException.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WorkItemFactory` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItemFactory.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WorkItemInfo` | `framework/SunEyeVision.Utility/Sev.Utility/WorkItemInfo.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WorkItemPriority` | `framework/SunEyeVision.Utility/Sev.Utility/WorkItemPriority.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WorkItemResult` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItem.cs:16` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WorkItemResultException` | `framework/SunEyeVision.Utility/Sev.Utility/WorkItemResultException.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WorkItemResultTWrapper` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItemResultTWrapper.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WorkItemState` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItem.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WorkItemTimeoutException` | `framework/SunEyeVision.Utility/Sev.Utility/WorkItemTimeoutException.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WorkItemsGroup` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItemsGroup.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WorkItemsGroupBase` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItemsGroupBase.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `WorkItemsQueue` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItemsQueue.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `XmlDictionary` | `framework/SunEyeVision.Utility/Sev.Utility/XmlDictionary.cs:12` | 三库零同名声明；见 A.0 目录清单 |
| `Utility` | `internalDemo` | `framework/SunEyeVision.Utility/Sev.Utility.ThreadPoolService/internalDemo.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `AlgorithmInfo` | `framework/SunEyeVision.Data/Apps.Data/AlgorithmInfo.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `AnnularSector` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/AnnularSector.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `AppFileExtension` | `framework/SunEyeVision.Data/Apps.Data/AppFileExtension.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Arc` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Arc.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ArrowPath` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/ArrowPath.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `BindingCollection` | `framework/SunEyeVision.Data/Apps.Data/BindingCollection.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `BindingData` | `framework/SunEyeVision.Data/Apps.Data/BindingData.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `BindingDataType` | `framework/SunEyeVision.Data/Apps.Data/BindingDataType.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `BindingInfo` | `framework/SunEyeVision.Data/Apps.Data/BindingInfo.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Box3DROIModel` | `framework/SunEyeVision.Data/Apps.Data/Box3DROIModel.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Brush2ColorConverter` | `framework/SunEyeVision.Data/Apps.Data.Common/Brush2ColorConverter.cs:8` | 同名但 Convert 返回 `R,G,B` 字符串 vs 本仓 `#FFFFFFFF` 色值，正文不同源（U26/HikPcUI.Commom/Brush2ColorConverter.cs:8） |
| `Data` | `Circle` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Circle.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `CircleCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/CircleCaliperROIModel.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `CircleMesROIModel` | `framework/SunEyeVision.Data/Apps.Data/CircleMesROIModel.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `CircleROIModel` | `framework/SunEyeVision.Data/Apps.Data/CircleROIModel.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ColorToIntConverter` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/ColorToIntConverter.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `CommonLibExtensions` | `framework/SunEyeVision.Data/Apps.Data/CommonLibExtensions.cs:12` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ConvertMatrix` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/ConvertMatrix.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Coordinate` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Coordinate.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `CoordinateModel` | `framework/SunEyeVision.Data/Apps.Data/CoordinateModel.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `CrossROIModel` | `framework/SunEyeVision.Data/Apps.Data/CrossROIModel.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `DataList` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/DataList.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `DataRecord` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/DataRecord.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Datachart` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Datachart.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `DefaultDynamicObject` | `framework/SunEyeVision.Data/Apps.Data/DefaultDynamicObject.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `DogStateEnum` | `framework/SunEyeVision.Data/Apps.Data/DogStateEnum.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Ellipse` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Ellipse.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `EllipseROIModel` | `framework/SunEyeVision.Data/Apps.Data/EllipseROIModel.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `EularPoseData` | `framework/SunEyeVision.Data/Apps.Data/EularPoseData.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ExpressionHelper` | `framework/SunEyeVision.Data/Apps.Data.Common/ExpressionHelper.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `FunctionCameraManager` | `framework/SunEyeVision.Data/Apps.Data/FunctionCameraManager.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `FunctionKeyDefine` | `framework/SunEyeVision.Data/Apps.Data/FunctionKeyDefine.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `FunctionManager` | `framework/SunEyeVision.Data/Apps.Data/FunctionManager.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `GraspPoint` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/GraspPoint.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `GroupIndexConverter` | `framework/SunEyeVision.Data/Apps.Data.Common/GroupIndexConverter.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `GroupItemInfo` | `framework/SunEyeVision.Data/Apps.Data/GroupItemInfo.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `HelperConverter` | `framework/SunEyeVision.Data/Apps.Data/ResourceBinding.cs:12` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `HsiList` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/HsiList.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ImageData` | `framework/SunEyeVision.Data/Apps.Data/ImageData.cs:18` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ImageFeatureName` | `framework/SunEyeVision.Data/Apps.Data/ImageFeatureName.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ImageSaveHelper` | `framework/SunEyeVision.Data/Apps.Data.Common/ImageSaveHelper.cs:18` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ImageSaveOpenCvHelper` | `framework/SunEyeVision.Data/Apps.Data.Common/ImageSaveOpenCvHelper.cs:29` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ImageTitle` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/ImageTitle.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ItemData` | `framework/SunEyeVision.Data/Apps.Data/ItemData.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ItemState` | `framework/SunEyeVision.Data/Apps.Data/ItemState.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `LengthValidationRule` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/LengthValidationRule.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `LimitedConcurrencyLevelTaskScheduler` | `framework/SunEyeVision.Data/Apps.Data.Common/LimitedConcurrencyLevelTaskScheduler.cs:9` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Line` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Line.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Line3D` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Line3D.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `LineAngle` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/LineAngle.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `LineCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/LineCaliperROIModel.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `LineChart` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/LineChart.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `LineROIModel` | `framework/SunEyeVision.Data/Apps.Data/LineROIModel.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `LineRectROIModel` | `framework/SunEyeVision.Data/Apps.Data/LineRectROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `MPixelFormat` | `framework/SunEyeVision.Data/Apps.Data/MPixelFormat.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `MatrixCircleROIModel` | `framework/SunEyeVision.Data/Apps.Data/MatrixCircleROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `MenueItemData` | `framework/SunEyeVision.Data/Apps.Data/MenueItemData.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `MicroPoint` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/MicroPoint.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `MultiPoint` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/MultiPoint.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedCircleCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedCircleCaliperROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedCircleMesROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedCircleMesROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedCircleROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedCircleROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedLineCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedLineCaliperROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedLineROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedLineROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedLineRectROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedLineRectROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedMatrixCircleROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedMatrixCircleROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedOverSectorROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedOverSectorROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedPointROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedPointROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedPolygonCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedPolygonCaliperROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedPolygonMaskROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedPolygonMaskROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedPolygonROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedPolygonROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedRectROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedRectROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedSectorCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedSectorCaliperROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedSectorROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedSectorROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedSeqRectROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedSeqRectROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NormalizedUroRectROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedUroRectROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `NotifyPropertyChangedBaseNode` | `framework/SunEyeVision.Data/Apps.Data/NotifyPropertyChangedBaseNode.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Outlinepoint` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Outlinepoint.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `OverSectorROIModel` | `framework/SunEyeVision.Data/Apps.Data/OverSectorROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ParsePropertyVisibleAttribute` | `framework/SunEyeVision.Data/Apps.Data/ParsePropertyVisibleAttribute.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Path` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Path.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Point` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Point.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Point3D` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Point3D.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Point3F` | `framework/SunEyeVision.Data/Apps.Data/ImageData.cs:20` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `PointCloudImageData` | `framework/SunEyeVision.Data/Apps.Data/PointCloudImageData.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `PointCloudShape` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/PointCloudShape.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `PointCloudShapeDefine` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/PointCloudShapeDefine.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `PointROIModel` | `framework/SunEyeVision.Data/Apps.Data/PointROIModel.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `PointSet` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/PointSet.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `PointXYZ` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/PointXYZ.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Polygon` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Polygon.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `PolygonCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/PolygonCaliperROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `PolygonROIModel` | `framework/SunEyeVision.Data/Apps.Data/PolygonROIModel.cs:9` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Polyline` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Polyline.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `PolylineROIModel` | `framework/SunEyeVision.Data/Apps.Data/PolylineROIModel.cs:9` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `PropertyManager` | `framework/SunEyeVision.Data/Apps.Data/PropertyManager.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ROIExtension` | `framework/SunEyeVision.Data/Apps.Data/ROIExtension.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `RangeValidationRule` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/RangeValidationRule.cs:6` | 同名但构造依赖 PropInfo（DOC/FrontendUIDesign/FrontendUI.Design.Tool/RangeValidationRule.cs:7），正文不同源 |
| `Data` | `Rect` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Rect.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `RectROIModel` | `framework/SunEyeVision.Data/Apps.Data/RectROIModel.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `RegexCheckHelper` | `framework/SunEyeVision.Data/Apps.Data.Common/RegexCheckHelper.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `RoiBaseParameter` | `framework/SunEyeVision.Data/Apps.Data/RoiBaseParameter.cs:12` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `RoundedRectROIModel` | `framework/SunEyeVision.Data/Apps.Data/RoundedRectROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `SectorCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/SectorCaliperROIModel.cs:8` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `SectorROIModel` | `framework/SunEyeVision.Data/Apps.Data/SectorROIModel.cs:9` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `SeqRectROIModel` | `framework/SunEyeVision.Data/Apps.Data/SeqRectROIModel.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `SevGetMemberBinder` | `framework/SunEyeVision.Data/Apps.Data/SevGetMemberBinder.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `SevSetMemberBinder` | `framework/SunEyeVision.Data/Apps.Data/SevSetMemberBinder.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Shape` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Shape.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `SimpleRect` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/SimpleRect.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `SinglePathPointROIModel` | `framework/SunEyeVision.Data/Apps.Data/SinglePathPointROIModel.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `SubTreeNode` | `framework/SunEyeVision.Data/Apps.Data.Common/SubTreeNode.cs:7` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `TabTypeEnum` | `framework/SunEyeVision.Data/Apps.Data/TabTypeEnum.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `TaskAsyncHelper` | `framework/SunEyeVision.Data/Apps.Data.Common/TaskAsyncHelper.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `Text` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Text.cs:6` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ToolROIModel` | `framework/SunEyeVision.Data/Apps.Data/ToolROIModel.cs:5` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `ValueTypeEnum` | `framework/SunEyeVision.Data/Apps.Data/ValueTypeEnum.cs:3` | 三库零同名声明；见 A.0 目录清单 |
| `Data` | `WORKSTATUS` | `framework/SunEyeVision.Data/Apps.Data/WORKSTATUS.cs:3` | 三库零同名声明；见 A.0 目录清单 |

小计：标黄 361 行（AppInterface 39、Util 121、Utility 83、Data 118）；按唯一类型名去重后约 350 项。已扣除 green 与无关 `object/void` 伪声明。

## B. Y6 off-by-one 修复

### B.0 基线证据与判定口径

- 原生 `E:/逆向证据库/原生逆向/PlatformManager/02017_1805f8300_FUN_1805f8300.c:28`：`*param_5 = 10999`（**开区间哨兵**，保留）。
- 同文件 `:32-33`：`param_3==1 && param_4-10000U<999` → 流程合法 ID **10000–10998**（10999 不入段）。
- 同文件 `:92-93`：`param_3==0x14 && param_4-21000U<999` → 组合法 ID **21000–21998**（21999 不入段）。
- 注意：原厂托管反编译 `E:/逆向证据库/analysis/decompiled/VM.PlatformSDKCS.Audit/VM.PlatformSDKCS/CModuleParamBase.cs:115` 与 `.../ImvsSdkDefine.cs:14144,14156` 用闭区间 `<=21999/10999`，与原生不一致；按任务口径以**原生**为唯一基线修正，保留该差异记录。
- 命名段 `101000–105999` 未改：超出本次 21999/10999 范围（原生 `:151-152` 另给 101000–104999），留给后续项。

### B.1 逐处改动清单（file:line + 语义类型 + 是否改）

| # | 位置 | 语义类型 | 处置 |
|---:|---|---|---|
| 1 | `framework/SunEyeVision.Core/Sev.Core/SevSolution.cs:133` | 注释中的合法区间上界 | 改：10999→10998、21999→21998，并注原厂不等式 |
| 2 | `framework/SunEyeVision.Core/Sev.Core/SevSolution.cs:147` | `PROCEDURE_ID_MAX` 分配/合法上界 | 改：10999u→10998u |
| 3 | `framework/SunEyeVision.Core/Sev.Core/SevSolution.cs:151` | `GROUP_ID_MAX` 分配/合法上界 | 改：21999u→21998u |
| 4 | `framework/SunEyeVision.Core/Sev.Core/SevSolution.cs:168` | 注释合法上界 | 改：10000–10999→10000–10998 |
| 5 | `framework/SunEyeVision.Core/Sev.Core/SevSolution.cs:177` | 注释合法上界 | 改：21000–21999→21000–21998 |
| 6 | `framework/SunEyeVision.Core/Sev.Core/SevEngineWorld.cs:204` | 流程 ID 分配扫描上界（合法 ID 池） | 改：`<=10999u`→`<=10998u` |
| 7 | `framework/SunEyeVision.Core/Sev.Core/SevEngineWorld.cs:212` | 池容量提示（999 槽） | 改：1000→999 |
| 8 | `framework/SunEyeVision.Core/Sev.Core/SevEngineWorld.cs:220` | 组 ID 分配扫描上界（合法 ID 池） | 改：`<=21999u`→`<=21998u` |
| 9 | `framework/SunEyeVision.Core/Sev.Core/SevEngineWorld.cs:228` | 池容量提示（999 槽） | 改：1000→999 |
| 10 | `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/CModuleParamBase.cs:14` | `NORMAL_MAX_ID_GROUP` 合法上界（本类内未引用） | 改：21999u→21998u |
| 11-18 | `.../CModuleParamBase.cs:115,169,223,277,312,323,334,399` | `%名%` 参数名的**合法性判定上界** | 改：8 处 `<=21999`→`<=21998`、`<=10999`→`<=10998`；命名段 `101000..105999` 保留 |
| 19 | `.../ImvsSdkDefine.cs:14116` | `IMVS_E_MAX_PROCESSID` 合法上界 | 改：10999→10998 |
| 20 | `.../ImvsSdkDefine.cs:14228` | `NORMAL_MAX_ID_GROUP` 合法上界 | 改：21999→21998 |
| 21 | `.../ImvsSdkDefine.cs:14240` | `MODULE_MAX_ID_PROCESS_CONTROL` 合法上界 | 改：10999→10998 |
| 22-29 | `.../ModuleManager.cs:277,283,328,333,510,515,1704,1708` | 对象类型识别的**合法性判定上界** | 改：8 处闭区间上界 21999→21998 / 10999→10998 |
| 30-31 | `.../ProcessManager.cs:539,543` | 对象类型识别的**合法性判定上界** | 改：2 处闭区间上界 21999→21998 / 10999→10998 |

数值改动共 **26 处**，另有 5 行注释/提示同步。

### B.2 明确保留（非合法性上界，误改会破坏哨兵语义）

| 位置 | 语义 | 处置 |
|---|---|---|
| `.../SevSolution.cs:4598` | `nProcessID == 10999` 为流程执行结束哨兵判定 | 保留（原生 `:28` 哨兵） |
| `.../SevSolution.cs:1651,1762`、`.../IMVSGroup.cs:145`、`.../SevModule.cs:1713,3060`、`.../SevSolutionFileStore.cs:466` | `10999` 为方案根 `parentNodeID` | 保留（原生父容器口径） |
| `.../ImvsSdkDefine.cs:14300` | `GLOBAL_MODULE_PARENT_ID = 10999` 父节点 ID | 保留 |
| `.../SevCorePlatformBackend.cs:733,735,750` | 父容器/方案根 | **禁改**（他队员负责），未触碰 |
| `.../SevPlatformHost.cs:73,689,1821,1826,1852,1855`、`.../SevPlatformHostBackend.cs:254` | 父节点/服务链路及 73 行旧注释 | **禁改**，未触碰；`:73` 注释仍写 10000..10999，遗留待其 owner 处理 |

### B.3 编译验证

- `dotnet build framework/SunEyeVision.Core/SunEyeVision.Core.csproj --no-restore -v:q`：**0 错误**，1 个既有警告 `SYSLIB0037`（`framework/SunEyeVision.GlobalScript/Host/UserGlobalScriptManger.cs:1357`）。
- `dotnet build framework/SunEyeVision.PlatformSDKCS/SunEyeVision.PlatformSDKCS.csproj --no-restore -v:q`：**0 错误 0 警告**。
- 未跑全量 slnx build；未 commit；未改 `SevCorePlatformBackend.cs`、`tools/**`、`controls/**`、`host/**`。
