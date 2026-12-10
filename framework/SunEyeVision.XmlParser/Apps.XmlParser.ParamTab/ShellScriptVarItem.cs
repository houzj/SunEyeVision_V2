using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.PlatformSDKCS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.Localization;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 兼容别名：原自研行类型 ShellScriptVarItem 的职责已整体迁移到 <see cref="ShellDynamicIO"/>
/// （继承 DynamicIO 体系）。ShellCodeEditor.AddShellVariable 的旧签名仍引用本类型，故保留为一个
/// 不含任何自研逻辑的空派生类；新代码一律使用 ShellDynamicIO。
/// </summary>
public class ShellScriptVarItem : ShellDynamicIO
{
}

/// <summary>
/// 脚本类参数项基类（Shell / Python 两个控件共用变量表、端口同步与参数落库）。
///
/// 参数通道（反编译 ButtonSelecter_Shell.cs:439-524 / ButtonSelecter_PyShell.cs:263-356）：
/// AddInputParam / AddOutputParam —— 每行 <c>名称:类型:叶子1\r叶子2\n</c>，UTF-8；
/// ShellContent —— 脚本正文 UTF-8；CompileResult —— 预编译结果（原厂由模块回传）。
/// 端口：变量行即端口来源，行增删改后重建动态端口（原厂 AddIO / RemoveIO）。
/// </summary>
public abstract class ShellScriptParamItemBase : NameValueItem
{
	/// <summary>
	/// 端口类型 → 显示类型可勾选白名单（原厂 DynamicObjectManager.OutputDisplayDic.Keys，
	/// 该类型位于上层控件程序集，XmlParser 不可反向引用，按本仓既有口径内联）。
	/// </summary>
	internal static readonly HashSet<string> DisplayTypeWhitelist = new HashSet<string>(StringComparer.Ordinal)
	{
		"IMAGE", "PIXELIMAGE", "CIRCLE", "POINT", "ROIBOX", "Rect", "LINE",
		"CONTOURPOINTS", "ROIPOLYGON", "ROIANNULUS", "ELLIPSE", "pointset", "string"
	};

	/// <summary>
	/// 脚本变量名合法性（原厂 ShellHepler.IsValidIdentifier）。C# 侧复用 Core 的标识符校验；
	/// PyShell 侧还需拒绝 Python 关键字（本仓生成器同样按标识符输出属性名，沿用同一口径）。
	/// </summary>
	internal static bool IsValidVariableName(string value)
	{
		return SevScriptIdentifier.IsValid(value);
	}

	/// <summary>输入变量表参数键。</summary>
	public const string InputParamKey = "AddInputParam";

	/// <summary>输出变量表参数键。</summary>
	public const string OutputParamKey = "AddOutputParam";

	/// <summary>脚本正文参数键。</summary>
	public const string ScriptContentKey = "ShellContent";

	/// <summary>预编译结果参数键（原厂模块侧回传）。</summary>
	public const string CompileResultKey = "CompileResult";

	/// <summary>引用程序集清单参数（原厂 ShellModuleControl.decompiled.cs:273 写入同名键）。</summary>
	public const string ScriptRefrenceKey = "ScriptRefrence";

	/// <summary>
	/// 脚本加密数据键（原厂拼写就是 passward，见 ShellModuleControl.decompiled.cs:3859/3242）。
	/// 内容：UTF8 补零字节，格式 <c>true:密码</c> 或 <c>false:</c>。
	/// </summary>
	public const string PasswordKey = "passward";

	private const int MaxVarCount = 64;

	private string _shellContent = string.Empty;

	private string _compileResult = string.Empty;

	private DelegateCommand _addInputCommand;

	private DelegateCommand _addOutputCommand;

	private DelegateCommand<object> _moveUpCommand;

	private DelegateCommand<object> _moveDownCommand;

	private DelegateCommand _compileScriptCommand;

	private DelegateCommand _executeScriptCommand;

	private DelegateCommand _confirmScriptCommand;

	private DelegateCommand _editRefrencesCommand;

	private DelegateCommand _importScriptCommand;

	private DelegateCommand _exportScriptCommand;

	private DelegateCommand _exportProjectCommand;

	private DelegateCommand _clearCompileResultCommand;

	private DelegateCommand _enablePasswordCommand;

	private DelegateCommand _disablePasswordCommand;

	private DelegateCommand _unlockScriptCommand;

	/// <summary>
	/// 脚本正文编辑器 Loaded 灌初值命令（原厂 ShellRun.xaml.cs:413-423 / PyShellRun.xaml.cs:259-263
	/// OnLoad 里 ((TextEditor)...).Text = TargetValue 直接赋值）。DataTemplate 无 code-behind，
	/// 沿用本仓 i:EventTrigger + InvokeCommandAction + CommandParameter=编辑器控件，
	/// 由命令反射 textProp.SetValue 赋值，等价于原厂 handler 里的直接赋值。
	/// </summary>
	private DelegateCommand<object> _initializeScriptTextCommand;

	/// <summary>
	/// 脚本正文编辑器 TextChanged 回写命令（原厂 ShellRun.xaml.cs:738-741
	/// textEditorControl_TextChanged：TargetValue = ((TextEditor)(sender as ShellCodeEditor)).Text）。
	/// DataTemplate 无 code-behind，沿用本仓 i:EventTrigger + InvokeCommandAction +
	/// CommandParameter=编辑器控件（本仓 paramusercontroldatatemplate.xaml:1824 先例），
	/// 由命令读取编辑器 Text 回写到 ShellContentA，等价于把原厂 handler 的 sender 传进来。
	/// </summary>
	private DelegateCommand<object> _shellContentTextChangedCommand;

	/// <summary>
	/// 编译结果区 ScrollViewer 的 PreviewMouseWheel 命令（原厂 ShellRun.xaml.cs:744-757
	/// ScrollViewer_PreviewMouseWheel，由 ShellRun.xaml:141 的 PreviewMouseWheel="..." 挂接）。
	/// DataTemplate 无 code-behind，沿用本仓 i:EventTrigger + InvokeCommandAction +
	/// PassEventArgsToCommand 把 MouseWheelEventArgs 传进数据层，见 ParamTemplates.Shell.xaml 编译结果区。
	/// </summary>
	private DelegateCommand<object> _compileResultPreviewMouseWheelCommand;

	private bool _isPasswordEnabled;

	private bool _isShowPassword;

	private bool _isScriptUnlocked;

	private string _password = string.Empty;

	private ObservableCollection<ScriptReferenceRow> _refrenceItems;

	// 页签可见性：原厂 ButtonSelecter_Shell.cs:51-55 三个字段默认全部 true。
	private bool _isInputParamTabVisible = true;

	private bool _isOutputParamTabVisible = true;

	private bool _isDisplayParamTabVisible = true;

	private int _selectedTabIndex;

	// 「显示参数」页签的显示项缓存（对应原厂 GroupDisplayParam.DisplayItemsA）。
	private IList _displayItems;

	// 面板级容器（原厂 ButtonSelecter_Shell.cs:37-41、136-191）：ShellRun.xaml:74/82/90
	// 把三个子控件的 DataContext 分别指向这三个容器；行集合由 DynamicIOContainer.ItemsA 提供。
	private ShellModuleDynamicIO _shellInVarContainer;

	private ShellModuleDynamicIO _shellOutVarContainer;

	private ShellScriptDisplayContainer _shellDisplayContainer;

	// 导出工程外部编辑回同步：原厂由脚本宿主 ShellModuleManager.exe 用 2s 定时器监视
	// UserScript.cs（ShellModuleManager.decompiled.cs:81-83、177-180、688-706）。
	private DispatcherTimer _exportWatchTimer;

	private string _exportWatchPath;

	private DateTime _exportLastWriteTime;

	private bool _exportSyncBusy;

	private DelegateCommand _stopExportWatchCommand;

	/// <summary>原厂脚本宿主监视间隔 2000ms（ShellModuleManager.decompiled.cs:177）。</summary>
	private const int ExportWatchIntervalMilliseconds = 2000;

	/// <summary>原厂只在距上次记录超过 2 秒时读回（ShellModuleManager.decompiled.cs:699）。</summary>
	private const double ExportWatchQuietSeconds = 2.0;

	/// <summary>AlgorithmTab 里的默认脚本（XML 元素 Textinshell）。</summary>
	public string Textinshell;

	/// <summary>
	/// 原厂 ButtonSelecter_PyShell.TextinshellA（反编译 ButtonSelecter_PyShell.cs:59-70、108、120）：
	/// Python 脚本页外壳 <c>TargetValue="{Binding TextinshellA, Mode=TwoWay}"</c> 的绑定目标。
	///
	/// 原厂语义：get 返回 <see cref="Textinshell"/>，set 写回 <see cref="Textinshell"/> 并通知
	/// "TextinshellA"。本仓不能只读写该字段——本仓的活动正文通道是 <see cref="ShellContentA"/>
	/// （<see cref="GetParam"/> 用它承载已保存正文并写回参数 <c>ShellContent</c>，见 :1786-1792、
	/// :1016），只写 Textinshell 会让编辑器改动既不显示也不落库（Textinshell 只是 XML 里的默认脚本）。
	/// 因此本属性作为**独立 CLR 属性**（不是附加 DP）同时镜像两侧：get 取活动正文，set 同步写入
	/// Textinshell 与 ShellContentA。两个属性名保持原厂区分，不与 C# 版的 ShellContentA 合并成一个。
	/// </summary>
	public string TextinshellA
	{
		get
		{
			return ShellContentA;
		}
		set
		{
			Textinshell = value;
			ShellContentA = value;
			OnPropertyChanged("TextinshellA");
		}
	}

	/// <summary>该语言允许的变量类型（原厂各自 ShellDynamicIO.IoSelectValueTypes）。</summary>
	public abstract IList<string> ValueTypes { get; }

	/// <summary>语言名，用于提示文案。</summary>
	protected abstract string ScriptLanguageName { get; }

	/// <summary>脚本编辑器的语法高亮语言（原厂 ShellModuleControl 用 C#、PyShellModuleControl 用 Python）。</summary>
	public virtual string ScriptEditorLanguage => "C#";

	/// <summary>参数文本是否补 0 字节：Shell 侧补（UTF8GetBytesPadZero），Python 侧不补。</summary>
	protected virtual bool PadZeroBytes => true;

	/// <summary>
	/// 是否显示「编辑引用程序集」入口：原厂只有 C# 脚本控件有该对话框
	/// （ShellRun.xaml:121）；PyShellRun.xaml 无此按钮。
	/// </summary>
	public virtual bool SupportsReferenceEditing => true;

	/// <summary>
	/// 是否显示「导出工程」入口：原厂只有 C# 脚本控件有该按钮
	/// （ShellRun.xaml:122 btnExportSoluion）；PyShellRun.xaml 无此按钮。
	/// </summary>
	public virtual bool SupportsProjectExport => false;

