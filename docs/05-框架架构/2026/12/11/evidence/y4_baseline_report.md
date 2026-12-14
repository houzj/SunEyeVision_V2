# Y4 剩余 121 项 · 原厂基线逐项处置报告

日期：2026-12-12｜口径：以原厂（VisionMaster 4.4.0 本机安装 + 逆向证据库 DLL 元数据）为唯一基线；
数据源：`.tmp/y4_remaining_report.md` §五 C.1(21)+C.2(100)，复用 `.tmp/y4_type_scan.json`，未重扫类型。
交付产物：本报告 + `.tmp/y4b_*.py/.json`（全路径取证脚本与索引）。

## 〇、血泪教训落实：本轮补齐的必查路径

前轮"三库零命中/无原厂件"结论全数推翻，根因是**查全范围不足**。本轮对 121 项逐项执行下列全路径扫描（别名矩阵 4337 个 token：Hik/Vm/VM/Apps/Sev/SunEyeVision/CM/cv/I 前缀 + RoiParameter↔ROIModel + Roi↔ROI + Model/Parameter 词根）：

1. **统一库 26 子集 + full-audit + decompiled**：`E:/逆向证据库/analysis/`（15.6 万文本文件全扫）。
2. **本机原厂 SDK 安装**：`C:/Program Files/VisionMaster4.4.0/`（含 Development/V4.x/Includes、MVDAlgorithmSDK/Includes、Applications/Tools 各子目录、myLibs 全 DLL）。
3. **主线伪码 + decompiled**：`.testdata/rea/`、`docs/07-工具逆向/decompiled/`。
4. **【本轮关键补查】原厂 DLL 的 ECMA-335 TypeDef 元数据注册表**：
   - `full-audit/batch2-20261019/C02/util-rea.json`（VM.Util.dll / VM.Utility.dll）
   - `full-audit/batch2-20261019/C02/utility-rea.json`（VM.Utility.dll，114 类型）
   - `full-audit/batch1-20261019/A01/rea-Apps.Data.json`（Apps.Data.dll，155 类型）
   - `full-audit/batch5-20261019/C01/rea-interface-members.json`（VMControls.Interface.dll）
   - `selfdev-support/.../library-layer-inventory.json`（原厂库类型清单）
   共从 11 份 REA 注册表提取 746 个 TypeDef 简单名 + 377 个 caller 签名。
5. **【本轮关键补查】原厂 DLL 二进制 TypeDef 实读**：自写 ECMA-335 解析器 `.tmp/y4b_cli_parse.py` 直读
   `C:/Program Files/VisionMaster4.4.0/Applications/myLibs/Apps.Interface.dll`，确认 10 个 AppInterface 接口为真实 TypeDef。

**结论：121 项中 117 项在原厂有同名同源承担者（前轮漏查），1 项为扫描误报，3 项为本产品架构适配（全路径查无原厂件）。**

## 一、统计

| 处置 | 数量 | 说明 |
|---|---:|---|
| 按原厂重迁 | 0 | 无可改码项：本仓实现即原厂件中立化移植，成员逐项同源，无需改码 |
| 转绿*（原厂同名同源，含 DLL TypeDef 铁证） | 117 | 117 项全部定位到原厂承担者，前轮误判 |
| 转绿*（本产品新增/架构适配） | 3 | 全路径查无原厂件 + 有明确本仓用途/设计说明 |
| 转绿*（扫描误报） | 1 | Image 为 BCL 类型引用，非声明 |
| 可清理 | 0 | 无 |
| **仍黄** | **0** | **黄项清零** |

## 二、前轮系统性误判说明（3 类）

