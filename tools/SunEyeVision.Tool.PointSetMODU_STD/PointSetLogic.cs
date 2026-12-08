using System;
using System.Collections.Generic;
using System.Globalization;

namespace SunEyeVision.Tool.PointSetMODU_STD;

/// <summary>
/// 点集一行（原厂参数键 Data1..Data16）。
/// 证据：反编译 PointSetMODU_STDControl/Apps.XmlParser.ParamTab/PointSet.cs:409-446
/// <c>SetParamUnit</c>：参数值写成 <c>Name#PointN#0|1</c>
/// —— 第 1 段 = 显示名（= 参数键同名基线），第 2 段 = 输入组合端口名（Point1..Point16），
/// 第 3 段 = 该行是否参与输出（1 参与 / 0 不参与）。
/// 默认值证据：原厂 PointSetMODU_STDAlgorithm.xml ——
/// <c>Data1#Point1#1</c>（首点默认参与），<c>Data2#Point2#0</c>…<c>Data16#Point16#0</c>。
/// </summary>
internal sealed class PointSetEntry
{
	/// <summary>参数键（Data1..Data16）。</summary>
	internal string ParamName;

	/// <summary>显示名（参数第 1 段）。</summary>
	internal string Name;

	/// <summary>输入组合端口名（参数第 2 段，Point1..Point16）。</summary>
	internal string InputPort;

	/// <summary>是否参与输出（参数第 3 段 = 1）。</summary>
	internal bool Visible;

	/// <summary>显示序号（原厂 UserData[Name] 第 3 段，界面排序用）。</summary>
	internal int DisplayIndex;
}

/// <summary>
/// 点集语义（原厂 Logic/PointSetMODU_STD）。
/// 证据：用户手册 13.14.12「点集」——
/// 点输入：选择按点或者按坐标输入其他模块的点数据；
/// 循环使能：开启后，会将每次循环得到的点集添加到输出点集中；
/// 模块结果：点集（点X float / 点Y float）与模块状态。
/// 参数落库格式证据：反编译 PointSet.SetParamUnit / GetParamUnit（见 <see cref="PointSetEntry"/>）。
/// </summary>
internal static class PointSetLogic
{
	internal const int MaxPointCount = 16;

	/// <summary>
	/// 解析一行点集参数。格式 <c>Name#PointN#0|1</c>。
	/// 无法识别时抛 <see cref="InvalidOperationException"/>，不做静默猜测。
	/// </summary>
	internal static PointSetEntry ParseEntry(string paramName, string raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			throw new InvalidOperationException($"点集参数 {paramName} 为空（期望 Name#PointN#0|1）");
		}
		string[] parts = raw.Split('#');
		if (parts.Length < 3)
		{
			throw new InvalidOperationException($"点集参数 {paramName} 格式非法：\"{raw}\"（期望 Name#PointN#0|1）");
		}
		string flag = parts[2].Trim();
		if (flag != "0" && flag != "1")
		{
			throw new InvalidOperationException($"点集参数 {paramName} 第 3 段 \"{parts[2]}\" 不是 0/1");
		}
		PointSetEntry entry = new PointSetEntry
		{
			ParamName = paramName,
			Name = parts[0],
			InputPort = parts[1],
			Visible = flag == "1"
		};
		return entry;
	}

	/// <summary>
	/// 解析原厂 UserData 里的行状态 <c>"vis,isPoint,index"</c>（PointSet.cs:358-382）。
	/// index &gt; 0 表示该行启用；返回 false 表示这段 UserData 不可用（例如方案未保存该键）。
	/// </summary>
	internal static bool TryParseUserData(string text, out bool visible, out bool isPoint, out int displayIndex)
	{
		visible = false;
		isPoint = true;
		displayIndex = 0;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		string[] parts = text.Split(',');
		if (parts.Length < 3)
		{
			return false;
		}
		if (!int.TryParse(parts[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int index))
		{
			return false;
		}
		visible = index > 0 && parts[0].Trim() == "1";
		isPoint = parts[1].Trim() == "1";
		displayIndex = index;
		return true;
	}

	/// <summary>
	/// 按显示序号排序（未启用的行排在最后）。
	/// 序号相同（方案里没有 UserData 序号）时保持参数原始顺序，排序必须是稳定的：
	/// 点的输出顺序决定下游拟合结果，不能因为排序不稳定而抖动。
	/// </summary>
	internal static List<PointSetEntry> Order(IEnumerable<PointSetEntry> entries)
	{
		List<PointSetEntry> visible = new List<PointSetEntry>();
		List<PointSetEntry> hidden = new List<PointSetEntry>();
		foreach (PointSetEntry entry in entries)
		{
			(entry.Visible ? visible : hidden).Add(entry);
		}
		List<int> visiblePositions = new List<int>(visible.Count);
		for (int i = 0; i < visible.Count; i++)
		{
			visiblePositions.Add(i);
		}
		visiblePositions.Sort((left, right) =>
		{
			int byIndex = visible[left].DisplayIndex.CompareTo(visible[right].DisplayIndex);
			return byIndex != 0 ? byIndex : left.CompareTo(right);
		});
		List<PointSetEntry> result = new List<PointSetEntry>(visible.Count + hidden.Count);
		foreach (int position in visiblePositions)
		{
			result.Add(visible[position]);
		}
		result.AddRange(hidden);
		return result;
	}

	/// <summary>
	/// 循环累积判据（手册 13.14.12「循环使能」）。
	/// loopEnabled=false：每次执行都是一份新的点集，直接覆盖；
	/// loopEnabled=true ：把本次的点追加到已累积的点集；
	/// isNewRun=true  ：本轮流程第一次执行，清空上一轮的累积。
	/// </summary>
	internal static bool ShouldAppend(bool loopEnabled, bool isNewRun)
	{
		return loopEnabled && !isNewRun;
	}

	internal static bool TryToDouble(object raw, out double value)
	{
		value = 0.0;
		switch (raw)
		{
			case null:
				return false;
			case double doubleValue:
				value = doubleValue;
				return true;
			case float floatValue:
				value = floatValue;
				return true;
			case int intValue:
				value = intValue;
				return true;
			case long longValue:
				value = longValue;
				return true;
			case short shortValue:
				value = shortValue;
				return true;
			case string text:
				return double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
			default:
				return false;
		}
	}
}