	/// <summary>
	/// 左栏形态：C# 脚本是「输入参数 / 输出参数 / 显示参数」页签（ShellRun.xaml:68-91），
	/// Python 脚本是上下分栏——输入在上、输出在下、中间分隔条（PyShellRun.xaml:54-65）。
	/// </summary>
	public virtual bool UsesSplitVariablePane => false;

	/// <summary>页签形态（与 <see cref="UsesSplitVariablePane"/> 互斥，供模板控制可见性）。</summary>
	public bool SupportsVariableTabs => !UsesSplitVariablePane;

	/// <summary>新控件 InputParam / OutParam 的 AlternationCount 上限（原厂最多 64 个变量）。</summary>
	public int MaxItemCount => MaxVarCount;

	/// <summary>
	/// OutParam 排序按钮的隐藏行数。本侧框架级输出（ModuRunTime/ModuStatus/ResultShow）在建行时已过滤，
	/// 列表首行即用户首行，故为 0（原厂容器把框架行排在前面时要算进去）。
	/// </summary>
	public int HiddenCount => 0;

	/// <summary>新控件 Internal 编辑态入口：脚本未锁定即可编辑变量行（原厂 ShellRun.IsEditCode）。</summary>
	public bool IsEditCode => !IsScriptReadOnly;

	/// <summary>
	/// 右栏宽度权重，照搬原厂 ShellRun.xaml.cs:230-239：编辑器列固定 "586*"，
	/// 图像列由 <see cref="ScriptImageControlWidth"/> 给出（原厂有图分支 "550*"/200）。
	/// </summary>
	public string CodeImageControlWidth => "586*";

	/// <summary>脚本渲染列宽（原厂 ShellRun.xaml.cs:245-251 有图分支）。</summary>
	public string ScriptImageControlWidth => "550*";

	/// <summary>脚本渲染列最小宽度（原厂 ShellRun.xaml.cs:253-260 有图分支）。</summary>
	public double ScriptImageControlMinWidth => 200.0;

	/// <summary>页签宽度，照搬原厂 ShellRun.xaml.cs:266：英文 105 / 中文 76。</summary>
	public double TabItemWidth => AppLocalizationService.GetLang("Language") == "English" ? 105 : 76;

	/// <summary>
	/// 输入页签是否可见（原厂 ButtonSelecter_Shell.cs:280-295，默认 true 见 :51）。
	/// 宿主经 <c>ISpecialModuleParamTabVisible</c> 调用 <see cref="SetParamTabVisible"/> 改动本值
	/// （原厂 ParamsConfigControlBase.xaml.cs:326-362：StrModuleName=="ShellModule" 时转发到参数项）。
	/// </summary>
	public bool IsInputParamTabVisible
	{
		get => _isInputParamTabVisible;
		set
		{
			if (value == _isInputParamTabVisible)
			{
				return;
			}
			_isInputParamTabVisible = value;
			OnPropertyChanged("IsInputParamTabVisible");
			CheckAndUpdateSelectedTab();
		}
	}

	/// <summary>输出页签是否可见（原厂 ButtonSelecter_Shell.cs:297-312，默认 true 见 :53）。</summary>
	public bool IsOutputParamTabVisible
	{
		get => _isOutputParamTabVisible;
		set
		{
			if (value == _isOutputParamTabVisible)
			{
				return;
			}
			_isOutputParamTabVisible = value;
			OnPropertyChanged("IsOutputParamTabVisible");
			CheckAndUpdateSelectedTab();
		}
	}

	/// <summary>显示参数页签是否可见（原厂 ButtonSelecter_Shell.cs:314-329，默认 true 见 :55）。</summary>
	public bool IsDisplayParamTabVisible
	{
		get => _isDisplayParamTabVisible;
		set
		{
			if (value == _isDisplayParamTabVisible)
			{
				return;
			}
			_isDisplayParamTabVisible = value;
			OnPropertyChanged("IsDisplayParamTabVisible");
			CheckAndUpdateSelectedTab();
		}
	}

	/// <summary>当前选中页签（原厂 ButtonSelecter_Shell.cs:331-345，XAML 绑 TabControl.SelectedIndex）。</summary>
	public int SelectedTabIndex
	{
		get => _selectedTabIndex;
		set
		{
			if (_selectedTabIndex == value)
			{
				return;
			}
			_selectedTabIndex = value;
			OnPropertyChanged("SelectedTabIndex");
		}
	}

	/// <summary>
	/// 按页签名设置页签可见性（原厂 ButtonSelecter_Shell.cs:655-686）。
	/// 未知页签名与空串都按原厂抛同一错误码；由隐藏转可见时顺带选中该页签。
	/// </summary>
	public void SetParamTabVisible(string tabName, bool isVisible)
	{
		if (string.IsNullOrEmpty(tabName))
		{
			throw new SevCoreException(-536870911);
		}
		int tabIndex = GetTabIndex(tabName);
		if (tabIndex == -1)
		{
			throw new SevCoreException(-536870911);
		}
		bool wasVisible = false;
		switch (tabIndex)
		{
			case 0:
				wasVisible = IsInputParamTabVisible;
				IsInputParamTabVisible = isVisible;
				break;
			case 1:
				wasVisible = IsOutputParamTabVisible;
				IsOutputParamTabVisible = isVisible;
				break;
			case 2:
				wasVisible = IsDisplayParamTabVisible;
				IsDisplayParamTabVisible = isVisible;
				break;
		}
		if (!wasVisible && isVisible)
		{
			SelectedTabIndex = tabIndex;
		}
	}

	/// <summary>三个页签的本地化名（原厂 ButtonSelecter_Shell.cs:752-765）。</summary>
	public List<string> GetParamTabNames()
	{
		List<string> list = new List<string>();
		try
		{
			list.Add(AppLocalizationService.GetLang("Tab_Input Params"));
			list.Add(AppLocalizationService.GetLang("Tab_Output Params"));
			list.Add(AppLocalizationService.GetLang("Tab_Display Params"));
		}
		catch (Exception)
		{
			// 原厂同样吞掉异常返回已收集的部分（:755-763）。
		}
		return list;
	}

	/// <summary>页签序号 → 可见性（原厂 ButtonSelecter_Shell.cs:644-653）。</summary>
	private bool IsTabVisible(int index)
	{
		switch (index)
		{
			case 0:
				return IsInputParamTabVisible;
			case 1:
				return IsOutputParamTabVisible;
			case 2:
				return IsDisplayParamTabVisible;
			default:
				return false;
		}
	}

	/// <summary>页签名 → 序号；对不上返回 -1（原厂 ButtonSelecter_Shell.cs:701-726）。</summary>
	private int GetTabIndex(string tabName)
	{
		Dictionary<int, string> names = new Dictionary<int, string>
		{
			{ 0, AppLocalizationService.GetLang("Tab_Input Params") },
			{ 1, AppLocalizationService.GetLang("Tab_Output Params") },
			{ 2, AppLocalizationService.GetLang("Tab_Display Params") }
		};
		foreach (KeyValuePair<int, string> item in names)
		{
			if (item.Value == tabName)
			{
				return item.Key;
			}
		}
		return -1;
	}

	/// <summary>
	/// 选中页签被隐藏时改选下一个可见页签（原厂 ButtonSelecter_Shell.cs:688-699、728-750）。
	/// </summary>
	private void CheckAndUpdateSelectedTab()
	{
		if (SelectedTabIndex == -1 || !IsTabVisible(SelectedTabIndex))
		{
			int num = FindNextVisibleTabIndex(SelectedTabIndex);
			if (num == -1 && AnyTabVisible())
			{
				num = FindNextVisibleTabIndex(-1);
			}
			SelectedTabIndex = num;
		}
	}

	/// <summary>是否存在任一可见页签（原厂 ButtonSelecter_Shell.cs:728-731）。</summary>
	private bool AnyTabVisible()
	{
		return IsInputParamTabVisible || IsOutputParamTabVisible || IsDisplayParamTabVisible;
	}

	/// <summary>从 startIndex 之后环形找下一个可见页签（原厂 ButtonSelecter_Shell.cs:733-750）。</summary>
	private int FindNextVisibleTabIndex(int startIndex)
	{
		for (int i = startIndex + 1; i < 3; i++)
		{
			if (IsTabVisible(i))
			{
				return i;
			}
		}
		for (int j = 0; j < startIndex; j++)
		{
			if (IsTabVisible(j))
			{
				return j;
			}
		}
		return -1;
	}

	public string ShellContentA
	{
		get
		{
			return _shellContent;
		}
		set
		{
			if (_shellContent != value)
			{
				_shellContent = value ?? string.Empty;
				OnPropertyChanged("ShellContentA");
			}
		}
	}

	private string _shellCodeFilePath = string.Empty;

	/// <summary>
	/// 原厂 ButtonSelecter_Shell.ShellCodeFilePathA（反编译 ButtonSelecter_Shell.cs:59-70、108、120）
	/// 是 ShellRun 的 CodeFileName 来源，文件名固定 ShellCodeFile.cs。本侧脚本宿主目录沿用
	/// Frontend.Controls.ShellCodeEditor.GetAssemblies 的 Module(sp)\x64\Logic\ShellModule 口径。
	/// 智能感知基类 CodeTextEditor.ShowCompletion 要求 Document.FileName 以 .cs 结尾才取补全结果。
	/// </summary>
	public string ShellCodeFilePathA
	{
		get
		{
			if (string.IsNullOrEmpty(_shellCodeFilePath))
			{
				_shellCodeFilePath = Path.Combine(CurrentPathHelper.Instance.GetCurrentPath(), "Module(sp)", "x64", "Logic", "ShellModule", "ShellCodeFile.cs");
			}
			return _shellCodeFilePath;
		}
		set
		{
			_shellCodeFilePath = value;
			OnPropertyChanged("ShellCodeFilePathA");
		}
	}

	public string CompileResultA
	{
		get
		{
			return _compileResult;
		}
		set
		{
			if (_compileResult != value)
			{
				_compileResult = value ?? string.Empty;
				OnPropertyChanged("CompileResultA");
				// 面板绑定的是 EngineStateA（编译结果区），两者同源，必须一起通知。
				OnPropertyChanged("EngineStateA");
			}
		}
	}

	/// <summary>
	/// 输入变量行（体系视图）：直接取 <see cref="ShellInVarContainerA"/> 的 ItemsA，
	/// 行由 DynamicIOContainer 从模块 Inputs 构造，增删改均在体系内完成。
	/// </summary>
	public IList<ShellDynamicIO> InputVars => ShellInVarContainerA.ItemsA.OfType<ShellDynamicIO>().ToList();

	/// <summary>输出变量行（体系视图）：取 <see cref="ShellOutVarContainerA"/> 的 ItemsA。</summary>
	public IList<ShellDynamicIO> OutputVars => ShellOutVarContainerA.ItemsA.OfType<ShellDynamicIO>().ToList();