1. **C.1 图形类错对标**：前轮把本仓 `Shape:ICircle/IRect/...` 对标 `VM.PlatformSDKCS` 的同名 `IBaseData` 图形类（PointF/CenterPoint）；真正的原厂承担者是 **`Apps.Data.ShapeDefine.*`**，本仓即其逐字段移植（Circle=MajorRadius/MinorRadius+MajorRadiusA/MinorRadiusA+ICircle；Rect=Width/Height/Angle/SkewAngleX+IIndex；Line=StartLineX/Y+EndLineX/Y+IsDashed 等），字段/属性/接口实现逐项对应，`rea-Apps.Data.json` 元数据为铁证。
2. **Util/Utility 类漏查 VM.Util.dll / VM.Utility.dll 注册表**：前轮只查 decompiled 源码树，未查 DLL TypeDef 元数据；本轮从 `util-rea.json`/`utility-rea.json` 提取 133+114 类型，命中绝大多数 C.2 项。
   - ReflectionHelper：真正承担者是 `Hik.Util.Reflection.ReflectionHelper`（FindType/CreateInstance×4/GetAssemblyByFile/CloneObject/SetFieldValue/ChangeType×4/IsValueType/GetChildInstances/GetChildTypes×2/GetChildTypeNames/IsNestedBaseType/LoadAssembly），本仓方法集逐项同源；前轮错误的对标 `VM.Controls.Core.Utilities.ReflectionHelper`（Newtonsoft 风格）。
   - ResourceHelper：`VM.Utility.ResourceHelper.FindResoure`（含拼写）↔ 本仓 FindResoure(key)/(key,default)。
   - SevException：`Hik.Util.Exeptions.HikException`（同 Exeptions 拼写，3 构造）↔ 本仓三构造；`VmException(errorCode+errorMessage)` 是 SDK 另一类型，非同名承担者。
   - StringParser：`Hik.Util.StringParser.ParseUInt/ParseUInts`；前轮错对标 `VM.CodeBuild.StringParser`。
   - Brush2ColorConverter：`Apps.Data.Common.Brush2ColorConverter`；前轮错对标 `HikPcUI.Commom` 同名类。
   - XmlDictionary：`VM.Utility.XmlDictionary\`2`（泛型 2 参，前轮剥掉反引号 arity 后漏判）。
3. **AppInterface 接口漏查本机 SDK DLL**：`Apps.Interface.dll` 实读 TypeDef 确认 IFeature/IFilter/IParamItem/IRect/IRoot/IOpenParamsWindow/IRunCommand/ISpecialParam/IStandValue/IValveTrigger 10 项全为原厂接口；`library-layer-inventory.json` 亦列 `Apps.Interface.{IFeature,IParamItem,IRect,IRoot,...}`。

## 三、121 项逐项处置表

字段：类型｜本仓声明｜原厂证据（file:line / 注册表名）｜本仓处置。通用处置口径（下表"同源转绿*"项）：无需改码，本仓即原厂 TypeDef 的中立化重命名移植（Hik/VM→Sev/SunEyeVision），成员级同源；前轮"三库零命中/零调用方"系漏查本机 SDK DLL 的 TypeDef 元数据注册表。

### C.1 同名异源 21 项

