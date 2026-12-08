using SunEyeVision.Controls.BaseInterface;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.Localization;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 脚本变量一行（原厂 ShellDynamicIO 的行模型）。
///
/// 取证：反编译 ShellModuleControl/Apps.XmlParser.ParamTab/ShellDynamicIO.cs:21-25（类型白名单）、
/// ShellModuleDynamicIO.cs:94-107（新增输出）、ShellDynamicIO.cs:124-145（名称校验与改名）；
/// 变量行最终按 <c>名称:类型:叶子\r…\n</c> 落到参数 AddInputParam / AddOutputParam。
/// </summary>
public class ShellScriptVarItem : BaseNode, INotifyPropertyChanged
{
	private string _displayIndex;

	private string _name = string.Empty;

	private string _valueType = "int";

	private DelegateCommand _deleteCommand;

	private DelegateCommand _commitCommand;

	/// <summary>true = 输入变量（只读订阅），false = 输出变量。</summary>
	public bool IsInput;

	public string DisplayIndexA
	{
		get
		{
			return _displayIndex;
		}
		set
		{
			if (_displayIndex != value)
			{
				_displayIndex = value;
				OnPropertyChanged("DisplayIndexA");
			}
		}
	}

	public string NameA
	{
		get
		{
			return _name;
		}
		set
		{
			if (_name == value)
			{
				return;
			}
			// 原厂 ShellDynamicIO.NameA：非法标识符直接忽略并回显旧值（Script.Support 生成的是同名属性，
			// 名字必须能当 C# 标识符）。空名同样拒绝，删行走删除按钮。
			if (!SevScriptIdentifier.IsValid(value))
			{
				OnPropertyChanged("NameA");
				return;
			}
			_name = value;
			OnPropertyChanged("NameA");
			OnPropertyChanged("PortTypeName");
		}
	}

	/// <summary>
	/// 从已落库的参数文本恢复变量名：跳过界面校验，避免历史方案里不合法的名字在打开时被丢弃
	/// （原厂加载走 IO 工厂构造，不经过 NameA 的编辑校验）。
	/// </summary>
	internal void AssignNameFromStorage(string name)
	{
		_name = name ?? string.Empty;
		OnPropertyChanged("NameA");
		OnPropertyChanged("PortTypeName");
	}

	public string ValueTypeA
	{
		get
		{
			return _valueType;
		}
		set
		{
			if (_valueType != value)
			{
				_valueType = value;
				OnPropertyChanged("ValueTypeA");
				OnPropertyChanged("PortTypeName");
			}
		}
	}

	/// <summary>端口类型名：显示类型去掉 [] 后映射到本产品端口类型（IMAGE→image、RECT→Rect 等）。</summary>
	public string PortTypeName => ToPortTypeName(ValueTypeA);

	/// <summary>下拉可选类型，取自所属控件的白名单（Shell 与 Python 两套不同）。</summary>
	public IList<string> SelectValueTypes
	{
		get
		{
			ShellScriptParamItemBase owner = GetParentNode() as ShellScriptParamItemBase;
			return owner == null ? new List<string>() : owner.ValueTypes;
		}
	}

	public ICommand DeleteCommand => _deleteCommand ?? (_deleteCommand = new DelegateCommand(Delete));

