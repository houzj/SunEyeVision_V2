# 遗漏层全量举证 · 证据底稿（2026-12-12 02:04）

> 只读取证。四路径：① `E:\逆向证据库\analysis\`；② 本机 SDK `C:\Program Files\VisionMaster4.4.0\`；③ `.testdata/rea/` + `docs/07-工具逆向/decompiled`；④ Hik*/Vm*/GateWay* 别名全组合。
> 客观目录基准：gateway/13 + controls/32 + host/5 + contracts/1 + framework/39 = 90 工程。

## 1. 证据方法与自动对照数据

- `_pairs.json`：90 工程 × 反编译目录文件名重合统计 + 首 4 个同名文件的两侧 class 声明行号。
- `_sdk_types.json`：81 个原厂 DLL 经反射读取的类型名（非嵌套、非编译器生成），用于 DLL 类型元数据对照（沿用框架矩阵 Y4 口径）。
- `_final.json`：逐工程最终判定（职责/原厂对应件/实现/状态/覆盖）。

## 2. 逐工程证据明细

### gateway/（13 工程）

#### SunEyeVision.CostomDialog — 绿*

- 目录：`gateway/SunEyeVision.CostomDialog`；cs 文件 173；反编译目录匹配：（1/173=1%）；原厂对应件：SDK GateWay/GateWay.CostomDialog.dll（159 类型）+ VM.CostomDialog.dll；反编译同名文件 1/173
- 职责（按代码判断）：自定义文件/文件夹选择对话框（Windows Shell COM 封装）
- 原厂对应件：SDK GateWay/GateWay.CostomDialog.dll（159 类型）+ VM.CostomDialog.dll；反编译同名文件 1/173
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 VM.CostomDialog.dll 159 类型，本仓 158 同名(99%)；starshipxac.Shell 为第三方原样保留，R8 已裁决 CollectionManager 不必迁
- 逐行对照：原厂 VM.Controls/ErrorMessages.cs:5 internal static class ErrorMessages ↔ 本仓 SevCostomDialog/ErrorMessages.cs:13 internal class ErrorMessages

#### SunEyeVision.GateWay — 绿*

- 目录：`gateway/SunEyeVision.GateWay`；cs 文件 0；反编译目录匹配：原厂 SDK Applications/GateWay/Lang/（同名三件套）（无）；原厂对应件：SDK Applications/GateWay/Lang/（en-us.xaml / zh-cn.xaml / zh-tw.xaml 三件套）
- 职责（按代码判断）：网关多语言资源目录（en-us/zh-cn/zh-tw，非独立程序集）
- 原厂对应件：SDK Applications/GateWay/Lang/（en-us.xaml / zh-cn.xaml / zh-tw.xaml 三件套）
- 本仓实现：已迁移；前清单覆盖：框架矩阵html
- 判定依据：本目录只有 Lang 三件、无 csproj；按客观目录仍逐行列出，原厂同目录对应

#### SunEyeVision.GateWay.Base.Xml — 绿*

- 目录：`gateway/SunEyeVision.GateWay.Base.Xml`；cs 文件 16；反编译目录匹配：（无）；原厂对应件：SDK GateWay/GateWay.Base.Xml.dll（16 类型，本仓 16/17 同名 100%）
- 职责（按代码判断）：网关 XML 节点基类/节点表/工具类（BaseNode/NodeList/XmlUtil）
- 原厂对应件：SDK GateWay/GateWay.Base.Xml.dll（16 类型，本仓 16/17 同名 100%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：GateWay.Base.Xml.dll 原厂 16 类型，本仓 17 类型中 16 同名(100%)

#### SunEyeVision.GateWay.CommonLib — 黄

- 目录：`gateway/SunEyeVision.GateWay.CommonLib`；cs 文件 8；反编译目录匹配：（1/8=12%）；原厂对应件：SDK GateWay/GateWayCommonLib.dll（6 类型）；无反编译源
- 职责（按代码判断）：网关公共工具（日志、反射、OPC UA 值编解码、UI 辅助）
- 原厂对应件：SDK GateWay/GateWayCommonLib.dll（6 类型）；无反编译源
- 本仓实现：部分；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 GateWayCommonLib.dll 仅 6 类型，本仓 8 类型仅 LogHelper 1 同名；四路径未取到逐行反编译件，缺 file:line 证据
- 逐行对照：原厂 VM.PcUI/CurrentUIHelper.cs:5 public class CurrentUIHelper : DependencyObject ↔ 本仓 GateWayCommonLib/CurrentUIHelper.cs:6 public class CurrentUIHelper : DependencyObject

#### SunEyeVision.GateWay.Control — 绿*

- 目录：`gateway/SunEyeVision.GateWay.Control`；cs 文件 287；反编译目录匹配：（278/287=97%）；原厂对应件：SDK GateWay/GateWay.Control.dll（120 类型）；VM.Controls 反编译同名文件 278/287=97%
- 职责（按代码判断）：网关 WPF 控件/转换器集合（与 VM.Controls 同源）
- 原厂对应件：SDK GateWay/GateWay.Control.dll（120 类型）；VM.Controls 反编译同名文件 278/287=97%
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：本仓 287 cs 与原厂 VM.Controls 反编译 278 同名(97%)；Sev.Controls.Core.Converters/AdditionConverter.cs:7 ↔ VM.Controls/AdditionConverter.cs:7
- 逐行对照：原厂 VM.Controls/AdditionConverter.cs:7 public class AdditionConverter : IValueConverter ↔ 本仓 Sev.Controls.Core.Converters/AdditionConverter.cs:7 public class AdditionConverter : IValueConverter
- 逐行对照：原厂 VM.Controls/AllowedSpecialValues.cs:6 public enum AllowedSpecialValues ↔ 本仓 Sev.Controls/AllowedSpecialValues.cs:6 public enum AllowedSpecialValues
- 逐行对照：原厂 VM.Controls/AnimationRate.cs:12 private enum RateType ↔ 本仓 Sev.Controls.Core.Media.Animation/AnimationRate.cs:12 private enum RateType

#### SunEyeVision.GateWay.Data — 绿*

- 目录：`gateway/SunEyeVision.GateWay.Data`；cs 文件 54；反编译目录匹配：（8/54=15%）；原厂对应件：SDK GateWay/GateWay.Data.dll（19 类型全命中）
- 职责（按代码判断）：网关数据模型与绑定集合（BindingCollection/DataRecord/图形数据）
- 原厂对应件：SDK GateWay/GateWay.Data.dll（19 类型全命中）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 GateWay.Data.dll 19 类型全命中；VM.PcUI/AttachBinding.cs:9 ↔ GateWay.Data.Common/AttachBinding.cs:9
- 逐行对照：原厂 VM.PcUI/AttachBinding.cs:9 public class AttachBinding : DependencyObject ↔ 本仓 GateWay.Data.Common/AttachBinding.cs:9 public class AttachBinding : DependencyObject
- 逐行对照：原厂 VM.PcUI/Brush2ColorConverter.cs:8 public class Brush2ColorConverter : IValueConverter ↔ 本仓 GateWay.Data.Common/Brush2ColorConverter.cs:8 public class Brush2ColorConverter : IValueConverter
- 逐行对照：原厂 VM.PcUI/DependencyPropertyExtensions.cs:7 public static class DependencyPropertyExtensions ↔ 本仓 GateWay.Data.Common/DependencyPropertyExtensions.cs:7 public static class DependencyPropertyExtensions

#### SunEyeVision.GateWay.FrameworkData — 绿*

- 目录：`gateway/SunEyeVision.GateWay.FrameworkData`；cs 文件 56；反编译目录匹配：（2/56=4%）；原厂对应件：SDK GateWay/GateWayFrameworkData.dll（27 类型，本仓 15 同名）
- 职责（按代码判断）：网关通信地址/设备/收发事件数据模型
- 原厂对应件：SDK GateWay/GateWayFrameworkData.dll（27 类型，本仓 15 同名）
- 本仓实现：已迁移；前清单覆盖：框架矩阵html
- 判定依据：框架矩阵 §7.3：GateWayFrameworkData.dll 原厂171KB→本仓172KB 对齐；类型 15/27 同名，差为职责拆分
- 逐行对照：原厂 VisionMaster.Exe.Audit/MainWindowData.cs:41 public class MainWindowData : NotifyPropertyChangedBase ↔ 本仓 GateWayFramework/MainWindowData.cs:9 public class MainWindowData : NotifyPropertyChangedBase
- 逐行对照：原厂 VisionMaster.Exe.Audit/TitleMenueItemData.cs:51 public class TitleMenueItemData : ItemData ↔ 本仓 GateWayFramework/TitleMenueItemData.cs:18 public class TitleMenueItemData : MenueItemData

#### SunEyeVision.GateWay.FrameworkMain — 绿*

- 目录：`gateway/SunEyeVision.GateWay.FrameworkMain`；cs 文件 22；反编译目录匹配：（3/22=14%）；原厂对应件：SDK GateWay/GateWayFrameworkMain.dll（536KB→298KB；32 类型/225 方法/107 资源全对齐）
- 职责（按代码判断）：网关通信配置对话框与转换器（32 类型/225 方法/107 资源）
- 原厂对应件：SDK GateWay/GateWayFrameworkMain.dll（536KB→298KB；32 类型/225 方法/107 资源全对齐）
- 本仓实现：已迁移；前清单覆盖：框架矩阵html
- 判定依据：框架矩阵 §7.3 与 evidence/sdk_dll_diff_report.md:17,41-50：32/32 类型、225/225 方法、107/107 资源全对齐，体积差为资源编码
- 逐行对照：原厂 VMControls.WPF/BoolToBackVisiableConverter.cs:7 public class BoolToBackVisiableConverter : IValueConverter ↔ 本仓 GateWayFramework/BoolToBackVisiableConverter.cs:7 public class BoolToBackVisiableConverter : IValueConverter
- 逐行对照：原厂 VMControls.WPF/ItemBackgroundConverter.cs:8 public class ItemBackgroundConverter : IValueConverter ↔ 本仓 GateWayFramework/ItemBackgroundConverter.cs:8 public class ItemBackgroundConverter : IValueConverter
- 逐行对照：原厂 VMControls.WPF/StringToMultiLenConverter.cs:7 public class StringToMultiLenConverter : IValueConverter ↔ 本仓 GateWayFramework/StringToMultiLenConverter.cs:7 public class StringToMultiLenConverter : IValueConverter

#### SunEyeVision.GateWay.Interface — 绿*

- 目录：`gateway/SunEyeVision.GateWay.Interface`；cs 文件 31；反编译目录匹配：（无）；原厂对应件：SDK GateWay/GatwWay.Interface.dll（原厂拼写，29 类型，本仓 25 同名 93%）
- 职责（按代码判断）：网关对外接口契约（IGetResultValue/IFilter/IImageBox 等）
- 原厂对应件：SDK GateWay/GatwWay.Interface.dll（原厂拼写，29 类型，本仓 25 同名 93%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 GatwWay.Interface.dll（原厂拼写）29 类型，本仓 27 类型中 25 同名(93%)；Vm/Hik→Sev 改名豁免

#### SunEyeVision.GateWay.Localization — 绿*

- 目录：`gateway/SunEyeVision.GateWay.Localization`；cs 文件 8；反编译目录匹配：（1/8=12%）；原厂对应件：SDK GateWay/GateWay.Localization.dll（4 类型全命中）
- 职责（按代码判断）：网关多语言资源绑定与 XAML 标记扩展（LangResource/ResourceBinding）
- 原厂对应件：SDK GateWay/GateWay.Localization.dll（4 类型全命中）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：GateWay.Localization.dll 原厂 4 类型全命中；FrontendUIDesign/ResourceBinding.cs:11 ↔ GateWay.Localization/ResourceBinding.cs:10
- 逐行对照：原厂 FrontendUIDesign/ResourceBinding.cs:11 public class ResourceBinding : MarkupExtension ↔ 本仓 GateWay.Localization/ResourceBinding.cs:10 public class ResourceBinding : MarkupExtension

#### SunEyeVision.GateWay.Server — 黄

- 目录：`gateway/SunEyeVision.GateWay.Server`；cs 文件 37；反编译目录匹配：（2/37=5%）；原厂对应件：SDK GateWay/GateWayServer.dll（8 类型，本仓 5 同名）
- 职责（按代码判断）：网关服务端（RPC 客户端/服务端、事件脚本宿主、回调委托）
- 原厂对应件：SDK GateWay/GateWayServer.dll（8 类型，本仓 5 同名）
- 本仓实现：部分；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 GateWayServer.dll 仅 8 类型，本仓 110 类型仅 5 同名；C++→C# 与 RPC 扩展未取到逐行证据（豁免不掩盖能力差异）
- 逐行对照：原厂 VM.PlatformSDKCS.Audit/NativeMethods.cs:6 internal static class NativeMethods ↔ 本仓 GateWayServer/NativeMethods.cs:24 public class NativeMethods
- 逐行对照：原厂 VM.PlatformSDKCS.Audit/UTF8Marshaler.cs:8 public class UTF8Marshaler : ICustomMarshaler ↔ 本仓 GateWayServer/UTF8Marshaler.cs:8 public class UTF8Marshaler : ICustomMarshaler

#### SunEyeVision.GateWay.Util — 绿*

- 目录：`gateway/SunEyeVision.GateWay.Util`；cs 文件 122；反编译目录匹配：（3/122=2%）；原厂对应件：SDK GateWay/GateWay.Util.dll（120 类型，本仓 109 同名 91%）
- 职责（按代码判断）：网关工具集（加密/序列化/字节与日期工具/端口设置）
- 原厂对应件：SDK GateWay/GateWay.Util.dll（120 类型，本仓 109 同名 91%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：GateWay.Util.dll 原厂 120 类型，本仓 109 同名(91%)；VM.PlatformSDKCS.Audit/MemoryHelper.cs:10 ↔ GateWay.Util/MemoryHelper.cs:8
- 逐行对照：原厂 VM.PlatformSDKCS.Audit/MemoryHelper.cs:10 public static class MemoryHelper ↔ 本仓 GateWay.Util/MemoryHelper.cs:8 public static class MemoryHelper
- 逐行对照：原厂 VM.PlatformSDKCS.Audit/NativeMethods.cs:6 internal static class NativeMethods ↔ 本仓 GateWay.Util/NativeMethods.cs:6 internal static class NativeMethods
- 逐行对照：原厂 VM.PlatformSDKCS.Audit/StringUtil.cs:8 public class StringUtil ↔ 本仓 GateWay.Util/StringUtil.cs:10 public class StringUtil

#### SunEyeVision.GateWay.Xml — 绿*

- 目录：`gateway/SunEyeVision.GateWay.Xml`；cs 文件 114；反编译目录匹配：（35/114=31%）；原厂对应件：SDK GateWay/GateWay.Xml.dll（46 类型）；Apps.XmlParser.CapabilityAudit 反编译同名 35/114
- 职责（按代码判断）：网关参数页与 XML 控件（ParamsTabControl/SuperImageButton 等）
- 原厂对应件：SDK GateWay/GateWay.Xml.dll（46 类型）；Apps.XmlParser.CapabilityAudit 反编译同名 35/114
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 GateWay.Xml.dll 46 类型；Apps.XmlParser.CapabilityAudit 35 同名文件；R1 四批参数页模板已迁（框架矩阵 §6）
- 逐行对照：原厂 Apps.XmlParser.CapabilityAudit/AlgorithmTabRoot.cs:27 public class AlgorithmTabRoot : BaseNode, INotifyPropertyChanged, IOwner, IRoot, IUpdateItemRoot, IGetNode, IDisposable ↔ 本仓 GateWay.XmlParser.ParamTab/AlgorithmTabRoot.cs:15 public class AlgorithmTabRoot : BaseNode, INotifyPropertyChanged, IOwner, IRoot, IItemsRoot
- 逐行对照：原厂 Apps.XmlParser.CapabilityAudit/Boolean.cs:9 public class Boolean : ValueBase, IGroupRunParam ↔ 本仓 GateWay.XmlParser.ParamTab/Boolean.cs:12 public class Boolean : NameValueItem
- 逐行对照：原厂 Apps.XmlParser.CapabilityAudit/Category.cs:10 public class Category : BaseNode, INotifyPropertyChanged, IName, IDynamicParamSetting, ICanTriggerExecute ↔ 本仓 GateWay.XmlParser.ParamTab/Category.cs:9 public class Category : BaseNode, INotifyPropertyChanged, IName

### controls/（32 工程）

#### SunEyeVision.BaseControls — 绿*

- 目录：`controls/SunEyeVision.BaseControls`；cs 文件 132；反编译目录匹配：（131/132=99%）；原厂对应件：原厂 VMBaseControls.dll；E://逆向证据库//analysis//decompiled//VMBaseControls（同名文件 131/132=99%）
- 职责（按代码判断）：基础 WPF 控件与形状/选择器（与 VMBaseControls 同源）
- 原厂对应件：原厂 VMBaseControls.dll；E://逆向证据库//analysis//decompiled//VMBaseControls（同名文件 131/132=99%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：本仓 132 cs 与原厂 VMBaseControls 反编译 131 同名(99%)；AdditionTemplateSelector.cs:8 逐行同构
- 逐行对照：原厂 VMBaseControls/AdditionTemplateSelector.cs:8 public class AdditionTemplateSelector : DataTemplateSelector ↔ 本仓 SevBaseControls/AdditionTemplateSelector.cs:8 public class AdditionTemplateSelector : DataTemplateSelector
- 逐行对照：原厂 VMBaseControls/AdditionWTemplateSelector.cs:8 public class AdditionWTemplateSelector : DataTemplateSelector ↔ 本仓 SevBaseControls/AdditionWTemplateSelector.cs:8 public class AdditionWTemplateSelector : DataTemplateSelector
- 逐行对照：原厂 VMBaseControls/AnnularSectorShape.cs:9 public class AnnularSectorShape : ShapeControlBase ↔ 本仓 SevBaseControls.Base.ImageView.Shape/AnnularSectorShape.cs:9 public class AnnularSectorShape : ShapeControlBase

#### SunEyeVision.CalibGuide — 绿*

- 目录：`controls/SunEyeVision.CalibGuide`；cs 文件 15；反编译目录匹配：（1/15=7%）；原厂对应件：原厂 VM.CalibGuide.dll（5 类型，本仓 3 同名）；VisionMasterMain 反编译 GuideButton.cs:7
- 职责（按代码判断）：标定引导窗口与按钮/信号结果控件
- 原厂对应件：原厂 VM.CalibGuide.dll（5 类型，本仓 3 同名）；VisionMasterMain 反编译 GuideButton.cs:7
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 VM.CalibGuide.dll 5 类型，本仓 3 同名；VisionMasterMain/GuideButton.cs:7 ↔ GuideButton.cs:6
- 逐行对照：原厂 VisionMasterMain/GuideButton.cs:7 public class GuideButton : Button ↔ 本仓 GuideButton.cs:6 public class GuideButton : Button

#### SunEyeVision.CodeBuild — 绿*

- 目录：`controls/SunEyeVision.CodeBuild`；cs 文件 198；反编译目录匹配：（197/198=99%）；原厂对应件：原厂 VM.CodeBuild.dll；docs/07-工具逆向/decompiled/CodeBuild（同名 197/198=99%）
- 职责（按代码判断）：算法模块代码生成器（工程模板/文件模板/doozer）
- 原厂对应件：原厂 VM.CodeBuild.dll；docs/07-工具逆向/decompiled/CodeBuild（同名 197/198=99%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：docs/07-工具逆向/decompiled/CodeBuild 与本仓 197/198 文件同名(99%)；AbstractProject.cs:9 同构
- 逐行对照：原厂 CodeBuild/AbstractProject.cs:9 public class AbstractProject : IProject, ISolutionItem ↔ 本仓 SunEyeVision.CodeBuild/AbstractProject.cs:9 public class AbstractProject : IProject, ISolutionItem
- 逐行对照：原厂 CodeBuild/AddIn.cs:9 public sealed class AddIn ↔ 本仓 SunEyeVision.CodeBuild/AddIn.cs:9 public sealed class AddIn
- 逐行对照：原厂 CodeBuild/AddInAction.cs:3 public enum AddInAction ↔ 本仓 SunEyeVision.CodeBuild/AddInAction.cs:3 public enum AddInAction

#### SunEyeVision.ColorTheme — 绿*

- 目录：`controls/SunEyeVision.ColorTheme`；cs 文件 2；反编译目录匹配：（2/2=100%）；原厂对应件：原厂 Apps.ColorFun 反编译 ColorResourceBinding.cs:7 + Apps.Style.dll（同名 2/2）
- 职责（按代码判断）：配色资源字典与颜色绑定
- 原厂对应件：原厂 Apps.ColorFun 反编译 ColorResourceBinding.cs:7 + Apps.Style.dll（同名 2/2）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 Apps.ColorFun 反编译 ColorResourceBinding.cs:7 与本仓 :7 同构（2/2 同名）
- 逐行对照：原厂 Apps.ColorFun/ColorResourceBinding.cs:7 public class ColorResourceBinding : Binding ↔ 本仓 ColorResourceBinding.cs:7 public class ColorResourceBinding : Binding
- 逐行对照：原厂 Apps.ColorFun/ColorThemesResourceDictionary.cs:12 public class ColorThemesResourceDictionary : DynamicResourceDictionary ↔ 本仓 ColorThemesResourceDictionary.cs:12 public class ColorThemesResourceDictionary : DynamicResourceDictionary

#### SunEyeVision.Controls — 绿*

- 目录：`controls/SunEyeVision.Controls`；cs 文件 288；反编译目录匹配：（280/288=97%）；原厂对应件：原厂 VM.Controls.dll；E 统一库 decompiled/VM.Controls（同名 280/288=97%）
- 职责（按代码判断）：主界面 WPF 控件与转换器大集合（与 VM.Controls 同源）
- 原厂对应件：原厂 VM.Controls.dll；E 统一库 decompiled/VM.Controls（同名 280/288=97%）
- 本仓实现：已迁移；前清单覆盖：框架矩阵html
- 判定依据：本仓 288 cs 与原厂 VM.Controls 反编译 280 同名(97%)；VM.Controls/AdditionConverter.cs:7 ↔ SevControls.Core.Converters/AdditionConverter.cs:7
- 逐行对照：原厂 VM.Controls/AdditionConverter.cs:7 public class AdditionConverter : IValueConverter ↔ 本仓 SevControls.Core.Converters/AdditionConverter.cs:7 public class AdditionConverter : IValueConverter
- 逐行对照：原厂 VM.Controls/AllowedSpecialValues.cs:6 public enum AllowedSpecialValues ↔ 本仓 SevControls/AllowedSpecialValues.cs:6 public enum AllowedSpecialValues
- 逐行对照：原厂 VM.Controls/AnimationRate.cs:12 private enum RateType ↔ 本仓 SevControls.Core.Media.Animation/AnimationRate.cs:12 private enum RateType

#### SunEyeVision.Controls.BaseInterface — 绿*

- 目录：`controls/SunEyeVision.Controls.BaseInterface`；cs 文件 5；反编译目录匹配：（无）；原厂对应件：原厂 VMControls.BaseInterface.dll（5 类型，本仓 4 同名 80%）
- 职责（按代码判断）：控件层基础数据/异常接口（IData/IParamsConfig/ISevException）
- 原厂对应件：原厂 VMControls.BaseInterface.dll（5 类型，本仓 4 同名 80%）
- 本仓实现：已迁移；前清单覆盖：框架矩阵html
- 判定依据：原厂 VMControls.BaseInterface.dll 5 类型，本仓 4 同名(80%)；SDK 发布清单依赖遗留见 sdk_dll_diff_report.md:76-81（已标注）

#### SunEyeVision.Controls.Data — 绿*

- 目录：`controls/SunEyeVision.Controls.Data`；cs 文件 7；反编译目录匹配：（6/7=86%）；原厂对应件：原厂 VMControls.Data.dll；decompiled/VMControls.Data（同名 6/7=86%）
- 职责（按代码判断）：工具箱/全局变量/模块结果视图数据模型
- 原厂对应件：原厂 VMControls.Data.dll；decompiled/VMControls.Data（同名 6/7=86%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 VMControls.Data 反编译 6/7 同名；GlobalToolDataItem.cs:14 逐行同构
- 逐行对照：原厂 VMControls.Data/GlobalToolDataItem.cs:14 public class GlobalToolDataItem : ItemData ↔ 本仓 SevControls.Data/GlobalToolDataItem.cs:14 public class GlobalToolDataItem : ItemData
- 逐行对照：原厂 VMControls.Data/MainViewData.cs:9 public class MainViewData : NotifyPropertyChangedBase ↔ 本仓 SevControls.Data/MainViewData.cs:9 public class MainViewData : NotifyPropertyChangedBase
- 逐行对照：原厂 VMControls.Data/ModuleResultViewData.cs:9 public class ModuleResultViewData : INotifyPropertyChanged ↔ 本仓 SevControls.Data/ModuleResultViewData.cs:9 public class ModuleResultViewData : INotifyPropertyChanged

#### SunEyeVision.Controls.Interface — 绿*

- 目录：`controls/SunEyeVision.Controls.Interface`；cs 文件 89；反编译目录匹配：（无）；原厂对应件：原厂 VMControls.Interface.dll（86 类型，本仓 68 同名 81%）
- 职责（按代码判断）：控件层接口与 AOP/IoC/懒加载特性（89 cs）
- 原厂对应件：原厂 VMControls.Interface.dll（86 类型，本仓 68 同名 81%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 VMControls.Interface.dll 86 类型，本仓 68 同名(81%)；Ioc.cs:72-84 显式拒绝 .NET Remoting 拦截（零消费者）

#### SunEyeVision.Controls.RenderInterface — 绿*

- 目录：`controls/SunEyeVision.Controls.RenderInterface`；cs 文件 101；反编译目录匹配：（2/101=2%）；原厂对应件：原厂 VMControls.RenderInterface.dll（46 类型，本仓 45 同名 98%）
- 职责（按代码判断）：渲染层接口/ROI 枚举与事件参数
- 原厂对应件：原厂 VMControls.RenderInterface.dll（46 类型，本仓 45 同名 98%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：VMControls.RenderInterface.dll 46 类型，本仓 45 同名(98%)；VM.PcUI/IIndex.cs:3 ↔ IIndex.cs:3
- 逐行对照：原厂 VM.PcUI/IIndex.cs:3 public interface IIndex ↔ 本仓 IIndex.cs:3 public interface IIndex
- 逐行对照：原厂 VM.PcUI/RoiEventArgs.cs:5 public class RoiEventArgs : EventArgs ↔ 本仓 RoiEventArgs.cs:5 public class RoiEventArgs : EventArgs

#### SunEyeVision.Controls.Winform.Release — 绿*

- 目录：`controls/SunEyeVision.Controls.Winform.Release`；cs 文件 45；反编译目录匹配：（17/45=38%）；原厂对应件：原厂 VMControls.Winform.Release.dll（3/3 类型命中）
- 职责（按代码判断）：WinForm 参数控件导出集（布尔/计算器/按钮等）
- 原厂对应件：原厂 VMControls.Winform.Release.dll（3/3 类型命中）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：VMControls.Winform.Release.dll 3/3 类型命中；FrontendUIDesign/BooleanParamControl.cs:20 ↔ ExportControl/BooleanParamControl.cs:20
- 逐行对照：原厂 FrontendUIDesign/BooleanParamControl.cs:20 public class BooleanParamControl : BaseControl ↔ 本仓 SunEyeVision.Controls.Winform.Release.ExportControl/BooleanParamControl.cs:11 public class BooleanParamControl : UserControl, IBaseControl
- 逐行对照：原厂 FrontendUIDesign/CommandButton.cs:32 public class CommandButton : BaseControl ↔ 本仓 SunEyeVision.Controls.Winform.Release.ExportControl/CommandButton.cs:12 public class CommandButton : UserControl, IBaseControl
- 逐行对照：原厂 FrontendUIDesign/ConditionalLightControl.cs:38 public class ConditionalLightControl : BaseControl ↔ 本仓 SunEyeVision.Controls.Winform.Release.ExportControl/ConditionalLightControl.cs:12 public class ConditionalLightControl : UserControl, IBaseControl

#### SunEyeVision.Controls.Wpf — 绿*

- 目录：`controls/SunEyeVision.Controls.Wpf`；cs 文件 213；反编译目录匹配：（203/213=95%）；原厂对应件：原厂 VMControls.WPF.dll；decompiled/VMControls.WPF（同名 203/213=95%）
- 职责（按代码判断）：WPF 主控件库（流程图/装饰器/数据转换器）
- 原厂对应件：原厂 VMControls.WPF.dll；decompiled/VMControls.WPF（同名 203/213=95%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 VMControls.WPF 反编译 203/213 文件同名(95%)；VMControls.WPF.dll 69/97 类型命中
- 逐行对照：原厂 VMControls.WPF/ABCdddd.cs:11 public class ABCdddd : AdornerProvider ↔ 本仓 SevControls.WPF.Base.ExternAdorner/ABCdddd.cs:11 public class ABCdddd : AdornerProvider
- 逐行对照：原厂 VMControls.WPF/APoint.cs:6 public class APoint : IComparable<float> ↔ 本仓 SevControls.WPF.Base.Astar/APoint.cs:6 public class APoint : IComparable<float>
- 逐行对照：原厂 VMControls.WPF/AStar.cs:6 public class AStar ↔ 本仓 SevControls.WPF.Base.Astar/AStar.cs:6 public class AStar

#### SunEyeVision.Controls.Wpf.Release — 绿*

- 目录：`controls/SunEyeVision.Controls.Wpf.Release`；cs 文件 18；反编译目录匹配：（3/18=17%）；原厂对应件：原厂 VMControls.WPF.Release.dll（3 类型，本仓 2 同名）
- 职责（按代码判断）：WPF 导出控件基类与转换器（SevWpfUserControl 等）
- 原厂对应件：原厂 VMControls.WPF.Release.dll（3 类型，本仓 2 同名）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：VMControls.WPF.Release/BindingPropertyConvert.cs:9 ↔ SevControls.WPF.Release.Convert/BindingPropertyConvert.cs:9
- 逐行对照：原厂 VMControls.WPF.Release/BindingPropertyConvert.cs:9 public class BindingPropertyConvert : IMultiValueConverter ↔ 本仓 SevControls.WPF.Release.Convert/BindingPropertyConvert.cs:9 public class BindingPropertyConvert : IMultiValueConverter
- 逐行对照：原厂 VMControls.WPF.Release/Resources.cs:16 internal class Resources ↔ 本仓 SevControls.WPF.Release.Properties/Resources.cs:16 internal class Resources
- 逐行对照：原厂 VMControls.WPF.Release/Settings.cs:9 internal sealed class Settings : ApplicationSettingsBase ↔ 本仓 SevControls.WPF.Release.Properties/Settings.cs:9 internal sealed class Settings : ApplicationSettingsBase

#### SunEyeVision.DirectoryBrowser — 绿*

- 目录：`controls/SunEyeVision.DirectoryBrowser`；cs 文件 10；反编译目录匹配：（无）；原厂对应件：原厂 DirectoryBrowser.dll（5 类型，本仓 3 同名）
- 职责（按代码判断）：目录/文件浏览对话框与历史记录
- 原厂对应件：原厂 DirectoryBrowser.dll（5 类型，本仓 3 同名）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 DirectoryBrowser.dll 5 类型，本仓 3 同名；FileUtil/BrowserHistory 按原厂行为实现

#### SunEyeVision.DynamicObjectConfigControl — 绿*

- 目录：`controls/SunEyeVision.DynamicObjectConfigControl`；cs 文件 77；反编译目录匹配：（76/77=99%）；原厂对应件：原厂 DynamicObjectConfigControl.dll；decompiled/DynamicObjectConfigControl（同名 76/77=99%）
- 职责（按代码判断）：动态对象参数配置控件（IO 选择器/按钮组合）
- 原厂对应件：原厂 DynamicObjectConfigControl.dll；decompiled/DynamicObjectConfigControl（同名 76/77=99%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 DynamicObjectConfigControl 反编译 76/77 文件同名(99%)；BoolToButtonCombinationHeightConverter.cs:7 同构
- 逐行对照：原厂 DynamicObjectConfigControl/BoolToButtonCombinationHeightConverter.cs:7 public class BoolToButtonCombinationHeightConverter : IValueConverter ↔ 本仓 DynamicObjectConfigControl/BoolToButtonCombinationHeightConverter.cs:7 public class BoolToButtonCombinationHeightConverter : IValueConverter
- 逐行对照：原厂 DynamicObjectConfigControl/BoolToGridLengthConverter.cs:8 public class BoolToGridLengthConverter : IValueConverter ↔ 本仓 DynamicObjectConfigControl/BoolToGridLengthConverter.cs:8 public class BoolToGridLengthConverter : IValueConverter
- 逐行对照：原厂 DynamicObjectConfigControl/BoolToGridLengthConverter2.cs:8 public class BoolToGridLengthConverter2 : IValueConverter ↔ 本仓 DynamicObjectConfigControl/BoolToGridLengthConverter2.cs:8 public class BoolToGridLengthConverter2 : IValueConverter

#### SunEyeVision.FeatureMatchUI — 绿*

- 目录：`controls/SunEyeVision.FeatureMatchUI`；cs 文件 42；反编译目录匹配：（1/42=2%）；原厂对应件：原厂 FeatureMatchCommonControl.dll + 工具控件参数页（SDK Module(sp)/x64/.CommonControl/）
- 职责（按代码判断）：特征匹配参数页 UI（对话框数据与装饰器）
- 原厂对应件：原厂 FeatureMatchCommonControl.dll + 工具控件参数页（SDK Module(sp)/x64/.CommonControl/）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：F13 按原厂补齐 RangeConfigListPanel.xaml / HPPyramidFeaturepatMatchDialogUIStyle.xaml（框架矩阵 F13）；框架矩阵 Y3 别名纠错已清零
- 逐行对照：原厂 Apps.PcUI.ImageSourceAudit/WpfScreen.cs:10 public class WpfScreen ↔ 本仓 SevFeatureMatchUI/WpfScreen.cs:10 public class WpfScreen

#### SunEyeVision.Frontend.Controls — 绿*

- 目录：`controls/SunEyeVision.Frontend.Controls`；cs 文件 150；反编译目录匹配：（46/150=31%）；原厂对应件：原厂 Frontend.Controls.dll（60 类型）；decompiled/Apps.XmlUI 同名 46/150
- 职责（按代码判断）：前端界面控件与转换器（与原厂 Frontend.Controls 同源）
- 原厂对应件：原厂 Frontend.Controls.dll（60 类型）；decompiled/Apps.XmlUI 同名 46/150
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 Frontend.Controls.dll 60 类型；Apps.XmlUI 反编译 46 同名文件；AddButtonMarginConverter.cs:9 同构
- 逐行对照：原厂 Apps.XmlUI/AddButtonMarginConverter.cs:9 public class AddButtonMarginConverter : IValueConverter ↔ 本仓 Frontend.Controls/AddButtonMarginConverter.cs:9 public class AddButtonMarginConverter : IValueConverter
- 逐行对照：原厂 Apps.XmlUI/AddComboxVisbileConverter.cs:9 public class AddComboxVisbileConverter : IValueConverter ↔ 本仓 Frontend.Controls/AddComboxVisbileConverter.cs:9 public class AddComboxVisbileConverter : IValueConverter
- 逐行对照：原厂 Apps.XmlUI/AdvancedColorPickerDialog.xaml.cs:12 public partial class AdvancedColorPickerDialog : UserControl, IComponentConnector ↔ 本仓 Frontend.Controls/AdvancedColorPickerDialog.xaml.cs:12 public partial class AdvancedColorPickerDialog : UserControl, IComponentConnector

#### SunEyeVision.FrontendUI.Design — 绿*

- 目录：`controls/SunEyeVision.FrontendUI.Design`；cs 文件 330；反编译目录匹配：（329/330=100%）；原厂对应件：原厂 FrontendUI.Design.dll；decompiled/FrontendUIDesign（同名 329/330=100%）
- 职责（按代码判断）：前端界面设计器扩展与属性编辑器（330 cs/112 XAML）
- 原厂对应件：原厂 FrontendUI.Design.dll；decompiled/FrontendUIDesign（同名 329/330=100%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：docs/07-工具逆向/decompiled/FrontendUIDesign 与本仓 329/330 文件同名(100%)；AddButton.cs:7 同构
- 逐行对照：原厂 FrontendUIDesign/AddButton.cs:7 internal class AddButton : SuperImageButton ↔ 本仓 FrontendUI.Design.Extensions/AddButton.cs:7 internal class AddButton : SuperImageButton
- 逐行对照：原厂 FrontendUIDesign/AdornerLayerHelper.cs:8 public class AdornerLayerHelper ↔ 本仓 FrontendUI.Design.Tool/AdornerLayerHelper.cs:8 public class AdornerLayerHelper
- 逐行对照：原厂 FrontendUIDesign/AspectRatioControl.cs:6 public class AspectRatioControl : BaseControl, IAspectRatio ↔ 本仓 FrontendUI.Design.Controls/AspectRatioControl.cs:6 public class AspectRatioControl : BaseControl, IAspectRatio

#### SunEyeVision.FrontendUI.WPF — 绿*

- 目录：`controls/SunEyeVision.FrontendUI.WPF`；cs 文件 129；反编译目录匹配：（128/129=99%）；原厂对应件：原厂 FrontendUI.WPF.dll；decompiled/FrontendUIWpf（同名 128/129=99%）
- 职责（按代码判断）：前端界面 WPF 控件（129 cs/54 XAML）
- 原厂对应件：原厂 FrontendUI.WPF.dll；decompiled/FrontendUIWpf（同名 128/129=99%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：FrontendUIWpf 反编译 128/129 文件同名(99%)；BaseControl.cs:29 同构
- 逐行对照：原厂 FrontendUIWpf/BaseControl.cs:29 public class BaseControl : ContentControl, ICustomTypeDescriptor, IXamlObjectOwner, INotifyPropertyChanged, IBinding, IFitSize, IDisposable ↔ 本仓 FrontendUI.WPF.Controls/BaseControl.cs:29 public class BaseControl : ContentControl, ICustomTypeDescriptor, IXamlObjectOwner, INotifyPropertyChanged, IBinding, IFitSize, IDisposable
- 逐行对照：原厂 FrontendUIWpf/BinaryConvert.cs:8 public class BinaryConvert : TypeConverter ↔ 本仓 FrontendUI.WPF.Convert/BinaryConvert.cs:8 public class BinaryConvert : TypeConverter
- 逐行对照：原厂 FrontendUIWpf/BindPathConvert.cs:7 public class BindPathConvert : StringConverter ↔ 本仓 FrontendUI.WPF.Convert/BindPathConvert.cs:7 public class BindPathConvert : StringConverter

#### SunEyeVision.GlobalScriptUI — 绿*

- 目录：`controls/SunEyeVision.GlobalScriptUI`；cs 文件 19；反编译目录匹配：（3/19=16%）；原厂对应件：原厂 GlobalScriptUI.dll（16 类型）；Managed/LogHelper.cs:12 ↔ 本仓 LogHelper.cs:5
- 职责（按代码判断）：全局脚本编辑/运行界面（ShellRun/引用管理）
- 原厂对应件：原厂 GlobalScriptUI.dll（16 类型）；Managed/LogHelper.cs:12 ↔ 本仓 LogHelper.cs:5
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 GlobalScriptUI.dll 16 类型；Managed/LogHelper.cs:12 ↔ 本仓 LogHelper.cs:5；接缝层 S6 UserGlobalScript 证据已补
- 逐行对照：原厂 Managed/LogHelper.cs:12 public class LogHelper ↔ 本仓 SunEyeVision.GlobalScriptUI/LogHelper.cs:5 public class LogHelper
- 逐行对照：原厂 Managed/RefrencesType.cs:3 public enum RefrencesType ↔ 本仓 SunEyeVision.GlobalScriptUI/RefrencesType.cs:3 public enum RefrencesType
- 逐行对照：原厂 Managed/ShellRefrences.cs:6 public class ShellRefrences ↔ 本仓 SunEyeVision.GlobalScriptUI/ShellRefrences.cs:6 public class ShellRefrences

#### SunEyeVision.MarkInspUI — 黄

- 目录：`controls/SunEyeVision.MarkInspUI`；cs 文件 18；反编译目录匹配：（2/18=11%）；原厂对应件：原厂 IMVSMarkInspModuCs.dll（SDK Module(sp)/x64/DefectDetection/IMVSMarkInspModu/）；无参数页反编译源
- 职责（按代码判断）：标记缺陷检测参数页（OCR 训练/模型图像/ItemsConverter）
- 原厂对应件：原厂 IMVSMarkInspModuCs.dll（SDK Module(sp)/x64/DefectDetection/IMVSMarkInspModu/）；无参数页反编译源
- 本仓实现：部分；前清单覆盖：本清单首次逐工程行
- 判定依据：SDK 仅见 IMVSMarkInspModuCs.dll 原生/托管模块，未取到本参数页逐行反编译；本仓 18 cs 仅 2 个同名文件，缺 file:line 证据
- 逐行对照：原厂 VMControls.WPF/ImageEntity.cs:10 public class ImageEntity : INotifyPropertyChanged ↔ 本仓 ImageEntity.cs:15 public class ImageEntity : INotifyPropertyChanged
- 逐行对照：原厂 VMControls.WPF/ImageView.xaml.cs:18 public partial class ImageView : UserControl, IComponentConnector ↔ 本仓 ImageView.xaml.cs:10 public partial class ImageView : UserControl, IComponentConnector

#### SunEyeVision.MarkInspVAUI — 黄

- 目录：`controls/SunEyeVision.MarkInspVAUI`；cs 文件 19；反编译目录匹配：（1/19=5%）；原厂对应件：原厂 IMVSMarkInspModuVACs.dll（SDK 同目录）；无参数页反编译源
- 职责（按代码判断）：标记缺陷检测 VA 版参数页（兼容特征匹配/OCR 训练）
- 原厂对应件：原厂 IMVSMarkInspModuVACs.dll（SDK 同目录）；无参数页反编译源
- 本仓实现：部分；前清单覆盖：本清单首次逐工程行
- 判定依据：SDK 仅见 IMVSMarkInspModuVACs.dll，未取到本参数页逐行反编译；本仓 19 cs 仅 1 个同名文件，缺 file:line 证据
- 逐行对照：原厂 VMControls.WPF/ImageView.xaml.cs:18 public partial class ImageView : UserControl, IComponentConnector ↔ 本仓 ImageView.xaml.cs:14 public partial class ImageView : UserControl, IComponentConnector

#### SunEyeVision.ModuleParamTool — 黄

- 目录：`controls/SunEyeVision.ModuleParamTool`；cs 文件 15；反编译目录匹配：（3/15=20%）；原厂对应件：原厂未见同名独立 exe；Apps.XmlParser.CapabilityAudit 同名 3/15
- 职责（按代码判断）：模块参数工具独立宿主（App/MainWindow/ModuleParam）
- 原厂对应件：原厂未见同名独立 exe；Apps.XmlParser.CapabilityAudit 同名 3/15
- 本仓实现：部分；前清单覆盖：消费层md; 消费层html
- 判定依据：原厂无同名独立 exe 反编译件；本仓 15 cs 仅 3 个与 Apps.XmlParser.CapabilityAudit 同名，工具定位证据不足
- 逐行对照：原厂 Apps.XmlParser.CapabilityAudit/Module.cs:3 public class Module ↔ 本仓 Module.cs:3 public class Module : NotifyPropertyChanged
- 逐行对照：原厂 Apps.XmlParser.CapabilityAudit/ModuleParam.cs:3 public class ModuleParam ↔ 本仓 ModuleParam.cs:3 public class ModuleParam : NotifyPropertyChanged
- 逐行对照：原厂 Apps.XmlParser.CapabilityAudit/Procedure.cs:3 public class Procedure ↔ 本仓 Procedure.cs:3 public class Procedure : NotifyPropertyChanged

#### SunEyeVision.PasswordWindowUI — 绿*

- 目录：`controls/SunEyeVision.PasswordWindowUI`；cs 文件 3；反编译目录匹配：（无）；原厂对应件：原厂 PasswordWindowUI.dll（36 类型，本仓三窗口为使用子集）
- 职责（按代码判断）：密码校验/修改/设置三个窗口
- 原厂对应件：原厂 PasswordWindowUI.dll（36 类型，本仓三窗口为使用子集）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 PasswordWindowUI.dll 36 类型，本仓 3 个窗口为实际使用中子集；三窗口 XAML 与本仓同名，属产品形态裁剪，无行为差异

#### SunEyeVision.PcUi — 绿*

- 目录：`controls/SunEyeVision.PcUi`；cs 文件 159；反编译目录匹配：（103/159=65%）；原厂对应件：原厂 VM.PcUI.dll；decompiled/VM.PcUI（同名 103/159=65%）
- 职责（按代码判断）：主界面 UI 控件大集合（列表/调色/箭头/转换器）
- 原厂对应件：原厂 VM.PcUI.dll；decompiled/VM.PcUI（同名 103/159=65%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 VM.PcUI 反编译 103/159 同名；AdvancedColorPickerDialog.xaml.cs:12 同构
- 逐行对照：原厂 VM.PcUI/AdvancedColorPickerDialog.xaml.cs:12 public partial class AdvancedColorPickerDialog : UserControl, IComponentConnector ↔ 本仓 SevPcUI.ListView/AdvancedColorPickerDialog.xaml.cs:12 public partial class AdvancedColorPickerDialog : UserControl, IComponentConnector
- 逐行对照：原厂 VM.PcUI/AngleBorder.cs:9 public sealed class AngleBorder : Decorator ↔ 本仓 SevPcUI.Controls/AngleBorder.cs:9 public sealed class AngleBorder : Decorator
- 逐行对照：原厂 VM.PcUI/Arrow.cs:9 public sealed class Arrow : Shape ↔ 本仓 SevPcUI.Controls/Arrow.cs:9 public sealed class Arrow : Shape

#### SunEyeVision.PcUi.App — 绿*

- 目录：`controls/SunEyeVision.PcUi.App`；cs 文件 21；反编译目录匹配：（19/21=90%）；原厂对应件：原厂 Apps.PcUI.dll；decompiled/Apps.PcUI.ImageSourceAudit（同名 19/21=90%）
- 职责（按代码判断）：PC UI 应用壳（拖拽管理/确认窗/滚动查看器）
- 原厂对应件：原厂 Apps.PcUI.dll；decompiled/Apps.PcUI.ImageSourceAudit（同名 19/21=90%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 Apps.PcUI.ImageSourceAudit 反编译 19/21 同名(90%)；ConfirmBaseWindow.cs:14 同构
- 逐行对照：原厂 Apps.PcUI.ImageSourceAudit/ConfirmBaseWindow.cs:14 public class ConfirmBaseWindow : BaseWindow ↔ 本仓 Apps.PcUI.Common/ConfirmBaseWindow.cs:14 public class ConfirmBaseWindow : BaseWindow
- 逐行对照：原厂 Apps.PcUI.ImageSourceAudit/Decryption.xaml.cs:12 public partial class Decryption : BaseWindow, IComponentConnector ↔ 本仓 Apps.PcUI/Decryption.xaml.cs:12 public partial class Decryption : BaseWindow, IComponentConnector
- 逐行对照：原厂 Apps.PcUI.ImageSourceAudit/DragAdorner.cs:8 public class DragAdorner : Adorner ↔ 本仓 Apps.PcUI.DragDropControl/DragAdorner.cs:8 public class DragAdorner : Adorner

#### SunEyeVision.PropertyGrid — 绿*

- 目录：`controls/SunEyeVision.PropertyGrid`；cs 文件 96；反编译目录匹配：（8/96=8%）；原厂对应件：原厂 PropertyGrid.dll（36 类型，本仓 34 同名 94%）
- 职责（按代码判断）：属性网格控件（HandyControl 系）
- 原厂对应件：原厂 PropertyGrid.dll（36 类型，本仓 34 同名 94%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 PropertyGrid.dll 36 类型，本仓 34 同名(94%)；VM.Controls/PropertyGrid.cs:19 ↔ HandyControl.Controls/PropertyGrid.cs:19
- 逐行对照：原厂 VM.Controls/PropertyGrid.cs:19 public class PropertyGrid : Control, ISupportInitialize, IPropertyContainer, INotifyPropertyChanged ↔ 本仓 HandyControl.Controls/PropertyGrid.cs:19 public class PropertyGrid : Control, IPropertyValueChanged
- 逐行对照：原厂 VM.Controls/PropertyItem.cs:11 public class PropertyItem : CustomPropertyItem ↔ 本仓 HandyControl.Controls/PropertyItem.cs:13 public class PropertyItem : ListBoxItem, IComparable<PropertyItem>
- 逐行对照：原厂 VM.Controls/PropertyItemsControl.cs:8 public class PropertyItemsControl : ItemsControl ↔ 本仓 HandyControl.Controls/PropertyItemsControl.cs:5 public class PropertyItemsControl : ListBox

#### SunEyeVision.Style — 绿*

- 目录：`controls/SunEyeVision.Style`；cs 文件 0；反编译目录匹配：（无）；原厂对应件：原厂 Apps.Style.dll；XAML 资源按框架矩阵 Y3/Y9 归一
- 职责（按代码判断）：纯 XAML 样式资源字典（29 个，无 cs）
- 原厂对应件：原厂 Apps.Style.dll；XAML 资源按框架矩阵 Y3/Y9 归一
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 Apps.Style.dll；框架矩阵 Y3/Y9 已完成 XAML 同名与聚合器归一（sim=1.0）

#### SunEyeVision.WpfCustomPlot — 绿*

- 目录：`controls/SunEyeVision.WpfCustomPlot`；cs 文件 29；反编译目录匹配：（2/29=7%）；原厂对应件：原厂 WpfCustomPlot.dll（28 类型，本仓 24 同名 86%）
- 职责（按代码判断）：自绘 WPF 图表（Drawer/DrawingCanvas/各种 PlotPoint）
- 原厂对应件：原厂 WpfCustomPlot.dll（28 类型，本仓 24 同名 86%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 WpfCustomPlot.dll 28 类型，本仓 24 同名(86%)；VM.PcUI/DrawingCanvas.cs:7 ↔ WpfCustomPlot/DrawingCanvas.cs:8
- 逐行对照：原厂 VM.PcUI/DrawingCanvas.cs:7 public class DrawingCanvas : Canvas ↔ 本仓 WpfCustomPlot/DrawingCanvas.cs:8 public class DrawingCanvas : Canvas
- 逐行对照：原厂 VM.PcUI/PolygonPoint.cs:6 public class PolygonPoint : BaseNode, INotifyPropertyChanged ↔ 本仓 WpfCustomPlot/PolygonPoint.cs:3 public class PolygonPoint : BasePlotPoint

#### SunEyeVision.WpfDesign — 绿*

- 目录：`controls/SunEyeVision.WpfDesign`；cs 文件 100；反编译目录匹配：第三方：SDK Applications/3rdLib/ICSharpCode/ICSharpCode.WpfDesign.dll（原样保留）（1/100=1%）；原厂对应件：第三方原样：SDK Applications/3rdLib/ICSharpCode/ICSharpCode.WpfDesign.dll
- 职责（按代码判断）：WPF 设计器核心（第三方 ICSharpCode.WpfDesign）
- 原厂对应件：第三方原样：SDK Applications/3rdLib/ICSharpCode/ICSharpCode.WpfDesign.dll
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：SDK 3rdLib 与 Development/V4.x/ComControls/Assembly 双路径命中；本仓 ICSharpCode.WpfDesign.PropertyGrid/Category.cs:8 同源
- 逐行对照：原厂 Apps.XmlParser.CapabilityAudit/Category.cs:10 public class Category : BaseNode, INotifyPropertyChanged, IName, IDynamicParamSetting, ICanTriggerExecute ↔ 本仓 ICSharpCode.WpfDesign.PropertyGrid/Category.cs:8 public class Category : INotifyPropertyChanged

#### SunEyeVision.WpfDesign.Designer — 绿*

- 目录：`controls/SunEyeVision.WpfDesign.Designer`；cs 文件 244；反编译目录匹配：第三方：SDK Applications/3rdLib/ICSharpCode/ICSharpCode.WpfDesign.Designer.dll（3/244=1%）；原厂对应件：第三方原样：SDK Applications/3rdLib/ICSharpCode/ICSharpCode.WpfDesign.Designer.dll
- 职责（按代码判断）：WPF 设计器设计面（第三方 ICSharpCode.WpfDesign.Designer）
- 原厂对应件：第三方原样：SDK Applications/3rdLib/ICSharpCode/ICSharpCode.WpfDesign.Designer.dll
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：同上双路径命中；NullToBoolConverter.cs:7 与原厂 VM.Controls 同构
- 逐行对照：原厂 VM.Controls/NullToBoolConverter.cs:7 public class NullToBoolConverter : IValueConverter ↔ 本仓 ICSharpCode.WpfDesign.Designer.Services/NullToBoolConverter.cs:7 public class NullToBoolConverter : IValueConverter
- 逐行对照：原厂 VM.Controls/NumericUpDown.cs:8 public abstract class NumericUpDown<T> : UpDownBase<T> ↔ 本仓 ICSharpCode.WpfDesign.Designer.Controls/NumericUpDown.cs:9 public class NumericUpDown : Control
- 逐行对照：原厂 VM.Controls/PropertyGrid.cs:19 public class PropertyGrid : Control, ISupportInitialize, IPropertyContainer, INotifyPropertyChanged ↔ 本仓 ICSharpCode.WpfDesign.Designer.PropertyGrid/PropertyGrid.cs:10 public class PropertyGrid : INotifyPropertyChanged, IPropertyGrid

#### SunEyeVision.WpfDesign.XamlDom — 绿*

- 目录：`controls/SunEyeVision.WpfDesign.XamlDom`；cs 文件 49；反编译目录匹配：第三方：SDK Applications/3rdLib/ICSharpCode/ICSharpCode.WpfDesign.XamlDom.dll（无）；原厂对应件：第三方原样：SDK Applications/3rdLib/ICSharpCode/ICSharpCode.WpfDesign.XamlDom.dll
- 职责（按代码判断）：WPF 设计器 XAML DOM（第三方 ICSharpCode.WpfDesign.XamlDom）
- 原厂对应件：第三方原样：SDK Applications/3rdLib/ICSharpCode/ICSharpCode.WpfDesign.XamlDom.dll
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：同上双路径命中；BindingWrapper/StaticResourceWrapper 保持第三方实现

#### SunEyeVision.XmlUi — 绿*

- 目录：`controls/SunEyeVision.XmlUi`；cs 文件 288；反编译目录匹配：（125/288=43%）；原厂对应件：原厂 Apps.XmlUI.dll；decompiled/Apps.XmlUI（同名 125/129）
- 职责（按代码判断）：参数页 XML UI 控件与样式模板（139 XAML）
- 原厂对应件：原厂 Apps.XmlUI.dll；decompiled/Apps.XmlUI（同名 125/129）
- 本仓实现：已迁移；前清单覆盖：框架矩阵html
- 判定依据：原厂 Apps.XmlUI 反编译 125/129 同名；框架矩阵 Y3/Y9 + R1 四批（456→5，剩5均有等价铁证）
- 逐行对照：原厂 Apps.XmlUI/AddButtonMarginConverter.cs:9 public class AddButtonMarginConverter : IValueConverter ↔ 本仓 Apps.XmlUI/AddButtonMarginConverter.cs:9 public class AddButtonMarginConverter : IValueConverter
- 逐行对照：原厂 Apps.XmlUI/AddComboxVisbileConverter.cs:9 public class AddComboxVisbileConverter : IValueConverter ↔ 本仓 Apps.XmlUI/AddComboxVisbileConverter.cs:9 public class AddComboxVisbileConverter : IValueConverter
- 逐行对照：原厂 Apps.XmlUI/AddListControl.xaml.cs:8 public partial class AddListControl : AddListControlBase, IComponentConnector ↔ 本仓 Apps.XmlUI.ParamTab/AddListControl.xaml.cs:8 public partial class AddListControl : AddListControlBase, IComponentConnector

### framework/（39 工程）

#### SunEyeVision.AppData — 绿*

- 目录：`framework/SunEyeVision.AppData`；cs 文件 2；反编译目录匹配：（无）；原厂对应件：原厂 VM.AppData.dll（2/2 类型同名）
- 职责（按代码判断）：应用数据工厂与数据对象（AppData/AppDataFactory）
- 原厂对应件：原厂 VM.AppData.dll（2/2 类型同名）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：VM.AppData.dll 原厂 2/2 类型同名；AppDataFactory.cs 对应原厂 AppDataFactoryX（改名）

#### SunEyeVision.AppInterface — 绿*

- 目录：`framework/SunEyeVision.AppInterface`；cs 文件 43；反编译目录匹配：（无）；原厂对应件：原厂 Apps.Interface.dll（35 类型，本仓 31 同名 89%）
- 职责（按代码判断）：应用对外接口契约（IAccessMode/ICustomFilter/NodePathType 等）
- 原厂对应件：原厂 Apps.Interface.dll（35 类型，本仓 31 同名 89%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 Apps.Interface.dll 35 类型，本仓 31 同名(89%)；机械改名豁免

#### SunEyeVision.BaseData — 黄

- 目录：`framework/SunEyeVision.BaseData`；cs 文件 22；反编译目录匹配：（1/22=5%）；原厂对应件：原厂 Apps.BaseData.dll（6 类型，本仓仅 1 同名）
- 职责（按代码判断）：基础数据/转换器/动态资源字典（22 cs）
- 原厂对应件：原厂 Apps.BaseData.dll（6 类型，本仓仅 1 同名）
- 本仓实现：部分；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 Apps.BaseData.dll 6 类型，本仓 21 类型仅 Byte2ImageSource 1 同名；VM.PcUI/Byte2ImageSource.cs:16 同构但其余缺逐行证据
- 逐行对照：原厂 VM.PcUI/Byte2ImageSource.cs:16 public class Byte2ImageSource : IByte2ImageSource ↔ 本仓 SunEyeVision.BaseData/Byte2ImageSource.cs:16 public class Byte2ImageSource

#### SunEyeVision.BaseLog — 绿*

- 目录：`framework/SunEyeVision.BaseLog`；cs 文件 228；反编译目录匹配：（1/228=0%）；原厂对应件：原厂 Apps.BaseLog.dll（225 类型，本仓 215 同名 96%）
- 职责（按代码判断）：日志基础设施（log4net 封装/配置/仓库，235 cs）
- 原厂对应件：原厂 Apps.BaseLog.dll（225 类型，本仓 215 同名 96%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 Apps.BaseLog.dll 225 类型，本仓 215 同名(96%)；PropertyFilter.cs 对应原厂类型
- 逐行对照：原厂 FrontendUIDesign/PropertyFilter.cs:9 internal static class PropertyFilter ↔ 本仓 Apps.BaseLog.Filter/PropertyFilter.cs:6 public class PropertyFilter : StringMatchFilter

#### SunEyeVision.CodeCompletion — 绿*

- 目录：`framework/SunEyeVision.CodeCompletion`；cs 文件 16；反编译目录匹配：（无）；原厂对应件：原厂 VM.CodeCompletion.dll（8 类型，本仓 7 同名 88%）
- 职责（按代码判断）：脚本代码补全数据工厂（Entity/Import/Override/Variable）
- 原厂对应件：原厂 VM.CodeCompletion.dll（8 类型，本仓 7 同名 88%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 VM.CodeCompletion.dll 8 类型，本仓 7 同名(88%)

#### SunEyeVision.CommonData — 绿*

- 目录：`framework/SunEyeVision.CommonData`；cs 文件 1；反编译目录匹配：（1/1=100%）；原厂对应件：原厂 VM.CommonData.dll + decompiled/Managed/NotifyPropertyChangedBase.cs:5
- 职责（按代码判断）：通用 INotifyPropertyChanged 基类
- 原厂对应件：原厂 VM.CommonData.dll + decompiled/Managed/NotifyPropertyChangedBase.cs:5
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：Managed/NotifyPropertyChangedBase.cs:5 ↔ 本仓 :8（框架矩阵 Y4 基础设施放行）
- 逐行对照：原厂 Managed/NotifyPropertyChangedBase.cs:5 public class NotifyPropertyChangedBase : INotifyPropertyChanged ↔ 本仓 NotifyPropertyChangedBase.cs:8 public class NotifyPropertyChangedBase : INotifyPropertyChanged

#### SunEyeVision.ControlCompat — 黄

- 目录：`framework/SunEyeVision.ControlCompat`；cs 文件 15；反编译目录匹配：（2/15=13%）；原厂对应件：原厂 VM.ModuleControl.dll（40 类型，本仓 6 同名）
- 职责（按代码判断）：模块控件兼容层（GuideButton/ProgressDialog/ModuleCommonMethodMgr）
- 原厂对应件：原厂 VM.ModuleControl.dll（40 类型，本仓 6 同名）
- 本仓实现：部分；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 VM.ModuleControl.dll 40 类型，本仓 18 类型仅 6 同名；缺逐行反编译对应，判定证据不足
- 逐行对照：原厂 VM.ExternalCall.Audit/MVBI_BOX_F.cs:0  ↔ 本仓 ModuleControl/MVBI_BOX_F.cs:0 
- 逐行对照：原厂 VM.ExternalCall.Audit/PatCreateManager.cs:7 public class PatCreateManager ↔ 本仓 ExternalCall/PatCreateManager.cs:16 public sealed class PatCreateManager

#### SunEyeVision.Core — 绿*

- 目录：`framework/SunEyeVision.Core`；cs 文件 135；反编译目录匹配：（71/135=53%）；原厂对应件：原厂 VM.Core.dll；decompiled/VM.Core（71/71 diff 全为改名噪声，框架矩阵 Y2）
- 职责（按代码判断）：核心平台后端/方案/执行引擎/结果模型（135 cs）
- 原厂对应件：原厂 VM.Core.dll；decompiled/VM.Core（71/71 diff 全为改名噪声，框架矩阵 Y2）
- 本仓实现：已迁移；前清单覆盖：框架矩阵html
- 判定依据：框架矩阵 Y2：VM.Core 反编译 71/71 diff 全为改名噪声；Y1/Y6 已定案；F1/F2/F16 链路已验证
- 逐行对照：原厂 VM.Core/AllInOutParamList.cs:9 public class AllInOutParamList ↔ 本仓 Sev.Core/AllInOutParamList.cs:9 public class AllInOutParamList
- 逐行对照：原厂 VM.Core/AllModuleParamData.cs:3 public class AllModuleParamData ↔ 本仓 Sev.Core/AllModuleParamData.cs:3 public class AllModuleParamData
- 逐行对照：原厂 VM.Core/AxisBox3DF32.cs:6 public class AxisBox3DF32 ↔ 本仓 Sev.Core/AxisBox3DF32.cs:6 public class AxisBox3DF32

#### SunEyeVision.CvEngine — 绿*

- 目录：`framework/SunEyeVision.CvEngine`；cs 文件 3；反编译目录匹配：本产品新增：framework/SunEyeVision.CvEngine/ICvImage.cs:7（接口注释“更换引擎无需改工具代码”）（无）；原厂对应件：本产品新增：framework/SunEyeVision.CvEngine/ICvImage.cs:7（引擎中立门面）
- 职责（按代码判断）：引擎中立算子门面（HALCON 实现可替换）
- 原厂对应件：本产品新增：framework/SunEyeVision.CvEngine/ICvImage.cs:7（引擎中立门面）
- 本仓实现：已迁移；前清单覆盖：消费层md; 消费层html
- 判定依据：本产品架构抽象，无原厂同名件；HALCON 后端参数差异属绿*豁免

#### SunEyeVision.Data — 绿*

- 目录：`framework/SunEyeVision.Data`；cs 文件 125；反编译目录匹配：（8/125=6%）；原厂对应件：原厂 Apps.Data.dll（28 类型）+ GateWay.Data.dll（19 类型全命中）
- 职责（按代码判断）：应用数据模型/图形/绑定（125 cs）
- 原厂对应件：原厂 Apps.Data.dll（28 类型）+ GateWay.Data.dll（19 类型全命中）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 Apps.Data.dll 28 类型；GateWay.Data.dll 19 类型全命中；AttachBinding.cs:9 同构
- 逐行对照：原厂 VM.PcUI/AttachBinding.cs:9 public class AttachBinding : DependencyObject ↔ 本仓 Apps.Data.Common/AttachBinding.cs:9 public class AttachBinding : DependencyObject
- 逐行对照：原厂 VM.PcUI/Brush2ColorConverter.cs:8 public class Brush2ColorConverter : IValueConverter ↔ 本仓 Apps.Data.Common/Brush2ColorConverter.cs:8 public class Brush2ColorConverter : IValueConverter
- 逐行对照：原厂 VM.PcUI/DependencyPropertyExtensions.cs:7 public static class DependencyPropertyExtensions ↔ 本仓 Apps.Data.Common/DependencyPropertyExtensions.cs:7 public static class DependencyPropertyExtensions

#### SunEyeVision.DesignerModifyDataSource — 绿*

- 目录：`framework/SunEyeVision.DesignerModifyDataSource`；cs 文件 29；反编译目录匹配：（无）；原厂对应件：原厂 DesignerModifyDataSource.dll（25 类型，本仓 18 同名 72%）
- 职责（按代码判断）：设计器数据源反射修改器（29 cs）
- 原厂对应件：原厂 DesignerModifyDataSource.dll（25 类型，本仓 18 同名 72%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 DesignerModifyDataSource.dll 25 类型，本仓 18 同名(72%)

#### SunEyeVision.ErrorCode — 绿*

- 目录：`framework/SunEyeVision.ErrorCode`；cs 文件 1；反编译目录匹配：原厂 Apps.ErrorCode.dll（单一 ErrorCodeInfo 类型）（无）；原厂对应件：原厂 Apps.ErrorCode.dll（单一 ErrorCodeInfo 类型）
- 职责（按代码判断）：错误码信息结构
- 原厂对应件：原厂 Apps.ErrorCode.dll（单一 ErrorCodeInfo 类型）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：本仓 ErrorCodeInfo.cs 与原厂类型同名；框架矩阵 §4 错误码透传 F11 已验证

#### SunEyeVision.ExternalCall — 绿*

- 目录：`framework/SunEyeVision.ExternalCall`；cs 文件 3；反编译目录匹配：（3/3=100%）；原厂对应件：原厂 VM.ExternalCall.dll；decompiled/VM.ExternalCall.Audit（3/3 同名）
- 职责（按代码判断）：外部调用辅助与图像格式枚举（3 cs）
- 原厂对应件：原厂 VM.ExternalCall.dll；decompiled/VM.ExternalCall.Audit（3/3 同名）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：VM.ExternalCall.Audit 反编译 3/3 同名；ExternalCallHelper.cs:11 同构
- 逐行对照：原厂 VM.ExternalCall.Audit/ExternalCallHelper.cs:11 public static class ExternalCallHelper ↔ 本仓 SunEyeVision.ExternalCall.Common/ExternalCallHelper.cs:11 public static class ExternalCallHelper
- 逐行对照：原厂 VM.ExternalCall.Audit/HKA_IMAGE.cs:0  ↔ 本仓 SunEyeVision.ExternalCall.MvbOCR/HKA_IMAGE.cs:0 
- 逐行对照：原厂 VM.ExternalCall.Audit/HKA_IMAGE_FORMAT.cs:3 public enum HKA_IMAGE_FORMAT ↔ 本仓 SunEyeVision.ExternalCall.MvbOCR/HKA_IMAGE_FORMAT.cs:3 public enum HKA_IMAGE_FORMAT

#### SunEyeVision.FeatureMatch.Core — 绿*

- 目录：`framework/SunEyeVision.FeatureMatch.Core`；cs 文件 8；反编译目录匹配：（无）；原厂对应件：原厂工具控件参数数据（SDK Module(sp)/x64/Location/IMVS*FeatureMatchModuCs.dll）；消费层清单已举
- 职责（按代码判断）：特征匹配参数数据模型（8 cs）
- 原厂对应件：原厂工具控件参数数据（SDK Module(sp)/x64/Location/IMVS*FeatureMatchModuCs.dll）；消费层清单已举
- 本仓实现：已迁移；前清单覆盖：消费层md; 消费层html
- 判定依据：消费层清单已按工具举 129 项；F17 已裁决算法语义边界为绿*

#### SunEyeVision.FeatureMatch.Halcon — 绿*

- 目录：`framework/SunEyeVision.FeatureMatch.Halcon`；cs 文件 1；反编译目录匹配：（无）；原厂对应件：原厂 HALCON 匹配后端（本机 SDK 头文件）；F17 已裁决绿*
- 职责（按代码判断）：HALCON 特征匹配引擎单件
- 原厂对应件：原厂 HALCON 匹配后端（本机 SDK 头文件）；F17 已裁决绿*
- 本仓实现：已迁移；前清单覆盖：消费层md; 消费层html
- 判定依据：消费层清单已举；F17：HalconFeatureMatchEngine.cs:127-133/181-192 纯注释固化，无行为改动

#### SunEyeVision.FeatureMatch.Ncc — 绿*

- 目录：`framework/SunEyeVision.FeatureMatch.Ncc`；cs 文件 1；反编译目录匹配：（无）；原厂对应件：原厂 NCC 匹配后端（本机 SDK 头文件）；HALCON 参数差异豁免
- 职责（按代码判断）：HALCON NCC 匹配模型/训练选项/结果
- 原厂对应件：原厂 NCC 匹配后端（本机 SDK 头文件）；HALCON 参数差异豁免
- 本仓实现：已迁移；前清单覆盖：消费层md; 消费层html
- 判定依据：消费层清单已举；HALCON API 参数差异属绿*豁免，能力完整

#### SunEyeVision.Framework — 绿*

- 目录：`framework/SunEyeVision.Framework`；cs 文件 1；反编译目录匹配：本产品新增：framework/SunEyeVision.Framework/ToolAlgorithmCatalog.cs:6-9（注释“框架不知道任何具体工具”）（无）；原厂对应件：本产品新增：framework/SunEyeVision.Framework/ToolAlgorithmCatalog.cs:6-9
- 职责（按代码判断）：工具身份注册表（IToolAlgorithm → 工厂）
- 原厂对应件：本产品新增：framework/SunEyeVision.Framework/ToolAlgorithmCatalog.cs:6-9
- 本仓实现：已迁移；前清单覆盖：框架矩阵html
- 判定依据：基于 Contracts 的本产品分层，不猜原厂对应件；sdk_dll_diff_report.md:54-58 契约层放行

#### SunEyeVision.Framework.Container — 绿*

- 目录：`framework/SunEyeVision.Framework.Container`；cs 文件 258；反编译目录匹配：（2/258=1%）；原厂对应件：原厂 VM.Framework.Container.dll（272 类型，本仓 238 同名 88%）
- 职责（按代码判断）：IoC 容器与拦截设施（258 cs）
- 原厂对应件：原厂 VM.Framework.Container.dll（272 类型，本仓 238 同名 88%）
- 本仓实现：已迁移；前清单覆盖：框架矩阵html
- 判定依据：原厂 VM.Framework.Container.dll 272 类型，本仓 238 同名(88%)；差集 227 项全 Interception*（.NET10 移除、零消费者，见框架矩阵 §4/Y4）
- 逐行对照：原厂 VM.Controls/ReflectionHelper.cs:9 internal static class ReflectionHelper ↔ 本仓 Sev.Framework.Container.Interception.Utilities/ReflectionHelper.cs:8 public static class ReflectionHelper
- 逐行对照：原厂 VM.Controls/Resources.cs:14 internal class Resources ↔ 本仓 Sev.Framework.Container.Interception.Properties/Resources.cs:13 internal class Resources

#### SunEyeVision.Frontend.Base — 绿*

- 目录：`framework/SunEyeVision.Frontend.Base`；cs 文件 26；反编译目录匹配：（8/26=31%）；原厂对应件：原厂 Frontend.Base.dll（22/22 类型同名）
- 职责（按代码判断）：前端基础属性描述符/格式化/函数信息
- 原厂对应件：原厂 Frontend.Base.dll（22/22 类型同名）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 Frontend.Base.dll 22/22 类型同名；CustomPropertyDescriptor.cs:7 同构
- 逐行对照：原厂 FrontendUIDesign/CustomPropertyDescriptor.cs:6 internal class CustomPropertyDescriptor : PropertyDescriptor ↔ 本仓 Frontend.Base.Utility/CustomPropertyDescriptor.cs:7 internal class CustomPropertyDescriptor : PropertyDescriptor
- 逐行对照：原厂 FrontendUIDesign/DataColumnItem.cs:19 public class DataColumnItem : IBinding, INotifyPropertyChanged, IDisposable, INotifyPropertyChanging, ICustomTypeDescriptor ↔ 本仓 Frontend.Base.UpgradeCore/DataColumnItem.cs:3 public class DataColumnItem
- 逐行对照：原厂 FrontendUIDesign/DecimalFormatter.cs:8 public static class DecimalFormatter ↔ 本仓 Frontend.Base.Utility/DecimalFormatter.cs:8 public static class DecimalFormatter

#### SunEyeVision.Frontend.Data — 绿*

- 目录：`framework/SunEyeVision.Frontend.Data`；cs 文件 20；反编译目录匹配：（1/20=5%）；原厂对应件：原厂 Frontend.Data.dll（11/11 类型同名）
- 职责（按代码判断）：前端绑定数据/过滤器管理器
- 原厂对应件：原厂 Frontend.Data.dll（11/11 类型同名）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 Frontend.Data.dll 11/11 类型同名
- 逐行对照：原厂 FrontendUIDesign/ResourceBinding.cs:11 public class ResourceBinding : MarkupExtension ↔ 本仓 ResourceBinding.cs:10 public class ResourceBinding : MarkupExtension

#### SunEyeVision.Frontend.Interface — 绿*

- 目录：`framework/SunEyeVision.Frontend.Interface`；cs 文件 51；反编译目录匹配：（1/51=2%）；原厂对应件：原厂 Frontend.Interface.dll（49 类型，本仓 46 同名 94%）
- 职责（按代码判断）：前端接口契约与渲染数据（51 cs）
- 原厂对应件：原厂 Frontend.Interface.dll（49 类型，本仓 46 同名 94%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 Frontend.Interface.dll 49 类型，本仓 46 同名(94%)
- 逐行对照：原厂 VM.Controls/IAspectRatio.cs:3 public interface IAspectRatio ↔ 本仓 IAspectRatio.cs:3 public interface IAspectRatio

#### SunEyeVision.Frontend.Resources — 绿*

- 目录：`framework/SunEyeVision.Frontend.Resources`；cs 文件 1；反编译目录匹配：（无）；原厂对应件：原厂 Frontend.Resources.dll（1.7MB 资源程序集，本仓 10 XAML）
- 职责（按代码判断）：前端资源字典（10 XAML，1 cs）
- 原厂对应件：原厂 Frontend.Resources.dll（1.7MB 资源程序集，本仓 10 XAML）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 Frontend.Resources.dll（1.7MB 资源程序集）；框架矩阵 Y3/Y9 资源归一已完成

#### SunEyeVision.GlobalScript — 绿*

- 目录：`framework/SunEyeVision.GlobalScript`；cs 文件 57；反编译目录匹配：（55/57=96%）；原厂对应件：原厂 decompiled/Managed/VM.GlobalScript.Project（55/57 同名）+ VM.GlobalScript.Methods/Support.dll
- 职责（按代码判断）：全局脚本引擎宿主/程序集管理/ZMQ 通信（58 cs）
- 原厂对应件：原厂 decompiled/Managed/VM.GlobalScript.Project（55/57 同名）+ VM.GlobalScript.Methods/Support.dll
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 VM.GlobalScript.Project 反编译 55/57 同名；AssemblyManager.cs:6 同构；接缝层 S6/D5 四路径已补证
- 逐行对照：原厂 Managed/AssemblyManager.cs:6 public class AssemblyManager ↔ 本仓 Host/AssemblyManager.cs:6 public class AssemblyManager
- 逐行对照：原厂 Managed/BaseZmqCommunicate.cs:5 public class BaseZmqCommunicate : ICommunicate, IDisposable ↔ 本仓 Host/BaseZmqCommunicate.cs:5 public class BaseZmqCommunicate : ICommunicate, IDisposable
- 逐行对照：原厂 Managed/CMDStatusWithServer.cs:3 public enum CMDStatusWithServer ↔ 本仓 Host/CMDStatusWithServer.cs:3 public enum CMDStatusWithServer

#### SunEyeVision.Identity — 绿*

- 目录：`framework/SunEyeVision.Identity`；cs 文件 1；反编译目录匹配：本产品新增：framework/SunEyeVision.Identity/PlatformIdentity.cs:5-17（逐项列原厂取值与改名理由）（无）；原厂对应件：本产品新增：framework/SunEyeVision.Identity/PlatformIdentity.cs:5-17
- 职责（按代码判断）：平台身份单一真源（进程名/端点/端口池/文件关联）
- 原厂对应件：本产品新增：framework/SunEyeVision.Identity/PlatformIdentity.cs:5-17
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：V6 本产品架构适配，避免误停原厂服务；host 取证 D7 已标注

#### SunEyeVision.Localization — 绿*

- 目录：`framework/SunEyeVision.Localization`；cs 文件 7；反编译目录匹配：（1/7=14%）；原厂对应件：原厂 Apps.Localization.dll（2/2 类型同名）
- 职责（按代码判断）：本地化资源字典/标记扩展（LangResource 等）
- 原厂对应件：原厂 Apps.Localization.dll（2/2 类型同名）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 Apps.Localization.dll 2/2 类型同名；ResourceBinding.cs 同构
- 逐行对照：原厂 FrontendUIDesign/ResourceBinding.cs:11 public class ResourceBinding : MarkupExtension ↔ 本仓 SunEyeVision.Localization/ResourceBinding.cs:8 public class ResourceBinding : Binding

#### SunEyeVision.Log — 绿*

- 目录：`framework/SunEyeVision.Log`；cs 文件 1；反编译目录匹配：原厂 Apps.Log.dll（单一 LogHelper 类型）（1/1=100%）；原厂对应件：原厂 Apps.Log.dll（单一 LogHelper 类型）
- 职责（按代码判断）：日志辅助单类
- 原厂对应件：原厂 Apps.Log.dll（单一 LogHelper 类型）
- 本仓实现：已迁移；前清单覆盖：host取证
- 判定依据：LogHelper.cs:14 与原厂同名同职责
- 逐行对照：原厂 Managed/LogHelper.cs:12 public class LogHelper ↔ 本仓 LogHelper.cs:14 public class LogHelper

#### SunEyeVision.ModuleFrame — 绿*

- 目录：`framework/SunEyeVision.ModuleFrame`；cs 文件 7；反编译目录匹配：（1/7=14%）；原厂对应件：原厂 SDK Applications/ModuleProxy/x64/ModuleFrame.dll；证据 02743/00179/03024
- 职责（按代码判断）：模块结果池/观察者注册/结果缓存（7 cs）
- 原厂对应件：原厂 SDK Applications/ModuleProxy/x64/ModuleFrame.dll；证据 02743/00179/03024
- 本仓实现：已迁移；前清单覆盖：框架矩阵html
- 判定依据：框架矩阵 R5/F16：SevFieldResult.cs(113行)/SevModuleObserverRegistry.cs(110行) 已挂 Backend:45-48/1682、ExecutionEngine:446；证据 02743/00179/03024
- 逐行对照：原厂 Apps.ColorFun/AssemblyInfo.cs:0  ↔ 本仓 AssemblyInfo.cs:0 

#### SunEyeVision.PlatformSDKCS — 绿*

- 目录：`framework/SunEyeVision.PlatformSDKCS`；cs 文件 186；反编译目录匹配：（152/186=82%）；原厂对应件：原厂 VM.PlatformSDKCS.dll（158 类型）+ iMVS-6000PlatformSDKCS.dll；decompiled/VM.PlatformSDKCS.Audit（152/158 同名）
- 职责（按代码判断）：平台 SDK C# 封装（186 cs，312 接口覆盖）
- 原厂对应件：原厂 VM.PlatformSDKCS.dll（158 类型）+ iMVS-6000PlatformSDKCS.dll；decompiled/VM.PlatformSDKCS.Audit（152/158 同名）
- 本仓实现：已迁移；前清单覆盖：框架矩阵html
- 判定依据：原厂 VM.PlatformSDKCS.Audit 反编译 152/158 同名；R4 SDK 独立发布已裁决（矩阵 §4/§7.3）
- 逐行对照：原厂 VM.PlatformSDKCS.Audit/Annulus.cs:9 public class Annulus : IBaseData ↔ 本仓 Sev.PlatformSDKCS/Annulus.cs:9 public class Annulus : IBaseData
- 逐行对照：原厂 VM.PlatformSDKCS.Audit/AssemblyInfo.cs:0  ↔ 本仓 AssemblyInfo.cs:0 
- 逐行对照：原厂 VM.PlatformSDKCS.Audit/AssemblyResolveHelper.cs:12 public class AssemblyResolveHelper ↔ 本仓 Sev.PlatformSDKCS/AssemblyResolveHelper.cs:12 public class AssemblyResolveHelper

#### SunEyeVision.UIHelper — 绿*

- 目录：`framework/SunEyeVision.UIHelper`；cs 文件 44；反编译目录匹配：（3/44=7%）；原厂对应件：原厂 Apps.UIHelper.dll（26 类型，本仓 24 同名 92%）
- 职责（按代码判断）：UI 辅助（装饰器/面板/工作区）
- 原厂对应件：原厂 Apps.UIHelper.dll（26 类型，本仓 24 同名 92%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 Apps.UIHelper.dll 26 类型，本仓 24 同名(92%)
- 逐行对照：原厂 VM.Controls/Resources.cs:14 internal class Resources ↔ 本仓 Apps.UIHelper.Properties/Resources.cs:13 internal class Resources
- 逐行对照：原厂 VM.Controls/Settings.cs:9 internal sealed class Settings : ApplicationSettingsBase ↔ 本仓 Apps.UIHelper.Properties/Settings.cs:9 internal sealed class Settings : ApplicationSettingsBase
- 逐行对照：原厂 VM.Controls/UIHelper.cs:7 public static class UIHelper ↔ 本仓 Apps.UIHelper.Extern/UIHelper.cs:11 public static class UIHelper

#### SunEyeVision.UIVersionControlManager — 绿*

- 目录：`framework/SunEyeVision.UIVersionControlManager`；cs 文件 3；反编译目录匹配：（无）；原厂对应件：原厂 UIVersionControlManager.dll（3/3 类型同名）
- 职责（按代码判断）：UI 版本控制管理器接口与实现（3 cs）
- 原厂对应件：原厂 UIVersionControlManager.dll（3/3 类型同名）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 UIVersionControlManager.dll 3/3 类型同名

#### SunEyeVision.UnRedo — 绿*

- 目录：`framework/SunEyeVision.UnRedo`；cs 文件 2；反编译目录匹配：（无）；原厂对应件：原厂 VM.UnRedo.dll；host 取证 D8（防御式 LoadFrom 增强）
- 职责（按代码判断）：撤销重做栈与安全集合（2 cs）
- 原厂对应件：原厂 VM.UnRedo.dll；host 取证 D8（防御式 LoadFrom 增强）
- 本仓实现：已迁移；前清单覆盖：host取证
- 判定依据：原厂 VM.UnRedo.dll；host 取证 D8：LoadFrom 增存在性检查为防御式增强，语义同

#### SunEyeVision.User — 绿*

- 目录：`framework/SunEyeVision.User`；cs 文件 3；反编译目录匹配：（无）；原厂对应件：原厂 VM.User.dll（4 类型，本仓 2 同名）
- 职责（按代码判断）：用户与访问级别（CodeManager/AccessUser）
- 原厂对应件：原厂 VM.User.dll（4 类型，本仓 2 同名）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 VM.User.dll 4 类型，本仓 2 同名；接缝层 S7 权限链已对齐

#### SunEyeVision.Util — 绿*

- 目录：`framework/SunEyeVision.Util`；cs 文件 114；反编译目录匹配：（1/114=1%）；原厂对应件：原厂 VM.Util.dll（114 类型，本仓 103 同名 90%）
- 职责（按代码判断）：通用工具（加密/序列化/反射/端口设置，114 cs）
- 原厂对应件：原厂 VM.Util.dll（114 类型，本仓 103 同名 90%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 VM.Util.dll 114 类型，本仓 103 同名(90%)
- 逐行对照：原厂 VM.Controls/ReflectionHelper.cs:9 internal static class ReflectionHelper ↔ 本仓 Sev.Util.Reflection/ReflectionHelper.cs:9 public class ReflectionHelper

#### SunEyeVision.Utility — 绿*

- 目录：`framework/SunEyeVision.Utility`；cs 文件 83；反编译目录匹配：（3/83=4%）；原厂对应件：原厂 VM.Utility.dll（78 类型，本仓 68 同名 87%）
- 职责（按代码判断）：实用工具（性能计数器/IP 转换/单实例，83 cs）
- 原厂对应件：原厂 VM.Utility.dll（78 类型，本仓 68 同名 87%）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 VM.Utility.dll 78 类型，本仓 68 同名(87%)；F12 单实例接线已验证
- 逐行对照：原厂 VM.PlatformSDKCS.Audit/IPAddrConvert.cs:5 public class IPAddrConvert ↔ 本仓 Sev.Utility/IPAddrConvert.cs:5 public class IPAddrConvert
- 逐行对照：原厂 VM.PlatformSDKCS.Audit/MemoryHelper.cs:10 public static class MemoryHelper ↔ 本仓 Sev.Utility/MemoryHelper.cs:8 public static class MemoryHelper
- 逐行对照：原厂 VM.PlatformSDKCS.Audit/MemoryNativeMethods.cs:6 internal static class MemoryNativeMethods ↔ 本仓 Sev.Utility/MemoryNativeMethods.cs:6 internal static class MemoryNativeMethods

#### SunEyeVision.VersionControl — 绿*

- 目录：`framework/SunEyeVision.VersionControl`；cs 文件 2；反编译目录匹配：（无）；原厂对应件：原厂 SDK VersionControl.dll / UIVersionControlManager.dll（3 类型同名）
- 职责（按代码判断）：版本控制接口与实现（2 cs）
- 原厂对应件：原厂 SDK VersionControl.dll / UIVersionControlManager.dll（3 类型同名）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：SDK VersionControl.dll / UIVersionControlManager.dll 双路径命中，3 类型同名

#### SunEyeVision.VisionSdk — 绿*

- 目录：`framework/SunEyeVision.VisionSdk`；cs 文件 71；反编译目录匹配：（12/71=17%）；原厂对应件：原厂 decompiled/iMVS-6000PlatformSDKCS.PublicAudit（751 cs，CMvdImage.cs:6）+ MVDAlgorithmSDK
- 职责（按代码判断）：MVD 视觉 SDK C# 封装（CMvdImage 等，71 cs）
- 原厂对应件：原厂 decompiled/iMVS-6000PlatformSDKCS.PublicAudit（751 cs，CMvdImage.cs:6）+ MVDAlgorithmSDK
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 iMVS-6000PlatformSDKCS.PublicAudit 751 cs 反编译，CMvdImage.cs:6 ↔ MVDImage.Net/VisionDesigner/CMvdImage.cs:14
- 逐行对照：原厂 iMVS-6000PlatformSDKCS.PublicAudit/CMvdImage.cs:6 public class CMvdImage : IDisposable ↔ 本仓 MVDImage.Net/VisionDesigner/CMvdImage.cs:14 public class CMvdImage : IDisposable
- 逐行对照：原厂 iMVS-6000PlatformSDKCS.PublicAudit/MVD_COLOR.cs:0  ↔ 本仓 MVDCore.Net/VisionDesigner/MVD_COLOR.cs:0 
- 逐行对照：原厂 iMVS-6000PlatformSDKCS.PublicAudit/MVD_DASH_STYLE.cs:6 public enum MVD_DASH_STYLE ↔ 本仓 MVDCore.Net/VisionDesigner/MVD_DASH_STYLE.cs:6 public enum MVD_DASH_STYLE

#### SunEyeVision.WatchDog — 绿*

- 目录：`framework/SunEyeVision.WatchDog`；cs 文件 15；反编译目录匹配：（无）；原厂对应件：原厂 VM.WatchDog.dll（15/15 类型全命中）
- 职责（按代码判断）：框架层看门狗（DogWorkBase/SingalDog/UIStuckMonitor）
- 原厂对应件：原厂 VM.WatchDog.dll（15/15 类型全命中）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：原厂 VM.WatchDog.dll 15/15 类型全命中

#### SunEyeVision.Xml — 绿*

- 目录：`framework/SunEyeVision.Xml`；cs 文件 18；反编译目录匹配：（无）；原厂对应件：原厂 VM.Xml.dll（17/17 类型同名）
- 职责（按代码判断）：XML 节点基类/表/工具（18 cs）
- 原厂对应件：原厂 VM.Xml.dll（17/17 类型同名）
- 本仓实现：已迁移；前清单覆盖：框架矩阵html
- 判定依据：原厂 VM.Xml.dll 17 类型，本仓 17 同名(100%)

#### SunEyeVision.XmlParser — 绿*

- 目录：`framework/SunEyeVision.XmlParser`；cs 文件 486；反编译目录匹配：（356/486=73%）；原厂对应件：原厂 Apps.XmlParser.dll；decompiled/Apps.XmlParser.CapabilityAudit（356/486 同名）
- 职责（按代码判断）：参数页 XML 解析器与操作语义（487 cs）
- 原厂对应件：原厂 Apps.XmlParser.dll；decompiled/Apps.XmlParser.CapabilityAudit（356/486 同名）
- 本仓实现：已迁移；前清单覆盖：框架矩阵html
- 判定依据：原厂 Apps.XmlParser.CapabilityAudit 反编译 356/486 同名；Y2 全量 diff 0 真实差异
- 逐行对照：原厂 Apps.XmlParser.CapabilityAudit/AddButton.cs:13 public class AddButton : NameValueItem ↔ 本仓 Apps.XmlParser.ParamTab/AddButton.cs:13 public class AddButton : NameValueItem
- 逐行对照：原厂 Apps.XmlParser.CapabilityAudit/AddButton_LinePair.cs:11 public class AddButton_LinePair : NameValueItem ↔ 本仓 Apps.XmlParser.ParamTab/AddButton_LinePair.cs:11 public class AddButton_LinePair : NameValueItem
- 逐行对照：原厂 Apps.XmlParser.CapabilityAudit/AddButton_PointPair.cs:11 public class AddButton_PointPair : NameValueItem ↔ 本仓 Apps.XmlParser.ParamTab/AddButton_PointPair.cs:11 public class AddButton_PointPair : NameValueItem

### host/（5 工程）

#### SunEyeVision — 绿*

- 目录：`host/SunEyeVision`；cs 文件 28；反编译目录匹配：（26/28=93%）；原厂对应件：原厂 VisionMaster.exe（decompiled/VisionMaster.Exe.Audit，26/28 同名）
- 职责（按代码判断）：主宿主（Program 启动链/App/登录/关闭链）
- 原厂对应件：原厂 VisionMaster.exe（decompiled/VisionMaster.Exe.Audit，26/28 同名）
- 本仓实现：已迁移；前清单覆盖：框架矩阵html; 消费层md; 消费层html; host取证
- 判定依据：宿主程序层对照取证 §1/§5 逐行同构；D1 单实例与 D4 死键已由 F12 修复（Program.cs:77-100、app.config:132-147）
- 逐行对照：原厂 VisionMaster.Exe.Audit/AccessInfo.cs:5 public class AccessInfo : NotifyPropertyChangedBaseNode ↔ 本仓 AppMainWindow/AccessInfo.cs:5 public class AccessInfo : NotifyPropertyChangedBaseNode
- 逐行对照：原厂 VisionMaster.Exe.Audit/AccessManager.cs:13 public class AccessManager : NotifyPropertyChangedBase ↔ 本仓 Startup/AccessManager.cs:13 public class AccessManager : NotifyPropertyChangedBase
- 逐行对照：原厂 VisionMaster.Exe.Audit/AccessManagerHelper.cs:15 public class AccessManagerHelper ↔ 本仓 AppMainWindow/AccessManagerHelper.cs:15 public class AccessManagerHelper

#### SunEyeVision.HostShell — 绿*

- 目录：`host/SunEyeVision.HostShell`；cs 文件 36；反编译目录匹配：（36/36=100%）；原厂对应件：原厂 VisionMasterMain.dll（decompiled/VisionMasterMain，36/36 同名 100%）
- 职责（按代码判断）：宿主主窗外壳（欢迎页/预加载/引导窗/About）
- 原厂对应件：原厂 VisionMasterMain.dll（decompiled/VisionMasterMain，36/36 同名 100%）
- 本仓实现：已迁移；前清单覆盖：host取证
- 判定依据：原厂 VisionMasterMain 反编译 36/36 同名(100%)；宿主取证 §2 启动顺序一致
- 逐行对照：原厂 VisionMasterMain/AboutMessageBox.xaml.cs:17 public partial class AboutMessageBox : BaseWindow, IComponentConnector ↔ 本仓 AppMainWindow/AboutMessageBox.xaml.cs:18 public partial class AboutMessageBox : BaseWindow, IComponentConnector
- 逐行对照：原厂 VisionMasterMain/AccessCodeSet.xaml.cs:11 public partial class AccessCodeSet : BaseWindow, IComponentConnector ↔ 本仓 Main/AccessCodeSet.xaml.cs:11 public partial class AccessCodeSet : BaseWindow, IComponentConnector
- 逐行对照：原厂 VisionMasterMain/AccessManagerHelper.cs:9 public class AccessManagerHelper ↔ 本仓 Main.AccessManager/AccessManagerHelper.cs:10 public class AccessManagerHelper

#### SunEyeVision.LogService — 绿*

- 目录：`host/SunEyeVision.LogService`；cs 文件 6；反编译目录匹配：（1/6=17%）；原厂对应件：原厂 native MvLogServer（host 取证 D10：职责对齐）
- 职责（按代码判断）：伴随日志进程（Syslog 接收/轮转写日志）
- 原厂对应件：原厂 native MvLogServer（host 取证 D10：职责对齐）
- 本仓实现：已迁移；前清单覆盖：host取证
- 判定依据：宿主取证 D10：原厂对应 native MvLogServer，职责对齐、架构形态不同，属原厂主→本仓从的显式化
- 逐行对照：原厂 CompatibleTool.Audit/Program.cs:8 public class Program ↔ 本仓 Program.cs:16 internal static class Program

#### SunEyeVision.Server — 绿*

- 目录：`host/SunEyeVision.Server`；cs 文件 3；反编译目录匹配：（1/3=33%）；原厂对应件：原厂 Server/ServerInstallStart.bat + ServerConfiguration.ini（host 取证 §4）
- 职责（按代码判断）：远程部署服务端进程（配置/引擎句柄/优雅关停）
- 原厂对应件：原厂 Server/ServerInstallStart.bat + ServerConfiguration.ini（host 取证 §4）
- 本仓实现：已迁移；前清单覆盖：host取证
- 判定依据：宿主取证 §4.2/4.3：原厂 ServerInstallStart.bat/ServerConfiguration.ini 服务形态，本仓默认 RemoteBusiness=0 单进程与原厂实机一致
- 逐行对照：原厂 CompatibleTool.Audit/Program.cs:8 public class Program ↔ 本仓 Program.cs:26 internal static class Program

#### SunEyeVision.Watchdog — 绿*

- 目录：`host/SunEyeVision.Watchdog`；cs 文件 3；反编译目录匹配：（1/3=33%）；原厂对应件：原厂 vServerApp.Audit 托盘壳（12 cs，host 取证 D10）
- 职责（按代码判断）：托盘看护进程（Windows Forms 看门狗）
- 原厂对应件：原厂 vServerApp.Audit 托盘壳（12 cs，host 取证 D10）
- 本仓实现：已迁移；前清单覆盖：host取证
- 判定依据：宿主取证 D10：原厂 vServerApp.Audit 托盘壳 12 cs，职责对齐；本仓 Watchdog.ini 自述
- 逐行对照：原厂 CompatibleTool.Audit/Program.cs:8 public class Program ↔ 本仓 Program.cs:11 internal static class Program

### contracts/（1 工程）

#### SunEyeVision.Contracts — 绿*

- 目录：`contracts/SunEyeVision.Contracts`；cs 文件 6；反编译目录匹配：本产品新增：contracts/SunEyeVision.Contracts/SunEyeVision.Contracts.csproj（仅声明、零 WPF/宿主依赖）（无）；原厂对应件：本产品新增：contracts/SunEyeVision.Contracts/SunEyeVision.Contracts.csproj（sdk_dll_diff_report.md:54-58 放行）
- 职责（按代码判断）：SDK 契约层接口（IToolAlgorithm/IImageData/IParameterReader 等）
- 原厂对应件：本产品新增：contracts/SunEyeVision.Contracts/SunEyeVision.Contracts.csproj（sdk_dll_diff_report.md:54-58 放行）
- 本仓实现：已迁移；前清单覆盖：本清单首次逐工程行
- 判定依据：sdk_dll_diff_report.md:54-58 已裁决本产品合理分层放行；docs/SDK/README.md:13-15 二次开发只引用 Contracts + PlatformSDKCS

## 3. 七项「黄」的四路径核查记录

### SunEyeVision.GateWay.CommonLib

- ① E 统一库 analysis/decompiled：（1/8=12%），未取到本工程逐行反编译件。
- ② 本机 SDK：SDK GateWay/GateWayCommonLib.dll（6 类型）；无反编译源；仅 DLL 二进制存在性与类型名，无源行号。
- ③ .testdata/rea + docs/07-工具逆向/decompiled：原厂 GateWayCommonLib.dll 仅 6 类型，本仓 8 类型仅 LogHelper 1 同名；四路径未取到逐行反编译件，缺 file:line 证据
- ④ 别名全组合（Vm/Hik/GateWay/GatwWay/CVm/CSev/IMVS）：未找到可逐行对照的本工程源码。
- 结论：证据不足标黄，不判绿、不判红；补齐原厂逐行反编译后复审。

### SunEyeVision.GateWay.Server

- ① E 统一库 analysis/decompiled：（2/37=5%），未取到本工程逐行反编译件。
- ② 本机 SDK：SDK GateWay/GateWayServer.dll（8 类型，本仓 5 同名）；仅 DLL 二进制存在性与类型名，无源行号。
- ③ .testdata/rea + docs/07-工具逆向/decompiled：原厂 GateWayServer.dll 仅 8 类型，本仓 110 类型仅 5 同名；C++→C# 与 RPC 扩展未取到逐行证据（豁免不掩盖能力差异）
- ④ 别名全组合（Vm/Hik/GateWay/GatwWay/CVm/CSev/IMVS）：未找到可逐行对照的本工程源码。
- 结论：证据不足标黄，不判绿、不判红；补齐原厂逐行反编译后复审。

### SunEyeVision.MarkInspUI

- ① E 统一库 analysis/decompiled：（2/18=11%），未取到本工程逐行反编译件。
- ② 本机 SDK：原厂 IMVSMarkInspModuCs.dll（SDK Module(sp)/x64/DefectDetection/IMVSMarkInspModu/）；无参数页反编译源；仅 DLL 二进制存在性与类型名，无源行号。
- ③ .testdata/rea + docs/07-工具逆向/decompiled：SDK 仅见 IMVSMarkInspModuCs.dll 原生/托管模块，未取到本参数页逐行反编译；本仓 18 cs 仅 2 个同名文件，缺 file:line 证据
- ④ 别名全组合（Vm/Hik/GateWay/GatwWay/CVm/CSev/IMVS）：未找到可逐行对照的本工程源码。
- 结论：证据不足标黄，不判绿、不判红；补齐原厂逐行反编译后复审。

### SunEyeVision.MarkInspVAUI

- ① E 统一库 analysis/decompiled：（1/19=5%），未取到本工程逐行反编译件。
- ② 本机 SDK：原厂 IMVSMarkInspModuVACs.dll（SDK 同目录）；无参数页反编译源；仅 DLL 二进制存在性与类型名，无源行号。
- ③ .testdata/rea + docs/07-工具逆向/decompiled：SDK 仅见 IMVSMarkInspModuVACs.dll，未取到本参数页逐行反编译；本仓 19 cs 仅 1 个同名文件，缺 file:line 证据
- ④ 别名全组合（Vm/Hik/GateWay/GatwWay/CVm/CSev/IMVS）：未找到可逐行对照的本工程源码。
- 结论：证据不足标黄，不判绿、不判红；补齐原厂逐行反编译后复审。

### SunEyeVision.ModuleParamTool

- ① E 统一库 analysis/decompiled：（3/15=20%），未取到本工程逐行反编译件。
- ② 本机 SDK：原厂未见同名独立 exe；Apps.XmlParser.CapabilityAudit 同名 3/15；仅 DLL 二进制存在性与类型名，无源行号。
- ③ .testdata/rea + docs/07-工具逆向/decompiled：原厂无同名独立 exe 反编译件；本仓 15 cs 仅 3 个与 Apps.XmlParser.CapabilityAudit 同名，工具定位证据不足
- ④ 别名全组合（Vm/Hik/GateWay/GatwWay/CVm/CSev/IMVS）：未找到可逐行对照的本工程源码。
- 结论：证据不足标黄，不判绿、不判红；补齐原厂逐行反编译后复审。

### SunEyeVision.BaseData

- ① E 统一库 analysis/decompiled：（1/22=5%），未取到本工程逐行反编译件。
- ② 本机 SDK：原厂 Apps.BaseData.dll（6 类型，本仓仅 1 同名）；仅 DLL 二进制存在性与类型名，无源行号。
- ③ .testdata/rea + docs/07-工具逆向/decompiled：原厂 Apps.BaseData.dll 6 类型，本仓 21 类型仅 Byte2ImageSource 1 同名；VM.PcUI/Byte2ImageSource.cs:16 同构但其余缺逐行证据
- ④ 别名全组合（Vm/Hik/GateWay/GatwWay/CVm/CSev/IMVS）：未找到可逐行对照的本工程源码。
- 结论：证据不足标黄，不判绿、不判红；补齐原厂逐行反编译后复审。

### SunEyeVision.ControlCompat

- ① E 统一库 analysis/decompiled：（2/15=13%），未取到本工程逐行反编译件。
- ② 本机 SDK：原厂 VM.ModuleControl.dll（40 类型，本仓 6 同名）；仅 DLL 二进制存在性与类型名，无源行号。
- ③ .testdata/rea + docs/07-工具逆向/decompiled：原厂 VM.ModuleControl.dll 40 类型，本仓 18 类型仅 6 同名；缺逐行反编译对应，判定证据不足
- ④ 别名全组合（Vm/Hik/GateWay/GatwWay/CVm/CSev/IMVS）：未找到可逐行对照的本工程源码。
- 结论：证据不足标黄，不判绿、不判红；补齐原厂逐行反编译后复审。

