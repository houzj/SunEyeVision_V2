# 控件侧迁移工具（utilities/migrate）

本目录放「原厂模块面板 → 本仓控件」的机械迁移工具：

| 文件 | 用途 |
|---|---|
| `Invoke-ControlXamlMigration.ps1` | 反编译 `<模块>Control.dll` → 改名/资源映射 → 落盘或 `-DryRun` 报告未解析引用 |
| `control-rename-map.json` | 控件侧改名/资源映射表（命名空间、程序集、xmlns、类型、成员、元素前缀、资源） |
| `Import-ManagedPanel.ps1` / `Import-DeclarationPackage.ps1` | 托管面板与声明包导入 |
| `rename-table.json` | 早期工具侧改名表（与控件侧映射表分开维护） |

---

# 一、控件侧垫层与改名映射（T165）

## 1. 要解决的问题

原厂 164 个模块包里有 65 个带专属 `<模块>Control.dll`。反编译出来的面板除了引用模块自己的类型，
还会引用一批**控件侧框架类型**（`VM.ModuleControl`、`VM.Controls`、`VMControls.*`、`HikPcUI.*`、
`HikExternalCall.*`、`ModelCommonHelper`），这些类型不在模块包里，本仓有的没迁、有的改了名、
有的签名不同。结果是每迁一个面板都要重踩一遍同一批编译错误
（`NameValueItem` / `IVmModule` 未找到、`DelegateCommand<T>` 非泛型、`setBtn` 重复定义、MC6023 等）。

现在把这些类型集中到垫层工程 `framework/SunEyeVision.ControlCompat`，改名规则集中到
`control-rename-map.json`，面板迁移流程收敛为：**反编译 → 跑脚本 → 看「未解析引用」清单 → 补该补的**。

## 2. 外部类型清单（三个面板 DLL 的 TypeRef 全量）

统计口径：对 `IMVSInspectModuControl.dll`、`IMVSMarkInspModuControl.dll`、`IMVSMarkInspModuVAControl.dll`
读元数据 TypeRef 表（`System.Reflection.Metadata`），剔除 BCL/WPF（mscorlib、PresentationFramework、
PresentationCore、WindowsBase、System.*），去重后 **111 个外部类型**：本仓已有同名同命名空间 **77 个**，
缺 **34 个** = 本仓改名 13 + 换命名空间 1 + NuGet 提供 3 + 垫层 15 + 不垫层 2（T173 把 ModuleCommonMethodMgr 从「不垫层」移入垫层）。

原厂 DLL 位置：
`C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\DefectDetection\{IMVSInspectModu|IMVSMarkInspModu|IMVSMarkInspModuVA}\*.dll`