	/// <summary>编辑框失焦后整表回写（脚本变量行变更即重建端口与参数）。</summary>
	public ICommand CommitCommand => _commitCommand ?? (_commitCommand = new DelegateCommand(Commit));

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string proName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(proName));
	}

	/// <summary>
	/// 显示类型 → 端口类型名。
	/// 原厂 ShellDynamicIO.ValueTypeA 对带 [] 的显示类型截掉后缀后写入端口 TypeName；
	/// ANNULUS/POLYGON/RECT 分别落到端口类型 ROIANNULUS/ROIPOLYGON/Rect（同文件 60-71 行）。
	/// </summary>
	public static string ToPortTypeName(string displayType)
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

	private void Delete()
	{
		(GetParentNode() as ShellScriptParamItemBase)?.RemoveItem(this);
	}

	private void Commit()
	{
		ShellScriptParamItemBase owner = GetParentNode() as ShellScriptParamItemBase;
		if (owner != null)
		{
			owner.SetParamUnit();
		}
	}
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

	private ObservableCollection<ShellScriptVarItem> _inputVars;

	private ObservableCollection<ShellScriptVarItem> _outputVars;

	private DelegateCommand _addInputCommand;

	private DelegateCommand _addOutputCommand;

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

	private bool _isPasswordEnabled;

	private bool _isShowPassword;

	private bool _isScriptUnlocked;

	private string _password = string.Empty;

	private ObservableCollection<ScriptReferenceRow> _refrenceItems;

	private readonly HashSet<string> _createdInputPorts = new HashSet<string>(StringComparer.Ordinal);

	private readonly HashSet<string> _createdOutputPorts = new HashSet<string>(StringComparer.Ordinal);

	/// <summary>AlgorithmTab 里的默认脚本（XML 元素 Textinshell）。</summary>
	public string Textinshell;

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
	/// 左栏形态：C# 脚本是「输入参数 / 输出参数」页签（ShellRun.xaml:68-91），
	/// Python 脚本是上下分栏——输入在上、输出在下、中间分隔条（PyShellRun.xaml:54-65）。
	/// </summary>
	public virtual bool UsesSplitVariablePane => false;

	/// <summary>页签形态（与 <see cref="UsesSplitVariablePane"/> 互斥，供模板控制可见性）。</summary>
	public bool SupportsVariableTabs => !UsesSplitVariablePane;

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

	public ObservableCollection<ShellScriptVarItem> InputVars
	{
		get
		{
			if (_inputVars == null)
			{
				_inputVars = new ObservableCollection<ShellScriptVarItem>();
			}
			return _inputVars;
		}
		set
		{
			if (_inputVars != value)
			{
				_inputVars = value;
				OnPropertyChanged("InputVars");
			}
		}
	}

	public ObservableCollection<ShellScriptVarItem> OutputVars
	{
		get
		{
			if (_outputVars == null)
			{
				_outputVars = new ObservableCollection<ShellScriptVarItem>();
			}
			return _outputVars;
		}
		set
		{
			if (_outputVars != value)
			{
				_outputVars = value;
				OnPropertyChanged("OutputVars");
			}
		}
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
	/// 编译结果文本（原厂 ShellRun.xaml:142 的 CompileResult 文本框）：
	/// 未编译时为空，编译/执行后由模块回写 <c>CompileResult</c> 参数。
	/// </summary>
	public string EngineStateA => CompileResultA ?? string.Empty;

	public ICommand AddInputCommand => _addInputCommand ?? (_addInputCommand = new DelegateCommand(AddInputExecute));

	public ICommand AddOutputCommand => _addOutputCommand ?? (_addOutputCommand = new DelegateCommand(AddOutputExecute));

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
			OnPropertyChanged("PasswordStateA");
			OnPropertyChanged("IsScriptReadOnly");
		}
	}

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

	/// <summary>按变量行重建端口并回写三条参数（原厂 SetIOParams + ParamSetCommandExecute）。</summary>
	public override int SetParamUnit()
	{
		SevModule module = GetSevModule();
		if (module == null)
		{
			return 0;
		}
		SyncPorts(module, InputVars, module.Inputs, _createdInputPorts, isInput: true);
		SyncPorts(module, OutputVars, module.Outputs, _createdOutputPorts, isInput: false);
		WriteBinaryParam(module, InputParamKey, Serialize(module.Inputs, InputVars));
		WriteBinaryParam(module, OutputParamKey, Serialize(module.Outputs, OutputVars));
		// 原厂 C# 控件写 SetShellContent（模块据此落 ShellContent 并编译，ButtonSelecter_Shell.cs:429）；
		// Python 控件写 ShellContent（正文参数自身触发编译，ButtonSelecter_PyShell.cs:261）。
		string contentKey = CompileTriggerKey ?? ScriptContentKey;
		((IUserBytesData)module.Params)[contentKey] = Encoding.UTF8.GetBytes(ShellContentA ?? string.Empty);
		module.Params[ScriptRefrenceKey] = BuildRefrenceParam();
		UpdateDisplayIndex();
		return 0;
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

	public void RemoveItem(ShellScriptVarItem item)
	{
		if (item == null)
		{
			return;
		}
		ObservableCollection<ShellScriptVarItem> target = item.IsInput ? InputVars : OutputVars;
		if (!target.Remove(item))
		{
			return;
		}
		SetParamUnit();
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
	/// ③ 原厂导出后写 <c>Params["Exportsln"]</c>，由服务端补属性/引用并监视外部编辑回同步；
	///    本侧在导出时一次写全属性与引用，外部编辑回同步未实现。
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
			File.WriteAllText(Path.Combine(directory, "UserScript.cs"), ShellContentA ?? string.Empty, new UTF8Encoding(false));
			File.WriteAllText(Path.Combine(directory, "UserProperty.cs"), BuildPropertyFile(), new UTF8Encoding(false));
			File.WriteAllText(Path.Combine(directory, projectName + ".csproj"), BuildProjectFile(projectName), new UTF8Encoding(false));
			File.WriteAllText(Path.Combine(directory, projectName + ".sln"), BuildSolutionFile(projectName), new UTF8Encoding(false));
			// 原厂导出后直接打开工程目录（ShellRun.xaml.cs:697 Process.Start("explorer.exe", ...)）。
			System.Diagnostics.Process.Start("explorer.exe", directory);
			CompileResultA = "工程已导出：" + directory;
		}
		catch (Exception ex)
		{
			SevMessageBox.Show("导出工程失败：" + ex.Message, MessageIcons.Error);
			SunEyeVision.Log.LogHelper.Error("导出工程失败:" + ex);
		}
	}

	/// <summary>UserProperty.cs：变量属性（与执行期编译共用 Core 的生成器）。</summary>
	private string BuildPropertyFile()
	{
		List<(string Name, string ValueType)> inputs = new List<(string, string)>();
		foreach (ShellScriptVarItem row in InputVars)
		{
			if (!string.IsNullOrWhiteSpace(row?.NameA))
			{
				inputs.Add((row.NameA, row.ValueTypeA));
			}
		}
		List<(string Name, string ValueType)> outputs = new List<(string, string)>();
		foreach (ShellScriptVarItem row in OutputVars)
		{
			if (!string.IsNullOrWhiteSpace(row?.NameA))
			{
				outputs.Add((row.NameA, row.ValueTypeA));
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

	/// <summary>读取参数 → 变量行 + 脚本正文（原厂 GetParamUnit）。</summary>
	public void GetParam()
	{
		SevModule module = GetSevModule();
		if (module == null)
		{
			return;
		}
		InputVars.Clear();
		OutputVars.Clear();
		foreach (ShellScriptVarItem row in ParseRows(ReadBinaryParam(module, InputParamKey), isInput: true))
		{
			InputVars.Add(row);
		}
		foreach (ShellScriptVarItem row in ParseRows(ReadBinaryParam(module, OutputParamKey), isInput: false))
		{
			OutputVars.Add(row);
		}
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
		UpdateDisplayIndex();
	}

	private IEnumerable<ShellScriptVarItem> ParseRows(byte[] raw, bool isInput)
	{
		string text = DecodeText(raw);
		if (text.Length == 0)
		{
			yield break;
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
			if (!isInput && (parts[0] == "ModuRunTime" || parts[0] == "ModuStatus" || parts[0] == "ResultShow"))
			{
				// 框架级输出不是用户变量（原厂 CustomVisible=false），不显示成可编辑行。
				continue;
			}
			ShellScriptVarItem row = new ShellScriptVarItem
			{
				IsInput = isInput,
				ValueTypeA = parts[1]
			};
			row.AssignNameFromStorage(parts[0]);
			row.SetParentNode(this);
			yield return row;
		}
	}

	/// <summary>
	/// 变量行 → 参数文本（行格式与执行侧一致）。
	/// 叶子列取端口 <c>GetAllLeafIO()</c> 的名字，与原厂 ButtonSelecter_PyShell.SetIOParams
	/// （<c>string.Join("\r", inoutIo.GetAllLeafIO().Select(p =&gt; p.Name))</c>）逐字对应：
	/// 组合类型（IMAGE / ROIPOLYGON / ROIBOX 等）靠这一列把字段顺序传给脚本侧。
	/// </summary>
	private static string Serialize(SevIOCollection ports, IEnumerable<ShellScriptVarItem> rows)
	{
		StringBuilder builder = new StringBuilder();
		foreach (ShellScriptVarItem row in rows)
		{
			if (string.IsNullOrWhiteSpace(row.NameA))
			{
				continue;
			}
			builder.Append(row.NameA);
			builder.Append(':');
			builder.Append(row.ValueTypeA);
			builder.Append(':');
			SevIO port = ports[row.NameA];
			if (port != null)
			{
				builder.Append(string.Join("\r", port.GetAllLeafIO().Select(leaf => leaf.Name)));
			}
			builder.Append('\n');
		}
		return builder.ToString();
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

	/// <summary>
	/// 按变量行同步动态端口：新增建端口、改类型改端口类型、删行移除端口。
	///
	/// 组合类型（IMAGE / ROIPOLYGON / ROIBOX / POINT 等）必须按 <c>Module(sp)/x64/Combination.xml</c>
	/// 的样式递归建子端口，否则 <c>GetAllLeafIO()</c> 只返回端口自身，参数行叶子列和执行侧字段桥都取不到字段。
	/// 原厂走 <c>DynamicIOContainer.AddIoByType</c>→<c>AddIOFromCombination</c> 同一套组合定义，
	/// 叶子端口（int/float/string/byte/double/pointset）不建子端口。
	/// </summary>
	private void SyncPorts(SevModule module, ObservableCollection<ShellScriptVarItem> rows, SevIOCollection ports, HashSet<string> created, bool isInput)
	{
		HashSet<string> wanted = new HashSet<string>(
			rows.Where(row => !string.IsNullOrWhiteSpace(row.NameA)).Select(row => row.NameA),
			StringComparer.Ordinal);
		foreach (ShellScriptVarItem row in rows)
		{
			if (string.IsNullOrWhiteSpace(row.NameA))
			{
				continue;
			}
			SevIO existing = ports[row.NameA];
			if (existing != null)
			{
				if (existing.TypeName != row.PortTypeName)
				{
					RebuildPort(module, existing, row.PortTypeName);
				}
				created.Add(row.NameA);
				continue;
			}
			DynamicSevIO io = CreatePort(module, null, row.NameA, row.PortTypeName);
			io.IsResultShow = !isInput;
			ports.Add(io);
			created.Add(row.NameA);
		}
		foreach (string name in created.Where(name => !wanted.Contains(name)).ToList())
		{
			ports[name]?.RemoveSelf();
			created.Remove(name);
		}
	}

	/// <summary>建一个动态端口；组合类型按其样式定义递归建子端口。</summary>
	private static DynamicSevIO CreatePort(SevModule module, DynamicSevIO parent, string name, string typeName)
	{
		DynamicSevIO io = new DynamicSevIO
		{
			Root = module,
			Parent = parent ?? (object)module,
			Name = name,
			TypeName = typeName
		};
		Combination combination = FindCombination(typeName);
		if (combination != null)
		{
			AppendChildren(module, io, combination);
		}
		return io;
	}

	/// <summary>改类型：先移除旧子端口再重建，避免旧组合叶子残留。</summary>
	private static void RebuildPort(SevModule module, SevIO port, string typeName)
	{
		foreach (SevIO child in port.Childs.ToList())
		{
			child.RemoveSelf();
		}
		port.TypeName = typeName;
		Combination combination = FindCombination(typeName);
		if (combination != null && port is DynamicSevIO dynamicPort)
		{
			AppendChildren(module, dynamicPort, combination);
		}
	}

	private static void AppendChildren(SevModule module, DynamicSevIO parent, Combination combination)
	{
		if (combination.Filters == null)
		{
			return;
		}
		foreach (object node in combination.Filters)
		{
			if (node is Combination nested)
			{
				DynamicSevIO child = CreatePort(module, parent, nested.Name, nested.Style);
				parent.Childs.Add(child);
				continue;
			}
			if (node is Filter filter)
			{
				DynamicSevIO leaf = CreatePort(module, parent, filter.Name, filter.ValueTypeA);
				parent.Childs.Add(leaf);
			}
		}
	}

	/// <summary>按样式取组合定义；叶子类型（int/float/string/byte/double/pointset）不查组合。</summary>
	private static Combination FindCombination(string typeName)
	{
		if (string.IsNullOrEmpty(typeName) || IsLeafValueType(typeName))
		{
			return null;
		}
		if (!Enum.TryParse<CombinationIOTypeEnum>(typeName, out _)
			&& !Enum.TryParse<CombinationIOTypeEnumEx>(typeName, out _))
		{
			return null;
		}
		CombinRoot root = CombinRoot.GetInstance();
		return root.Items?.OfType<Combination>().FirstOrDefault(item => item.Style == typeName);
	}

	private static bool IsLeafValueType(string typeName)
	{
		string token = string.Equals(typeName, "pointset", StringComparison.OrdinalIgnoreCase)
			? "pointset"
			: typeName.ToUpperInvariant();
		return Enum.TryParse<LeafIOTypeEnum>(token, out _);
	}

	private void UpdateDisplayIndex()
	{
		for (int i = 0; i < InputVars.Count; i++)
		{
			InputVars[i].DisplayIndexA = (i + 1).ToString(CultureInfo.InvariantCulture);
		}
		for (int i = 0; i < OutputVars.Count; i++)
		{
			OutputVars[i].DisplayIndexA = (i + 1).ToString(CultureInfo.InvariantCulture);
		}
	}

	private void AddInputExecute()
	{
		AddVar(InputVars, isInput: true, "in");
	}

	private void AddOutputExecute()
	{
		AddVar(OutputVars, isInput: false, "out");
	}

	private void AddVar(ObservableCollection<ShellScriptVarItem> rows, bool isInput, string prefix)
	{
		if (rows.Count >= MaxVarCount)
		{
			throw new InvalidOperationException($"{ScriptLanguageName}脚本最多配置 {MaxVarCount} 个变量");
		}
		int seq = 0;
		string name;
		do
		{
			name = prefix + seq.ToString(CultureInfo.InvariantCulture);
			seq++;
		}
		while (rows.Any(row => row.NameA == name));
		ShellScriptVarItem item = new ShellScriptVarItem
		{
			IsInput = isInput,
			NameA = name,
			ValueTypeA = "int"
		};
		item.SetParentNode(this);
		rows.Add(item);
		SetParamUnit();
	}
}
