using SunEyeVision.AppInterface;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 条件分支「判断条件」页（原厂 IfBranchModuleDynamicIO，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/IfBranchModuleControl/Apps.XmlParser.ParamTab/IfBranchModuleDynamicIO.cs）。
///
/// 行 = 动态输入端口（条件名）+ 有效值范围 + 判断 + 执行模块 ID；
/// 整表写成参数 IfBranchText = "{条件名}:{下限}:{上限}:{判断}:{执行模块ID};" 重复，UTF-8 补尾 0，空表写 "0"
/// （IfBranchDynamicIO.cs:194-230、IfBranchModuleDynamicIO.cs:138-193）。
/// 执行侧消费见 tools/SunEyeVision.Tool.IfBranchModule/IfBranchRuleLogic.cs。
/// 数字位数由 AlgorithmTab 的 DecimalDigits 传入（手册 13.14.2 说明同源机制）。
/// </summary>
public class IfBranchModuleDynamicIO : DynamicIOContainer<IfBranchDynamicIO>
{
	private int _selectTypeIndex;

	private int _decimalDigits;

	private bool _isAllowSet = true;

	public IfBranchModuleDynamicIO()
	{
	}

	public IfBranchModuleDynamicIO(string name, IOwner dataSource)
		: base(name, dataSource)
	{
	}

	public int SelectTypeIndex
	{
		get => _selectTypeIndex;
		set
		{
			if (_selectTypeIndex != value)
			{
				_selectTypeIndex = value;
				OnPropertyChanged("SelectTypeIndex");
			}
		}
	}

	public int DecimalDigits
	{
		get => _decimalDigits;
		set
		{
			if (_decimalDigits != value)
			{
				_decimalDigits = value;
				OnPropertyChanged("DecimalDigits");
			}
		}
	}

	public override string DefaultTypeName => _selectTypeIndex != 0 ? "float" : "int";

	public override string DefaultName => _selectTypeIndex != 0 ? "float" : "int";

	public override bool IsInitAdd => true;

	public List<string> RunModuleChoices
	{
		get
		{
			List<string> ids = new List<string>();
			SevModule module = DataSource;
			if (module == null)
			{
				return ids;
			}
			System.Collections.IList next = module.GetNextModules();
			if (next == null)
			{
				return ids;
			}
			foreach (object item in next)
			{
				if (item is SevModule nextModule)
				{
					ids.Add(nextModule.ID.ToString(CultureInfo.InvariantCulture));
				}
			}
			return ids;
		}
	}

	public override object AddIO(string name = null, string type = null, int index = -1)
	{
		object added = base.AddIO(name, type, index);
		if (added != null)
		{
			UpdateDisplayIndex();
		}
		return added;
	}

	public override void RemoveIO(object dymaicIO)
	{
		base.RemoveIO(dymaicIO);
		UpdateDisplayIndex();
	}

	public void InitSource(int decimalDigits)
	{
		DecimalDigits = decimalDigits;
		GetParam();
	}

	/// <summary>按 IfBranchText 建立/回填条件行（端口不存在时按条件名补建动态输入）。</summary>
	public void GetParam()
	{
		_isAllowSet = false;
		try
		{
			if (DataSource == null)
			{
				return;
			}
			Dictionary<string, string[]> parsed = ReadRows();
			foreach (KeyValuePair<string, string[]> row in parsed)
			{
				EnsureInputPort(row.Key);
			}
			foreach (IfBranchDynamicIO item in ItemsA.OfType<IfBranchDynamicIO>())
			{
				if (!parsed.TryGetValue(item.NameA, out string[] parts) || parts.Length < 5)
				{
					continue;
				}
				item.Min = parts[1];
				item.Max = parts[2];
				item.State = parts[3] == "2" ? IfBranchDynamicIO.StateNg : IfBranchDynamicIO.StateOk;
				item.RunModuleId = parts[4];
			}
			UpdateDisplayIndex();
		}
		finally
		{
			_isAllowSet = true;
		}
	}

	/// <summary>整表写回 IfBranchText（空表写 "0" + 尾 0，与原厂一致）。</summary>
	public void WriteIfBranchText()
	{
		if (!_isAllowSet || DataSource == null)
		{
			return;
		}
		StringBuilder builder = new StringBuilder();
		foreach (IfBranchDynamicIO item in ItemsA.OfType<IfBranchDynamicIO>().Where(p => p.CustomVisibleA))
		{
			builder.Append(item.ToParamSegment());
			builder.Append(';');
		}
		if (builder.Length == 0)
		{
			builder.Append('0');
		}
		((IUserBytesData)DataSource.Params)[GetParamName()] = ToBuffer(builder.ToString());
	}

	private Dictionary<string, string[]> ReadRows()
	{
		Dictionary<string, string[]> rows = new Dictionary<string, string[]>(StringComparer.Ordinal);
		string text = ReadText(DataSource, GetParamName());
		string body = text.TrimEnd('\0');
		if (body.Trim() == "0" || body.Length == 0)
		{
			return rows;
		}
		foreach (string segment in body.Split(';'))
		{
			if (segment.Length == 0)
			{
				continue;
			}
			string[] parts = segment.Split(':');
			if (parts.Length < 5)
			{
				continue;
			}
			rows[parts[0]] = parts;
		}
		return rows;
	}

	private void EnsureInputPort(string name)
	{
		if (string.IsNullOrEmpty(name) || DataSource == null)
		{
			return;
		}
		if (DataSource.Inputs.GetIO(name) != null)
		{
			return;
		}
		AddIOWithoutVerification(name, name.StartsWith("float", StringComparison.OrdinalIgnoreCase) ? "float" : "int");
	}

	private void UpdateDisplayIndex()
	{
		int index = 0;
		foreach (IfBranchDynamicIO item in ItemsA.OfType<IfBranchDynamicIO>().Where(p => p.CustomVisibleA))
		{
			index++;
			item.DisplayIndex = index.ToString(CultureInfo.InvariantCulture);
		}
	}

	private string GetParamName()
	{
		// 参数键固定为 IfBranchText：控件名（BrigdgeSetter OperationParams="input" 传入的 "input"）
		// 不是参数名，原厂 IfBranchModuleDynamicIO.GetParam 也直接读字面量 "IfBranchText"。
		return "IfBranchText";
	}

	private static string ReadText(SevModule module, string key)
	{
		if (module == null)
		{
			return string.Empty;
		}
		byte[] raw;
		try
		{
			raw = ((IUserBytesData)module.Params)[key];
		}
		catch (Exception)
		{
			return string.Empty;
		}
		if (raw == null || raw.Length == 0)
		{
			return string.Empty;
		}
		string text = Encoding.UTF8.GetString(raw);
		int zero = text.IndexOf('\0');
		return zero >= 0 ? text.Substring(0, zero) : text;
	}

	private static byte[] ToBuffer(string text)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		byte[] buffer = new byte[bytes.Length + 1];
		Buffer.BlockCopy(bytes, 0, buffer, 0, bytes.Length);
		return buffer;
	}
}
