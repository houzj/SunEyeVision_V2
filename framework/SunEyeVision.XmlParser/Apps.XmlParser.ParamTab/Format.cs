using SunEyeVision.Controls.BaseInterface;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.AppInterface;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 格式化参数页（原厂 Format，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/FormatModuleControl/Apps.XmlParser.ParamTab/Format.cs）。
///
/// 参数通道（Format.cs:703 GetParamUnit / :1513 OkExcute）：
///   StringInput = UTF-8(JSON)，结构 FormatData{DelimDelimiter, ArrayDelimiter, Rows:[{Index, Formats:[{TextInfoType, TempValue, PairInfo}]}]}，
///   TextInfoType：0 订阅 / 1 文本 / 2 符号（换行）/ 3 数组。
///
/// 本实现的数据规则编辑方式：每行给一个「规则文本」编辑框，提交时按占位符拆成
/// 文本 / 订阅 / 数组 / 符号 单元落库（与原厂逐单元编辑等价，落库结构一致）；
/// 原厂的「插入订阅 / 插入数组」弹窗与数组下标编辑器未迁移，改为在规则文本里直接写占位符语法
/// （&lt;int:var0(%0d)&gt;、{&lt;int:var0&gt;;&lt;int:var1&gt;}[*]），语法取证见 Format.cs:1238/1288。
/// </summary>
public class Format : NameValueItem
{
	public const string ParamKey = "StringInput";

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
	};

	private string _delimiter = ";";

	private string _arrayDelimiter = "()";

	private ObservableCollection<FormatRowItem> _formatRows;

	private ObservableCollection<FormatPortItem> _inputPorts;

	private DelegateCommand _addRowCommand;

	private DelegateCommand _commitCommand;

	private readonly HashSet<string> _createdInputs = new HashSet<string>(StringComparer.Ordinal);

	public override string DisplayType => "FormatConfig";

	public ICommand CommitCommand => _commitCommand ?? (_commitCommand = new DelegateCommand(Commit));

	private void Commit()
	{
		SetParamUnit();
	}

	/// <summary>数据之间的结束符/分隔符（原厂 Delimiter，默认 ";"，见 Format.cs:274）。</summary>
	public string Delimiter
	{
		get => _delimiter;
		set
		{
			if (_delimiter != value)
			{
				_delimiter = value;
				OnPropertyChanged("Delimiter");
			}
		}
	}

	/// <summary>数组间分隔符（原厂 ArrayDelimiter，默认 "()"，见 Format.cs:319）。</summary>
	public string ArrayDelimiter
	{
		get => _arrayDelimiter;
		set
		{
			if (_arrayDelimiter != value)
			{
				_arrayDelimiter = value;
				OnPropertyChanged("ArrayDelimiter");
			}
		}
	}

	public ObservableCollection<FormatRowItem> FormatRows
	{
		get
		{
			if (_formatRows == null)
			{
				_formatRows = new ObservableCollection<FormatRowItem>();
			}
			return _formatRows;
		}
		set
		{
			if (_formatRows != value)
			{
				_formatRows = value;
				OnPropertyChanged("FormatRows");
			}
		}
	}

	public ICommand AddRowCommand => _addRowCommand ?? (_addRowCommand = new DelegateCommand(AddRow));

	/// <summary>varN 输入端口及其订阅源选择（原厂 Format 订阅下拉）。</summary>
	public ObservableCollection<FormatPortItem> InputPorts
	{
		get
		{
			if (_inputPorts == null)
			{
				_inputPorts = new ObservableCollection<FormatPortItem>();
			}
			return _inputPorts;
		}
		set
		{
			if (_inputPorts != value)
			{
				_inputPorts = value;
				OnPropertyChanged("InputPorts");
			}
		}
	}

	public override void InniterBusiness()
	{
		base.InniterBusiness();
		GetParam();
	}

	/// <summary>参数页初始化走 GetParam（与 SetParamUnit 成对）；返回 0 表示读取成功。</summary>
	public override int GetParamUnit()
	{
		GetParam();
		return 0;
	}

	/// <summary>按原厂 OkExcute：整表序列化为 JSON 后写入 StringInput（UTF-8，尾部补 0 字节，读取侧会 TrimEnd）。</summary>
	public override int SetParamUnit()
	{
		SevModule module = GetSevModule();
		if (module == null)
		{
			return 0;
		}
		FormatDataModel data = new FormatDataModel
		{
			DelimDelimiter = Delimiter ?? string.Empty,
			ArrayDelimiter = string.IsNullOrEmpty(ArrayDelimiter) ? "()" : ArrayDelimiter,
			Rows = new List<FormatRowDataModel>()
		};
		for (int i = 0; i < FormatRows.Count; i++)
		{
			FormatRowDataModel row = new FormatRowDataModel
			{
				Index = i,
				Formats = SplitRow(FormatRows[i].Formula)
			};
			data.Rows.Add(row);
		}
		string json = JsonSerializer.Serialize(data, JsonOptions);
		byte[] bytes = Encoding.UTF8.GetBytes(json);
		byte[] buffer = new byte[bytes.Length + 1];
		Buffer.BlockCopy(bytes, 0, buffer, 0, bytes.Length);
		((IUserBytesData)module.Params)[ParamKey] = buffer;
		SyncInputs(module, data);
		MyItemState = ItemState.Normal;
		return 0;
	}

	/// <summary>
	/// 按占位符建立 varN 输入端口（原厂 Format.cs:1684 起：FilterList 顺序对应 var0、var1…，TypeName 取订阅源类型）。
	/// 订阅源选择（原厂下拉）未迁移，端口建好后由画布端口订阅绑定。
	/// </summary>
	private void SyncInputs(SevModule module, FormatDataModel data)
	{
		Dictionary<string, string> wanted = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (FormatRowDataModel row in data.Rows)
		{
			foreach (FormatInfoModel format in row.Formats)
			{
				CollectPlaceholders(format.TempValue, wanted);
			}
		}
		foreach (KeyValuePair<string, string> pair in wanted)
		{
			SevIO existing = module.Inputs[pair.Key];
			if (existing != null)
			{
				_createdInputs.Add(pair.Key);
				continue;
			}
			module.AddIOByNameType("Input", pair.Key, pair.Value);
			_createdInputs.Add(pair.Key);
		}
		foreach (string name in new List<string>(_createdInputs))
		{
			if (wanted.ContainsKey(name))
			{
				continue;
			}
			module.Inputs[name]?.RemoveSelf();
			_createdInputs.Remove(name);
		}
		RefreshInputPorts(module, wanted);
	}

	/// <summary>
	/// 把 varN 端口同步成可订阅行（原厂订阅下拉入口）：行选择器写回端口 RelateIO，
	/// 使「插入订阅」不再必须到画布端口上完成。
	/// </summary>
	private void RefreshInputPorts(SevModule module, Dictionary<string, string> wanted)
	{
		foreach (FormatPortItem stale in InputPorts.Where(p => !wanted.ContainsKey(p.NameA)).ToList())
		{
			InputPorts.Remove(stale);
		}
		foreach (string name in wanted.Keys)
		{
			if (InputPorts.Any(p => p.NameA == name))
			{
				continue;
			}
			SevIO port = module.Inputs[name];
			if (port == null)
			{
				continue;
			}
			FormatPortItem item = new FormatPortItem { IoDataSource = port };
			item.SetParentNode(this);
			InputPorts.Add(item);
		}
	}

	private static void CollectPlaceholders(string text, Dictionary<string, string> wanted)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		int index = 0;
		while (index < text.Length)
		{
			int left = text.IndexOf("<int:var", index, StringComparison.Ordinal);
			int leftFloat = text.IndexOf("<float:var", index, StringComparison.Ordinal);
			int leftString = text.IndexOf("<string:var", index, StringComparison.Ordinal);
			int start = MinPositive(left, leftFloat, leftString);
			if (start < 0)
			{
				return;
			}
			string type = text.Substring(start + 1, text.IndexOf(':', start) - start - 1);
			int numberStart = text.IndexOf("var", start, StringComparison.Ordinal) + 3;
			int numberEnd = numberStart;
			while (numberEnd < text.Length && char.IsDigit(text[numberEnd]))
			{
				numberEnd++;
			}
			if (numberEnd > numberStart)
			{
				wanted["var" + text.Substring(numberStart, numberEnd - numberStart)] = type;
			}
			index = numberEnd;
		}
	}

	private static int MinPositive(int a, int b, int c)
	{
		int result = -1;
		if (a >= 0 && (result < 0 || a < result))
		{
			result = a;
		}
		if (b >= 0 && (result < 0 || b < result))
		{
			result = b;
		}
		if (c >= 0 && (result < 0 || c < result))
		{
			result = c;
		}
		return result;
	}

	/// <summary>按原厂 GetParamUnit：读 StringInput，兼容「对象形态 / FormatInfo[] 形态 / 纯文本形态」。</summary>
	public void GetParam()
	{
		FormatRows.Clear();
		SevModule module = GetSevModule();
		if (module == null)
		{
			return;
		}
		byte[] raw;
		try
		{
			raw = ((IUserBytesData)module.Params)[ParamKey];
		}
		catch (Exception)
		{
			raw = null;
		}
		MyItemState = ItemState.Normal;
		if (raw == null || raw.Length == 0)
		{
			return;
		}
		int length = raw.Length;
		while (length > 0 && raw[length - 1] == 0)
		{
			length--;
		}
		string json = Encoding.UTF8.GetString(raw, 0, length).Trim();
		if (json.Length == 0)
		{
			return;
		}
		try
		{
			if (json.StartsWith("{", StringComparison.Ordinal))
			{
				ReadObject(json);
				return;
			}
			if (json.StartsWith("[", StringComparison.Ordinal))
			{
				FormatRowItem row = new FormatRowItem();
				row.SetParentNode(this);
				row.Formula = JoinTokens(JsonSerializer.Deserialize<List<FormatInfoModel>>(json, JsonOptions) ?? new List<FormatInfoModel>());
				FormatRows.Add(row);
				return;
			}
		}
		catch (JsonException)
		{
			// 落到纯文本形态。
		}
		foreach (string line in SplitPlainText(json))
		{
			FormatRowItem row = new FormatRowItem();
			row.SetParentNode(this);
			row.Formula = line;
			FormatRows.Add(row);
		}
	}

	private void ReadObject(string json)
	{
		FormatDataModel data;
		try
		{
			data = JsonSerializer.Deserialize<FormatDataModel>(json, JsonOptions);
		}
		catch (JsonException)
		{
			throw new InvalidOperationException("格式化参数 StringInput 不是有效的 JSON（原厂 FormatData）");
		}
		if (data == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(data.DelimDelimiter))
		{
			Delimiter = data.DelimDelimiter;
		}
		ArrayDelimiter = string.IsNullOrEmpty(data.ArrayDelimiter) ? "()" : data.ArrayDelimiter;
		if (data.Rows == null)
		{
			return;
		}
		foreach (FormatRowDataModel rowData in data.Rows)
		{
			FormatRowItem row = new FormatRowItem();
			row.SetParentNode(this);
			row.Formula = JoinTokens(rowData.Formats);
			FormatRows.Add(row);
		}
		// 打开参数页时同步 varN 订阅行（原厂订阅下拉随参数页初始化出现）。
		SevModule module = GetSevModule();
		if (module != null)
		{
			SyncInputs(module, data);
		}
	}

	/// <summary>把一行规则文本拆成原厂的单元序列（文本 / 订阅 / 数组 / 符号）。</summary>
	internal static List<FormatInfoModel> SplitRow(string formula)
	{
		List<FormatInfoModel> formats = new List<FormatInfoModel>();
		if (string.IsNullOrEmpty(formula))
		{
			return formats;
		}
		StringBuilder buffer = new StringBuilder();
		int i = 0;
		while (i < formula.Length)
		{
			char c = formula[i];
			if (c == '<')
			{
				int end = formula.IndexOf('>', i);
				if (end > i && IsPlaceholder(formula.Substring(i, end - i + 1)))
				{
					FlushText(formats, buffer);
					formats.Add(new FormatInfoModel
					{
						TextInfoType = 0,
						TempValue = formula.Substring(i, end - i + 1)
					});
					i = end + 1;
					continue;
				}
			}
			if (c == '{')
			{
				int close = formula.IndexOf('}', i);
				if (close > i)
				{
					int bracket = formula.IndexOf('[', close);
					int bracketEnd = bracket > 0 ? formula.IndexOf(']', bracket) : -1;
					FlushText(formats, buffer);
					formats.Add(new FormatInfoModel
					{
						TextInfoType = 3,
						TempValue = bracketEnd > bracket ? formula.Substring(i, bracketEnd - i + 1) : formula.Substring(i, close - i + 1),
						PairInfo = BuildPairInfo(formula.Substring(i, close - i + 1))
					});
					i = bracketEnd > bracket ? bracketEnd + 1 : close + 1;
					continue;
				}
			}
			if (c == '\r' || c == '\n')
			{
				FlushText(formats, buffer);
				if (c == '\r' && i + 1 < formula.Length && formula[i + 1] == '\n')
				{
					formats.Add(new FormatInfoModel { TextInfoType = 2, TempValue = "\r\n" });
					i += 2;
				}
				else
				{
					formats.Add(new FormatInfoModel { TextInfoType = 2, TempValue = c.ToString() });
					i++;
				}
				continue;
			}
			buffer.Append(c);
			i++;
		}
		FlushText(formats, buffer);
		return formats;
	}

	private static void FlushText(List<FormatInfoModel> formats, StringBuilder buffer)
	{
		if (buffer.Length == 0)
		{
			return;
		}
		formats.Add(new FormatInfoModel { TextInfoType = 1, TempValue = buffer.ToString() });
		buffer.Clear();
	}

	private static bool IsPlaceholder(string text)
	{
		return text.Length > 1
			&& (text.StartsWith("<int:var", StringComparison.Ordinal)
				|| text.StartsWith("<float:var", StringComparison.Ordinal)
				|| text.StartsWith("<string:var", StringComparison.Ordinal));
	}

	/// <summary>原厂 ArrayData.ToString 格式：内分隔符；数组下标；序号`占位符，…（FormatModuleControl/ArrayData.cs）。</summary>
	private static string BuildPairInfo(string body)
	{
		string[] items = body.Trim('{', '}').Split(';');
		StringBuilder builder = new StringBuilder();
		builder.Append(";；");
		builder.Append("*；");
		for (int i = 0; i < items.Length; i++)
		{
			builder.Append(i.ToString(CultureInfo.InvariantCulture));
			builder.Append('`');
			builder.Append(items[i]);
			if (i != items.Length - 1)
			{
				builder.Append('，');
			}
		}
		return builder.ToString();
	}

	private static string JoinTokens(List<FormatInfoModel> formats)
	{
		if (formats == null)
		{
			return string.Empty;
		}
		StringBuilder builder = new StringBuilder();
		foreach (FormatInfoModel format in formats)
		{
			builder.Append(format.TempValue ?? string.Empty);
		}
		return builder.ToString();
	}

	private static IEnumerable<string> SplitPlainText(string text)
	{
		List<string> lines = new List<string>();
		StringBuilder buffer = new StringBuilder();
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (c == '\r' || c == '\n')
			{
				lines.Add(buffer.ToString());
				buffer.Clear();
				if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
				{
					i++;
				}
				continue;
			}
			buffer.Append(c);
		}
		lines.Add(buffer.ToString());
		return lines.FindAll(line => line.Length > 0);
	}

	private void AddRow()
	{
		FormatRowItem row = new FormatRowItem();
		row.SetParentNode(this);
		FormatRows.Add(row);
		SetParamUnit();
	}

	internal void RemoveRow(FormatRowItem row)
	{
		if (row != null && FormatRows.Remove(row))
		{
			SetParamUnit();
		}
	}
}

