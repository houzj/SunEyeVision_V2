using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace SunEyeVision.Plugin.Contracts.Manifest;

/// <summary>
/// 声明导出器：把本方的强类型声明（<see cref="ToolManifest"/> / <see cref="OutputDisplayNode"/> 等）
/// 导出为原厂框架认识的文件格式，供迁移过来的框架件（<c>ParamTabControl</c>、<c>ModuleResultView</c>）直接消费。
///
/// 为什么要导出：原厂框架以 XML 声明为唯一输入（<c>Module(sp)/x64/&lt;模块&gt;/*.xml</c>），
/// 本方的声明是 C# 强类型。导出器把两者接起来，框架层保持零改动。
///
/// 当前覆盖：<c>Display.xml</c>（结果呈现）。其余三个（Algorithm / AlgorithmTab / Cs）按同样方式逐项补齐。
/// 字段取值口径与原厂样本（<c>ImageSourceModule/ImageSourceModuleDisplay.xml</c>）对齐：
/// <c>Object Name</c> ← DisplayName，<c>Object Type</c> ← image/datarecord，
/// <c>Features/Feature@Mapping</c> ← 字段 id，<c>IsDisplay</c> ← DisplayInResultPanel。
/// </summary>
public static class ManifestXmlExporter
{
    private const string OkColor = "#66ff00";
    private const string NgColor = "#ff0000";
    private const string HotColor = "#66ff00";

    /// <summary>
    /// 导出 <c>Display.xml</c>：一棵结果呈现树 → <c>ParamRoot/Categorys/Category[@Name='Display']/Items/Object</c>。
    /// </summary>
    public static string ToDisplayXml(IReadOnlyList<OutputDisplayNode> display)
    {
        ArgumentNullException.ThrowIfNull(display);

        var items = new XElement("Items");
        foreach (OutputDisplayNode node in display)
        {
            items.Add(ToDisplayObject(node));
        }

        XDocument document = new(
            new XDeclaration("1.0", "UTF-8", null),
            new XElement("ParamRoot",
                new XElement("Categorys",
                    new XElement("Category",
                        new XAttribute("Name", "Display"),
                        new XAttribute("okcolor", "#7cfc00"),
                        new XAttribute("ngcolor", NgColor),
                        items))));

        return document.ToString();
    }

    private static XElement ToDisplayObject(OutputDisplayNode node)
    {
        bool isImage = node.IsAuxiliaryImage || LooksLikeImage(node);
        var features = new XElement("Features");

        if (isImage)
        {
            // 原厂样本（ImageSourceModuleDisplay.xml）：image 对象把图像自身属性折叠为同一 Object 的多条 Feature，
            // 分别是 Image / Height / Width / PixelFormat，而不是子 Object。
            features.Add(new XElement("Feature",
                new XAttribute("Name", "Image"),
                new XAttribute("Mapping", node.FieldId),
                new XAttribute("Value", "{0}")));

            AddImageAttribute(features, node, "Height", "Height", "0");
            AddImageAttribute(features, node, "Width", "Width", "0");
            AddImageAttribute(features, node, "PixelFormat", "Format", "0");
        }
        else
        {
            features.Add(new XElement("Feature",
                new XAttribute("Name", "Content"),
                new XAttribute("Value", node.DisplayName + ":{0}"),
                new XAttribute("Mapping", node.FieldId)));
            features.Add(new XElement("Feature",
                new XAttribute("Name", "Num"),
                new XAttribute("Mapping", "NULL"),
                new XAttribute("Value", "1")));
        }

        var element = new XElement("Object",
            new XAttribute("Name", string.IsNullOrWhiteSpace(node.DisplayName) ? node.FieldId : node.DisplayName),
            new XAttribute("Type", isImage ? "image" : "datarecord"),
            new XAttribute("okcolor", OkColor),
            new XAttribute("ngcolor", NgColor),
            new XAttribute("hotcolor", HotColor),
            new XAttribute("opacity", "1"),
            new XAttribute("linetype", "1"),
            new XAttribute("linewidth", isImage ? "1" : "2"),
            new XAttribute("IsDisplay", node.DisplayInResultPanel ? "true" : "false"),
            features);

        // 未折叠进 Feature 的子节点（既不是宽/高/格式的）仍作为子 Object 输出。
        List<OutputDisplayNode> remaining = node.Children
            .Where(child => !IsImageAttribute(child))
            .ToList();
        if (remaining.Count > 0)
        {
            var children = new XElement("Objects");
            foreach (OutputDisplayNode child in remaining)
            {
                children.Add(ToDisplayObject(child));
            }

            element.Add(children);
        }

        return element;
    }

    /// <summary>图像对象的判定：有「宽/高/格式」类子字段，或以图像资源为字段类型。</summary>
    private static bool LooksLikeImage(OutputDisplayNode node)
    {
        return node.Children.Count > 0 && node.Children.Any(IsImageAttribute);
    }