	/// <summary>
	/// 「显示参数」页签的行集合（原厂 GroupDisplayParam.DisplayItemsA，DisplayConfig.xaml:96 绑定）。
	///
	/// 数据源与过滤规则按原厂：取模块 <c>[Display]</c> 参数根 <c>GetDisplayList()</c>，跳过
	/// <c>TypeA == "datarecord"</c>（GroupDisplayParam.cs:61-74）。ShellModuleDisplay.xml 只声明
	/// 一个 datarecord 对象，所以脚本模块该页签固定为空列表，与原厂一致。
	///
	/// 行内改名与「形状属性」按钮已按 DisplayObjectDecorate.cs 迁到 ShellDisplayParamRow；
	/// 按钮窗口经程序集限定名解析（DynamicObjectConfigControl 反向引用 XmlParser，不能静态引用）。
	/// </summary>
	public IList DisplayItemsA
	{
		get
		{
			if (_displayItems == null)
			{
				_displayItems = BuildDisplayItems();
			}
			return _displayItems;
		}
	}

	/// <summary>
	/// 输入变量容器（原厂 ButtonSelecter_Shell.cs:136-155）：直接创建 ShellModuleDynamicIO，
	/// ItemsA 由 DynamicIOContainer 从模块 Inputs 构造，in0 由 IsInitAdd 自然生成。
	/// </summary>
	public ShellModuleDynamicIO ShellInVarContainerA
	{
		get
		{
			if (_shellInVarContainer == null)
			{
				_shellInVarContainer = new ShellModuleDynamicIO
				{
					IsOutput = false,
					DataSource = GetSevModule(),
					ValueTypes = ValueTypes
				};
				_shellInVarContainer.SetParentNode(this);
			}
			return _shellInVarContainer;
		}
		set => _shellInVarContainer = value;
	}

	/// <summary>输出变量容器（原厂 ButtonSelecter_Shell.cs:157-176）。</summary>
	public ShellModuleDynamicIO ShellOutVarContainerA
	{
		get
		{
			if (_shellOutVarContainer == null)
			{
				_shellOutVarContainer = new ShellModuleDynamicIO
				{
					IsOutput = true,
					DataSource = GetSevModule(),
					ValueTypes = ValueTypes
				};
				_shellOutVarContainer.SetParentNode(this);
			}
			return _shellOutVarContainer;
		}
		set => _shellOutVarContainer = value;
	}

	/// <summary>显示参数容器（原厂 ButtonSelecter_Shell.cs:178-191 的 GroupDisplayParam）。</summary>
	public ShellScriptDisplayContainer ShellDisplayContainerA
	{
		get
		{
			if (_shellDisplayContainer == null)
			{
				_shellDisplayContainer = new ShellScriptDisplayContainer();
				_shellDisplayContainer.SetParentNode(this);
			}
			return _shellDisplayContainer;
		}
	}

	/// <summary>
	/// 按模块显示根重建显示项（原厂 <c>GroupDisplayParam.DisplayItemsA</c> 的取数口径：
	/// <c>Owner["[Display]"] as ParamRoot</c> → <c>GetDisplayList()</c> → 排除 <c>datarecord</c>）。
	/// 原厂实现没有 try/catch，这里同样不吞异常：取不到根时返回空列表，取到后出错直接上抛，
	/// 避免把「真实读取失败」伪装成「显示项本来就是空」。
	/// </summary>
	private IList BuildDisplayItems()
	{
		List<ShellDisplayParamRow> rows = new List<ShellDisplayParamRow>();
		SevModule module = GetSevModule();
		if (module == null)
		{
			return rows;
		}
		if (!(SevSolution.Instance[((ISevFullPath)module).FullPath + ".[Display]"] is ParamRoot root))
		{
			return rows;
		}
		IList<object> displayList = root.GetDisplayList();
		if (displayList == null)
		{
			return rows;
		}
		foreach (DynamicObject item in displayList.OfType<DynamicObject>())
		{
			// 原厂 GroupDisplayParam.cs:67-69 显式排除 datarecord（框架运行状态记录）。
			if (item.TypeA == "datarecord")
			{
				continue;
			}
			rows.Add(new ShellDisplayParamRow(item));
		}
		return rows;
	}

	/// <summary>引用程序集清单（原厂 ShellModuleControl.ScriptRefrence / ShellRefrences）。</summary>
	public ObservableCollection<ScriptReferenceRow> RefrenceItems
	{
		get
		{
			if (_refrenceItems == null)
			{
				_refrenceItems = new ObservableCollection<ScriptReferenceRow>();
			}
			return _refrenceItems;
		}
		set
		{
			if (_refrenceItems != value)
			{
				_refrenceItems = value;
				OnPropertyChanged("RefrenceItems");
			}
		}
	}

	/// <summary>
	/// 引用清单的 JSON 字符串视图——照搬原厂 ShellRun.Refrences（String，JSON 序列化的
	/// <c>List&lt;ShellRefrences&gt;</c>，ShellRun.xaml.cs:446/539）与数据层 <see cref="RefrenceItems"/>
	/// 之间的桥接。原厂 DataTemplate 用 <c>Refrences="{Binding ScriptRefrenceA}"</c> 双向绑定。
	/// getter：把当前 RefrenceItems 序列化成 <c>[{"Name":..,"refrencesType":..}]</c>；
	/// setter：把 ShellRun 回写的 JSON 解析回 RefrenceItems 并落库（沿用原厂文本格式参数
	/// <c>ScriptRefrence</c>，经 <see cref="SetParamUnit"/> 的 BuildRefrenceParam 写回，格式不变）。
	/// </summary>
	public string ScriptRefrenceA
	{
		get
		{
			List<object> list = new List<object>(RefrenceItems.Count);
			foreach (ScriptReferenceRow row in RefrenceItems)
			{
				if (string.IsNullOrWhiteSpace(row.NameA))
				{
					continue;
				}
				list.Add(new { Name = row.NameA, refrencesType = row.TypeValue });
			}
			return JsonSerializer.Serialize(list);
		}
		set
		{
			RefrenceItems.Clear();
			if (!string.IsNullOrWhiteSpace(value))
			{
				try
				{
					using JsonDocument doc = JsonDocument.Parse(value);
					foreach (JsonElement element in doc.RootElement.EnumerateArray())
					{
						string name = element.TryGetProperty("Name", out JsonElement nameProp) ? nameProp.GetString() : null;
						if (string.IsNullOrWhiteSpace(name))
						{
							continue;
						}
						int typeValue = element.TryGetProperty("refrencesType", out JsonElement typeProp) ? typeProp.GetInt32() : 0;
						ScriptReferenceRow row = new ScriptReferenceRow();
						row.NameA = name;
						row.TypeIndexA = ScriptReferenceRow.IndexOfValue(typeValue);
						row.RemoveRequested = RemoveRefrence;
						RefrenceItems.Add(row);
					}
				}
				catch (JsonException)
				{
				}
			}
			SetParamUnit();
		}
	}

	/// <summary>
	/// 编译结果文本（原厂 ShellRun.xaml:142 的 CompileResult 文本框）：
	/// 未编译时为空，编译/执行后由模块回写 <c>CompileResult</c> 参数。
	/// </summary>
	public string EngineStateA => CompileResultA ?? string.Empty;

	public ICommand AddInputCommand => _addInputCommand ?? (_addInputCommand = new DelegateCommand(AddInputExecute));

	public ICommand AddOutputCommand => _addOutputCommand ?? (_addOutputCommand = new DelegateCommand(AddOutputExecute));

	/// <summary>新控件行内「上移」入口（原厂容器按选中的 IO 调 AddIO/RemoveIO 重排）。</summary>
	public ICommand MoveUpCommand => _moveUpCommand ?? (_moveUpCommand = new DelegateCommand<object>(item => MoveItem(item, -1)));

	/// <summary>新控件行内「下移」入口。</summary>
	public ICommand MoveDownCommand => _moveDownCommand ?? (_moveDownCommand = new DelegateCommand<object>(item => MoveItem(item, 1)));

	/// <summary>行内上下移：走容器 ChangeItemsAOrder（原厂 Up/Down 按钮直接调容器同名方法）。</summary>
	private void MoveItem(object parameter, int delta)
	{
		ShellDynamicIO item = parameter as ShellDynamicIO;
		if (item == null)
		{
			return;
		}
		ShellModuleDynamicIO container = item.GetParentNode() as ShellModuleDynamicIO
			?? (item.IsInput ? ShellInVarContainerA : ShellOutVarContainerA);
		int index = container.ItemsA.IndexOf(item);
		if (index < 0)
		{
			return;
		}
		container.ChangeItemsAOrder(
			container.IsOutput ? "ItemsAIndexA-Out" : "ItemsAIndexA-In",
			index, delta < 0 ? "Up" : "Down");
	}

	/// <summary>显示项缓存失效（勾选「显示到图像」后刷新显示参数页签）。</summary>
	public void RefreshDisplayItems()
	{
		_displayItems = null;
		OnPropertyChanged("DisplayItemsA");
	}

	/// <summary>底栏「预编译」：原厂 IBottomCommand 的编译入口（ButtonSelecter_Shell.CompileCode）。</summary>
	public ICommand CompileScriptCommand => _compileScriptCommand ?? (_compileScriptCommand = new DelegateCommand(CompileShellCode));

	/// <summary>底栏「执行」：原厂 IBottomCommand 的执行入口（RunCode → ProcessOutput）。</summary>
	public ICommand ExecuteScriptCommand => _executeScriptCommand ?? (_executeScriptCommand = new DelegateCommand(SelfExcuteModule));

	/// <summary>底栏「确认」：原厂 BottomCommand Confirm（OperationParams = SaveShellCode）。</summary>
	public ICommand ConfirmScriptCommand => _confirmScriptCommand ?? (_confirmScriptCommand = new DelegateCommand(SaveShellCode));

	/// <summary>
	/// 工具栏「编辑引用程序集」（原厂 ShellRun.xaml:121 btnEditRefrences）：
	/// 打开模态对话框编辑引用行，确定后整表回写参数（原厂 EditRefrences_OnClick:524-608）。
	/// </summary>
	public ICommand EditRefrencesCommand => _editRefrencesCommand ?? (_editRefrencesCommand = new DelegateCommand(EditRefrences));

	/// <summary>导入脚本文件（原厂 btnInportCode_Click，Shell=*.cs / PyShell=*.py，限 20MB）。</summary>
	public ICommand ImportScriptCommand => _importScriptCommand ?? (_importScriptCommand = new DelegateCommand(ImportScript));

	/// <summary>导出脚本文件（原厂 btnExportCode_Click）。</summary>
	public ICommand ExportScriptCommand => _exportScriptCommand ?? (_exportScriptCommand = new DelegateCommand(ExportScript));

	/// <summary>
	/// 工具栏「导出工程」（原厂 btnExportSoluion / ExportSolution）：
	/// 把当前脚本与变量属性导出成可在 Visual Studio 独立打开、编译的工程。
	/// 只有 C# 脚本控件有这个入口（PyShellRun.xaml:85-90 只有导入/导出）。
	/// </summary>
	public ICommand ExportProjectCommand => _exportProjectCommand ?? (_exportProjectCommand = new DelegateCommand(ExportProject));