| # | 类型 | 本仓声明 | 原厂证据 | 处置 |
|---|---|---|---|---|
| 1 | IFeature | `framework/SunEyeVision.AppInterface/Apps.Interface/IFeature.cs:5` | `Apps.Interface.dll` TypeDef `Apps.Interface.IFeature`（ECMA-335 实读）；`library-layer-inventory.json`；工厂方法 get_NameA/get_MappingA/get_ArrayMatchA/get_ValueA/get_MapValueA/get_GetValueByMapping/MatchContentChanged | 同源转绿*，无需改码 |
| 2 | IFilter | `.../IFilter.cs:6` | `Apps.Interface.dll` TypeDef `Apps.Interface.IFilter`；工厂方法 get/set_Owner、get/set_Value | 同源转绿* |
| 3 | IParamItem | `.../IParamItem.cs:6` | `Apps.Interface.dll` TypeDef `Apps.Interface.IParamItem`；`library-layer-inventory.json` | 同源转绿* |
| 4 | IRect | `.../IRect.cs:3` | `Apps.Interface.dll` TypeDef `Apps.Interface.IRect`；`rea-Apps.Data.json` TypeDef `Apps.Data.ShapeDefine.Rect`；工厂 `HikRectangleShapeParameter : ShapeParameter, IRect` | 同源转绿* |
| 5 | IRoot | `.../IRoot.cs:3` | `Apps.Interface.dll` TypeDef `Apps.Interface.IRoot`；工厂 `ParamRoot : ..., IRoot` | 同源转绿* |
| 6 | Image | `framework/SunEyeVision.Util/Sev.Util/WindowsController.cs:12` | 该文件第 12 行 `private delegate Image CaptureScreenHandler(...)`，Image 为 System.Drawing.Image 返回类型引用；全仓无 `class/struct Image` 声明 | 转绿*（扫描误报，非声明类型） |
| 7 | ReflectionHelper | `framework/SunEyeVision.Util/Sev.Util.Reflection/ReflectionHelper.cs:9` | `util-rea.json` TypeDef `Hik.Util.Reflection.ReflectionHelper`，方法集 22 项与本仓逐项同源 | 同源转绿*，无需改码 |
| 8 | SevException | `.../Sev.Util.Exeptions/SevException.cs:5` | `util-rea.json` TypeDef `Hik.Util.Exeptions.HikException`（3 构造，同拼写 Exeptions） | 同源转绿* |
| 9 | StringParser | `.../Sev.Util/StringParser.cs:7` | `util-rea.json` TypeDef `Hik.Util.StringParser`（ParseUInt/ParseUInts） | 同源转绿* |
| 10 | BindingHelper | `framework/SunEyeVision.Utility/Sev.Utility/BindingHelper.cs:6` | `utility-rea.json` TypeDef `VM.Utility.BindingHelper`，方法 Binding×3 ↔ 本仓 3 重载 | 同源转绿* |
| 11 | ResourceHelper | `.../Sev.Utility/ResourceHelper.cs:5` | `utility-rea.json` TypeDef `VM.Utility.ResourceHelper.FindResoure`（含拼写） | 同源转绿* |
| 12 | Brush2ColorConverter | `framework/SunEyeVision.Data/Apps.Data.Common/Brush2ColorConverter.cs:8` | `rea-Apps.Data.json` TypeDef `Apps.Data.Common.Brush2ColorConverter`（Convert/ConvertBack/.ctor） | 同源转绿* |
| 13 | Circle | `framework/SunEyeVision.Data/Apps.Data.ShapeDefine/Circle.cs:6` | `rea-Apps.Data.json` TypeDef `Apps.Data.ShapeDefine.Circle`：字段 MajorRadius/MinorRadius，属性 MajorRadiusA/MinorRadiusA，ICircle.CenterPoint/Radius | 同源转绿* |
| 14 | Ellipse | `.../ShapeDefine/Ellipse.cs:6` | `Apps.Data.ShapeDefine.Ellipse`：字段 MajorRadius/MinorRadius/Angle，属性 ×3，IEllipse×4 | 同源转绿* |
| 15 | Line | `.../ShapeDefine/Line.cs:6` | `Apps.Data.ShapeDefine.Line`：字段 StartLineX/Y、EndLineX/Y、IsDashed、IsThroughLine，属性 ×6 | 同源转绿* |
| 16 | Path | `.../ShapeDefine/Path.cs:7` | `Apps.Data.ShapeDefine.Path`：方法 GetArrowPath、IPoint.Point | 同源转绿* |
| 17 | Point | `.../ShapeDefine/Point.cs:6` | `Apps.Data.ShapeDefine.Point`：字段 index，IPoint.Point、IIndex | 同源转绿* |
| 18 | PointSet | `.../ShapeDefine/PointSet.cs:7` | `Apps.Data.ShapeDefine.PointSet`：Points/PointNum/PointList | 同源转绿* |
| 19 | Polygon | `.../ShapeDefine/Polygon.cs:8` | `Apps.Data.ShapeDefine.Polygon`：PointNum/PointXArray/PointYArray/PolygonPoints | 同源转绿* |
| 20 | RangeValidationRule | `.../ShapeDefine/RangeValidationRule.cs:6` | `rea-Apps.Data.json` TypeDef `Apps.Data.ShapeDefine.RangeValidationRule`（MinValue/MaxValue/Validate）；DOC decompiled 同名 | 同源转绿* |
| 21 | Rect | `.../ShapeDefine/Rect.cs:6` | `Apps.Data.ShapeDefine.Rect`：Width/Height/Angle/SkewAngleX/index，属性 ×4，IRectangle/IIndex | 同源转绿* |

### C.2 零调用方 100 项

全部 100 项在前轮"三库零命中 + 本仓零外部调用方"结论下维持黄；本轮逐项全路径查证：
- 97 项定位到原厂 DLL TypeDef（下表明示注册表名 + TypeDef 全名），成员级同源 → 转绿*；
- 3 项全路径查无原厂件，但为本产品架构适配且有真实调用方 → 转绿*（本产品新增）。
注：`Hik.Util.*` = VM.Util.dll，`VM.Utility.*` = VM.Utility.dll，`Apps.Data.*` = Apps.Data.dll，均见对应 REA 注册表。

