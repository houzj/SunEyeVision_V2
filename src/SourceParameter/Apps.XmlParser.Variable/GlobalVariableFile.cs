using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace SunEyeVision.SourceParameter.Variable;

/// <summary>
/// 全局变量文件（<c>.gvar</c>）的读写。
/// </summary>
/// <remarks>
/// 格式来自原厂反编译取证（见 docs/collaboration/CURRENT_TASK.md 的「.gvar 格式反编译取证」）：
/// 文本 XML，根元素 <c>Root</c>，元素文本式（不是属性式），
/// 节点顺序为 Version / MetaInfo(ModuleID) / GroupInfo / VarItem*，
/// VarItem 内含 Index / Name / Type / Value / Remark / GroupInfo / Guid / CommEnable / Combination /
/// LinkInfo(LinkCount) / SubIOInfo(SubCount)；分组分隔符为垂直制表符。
/// </remarks>
public static class GlobalVariableFile
{
    public const string FileExtension = ".gvar";

    private const char GroupSeparator = '\v';

    /// <summary>写出 <c>.gvar</c>；文件已存在时覆盖。</summary>
    public static void Write(string filePath, uint moduleId,
        IEnumerable<(string Name, string Type, string Value, string Group, string Remark)> variables)
    {
        ArgumentException.ThrowIfNullOrEmpty(filePath);
        ArgumentNullException.ThrowIfNull(variables);

        var items = variables.ToList();
        var root = new XElement("Root",
            new XElement("Version", "1"),
            new XElement("MetaInfo", new XElement("ModuleID", moduleId.ToString(CultureInfo.InvariantCulture))),
            new XElement("GroupInfo", string.Join(GroupSeparator, items.Select(item => item.Group)
                .Where(group => !string.IsNullOrEmpty(group)).Distinct())));

        var index = 0;
        foreach (var item in items)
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

        var document = new XDocument(new XDeclaration("1.0", "utf-8", null), root);
        var directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
        document.Save(filePath);
    }

    /// <summary>读入 <c>.gvar</c>；结构不符合取证结论时直接报错，不做容错猜测。</summary>
    public static List<(string Name, string Type, string Value, string Group, string Remark)> Read(string filePath)
    {
        ArgumentException.ThrowIfNullOrEmpty(filePath);
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("找不到全局变量文件。", filePath);
        }

        var document = XDocument.Load(filePath);
        var root = document.Root ?? throw new InvalidDataException("全局变量文件缺少根元素。");
        if (root.Name != "Root")
        {
            throw new InvalidDataException($"全局变量文件的根元素应为 Root，实际为 {root.Name}。");
        }

        var result = new List<(string, string, string, string, string)>();
        foreach (var element in root.Elements("VarItem"))
        {
            result.Add((
                element.Element("Name")?.Value ?? string.Empty,
                element.Element("Type")?.Value ?? string.Empty,
                element.Element("Value")?.Value ?? string.Empty,
                element.Element("GroupInfo")?.Value ?? string.Empty,
                element.Element("Remark")?.Value ?? string.Empty));
        }
        return result;
    }
}
