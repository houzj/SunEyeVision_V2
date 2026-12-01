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
