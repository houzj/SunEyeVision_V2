using SunEyeVision.Controls.BaseInterface;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Core;
using SunEyeVision.Data;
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
			if (_name != value)
			{
				_name = value;
				OnPropertyChanged("NameA");
				OnPropertyChanged("PortTypeName");
			}
		}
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

	private const int MaxVarCount = 64;

	private string _shellContent = string.Empty;

	private string _compileResult = string.Empty;

	private ObservableCollection<ShellScriptVarItem> _inputVars;

	private ObservableCollection<ShellScriptVarItem> _outputVars;

	private DelegateCommand _addInputCommand;

	private DelegateCommand _addOutputCommand;

	private DelegateCommand _compileScriptCommand;

	private DelegateCommand _executeScriptCommand;

	private DelegateCommand _addRefrenceCommand;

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

	/// <summary>结果面板文本：编译结果为空时给出执行能力缺失原因。</summary>
	public string EngineStateA
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(CompileResultA))
			{
				return CompileResultA;
			}
			return ScriptLanguageName + "脚本执行能力未就绪（详见执行时报错）";
		}
	}

	public ICommand AddInputCommand => _addInputCommand ?? (_addInputCommand = new DelegateCommand(AddInputExecute));

	public ICommand AddOutputCommand => _addOutputCommand ?? (_addOutputCommand = new DelegateCommand(AddOutputExecute));

	/// <summary>底栏「预编译」：原厂 IBottomCommand 的编译入口（ButtonSelecter_Shell.CompileCode）。</summary>
	public ICommand CompileScriptCommand => _compileScriptCommand ?? (_compileScriptCommand = new DelegateCommand(CompileShellCode));

	/// <summary>底栏「执行」：原厂 IBottomCommand 的执行入口（RunCode → ProcessOutput）。</summary>
	public ICommand ExecuteScriptCommand => _executeScriptCommand ?? (_executeScriptCommand = new DelegateCommand(SelfExcuteModule));

	/// <summary>引用列表「添加」。</summary>
	public ICommand AddRefrenceCommand => _addRefrenceCommand ?? (_addRefrenceCommand = new DelegateCommand(AddRefrenceExecute));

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
		WriteBinaryParam(module, InputParamKey, Serialize(InputVars));
		WriteBinaryParam(module, OutputParamKey, Serialize(OutputVars));
		((IUserBytesData)module.Params)[ScriptContentKey] = Encoding.UTF8.GetBytes(ShellContentA ?? string.Empty);
		module.Params[ScriptRefrenceKey] = BuildRefrenceParam();
		UpdateDisplayIndex();
		return 0;
	}

	/// <summary>新增一条引用程序集（默认系统程序集），并立即回写参数。</summary>
	private void AddRefrenceExecute()
	{
		AddRefrence(new ScriptReferenceRow());
	}

	/// <summary>追加引用行并接管其删除回调。</summary>
	public void AddRefrence(ScriptReferenceRow row)
	{
		if (row == null)
		{
			return;
		}
		row.RemoveRequested = RemoveRefrence;
		RefrenceItems.Add(row);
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

	/// <summary>预编译入口（原厂 CompileShellCode）：保存参数并提示编译时机。</summary>
	public void CompileShellCode()
	{
		SetParamUnit();
		CompileResultA = ScriptLanguageName + "脚本已保存。编译在模块执行时进行，"
			+ "编译错误与 PrintMsg 输出会回写到本面板（参数页不单独编译）。";
	}

	/// <summary>执行一次入口（原厂 SelfExcuteModule）：参数页不单独执行，交由流程执行链。</summary>
	public void SelfExcuteModule()
	{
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
				NameA = parts[0],
				ValueTypeA = parts[1]
			};
			row.SetParentNode(this);
			yield return row;
		}
	}

	/// <summary>变量行 → 参数文本（行格式与执行侧一致）。</summary>
	private static string Serialize(IEnumerable<ShellScriptVarItem> rows)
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
			builder.Append(":\n");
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

	/// <summary>按变量行同步动态端口：新增建端口、改类型改端口类型、删行移除端口。</summary>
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
					existing.TypeName = row.PortTypeName;
				}
				created.Add(row.NameA);
				continue;
			}
			DynamicSevIO io = new DynamicSevIO
			{
				Name = row.NameA,
				Root = module,
				Parent = module,
				TypeName = row.PortTypeName,
				IsResultShow = !isInput
			};
			ports.Add(io);
			created.Add(row.NameA);
		}
		foreach (string name in created.Where(name => !wanted.Contains(name)).ToList())
		{
			ports[name]?.RemoveSelf();
			created.Remove(name);
		}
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