	/// <summary>编译结果区右键「清空」（原厂 ClearRichText_OnClick）：只清界面文本，不改脚本。</summary>
	public ICommand ClearCompileResultCommand => _clearCompileResultCommand ?? (_clearCompileResultCommand = new DelegateCommand(ClearCompileResult));

	/// <summary>启用脚本加密（原厂 btnEnablePermissions_Click）。</summary>
	public ICommand EnablePasswordCommand => _enablePasswordCommand ?? (_enablePasswordCommand = new DelegateCommand(EnablePassword));

	/// <summary>解除脚本加密（原厂 btnCancelPermissions_Click）。</summary>
	public ICommand DisablePasswordCommand => _disablePasswordCommand ?? (_disablePasswordCommand = new DelegateCommand(DisablePassword));

	/// <summary>解锁编辑（原厂 btnEditCode_Click）。</summary>
	public ICommand UnlockScriptCommand => _unlockScriptCommand ?? (_unlockScriptCommand = new DelegateCommand(UnlockScript));

	/// <summary>
	/// 脚本正文编辑器 Loaded 灌初值入口。参数 editor 为 DataTemplate 内的编辑器控件
	/// （C# 为 Frontend.Controls.ShellCodeEditor，Python 为 AvalonEdit TextEditor），由 XAML 的
	/// i:EventTrigger + InvokeCommandAction 以 CommandParameter="{Binding ElementName=...}" 传入，
	/// 等价于原厂 OnLoad 的 handler。原厂直接写 ((TextEditor)...).Text = TargetValue；
	/// XmlParser 层未引用 AvalonEdit，沿用现有 TextChanged 反射读 Text 的同一方式写回。
	/// </summary>
	public ICommand InitializeScriptTextCommand => _initializeScriptTextCommand
		?? (_initializeScriptTextCommand = new DelegateCommand<object>(OnInitializeScriptText));

	private void OnInitializeScriptText(object editor)
	{
		if (editor == null)
		{
			return;
		}
		// 原厂 ShellRun.xaml.cs:425-426 OnLoad 同时设置 textEditorControl.FileName 和
		// ((TextEditor)textEditorControl).Document.FileName = CodeFileName（XAML 绑定 ShellCodeFilePathA）。
		// 本侧 DataTemplate 无 code-behind，沿用本命令的反射口径补齐，否则
		// CodeTextEditor.ShowCompletion 因 Document.FileName 为空直接 return，脚本工具没有智能感知。
		string codeFileName = ShellCodeFilePathA;
		PropertyInfo editorFileNameProp = editor.GetType().GetProperty("FileName", BindingFlags.Public | BindingFlags.Instance);
		if (editorFileNameProp != null && editorFileNameProp.CanWrite)
		{
			editorFileNameProp.SetValue(editor, codeFileName);
		}
		PropertyInfo documentProp = editor.GetType().GetProperty("Document", BindingFlags.Public | BindingFlags.Instance);
		object document = documentProp?.GetValue(editor);
		PropertyInfo documentFileNameProp = document?.GetType().GetProperty("FileName", BindingFlags.Public | BindingFlags.Instance);
		if (documentFileNameProp != null && documentFileNameProp.CanWrite)
		{
			documentFileNameProp.SetValue(document, codeFileName);
		}
		PropertyInfo textProp = editor.GetType().GetProperty("Text", BindingFlags.Public | BindingFlags.Instance);
		if (textProp == null || !textProp.CanWrite)
		{
			return;
		}
		// 对齐原厂 OnLoad 的 ((TextEditor)...).Text = TargetValue：同值不重复赋值，避免 TextChanged 回环。
		string text = ShellContentA ?? string.Empty;
		if (string.Equals(textProp.GetValue(editor) as string, text, StringComparison.Ordinal))
		{
			return;
		}
		textProp.SetValue(editor, text);
	}

	/// <summary>
	/// 脚本正文编辑器 TextChanged 回写入口。参数 editor 为 DataTemplate 内的编辑器控件
	/// （C# 为 Frontend.Controls.ShellCodeEditor，Python 为 AvalonEdit TextEditor），由 XAML 的
	/// i:EventTrigger + InvokeCommandAction 以 CommandParameter="{Binding ElementName=...}" 传入，
	/// 等价于原厂 handler 的 sender。原厂 C# 版读 ((TextEditor)(sender as ShellCodeEditor)).Text、
	/// Python 版读 ((TextEditor)sender).Text，两者最终都是 TextEditor.Text。
	/// </summary>
	public ICommand ShellContentTextChangedCommand => _shellContentTextChangedCommand
		?? (_shellContentTextChangedCommand = new DelegateCommand<object>(OnShellContentTextChanged));

	private void OnShellContentTextChanged(object editor)
	{
		if (editor == null)
		{
			return;
		}
		PropertyInfo textProp = editor.GetType().GetProperty("Text", BindingFlags.Public | BindingFlags.Instance);
		string text = textProp?.GetValue(editor) as string;
		if (text == null || string.Equals(ShellContentA, text, StringComparison.Ordinal))
		{
			// 对齐原厂 TargetValueChanged 的 if (editor.Text != text)：同值不回写，避免灌值回环。
			return;
		}
		ShellContentA = text;
	}

	/// <summary>
	/// 编译结果区滚轮入口。原厂 ShellRun.xaml.cs:744-757 的 handler 从 sender 取 ScrollViewer，
	/// 这里由 i:EventTrigger 传入 MouseWheelEventArgs，从 OriginalSource 沿可视树找到同一个 ScrollViewer，
	/// handler 主体按原厂逐字照搬（Delta/2、上下限钳制、ScrollToVerticalOffset、e.Handled）。
	/// </summary>
	public ICommand CompileResultPreviewMouseWheelCommand => _compileResultPreviewMouseWheelCommand
		?? (_compileResultPreviewMouseWheelCommand = new DelegateCommand<object>(OnCompileResultPreviewMouseWheel));

	private static void OnCompileResultPreviewMouseWheel(object parameter)
	{
		if (!(parameter is MouseWheelEventArgs e))
		{
			return;
		}
		ScrollViewer scrollViewer = FindCompileResultScrollViewer(e.OriginalSource as DependencyObject);
		if (scrollViewer == null)
		{
			return;
		}
		// 原厂 ShellRun.xaml.cs:746-756，逐字等价（scrollViewer 即原厂 handler 的 sender）。
		double num = Math.Abs(e.Delta / 2);
		double num2 = 0.0;
		num2 = ((e.Delta <= 0) ? Math.Min(scrollViewer.ScrollableHeight, scrollViewer.VerticalOffset + num) : Math.Max(0.0, scrollViewer.VerticalOffset - num));
		if (num2 != scrollViewer.VerticalOffset)
		{
			scrollViewer.ScrollToVerticalOffset(num2);
			e.Handled = true;
		}
	}

	/// <summary>从事件源向上找承载编译结果的 ScrollViewer（等价原厂 handler 的 sender）。</summary>
	private static ScrollViewer FindCompileResultScrollViewer(DependencyObject source)
	{
		while (source != null)
		{
			if (source is ScrollViewer scrollViewer)
			{
				return scrollViewer;
			}
			source = VisualTreeHelper.GetParent(source);
		}
		return null;
	}

	/// <summary>是否启用脚本加密（原厂 IsPasswordEnabled）。</summary>
	public bool IsPasswordEnabledA
	{
		get => _isPasswordEnabled;
		set
		{
			if (_isPasswordEnabled == value)
			{
				return;
			}
			_isPasswordEnabled = value;
			OnPropertyChanged("IsPasswordEnabledA");
			OnPropertyChanged("IsPasswordUnEnabled");
			OnPropertyChanged("PasswordStateA");
			OnPropertyChanged("IsScriptReadOnly");
			OnPropertyChanged("IsEditCode");
		}
	}

	/// <summary>未加密（顶栏「加密」按钮可见性，对应原厂 IsPasswordUnEnabled）。</summary>
	public bool IsPasswordUnEnabled => !IsPasswordEnabledA;

	/// <summary>密码框是否明文显示（原厂 IsShowPassword，仅界面开关，不落库）。</summary>
	public bool IsShowPasswordA
	{
		get => _isShowPassword;
		set
		{
			if (_isShowPassword == value)
			{
				return;
			}
			_isShowPassword = value;
			OnPropertyChanged("IsShowPasswordA");
		}
	}

	/// <summary>脚本密码（原厂 Password，只在加密启用期间有效）。</summary>
	public string PasswordA
	{
		get => _password;
		set
		{
			if (_password == value)
			{
				return;
			}
			_password = value ?? string.Empty;
			OnPropertyChanged("PasswordA");
			OnPropertyChanged("PasswordStateA");
			OnPropertyChanged("IsScriptReadOnly");
			OnPropertyChanged("IsEditCode");
		}
	}

	/// <summary>加密状态文案（界面底部提示）。</summary>
	public string PasswordStateA
	{
		get
		{
			if (!IsPasswordEnabledA)
			{
				return "脚本未加密";
			}
			return _isScriptUnlocked ? "脚本已加密（本次已解锁）" : "脚本已加密（只读）";
		}
	}

	/// <summary>正文是否只读：加密且本次会话未解锁时锁定（原厂 IsEditCode 切换 edit/display 容器）。</summary>
	public bool IsScriptReadOnly => IsPasswordEnabledA && !_isScriptUnlocked;

	/// <summary>密码校验（原厂 CheckPasswordEnable）：启用加密但密码为空视为未通过。</summary>
	public bool CheckPasswordEnable()
	{
		return !IsPasswordEnabledA || !string.IsNullOrWhiteSpace(PasswordA);
	}

	public override void InniterBusiness()
	{
		base.InniterBusiness();
		GetParam();
	}

	/// <summary>
	/// 整表回写变量参数（原厂 SetIOParams）：行/端口的增删改由容器体系触发行 SetParamUnit →
	/// <see cref="WriteIoParams(ShellModuleDynamicIO)"/>；这里负责兜底回写与脚本正文/引用参数。
	/// </summary>
	public override int SetParamUnit()
	{
		SevModule module = GetSevModule();
		if (module == null)
		{
			return 0;
		}
		WriteIoParams(ShellInVarContainerA);
		WriteIoParams(ShellOutVarContainerA);
		// 原厂 C# 控件写 SetShellContent（模块据此落 ShellContent 并编译，ButtonSelecter_Shell.cs:429）；
		// Python 控件写 ShellContent（正文参数自身触发编译，ButtonSelecter_PyShell.cs:261）。
		string contentKey = CompileTriggerKey ?? ScriptContentKey;
		((IUserBytesData)module.Params)[contentKey] = Encoding.UTF8.GetBytes(ShellContentA ?? string.Empty);
		module.Params[ScriptRefrenceKey] = BuildRefrenceParam();
		ShellInVarContainerA.SaveDisplayValueType("InputValueTypes");
		ShellOutVarContainerA.SaveDisplayValueType("OutputValueTypes");
		return 0;
	}

