# Y4 剩余 361 行/项补证报告

日期：2026-12-11｜任务：Y4 黄项逐项补证（只读取证，产物仅写 .tmp/）

## 一、复扫口径（三库 + 本仓）

复用 `.tmp/y4_type_scan.json`（不重扫），三库声明全集：U26 3227 / REA 300 / DOC 957 唯一名；本仓 5 组 own 声明。
三库目录：① `E:/逆向证据库/analysis/decompiled/`（26 子集）；② `.testdata/rea/`；③ `docs/07-工具逆向/decompiled/`。
本次新增：对 361 项做 (a) 同名精查、(b) 命名中立化别名（`Hik*`/`Vm*`→去前缀、`RoiParameter`→`ROIModel`、`Model` 后缀、`Sev*`→`Vm*`）、(c) 正文 token 相似度全库比对、(d) 本仓外部调用方扫描（framework 2097 个 .cs）。

## 二、结论统计

| 结论 | 数量 | 说明 |
|---|---:|---|
| 可转绿* | 14 | 命名中立化别名 + 正文同源，附原厂 file:line |
| 本产品新增放行 | 226 | 三库零承担者 + 本仓有调用方（双证据） |
| 维持黄 | 121 | 同名巧合正文不同源 21 + 零外部调用方无用途正证据 100 |

## 三、A 类：可转绿*（14 项）

| 类型 | 本仓声明 | 原厂/原库对应件 | 同源证据 |
|---|---|---|---|
| `MapAccess` | `framework/SunEyeVision.Utility/Sev.Utility/MemoryHelper.cs:10` | `U26:E:/逆向证据库/analysis/decompiled/VM.PlatformSDKCS.Audit/VM.PlatformSDKCS/MemoryHelper.cs:15` | enum 四值 FileMapCopy=1/FileMapWrite=2/FileMapRead=4/FileMapAllAccess=31 逐字同源（A.1 MemoryHelper 内嵌枚举） |
| `CircleCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/CircleCaliperROIModel.cs:7` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.ImageView/HikCircleCaliperRoiParameter.cs:5` | CaliperNum=30u/Width=20.0/Height=10.0 及 MaxRadius 同源 |
| `CircleMesROIModel` | `framework/SunEyeVision.Data/Apps.Data/CircleMesROIModel.cs:7` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.ImageView/HikCircleMesRoiParameter.cs:5` | CenterPoint/CenterX/CenterY/Radius 4/4 字段同源 |
| `CircleROIModel` | `framework/SunEyeVision.Data/Apps.Data/CircleROIModel.cs:7` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.ImageView/HikCoverCircleRoiParameter.cs:9` | CenterPoint/CenterX/CenterY/Radius/MinRadius 6/8 字段同源 |
| `EllipseROIModel` | `framework/SunEyeVision.Data/Apps.Data/EllipseROIModel.cs:7` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.ImageView/HikEllipseRoiParameter.cs:7` | Angle/CenterPoint/RadiusX/RadiusY 6/6 字段同源 |
| `HelperConverter` | `framework/SunEyeVision.Data/Apps.Data/ResourceBinding.cs:12` | `DOC:docs/07-工具逆向/decompiled/FrontendUIDesign/FrontendUI.Design.Helper/ResourceBinding.cs:13` | IMultiValueConverter/Tuple.Create(values[0],(DependencyProperty)parameter) 逐行同源；A.1 ResourceBinding 内嵌类 |
| `LineCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/LineCaliperROIModel.cs:7` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.ImageView/HikLineCaliperRoiParameter.cs:5` | CaliperNum/Width/Height/RotateAngle + StartPoint/EndPoint 10/10 字段同源 |
| `LineROIModel` | `framework/SunEyeVision.Data/Apps.Data/LineROIModel.cs:7` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.ImageView/HikLineRoiParameter.cs:5` | StartPoint/EndPoint + X/Y 派生属性、NotifyPropertyChanged 逐行同源；HikLineRoiParameter→LineROIModel |
| `NotifyPropertyChangedBaseNode` | `framework/SunEyeVision.Data/Apps.Data/NotifyPropertyChangedBaseNode.cs:7` | `DOC:docs/07-工具逆向/decompiled/Managed/VM.CommonData.Project/VM.CommonData/NotifyPropertyChangedBase.cs:5` | PropertyChanged 事件与 OnPropertyChanged 同源（A.1 NotifyPropertyChangedBase 的 BaseNode 派生版） |
| `PointROIModel` | `framework/SunEyeVision.Data/Apps.Data/PointROIModel.cs:7` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.ImageView/HikPointRoiParameter.cs:5` | CenterPoint/CenterX/CenterY 3/3 字段同源 |
| `PolygonROIModel` | `framework/SunEyeVision.Data/Apps.Data/PolygonROIModel.cs:9` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.ImageView/HikPolygonRoiParameter.cs:11` | PolygonPoints/_PolygonPoints 同源 |
| `RectROIModel` | `framework/SunEyeVision.Data/Apps.Data/RectROIModel.cs:7` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.ImageView/HikCoverRoiParameter.cs:7` | CenterPoint/CenterX/CenterY/Angle/Width/Height 7/19 字段同源（本仓多 ScaleX/ScaleY/IsShowLine） |
| `RoiBaseParameter` | `framework/SunEyeVision.Data/Apps.Data/RoiBaseParameter.cs:12` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.ImageView/RoiParameter.cs:11` | BaseNode+INotifyPropertyChanged+IROI/IROIVisible/IROISelectable/IROILabel 等接口同源，Replace("Parameter","")→Replace("ROIModel","") |
| `SectorROIModel` | `framework/SunEyeVision.Data/Apps.Data/SectorROIModel.cs:9` | `U26:E:/逆向证据库/analysis/decompiled/VM.PcUI/HikPcUI.ImageView/HikCoverCircleRoiParameter.cs:9` | BeginAngle/CenterPoint/Radius/MinRadius/StartAngle/EndAngle 12/14 字段同源 |

> `*`：仅表示同名同源证据成立、可申请转绿；仍需主对话按 Y4 裁决口径确认。

## 四、B 类：本产品新增放行（226 项，按组）

判定：三库同名声明零命中或仅无关同名；本仓至少 1 个外部调用方（下方给出首个调用位置）。归为本产品抽象/第三方移植新增，非原厂迁移缺件。

