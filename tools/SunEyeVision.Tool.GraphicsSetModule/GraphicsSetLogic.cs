using System;
using System.Collections.Generic;
using System.Text;

namespace SunEyeVision.Tool.GraphicsSetModule;

/// <summary>
/// 图形收集的一个图形描述（原厂 UpdateIOData 的一行）。
/// 证据：反编译 GraphicsSetModuleControl/Apps.XmlParser.ParamTab/GroupDisplayParamForGraphicsSet.cs:86-138
/// <c>SetIOInfoToModule</c>：
/// 单输出组合 -> <c>Type,leaf1/type,...,Status_x/int</c>；
/// 文本（多输出）-> <c>TEXT,feature1/type,...,Status_x/int</c>；
/// 多行用 ';' 连接；没有图形时写 <c>Clear</c>。
/// </summary>
internal sealed class GraphicsSetLeaf
{
	internal string Name;

	internal string ValueType;

	public override string ToString()
	{
		return Name + "/" + ValueType;
	}
}

internal sealed class GraphicsSetEntry
{
	/// <summary>端口类型：POINT/LINE/ROIBOX/ROIANNULUS/ELLIPSE/CIRCLE 或 TEXT。</summary>
	internal string PortType;

	internal readonly List<GraphicsSetLeaf> Leaves = new List<GraphicsSetLeaf>();

	/// <summary>状态端口名（Status_&lt;图形名&gt;）。</summary>
	internal string StatusName;

	internal bool IsText => string.Equals(PortType, "TEXT", StringComparison.Ordinal);
}

/// <summary>
/// 图形收集语义（原厂 Logic/GraphicsSetModule）。
/// 证据：用户手册 13.14.17「图形收集」——
/// 按订阅关系收集点/直线/矩形框/扇环形/文本/椭圆并叠加显示；
/// 图形订阅的目标状态为空或未订阅时直接输出订阅的区域。
/// 参数落库格式证据：反编译 GroupDisplayParamForGraphicsSet.SetIOInfoToModule（:86-138）
/// 与 native GraphicsSetModule.dll 的参数读取（CMyAlgorithmManager::GetParam, 0x18000b620，
/// 参数名 "UpdateIOData"）；模块加载时把保存的 IoDataName 项映射回同名参数
/// （0x18000bce0 LoadModuleData :0x1a-0x30，"IoDataName" -> "UpdateIOData"）。
/// </summary>
internal static class GraphicsSetLogic
{
	/// <summary>没有配置任何图形时原厂写入的哨兵值。</summary>
	internal const string ClearMarker = "Clear";

	/// <summary>
	/// 显示类型 -> 输出组合样式。
	/// 证据：GroupDisplayParamForGraphicsSet.cs:140-155 <c>GetCombinationType</c>。
	/// 返回 null 表示该类型不参与（LineAngle / coordinate）。
	/// </summary>
	internal static string GetCombinationStyle(string valueType)
	{
		switch (valueType)
		{
			case "rect":
				return "ROIBOX";
			case "line":
				return "LINE";
			case "text":
				return "TEXT";
			case "point":
				return "POINT";
			case "circle":
				return "CIRCLE";
			case "annularsector":
				return "ROIANNULUS";
			case "ellipse":
				return "ELLIPSE";
			case "LineAngle":
			case "coordinate":
				return null;
			default:
				throw new InvalidOperationException($"图形收集不支持的图形类型 \"{valueType}\"（point/line/rect/annularsector/text/ellipse）");
		}
	}

	/// <summary>解析 UpdateIOData；<c>Clear</c>/空串表示没有图形。</summary>
	internal static List<GraphicsSetEntry> Parse(string raw)
	{
		List<GraphicsSetEntry> entries = new List<GraphicsSetEntry>();
		if (string.IsNullOrWhiteSpace(raw) || string.Equals(raw.Trim(), ClearMarker, StringComparison.Ordinal))
		{
			return entries;
		}
		foreach (string row in raw.Split(';'))
		{
			if (string.IsNullOrWhiteSpace(row))
			{
				continue;
			}
			string[] tokens = row.Split(',');
			if (tokens.Length < 3)
			{
				throw new InvalidOperationException($"图形收集 IO 描述格式非法：\"{row}\"（至少 类型,参数/类型,状态/类型）");
			}
			GraphicsSetEntry entry = new GraphicsSetEntry { PortType = tokens[0].Trim() };
			if (string.IsNullOrEmpty(entry.PortType))
			{
				throw new InvalidOperationException($"图形收集 IO 描述缺少类型：\"{row}\"");
			}
			for (int i = 1; i < tokens.Length - 1; i++)
			{
				entry.Leaves.Add(ParseLeaf(tokens[i]));
			}
			GraphicsSetLeaf status = ParseLeaf(tokens[tokens.Length - 1]);
			if (!status.Name.StartsWith("Status_", StringComparison.Ordinal))
			{
				throw new InvalidOperationException($"图形收集 IO 描述末项应为 Status_&lt;图形名&gt;：\"{row}\"");
			}
			entry.StatusName = status.Name;
			entries.Add(entry);
		}
		return entries;
	}

	/// <summary>按原厂格式写回（Control 侧 SetIOInfoToModule 同形）。</summary>
	internal static string Serialize(IEnumerable<GraphicsSetEntry> entries)
	{
		StringBuilder builder = new StringBuilder();
		foreach (GraphicsSetEntry entry in entries)
		{
			if (builder.Length > 0)
			{
				builder.Append(';');
			}
			builder.Append(entry.PortType);
			foreach (GraphicsSetLeaf leaf in entry.Leaves)
			{
				builder.Append(',').Append(leaf.ToString());
			}
			builder.Append(',').Append(entry.StatusName).Append("/int");
		}
		return builder.Length == 0 ? ClearMarker : builder.ToString();
	}

	internal static GraphicsSetLeaf ParseLeaf(string token)
	{
		string text = token.Trim();
		int split = text.LastIndexOf('/');
		if (split <= 0 || split == text.Length - 1)
		{
			throw new InvalidOperationException($"图形收集 IO 描述项 \"{token}\" 不是 名称/类型");
		}
		return new GraphicsSetLeaf
		{
			Name = text.Substring(0, split),
			ValueType = text.Substring(split + 1)
		};
	}

	/// <summary>
	/// 端口名 = 模板名 + "_" + 图形无符号名（原厂 ChangeParamName，:157-174，
	/// 递归把组合与筛选器名都加 "_&lt;hashCode&gt;" 后缀；图形无符号名 = "%name%" 去掉百分号）。
	/// </summary>
	internal static string MakePortName(string templateName, string noSignName)
	{
		return templateName + "_" + noSignName;
	}

	/// <summary>去掉界面名两端的 '%'（DynamicSevIO.Name 的本地化包裹写法）。</summary>
	internal static string StripPercent(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		if (name.Length >= 2 && name[0] == '%' && name[name.Length - 1] == '%')
		{
			return name.Substring(1, name.Length - 2);
		}
		return name;
	}
}