	/// <summary>
	/// 把一个体系容器的 ItemsA 序列化到模块参数（原厂 ButtonSelecter_Shell.SetIOParams:439-524）：
	/// 每行 <c>名称:显示类型:叶子1\r叶子2\n</c>。端口由体系行 IoDataSource 提供；显示类型含 [] 后缀。
	/// </summary>
	internal void WriteIoParams(ShellModuleDynamicIO container)
	{
		SevModule module = GetSevModule();
		if (module == null || container == null)
		{
			return;
		}
		SevIOCollection ports = container.IsOutput ? module.Outputs : module.Inputs;
		StringBuilder builder = new StringBuilder();
		foreach (ShellDynamicIO row in container.ItemsA.OfType<ShellDynamicIO>())
		{
			if (!row.CustomVisibleA || string.IsNullOrWhiteSpace(row.NameA))
			{
				continue;
			}
			builder.Append(row.NameA);
			builder.Append(':');
			builder.Append(row.DisplayValueTypeA);
			builder.Append(':');
			SevIO port = ports[row.NameA];
			if (port != null)
			{
				builder.Append(string.Join("\r", port.GetAllLeafIO().Select(leaf => leaf.Name)));
			}
			builder.Append('\n');
		}
		WriteBinaryParam(module, container.IsOutput ? OutputParamKey : InputParamKey, builder.ToString());
	}

	/// <summary>
	/// 引用清单为空时对话框补的默认项（名称 + 原厂 RefrencesType 值）。
	/// 原厂 C# 脚本控件补 mscorlib/System/System.Core/System.Windows.Forms + Script.Methods.dll
	/// （ShellRun.xaml.cs:548-577）；Python 脚本控件没有引用对话框，故基类默认空。
	/// </summary>
	protected virtual IReadOnlyList<(string Name, int TypeValue)> DefaultReferences =>
		Array.Empty<(string, int)>();

	/// <summary>
	/// 打开引用程序集对话框（原厂 btnEditRefrences + RefrenceEditUI）：确定后整表替换并回写参数，
	/// 取消时保持原表不变，不改动参数。
	/// </summary>
	public void EditRefrences()
	{
		Window owner = Application.Current == null
			? null
			: Application.Current.Windows.Cast<Window>().FirstOrDefault(w => w.IsActive);
		IReadOnlyList<ScriptReferenceRow> result = SevScriptReferenceWindow.Edit(owner, RefrenceItems, DefaultReferences);
		if (result == null)
		{
			return;
		}
		RefrenceItems.Clear();
		foreach (ScriptReferenceRow row in result)
		{
			row.RemoveRequested = RemoveRefrence;
			RefrenceItems.Add(row);
		}
		SetParamUnit();
	}

	public void RemoveRefrence(ScriptReferenceRow row)
	{
		if (row == null || !RefrenceItems.Remove(row))
		{
			return;
		}
		SetParamUnit();
	}

	/// <summary>按原厂格式拼接：每行 <c>名称\n类型</c>，行间以 \r 分隔。</summary>
	private string BuildRefrenceParam()
	{
		List<string> lines = new List<string>(RefrenceItems.Count);
		foreach (ScriptReferenceRow row in RefrenceItems)
		{
			if (string.IsNullOrWhiteSpace(row.NameA))
			{
				continue;
			}
			lines.Add(row.ToParamLine());
		}
		return string.Join("\r", lines);
	}

	/// <summary>解析原厂参数文本为引用行；格式不符直接报错（不猜类型）。</summary>
	private void LoadRefrenceParam(SevModule module)
	{
		RefrenceItems.Clear();
		string text = module.Params[ScriptRefrenceKey];
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		foreach (string rawLine in text.Split('\r'))
		{
			if (rawLine.Length == 0)
			{
				continue;
			}
			ScriptReferenceRow row = ScriptReferenceRow.FromParamLine(rawLine);
			if (row == null)
			{
				continue;
			}
			row.RemoveRequested = RemoveRefrence;
			RefrenceItems.Add(row);
		}
	}

	/// <summary>删除一行：转交体系的 DynamicIOContainer.RemoveIO（行的 DeleteCommand 已走该路径）。</summary>
	public void RemoveItem(ShellDynamicIO item)
	{
		if (item == null)
		{
			return;
		}
		ShellModuleDynamicIO container = item.GetParentNode() as ShellModuleDynamicIO
			?? (item.IsInput ? ShellInVarContainerA : ShellOutVarContainerA);
		container.RemoveIO(item);
	}

	/// <summary>脚本文件扩展名：Shell 为 .cs，PyShell 为 .py（原厂两侧对话框过滤器）。</summary>
	private string ScriptFileExtension => ScriptEditorLanguage == "C#" ? ".cs" : ".py";

	/// <summary>脚本文件对话框显示名。</summary>
	private string ScriptFileFilter => ScriptEditorLanguage == "C#"
		? "Visual C# source files(*.cs)|*.cs"
		: "python source files(*.py)|*.py";

	/// <summary>导入脚本（原厂 btnInportCode_Click）：UTF8 读取、限 20MB、C# 侧补 public partial。</summary>
	private void ImportScript()
	{
		Microsoft.Win32.OpenFileDialog dialog = new Microsoft.Win32.OpenFileDialog { Filter = ScriptFileFilter, RestoreDirectory = true };
		if (dialog.ShowDialog() != true)
		{
			return;
		}
		if (!string.Equals(Path.GetExtension(dialog.FileName), ScriptFileExtension, StringComparison.OrdinalIgnoreCase))
		{
			SevMessageBox.Show("脚本文件格式错误！", MessageIcons.Error);
			return;
		}
		FileInfo info = new FileInfo(dialog.FileName);
		if (info.Length > 20971520L)
		{
			SevMessageBox.Show("脚本文件过大！", MessageIcons.Error);
			return;
		}

		string script = File.ReadAllText(dialog.FileName, Encoding.UTF8);
		if (ScriptEditorLanguage == "C#")
		{
			// 原厂 CheckShell：外部文件缺 public partial 时补在 class UserScript 之前。
			if (!string.IsNullOrEmpty(script) && !script.Contains("public partial "))
			{
				int index = script.IndexOf("class UserScript", StringComparison.Ordinal);
				if (index > 0)
				{
					script = script.Insert(index, "public partial ");
				}
			}
		}

		ShellContentA = script;
		SetParamUnit();
		CompileResultA = "脚本代码导入成功。";
	}

	/// <summary>导出脚本（原厂 btnExportCode_Click）。</summary>
	private void ExportScript()
	{
		if (string.IsNullOrWhiteSpace(ShellContentA))
		{
			SevMessageBox.Show("脚本正文为空，无法导出！", MessageIcons.Error);
			return;
		}
		Microsoft.Win32.SaveFileDialog dialog = new Microsoft.Win32.SaveFileDialog { Filter = ScriptFileFilter, RestoreDirectory = true };
		if (dialog.ShowDialog() != true)
		{
			return;
		}
		File.WriteAllText(dialog.FileName, ShellContentA, new UTF8Encoding(false));
		CompileResultA = "脚本代码导出成功。";
	}

	/// <summary>
	/// 导出工程（原厂 ExportSolution，ShellRun.xaml.cs:641-706）：
	/// 生成 <c>UserScript_&lt;模块ID&gt;</c> 目录，内含可独立编辑、编译的 csproj / sln /
	/// UserScript.cs（编辑器正文）/ UserProperty.cs（变量属性），完成后打开资源管理器。
	///
	/// 与原件差异（已登记）：
	/// ① 目录为 <c>&lt;程序目录&gt;\data\UserScript\UserScript_&lt;ID&gt;</c>——原厂放在模块目录的
	///    <c>UserScript\</c> 下，本产品安装目录写权限口径未定，沿用引用库 <c>data\ScriptRefs</c> 的同口径；
	/// ② 工程是 SDK 风格 <c>net10.0-windows</c>（原厂模板为 net461 + CodeDom 时代格式）；
	/// ③ 外部编辑回同步：原厂由服务端脚本宿主 ShellModuleManager.exe 收 <c>Params["Exportsln"]</c>
	///    后监视 UserScript.cs（2s 定时器、改动间隔 &gt;2s 才读回，ShellModuleManager.decompiled.cs:521-537、
	///    688-706）。本侧没有该宿主进程，改为在本参数项内用同口径定时器监视导出的 UserScript.cs，
	///    读回后写正文并按参数页预编译链路重编译（<see cref="BeginExportWatch"/>）；
	///    因此<strong>不写</strong> Exportsln 参数——本侧没有消费者，写了就是死协议。
	/// </summary>
	private void ExportProject()
	{
		SevModule module = GetSevModule();
		if (module == null)
		{
			SevMessageBox.Show("当前参数页没有关联模块，无法导出工程！", MessageIcons.Error);
			return;
		}
		string projectName = "UserScript_" + module.ID.ToString(CultureInfo.InvariantCulture);
		string directory = Path.Combine(AppContext.BaseDirectory, "data", "UserScript", projectName);
		try
		{
			if (Directory.Exists(directory))
			{
				Directory.Delete(directory, recursive: true);
			}
			Directory.CreateDirectory(directory);
			string scriptPath = Path.Combine(directory, "UserScript.cs");
			File.WriteAllText(scriptPath, ShellContentA ?? string.Empty, new UTF8Encoding(false));
			File.WriteAllText(Path.Combine(directory, "UserProperty.cs"), BuildPropertyFile(), new UTF8Encoding(false));
			File.WriteAllText(Path.Combine(directory, projectName + ".csproj"), BuildProjectFile(projectName), new UTF8Encoding(false));
			File.WriteAllText(Path.Combine(directory, projectName + ".sln"), BuildSolutionFile(projectName), new UTF8Encoding(false));
			// 原厂导出后直接打开工程目录（ShellRun.xaml.cs:697 Process.Start("explorer.exe", ...)）。
			System.Diagnostics.Process.Start("explorer.exe", directory);
			BeginExportWatch(scriptPath);
			CompileResultA = "工程已导出：" + directory;
		}
		catch (Exception ex)
		{
			SevMessageBox.Show("导出工程失败：" + ex.Message, MessageIcons.Error);
			SunEyeVision.Log.LogHelper.Error("导出工程失败:" + ex);
		}
	}

	/// <summary>停止导出工程的监视入口（参数页 Unloaded 调用，原厂卸载时同样解除订阅，ShellRun.xaml:2、:759-778）。</summary>
	public ICommand StopExportWatchCommand => _stopExportWatchCommand
		?? (_stopExportWatchCommand = new DelegateCommand(StopExportWatch));

	/// <summary>
	/// 导出工程里 UserScript.cs 的路径。目录口径见 <see cref="ExportProject"/>（本侧沿用
	/// data\ScriptRefs 的写入目录，原厂为脚本宿主目录下 UserScript\UserScript_&lt;模块ID&gt;）。
	/// </summary>
	private string BuildExportScriptPath(SevModule module)
	{
		string projectName = "UserScript_" + module.ID.ToString(CultureInfo.InvariantCulture);
		return Path.Combine(AppContext.BaseDirectory, "data", "UserScript", projectName, "UserScript.cs");
	}