| # | 原厂类型（命名空间.类型） | 原厂程序集 | 本仓现状 | 处理 |
|---|---|---|---|---|
| 1 | `Apps.BaseLog.ILog` | Apps.BaseLog | 有：`framework\SunEyeVision.BaseLog\Apps.BaseLog\ILog.cs:6` | 本仓已有（同名同命名空间，直接用） |
| 2 | `Apps.Data.CrossROIModel` | Apps.Data | 有：`framework\SunEyeVision.Data\Apps.Data\CrossROIModel.cs:7` | 本仓已有（同名同命名空间，直接用） |
| 3 | `Apps.Data.ImageData` | Apps.Data | 有：`framework\SunEyeVision.Data\Apps.Data\ImageData.cs:18` | 本仓已有（同名同命名空间，直接用） |
| 4 | `Apps.Data.MPixelFormat` | Apps.Data | 有：`framework\SunEyeVision.Data\Apps.Data\MPixelFormat.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 5 | `Apps.Data.RoiBaseParameter` | Apps.Data | 有：`framework\SunEyeVision.Data\Apps.Data\RoiBaseParameter.cs:12` | 本仓已有（同名同命名空间，直接用） |
| 6 | `Apps.Data.SectorROIModel` | Apps.Data | 有：`framework\SunEyeVision.Data\Apps.Data\SectorROIModel.cs:9` | 本仓已有（同名同命名空间，直接用） |
| 7 | `Apps.Data.ToolROIModel` | Apps.Data | 有：`framework\SunEyeVision.Data\Apps.Data\ToolROIModel.cs:5` | 本仓已有（同名同命名空间，直接用） |
| 8 | `Apps.Data.Common.ImageSaveOpenCvHelper` | Apps.Data | 有：`framework\SunEyeVision.Data\Apps.Data.Common\ImageSaveOpenCvHelper.cs:29` | 本仓已有（同名同命名空间，直接用） |
| 9 | `Apps.Data.ShapeDefine.MicroPoint` | Apps.Data | 有：`framework\SunEyeVision.Data\Apps.Data.ShapeDefine\MicroPoint.cs:6` | 本仓已有（同名同命名空间，直接用） |
| 10 | `Apps.Data.ShapeDefine.MultiPoint` | Apps.Data | 有：`framework\SunEyeVision.Data\Apps.Data.ShapeDefine\MultiPoint.cs:6` | 本仓已有（同名同命名空间，直接用） |
| 11 | `Apps.Data.ShapeDefine.Rect` | Apps.Data | 有：`framework\SunEyeVision.Data\Apps.Data.ShapeDefine\Rect.cs:6` | 本仓已有（同名同命名空间，直接用） |
| 12 | `Apps.Data.ShapeDefine.Shape` | Apps.Data | 有：`framework\SunEyeVision.Data\Apps.Data.ShapeDefine\Shape.cs:7` | 本仓已有（同名同命名空间，直接用） |
| 13 | `Apps.Data.ShapeDefine.Text` | Apps.Data | 有：`framework\SunEyeVision.Data\Apps.Data.ShapeDefine\Text.cs:6` | 本仓已有（同名同命名空间，直接用） |
| 14 | `Apps.ErrorCode.ErrorCodeInfo` | Apps.ErrorCode | 有：`framework\SunEyeVision.ErrorCode\SunEyeVision.ErrorCode\ErrorCodeInfo.cs:12` | 本仓已有（同名同命名空间，直接用） |
| 15 | `Apps.Interface.IOwner` | Apps.Interface | 有：`framework\SunEyeVision.AppInterface\Apps.Interface\IOwner.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 16 | `Apps.Interface.IRunService` | Apps.Interface | 有：`framework\SunEyeVision.AppInterface\Apps.Interface\IRunService.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 17 | `Apps.Localization.AppLocalizationService` | Apps.Localization | 有：`framework\SunEyeVision.Localization\SunEyeVision.Localization\AppLocalizationService.cs:12` | 本仓已有（同名同命名空间，直接用） |
| 18 | `Apps.Log.LogHelper` | Apps.Log | 有：`framework\SunEyeVision.Log\LogHelper.cs:14` | 本仓已有（同名同命名空间，直接用） |
| 19 | `Apps.XmlParser.ParamTab.AlgorithmTabRoot` | Apps.XmlParser | 有：`framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\AlgorithmTabRoot.cs:27` | 本仓已有（同名同命名空间，直接用） |
| 20 | `Apps.XmlParser.ParamTab.Boolean` | Apps.XmlParser | 有：`framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\Boolean.cs:9` | 本仓已有（同名同命名空间，直接用） |
| 21 | `Apps.XmlParser.ParamTab.ButtonSelecter` | Apps.XmlParser | 有：`framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ButtonSelecter.cs:18` | 本仓已有（同名同命名空间，直接用） |
| 22 | `Apps.XmlParser.ParamTab.Enumeration` | Apps.XmlParser | 有：`framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\Enumeration.cs:9` | 本仓已有（同名同命名空间，直接用） |
| 23 | `Apps.XmlParser.ParamTab.EnumerationG` | Apps.XmlParser | 有：`framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\EnumerationG.cs:5` | 本仓已有（同名同命名空间，直接用） |
| 24 | `Apps.XmlParser.ParamTab.Float` | Apps.XmlParser | 有：`framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\Float.cs:7` | 本仓已有（同名同命名空间，直接用） |
| 25 | `Apps.XmlParser.ParamTab.Integer` | Apps.XmlParser | 有：`framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\Integer.cs:7` | 本仓已有（同名同命名空间，直接用） |
| 26 | `Apps.XmlParser.ParamTab.NameValueItem` | Apps.XmlParser | 有：`framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\NameValueItem.cs:29` | 本仓已有（同名同命名空间，直接用） |
| 27 | `Apps.XmlParser.ParamTab.ROISelecter` | Apps.XmlParser | 有：`framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\ROISelecter.cs:28` | 本仓已有（同名同命名空间，直接用） |
| 28 | `Apps.XmlParser.ParamTab.Setter` | Apps.XmlParser | 有：`framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\Setter.cs:7` | 本仓已有（同名同命名空间，直接用） |
| 29 | `Apps.XmlParser.ParamTab.Trigger` | Apps.XmlParser | 有：`framework\SunEyeVision.XmlParser\Apps.XmlParser.ParamTab\Trigger.cs:12` | 本仓已有（同名同命名空间，直接用） |
| 30 | `Apps.XmlUI.ParamListView` | Apps.XmlUI | 有：`controls\SunEyeVision.XmlUi\Apps.XmlUI\ParamListView.xaml.cs:9` | 本仓已有（同名同命名空间，直接用） |
| 31 | `ModelCommonHelper.EncryptionAndDecryptionHelper` | ModelCommonHelper | 无同名 | 垫层 SunEyeVision.ControlCompat |
| 32 | `Mvvm.Commands.DelegateCommand` | Mvvm | 无同名 | NuGet Mvvm 1.0.4（含泛型 DelegateCommand&lt;T&gt;） |
| 33 | `Mvvm.Commands.DelegateCommand`1` | Mvvm | 无同名 | NuGet Mvvm 1.0.4（含泛型 DelegateCommand&lt;T&gt;） |
| 34 | `OpenCvSharp.Mat` | OpenCvSharp | 无同名 | NuGet OpenCvSharp4 4.13 |
| 35 | `VM.Controls.BaseWindow` | VM.Controls | 有：`controls\SunEyeVision.Controls\SevControls\BaseWindow.cs:31` | 本仓已有（同名同命名空间，直接用） |
| 36 | `VM.Controls.DialogResult` | VM.Controls | 有：`controls\SunEyeVision.Controls\SevControls\DialogResult.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 37 | `VM.Controls.HikMenuItem` | VM.Controls | 无同名 | 改名 → SevMenuItem |
| 38 | `VM.Controls.HikMessageBox` | VM.Controls | 无同名 | 改名 → SevMessageBox |
| 39 | `VM.Controls.IconMenuItem` | VM.Controls | 有：`controls\SunEyeVision.Controls\SevControls\IconMenuItem.cs:8` | 本仓已有（同名同命名空间，直接用） |
| 40 | `VM.Controls.MessageButtons` | VM.Controls | 有：`controls\SunEyeVision.Controls\SevControls\MessageButtons.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 41 | `VM.Controls.MessageIcons` | VM.Controls | 有：`controls\SunEyeVision.Controls\SevControls\MessageIcons.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 42 | `VM.Utility.UIHelper` | VM.Controls | 有：`controls\SunEyeVision.Controls\SevUtility\UIHelper.cs:7` | 本仓已有（同名同命名空间，直接用） |
| 43 | `VM.Core.VmFrameTreeBase` | VM.Core | 无同名 | 改名 → SevFrameTreeBase |
| 44 | `VM.Core.VmIO` | VM.Core | 无同名 | 改名 → SevIO |
| 45 | `VM.Core.VmModule` | VM.Core | 无同名 | 改名 → SevModule |
| 46 | `HikExternalCall.ImageProcess.ImageProcessManager` | VM.ExternalCall | 无同名 | 命名空间映射 → PcUi.ImageView，并把 GetMono8ImageData 由 private 放开为 public |
| 47 | `HikExternalCall.PatCreate.CREATE_PAT_INPUT_INFO` | VM.ExternalCall | 无同名 | 垫层 SunEyeVision.ExternalCall.PatCreate |
| 48 | `HikExternalCall.PatCreate.CREATE_PAT_OUTPUT_INFO` | VM.ExternalCall | 无同名 | 垫层 SunEyeVision.ExternalCall.PatCreate |
| 49 | `HikExternalCall.PatCreate.FILTER_EDGEPOINT_INFO` | VM.ExternalCall | 无同名 | 垫层 SunEyeVision.ExternalCall.PatCreate（short 字段，按原厂） |
| 50 | `HikExternalCall.PatCreate.FILTER_EDGEPOINT_LIST` | VM.ExternalCall | 无同名 | 垫层 SunEyeVision.ExternalCall.PatCreate（100000 点定容） |
| 51 | `HikExternalCall.PatCreate.PatCreateManager` | VM.ExternalCall | 无同名 | 垫层 SunEyeVision.ExternalCall.PatCreate（原生库未部署，显式 NotSupported） |
| 52 | `VM.ModuleControl.FeaturepatMatchDataBase` | VM.ModuleControl | 无同名 | 不垫层：FeatureMatch 域类型；项目内已有（XmlUi/ModuleControls/FeaturepatMatchDataBase.cs） |
| 53 | `VM.ModuleControl.FeaturepatMatchDialogData` | VM.ModuleControl | 无同名 | 不垫层：同上（XmlUi/ModuleControls/InspectCompatShims.cs） |
| 54 | `VM.ModuleControl.FullScreen` | VM.ModuleControl | 有：垫层 `framework\SunEyeVision.ControlCompat\ModuleControl\FullScreen.cs:18`（原 FeatureMatchUI 同类型副本已由 T168 删除） | 垫层 SunEyeVision.ModuleControl |
| 55 | `VM.ModuleControl.GuideButton` | VM.ModuleControl | 无同名 | 垫层 SunEyeVision.ModuleControl |
| 56 | `VM.ModuleControl.ImageEntity` | VM.ModuleControl | 无同名 | 垫层 SunEyeVision.ModuleControl |
| 57 | `VM.ModuleControl.MVBI_BOX_F` | VM.ModuleControl | 无同名 | 垫层 SunEyeVision.ModuleControl |
| 58 | `VM.ModuleControl.ModelTrainStep` | VM.ModuleControl | 无同名 | 垫层 SunEyeVision.ModuleControl |
| 59 | `VM.ModuleControl.ModuleCommonMethodMgr` | VM.ModuleControl | 有：垫层 `framework\SunEyeVision.ControlCompat\ModuleControl\ModuleCommonMethodMgr.cs`（T173 按原厂完整实现，面板直接调用） | 垫层 SunEyeVision.ModuleControl |
| 60 | `VM.ModuleControl.ModuleDefine` | VM.ModuleControl | 无同名 | 垫层 SunEyeVision.ModuleControl |
| 61 | `VM.ModuleControl.ProgressDialog` | VM.ModuleControl | 无同名 | 垫层 SunEyeVision.ModuleControl |
| 62 | `VM.ModuleControl.ProgressDialogContext` | VM.ModuleControl | 无同名 | 垫层 SunEyeVision.ModuleControl |
| 63 | `VM.ModuleControl.ResultOverviewPopupButton` | VM.ModuleControl | 无同名 | 垫层 SunEyeVision.ModuleControl |
| 64 | `VM.ModuleControl.Controls.FeatureMatch.FeatureMathSectorROIModel` | VM.ModuleControl | 有：`controls\SunEyeVision.FeatureMatchUI\SevFeatureMatchUI\FeatureMatch\FeatureMathSectorROIModel.cs:6` | 本仓已有（同名同命名空间，直接用） |
| 65 | `HikPcUI.Commom.SuperImageButton` | VM.PcUI | 有：`controls\SunEyeVision.PcUi\SevPcUI.Commom\SuperImageButton.xaml.cs:7` | 本仓已有（同名同命名空间，直接用） |
| 66 | `HikPcUI.ImageView.Byte2ImageSource` | VM.PcUI | 有：`controls\SunEyeVision.PcUi\SevPcUI.ImageView\Byte2ImageSource.cs:16` | 本仓已有（同名同命名空间，直接用） |
| 67 | `HikPcUI.ImageView.HikCoverCircleRoiParameter` | VM.PcUI | 无同名 | 改名 → SevCoverCircleRoiParameter |
| 68 | `HikPcUI.ImageView.HikCoverRoiParameter` | VM.PcUI | 无同名 | 改名 → SevCoverRoiParameter |
| 69 | `HikPcUI.ImageView.HikCross` | VM.PcUI | 无同名 | 改名 → SevCross |
| 70 | `HikPcUI.ImageView.HikImageView` | VM.PcUI | 无同名 | 改名 → SevImageView |
| 71 | `HikPcUI.ImageView.HikPolygonRoiParameter` | VM.PcUI | 无同名 | 改名 → SevPolygonRoiParameter |
| 72 | `HikPcUI.ImageView.MVBPATMATCH_EDGEPOINT_OUT` | VM.PcUI | 有：`controls\SunEyeVision.PcUi\SevPcUI.ImageView\MVBPATMATCH_EDGEPOINT_OUT.cs:6` | 本仓已有（同名同命名空间，直接用） |
| 73 | `HikPcUI.ImageView.PolygonPoint` | VM.PcUI | 有：`controls\SunEyeVision.PcUi\SevPcUI.ImageView\PolygonPoint.cs:6` | 本仓已有（同名同命名空间，直接用） |
| 74 | `HikPcUI.ImageView.ROITypeUIEnum` | VM.PcUI | 有：`controls\SunEyeVision.PcUi\SevPcUI.ImageView\ROITypeUIEnum.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 75 | `HikPcUI.ImageView.RoiParameter` | VM.PcUI | 有：`controls\SunEyeVision.PcUi\SevPcUI.ImageView\RoiParameter.cs:11` | 本仓已有（同名同命名空间，直接用） |
| 76 | `HikPcUI.ImageView.RoiUIType` | VM.PcUI | 有：`controls\SunEyeVision.PcUi\SevPcUI.ImageView\RoiUIType.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 77 | `HikPcUI.ImageView.Rubber2` | VM.PcUI | 有：`controls\SunEyeVision.PcUi\SevPcUI.ImageView\Rubber2.xaml.cs:14` | 本仓已有（同名同命名空间，直接用） |
| 78 | `HikPcUI.ListView.SliderArrangeBase` | VM.PcUI | 有：`controls\SunEyeVision.PcUi\SevPcUI.ListView\SliderArrangeBase.cs:10` | 本仓已有（同名同命名空间，直接用） |
| 79 | `HikPcUI.ListView.SliderArrangeFloat` | VM.PcUI | 有：`controls\SunEyeVision.PcUi\SevPcUI.ListView\SliderArrangeFloat.xaml.cs:10` | 本仓已有（同名同命名空间，直接用） |
| 80 | `VM.PlatformSDKCS.StringUtil` | VM.PlatformSDKCS | 有：`framework\SunEyeVision.PlatformSDKCS\Sev.PlatformSDKCS\StringUtil.cs:8` | 本仓已有（同名同命名空间，直接用） |
| 81 | `VM.PlatformSDKCS.VmException` | VM.PlatformSDKCS | 无同名 | 改名 → SevCoreException |
| 82 | `Hik.Util.Model.SerializationUnit` | VM.Util | 有：`framework\SunEyeVision.Util\Sev.Util.Model\SerializationUnit.cs:7` | 本仓已有（同名同命名空间，直接用） |
| 83 | `VM.Utility.ConfigurationHelper` | VM.Utility | 有：`framework\SunEyeVision.Utility\Sev.Utility\ConfigurationHelper.cs:14` | 本仓已有（同名同命名空间，直接用） |
| 84 | `VM.Utility.CreatModel` | VM.Utility | 有：`framework\SunEyeVision.Utility\Sev.Utility\CreatModel.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 85 | `Hik.Xml.BaseNode` | VM.Xml | 有：`framework\SunEyeVision.Xml\Sev.Xml\BaseNode.cs:22` | 本仓已有（同名同命名空间，直接用） |
| 86 | `Hik.Xml.IParentNode` | VM.Xml | 有：`framework\SunEyeVision.Xml\Sev.Xml\IParentNode.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 87 | `VMBaseControls.ImageViewBox` | VMBaseControls | 有：`controls\SunEyeVision.BaseControls\SevBaseControls\ImageViewBox.xaml.cs:30` | 本仓已有（同名同命名空间，直接用） |
| 88 | `VMBaseControls.Base.ImageView.RubberControl` | VMBaseControls | 有：`controls\SunEyeVision.BaseControls\SevBaseControls.Base.ImageView\RubberControl.xaml.cs:14` | 本仓已有（同名同命名空间，直接用） |
| 89 | `VMBaseControls.Base.ImageView.Shape.DrawShapeHelper` | VMBaseControls | 有：`controls\SunEyeVision.BaseControls\SevBaseControls.Base.ImageView.Shape\DrawShapeHelper.cs:12` | 本仓已有（同名同命名空间，直接用） |
| 90 | `VMControls.BaseInterface.IParamsConfig` | VMControls.BaseInterface | 有：`controls\SunEyeVision.Controls.BaseInterface\IParamsConfig.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 91 | `VMControls.BaseInterface.IUserBytesData` | VMControls.BaseInterface | 有：`controls\SunEyeVision.Controls.BaseInterface\IUserBytesData.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 92 | `VMControls.BaseInterface.IUserStringData` | VMControls.BaseInterface | 有：`controls\SunEyeVision.Controls.BaseInterface\IUserStringData.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 93 | `VMControls.Interface.IUnRedoService` | VMControls.Interface | 有：`controls\SunEyeVision.Controls.Interface\SevControls.Interface\IUnRedoService.cs:7` | 本仓已有（同名同命名空间，直接用） |
| 94 | `VMControls.Interface.IUserData` | VMControls.Interface | 有：`controls\SunEyeVision.Controls.Interface\SevControls.Interface\IUserData.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 95 | `VMControls.Interface.IVMRun` | VMControls.Interface | 无同名 | 改名 → ISevRun |
| 96 | `VMControls.Interface.IVmModule` | VMControls.Interface | 无同名 | 改名 → ISevModule（成员逐条一致，见证据） |
| 97 | `VMControls.Interface.Ioc` | VMControls.Interface | 有：`controls\SunEyeVision.Controls.Interface\SevControls.Interface\Ioc.cs:9` | 本仓已有（同名同命名空间，直接用） |
| 98 | `VMControls.Interface.ValueEventArgs` | VMControls.Interface | 有：`controls\SunEyeVision.Controls.Interface\SevControls.Interface\ValueEventArgs.cs:5` | 本仓已有（同名同命名空间，直接用） |
| 99 | `VMControls.RenderInterface.ICrossROI` | VMControls.RenderInterface | 有：`controls\SunEyeVision.Controls.RenderInterface\ICrossROI.cs:6` | 本仓已有（同名同命名空间，直接用） |
| 100 | `VMControls.RenderInterface.IImageData` | VMControls.RenderInterface | 有：`controls\SunEyeVision.Controls.RenderInterface\IImageData.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 101 | `VMControls.RenderInterface.IMicroPoint` | VMControls.RenderInterface | 有：`controls\SunEyeVision.Controls.RenderInterface\IMicroPoint.cs:5` | 本仓已有（同名同命名空间，直接用） |
| 102 | `VMControls.RenderInterface.IMultiPoint` | VMControls.RenderInterface | 有：`controls\SunEyeVision.Controls.RenderInterface\IMultiPoint.cs:5` | 本仓已有（同名同命名空间，直接用） |
| 103 | `VMControls.RenderInterface.IOutlinePoint` | VMControls.RenderInterface | 有：`controls\SunEyeVision.Controls.RenderInterface\IOutlinePoint.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 104 | `VMControls.RenderInterface.IPolygonROI` | VMControls.RenderInterface | 有：`controls\SunEyeVision.Controls.RenderInterface\IPolygonROI.cs:7` | 本仓已有（同名同命名空间，直接用） |
| 105 | `VMControls.RenderInterface.IROI` | VMControls.RenderInterface | 有：`controls\SunEyeVision.Controls.RenderInterface\IROI.cs:6` | 本仓已有（同名同命名空间，直接用） |
| 106 | `VMControls.RenderInterface.IROIUIType` | VMControls.RenderInterface | 有：`controls\SunEyeVision.Controls.RenderInterface\IROIUIType.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 107 | `VMControls.RenderInterface.IRectangle` | VMControls.RenderInterface | 有：`controls\SunEyeVision.Controls.RenderInterface\IRectangle.cs:5` | 本仓已有（同名同命名空间，直接用） |
| 108 | `VMControls.RenderInterface.IShape` | VMControls.RenderInterface | 有：`controls\SunEyeVision.Controls.RenderInterface\IShape.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 109 | `VMControls.RenderInterface.IShapeBase` | VMControls.RenderInterface | 有：`controls\SunEyeVision.Controls.RenderInterface\IShapeBase.cs:3` | 本仓已有（同名同命名空间，直接用） |
| 110 | `VMControls.RenderInterface.RoiEventArgs` | VMControls.RenderInterface | 有：`controls\SunEyeVision.Controls.RenderInterface\RoiEventArgs.cs:5` | 本仓已有（同名同命名空间，直接用） |
| 111 | `VMControls.RenderInterface.RoiWithTagEventArgs` | VMControls.RenderInterface | 有：`controls\SunEyeVision.Controls.RenderInterface\RoiWithTagEventArgs.cs:3` | 本仓已有（同名同命名空间，直接用） |

> 只在 XAML 里出现、不在 DLL TypeRef 表里的元素类型（同样要处理）：
> `moduleLayout:PxSlider`（原厂在 VM.ModuleControl.dll，本仓落在 PcUi 程序集 → 见 `elementMoves`）、
> `controls:HikContextMenu`（→ `SevContextMenu`）。

## 3. 垫层工程 `framework/SunEyeVision.ControlCompat`

依赖边界：只引用 `SunEyeVision.Core`、`SunEyeVision.Data`、`SunEyeVision.Contracts`
（Core 已传递带入 Utility / ExternalCall / PlatformSDKCS / Controls.* 等框架程序集），**不引用任何具体控件工程**。

中性命名（rule-026：不出现 VM / Hik / VisionMaster）：

| 垫层类型（全名） | 原厂类型 | 证据（原厂程序集 + 反编译文件:行号） |
|---|---|---|
| `SunEyeVision.ModuleControl.ModelTrainStep` | `VM.ModuleControl.ModelTrainStep` | myLibs\VM.ModuleControl.dll → `ModelTrainStep.cs:1-16`（含 DetectTarget/BatchTrain/FinePositioning/AddMask 别名） |
| `SunEyeVision.ModuleControl.GuideButton` | `VM.ModuleControl.GuideButton` | 同上 → `GuideButton.cs:1-80`（5 个依赖属性 + ModelTrainStep 普通属性） |
| `SunEyeVision.ModuleControl.ProgressDialogContext` | `VM.ModuleControl.ProgressDialogContext` | 同上 → `ProgressDialogContext.cs:1-84`（属性名是 `Msg`，默认「正在加载」/0/true） |
| `SunEyeVision.ModuleControl.ProgressDialog` | `VM.ModuleControl.ProgressDialog` | 同上 → `ProgressDialog.xaml` + `ProgressDialog.xaml.cs:1-86`（原厂 XAML 原样迁移，含等待动画/渐变底/阴影） |
| `SunEyeVision.ModuleControl.ModuleDefine` | `VM.ModuleControl.ModuleDefine` | 同上 → `ModuleDefine.cs:1-46`（RECT_ROI_SIZE = SizeOf(MVBI_BOX_F)） |
| `SunEyeVision.ModuleControl.MVBI_BOX_F` | `VM.ModuleControl.MVBI_BOX_F` | 同上 → `MVBI_BOX_F.cs:1-58`（5×float；GetBoxesWithNum 头 4 字节为条数） |
| `SunEyeVision.ModuleControl.ImageEntity` | `VM.ModuleControl.ImageEntity` | 同上 → `ImageEntity.cs:1-215` |
| `SunEyeVision.ModuleControl.FullScreen` | `VM.ModuleControl.FullScreen` | 同上 → `FullScreen.xaml` + `FullScreen.xaml.cs:1-59`（SetChild/RemoveChild/Esc/双击关闭；同程序集 `WpfScreen.cs:1-72`） |
| `SunEyeVision.ModuleControl.ResultOverviewPopupButton` | `VM.ModuleControl.ResultOverviewPopupButton` | 同上 → `ResultOverviewPopupButton.xaml` + `.xaml.cs:1-69`（ButtonStyle/SubContent/HorizontalOffsetVal/VerticalOffsetVal） |
| `SunEyeVision.ModuleControl.OkNgSlider` | `VM.ModuleControl.OkNgSlider` | 同上 → `OkNgSlider.xaml` + `.xaml.cs:1-127`（Value/RectMargin/RecColor，原厂 SliderStyle） |
| `SunEyeVision.ModuleControl.ModuleCommonMethodMgr` | `VM.ModuleControl.ModuleCommonMethodMgr` | 同上 → `ModuleCommonMethodMgr.cs:1-398`（参数树/图像缓存/图像指针/ROI 全部原厂实现） |
| `SunEyeVision.ExternalCall.PatCreate.CREATE_PAT_INPUT_INFO` 等 4 个结构 | `HikExternalCall.PatCreate.*` | VM.ExternalCall.dll → `decompiled/Managed/MVDSDK.VM.ExternalCall.Project/HikExternalCall.PatCreate/*.cs` |
| `SunEyeVision.ExternalCall.PatCreate.PatCreateManager` | `HikExternalCall.PatCreate.PatCreateManager` | 同上 → `PatCreateManager.cs:1-135`（8 个 DllImport 到 myLibs\PatCreate.dll） |
| `SunEyeVision.ControlCompat.EncryptionAndDecryptionHelper` | `ModelCommonHelper.EncryptionAndDecryptionHelper` | `Module(sp)\x64\.CommonControl\ModelCommonHelper.dll`（该程序集只有这一个类型） |

与原厂的**已知差异**（都在类型注释里写明）：

1. `ProgressDialog` / `FullScreen` / `ResultOverviewPopupButton` / `OkNgSlider` 自 T173 起为**原厂 XAML + code-behind 原样迁移**：
   原厂样式资源按 rule-026 映射到本仓同名设施（`SunEyeVision.PcUi` 的 SliderArrangeDictionary、`SunEyeVision.ColorTheme`、
   `SunEyeVision.XmlUi` 的滑块图片、`SunEyeVision.ControlCompat` 的 `Resources/ic_loading.png`、`SunEyeVision.Localization`
   的 ResourceBinding、`SevMessageBox.Alive` 取代 `HikMessageBox.Alive`），不再保留「等价实现」。
2. `PatCreateManager` 的原生库 `PatCreate.dll` 未随本产品部署，建模入口显式抛 `NotSupportedException`
   （不返回空模型冒充成功）；接入点就是这 4 个方法体。
3. `FILTER_EDGEPOINT_INFO` 的 `nWeight`/`nScore` 是 **short**（各 2 字节，顺序 fPointX/fPointY/nWeight/nScore）。
   本仓 MarkInspUI 里曾有旧副本写成 `int` 且顺序是 nScore/nWeight，每个点 16 字节而非 12 字节，
   会让 `CREATE_PAT_OUTPUT_INFO` 的 `Marshal.SizeOf` 与后续点整体错位；T168 已删除该副本，
   面板统一引用本垫层定义（原厂证据：`FILTER_EDGEPOINT_INFO.cs:1-12`）。
4. `FullScreen` 在原厂属 VM.ModuleControl.dll。`SunEyeVision.FeatureMatchUI` 里曾有一份同名同命名空间的实现，
   T168 已删除并让该工程引用本垫层，现在全仓该类型只有垫层这一份（`controls/SunEyeVision.PcUi.App` 与
   `controls/SunEyeVision.Frontend.Controls` 的同名类在各自命名空间，不是同一全名，见第 7 节）。

**不垫层清单（附原因）**：

| 原厂类型 | 不垫层原因 | 本仓替代 |
|---|---|---|
| `VM.ModuleControl.ModuleCommonMethodMgr` | 原依赖面跨 PcUi ROI 参数（`SevCoverRoiParameter`）与 XmlParser 参数树（`NameValueItem`）；T173 起 ControlCompat 放宽引用并**按原厂完整实现**，不再垫等价物 | `framework/SunEyeVision.ControlCompat/ModuleControl/ModuleCommonMethodMgr.cs`（面板直接调用 `ModuleCommonMethodMgr.Instance`） |
| `VM.ModuleControl.FeaturepatMatchDataBase` / `FeaturepatMatchDialogData` | FeatureMatch 域类型，依赖 `CompressMaskData` 与建模引擎，不属于通用控件垫层 | `controls/SunEyeVision.XmlUi/ModuleControls/FeaturepatMatchDataBase.cs`、`InspectCompatShims.cs` |
| `HikExternalCall.ImageProcess.ImageProcessManager` | 同名类型已在 `SunEyeVision.PcUi.ImageView`，再垫会造成 CS0104/CS0433 | 直接把 `GetMono8ImageData` 由 private 放开为 public（`controls/SunEyeVision.PcUi/SevPcUI.ImageView/ImageProcessManager.cs:59`） |
| `Hik.Util.Model.SerializationUnit` | **不可直接映射**：本仓 `SunEyeVision.Util.Model.SerializationUnit`（`framework/SunEyeVision.Util/Sev.Util.Model/SerializationUnit.cs:12-45`）实现是 `BinaryFormatter`，而全仓未开启 `EnableUnsafeBinaryFormatterSerialization`（生成的 `runtimeconfig.json` 里为 `false`），.NET 10 下调用即抛 `PlatformNotSupportedException`——编译能过、存点数时才炸 | 映射表 `_warnings` 会在迁移时告警；点数/边缘点数据走面板本地定长 codec（Inspect/MarkInsp 现状：int 条数 + 定长字段，遇非本格式显式抛错） |
| `VM.Core.VmModule/VmIO/VmFrameTreeBase`、`VMControls.Interface.IVmModule/IVMRun`、`VmException`、`Hik*` 控件 | 本仓已按 Sev* 改名，逐成员一致 | 走 `types` 改名（见下） |

## 4. 改名/资源映射表与脚本

### 4.1 用法

```powershell
# 只报告不落盘（推荐先跑这个）
powershell -NoProfile -ExecutionPolicy Bypass -File utilities\migrate\Invoke-ControlXamlMigration.ps1 `
  -ControlDll "C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\DefectDetection\IMVSInspectModu\IMVSInspectModuControl.dll" `
  -TargetDir "controls\SunEyeVision.DefectUI\Inspect" `
  -RenameMapFile "utilities\migrate\control-rename-map.json" `
  -NamespaceMapSpec "IMVSInspectModuControl=SunEyeVision.DefectUI.Inspect" `
  -FixLocalNames -DryRun
```

去掉 `-DryRun` 即落盘；`-ExtraTextReplace "A=>B"` 可追加一次性替换；`-NamespaceMapSpec` 保留原语义
（面板自身命名空间，与映射表合并、本参数优先）。**不给 `-RenameMapFile` 时行为与旧版一致**（只做原有的命名空间/程序集/pack 映射）。

### 4.2 映射表分段

| 段 | 作用 | 备注 |
|---|---|---|
| `namespaces` | 命名空间改名（`VM.Controls`→`SunEyeVision.Controls` 等） | 段内按 key 长度降序替换，避免 `VM.ModuleControl` 抢先吃掉 `VM.ModuleControl.Controls.FeatureMatch` |
| `assemblies` | 程序集改名，同时作用于 `assembly=X` 与 pack URI 的 `/X;component/` | `VM.ModuleControl` → `SunEyeVision.ControlCompat`（垫层所在程序集） |
| `xmlns` | XAML 命名空间 URI 替换（Blend SDK → Microsoft.Xaml.Behaviors） | 与 `assemblies` 配合：`System.Windows.Interactivity`→`Microsoft.Xaml.Behaviors` |
| `types` | 类型改名（`HikImageView`→`SevImageView`、`VmModule`→`SevModule`、`IVmModule`→`ISevModule`、`VmException`→`SevCoreException` 等） | 按标识符边界替换 |
| `members` | 成员改名：`RoiUIType` 的 20 个枚举成员 `Hik*`→`Sev*`（`HikCoverRoi`→`SevCoverRoi` 等，证据 `legacy/docs/07-工具逆向/decompiled/PcUi/HikPcUI.ImageView/RoiUIType.cs` 与 `controls/SunEyeVision.PcUi/SevPcUI.ImageView/RoiUIType.cs` 逐项对应） | 按标识符边界替换，允许限定名 `RoiUIType.HikCoverRoi` |
| `prefixes` + `elementMoves` | 元素级前缀改绑：原厂同属一个程序集、本仓落在别的程序集的控件 | `moduleLayout:PxSlider` → `moduleLayoutPx:PxSlider`，并自动补 `xmlns:moduleLayoutPx="clr-namespace:SunEyeVision.ModuleControl;assembly=SunEyeVision.PcUi"`（与 FeatureMatchUI 既有写法一致） |
| `resources` | 资源名映射（原厂名带空格、本仓落盘时规范成连字符） | 见第 6 节 |
| `_warnings` | 「能编过但运行时不对」的已知坑：迁移后文本里出现该 key 就打印一条告警（不计入未解析数） | 当前 1 条：`SunEyeVision.Util.Model`（BinaryFormatter 在 .NET 10 已禁用） |

### 4.3 脚本新增的检查

1. **程序集/资源**（原有）：`clr-namespace:...;assembly=X` 在 `framework/controls/contracts` 下找不到
   `<AssemblyName>X</AssemblyName>` 即报；`Source="/X;component/path"` 找不到同名文件即报。
   新增：跳过框架程序集（`System.*`/`PresentationFramework*`/`Microsoft.Xaml.Behaviors` 等）与
   「面板自身命名空间」的自引用。
2. **元素类型**（新增，仅 `-RenameMapFile` 时启用）：解析每个 XAML 的 `xmlns:前缀="clr-namespace:NS;assembly=ASM"`，
   再对 `<前缀:类型` 逐个查「本仓 ASM|NS|类型」索引。这一步专治「程序集/命名空间对了、但类型不在这程序集」
   （PxSlider 那类问题，否则要等到 MC3074 才暴露）。

### 4.4 `-DryRun` 前后对比

| 面板 DLL | 改前（旧脚本 + 仅命名空间映射） | 改后（`-RenameMapFile` + `-FixLocalNames`） |
|---|---|---|
| `IMVSInspectModuControl.dll` | 22 | **0** |
| `IMVSMarkInspModuControl.dll` | 25 | **0** |
| `IMVSMarkInspModuVAControl.dll` | 25 | **0** |

（改前 22 条里：VM.PcUI 9、VM.ModuleControl 3、VMBaseControls 1、Blend SDK 3、Aero 1、Apps.ColorFun 1、
自引用 2、资源 1、其它 1。PxSlider 不在这个统计里——它只出现在 XAML，不进 DLL 的 TypeRef 表，
由 4.3 的元素类型检查单独抓，靠 `elementMoves` 改绑解决；不做这步会以 MC3074 出现在编译期。）

## 5. 迁移后仍需人工处理的固定项

| 现象 | 原因 | 处理 |
|---|---|---|
| `setBtn` 等「字段重复定义」 | code-behind 声明了 `internal Xxx setBtn;`，XAML 里同名 `Name=`/`x:Name=` 也会生成字段 | 删掉 code-behind 的冗余字段（原厂代码里该字段也未被使用） |
| MC6023 | 同程序集自定义控件写在模板里用了 `Name=` | 用 `-FixLocalNames` 自动改 `x:Name=` |
| `ModuleCommonMethodMgr` 未找到 | 已由 ControlCompat 提供（T173） | 面板 `using SunEyeVision.ModuleControl;` 后按原厂写法调用 |
| `FeaturepatMatchDataBase` / `FeaturepatMatchDialogData` 未找到 | 同上 | 引用 XmlUi 的 `ModuleControls` 实现，或由 FeatureMatchUI 提供 |

## 6. 资源引用三分类（三个面板目录共 57 处 pack URI）

扫描口径：三个面板目录里所有 `Source="/X;component/..."`（`Apps.XmlUI` 53 处、`Apps.Style` 4 处）。

**A. 本仓已有（55 处，脚本自动改名命中）**

- `/Apps.XmlUI;component/...` → `/SunEyeVision.XmlUi;component/...`（311 个图片资源已随 XmlUi 迁入）
- `/Apps.Style;component/{CheckBoxStyle,ComboBoxStyle,ListViewStyle,ScrollBarStyle}/*.xaml` →
  `/SunEyeVision.Style;component/...`（本仓样式统一收在 `SunEyeVision.Style`；`Frontend.Controls/utilitystyles` 是同一批文件的副本）

**B. 需新增映射（2 处，已写进 `resources`）**

| 原厂引用 | 本仓实际文件 | 说明 |
|---|---|---|
| `Resources/ic_add rectangle_normal.png` | `controls/SunEyeVision.XmlUi/resources/ic_add-rectangle_normal.png` | 原厂引用名带空格，本仓落盘规范成连字符；原厂安装目录里也没有带空格的文件（原件此处本就是断链） |
| `Resources/不统计当前图像 copy.png` | `controls/SunEyeVision.XmlUi/resources/不统计当前图像-copy.png` | 同上 |

**C. 无对应（0 处）**

`DynamicResource` 键（`Lang_*`、`Col_Theme`、`ParamsTabForeground`、`ListViewComboBoxBackground` 等）
走 `SunEyeVision.Localization` 与 `SunEyeVision.Style` 的主题字典，本次扫描未发现无对应键；
若某键缺失，`DynamicResource` 在运行期静默不生效（不报错），需要按界面表现逐个补。

## 7. 未解决项与后续

1. **`ModuleCommonMethodMgr` 仍要各面板自带**：若以后允许垫层引用 PcUi/XmlParser，应把它整体下沉到 ControlCompat，
   并删掉 XmlUi/MarkInspUI 里的两份副本（当前两份行为一致：端口取图 + 图像缓存/参数树占位）。
2. ~~**`FullScreen` 双份**~~（T168 已收敛）：`FeatureMatchUI` 已删掉自己那份并引用 ControlCompat，
   XmlUi / MarkInspUI / MarkInspVAUI 的全屏按钮统一 `new SunEyeVision.ModuleControl.FullScreen()`。
   残留非同一全名的同名类：`SunEyeVision.PcUi.Controls.FullScreen`（PcUi.App）、
   `SunEyeVision.Frontend.Controls.FullScreen`（宿主侧独立实现），两者不在模块面板引用范围内。
3. **`PatCreate` 原生建模未接通**：`PatCreate.dll` 在 `Applications\myLibs\`，未随产品发布，
   训练页调用会得到明确的 `NotSupportedException`。
4. ~~**`EncryptionAndDecryptionHelper` 三份**~~（T168 已收敛）：`XmlUi/ModuleControls/ModelLibCrypto` 与
   `MarkInspVAUI/EncryptionAndDecryptionHelper` 已删除，面板统一 `using SunEyeVision.ControlCompat;`
   调 `EncryptionAndDecryptionHelper.GetLibFile/WriteLibFile`（原厂 ModelCommonHelper.dll 四方法同名）。
5. ~~**`SunEyeVision.ControlCompat` 未进 `SunEyeVision.slnx`**~~：已登记（`SunEyeVision.slnx:37`）。
6. **`SunEyeVision.Util.Model.SerializationUnit` 是运行时地雷**：`BinaryFormatter` 在 .NET 10 默认禁用
   （`runtimeconfig.json` 里 `EnableUnsafeBinaryFormatterSerialization=false`），调用即 `PlatformNotSupportedException`。
   该命名空间下只有这一个类型，当前已迁面板都用各自的定长 codec，没有依赖它；但 `namespaces` 映射仍会把它
   改到 `SunEyeVision.Util.Model`，所以迁移时由 `_warnings` 告警。彻底解法是把该实现换成定长/显式格式（会改
   framework 行为，未在本任务内做）。