| 组 | 类型 | 本仓声明 | 本仓调用方（首例） |
|---|---|---|---|
| `AppInterface` | `IAccessMode` | `framework/SunEyeVision.AppInterface/Apps.Interface/IAccessMode.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Combination.cs:1`（共 2 文件/2 次） |
| `AppInterface` | `ICanTriggerExecute` | `framework/SunEyeVision.AppInterface/Apps.Interface/ICanTriggerExecute.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\NameValueItem.cs:2`（共 3 文件/4 次） |
| `AppInterface` | `IContainerRun` | `framework/SunEyeVision.AppInterface/Apps.Interface/IContainerRun.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\BooleanCheck.cs:1`（共 3 文件/3 次） |
| `AppInterface` | `ICustomFilter` | `framework/SunEyeVision.AppInterface/Apps.Interface/ICustomFilter.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Data\FWFilter.cs:1`（共 2 文件/2 次） |
| `AppInterface` | `IDelete` | `framework/SunEyeVision.AppInterface/Apps.Interface/IDelete.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\AddList_ImageStitch.cs:2`（共 4 文件/6 次） |
| `AppInterface` | `IDisplayObject` | `framework/SunEyeVision.AppInterface/Apps.Interface/IDisplayObject.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.AppInterface\Apps.Interface\IDisplayObjectList.cs:1`（共 2 文件/2 次） |
| `AppInterface` | `IDisplayObjectList` | `framework/SunEyeVision.AppInterface/Apps.Interface/IDisplayObjectList.cs:12` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\ParamRoot.cs:1`（共 1 文件/1 次） |
| `AppInterface` | `IDynamicItemOfGroup` | `framework/SunEyeVision.AppInterface/Apps.Interface/IDynamicItemOfGroup.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\NameValueItem.cs:4`（共 1 文件/4 次） |
| `AppInterface` | `IDynamicParamSetting` | `framework/SunEyeVision.AppInterface/Apps.Interface/IDynamicParamSetting.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\Tab.cs:4`（共 2 文件/6 次） |
| `AppInterface` | `IFixSize` | `framework/SunEyeVision.AppInterface/Apps.Interface/IFixSize.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\OpenDialog.cs:3`（共 1 文件/3 次） |
| `AppInterface` | `IGetDataPath` | `framework/SunEyeVision.AppInterface/Apps.Interface/IGetDataPath.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Data\FWFilter.cs:2`（共 7 文件/8 次） |
| `AppInterface` | `IGetProcessID` | `framework/SunEyeVision.AppInterface/Apps.Interface/IGetProcessID.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\ObjectBase.cs:3`（共 2 文件/4 次） |
| `AppInterface` | `IGetResultValue` | `framework/SunEyeVision.AppInterface/Apps.Interface/IGetResultValue.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Data\FWFilter.cs:4`（共 7 文件/10 次） |
| `AppInterface` | `IImageBox` | `framework/SunEyeVision.AppInterface/Apps.Interface/IImageBox.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Interface\IImageBox.cs:1`（共 1 文件/1 次） |
| `AppInterface` | `IIsVisible` | `framework/SunEyeVision.AppInterface/Apps.Interface/IIsVisible.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Interface\IIsVisible.cs:1`（共 2 文件/2 次） |
| `AppInterface` | `IItemsRoot` | `framework/SunEyeVision.AppInterface/Apps.Interface/IItemsRoot.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Category.cs:2`（共 5 文件/7 次） |
| `AppInterface` | `INameValueRoot` | `framework/SunEyeVision.AppInterface/Apps.Interface/INameValueRoot.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Interface\INameValueRoot.cs:1`（共 1 文件/1 次） |
| `AppInterface` | `IObjectCollection` | `framework/SunEyeVision.AppInterface/Apps.Interface/IObjectCollection.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.UIHelper\Apps.UIHelper.Extern\ObjectCollection.cs:4`（共 2 文件/7 次） |
| `AppInterface` | `IOwner` | `framework/SunEyeVision.AppInterface/Apps.Interface/IOwner.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\FeatureBase.cs:3`（共 48 文件/60 次） |
| `AppInterface` | `IProgressBar` | `framework/SunEyeVision.AppInterface/Apps.Interface/IProgressBar.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Interface\IProgressBar.cs:1`（共 1 文件/1 次） |
| `AppInterface` | `IPropertyChanged` | `framework/SunEyeVision.AppInterface/Apps.Interface/IPropertyChanged.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data\NotifyPropertyChangedBaseNode.cs:1`（共 7 文件/7 次） |
| `AppInterface` | `IReset` | `framework/SunEyeVision.AppInterface/Apps.Interface/IReset.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\FeatureBase.cs:1`（共 1 文件/1 次） |
| `AppInterface` | `IRunService` | `framework/SunEyeVision.AppInterface/Apps.Interface/IRunService.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\NameValueItem.cs:1`（共 1 文件/1 次） |
| `AppInterface` | `ISaveNode` | `framework/SunEyeVision.AppInterface/Apps.Interface/ISaveNode.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Interface\ISaveNode.cs:1`（共 3 文件/3 次） |
| `AppInterface` | `ISelectable` | `framework/SunEyeVision.AppInterface/Apps.Interface/ISelectable.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Combination.cs:1`（共 2 文件/2 次） |
| `AppInterface` | `ITag` | `framework/SunEyeVision.AppInterface/Apps.Interface/ITag.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Interface\ITag.cs:1`（共 1 文件/1 次） |
| `AppInterface` | `IValueType` | `framework/SunEyeVision.AppInterface/Apps.Interface/IValueType.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.AppInterface\Apps.Interface\ICustomFilter.cs:1`（共 7 文件/7 次） |
| `AppInterface` | `IValve` | `framework/SunEyeVision.AppInterface/Apps.Interface/IValve.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Data\BindingDataProvider.cs:8`（共 5 文件/12 次） |
| `AppInterface` | `NodePathType` | `framework/SunEyeVision.AppInterface/Apps.Interface/NodePathType.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.AppInterface\Apps.Interface\ISaveNode.cs:2`（共 5 文件/8 次） |
| `Util` | `ASCII` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/ASCII.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Core\Sev.Core\SevSolutionPackageCodec.cs:11`（共 4 文件/15 次） |
| `Util` | `ActivatorWrap` | `framework/SunEyeVision.Util/Sev.Util/ActivatorWrap.cs:11` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Core\Sev.Core\SevModuleSet.cs:15`（共 15 文件/53 次） |
| `Util` | `AesCryptHelper` | `framework/SunEyeVision.Util/Sev.Util.Security/AesCryptHelper.cs:9` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.Security.UI\CryptForm.cs:2`（共 2 文件/3 次） |
| `Util` | `AppEvents` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/AppEvents.cs:11` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Microsoft.Office.Interop.Excel\AppEvents_Event.cs:2`（共 1 文件/2 次） |
| `Util` | `AppEvents_Event` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/AppEvents_Event.cs:10` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Microsoft.Office.Interop.Excel\Application.cs:1`（共 1 文件/1 次） |
| `Util` | `Application` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/Application.cs:11` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Xml\Sev.Xml\ConstConfig.cs:6`（共 22 文件/45 次） |
| `Util` | `ApplicationException` | `framework/SunEyeVision.Util/Sev.Util.Exeptions/ApplicationException.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.BaseData\SunEyeVision.BaseData\SevExceptionBase.cs:1`（共 6 文件/6 次） |
| `Util` | `BasicPortSettings` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/BasicPortSettings.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.CommDataType\DetailedPortSettings.cs:2`（共 1 文件/2 次） |
| `Util` | `BaudRates` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/BaudRates.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.CommDataType\BasicPortSettings.cs:2`（共 2 文件/3 次） |
| `Util` | `BitUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/BitUserType.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.UserTypes.BracketUserTypes\BracketBitUserType.cs:1`（共 1 文件/1 次） |
| `Util` | `CommErrorFlags` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/CommErrorFlags.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\WinApiWrapper.cs:2`（共 1 文件/2 次） |
| `Util` | `CommEscapes` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/CommEscapes.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\WinApiWrapper.cs:1`（共 1 文件/1 次） |
| `Util` | `CommEventFlags` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/CommEventFlags.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\WinApiWrapper.cs:4`（共 1 文件/4 次） |
| `Util` | `CommStat` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/CommStat.cs:8` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\WinApiWrapper.cs:2`（共 1 文件/2 次） |
| `Util` | `CommTimeouts` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/CommTimeouts.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\WinApiWrapper.cs:2`（共 1 文件/2 次） |
| `Util` | `CompressUtil` | `framework/SunEyeVision.Util/Sev.Util.Compress/CompressUtil.cs:10` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Xml\Sev.Xml\BaseNode.cs:2`（共 2 文件/3 次） |
| `Util` | `DCB` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/DCB.cs:9` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\WinApiWrapper.cs:4`（共 1 文件/4 次） |
| `Util` | `DTRControlFlows` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/DTRControlFlows.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.CommDataType\DetailedPortSettings.cs:3`（共 5 文件/7 次） |
| `Util` | `DataConverter` | `framework/SunEyeVision.Util/Sev.Util.Converter/DataConverter.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.Converter\UnReverseDataConverter.cs:1`（共 1 文件/1 次） |
| `Util` | `DetailedPortSettings` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/DetailedPortSettings.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.CommDataType\HandshakeCtsRts.cs:1`（共 4 文件/4 次） |
| `Util` | `ErrorException` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/ErrorException.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.ExpEvalTS2\ExpEvaluator.cs:8`（共 4 文件/24 次） |
| `Util` | `ExitWindows` | `framework/SunEyeVision.Util/Sev.Util/ExitWindows.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\WindowsController.cs:3`（共 2 文件/4 次） |
| `Util` | `ExpParser` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/ExpParser.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.ExpEvalTS2\ExpEvaluator.cs:2`（共 1 文件/2 次） |
| `Util` | `ExpTreeNode` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/ExpTreeNode.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.ExpEvalTS2\ExpEvaluator.cs:18`（共 4 文件/39 次） |
| `Util` | `FileUtil` | `framework/SunEyeVision.Util/Sev.Util.FileUtils/FileUtil.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Core\Sev.Core\SevProcedure.cs:1`（共 1 文件/1 次） |
| `Util` | `FillDirection` | `framework/SunEyeVision.Util/Sev.Util/GradientFill.cs:8` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\GradientFilledButton.cs:6`（共 1 文件/6 次） |
| `Util` | `GRADIENT_RECT` | `framework/SunEyeVision.Util/Sev.Util/Win32Helper.cs:39` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\GradientFill.cs:3`（共 1 文件/3 次） |
| `Util` | `GradientFill` | `framework/SunEyeVision.Util/Sev.Util/GradientFill.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\GradientFilledButton.cs:6`（共 2 文件/7 次） |
| `Util` | `Handshake` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/Handshake.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.CommDataType\DCB.cs:2`（共 1 文件/2 次） |
| `Util` | `IDataConvertable` | `framework/SunEyeVision.Util/Sev.Util.Converter/IDataConvertable.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.Converter\UnReverseDataConverter.cs:3`（共 2 文件/5 次） |
| `Util` | `IEncrypt` | `framework/SunEyeVision.Util/Sev.Util.Security/IEncrypt.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Interface\IEncrypt.cs:1`（共 5 文件/5 次） |
| `Util` | `INaming` | `framework/SunEyeVision.Util/Sev.Util.Interfaces/INaming.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Interface\INaming.cs:1`（共 5 文件/5 次） |
| `Util` | `IOperatorImp` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/IOperatorImp.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.ExpEvalTS2\ExpEvaluator.cs:4`（共 1 文件/4 次） |
| `Util` | `IParser` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/IParser.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.ExpEvalTS2\ExpEvaluator.cs:5`（共 2 文件/6 次） |
| `Util` | `IXmlEncrypt` | `framework/SunEyeVision.Util/Sev.Util.Security/IXmlEncrypt.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Interface\IXmlEncrypt.cs:1`（共 4 文件/4 次） |
| `Util` | `IntUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/IntUserType.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.UserTypes.BracketUserTypes\BracketIntUserType.cs:1`（共 1 文件/1 次） |
| `Util` | `LUID` | `framework/SunEyeVision.Util/Sev.Util/LUID.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\WindowsController.cs:2`（共 2 文件/3 次） |
| `Util` | `LUID_AND_ATTRIBUTES` | `framework/SunEyeVision.Util/Sev.Util/LUID_AND_ATTRIBUTES.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\TOKEN_PRIVILEGES.cs:1`（共 1 文件/1 次） |
| `Util` | `LogicSevMatrix` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/LogicSevMatrix.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.MathUtil\SevMatrix.cs:28`（共 1 文件/28 次） |
| `Util` | `LogicSevVector` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/LogicSevVector.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.MathUtil\SevVector.cs:19`（共 1 文件/19 次） |
| `Util` | `LongUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/LongUserType.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.UserTypes.BracketUserTypes\BracketLongUserType.cs:1`（共 1 文件/1 次） |
| `Util` | `MSG` | `framework/SunEyeVision.Util/Sev.Util/MSG.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\WinApi.cs:4`（共 1 文件/4 次） |
| `Util` | `Matrix` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/MathTool.cs:8` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.MathUtil\Matrix.cs:118`（共 7 文件/127 次） |
| `Util` | `MatrixException` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/MatrixException.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.MathUtil\Matrix.cs:8`（共 2 文件/9 次） |
| `Util` | `NodeType` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/ExpTreeNode.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.BaseLog\Apps.BaseLog.Repository.Hierarchy\XmlHierarchyConfigurator.cs:8`（共 8 文件/18 次） |
| `Util` | `POINTAPI` | `framework/SunEyeVision.Util/Sev.Util/POINTAPI.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\MSG.cs:1`（共 1 文件/1 次） |
| `Util` | `Parity` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/Parity.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.CommDataType\BasicPortSettings.cs:3`（共 3 文件/8 次） |
| `Util` | `PrivilegeException` | `framework/SunEyeVision.Util/Sev.Util/PrivilegeException.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\WindowsController.cs:4`（共 1 文件/4 次） |
| `Util` | `RTSControlFlows` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/RTSControlFlows.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.CommDataType\DetailedPortSettings.cs:3`（共 5 文件/7 次） |
| `Util` | `Range` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/Range.cs:12` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Framework.Container\Sev.Framework.Container.Storage\StagedStrategyChain.cs:2`（共 5 文件/7 次） |
| `Util` | `ReleaseHelper` | `framework/SunEyeVision.Util/SevUtil.Release/ReleaseHelper.cs:10` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\SevUtil.Release\ReleaseHelper.cs:1`（共 1 文件/1 次） |
| `Util` | `RestartOptions` | `framework/SunEyeVision.Util/Sev.Util/RestartOptions.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\WindowsController.cs:3`（共 1 文件/3 次） |
| `Util` | `SevMatrix` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/SevMatrix.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.MathUtil\MatlabFunc.cs:22`（共 3 文件/28 次） |
| `Util` | `SevVector` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/SevVector.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.MathUtil\MatlabFunc.cs:44`（共 3 文件/52 次） |
| `Util` | `ShutdownReason` | `framework/SunEyeVision.Util/Sev.Util/ShutdownReason.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\WinApiWrapper.cs:1`（共 1 文件/1 次） |
| `Util` | `StopBits` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/StopBits.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.CommDataType\BasicPortSettings.cs:3`（共 3 文件/8 次） |
| `Util` | `SyncWaitor` | `framework/SunEyeVision.Util/Sev.Util/SyncWaitor.cs:8` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Core\Sev.Core\SevSolution.cs:7`（共 8 文件/27 次） |
| `Util` | `TOKEN_PRIVILEGES` | `framework/SunEyeVision.Util/Sev.Util/TOKEN_PRIVILEGES.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\WindowsController.cs:4`（共 1 文件/4 次） |
| `Util` | `TRIVERTEX` | `framework/SunEyeVision.Util/Sev.Util/Win32Helper.cs:9` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\GradientFill.cs:4`（共 1 文件/4 次） |
| `Util` | `Token` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/Token.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.ExpEvalTS2\ExpParser.cs:13`（共 10 文件/28 次） |
| `Util` | `TreeStack` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/TreeStack.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.ExpEvalTS2\ExpParser.cs:6`（共 1 文件/6 次） |
| `Util` | `UIntUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/UIntUserType.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.UserTypes.BracketUserTypes\BracketUIntUserType.cs:1`（共 1 文件/1 次） |
| `Util` | `ULongUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/ULongUserType.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.UserTypes.BracketUserTypes\BracketULongUserType.cs:1`（共 1 文件/1 次） |
| `Util` | `UserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/UserType.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.UserTypes\BitUserType.cs:1`（共 8 文件/8 次） |
| `Util` | `VectorType` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/VectorType.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.MathUtil\SevVector.cs:7`（共 4 文件/17 次） |
| `Util` | `Win32Helper` | `framework/SunEyeVision.Util/Sev.Util/Win32Helper.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\GradientFill.cs:8`（共 1 文件/8 次） |
| `Util` | `WinApi` | `framework/SunEyeVision.Util/Sev.Util/WinApi.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\SyncWaitor.cs:22`（共 1 文件/22 次） |
| `Util` | `Workbook` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/Workbook.cs:11` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util\DataExportUtil.cs:3`（共 2 文件/4 次） |
| `Util` | `WorkbookEvents` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/WorkbookEvents.cs:11` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Microsoft.Office.Interop.Excel\WorkbookEvents_Event.cs:2`（共 1 文件/2 次） |
| `Util` | `WorkbookEvents_Event` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/WorkbookEvents_Event.cs:10` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Microsoft.Office.Interop.Excel\Workbook.cs:1`（共 1 文件/1 次） |
| `Util` | `Workbooks` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/Workbooks.cs:13` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Microsoft.Office.Interop.Excel\_Application.cs:2`（共 2 文件/3 次） |
| `Util` | `_Application` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/_Application.cs:12` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Microsoft.Office.Interop.Excel\Application.cs:1`（共 1 文件/1 次） |
| `Util` | `_Workbook` | `framework/SunEyeVision.Util/Microsoft.Office.Interop.Excel/_Workbook.cs:10` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Microsoft.Office.Interop.Excel\Workbook.cs:1`（共 1 文件/1 次） |
| `Utility` | `AppVersionInfo` | `framework/SunEyeVision.Utility/Sev.Utility/AppVersionInfo.cs:13` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.AppData\Sev.AppData\AppData.cs:1`（共 3 文件/3 次） |
| `Utility` | `ApplicationInstanceAlreadyExistsException` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/ApplicationInstanceAlreadyExistsException.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\WindowsRecipes.TaskbarSingleInstance\SingleInstanceManager.cs:1`（共 1 文件/1 次） |
| `Utility` | `ArgumentsDeliveryStrategy` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/ArgumentsDeliveryStrategy.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.SingleInstance\PipeDeliveryStrategy.cs:2`（共 5 文件/7 次） |
| `Utility` | `CallToPostExecute` | `framework/SunEyeVision.Utility/Sev.Utility/CallToPostExecute.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItemFactory.cs:12`（共 7 文件/37 次） |
| `Utility` | `CallerThreadContext` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/CallerThreadContext.cs:13` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItem.cs:6`（共 1 文件/6 次） |
| `Utility` | `CanceledWorkItemsGroup` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/CanceledWorkItemsGroup.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItem.cs:8`（共 3 文件/15 次） |
| `Utility` | `ConfigurationHelper` | `framework/SunEyeVision.Utility/Sev.Utility/ConfigurationHelper.cs:14` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.PlatformSDKCS\Sev.PlatformSDKCS\CSevObjectBase.cs:8`（共 19 文件/60 次） |
| `Utility` | `CurrentPathHelper` | `framework/SunEyeVision.Utility/Sev.Utility.SingleInstance/CurrentPathHelper.cs:12` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Localization\SunEyeVision.Localization\LocalizationResourceDictionary.cs:6`（共 18 文件/32 次） |
| `Utility` | `DelegateCommand` | `framework/SunEyeVision.Utility/Sev.Utility/DelegateCommand.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ShellScriptVarItem.cs:42`（共 110 文件/377 次） |
| `Utility` | `DeliveryStrategyFactory` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/DeliveryStrategyFactory.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.SingleInstance\PipeDeliveryStrategy.cs:1`（共 4 文件/4 次） |
| `Utility` | `EventWaitHandleFactory` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/EventWaitHandleFactory.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\SmartThreadPool.cs:2`（共 4 文件/5 次） |
| `Utility` | `IArgumentsHandlerInvoker` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/IArgumentsHandlerInvoker.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\WindowsRecipes.TaskbarSingleInstance\SingleInstanceManager.cs:2`（共 4 文件/5 次） |
| `Utility` | `IHasWorkItemPriority` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/IHasWorkItemPriority.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\PriorityQueue.cs:8`（共 2 文件/9 次） |
| `Utility` | `IInternalWaitableResult` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/IInternalWaitableResult.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItem.cs:1`（共 2 文件/2 次） |
| `Utility` | `IInternalWorkItemResult` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/IInternalWorkItemResult.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItemsGroup.cs:2`（共 2 文件/3 次） |
| `Utility` | `ISTPInstancePerformanceCounters` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/ISTPInstancePerformanceCounters.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\SmartThreadPool.cs:3`（共 4 文件/6 次） |
| `Utility` | `ISTPPerformanceCountersReader` | `framework/SunEyeVision.Utility/Sev.Utility/ISTPPerformanceCountersReader.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\SmartThreadPool.cs:2`（共 3 文件/4 次） |
| `Utility` | `IWaitableResult` | `framework/SunEyeVision.Utility/Sev.Utility/IWaitableResult.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\SmartThreadPool.cs:10`（共 5 文件/19 次） |
| `Utility` | `IWorkItemResult` | `framework/SunEyeVision.Utility/Sev.Utility/IWorkItemResult.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\IWorkItemsGroup.cs:20`（共 9 文件/61 次） |
| `Utility` | `IWorkItemsGroup` | `framework/SunEyeVision.Utility/Sev.Utility/IWorkItemsGroup.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\SmartThreadPool.cs:13`（共 7 文件/32 次） |
| `Utility` | `InstanceNotificationOption` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/InstanceNotificationOption.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\WindowsRecipes.TaskbarSingleInstance\SingleInstanceManager.cs:4`（共 2 文件/8 次） |
| `Utility` | `LocalSTPInstancePerformanceCounters` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/LocalSTPInstancePerformanceCounters.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\SmartThreadPool.cs:1`（共 1 文件/1 次） |
| `Utility` | `MiniDumpType` | `framework/SunEyeVision.Utility/Sev.Utility/MiniDumpType.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\MiniDumpUtil.cs:2`（共 1 文件/2 次） |
| `Utility` | `NullSTPInstancePerformanceCounters` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/NullSTPInstancePerformanceCounters.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\SmartThreadPool.cs:4`（共 1 文件/4 次） |
| `Utility` | `PriorityQueue` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/PriorityQueue.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItemsGroup.cs:2`（共 2 文件/4 次） |
| `Utility` | `QueueRejectedException` | `framework/SunEyeVision.Utility/Sev.Utility/QueueRejectedException.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\SmartThreadPool.cs:1`（共 1 文件/1 次） |
| `Utility` | `ReleaseHelper` | `framework/SunEyeVision.Utility/Sev.Utility/ReleaseHelper.cs:11` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\SevUtil.Release\ReleaseHelper.cs:1`（共 1 文件/1 次） |
| `Utility` | `RemoteOperate` | `framework/SunEyeVision.Utility/Sev.Utility.SingleInstance/RemoteOperate.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data\AppFileExtension.cs:3`（共 12 文件/20 次） |
| `Utility` | `RemotingStrategy` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance.Remoting/RemotingStrategy.cs:13` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\WindowsRecipes.TaskbarSingleInstance.Remoting\RemotingStrategyFactory.cs:1`（共 1 文件/1 次） |
| `Utility` | `STPEventWaitHandle` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/STPEventWaitHandle.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItem.cs:5`（共 4 文件/8 次） |
| `Utility` | `STPInstanceNullPerformanceCounter` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/STPInstanceNullPerformanceCounter.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\STPInstancePerformanceCounters.cs:1`（共 1 文件/1 次） |
| `Utility` | `STPInstancePerformanceCounter` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/STPInstancePerformanceCounter.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\STPInstancePerformanceCounters.cs:5`（共 2 文件/6 次） |
| `Utility` | `STPPerformanceCounter` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/STPPerformanceCounter.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\STPPerformanceCounters.cs:18`（共 1 文件/18 次） |
| `Utility` | `STPPerformanceCounterType` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/STPPerformanceCounterType.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\STPInstancePerformanceCounters.cs:16`（共 2 文件/17 次） |
| `Utility` | `STPPerformanceCounters` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/STPPerformanceCounters.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\STPInstancePerformanceCounter.cs:2`（共 2 文件/3 次） |
| `Utility` | `STPStartInfo` | `framework/SunEyeVision.Utility/Sev.Utility/STPStartInfo.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\SmartThreadPool.cs:10`（共 2 文件/13 次） |
| `Utility` | `SerializationHelper` | `framework/SunEyeVision.Utility/Sev.Utility/SerializationHelper.cs:10` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.AppData\Sev.AppData\AppDataFactory.cs:1`（共 1 文件/1 次） |
| `Utility` | `SingleInstanceManager` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/SingleInstanceManager.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.SingleInstance\PipeDeliveryStrategy.cs:2`（共 1 文件/2 次） |
| `Utility` | `SingleInstanceManagerSetup` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/SingleInstanceManagerSetup.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\WindowsRecipes.TaskbarSingleInstance\SingleInstanceManager.cs:2`（共 2 文件/3 次） |
| `Utility` | `SmartThreadPool` | `framework/SunEyeVision.Utility/Sev.Utility/SmartThreadPool.cs:12` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\STPStartInfo.cs:5`（共 12 文件/30 次） |
| `Utility` | `Stopwatch` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/Stopwatch.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Core\Sev.Core\SevExecutionEngine.cs:6`（共 7 文件/26 次） |
| `Utility` | `SynchronizedDictionary` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/SynchronizedDictionary.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\SmartThreadPool.cs:4`（共 1 文件/4 次） |
| `Utility` | `TerminationOption` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/TerminationOption.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\WindowsRecipes.TaskbarSingleInstance\SingleInstanceManagerSetup.cs:4`（共 2 文件/7 次） |
| `Utility` | `ThreadPoolInvoker` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance/ThreadPoolInvoker.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\WindowsRecipes.TaskbarSingleInstance\SingleInstanceManager.cs:1`（共 1 文件/1 次） |
| `Utility` | `ThreadService` | `framework/SunEyeVision.Utility/Sev.Utility/ThreadService.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.ThreadPoolService\internalDemo.cs:5`（共 2 文件/6 次） |
| `Utility` | `WIGStartInfo` | `framework/SunEyeVision.Utility/Sev.Utility/WIGStartInfo.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItemsGroupBase.cs:30`（共 6 文件/57 次） |
| `Utility` | `WorkItem` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItem.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItemsGroupBase.cs:21`（共 6 文件/72 次） |
| `Utility` | `WorkItemCancelException` | `framework/SunEyeVision.Utility/Sev.Utility/WorkItemCancelException.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItem.cs:2`（共 1 文件/2 次） |
| `Utility` | `WorkItemFactory` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItemFactory.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItemsGroupBase.cs:20`（共 1 文件/20 次） |
| `Utility` | `WorkItemInfo` | `framework/SunEyeVision.Utility/Sev.Utility/WorkItemInfo.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItemFactory.cs:15`（共 4 文件/23 次） |
| `Utility` | `WorkItemPriority` | `framework/SunEyeVision.Utility/Sev.Utility/WorkItemPriority.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\IWorkItemsGroup.cs:24`（共 12 文件/94 次） |
| `Utility` | `WorkItemResultException` | `framework/SunEyeVision.Utility/Sev.Utility/WorkItemResultException.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItem.cs:1`（共 1 文件/1 次） |
| `Utility` | `WorkItemResultTWrapper` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItemResultTWrapper.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItemsGroupBase.cs:5`（共 2 文件/6 次） |
| `Utility` | `WorkItemTimeoutException` | `framework/SunEyeVision.Utility/Sev.Utility/WorkItemTimeoutException.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility.Internal\WorkItem.cs:2`（共 1 文件/2 次） |
| `Utility` | `WorkItemsGroup` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItemsGroup.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\SmartThreadPool.cs:7`（共 1 文件/7 次） |
| `Utility` | `WorkItemsGroupBase` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItemsGroupBase.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\SmartThreadPool.cs:1`（共 2 文件/2 次） |
| `Utility` | `WorkItemsQueue` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItemsQueue.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Utility\Sev.Utility\SmartThreadPool.cs:2`（共 1 文件/2 次） |
| `Data` | `AnnularSector` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/AnnularSector.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:2`（共 3 文件/4 次） |
| `Data` | `AppFileExtension` | `framework/SunEyeVision.Data/Apps.Data/AppFileExtension.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Core\Sev.Core\SevSolution.cs:5`（共 3 文件/9 次） |
| `Data` | `Arc` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Arc.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.PlatformSDKCS\Sev.PlatformSDKCS\ImvsSdkDefine.cs:2`（共 3 文件/5 次） |
| `Data` | `ArrowPath` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/ArrowPath.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data.ShapeDefine\Path.cs:3`（共 1 文件/3 次） |
| `Data` | `BindingData` | `framework/SunEyeVision.Data/Apps.Data/BindingData.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data\BindingCollection.cs:2`（共 2 文件/3 次） |
| `Data` | `BindingDataType` | `framework/SunEyeVision.Data/Apps.Data/BindingDataType.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Data\BindingDataType.cs:1`（共 1 文件/1 次） |
| `Data` | `BindingInfo` | `framework/SunEyeVision.Data/Apps.Data/BindingInfo.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Data\BindingInfo.cs:2`（共 1 文件/2 次） |
| `Data` | `ConvertMatrix` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/ConvertMatrix.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:2`（共 2 文件/4 次） |
| `Data` | `Coordinate` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Coordinate.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROISelecter.cs:10`（共 5 文件/18 次） |
| `Data` | `CoordinateModel` | `framework/SunEyeVision.Data/Apps.Data/CoordinateModel.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROISelecter.cs:2`（共 2 文件/3 次） |
| `Data` | `CrossROIModel` | `framework/SunEyeVision.Data/Apps.Data/CrossROIModel.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.FeatureMatch.Core\FeaturepatMatchDialogDataBase.cs:4`（共 1 文件/4 次） |
| `Data` | `DataList` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/DataList.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:2`（共 2 文件/3 次） |
| `Data` | `DataRecord` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/DataRecord.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:5`（共 2 文件/6 次） |
| `Data` | `Datachart` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Datachart.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:2`（共 2 文件/3 次） |
| `Data` | `DogStateEnum` | `framework/SunEyeVision.Data/Apps.Data/DogStateEnum.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Core\Sev.Core\SevSolution.cs:6`（共 1 文件/6 次） |
| `Data` | `FunctionCameraManager` | `framework/SunEyeVision.Data/Apps.Data/FunctionCameraManager.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\EnumerationLight.cs:4`（共 6 文件/12 次） |
| `Data` | `FunctionManager` | `framework/SunEyeVision.Data/Apps.Data/FunctionManager.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\EnumerationLightForLight.cs:2`（共 5 文件/6 次） |
| `Data` | `GraspPoint` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/GraspPoint.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:3`（共 2 文件/4 次） |
| `Data` | `HsiList` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/HsiList.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:2`（共 2 文件/3 次） |
| `Data` | `ImageData` | `framework/SunEyeVision.Data/Apps.Data/ImageData.cs:18` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:20`（共 42 文件/167 次） |
| `Data` | `ImageSaveOpenCvHelper` | `framework/SunEyeVision.Data/Apps.Data.Common/ImageSaveOpenCvHelper.cs:29` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data.Common\ImageSaveHelper.cs:11`（共 1 文件/11 次） |
| `Data` | `ImageTitle` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/ImageTitle.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:2`（共 2 文件/3 次） |
| `Data` | `ItemState` | `framework/SunEyeVision.Data/Apps.Data/ItemState.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\SendDatasItems.cs:10`（共 43 文件/116 次） |
| `Data` | `LimitedConcurrencyLevelTaskScheduler` | `framework/SunEyeVision.Data/Apps.Data.Common/LimitedConcurrencyLevelTaskScheduler.cs:9` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Data\LimitedConcurrencyLevelTaskScheduler.cs:2`（共 3 文件/4 次） |
| `Data` | `Line3D` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Line3D.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:3`（共 1 文件/3 次） |
| `Data` | `LineAngle` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/LineAngle.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.PlatformSDKCS\Sev.PlatformSDKCS\ModuleResultManager.cs:4`（共 8 文件/14 次） |
| `Data` | `LineChart` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/LineChart.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:3`（共 1 文件/3 次） |
| `Data` | `LineRectROIModel` | `framework/SunEyeVision.Data/Apps.Data/LineRectROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data\NormalizedLineRectROIModel.cs:1`（共 1 文件/1 次） |
| `Data` | `MPixelFormat` | `framework/SunEyeVision.Data/Apps.Data/MPixelFormat.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data\ImageData.cs:12`（共 1 文件/12 次） |
| `Data` | `MatrixCircleROIModel` | `framework/SunEyeVision.Data/Apps.Data/MatrixCircleROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.PlatformSDKCS\Sev.PlatformSDKCS\RoiMatrixCircle.cs:2`（共 3 文件/4 次） |
| `Data` | `MicroPoint` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/MicroPoint.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data.Common\ImageSaveHelper.cs:3`（共 2 文件/4 次） |
| `Data` | `NormalizedCircleCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedCircleCaliperROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROISelecter.cs:4`（共 2 文件/6 次） |
| `Data` | `NormalizedCircleMesROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedCircleMesROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROICicleMes.cs:2`（共 2 文件/3 次） |
| `Data` | `NormalizedCircleROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedCircleROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROISectorRing.cs:2`（共 2 文件/3 次） |
| `Data` | `NormalizedLineCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedLineCaliperROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROILineCaliper.cs:2`（共 2 文件/3 次） |
| `Data` | `NormalizedLineROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedLineROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROILine.cs:2`（共 2 文件/3 次） |
| `Data` | `NormalizedLineRectROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedLineRectROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROIBox.cs:2`（共 2 文件/3 次） |
| `Data` | `NormalizedMatrixCircleROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedMatrixCircleROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROIMatrixCircle.cs:1`（共 2 文件/2 次） |
| `Data` | `NormalizedOverSectorROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedOverSectorROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROISectorRing.cs:2`（共 2 文件/3 次） |
| `Data` | `NormalizedPointROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedPointROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROIPoint.cs:2`（共 2 文件/3 次） |
| `Data` | `NormalizedPolygonMaskROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedPolygonMaskROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROIPolygon.cs:1`（共 2 文件/2 次） |
| `Data` | `NormalizedPolygonROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedPolygonROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROIPolygon.cs:1`（共 2 文件/2 次） |
| `Data` | `NormalizedRectROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedRectROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROIBox.cs:2`（共 3 文件/5 次） |
| `Data` | `NormalizedSectorCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedSectorCaliperROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROISectorCaliper.cs:2`（共 2 文件/3 次） |
| `Data` | `NormalizedSectorROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedSectorROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROISectorRing.cs:2`（共 2 文件/3 次） |
| `Data` | `NormalizedSeqRectROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedSeqRectROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROIBox.cs:2`（共 2 文件/3 次） |
| `Data` | `NormalizedUroRectROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedUroRectROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROIBox.cs:2`（共 2 文件/3 次） |
| `Data` | `Outlinepoint` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Outlinepoint.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data.Common\ImageSaveHelper.cs:3`（共 4 文件/9 次） |
| `Data` | `OverSectorROIModel` | `framework/SunEyeVision.Data/Apps.Data/OverSectorROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data\NormalizedOverSectorROIModel.cs:1`（共 3 文件/3 次） |
| `Data` | `ParsePropertyVisibleAttribute` | `framework/SunEyeVision.Data/Apps.Data/ParsePropertyVisibleAttribute.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Data\ParsePropertyVisibleAttribute.cs:1`（共 1 文件/1 次） |
| `Data` | `Point3D` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Point3D.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:3`（共 1 文件/3 次） |
| `Data` | `PointCloudImageData` | `framework/SunEyeVision.Data/Apps.Data/PointCloudImageData.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Core\Sev.Core\SevModule.cs:7`（共 4 文件/16 次） |
| `Data` | `PointCloudShape` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/PointCloudShape.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data.ShapeDefine\GraspPoint.cs:1`（共 1 文件/1 次） |
| `Data` | `PointXYZ` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/PointXYZ.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:4`（共 1 文件/4 次） |
| `Data` | `PolygonCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/PolygonCaliperROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data\NormalizedPolygonCaliperROIModel.cs:1`（共 1 文件/1 次） |
| `Data` | `Polyline` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Polyline.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\ObjectBase.cs:1`（共 2 文件/2 次） |
| `Data` | `RegexCheckHelper` | `framework/SunEyeVision.Data/Apps.Data.Common/RegexCheckHelper.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data.Common\ImageSaveHelper.cs:2`（共 1 文件/2 次） |
| `Data` | `SectorCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/SectorCaliperROIModel.cs:8` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data\NormalizedSectorCaliperROIModel.cs:1`（共 2 文件/2 次） |
| `Data` | `SeqRectROIModel` | `framework/SunEyeVision.Data/Apps.Data/SeqRectROIModel.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data\NormalizedSeqRectROIModel.cs:1`（共 1 文件/1 次） |
| `Data` | `SevSetMemberBinder` | `framework/SunEyeVision.Data/Apps.Data/SevSetMemberBinder.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Data\Apps.Data\CommonLibExtensions.cs:1`（共 1 文件/1 次） |
| `Data` | `Shape` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Shape.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:4`（共 33 文件/41 次） |
| `Data` | `SimpleRect` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/SimpleRect.cs:5` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser\Object.cs:2`（共 3 文件/4 次） |
| `Data` | `SubTreeNode` | `framework/SunEyeVision.Data/Apps.Data.Common/SubTreeNode.cs:7` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Data\SubTreeNode.cs:2`（共 2 文件/3 次） |
| `Data` | `TabTypeEnum` | `framework/SunEyeVision.Data/Apps.Data/TabTypeEnum.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\Tab.cs:2`（共 3 文件/4 次） |
| `Data` | `TaskAsyncHelper` | `framework/SunEyeVision.Data/Apps.Data.Common/TaskAsyncHelper.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\EnumeraionComDevice.cs:1`（共 2 文件/2 次） |
| `Data` | `Text` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Text.cs:6` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Util\Sev.Util.Security.UI\CryptForm.cs:21`（共 183 文件/300 次） |
| `Data` | `WORKSTATUS` | `framework/SunEyeVision.Data/Apps.Data/WORKSTATUS.cs:3` | `d:/MyWork/SunEyeVision_V2/framework\SunEyeVision.Frontend.Base\Frontend.Base\ProcessStatusArgs.cs:2`（共 1 文件/2 次） |

## 五、C 类：维持黄（121 项）

### C.1 同名巧合但正文不同源（21 项）

| 类型 | 本仓声明 | 查过的目录/不同源说明 |
|---|---|---|
| `IFeature` | `framework/SunEyeVision.AppInterface/Apps.Interface/IFeature.cs:5` | U26 Feature.cs:16 为模块特征数据，本仓 IFeature 接口无正文同源 |
| `IFilter` | `framework/SunEyeVision.AppInterface/Apps.Interface/IFilter.cs:6` | U26 Filter.cs:3 滤镜参数，本仓 IFilter 接口无正文同源 |
| `IParamItem` | `framework/SunEyeVision.AppInterface/Apps.Interface/IParamItem.cs:6` | U26/DOC ParamItem.cs 为 XmlParser 参数项，本仓 IParamItem 接口无正文同源 |
| `IRect` | `framework/SunEyeVision.AppInterface/Apps.Interface/IRect.cs:3` | U26 IVmRect.cs:6/WmRect，本仓 Apps.Interface/IRect 抽象无正文同源 |
| `IRoot` | `framework/SunEyeVision.AppInterface/Apps.Interface/IRoot.cs:3` | U26/DOC Root.cs 为方案根节点，本仓 IRoot 接口无正文同源 |
| `Image` | `framework/SunEyeVision.Util/Sev.Util/WindowsController.cs:12` | U26 HKA_IMAGE/OCR_IMAGE 为 SDK 图像缓冲结构，本仓 WindowsController 内嵌 Image 无正文同源 |
| `ReflectionHelper` | `framework/SunEyeVision.Util/Sev.Util.Reflection/ReflectionHelper.cs:9` | U26 VM.Controls/VM.Controls.Core.Utilities/ReflectionHelper.cs:9 为 Newtonsoft 风格反射帮助，与本仓 Sev.Util.Reflection 正文不同源 |
| `SevException` | `framework/SunEyeVision.Util/Sev.Util.Exeptions/SevException.cs:5` | U26 VmException.cs:12 为 ApplicationException+errorCode+IMVS_PF_GetErrorMsg，本仓 SevException 为纯 Exception 三构造，正文不同源 |
| `StringParser` | `framework/SunEyeVision.Util/Sev.Util/StringParser.cs:7` | DOC CodeBuild/VM.CodeBuild/StringParser.cs:11 为字符串标签解析，与本仓 Sev.Util.StringParser 正文不同源 |
| `BindingHelper` | `framework/SunEyeVision.Utility/Sev.Utility/BindingHelper.cs:6` | U26 HikPcUI.Controls/BindingHelper.cs:6 方法名 BindingPath，正文不同源 |
| `ResourceHelper` | `framework/SunEyeVision.Utility/Sev.Utility/ResourceHelper.cs:5` | U26 VM.Controls/VM.Controls.Core.Utilities/ResourceHelper.cs:7 为 internal LoadResourceStream(Assembly,...)，本仓 public FindResoure(key) 查 MergedDictionaries，正文不同源 |
| `Brush2ColorConverter` | `framework/SunEyeVision.Data/Apps.Data.Common/Brush2ColorConverter.cs:8` | U26 HikPcUI.Commom/Brush2ColorConverter.cs:8 返回 R,G,B 字符串 vs 本仓 #FFFFFFFF 色值，正文不同源 |
| `Circle` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Circle.cs:6` | U26 VM.PlatformSDKCS/Circle.cs:9 为 IBaseData 图形数据（PointF/CenterPoint/Radius），本仓 Shape:ICircle 为 WPF MVVM，正文不同源 |
| `Ellipse` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Ellipse.cs:6` | U26 VM.PlatformSDKCS/Ellipse.cs:9 IBaseData 数据模型，本仓 Shape:IEllipse WPF MVVM，正文不同源 |
| `Line` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Line.cs:6` | U26 VM.PlatformSDKCS/Line.cs:9 IBaseData 数据模型，本仓 Shape:ILine WPF，正文不同源 |
| `Path` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Path.cs:7` | U26 HikPcUI.ImageView/HikPath.xaml.cs:23 WPF Path 控件，本仓 ShapeDefine/Path 数据模型，正文不同源 |
| `Point` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Point.cs:6` | U26 VM.Controls/BaseWindow.cs:78 struct(int x,int y) 与本仓 Shape:IPoint 无正文同源 |
| `PointSet` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/PointSet.cs:7` | U26 ImvsSdkPFSync.cs:3449 ModuleBase 结果集，与本仓 Shape:IPointSet 无正文同源 |
| `Polygon` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Polygon.cs:8` | U26 VM.PlatformSDKCS/Polygon.cs:10 IBaseData 数据模型，本仓 Shape:IPolygon WPF，正文不同源 |
| `RangeValidationRule` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/RangeValidationRule.cs:6` | DOC FrontendUIDesign/FrontendUI.Design.Tool/RangeValidationRule.cs:7 构造依赖 PropInfo，正文不同源 |
| `Rect` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Rect.cs:6` | U26 VM.Controls/BaseWindow.cs:904 struct(left,top,right,bottom)，本仓 Shape:IRectangle WPF，正文不同源 |