	/// <summary>
	/// 编译时若导出工程文件已存在而监视未开，则重新启用监视（原厂 WriteCodeToSln 在文件存在时
	/// 设置 bStartCheck=true 并开启定时器，ShellModuleManager.decompiled.cs:669-686）。
	/// 只有带「导出工程」入口的脚本才有该路径（C# 脚本，SupportsProjectExport）。
	/// </summary>
	private void EnsureExportWatch(SevModule module)
	{
		if (!SupportsProjectExport || !string.IsNullOrEmpty(_exportWatchPath) || module == null)
		{
			return;
		}
		string path = BuildExportScriptPath(module);
		if (File.Exists(path))
		{
			BeginExportWatch(path);
		}
	}

	/// <summary>
	/// 监视导出工程里的 UserScript.cs（原厂 ShellModuleManager.decompiled.cs:521-537 收到 Exportsln 后
	/// 记录文件时间并启用定时器；:177-180 定时器 2000ms；:688-706 只有距上次记录超过 2s 才读回并
	/// UpdateScriptCode 重编译）。
	/// </summary>
	private void BeginExportWatch(string scriptPath)
	{
		StopExportWatch();
		if (string.IsNullOrEmpty(scriptPath) || !File.Exists(scriptPath))
		{
			return;
		}
		_exportWatchPath = scriptPath;
		_exportLastWriteTime = File.GetLastWriteTime(scriptPath);
		_exportWatchTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(ExportWatchIntervalMilliseconds)
		};
		_exportWatchTimer.Tick += ExportWatchTick;
		_exportWatchTimer.Start();
	}

	/// <summary>停止监视并释放定时器（页面卸载/重新导出时调用，避免参数项被定时器长期持有）。</summary>
	public void StopExportWatch()
	{
		if (_exportWatchTimer != null)
		{
			_exportWatchTimer.Stop();
			_exportWatchTimer.Tick -= ExportWatchTick;
			_exportWatchTimer = null;
		}
		_exportWatchPath = null;
	}

	private void ExportWatchTick(object sender, EventArgs e)
	{
		string path = _exportWatchPath;
		if (string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			return;
		}
		DateTime stamp = File.GetLastWriteTime(path);
		// 原厂：距上次记录的写入时间超过 2 秒才认定为外部编辑（ShellModuleManager.decompiled.cs:699）。
		if (stamp.Subtract(_exportLastWriteTime).TotalSeconds <= ExportWatchQuietSeconds)
		{
			return;
		}
		_exportLastWriteTime = stamp;
		// 加密未解锁时不回读：解锁态才允许改脚本（参数页 IsScriptReadOnly 语义）。
		if (IsScriptReadOnly)
		{
			return;
		}
		if (_exportSyncBusy)
		{
			return;
		}
		string text;
		try
		{
			text = File.ReadAllText(path, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			SunEyeVision.Log.LogHelper.Error("读取导出工程脚本失败:" + ex);
			return;
		}
		if (string.Equals(text, ShellContentA, StringComparison.Ordinal))
		{
			return;
		}
		SyncFromExportedFile(text);
	}

	/// <summary>把外部编辑的正文回写到正文并重编译（原厂 :702-703 UpdateScriptCode + 读回 strShellContent）。</summary>
	private void SyncFromExportedFile(string text)
	{
		_exportSyncBusy = true;
		try
		{
			ShellContentA = text;
			// 原厂 UpdateScriptCode 让模块重编译并把 CompileResult 回给参数页（:702、:313-339）。
			CompileShellCode();
		}
		finally
		{
			_exportSyncBusy = false;
		}
	}

	/// <summary>
	/// 编译后把当前正文与变量属性刷新到已导出的工程（原厂 ShellModuleManager.decompiled.cs:659-660
	/// 的 WriteCodeToSln + SetPropertyToScriptSol；:669-686 写完同时更新记录时间，避免定时器重复触发）。
	/// </summary>
	private void RefreshExportArtifacts()
	{
		if (string.IsNullOrEmpty(_exportWatchPath))
		{
			return;
		}
		try
		{
			if (File.Exists(_exportWatchPath))
			{
				File.WriteAllText(_exportWatchPath, ShellContentA ?? string.Empty, new UTF8Encoding(false));
				_exportLastWriteTime = File.GetLastWriteTime(_exportWatchPath);
			}
			string directory = Path.GetDirectoryName(_exportWatchPath);
			string propertyPath = string.IsNullOrEmpty(directory) ? null : Path.Combine(directory, "UserProperty.cs");
			// 原厂同样只在文件已存在时刷新（SetPropertyToScriptSol，:752-764）。
			if (!string.IsNullOrEmpty(propertyPath) && File.Exists(propertyPath))
			{
				File.WriteAllText(propertyPath, BuildPropertyFile(), new UTF8Encoding(false));
			}
		}
		catch (Exception ex)
		{
			SunEyeVision.Log.LogHelper.Error("刷新导出工程文件失败:" + ex);
		}
	}

	/// <summary>UserProperty.cs：变量属性（与执行期编译共用 Core 的生成器）。</summary>
	private string BuildPropertyFile()
	{
		List<(string Name, string ValueType)> inputs = new List<(string, string)>();
		foreach (ShellDynamicIO row in InputVars)
		{
			if (!string.IsNullOrWhiteSpace(row?.NameA))
			{
				inputs.Add((row.NameA, row.DisplayValueTypeA));
			}
		}
		List<(string Name, string ValueType)> outputs = new List<(string, string)>();
		foreach (ShellDynamicIO row in OutputVars)
		{
			if (!string.IsNullOrWhiteSpace(row?.NameA))
			{
				outputs.Add((row.NameA, row.DisplayValueTypeA));
			}
		}
		return SevScriptPropertyCode.FullFile(inputs, outputs);
	}

	/// <summary>
	/// 工程文件：SDK 风格、net10.0-windows（脚本默认正文含 System.Windows.Forms）。
	/// 引用脚本 API 程序集（原厂模板的 Script.Methods.dll 对应物）+ 参数里可解析的外部引用；
	/// 系统程序集（类型 0）不写进工程——SDK 工程由框架提供，写了会与隐式引用冲突。
	/// </summary>
	private string BuildProjectFile(string projectName)
	{
		StringBuilder builder = new StringBuilder();
		builder.AppendLine("<Project Sdk=\"Microsoft.NET.Sdk\">");
		builder.AppendLine("  <PropertyGroup>");
		builder.AppendLine("    <TargetFramework>net10.0-windows</TargetFramework>");
		builder.AppendLine("    <OutputType>Library</OutputType>");
		builder.AppendLine("    <AssemblyName>" + projectName + "</AssemblyName>");
		builder.AppendLine("    <RootNamespace>UserScript</RootNamespace>");
		builder.AppendLine("    <UseWindowsForms>true</UseWindowsForms>");
		builder.AppendLine("    <Nullable>disable</Nullable>");
		builder.AppendLine("    <ImplicitUsings>disable</ImplicitUsings>");
		builder.AppendLine("    <!-- 与原厂 DefaultSln 一致：编译产物落在上一级目录（SDK 工程默认追加目标框架子目录，这里关掉）。 -->");
		builder.AppendLine("    <OutputPath>..\\..\\</OutputPath>");
		builder.AppendLine("    <AppendTargetFrameworkToOutputPath>false</AppendTargetFrameworkToOutputPath>");
		builder.AppendLine("  </PropertyGroup>");
		builder.AppendLine("  <ItemGroup>");
		string apiPath = SevScriptReferencePaths.FindScriptModuleAssemblyPath();
		if (!string.IsNullOrEmpty(apiPath))
		{
			builder.AppendLine("    <Reference Include=\"ShellModuleCs\">");
			builder.AppendLine("      <HintPath>" + System.Security.SecurityElement.Escape(apiPath) + "</HintPath>");
			builder.AppendLine("      <Private>false</Private>");
			builder.AppendLine("    </Reference>");
		}
		HashSet<string> written = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			SevScriptReferencePaths.ScriptModuleAssemblyFileName
		};
		foreach (ScriptReferenceRow reference in RefrenceItems)
		{
			if (reference == null || string.IsNullOrWhiteSpace(reference.NameA) || reference.TypeIndexA == 0)
			{
				continue;
			}
			string fileName = Path.GetFileName(reference.NameA.Trim());
			if (fileName.Length == 0 || !written.Add(fileName))
			{
				continue;
			}
			string resolved = ResolveReferencePath(fileName);
			if (!string.IsNullOrEmpty(resolved))
			{
				builder.AppendLine("    <Reference Include=\"" + Path.GetFileNameWithoutExtension(fileName) + "\">");
				builder.AppendLine("      <HintPath>" + System.Security.SecurityElement.Escape(resolved) + "</HintPath>");
				builder.AppendLine("    </Reference>");
			}
		}
		builder.AppendLine("  </ItemGroup>");
		builder.AppendLine("</Project>");
		return builder.ToString();
	}

	/// <summary>sln：与原厂一样可被 Visual Studio 直接打开（单工程、Debug/Release）。</summary>
	private static string BuildSolutionFile(string projectName)
	{
		string guid = Guid.NewGuid().ToString("B").ToUpperInvariant();
		StringBuilder builder = new StringBuilder();
		builder.AppendLine("Microsoft Visual Studio Solution File, Format Version 12.00");
		builder.AppendLine("# Visual Studio Version 17");
		builder.AppendLine("VisualStudioVersion = 17.0.31903.59");
		builder.AppendLine("MinimumVisualStudioVersion = 10.0.40219.1");
		builder.AppendLine("Project(\"{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}\") = \"" + projectName + "\", \"" + projectName + ".csproj\", \"" + guid + "\"");
		builder.AppendLine("EndProject");
		builder.AppendLine("Global");
		builder.AppendLine("\tGlobalSection(SolutionConfigurationPlatforms) = preSolution");
		builder.AppendLine("\t\tDebug|Any CPU = Debug|Any CPU");
		builder.AppendLine("\t\tRelease|Any CPU = Release|Any CPU");
		builder.AppendLine("\tEndGlobalSection");
		builder.AppendLine("\tGlobalSection(ProjectConfigurationPlatforms) = postSolution");
		builder.AppendLine("\t\t" + guid + ".Debug|Any CPU.ActiveCfg = Debug|Any CPU");
		builder.AppendLine("\t\t" + guid + ".Debug|Any CPU.Build.0 = Debug|Any CPU");
		builder.AppendLine("\t\t" + guid + ".Release|Any CPU.ActiveCfg = Release|Any CPU");
		builder.AppendLine("\t\t" + guid + ".Release|Any CPU.Build.0 = Release|Any CPU");
		builder.AppendLine("\tEndGlobalSection");
		builder.AppendLine("EndGlobal");
		return builder.ToString();
	}

	/// <summary>引用名 → 引用库目录/程序目录里的文件；找不到返回 null（不写无效 HintPath）。</summary>
	private static string ResolveReferencePath(string fileName)
	{
		if (Path.IsPathRooted(fileName) && File.Exists(fileName))
		{
			return fileName;
		}
		string[] directories = new string[]
		{
			SevScriptReferencePaths.Directory,
			AppContext.BaseDirectory
		};
		foreach (string directory in directories)
		{
			if (string.IsNullOrEmpty(directory))
			{
				continue;
			}
			string candidate = Path.Combine(directory, fileName);
			if (File.Exists(candidate))
			{
				return candidate;
			}
		}
		return null;
	}


	/// <summary>启用加密（原厂 btnEnablePermissions_Click）：设置密码 → 锁定正文 → 写 UserData。</summary>
	private void EnablePassword()
	{
		string password;
		if (!SevScriptPasswordWindow.TrySetPassword(GetOwnerWindow(), out password))
		{
			return;
		}
		PasswordA = password;
		IsPasswordEnabledA = true;
		_isScriptUnlocked = false;
		OnPropertyChanged("IsScriptReadOnly");
		OnPropertyChanged("IsEditCode");
		SevModule module = GetSevModule();
		if (module != null)
		{
			SavePassword(module);
		}
	}

	/// <summary>解除加密（原厂 btnCancelPermissions_Click）：校验原密码后清空并写 UserData。</summary>
	private void DisablePassword()
	{
		if (!IsPasswordEnabledA)
		{
			return;
		}
		if (!SevScriptPasswordWindow.Check(GetOwnerWindow(), PasswordA))
		{
			return;
		}
		IsPasswordEnabledA = false;
		PasswordA = string.Empty;
		_isScriptUnlocked = false;
		OnPropertyChanged("IsScriptReadOnly");
		OnPropertyChanged("IsEditCode");
		SevModule module = GetSevModule();
		if (module != null)
		{
			SavePassword(module);
		}
	}

	/// <summary>本次会话解锁编辑（原厂 btnEditCode_Click → IsEditCode=true）。</summary>
	private void UnlockScript()
	{
		if (!IsScriptReadOnly)
		{
			return;
		}
		if (!SevScriptPasswordWindow.Check(GetOwnerWindow(), PasswordA))
		{
			return;
		}
		_isScriptUnlocked = true;
		OnPropertyChanged("IsScriptReadOnly");
		OnPropertyChanged("IsEditCode");
		OnPropertyChanged("PasswordStateA");
	}

	private Window GetOwnerWindow()
	{
		return Application.Current?.MainWindow;
	}

	/// <summary>写加密数据（原厂 UserData["passward"]，UTF8 补零，true:密码 / false:）。</summary>
	private void SavePassword(SevModule module)
	{
		string text = IsPasswordEnabledA ? "true:" + PasswordA : "false:";
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		byte[] buffer = new byte[bytes.Length + 1];
		Buffer.BlockCopy(bytes, 0, buffer, 0, bytes.Length);
		module.UserData[PasswordKey] = buffer;
	}

	/// <summary>读加密数据（原厂 InitPassward）：格式非法直接报错，不静默降级。</summary>
	private void LoadPassword(SevModule module)
	{
		byte[] raw = module.UserData[PasswordKey];
		if (raw == null || raw.Length == 0)
		{
			IsPasswordEnabledA = false;
			PasswordA = string.Empty;
			return;
		}
		string[] parts = DecodeText(raw).Split(':');
		if (parts.Length < 2 || !bool.TryParse(parts[0], out bool enabled))
		{
			throw new InvalidOperationException($"脚本加密数据格式非法：{PasswordKey}");
		}
		IsPasswordEnabledA = enabled;
		PasswordA = parts[1];
	}

	/// <summary>清空编译结果文本（原厂编译结果区右键菜单「清空」，ShellRun.xaml:146）。</summary>
	private void ClearCompileResult()
	{
		CompileResultA = string.Empty;
	}

	/// <summary>预编译入口（原厂 CompileShellCode）：启用加密但密码为空时拒绝（原厂 CheckPasswordEnable）。</summary>
	public void CompileShellCode()
	{
		if (!CheckPasswordEnable())
		{
			SevMessageBox.Show("请输入密码！", MessageIcons.Error);
			return;
		}
		SetParamUnit();
		SevModule module = GetSevModule();
		if (module == null)
		{
			CompileResultA = ScriptLanguageName + "脚本保存失败：当前节点没有对应模块。";
			return;
		}
		// 原厂 C# 控件只写二进制参数 SetShellContent（ButtonSelecter_Shell.cs:429），由模块编译；
		// Python 控件写 ShellContent（ButtonSelecter_PyShell.cs:261），模块在该参数变更时编译。
		if (CompileTriggerKey != null)
		{
			WriteBinaryParam(module, CompileTriggerKey, ShellContentA ?? string.Empty);
		}
		// 原厂 CompileCode 末尾 WriteCodeToSln：导出工程文件存在就写回正文并重新启用监视
		// （ShellModuleManager.decompiled.cs:669-686），因此重开程序后不必再点一次「导出工程」。
		EnsureExportWatch(module);
		RefreshExportArtifacts();
		string result = WaitCompileResult(module);
		CompileResultA = result ?? (ScriptLanguageName + "脚本预编译超时：模块未在等待时间内回写 CompileResult。");
	}

	/// <summary>预编译结果首行判定（原厂 <c>ButtonSelecter_Shell.IsCompileResultOK</c> /
	/// <c>ButtonSelecter_PyShell.IsCompileResultOK</c>）：取首行，Errors 前的数字为 0 视为成功。</summary>
	protected bool IsCompileResultOK(string ret)
	{
		if (string.IsNullOrWhiteSpace(ret))
		{
			return false;
		}
		try
		{
			string firstLine = ret.Split('\r')[0].TrimEnd();
			if (!firstLine.Contains("Compile complete --") || !firstLine.Contains("Errors"))
			{
				return false;
			}
			if (CompileRequiresWarningsSuffix && !firstLine.EndsWith("Warnings"))
			{
				return false;
			}
			int dash = firstLine.LastIndexOf("-", StringComparison.Ordinal);
			int errorsIndex = firstLine.IndexOf("Errors", StringComparison.Ordinal);
			if (dash < 0 || errorsIndex <= dash)
			{
				return false;
			}
			string value = firstLine.Substring(dash + 1, errorsIndex - dash - 1);
			return Convert.ToInt32(value.Trim(), CultureInfo.InvariantCulture) == 0;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>轮询模块回写的 CompileResult（原厂 C# 12×500ms、Python 3×100ms）。</summary>
	private string WaitCompileResult(SevModule module)
	{
		for (int i = 0; i < CompilePollCount; i++)
		{
			System.Threading.Thread.Sleep(CompilePollIntervalMilliseconds);
			byte[] data = ReadBinaryParam(module, CompileResultKey);
			if (data == null || data.Length == 0)
			{
				continue;
			}
			string text = Encoding.UTF8.GetString(data);
			if (text.Length > 3)
			{
				return text;
			}
		}
		return null;
	}

	/// <summary>预编译触发参数键：C# 为 <c>SetShellContent</c>（模块编译并落 ShellContent）；Python 为空（正文参数自身触发）。</summary>
	protected virtual string CompileTriggerKey => "SetShellContent";

	/// <summary>预编译轮询次数（原厂 C# 12、Python 3）。</summary>
	protected virtual int CompilePollCount => 12;

	/// <summary>预编译轮询间隔毫秒（原厂 C# 500、Python 100）。</summary>
	protected virtual int CompilePollIntervalMilliseconds => 500;

	/// <summary>首行是否必须以 <c>Warnings</c> 结尾（C# 版要求，Python 版不要求）。</summary>
	protected virtual bool CompileRequiresWarningsSuffix => true;

	/// <summary>执行一次入口（原厂 SelfExcuteModule）：参数页不单独执行，交由流程执行链。</summary>
	public void SelfExcuteModule()
	{
		if (!CheckPasswordEnable())
		{
			SevMessageBox.Show("请输入密码！", MessageIcons.Error);
			return;
		}
		SetParamUnit();
		CompileResultA = ScriptLanguageName + "脚本已保存。请在流程中执行本模块以运行脚本"
			+ "（参数页没有端口数据，不单独执行）。";
	}

	/// <summary>确定入口（原厂 SaveShellCode）：保存脚本与变量表。</summary>
	public void SaveShellCode()
	{
		SetParamUnit();
	}

	/// <summary>
	/// 读取参数 → 变量行 + 脚本正文（原厂 ButtonSelecter_Shell.GetParamUnit:365-414）。
	/// 变量行由体系容器 ItemsA 提供：先按落库文本把行/端口补进容器（AddIO），之后
	/// in0/out0 自动生成、增删改、类型选择、上下移全部走 DynamicIOContainer。
	/// </summary>
	public void GetParam()
	{
		SevModule module = GetSevModule();
		if (module == null)
		{
			return;
		}
		ShellModuleDynamicIO inContainer = ShellInVarContainerA;
		ShellModuleDynamicIO outContainer = ShellOutVarContainerA;
		// 首次访问 ItemsA：无可见 IO 时基类 IsInitAdd 自然生成 in0/out0。
		_ = inContainer.ItemsA;
		_ = outContainer.ItemsA;
		ReconcileContainer(inContainer, ReadBinaryParam(module, InputParamKey));
		ReconcileContainer(outContainer, ReadBinaryParam(module, OutputParamKey));
		inContainer.LoadChangedItemsOrder("ItemsAIndexA-In");
		outContainer.LoadChangedItemsOrder("ItemsAIndexA-Out");
		inContainer.LoadDisplayValueType("InputValueTypes");
		outContainer.LoadDisplayValueType("OutputValueTypes");

		string script = Encoding.UTF8.GetString(ReadBinaryParam(module, ScriptContentKey) ?? new byte[0]);
		int zero = script.IndexOf('\0');
		if (zero >= 0)
		{
			script = script.Substring(0, zero);
		}
		ShellContentA = script.Length > 0 ? script : (Textinshell ?? string.Empty);
		CompileResultA = DecodeText(ReadBinaryParam(module, CompileResultKey));
		LoadRefrenceParam(module);
		LoadPassword(module);
		MyItemState = ItemState.Normal;
		// 参数重新读取后显示根可能已重建（原厂 GroupDisplayParam.UpdateDisplayItems 同样清缓存，:136-140）。
		_displayItems = null;
		OnPropertyChanged("DisplayItemsA");
	}

	/// <summary>
	/// 把落库文本的变量行逐条补进体系容器：ADD/REMOVE 都由 DynamicIOContainer 完成，
	/// 组合类型端口（含子端口）由 AddIoByType 按 Combination 模板生成，不再自造端口。
	/// </summary>
	private void ReconcileContainer(ShellModuleDynamicIO container, byte[] raw)
	{
		List<KeyValuePair<string, string>> specs = ParseRowSpecs(raw, container.IsOutput);
		HashSet<string> wanted = new HashSet<string>(specs.Select(spec => spec.Key), StringComparer.Ordinal);
		foreach (ShellDynamicIO row in container.ItemsA.OfType<ShellDynamicIO>().Where(row => row.CustomVisibleA).ToList())
		{
			if (!wanted.Contains(row.NameA))
			{
				container.RemoveIO(row);
			}
		}
		foreach (KeyValuePair<string, string> spec in specs)
		{
			ShellDynamicIO row = container.ItemsA.OfType<ShellDynamicIO>()
				.FirstOrDefault(item => item.CustomVisibleA && item.NameA == spec.Key);
			if (row == null)
			{
				row = container.AddIO(spec.Key, ToPortTypeName(spec.Value)) as ShellDynamicIO;
				if (row == null)
				{
					continue;
				}
				if (container.IsOutput && row.IoDataSource is DynamicSevIO dynamicPort)
				{
					dynamicPort.IsResultShow = true;
				}
			}
			row.AssignDisplayTypeFromStorage(spec.Value);
		}
		container.SaveDisplayValueType(container.IsOutput ? "OutputValueTypes" : "InputValueTypes");
	}

	/// <summary>解析落库文本（名称:显示类型:叶子…）为行规格。</summary>
	private static List<KeyValuePair<string, string>> ParseRowSpecs(byte[] raw, bool isOutput)
	{
		List<KeyValuePair<string, string>> specs = new List<KeyValuePair<string, string>>();
		string text = DecodeText(raw);
		if (text.Length == 0)
		{
			return specs;
		}
		foreach (string rawLine in text.Split('\n'))
		{
			string line = rawLine.TrimEnd('\r', '\0');
			if (line.Length == 0)
			{
				continue;
			}
			string[] parts = line.Split(new char[1] { ':' }, 3);
			if (parts.Length < 2)
			{
				continue;
			}
			if (isOutput && (parts[0] == "ModuRunTime" || parts[0] == "ModuStatus" || parts[0] == "ResultShow"))
			{
				// 框架级输出不是用户变量（原厂 CustomVisible=false）。
				continue;
			}
			specs.Add(new KeyValuePair<string, string>(parts[0], parts[1]));
		}
		return specs;
	}

	/// <summary>显示类型 → 端口类型名（原厂 ShellDynamicIO.DisplayValueTypeA 的反向映射）。</summary>
	internal static string ToPortTypeName(string displayType)
	{
		if (string.IsNullOrEmpty(displayType))
		{
			return "int";
		}
		string bare = displayType.EndsWith("[]", StringComparison.Ordinal)
			? displayType.Substring(0, displayType.Length - 2)
			: displayType;
		switch (bare)
		{
			case "IMAGE":
				return "image";
			case "ANNULUS":
				return "ROIANNULUS";
			case "POLYGON":
				return "ROIPOLYGON";
			case "RECT":
				return "Rect";
			default:
				return bare;
		}
	}

	private void WriteBinaryParam(SevModule module, string key, string value)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
		if (!PadZeroBytes)
		{
			((IUserBytesData)module.Params)[key] = bytes;
			return;
		}
		byte[] buffer = new byte[bytes.Length + 1];
		Buffer.BlockCopy(bytes, 0, buffer, 0, bytes.Length);
		((IUserBytesData)module.Params)[key] = buffer;
	}

	private static byte[] ReadBinaryParam(SevModule module, string key)
	{
		try
		{
			return ((IUserBytesData)module.Params)[key];
		}
		catch (Exception)
		{
			// 参数尚未写入（新建模块）：按空参数处理，不把参数行标成读取失败。
			return null;
		}
	}

	private static string DecodeText(byte[] raw)
	{
		if (raw == null || raw.Length == 0)
		{
			return string.Empty;
		}
		string text = Encoding.UTF8.GetString(raw);
		int zero = text.IndexOf('\0');
		return zero >= 0 ? text.Substring(0, zero) : text;
	}

	private void AddInputExecute()
	{
		ShellInVarContainerA.AddIO();
	}

	private void AddOutputExecute()
	{
		ShellOutVarContainerA.AddIO();
	}
}