/// <summary>格式化一行数据（显示用：规则文本 + 删除/提交命令）。</summary>
public class FormatRowItem : BaseNode, INotifyPropertyChanged
{
	private string _formula = string.Empty;

	private DelegateCommand _deleteCommand;

	private DelegateCommand _commitCommand;

	public string Formula
	{
		get => _formula;
		set
		{
			if (_formula != value)
			{
				_formula = value;
				OnPropertyChanged("Formula");
			}
		}
	}

	public ICommand DeleteCommand => _deleteCommand ?? (_deleteCommand = new DelegateCommand(Delete));

	public ICommand CommitCommand => _commitCommand ?? (_commitCommand = new DelegateCommand(Commit));

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string proName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(proName));
	}

	private void Delete()
	{
		(GetParentNode() as Format)?.RemoveRow(this);
	}

	private void Commit()
	{
		(GetParentNode() as Format)?.SetParamUnit();
	}
}

/// <summary>落库 JSON 模型：与原厂 FormatData 字段同名同序（Format.cs:760 DeSerializationFromJson&lt;FormatData&gt;）。</summary>
public class FormatDataModel
{
	public string DelimDelimiter { get; set; }

	public string ArrayDelimiter { get; set; }

	public List<FormatRowDataModel> Rows { get; set; }
}

public class FormatRowDataModel
{
	public int Index { get; set; }

	public List<FormatInfoModel> Formats { get; set; }
}

public class FormatInfoModel
{
	public int TextInfoType { get; set; }

	public string TempValue { get; set; }

	public string PairInfo { get; set; }
}