### C.2 零外部调用方、无本仓用途正证据（100 项）

说明：三库同名声明零命中；framework 全库（2097 .cs）除自身声明文件外零引用。按判定口径缺少"本仓有调用方用途"双证据之一，无法从正证据证实"本产品新增"，维持黄。下列清查目录：① U26 `analysis/decompiled` 26 子集；② `.testdata/rea`；③ `docs/07-工具逆向/decompiled`；④ 本仓 framework 全部 .cs。

| 组 | 类型 | 本仓声明 | 缺口 |
|---|---|---|---|
| `AppInterface` | `IOpenParamsWindow` | `framework/SunEyeVision.AppInterface/Apps.Interface/IOpenParamsWindow.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `AppInterface` | `IRunCommand` | `framework/SunEyeVision.AppInterface/Apps.Interface/IRunCommand.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `AppInterface` | `ISpecialParam` | `framework/SunEyeVision.AppInterface/Apps.Interface/ISpecialParam.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `AppInterface` | `IStandValue` | `framework/SunEyeVision.AppInterface/Apps.Interface/IStandValue.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `AppInterface` | `IValveTrigger` | `framework/SunEyeVision.AppInterface/Apps.Interface/IValveTrigger.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `APIConstants` | `framework/SunEyeVision.Util/Sev.Util/APIConstants.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `APIErrors` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/APIErrors.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `BinSerializer` | `framework/SunEyeVision.Util/Sev.Util.Serialize/BinSerializer.cs:8` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `BracketBitUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes.BracketUserTypes/BracketBitUserType.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `BracketIntUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes.BracketUserTypes/BracketIntUserType.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `BracketLongUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes.BracketUserTypes/BracketLongUserType.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `BracketUIntUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes.BracketUserTypes/BracketUIntUserType.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `BracketULongUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes.BracketUserTypes/BracketULongUserType.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `ByteUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/ByteUserType.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `CommModemStatusFlags` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/CommModemStatusFlags.cs:6` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `CryptForm` | `framework/SunEyeVision.Util/Sev.Util.Security.UI/CryptForm.cs:11` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `DataBits` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/DataBits.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `DataExportUtil` | `framework/SunEyeVision.Util/Sev.Util/DataExportUtil.cs:9` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `DateUtil` | `framework/SunEyeVision.Util/Sev.Util/DateUtil.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `DtrControlFlags` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/DCB.cs:11` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `EventFlags` | `framework/SunEyeVision.Util/Sev.Util/EventFlags.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `ExpEvaluator` | `framework/SunEyeVision.Util/Sev.Util.ExpEvalTS2/ExpEvaluator.cs:6` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `FloatUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/FloatUserType.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `FuncSortType` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/MatlabFunc.cs:8` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `GradientFilledButton` | `framework/SunEyeVision.Util/Sev.Util/GradientFilledButton.cs:8` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `HandshakeCtsRts` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/HandshakeCtsRts.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `HandshakeDsrDtr` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/HandshakeDsrDtr.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `HandshakeNone` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/HandshakeNone.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `HandshakeXonXoff` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/HandshakeXonXoff.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `ImageUtil` | `framework/SunEyeVision.Util/SevUtil.Util/ImageUtil.cs:14` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `ListUtil` | `framework/SunEyeVision.Util/Sev.Util/ListUtil.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `MathTool` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/MathTool.cs:6` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `MatlabFunc` | `framework/SunEyeVision.Util/Sev.Util.MathUtil/MatlabFunc.cs:6` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `OVERLAPPED` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/OVERLAPPED.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `PlatformException` | `framework/SunEyeVision.Util/Sev.Util.Exeptions/PlatformException.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `ReflectionExplore` | `framework/SunEyeVision.Util/Sev.Util.Reflection/ReflectionExplore.cs:9` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `RsaCryptHelper` | `framework/SunEyeVision.Util/Sev.Util.Security/RsaCryptHelper.cs:8` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `RtsControlFlags` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/DCB.cs:18` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `SerializationUnit` | `framework/SunEyeVision.Util/Sev.Util.Model/SerializationUnit.cs:7` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `StringUserType` | `framework/SunEyeVision.Util/Sev.Util.UserTypes/StringUserType.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `Sundry` | `framework/SunEyeVision.Util/Sev.Util/Sundry.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `SystemTime` | `framework/SunEyeVision.Util/Sev.Util/SystemTime.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `UnReverseDataConverter` | `framework/SunEyeVision.Util/Sev.Util.Converter/UnReverseDataConverter.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `ValidateUtil` | `framework/SunEyeVision.Util/Sev.Util/ValidateUtil.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `WinApiWrapper` | `framework/SunEyeVision.Util/Sev.Util/WinApiWrapper.cs:7` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `WindowsController` | `framework/SunEyeVision.Util/Sev.Util/WindowsController.cs:10` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `XmlUtil3D` | `framework/SunEyeVision.Util/SevUtil.Util/XmlUtil3D.cs:8` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `commFlags` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/CommStat.cs:11` | 三库零同名声明 + 本仓零外部调用方 |
| `Util` | `ctrlBit` | `framework/SunEyeVision.Util/Sev.Util.CommDataType/DCB.cs:27` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `ApplicationDispatcherInvoker` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance.Wpf/ApplicationDispatcherInvoker.cs:7` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `Base64Helper` | `framework/SunEyeVision.Utility/Sev.Utility/Base64Helper.cs:9` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `BrowserUtil` | `framework/SunEyeVision.Utility/Sev.Utility/BrowserUtil.cs:12` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `CheckAdditionManager` | `framework/SunEyeVision.Utility/Sev.Utility/CheckAdditionManager.cs:6` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `ChoiceIndex` | `framework/SunEyeVision.Utility/Sev.Utility/SmartThreadPool.cs:14` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `CommonHelper` | `framework/SunEyeVision.Utility/Sev.Utility/CommonHelper.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `CompanionProcessLauncher` | `framework/SunEyeVision.Utility/Sev.Utility/CompanionProcessLauncher.cs:12` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `CreatModel` | `framework/SunEyeVision.Utility/Sev.Utility/CreatModel.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `IPCRemoteService` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance.Remoting/RemotingStrategy.cs:15` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `MiniDumpExceptionInformation` | `framework/SunEyeVision.Utility/Sev.Utility/MiniDumpUtil.cs:10` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `MiniDumpUtil` | `framework/SunEyeVision.Utility/Sev.Utility/MiniDumpUtil.cs:7` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `MulticastIP` | `framework/SunEyeVision.Utility/Sev.Utility/MulticastIP.cs:8` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `PipeArgumentsDeliveryStrategy` | `framework/SunEyeVision.Utility/Sev.Utility.SingleInstance/PipeDeliveryStrategy.cs:16` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `PipeDeliveryStrategyFactory` | `framework/SunEyeVision.Utility/Sev.Utility.SingleInstance/PipeDeliveryStrategy.cs:110` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `PriorityQueueEnumerator` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/PriorityQueue.cs:9` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `RemotingStrategyFactory` | `framework/SunEyeVision.Utility/WindowsRecipes.TaskbarSingleInstance.Remoting/RemotingStrategyFactory.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `STPInstancePerformanceCounters` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/STPInstancePerformanceCounters.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `ThreadEntry` | `framework/SunEyeVision.Utility/Sev.Utility/SmartThreadPool.cs:19` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `WaiterEntry` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItemsQueue.cs:8` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `WorkItemResult` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItem.cs:16` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `WorkItemState` | `framework/SunEyeVision.Utility/Sev.Utility.Internal/WorkItem.cs:8` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `XmlDictionary` | `framework/SunEyeVision.Utility/Sev.Utility/XmlDictionary.cs:12` | 三库零同名声明 + 本仓零外部调用方 |
| `Utility` | `internalDemo` | `framework/SunEyeVision.Utility/Sev.Utility.ThreadPoolService/internalDemo.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `AlgorithmInfo` | `framework/SunEyeVision.Data/Apps.Data/AlgorithmInfo.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `BindingCollection` | `framework/SunEyeVision.Data/Apps.Data/BindingCollection.cs:6` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `Box3DROIModel` | `framework/SunEyeVision.Data/Apps.Data/Box3DROIModel.cs:7` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `ColorToIntConverter` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/ColorToIntConverter.cs:8` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `CommonLibExtensions` | `framework/SunEyeVision.Data/Apps.Data/CommonLibExtensions.cs:12` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `DefaultDynamicObject` | `framework/SunEyeVision.Data/Apps.Data/DefaultDynamicObject.cs:8` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `EularPoseData` | `framework/SunEyeVision.Data/Apps.Data/EularPoseData.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `ExpressionHelper` | `framework/SunEyeVision.Data/Apps.Data.Common/ExpressionHelper.cs:7` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `FunctionKeyDefine` | `framework/SunEyeVision.Data/Apps.Data/FunctionKeyDefine.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `GroupIndexConverter` | `framework/SunEyeVision.Data/Apps.Data.Common/GroupIndexConverter.cs:7` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `GroupItemInfo` | `framework/SunEyeVision.Data/Apps.Data/GroupItemInfo.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `ImageFeatureName` | `framework/SunEyeVision.Data/Apps.Data/ImageFeatureName.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `ImageSaveHelper` | `framework/SunEyeVision.Data/Apps.Data.Common/ImageSaveHelper.cs:18` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `ItemData` | `framework/SunEyeVision.Data/Apps.Data/ItemData.cs:6` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `LengthValidationRule` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/LengthValidationRule.cs:6` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `MenueItemData` | `framework/SunEyeVision.Data/Apps.Data/MenueItemData.cs:8` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `MultiPoint` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/MultiPoint.cs:6` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `NormalizedPolygonCaliperROIModel` | `framework/SunEyeVision.Data/Apps.Data/NormalizedPolygonCaliperROIModel.cs:6` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `Point3F` | `framework/SunEyeVision.Data/Apps.Data/ImageData.cs:20` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `PointCloudShapeDefine` | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/PointCloudShapeDefine.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `PolylineROIModel` | `framework/SunEyeVision.Data/Apps.Data/PolylineROIModel.cs:9` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `PropertyManager` | `framework/SunEyeVision.Data/Apps.Data/PropertyManager.cs:6` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `ROIExtension` | `framework/SunEyeVision.Data/Apps.Data/ROIExtension.cs:6` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `RoundedRectROIModel` | `framework/SunEyeVision.Data/Apps.Data/RoundedRectROIModel.cs:6` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `SevGetMemberBinder` | `framework/SunEyeVision.Data/Apps.Data/SevGetMemberBinder.cs:6` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `SinglePathPointROIModel` | `framework/SunEyeVision.Data/Apps.Data/SinglePathPointROIModel.cs:3` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `ToolROIModel` | `framework/SunEyeVision.Data/Apps.Data/ToolROIModel.cs:5` | 三库零同名声明 + 本仓零外部调用方 |
| `Data` | `ValueTypeEnum` | `framework/SunEyeVision.Data/Apps.Data/ValueTypeEnum.cs:3` | 三库零同名声明 + 本仓零外部调用方 |

## 六、Y4 收敛判定

- 361 项中：可转绿* 14、本产品新增放行 226、维持黄 121。
- 若主对话采纳"A 转绿* + B 放行"，Y4 可收敛为绿*，余 121 项维持黄（有 21 项同名异源已定位原厂件但正文不同源，100 项零调用方需业务确认是否删除/保留）。
- 重点复查结论：`Hik*RoiParameter → *ROIModel` 中立化改名为本轮最大翻案组（约 13 项），系 Y3/Y9 漏查改名后原名的同类教训；已逐项附原厂 file:line。