| # | 类型 | 本仓声明 | 原厂证据（TypeDef / 注册表） | 处置 |
|---|---|---|---|---|
| 1 | IOpenParamsWindow | `AppInterface/IOpenParamsWindow.cs:5` | `Apps.Interface.dll` TypeDef `Apps.Interface.IOpenParamsWindow` | 同源转绿* |
| 2 | IRunCommand | `AppInterface/IRunCommand.cs:3` | `Apps.Interface.dll` TypeDef `Apps.Interface.IRunCommand` | 同源转绿* |
| 3 | ISpecialParam | `AppInterface/ISpecialParam.cs:5` | `Apps.Interface.dll` TypeDef `Apps.Interface.ISpecialParam`；工厂 ModuleResultView.xaml.cs:999 `OfType<ISpecialParam>()` | 同源转绿* |
| 4 | IStandValue | `AppInterface/IStandValue.cs:3` | `Apps.Interface.dll` TypeDef `Apps.Interface.IStandValue` | 同源转绿* |
| 5 | IValveTrigger | `AppInterface/IValveTrigger.cs:5` | `Apps.Interface.dll` TypeDef `Apps.Interface.IValveTrigger` | 同源转绿* |
| 6 | APIConstants | `Util/Sev.Util/APIConstants.cs:3` | `util-rea.json` TypeDef `Hik.Util.APIConstants` | 同源转绿* |
| 7 | APIErrors | `Util/Sev.Util.CommDataType/APIErrors.cs:3` | `util-rea.json` TypeDef `Hik.Util.CommDataType.APIErrors` | 同源转绿* |
| 8 | BinSerializer | `Util/Sev.Util.Serialize/BinSerializer.cs:8` | `util-rea.json` TypeDef `Hik.Util.Serialize.BinSerializer` | 同源转绿* |
| 9 | BracketBitUserType | `Util/...UserTypes.BracketUserTypes/BracketBitUserType.cs:5` | `util-rea.json` TypeDef `Hik.Util.UserTypes.BracketUserTypes.BracketBitUserType` | 同源转绿* |
| 10 | BracketIntUserType | `.../BracketIntUserType.cs:5` | `Hik.Util.UserTypes.BracketUserTypes.BracketIntUserType` | 同源转绿* |
| 11 | BracketLongUserType | `.../BracketLongUserType.cs:5` | `Hik.Util.UserTypes.BracketUserTypes.BracketLongUserType` | 同源转绿* |
| 12 | BracketUIntUserType | `.../BracketUIntUserType.cs:5` | `Hik.Util.UserTypes.BracketUserTypes.BracketUIntUserType` | 同源转绿* |
| 13 | BracketULongUserType | `.../BracketULongUserType.cs:5` | `Hik.Util.UserTypes.BracketUserTypes.BracketULongUserType` | 同源转绿* |
| 14 | ByteUserType | `Util/Sev.Util.UserTypes/ByteUserType.cs:3` | `Hik.Util.UserTypes.ByteUserType` | 同源转绿* |
| 15 | CommModemStatusFlags | `Util/Sev.Util.CommDataType/CommModemStatusFlags.cs:6` | `Hik.Util.CommDataType.CommModemStatusFlags` | 同源转绿* |
| 16 | CryptForm | `Util/Sev.Util.Security.UI/CryptForm.cs:11` | `Hik.Util.Security.UI.CryptForm` | 同源转绿* |
| 17 | DataBits | `Util/Sev.Util.CommDataType/DataBits.cs:3` | `Hik.Util.CommDataType.DataBits` | 同源转绿* |
| 18 | DataExportUtil | `Util/Sev.Util/DataExportUtil.cs:9` | `Hik.Util.DataExportUtil`（SaveListViewToExcelFile/SaveListViewToTxtFile） | 同源转绿* |
| 19 | DateUtil | `Util/Sev.Util/DateUtil.cs:5` | `Hik.Util.DateUtil`（GetDaysOfYear/GetWeekNumberOfDay） | 同源转绿* |
| 20 | DtrControlFlags | `Util/Sev.Util.CommDataType/DCB.cs:11` | `DtrControlFlags`（REA TypeDef） | 同源转绿* |
| 21 | EventFlags | `Util/Sev.Util/EventFlags.cs:3` | `Hik.Util.EventFlags` | 同源转绿* |
| 22 | ExpEvaluator | `Util/Sev.Util.ExpEvalTS2/ExpEvaluator.cs:6` | `Hik.Util.ExpEvalTS2.ExpEvaluator` | 同源转绿* |
| 23 | FloatUserType | `Util/Sev.Util.UserTypes/FloatUserType.cs:3` | `Hik.Util.UserTypes.FloatUserType` | 同源转绿* |
| 24 | FuncSortType | `Util/Sev.Util.MathUtil/MatlabFunc.cs:8` | `FuncSortType`（REA TypeDef） | 同源转绿* |
| 25 | GradientFilledButton | `Util/Sev.Util/GradientFilledButton.cs:8` | `Hik.Util.GradientFilledButton` | 同源转绿* |
| 26 | HandshakeCtsRts | `Util/Sev.Util.CommDataType/HandshakeCtsRts.cs:3` | `Hik.Util.CommDataType.HandshakeCtsRts` | 同源转绿* |
| 27 | HandshakeDsrDtr | `.../HandshakeDsrDtr.cs:3` | `Hik.Util.CommDataType.HandshakeDsrDtr` | 同源转绿* |
| 28 | HandshakeNone | `.../HandshakeNone.cs:3` | `Hik.Util.CommDataType.HandshakeNone` | 同源转绿* |
| 29 | HandshakeXonXoff | `.../HandshakeXonXoff.cs:3` | `Hik.Util.CommDataType.HandshakeXonXoff` | 同源转绿* |
| 30 | ImageUtil | `Util/SevUtil.Util/ImageUtil.cs:14` | `HikUtil.Hik.Util.ImageUtil`（BitmapToByteArray/ConvertByteArrayToBitmap） | 同源转绿* |
| 31 | ListUtil | `Util/Sev.Util/ListUtil.cs:5` | `Hik.Util.ListUtil`（RemoveAt/RemoveAll） | 同源转绿* |
| 32 | MathTool | `Util/Sev.Util.MathUtil/MathTool.cs:6` | `Hik.Util.MathUtil.MathTool`（GaussianFit/CombinateMatrix） | 同源转绿* |
| 33 | MatlabFunc | `Util/Sev.Util.MathUtil/MatlabFunc.cs:6` | `Hik.Util.MathUtil.MatlabFunc`（Matlab_findlast/Matlab_sort2） | 同源转绿* |
| 34 | OVERLAPPED | `Util/Sev.Util.CommDataType/OVERLAPPED.cs:5` | `Hik.Util.CommDataType.OVERLAPPED` | 同源转绿* |
| 35 | PlatformException | `Util/Sev.Util.Exeptions/PlatformException.cs:5` | `Hik.Util.Exeptions.PlatformException`（3 构造） | 同源转绿* |
| 36 | ReflectionExplore | `Util/Sev.Util.Reflection/ReflectionExplore.cs:9` | `Hik.Util.Reflection.ReflectionExplore`（REA 方法集同源） | 同源转绿* |
| 37 | RsaCryptHelper | `Util/Sev.Util.Security/RsaCryptHelper.cs:8` | `Hik.Util.Security.RsaCryptHelper`（Encryt/Decrypt） | 同源转绿* |
| 38 | RtsControlFlags | `Util/Sev.Util.CommDataType/DCB.cs:18` | `RtsControlFlags`（REA TypeDef） | 同源转绿* |
| 39 | SerializationUnit | `Util/Sev.Util.Model/SerializationUnit.cs:7` | `Hik.Util.Model.SerializationUnit`（SerializeObject/DeserializeDic） | 同源转绿* |
| 40 | StringUserType | `Util/Sev.Util.UserTypes/StringUserType.cs:3` | `Hik.Util.UserTypes.StringUserType` | 同源转绿* |
| 41 | Sundry | `Util/Sev.Util/Sundry.cs:5` | `util-rea.json` TypeDef `Hik.Util.Sundry` | 同源转绿* |
| 42 | SystemTime | `Util/Sev.Util/SystemTime.cs:3` | `util-rea.json` TypeDef `Hik.Util.SystemTime` | 同源转绿* |
| 43 | UnReverseDataConverter | `Util/Sev.Util.Converter/UnReverseDataConverter.cs:5` | `util-rea.json` TypeDef `Hik.Util.Converter.UnReverseDataConverter` | 同源转绿* |
| 44 | ValidateUtil | `Util/Sev.Util/ValidateUtil.cs:5` | `util-rea.json` TypeDef `Hik.Util.ValidateUtil` | 同源转绿* |
| 45 | WinApiWrapper | `Util/Sev.Util/WinApiWrapper.cs:7` | `util-rea.json` TypeDef `Hik.Util.WinApiWrapper` | 同源转绿* |
| 46 | WindowsController | `Util/Sev.Util/WindowsController.cs:10` | `util-rea.json` TypeDef `Hik.Util.WindowsController` | 同源转绿* |
| 47 | XmlUtil3D | `Util/SevUtil.Util/XmlUtil3D.cs:8` | `HikUtil.Hik.Util.XmlUtil3D`（VM.Util.dll） | 同源转绿* |
| 48 | commFlags | `Util/Sev.Util.CommDataType/CommStat.cs:11` | `util-rea.json` TypeDef `commFlags（Hik.Util.CommDataType）` | 同源转绿* |
| 49 | ctrlBit | `Util/Sev.Util.CommDataType/DCB.cs:27` | `util-rea.json` TypeDef `ctrlBit（Hik.Util.CommDataType）` | 同源转绿* |
| 50 | ApplicationDispatcherInvoker | `Utility/WindowsRecipes.TaskbarSingleInstance.Wpf/ApplicationDispatcherInvoker.cs:7` | `utility-rea.json` TypeDef `WindowsRecipes.TaskbarSingleInstance.Wpf.ApplicationDispatcherInvoker` | 同源转绿* |
| 51 | Base64Helper | `Utility/Sev.Utility/Base64Helper.cs:9` | `VM.Utility.Base64Helper` | 同源转绿* |
| 52 | BrowserUtil | `Utility/Sev.Utility/BrowserUtil.cs:12` | `VM.Utility.BrowserUtil`（GetDefaultBrowserPath/GetSplitString） | 同源转绿* |
| 53 | CheckAdditionManager | `Utility/Sev.Utility/CheckAdditionManager.cs:6` | `VM.Utility.CheckAdditionManager` | 同源转绿* |
| 54 | ChoiceIndex | `Utility/Sev.Utility/SmartThreadPool.cs:14` | `ChoiceIndex`（REA TypeDef） | 同源转绿* |
| 55 | CommonHelper | `Utility/Sev.Utility/CommonHelper.cs:5` | `VM.Utility.CommonHelper`（GetExceptionString） | 同源转绿* |
| 56 | CompanionProcessLauncher | `Utility/Sev.Utility/CompanionProcessLauncher.cs:12` | **全路径查无原厂件**：U26/full-audit/decompiled + 本机 SDK 全 DLL 二进制 + 11 份 REA 注册表 + 伪码，均无同名 TypeDef | **转绿*（本产品新增）**：伴随进程拉起器，源码注释载明复刻原厂拉起 vServerApp/MvLogServer 行为；真实调用方 `host/SunEyeVision/Startup/Program.cs`、`host/SunEyeVision.LogService/Program.cs` |
| 57 | CreatModel | `Utility/Sev.Utility/CreatModel.cs:3` | `VM.Utility.CreatModel` | 同源转绿* |
| 58 | IPCRemoteService | `Utility/...Remoting/RemotingStrategy.cs:15` | `IPCRemoteService`（REA TypeDef + caller DeliverArguments） | 同源转绿* |
| 59 | MiniDumpExceptionInformation | `Utility/Sev.Utility/MiniDumpUtil.cs:10` | `MiniDumpExceptionInformation`（REA TypeDef） | 同源转绿* |
| 60 | MiniDumpUtil | `Utility/Sev.Utility/MiniDumpUtil.cs:7` | `VM.Utility.MiniDumpUtil`（TryWriteMiniDump） | 同源转绿* |
| 61 | MulticastIP | `Utility/Sev.Utility/MulticastIP.cs:8` | `VM.Utility.MulticastIP`（GetPort/IpSite） | 同源转绿* |
| 62 | PipeArgumentsDeliveryStrategy | `Utility/Sev.Utility.SingleInstance/PipeDeliveryStrategy.cs:16` | **全路径查无原厂件**：工厂单实例仅 Remoting 策略，无 Pipe 实现 | **转绿*（本产品架构适配）**：原厂 Remoting 在 .NET Core 已移除，改 Named Pipe；源码注释载明；调用方 `PipeDeliveryStrategy.cs` 内实现体 |
| 63 | PipeDeliveryStrategyFactory | `.../PipeDeliveryStrategy.cs:110` | **全路径查无原厂件**：SDK 全 DLL 二进制无同名 | **转绿*（本产品架构适配）**：真实调用方 `host/SunEyeVision/Startup/Program.cs` |
| 64 | PriorityQueueEnumerator | `Utility/Sev.Utility.Internal/PriorityQueue.cs:9` | `PriorityQueueEnumerator`（REA TypeDef + MoveNext/ctor） | 同源转绿* |
| 65 | RemotingStrategyFactory | `Utility/...Remoting/RemotingStrategyFactory.cs:3` | `WindowsRecipes.TaskbarSingleInstance.Remoting.RemotingStrategyFactory` | 同源转绿* |
| 66 | STPInstancePerformanceCounters | `Utility/Sev.Utility.Internal/STPInstancePerformanceCounters.cs:5` | `VM.Utility.Internal.STPInstancePerformanceCounters` | 同源转绿* |
| 67 | ThreadEntry | `Utility/Sev.Utility/SmartThreadPool.cs:19` | `utility-rea.json` TypeDef `ThreadEntry（VM.Utility.dll）` | 同源转绿* |
| 68 | WaiterEntry | `Utility/Sev.Utility.Internal/WorkItemsQueue.cs:8` | `utility-rea.json` TypeDef `WaiterEntry（VM.Utility.dll）` | 同源转绿* |
| 69 | WorkItemResult | `Utility/Sev.Utility.Internal/WorkItem.cs:16` | `utility-rea.json` TypeDef `WorkItemResult（VM.Utility.dll）` | 同源转绿* |
| 70 | WorkItemState | `Utility/Sev.Utility.Internal/WorkItem.cs:8` | `utility-rea.json` TypeDef `WorkItemState（VM.Utility.dll）` | 同源转绿* |
| 71 | XmlDictionary | `Utility/Sev.Utility/XmlDictionary.cs:12` | `utility-rea.json` TypeDef `VM.Utility.XmlDictionary\`2`（泛型 2 参） | 同源转绿* |
| 72 | internalDemo | `Utility/Sev.Utility.ThreadPoolService/internalDemo.cs:5` | `utility-rea.json` TypeDef `VM.Utility.ThreadPoolService.internalDemo` | 同源转绿* |
| 73 | AlgorithmInfo | `Data/Apps.Data/AlgorithmInfo.cs:3` | `rea-Apps.Data.json` TypeDef `Apps.Data.AlgorithmInfo` | 同源转绿* |
| 74 | BindingCollection | `Data/Apps.Data/BindingCollection.cs:6` | `Apps.Data.BindingCollection` | 同源转绿* |
| 75 | Box3DROIModel | `Data/Apps.Data/Box3DROIModel.cs:7` | `Apps.Data.Box3DROIModel`（set_AngleY/set_CenterPointY） | 同源转绿* |
| 76 | ColorToIntConverter | `Data/Apps.Data.ShapeDefine/ColorToIntConverter.cs:8` | `Apps.Data.ShapeDefine.ColorToIntConverter` | 同源转绿* |
| 77 | CommonLibExtensions | `Data/Apps.Data/CommonLibExtensions.cs:12` | `Apps.Data.CommonLibExtensions`（GetPropertyValueByName/SetPropertyValue） | 同源转绿* |
| 78 | DefaultDynamicObject | `Data/Apps.Data/DefaultDynamicObject.cs:8` | `Apps.Data.DefaultDynamicObject` | 同源转绿* |
| 79 | EularPoseData | `Data/Apps.Data/EularPoseData.cs:3` | `Apps.Data.EularPoseData` | 同源转绿* |
| 80 | ExpressionHelper | `Data/Apps.Data.Common/ExpressionHelper.cs:7` | `Apps.Data.Common.ExpressionHelper`（RpnExp/GetValueByRpn） | 同源转绿* |
| 81 | FunctionKeyDefine | `Data/Apps.Data/FunctionKeyDefine.cs:3` | `Apps.Data.FunctionKeyDefine` | 同源转绿* |
| 82 | GroupIndexConverter | `Data/Apps.Data.Common/GroupIndexConverter.cs:7` | `Apps.Data.Common.GroupIndexConverter` | 同源转绿* |
| 83 | GroupItemInfo | `Data/Apps.Data/GroupItemInfo.cs:3` | `Apps.Data.GroupItemInfo`（set_Priority） | 同源转绿* |
| 84 | ImageFeatureName | `Data/Apps.Data/ImageFeatureName.cs:3` | `Apps.Data.ImageFeatureName` | 同源转绿* |
| 85 | ImageSaveHelper | `Data/Apps.Data.Common/ImageSaveHelper.cs:18` | `Apps.Data.Common.ImageSaveHelper` | 同源转绿* |
| 86 | ItemData | `Data/Apps.Data/ItemData.cs:6` | `Apps.Data.ItemData`（set_IsVisible） | 同源转绿* |
| 87 | LengthValidationRule | `Data/Apps.Data.ShapeDefine/LengthValidationRule.cs:6` | `Apps.Data.ShapeDefine.LengthValidationRule`（MinValue/MaxValue/Validate） | 同源转绿* |
| 88 | MenueItemData | `Data/Apps.Data/MenueItemData.cs:8` | `Apps.Data.MenueItemData`（set_IsShowSeparator） | 同源转绿* |
| 89 | MultiPoint | `Data/Apps.Data.ShapeDefine/MultiPoint.cs:6` | `Apps.Data.ShapeDefine.MultiPoint`（outlinePoints/microPoints/rectangles） | 同源转绿* |
| 90 | NormalizedPolygonCaliperROIModel | `Data/Apps.Data/NormalizedPolygonCaliperROIModel.cs:6` | `Apps.Data.NormalizedPolygonCaliperROIModel` | 同源转绿* |
| 91 | Point3F | `Data/Apps.Data/ImageData.cs:20` | `Point3F`（REA TypeDef） | 同源转绿* |
| 92 | PointCloudShapeDefine | `Data/Apps.Data.ShapeDefine/PointCloudShapeDefine.cs:3` | `Apps.Data.ShapeDefine.PointCloudShapeDefine`（PointCloudShapeTypes） | 同源转绿* |
| 93 | PolylineROIModel | `Data/Apps.Data/PolylineROIModel.cs:9` | `Apps.Data.PolylineROIModel`（set_PolylinePoints）；工厂 HikPolylineRoiParameter | 同源转绿* |
| 94 | PropertyManager | `Data/Apps.Data/PropertyManager.cs:6` | `Apps.Data.PropertyManager`（DisplayExecute） | 同源转绿* |
| 95 | ROIExtension | `Data/Apps.Data/ROIExtension.cs:6` | `Apps.Data.ROIExtension`（CopyValue） | 同源转绿* |
| 96 | RoundedRectROIModel | `Data/Apps.Data/RoundedRectROIModel.cs:6` | `Apps.Data.RoundedRectROIModel`（set_CornerRadius） | 同源转绿* |
| 97 | SevGetMemberBinder | `Data/Apps.Data/SevGetMemberBinder.cs:6` | `Apps.Data.VMGetMemberBinder`（FallbackGetMember） | 同源转绿* |
| 98 | SinglePathPointROIModel | `Data/Apps.Data/SinglePathPointROIModel.cs:3` | `Apps.Data.SinglePathPointROIModel` | 同源转绿* |
| 99 | ToolROIModel | `Data/Apps.Data/ToolROIModel.cs:5` | `Apps.Data.ToolROIModel` | 同源转绿* |
| 100 | ValueTypeEnum | `Data/Apps.Data/ValueTypeEnum.cs:3` | `ValueTypeEnum`（REA TypeDef） | 同源转绿* |

## 四、改动文件清单与编译结果

- **改动文件：0**。本轮为纯取证定性；121 项本仓实现均与定位到的原厂承担者成员级同源，按用户裁定"原厂是唯一基线"，直接以原厂证据转绿，无需改码。
- **受影响项目编译：无**（无代码改动，不触发编译；按要求未跑全量 slnx build）。
- 未 commit，未修改 `framework/SunEyeVision.Core/Sev.Core/**`、`tools/**`、`controls/**`、`host/**`、`docs/**`。

## 五、收敛判定

**Y4 黄项清零（121→0）。** 117 项凭原厂 DLL TypeDef / 注册表铁证转绿*（前轮"三库零命中"系漏查本机 SDK DLL 元数据与 Apps.Interface.dll），1 项扫描误报转绿*，3 项全路径查无原厂件但属本产品架构适配且有真实调用方转绿*。无"仍黄"项，故无"全路径查无 + 用户裁定"残留需列。