    private static bool IsImageAttribute(OutputDisplayNode node)
    {
        return ChildNameMatches(node, "Width")
            || ChildNameMatches(node, "Height")
            || ChildNameMatches(node, "Format", "PixelFormat");
    }

    private static bool ChildNameMatches(OutputDisplayNode node, params string[] keys)
    {
        return keys.Any(key => node.FieldId.EndsWith(key, StringComparison.OrdinalIgnoreCase));
    }

    private static void AddImageAttribute(XElement features, OutputDisplayNode parent, string featureName, string idSuffix, string defaultValue)
    {
        OutputDisplayNode? child = parent.Children.FirstOrDefault(c =>
            c.FieldId.EndsWith(idSuffix, StringComparison.OrdinalIgnoreCase));
        features.Add(new XElement("Feature",
            new XAttribute("Name", featureName),
            new XAttribute("Mapping", child?.FieldId ?? featureName),
            new XAttribute("Value", defaultValue)));
    }

    /// <summary>
    /// 导出 <c>AlgorithmTab.xml</c>（参数页声明）：工具参数清单 → 原厂
    /// <c>AlgorithmTabRoot/Tabs/Tab/Categorys/Category/Items</c> 结构。
    /// 结构证据：原厂样本 <c>ImageSourceModule/ImageSourceModuleAlgorithmTab.xml</c>
    /// （宽高 420/500 对应窗口尺寸绑定 ParamsTabControlBase.xaml:37-44）。
    /// 条目元素名 = 行类名：解析器按元素名在 <c>SunEyeVision.SourceParameter.ParamTab</c>
    /// 命名空间反射实例化（AlgorithmTabRoot.cs:577-582 defaultNameSpace），词表以该命名空间
    /// 行类为准（Boolean/Enumeration/Float/Integer/String）；未知元素在
    /// <c>loadXml(path, ignoreUnknown: true)</c>（AlgorithmTabRoot.cs:662）下被跳过。
    /// 显隐规则导出为原厂 Triggers（原厂样本 AutoPlay/ImageSourceType 的
    /// VisibleOperation/HiddenOperation 结构）。
    /// </summary>
    public static string ToAlgorithmTabXml(ToolManifest manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);

        var itemsBySection = new Dictionary<string, List<XElement>>(StringComparer.Ordinal);
        foreach (ToolParameterDeclaration parameter in manifest.Parameters)
        {
            if (parameter.Abandon)
            {
                // 原厂 IsAbandon：参数保留在算法与方案里，参数页不渲染该行。
                continue;
            }

            var item = new XElement(ResolveItemTypeName(parameter),
                new XElement("Description", parameter.Label),
                new XElement("DisplayName", parameter.Label),
                new XElement("AccessMode", "RW"),
                new XElement("AlgorithmIndex", "0"),
                new XElement("CurValue", FormatValue(parameter.DefaultValue)),
                new XElement("DefaultValue", FormatValue(parameter.DefaultValue)));

            if (parameter.Choices.Count > 0)
            {
                var entries = new XElement("EnumEntrys");
                foreach (ToolChoice choice in parameter.Choices)
                {
                    entries.Add(new XElement("EnumEntry",
                        new XAttribute("Name", choice.Value),
                        new XElement("Description", choice.Label),
                        new XElement("DisplayName", choice.Label),
                        new XElement("IsImplemented", "0x1"),
                        new XElement("Value", choice.Value)));
                }

                item.Add(entries);
            }

            var triggers = ToVisibilityTriggers(manifest, parameter);
            if (triggers is not null)
            {
                item.Add(triggers);
            }

            if (!itemsBySection.TryGetValue(parameter.Section, out var list))
            {
                itemsBySection[parameter.Section] = list = new List<XElement>();
            }

            list.Add(item);
        }

        var tabs = new XElement("Tabs");
        foreach (var grouping in GroupSections(manifest, itemsBySection))
        {
            var categorys = new XElement("Categorys");
            foreach (var (sectionName, items) in grouping.Sections)
            {
                categorys.Add(new XElement("Category",
                    new XAttribute("Name", sectionName),
                    new XElement("Items", items)));
            }

            tabs.Add(new XElement("Tab", new XAttribute("Name", grouping.Page), categorys));
        }

        XDocument document = new(
            new XDeclaration("1.0", "UTF-8", null),
            new XElement("AlgorithmTabRoot",
                new XElement("ZHCustomTabHeight", "500"),
                new XElement("ZHCustomTabWidth", "420"),
                tabs));