/// <summary>
/// 脚本显示参数面板容器（原厂 ButtonSelecter_Shell.ShellDisplayContainerA 的 GroupDisplayParam）。
/// 原厂容器暴露 DisplayItemsA 与 UpdateDisplayItems；本侧行集合由 ShellScriptParamItemBase 提供。
///
/// 【本方设计，非原厂迁移】原厂 GroupDisplayParam 位于上层 DynamicObjectConfigControl，
/// XmlParser 无法反向引用；本类按同一属性形状转发，未迁移原厂类型。原因同上：分层约束，非证据缺失。
/// </summary>
public sealed class ShellScriptDisplayContainer : BaseNode
{
	/// <summary>原厂 GroupDisplayParam.DisplayItemsA。</summary>
	public IList DisplayItemsA => (GetParentNode() as ShellScriptParamItemBase)?.DisplayItemsA ?? new List<object>();

	/// <summary>原厂 GroupDisplayParam.cs:136-140 的 UpdateDisplayItems。</summary>
	public void UpdateDisplayItems()
	{
		(GetParentNode() as ShellScriptParamItemBase)?.RefreshDisplayItems();
	}
}

/// <summary>
/// 「显示参数」页签的一行（原厂 DynamicObjectConfigControl/DisplayObjectDecorate.cs 的只读展示字段）。
///
/// 取值口径：
///   Name        ← DecorateSource.NameA（:60-64，原厂 XAML 再按 Lang:ResourceBinding 翻译）；
///   ValueType   ← DisplayObjectDecorate.cs:90-104（outlinepoint→pointset、annularsector→annulus）；
///   RelateIOPre ← DisplayObjectDecorate.cs:86（"输入"/"Output" 前缀）；
///   RelateIO    ← DisplayObjectDecorate.cs:88（关联端口，XAML 取它的 Name）。
/// 改名与形状配置命令按 DisplayObjectDecorate.cs 迁到本行模型（TextChangedCommand / ConfigShapeCommand）。
/// </summary>
public sealed class ShellDisplayParamRow
{
	private readonly DynamicObject _source;

