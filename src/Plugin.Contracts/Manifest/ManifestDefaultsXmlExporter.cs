using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace SunEyeVision.Plugin.Contracts.Manifest;

/// <summary>
/// 导出原厂模块目录里的两份参数默认值声明（与 <see cref="ManifestXmlExporter"/> 配套）：
/// <list type="bullet">
/// <item><c>&lt;模块名&gt;.xml</c>：模块运行参数的默认值，形如
/// <c>ParamRoot/Categorys/Category[@Name='Base']/Items/&lt;类型&gt;[@Name]/CurValue</c>。</item>
/// <item><c>&lt;模块名&gt;Algorithm.xml</c>：算法参数的默认值，形如
/// <c>AlgorithmParamList/ParamItem/Name + DefaultValue</c>。</item>
/// </list>
/// 元素类型与键名取自工具清单里已声明的参数，不另行发明格式。
/// </summary>
public static class ManifestDefaultsXmlExporter
{
    /// <summary>导出 <c>&lt;模块名&gt;.xml</c>（模块运行参数默认值）。</summary>
    public static string ToModuleParamXml(ToolManifest manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);

        XElement items = new XElement("Items");
        foreach (ToolParameterDeclaration parameter in manifest.Parameters)
        {
            if (parameter.Abandon)
            {
                continue;
            }

            items.Add(new XElement(ToItemElementName(parameter),
                new XAttribute("Name", parameter.Id),
                new XElement("CurValue", FormatValue(parameter.DefaultValue))));
        }

        XDocument document = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("ParamRoot",
                new XElement("Categorys",
                    new XElement("Category",
                        new XAttribute("Name", "Base"),
                        items))));

        return Serialize(document);
    }

    /// <summary>导出 <c>&lt;模块名&gt;Algorithm.xml</c>（算法参数默认值）。</summary>
    public static string ToAlgorithmXml(ToolManifest manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);

        XElement list = new XElement("AlgorithmParamList");
        foreach (ToolParameterDeclaration parameter in manifest.Parameters)
        {
            if (parameter.Abandon)
            {
                continue;
            }

            list.Add(new XElement("ParamItem",
                new XElement("Name", parameter.Id),
                new XElement("DefaultValue", FormatValue(parameter.DefaultValue))));
        }

        XDocument document = new XDocument(new XDeclaration("1.0", "utf-8", null), list);
        return Serialize(document);
    }

    /// <summary>
    /// 按原厂模块目录形状一次写全声明：&lt;模块名&gt;.xml、&lt;模块名&gt;Algorithm.xml、
    /// &lt;模块名&gt;AlgorithmTab.xml、&lt;模块名&gt;Display.xml、ToolItemInfo.xml。
    /// 参数页与工具箱条目由本方法写入；不写 Display.xml（需 Items→OutputDisplayNode 转换，另行补）与 Librarys.Config（依赖清单需按工具依赖生成）。
    /// </summary>
    public static IReadOnlyList<string> WriteModuleDeclarationSet(ToolManifest manifest, string directory, string moduleName)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        ArgumentException.ThrowIfNullOrWhiteSpace(moduleName);

        Directory.CreateDirectory(directory);
        List<string> written = new List<string>();

        string modulePath = Path.Combine(directory, moduleName + ".xml");
        File.WriteAllText(modulePath, ToModuleParamXml(manifest), new UTF8Encoding(false));
        written.Add(modulePath);

        string algorithmPath = Path.Combine(directory, moduleName + "Algorithm.xml");
        File.WriteAllText(algorithmPath, ToAlgorithmXml(manifest), new UTF8Encoding(false));
        written.Add(algorithmPath);

        string tabPath = ManifestXmlExporter.WriteAlgorithmTabXml(manifest, directory, moduleName + "AlgorithmTab.xml");
        written.Add(tabPath);

        string toolItemPath = Path.Combine(directory, "ToolItemInfo.xml");
        File.WriteAllText(toolItemPath, ToToolItemInfoXml(manifest), new UTF8Encoding(false));
        written.Add(toolItemPath);

        return written;
    }

    /// <summary>工具箱条目：name / priority / displayType / toolTip（字段口径见原厂 ToolItemInfo.xml）。</summary>
    public static string ToToolItemInfoXml(ToolManifest manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);

        XDocument document = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("ToolBoxItemData",
                new XElement("name", manifest.Id),
                new XElement("priority", manifest.Order),
                new XElement("displayType", manifest.NodeDisplayType),
                new XElement("toolTip", manifest.Name),
                new XElement("helpUrl", string.Empty)));

        return Serialize(document);
    }

    /// <summary>把两份默认值声明写进模块目录，文件名按原厂约定（<c>&lt;模块名&gt;.xml</c> 与 <c>&lt;模块名&gt;Algorithm.xml</c>）。</summary>
    public static (string ModuleXml, string AlgorithmXml) WriteAll(ToolManifest manifest, string directory, string moduleName)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        ArgumentException.ThrowIfNullOrWhiteSpace(moduleName);

        Directory.CreateDirectory(directory);
        string modulePath = Path.Combine(directory, moduleName + ".xml");
        string algorithmPath = Path.Combine(directory, moduleName + "Algorithm.xml");
        File.WriteAllText(modulePath, ToModuleParamXml(manifest), new UTF8Encoding(false));
        File.WriteAllText(algorithmPath, ToAlgorithmXml(manifest), new UTF8Encoding(false));
        return (modulePath, algorithmPath);
    }

    private static string ToItemElementName(ToolParameterDeclaration parameter)
    {
        return parameter.Type?.Scalar switch
        {
            ScalarKind.Boolean => "Bool",
            ScalarKind.Int64 => "Int",
            ScalarKind.Float64 => "Float",
            ScalarKind.Text => "String",
            _ => "String",
        };
    }

    private static string FormatValue(object? value)
    {
        if (value is null)
        {
            return string.Empty;
        }

        if (value is bool flag)
        {
            return flag ? "true" : "false";
        }

        if (value is IFormattable formattable)
        {
            return formattable.ToString(null, CultureInfo.InvariantCulture);
        }

        return value.ToString() ?? string.Empty;
    }

    private static string Serialize(XDocument document)
    {
        using Utf8StringWriter writer = new Utf8StringWriter();
        document.Save(writer);
        return writer.ToString();
    }

    /// <summary>声明写 utf-8：<see cref="StringWriter"/> 默认报告 utf-16，否则序列化出的 XML 声明与实际编码不一致。</summary>
    private sealed class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
    }
}