        return document.ToString();
    }

    /// <summary>按 Sections 声明排列页/分组；未声明的分组挂到首个页或默认页名。</summary>
    private static List<(string Page, List<(string Section, List<XElement> Items)> Sections)> GroupSections(
        ToolManifest manifest, Dictionary<string, List<XElement>> itemsBySection)
    {
        var result = new List<(string Page, List<(string Section, List<XElement> Items)> Sections)>();
        var consumed = new HashSet<string>(StringComparer.Ordinal);
        foreach (ToolSectionDeclaration section in manifest.Sections)
        {
            if (!itemsBySection.TryGetValue(section.Section, out var items))
            {
                continue;
            }

            consumed.Add(section.Section);
            int pageIndex = result.FindIndex(entry => entry.Page == section.Page);
            if (pageIndex < 0)
            {
                result.Add((section.Page, new List<(string, List<XElement>)>()));
                pageIndex = result.Count - 1;
            }

            result[pageIndex].Sections.Add((section.Section, items));
        }

        List<(string, List<XElement>)>? defaultPageSections = null;
        foreach (var pair in itemsBySection)
        {
            if (consumed.Contains(pair.Key))
            {
                continue;
            }

            defaultPageSections ??= new List<(string, List<XElement>)>();
            defaultPageSections.Add((pair.Key, pair.Value));
        }

        if (defaultPageSections is not null)
        {
            result.Insert(0, ("Tab_Basic Params", defaultPageSections));
        }

        return result;
    }

    /// <summary>
    /// 显隐规则 → 原厂 Triggers：命中值 → VisibleOperation；源枚举的其余值 → HiddenOperation
    /// （与原厂样本 ImageSourceType/CurValue=1/2 的 Setter 结构一致）。
    /// </summary>
    private static XElement? ToVisibilityTriggers(ToolManifest manifest, ToolParameterDeclaration parameter)
    {
        var triggers = new XElement("Triggers");
        foreach (FieldVisibilityRule rule in manifest.Visibility)
        {
            if (!string.Equals(rule.SourceFieldId, parameter.Id, StringComparison.Ordinal))
            {
                continue;
            }

            foreach (string value in rule.Values)
            {
                triggers.Add(BuildTrigger(value, rule.TargetFieldIds, "VisibleOperation"));
            }

            foreach (ToolChoice choice in parameter.Choices.Where(c => !rule.Values.Contains(c.Value)))
            {
                triggers.Add(BuildTrigger(choice.Value, rule.TargetFieldIds, "HiddenOperation"));
            }
        }

        return triggers.HasElements ? triggers : null;
    }

    private static XElement BuildTrigger(string value, IReadOnlyList<string> targets, string operation)
    {
        var setters = new XElement("Setters");
        foreach (string target in targets)
        {
            setters.Add(new XElement("Setter",
                new XElement("TargetName", target),
                new XElement("OperationName", operation)));
        }

        return new XElement("Trigger",
            new XElement("Property", "CurValue"),
            new XElement("Value", value),
            setters);
    }

    /// <summary>条目元素名 = 行类名（词表见方法说明）。</summary>
    private static string ResolveItemTypeName(ToolParameterDeclaration parameter)
    {
        if (parameter.DisplayType is { } declared)
        {
            return declared switch
            {
                "Boolean" => "Boolean",
                "String" => "String",
                "Float" => "Float",
                "Integer" => "Integer",
                "Enumeration" => "Enumeration",
                _ => throw new NotSupportedException($"参数 {parameter.Id} 的行类型 {declared} 没有 AlgorithmTab 条目映射。"),
            };
        }

        return parameter.DefaultValue switch
        {
            bool => "Boolean",
            string => "String",
            int or long => "Integer",
            _ => parameter.Choices.Count > 0 ? "Enumeration" : "Float",
        };
    }

    private static string FormatValue(object? value)
    {
        return value switch
        {
            null => string.Empty,
            bool flag => flag ? "True" : "False",
            double number => number.ToString("R", CultureInfo.InvariantCulture),
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty,
        };
    }

    /// <summary>
    /// 把 <c>AlgorithmTab.xml</c> 写到文件（约定：随工具插件部署，声明目录为
    /// 插件目录下 <c>declarations\</c>，文件名 <c>&lt;工具Id&gt;AlgorithmTab.xml</c>，
    /// 对齐原厂 <c>&lt;模块目录&gt;/&lt;模块名&gt;AlgorithmTab.xml</c> 的 ModuleDir 约定）。
    /// </summary>
    public static string WriteAlgorithmTabXml(ToolManifest manifest, string directory, string fileName)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentNullException.ThrowIfNull(directory);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        System.IO.Directory.CreateDirectory(directory);
        string path = System.IO.Path.Combine(directory, fileName);
        System.IO.File.WriteAllText(path, ToAlgorithmTabXml(manifest), new UTF8Encoding(false));
        return path;
    }

    /// <summary>
    /// 把导出结果写到文件（调用方决定落盘位置；返回写入的完整路径）。
    /// </summary>
    public static string WriteDisplayXml(IReadOnlyList<OutputDisplayNode> display, string directory, string fileName)
    {
        ArgumentNullException.ThrowIfNull(directory);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        System.IO.Directory.CreateDirectory(directory);
        string path = System.IO.Path.Combine(directory, fileName);
        System.IO.File.WriteAllText(path, ToDisplayXml(display), new UTF8Encoding(false));
        return path;
    }
}
