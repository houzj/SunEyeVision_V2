using System;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 列表项两段的排列顺序。各 <c>AddList_*</c> 控件的 ParseValue 口径不同，命令进列表时要按同一口径排队。
/// </summary>
public enum AddListEntryOrder
{
	/// <summary><c>&lt;Hash&gt;_&lt;模板名&gt;</c>：<c>AddList_EdgeInspGroup.ParseValue</c> 按首段 Hash、次段模板名解析。</summary>
	HashFirst = 0,

	/// <summary><c>&lt;序号&gt;_&lt;Hash&gt;</c>：<c>AddList_ImageStitch.ParseValue</c> 按首段序号、次段 Hash 解析。</summary>
	ValueFirst = 1
}

/// <summary>
/// 参数页列表控件（<c>AddList_*</c>）的 Add:/Delete: 命令 → 规范列表值。
///
/// 原厂由服务端消费二进制命令并把列表回写到字符串参数（控件 <c>SetParamUnit</c> 写 <c>IUserBytesData</c>、
/// <c>GetParamUnit</c> 读 <c>IUserStringData</c>，键相同；证据
/// <c>legacy/docs/07-工具逆向/decompiled/Managed/Apps.XmlParser.Project/Apps.XmlParser.ParamTab/AddList_ImageStitch.cs:254、:301</c>）。
/// 本产品参数存储把两张表分开（<c>SevEngineWorld.Parameters</c> / <c>BinaryParameters</c>），
/// 没有服务端解释命令，因此由控件自己把命令归一到字符串表，保证「多条 Add/Delete 都生效」。
///
/// 命令格式取自控件：<c>Add:&lt;Hash&gt;_&lt;模板名&gt;</c>（AddList_EdgeInspGroup.cs:150）、
/// <c>Delete:&lt;Hash&gt;</c>（SubData_EdgeInspGroup.cs:55）。
/// </summary>
public static class AddListCommandValue
{
	public const string AddPrefix = "Add:";

	public const string DeletePrefix = "Delete:";

	/// <summary>
	/// 把一条命令应用到当前列表值，返回新列表值（空格分隔）。
	/// 非命令值按规范列表整体替换（模块侧 ImportModel 会直接写完整列表）。
	/// </summary>
	/// <param name="currentValue">当前列表值（可为空）。</param>
	/// <param name="command">控件发出的命令。</param>
	/// <param name="order">列表项两段顺序，由控件按其 ParseValue 口径指定。</param>
	/// <param name="addPayloadValuePrefix">Add 载荷里序号前的固定段（图像拼接为模板名 ImageRoi），无则 null。</param>
	public static string Apply(string currentValue, string command, AddListEntryOrder order,
		string addPayloadValuePrefix = null)
	{
		List<string> entries = SplitEntries(currentValue);
		if (string.IsNullOrEmpty(command))
		{
			return string.Join(" ", entries);
		}
		if (command.StartsWith(AddPrefix, StringComparison.Ordinal))
		{
			if (!TryParseAddPayload(command.Substring(AddPrefix.Length), order, addPayloadValuePrefix,
				out string hashCode, out string value))
			{
				return string.Join(" ", entries);
			}
			string entry = Format(order, hashCode, value);
			if (!entries.Contains(entry))
			{
				entries.Add(entry);
			}
			return string.Join(" ", entries);
		}
		if (command.StartsWith(DeletePrefix, StringComparison.Ordinal))
		{
			string hashCode = command.Substring(DeletePrefix.Length);
			if (hashCode.Length == 0)
			{
				return string.Join(" ", entries);
			}
			entries.RemoveAll(entry => string.Equals(TryGetHash(entry, order), hashCode, StringComparison.Ordinal));
			return string.Join(" ", entries);
		}
		return string.Join(" ", SplitEntries(command));
	}

	/// <summary>按控件口径拼一个列表项。</summary>
	public static string Format(AddListEntryOrder order, string hashCode, string value)
	{
		return order == AddListEntryOrder.HashFirst ? hashCode + "_" + value : value + "_" + hashCode;
	}

	/// <summary>取列表项里的 Hash；格式不合法返回 null（该项不参与 Delete 匹配）。</summary>
	public static string TryGetHash(string entry, AddListEntryOrder order)
	{
		if (string.IsNullOrEmpty(entry))
		{
			return null;
		}
		int split = entry.IndexOf('_');
		if (split <= 0 || split >= entry.Length - 1)
		{
			return null;
		}
		return order == AddListEntryOrder.HashFirst ? entry.Substring(0, split) : entry.Substring(split + 1);
	}

	/// <summary>列表值按空格切成项（与控件 ParseValue 的 <c>Value.Split(' ')</c> 同口径）。</summary>
	public static List<string> SplitEntries(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return new List<string>();
		}
		return value.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
	}

	/// <summary>
	/// 拆 Add 载荷：首段恒为 Hash（控件写作 <c>Add:&lt;Hash&gt;_&lt;模板名+序号&gt;</c>），
	/// 次段按控制件的规范顺序取模板名或序号。
	/// </summary>
	private static bool TryParseAddPayload(string payload, AddListEntryOrder order, string valuePrefix,
		out string hashCode, out string value)
	{
		hashCode = null;
		value = null;
		int split = payload.IndexOf('_');
		if (split <= 0 || split >= payload.Length - 1)
		{
			return false;
		}
		hashCode = payload.Substring(0, split);
		value = payload.Substring(split + 1);
		if (order != AddListEntryOrder.ValueFirst)
		{
			return true;
		}
		if (!string.IsNullOrEmpty(valuePrefix))
		{
			if (!value.StartsWith(valuePrefix, StringComparison.Ordinal))
			{
				return false;
			}
			value = value.Substring(valuePrefix.Length);
		}
		// 没有序号的行不进规范列表：图像拼接的列表项形如「序号_Hash」，缺序号无法回读。
		return value.Length > 0;
	}
}