	private string _name;

	private DelegateCommand<string> _textChangedCommand;

	private DelegateCommand _configShapeCommand;

	public ShellDisplayParamRow(DynamicObject source)
	{
		_source = source;
		_name = source.NameA ?? string.Empty;
		ValueType = MapValueType(source.TypeA);
		RelateIO = source.RelateIO;
		RelateIOPre = BuildRelateIOPre(RelateIO);
	}

	public string Name => _name;

	public string ValueType { get; }

	public string RelateIOPre { get; }

	public SevIO RelateIO { get; }

	/// <summary>新控件 DisplayConfig 行内改名入口（原厂 DisplayObjectDecorate.NameA 编辑）。</summary>
	public ICommand TextChangedCommand => _textChangedCommand
		?? (_textChangedCommand = new DelegateCommand<string>(Rename));

	/// <summary>
	/// 形状属性配置（原厂 DynamicObjectConfigControl/DisplayObjectDecorate.cs:192-210 的
	/// ConfigShapeCommand；执行体同文件 :317-350）。
	/// </summary>
	public ICommand ConfigShapeCommand => _configShapeCommand
		?? (_configShapeCommand = new DelegateCommand(ConfigShapeCommandExecute));

	private void ConfigShapeCommandExecute()
	{
		ShapePropertyConfigRoot instance = ShapePropertyConfigRoot.GetInstance();
		Tab tab = instance.Items.OfType<Tab>().FirstOrDefault((Tab p) => p.Name == _source.TypeA) ?? instance.Items.OfType<Tab>().Single((Tab p) => p.Name == "default");
		Tab tab2 = tab.Clone<Tab>();
		tab2.SetParentNode(_source);
		tab2.InitCollection();
		tab2.OnXmlLoaded();
		tab2.DoIniter();
		Window shapePropertyConfigWin = CreateShapePropertyConfigWin();
		shapePropertyConfigWin.DataContext = tab2;
		SetShapePropertyConfigTarget(shapePropertyConfigWin, _source);
		shapePropertyConfigWin.Loaded += ShapePropertyConfigWin_Loaded;
		shapePropertyConfigWin.ShowDialog();
	}

	// 【本方设计，非原厂迁移】ShapePropertyConfigWin 位于 SunEyeVision.DynamicObjectConfigControl
	// （该程序集引用 XmlParser，不能静态反向引用）；原厂 DynamicObjectDecorate.cs:327 在同一程序集内直接 new。
	// 这里按程序集限定名反射取同一类型，行为等价但形态非原厂。原因是分层约束，非证据缺失。
	private const string ShapePropertyConfigWindowTypeName =
		"SunEyeVision.DynamicObjectConfigControl.UI.ShapePropertyConfigWin, SunEyeVision.DynamicObjectConfigControl";

	private static Window CreateShapePropertyConfigWin()
	{
		return (Window)Activator.CreateInstance(Type.GetType(ShapePropertyConfigWindowTypeName, throwOnError: true));
	}

	private static void SetShapePropertyConfigTarget(Window window, object target)
	{
		PropertyInfo property = window.GetType().GetProperty("TargetObj", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		property.SetValue(window, target, null);
	}

	private void ShapePropertyConfigWin_Loaded(object sender, RoutedEventArgs e)
	{
		if (sender is Window shapePropertyConfigWin)
		{
			shapePropertyConfigWin.Loaded -= ShapePropertyConfigWin_Loaded;
			object obj = _source?.GetTopBaseNode();
			if (obj is ParamRoot)
			{
				obj = ((obj as ParamRoot).Owner as SevModule)?.Params?.GetParamRoot();
			}
			if (obj is AlgorithmTabRoot { IsSubscribeInWindow: not false } algorithmTabRoot)
			{
				algorithmTabRoot.IsSubscribeInWindow = false;
				algorithmTabRoot.IsSubscribeInWindow = true;
			}
		}
	}

	private void Rename(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		_source.NameA = text;
		_name = text;
	}

	/// <summary>显示类型映射（DisplayObjectDecorate.cs:90-104）。</summary>
	private static string MapValueType(string type)
	{
		if (string.Equals(type, "outlinepoint", StringComparison.Ordinal))
		{
			return "pointset";
		}
		if (string.Equals(type, "annularsector", StringComparison.Ordinal))
		{
			return "annulus";
		}
		return type ?? string.Empty;
	}

	/// <summary>关联方向前缀（DisplayObjectDecorate.cs:86）；无关联端口时为空串。</summary>
	private static string BuildRelateIOPre(SevIO relateIO)
	{
		if (relateIO?.Root == null || relateIO.Root.Inputs == null)
		{
			return string.Empty;
		}
		string direction = relateIO.Root.Inputs.Contains(relateIO) ? "输入" : AppLocalizationService.GetLang("Output");
		return "(" + direction + ")";
	}
}
