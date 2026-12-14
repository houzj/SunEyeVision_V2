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
/// 条件检测「判断条件」页（原厂 IfModuleDynamicIO，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/IfModuleControl/Apps.XmlParser.ParamTab/IfModuleDynamicIO.cs）。
///
/// 行 = 动态输入端口（条件名）+ 有效值范围 + 注释；整表写成参数 IFText =
/// "{条件名}:{下限}:{上限}:{注释};" 重复，UTF-8 补尾 0，空表写 "0"（IfDynamicIO.cs:304-339）。
/// 执行侧消费见 tools/SunEyeVision.Tool.IfModule/IfConditionLogic.cs。
/// 原厂还会为每行建 {条件名}Out / {条件名}Min / {条件名}Max 三个动态输出端口
/// （IfModuleDynamicIO.cs:125-141）；本平台执行引擎不消费这些结果端口，暂不创建（见报告“主线需补项”）。
/// </summary>
public class IfModuleDynamicIO : DynamicIOContainer<IfDynamicIO>
{
	private int _selectTypeIndex;

	private int _decimalDigits;

	private bool _isAllowSet = true;

	public IfModuleDynamicIO()
	{
	}

	public IfModuleDynamicIO(string name, IOwner dataSource)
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

	/// <summary>按 IFText 建立/回填条件行（端口不存在时按条件名补建动态输入）。</summary>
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
			foreach (IfDynamicIO item in ItemsA.OfType<IfDynamicIO>())
			{
				if (!parsed.TryGetValue(item.NameA, out string[] parts) || parts.Length < 4)
				{
					continue;
				}
				item.Min = parts[1];
				item.Max = parts[2];
				item.Remark = parts[3];
			}
			UpdateDisplayIndex();
		}
		finally
		{
			_isAllowSet = true;
		}
	}

	/// <summary>整表写回 IFText（空表写 "0" + 尾 0，与原厂一致）。</summary>
	public void WriteIfText()
	{
		if (!_isAllowSet || DataSource == null)
		{
			return;
		}
		StringBuilder builder = new StringBuilder();
		foreach (IfDynamicIO item in ItemsA.OfType<IfDynamicIO>().Where(p => p.CustomVisibleA))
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
		if (body.Length == 0 || body.Trim() == "0")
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
			if (parts.Length < 4)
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
		foreach (IfDynamicIO item in ItemsA.OfType<IfDynamicIO>().Where(p => p.CustomVisibleA))
		{
			index++;
			item.DisplayIndex = index.ToString(CultureInfo.InvariantCulture);
		}
	}

	private string GetParamName()
	{
		// 参数键固定为 IFText：控件名（BrigdgeSetter OperationParams="input" 传入的 "input"）
		// 不是参数名，原厂 IfModuleDynamicIO.GetParam 也直接读字面量 "IFText"。
		return "IFText";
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
