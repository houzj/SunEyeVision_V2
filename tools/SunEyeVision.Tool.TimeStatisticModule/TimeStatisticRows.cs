using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.Tool.TimeStatisticModule;

/// <summary>计时项一行：输出名 + 起始模块 ID + 结束模块 ID。</summary>
internal sealed class TimeStatisticRow
{
	internal string Name;

	internal int StartModuleId = -1;

	internal int EndModuleId = -1;
}

/// <summary>
/// 计时参数 TimeStatisticText 的读写。
/// 格式取证：反编译 TimeConfig.SetTimeParam（原厂 Logic/TimeStatisticModule Control）——
/// 每行 "%名称%:起始ID:结束ID;"，UTF-8 编码后补一个 0 字节（StringUtil.UTF8GetBytesPadZero）。
/// </summary>
internal static class TimeStatisticRows
{
	internal const string ParamKey = "TimeStatisticText";

	internal static List<TimeStatisticRow> Parse(byte[] raw)
	{
		List<TimeStatisticRow> rows = new List<TimeStatisticRow>();
		if (raw == null || raw.Length == 0)
		{
			return rows;
		}
		string text = Encoding.UTF8.GetString(raw);
		int zero = text.IndexOf('\0');
		if (zero >= 0)
		{
			text = text.Substring(0, zero);
		}
		foreach (string line in text.Split(';'))
		{
			if (line.Length == 0)
			{
				continue;
			}
			string[] parts = line.Split(':');
			if (parts.Length != 3)
			{
				continue;
			}
			TimeStatisticRow row = new TimeStatisticRow
			{
				Name = parts[0].Replace("%", string.Empty),
				StartModuleId = ParseId(parts[1]),
				EndModuleId = ParseId(parts[2])
			};
			if (row.Name.Length == 0)
			{
				continue;
			}
			rows.Add(row);
		}
		return rows;
	}

	internal static byte[] Serialize(IEnumerable<TimeStatisticRow> rows)
	{
		StringBuilder builder = new StringBuilder();
		foreach (TimeStatisticRow row in rows)
		{
			builder.Append('%');
			builder.Append(row.Name);
			builder.Append("%:");
			builder.Append(row.StartModuleId.ToString(CultureInfo.InvariantCulture));
			builder.Append(':');
			builder.Append(row.EndModuleId.ToString(CultureInfo.InvariantCulture));
			builder.Append(';');
		}
		byte[] bytes = Encoding.UTF8.GetBytes(builder.ToString());
		byte[] result = new byte[bytes.Length + 1];
		Buffer.BlockCopy(bytes, 0, result, 0, bytes.Length);
		return result;
	}

	private static int ParseId(string text)
	{
		if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			return value;
		}
		return -1;
	}
}
