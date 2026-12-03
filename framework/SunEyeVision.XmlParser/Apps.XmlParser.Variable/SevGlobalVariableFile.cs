using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace SunEyeVision.XmlParser.Variable;

/// <summary>
/// 全局变量文件（<c>.gvar</c>）读写（原厂变量窗口的「导出/导入」）。
///
/// 结构来自原生模块装载器的元素引用取证（<c>GlobalVariableModule.dll</c>
/// <c>FUN_180030470</c> 的元素名集合：<c>Version / VarItem / Index / CommEnable / Combination /
/// GroupInfo / Remark / Value / LinkInfo(LinkItem, ModuleID, LinkCount) / SubIOInfo(SubCount, IOItem)</c>），
/// 变量名/类型/Guid 三个元素名沿用既有迁移结论（本轮未在原生字符串页复验）。
///
/// 文本 XML、元素文本式（不是属性式），节点顺序：
/// <c>Root/Version/MetaInfo(ModuleID)/GroupInfo/VarItem*</c>，
/// <c>VarItem</c> 内含 <c>Index/Name/Type/Value/Remark/GroupInfo/Guid/CommEnable/Combination/
/// LinkInfo(LinkCount)/SubIOInfo(SubCount)</c>，分组分隔符为垂直制表符（'\v'）。
///
/// 本产品不导入原厂文件里的模块引用关系与组合变量子 IO（变量表只保存名字-类型-值-分组-备注），
/// 遇到这类内容直接报错，不静默丢弃。
/// </summary>
public static class SevGlobalVariableFile
{
	/// <summary>文件扩展名（GlobalVariableDialog.xaml.cs:1591 <c>*.gvar|*.gvar</c>）。</summary>
	public const string FileExtension = ".gvar";

	private const string FormatVersion = "1";

	private const char GroupSeparator = '\v';

	/// <summary>写出 <c>.gvar</c>；文件已存在时覆盖。</summary>
	public static void Write(string filePath, uint moduleId,
		IEnumerable<(string Name, string Type, string Value, string Group, string Remark)> variables)
	{
		if (string.IsNullOrEmpty(filePath))
		{
			throw new ArgumentException("全局变量文件路径不能为空。", nameof(filePath));
		}
		if (variables == null)
		{
			throw new ArgumentNullException(nameof(variables));
		}
		List<(string Name, string Type, string Value, string Group, string Remark)> items = variables.ToList();
		XElement root = new XElement("Root",
			new XElement("Version", FormatVersion),
			new XElement("MetaInfo", new XElement("ModuleID", moduleId.ToString(CultureInfo.InvariantCulture))),
			new XElement("GroupInfo", string.Join(GroupSeparator, items
				.Select(item => item.Group)
				.Where(group => !string.IsNullOrEmpty(group))
				.Distinct(StringComparer.Ordinal))));
		int index = 0;
		foreach ((string Name, string Type, string Value, string Group, string Remark) item in items)
		{
			root.Add(new XElement("VarItem",
				new XElement("Index", index.ToString(CultureInfo.InvariantCulture)),
				new XElement("Name", item.Name ?? string.Empty),
				new XElement("Type", (item.Type ?? string.Empty).ToLowerInvariant()),
				new XElement("Value", item.Value ?? string.Empty),
				new XElement("Remark", item.Remark ?? string.Empty),
				new XElement("GroupInfo", item.Group ?? string.Empty),
				new XElement("Guid", Guid.NewGuid().ToString("D")),
				new XElement("CommEnable", "0"),
				new XElement("Combination", "0"),
				new XElement("LinkInfo", new XElement("LinkCount", "0")),
				new XElement("SubIOInfo", new XElement("SubCount", "0"))));
			index++;
		}
		string directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
		if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
		{
			Directory.CreateDirectory(directory);
		}
		XDocument document = new XDocument(new XDeclaration("1.0", "utf-8", null), root);
		using FileStream stream = File.Create(filePath);
		using StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		document.Save(writer);
	}

	/// <summary>读入 <c>.gvar</c>；结构或内容不符合本产品的变量模型时直接报错。</summary>
	public static List<(string Name, string Type, string Value, string Group, string Remark)> Read(string filePath)
	{
		if (string.IsNullOrEmpty(filePath))
		{
			throw new ArgumentException("全局变量文件路径不能为空。", nameof(filePath));
		}
		if (!File.Exists(filePath))
		{
			throw new FileNotFoundException("找不到全局变量文件。", filePath);
		}
		XDocument document = XDocument.Load(filePath);
		XElement root = document.Root;
		if (root == null || root.Name != "Root")
		{
			throw new InvalidDataException($"全局变量文件的根元素应为 Root，实际为 {root?.Name.ToString() ?? "(空)"}：{filePath}");
		}
		string version = root.Element("Version")?.Value;
		if (!string.Equals(version, FormatVersion, StringComparison.Ordinal))
		{
			throw new InvalidDataException($"全局变量文件版本不受支持（应为 {FormatVersion}，实际为 {version ?? "(空)"}）：{filePath}");
		}
		string moduleIdText = root.Element("MetaInfo")?.Element("ModuleID")?.Value;
		if (!string.IsNullOrEmpty(moduleIdText)
			&& !uint.TryParse(moduleIdText, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
		{
			throw new InvalidDataException($"全局变量文件的 ModuleID 不是整数：{moduleIdText}");
		}
		List<(string Name, string Type, string Value, string Group, string Remark)> result =
			new List<(string Name, string Type, string Value, string Group, string Remark)>();
		HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
		foreach (XElement element in root.Elements("VarItem"))
		{
			string name = element.Element("Name")?.Value ?? string.Empty;
			string type = element.Element("Type")?.Value ?? string.Empty;
			if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(type))
			{
				throw new InvalidDataException($"全局变量文件中存在缺少 Name 或 Type 的变量项：{filePath}");
			}
			if (!names.Add(name))
			{
				throw new InvalidDataException($"全局变量文件中变量名重复：{name}");
			}
			XElement valueElement = element.Element("Value");
			if (valueElement != null && valueElement.HasAttributes)
			{
				throw new InvalidDataException($"全局变量文件的 Value 带编码标记（{valueElement.Attributes().First().Name}），本产品不支持该编码：{name}");
			}
			if (ReadInt(element, "Combination") != 0)
			{
				throw new InvalidDataException($"全局变量 {name} 是组合变量，本产品尚未支持组合变量的导入。");
			}
			if (ReadInt(element.Element("SubIOInfo"), "SubCount") != 0)
			{
				throw new InvalidDataException($"全局变量 {name} 带有子 IO 描述，本产品尚未支持子 IO 变量的导入。");
			}
			if (ReadInt(element.Element("LinkInfo"), "LinkCount") != 0)
			{
				throw new InvalidDataException($"全局变量 {name} 带有模块引用信息，本产品不导入引用关系：{filePath}");
			}
			result.Add((
				name,
				type.ToLowerInvariant(),
				valueElement?.Value ?? string.Empty,
				element.Element("GroupInfo")?.Value ?? string.Empty,
				element.Element("Remark")?.Value ?? string.Empty));
		}
		return result;
	}

	private static int ReadInt(XElement parent, string name)
	{
		string text = parent?.Element(name)?.Value;
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			throw new InvalidDataException($"全局变量文件的 {name} 不是整数：{text}");
		}
		return value;
	}
}
