using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace SunEyeVision.Plugin.Contracts.Results;

/// <summary>原厂 Display.xml 的一个 <c>&lt;Feature&gt;</c>：显示属性名、映射的结果值名、默认值与逐行标志。</summary>
public sealed record DeclaredDisplayFeature(string Name, IReadOnlyList<string> Mapping, string? Value, bool ArrayMatch);

/// <summary>
/// 原厂 Display.xml 的一个 <c>&lt;Object&gt;</c>：显示对象名、类型（<c>image</c>/<c>rect</c>/<c>text</c>/<c>datarecord</c>/<c>datalist</c>…）与特性清单。
/// 原厂按这张表建图像下拉、图形层、文本标注、历史记录与结果表（<c>ModuleDisplayDecorator.cs:1120-1160</c>）。
/// </summary>
public sealed record DeclaredDisplayObject(string Name, string Type, IReadOnlyList<DeclaredDisplayFeature> Features)
{
    public DeclaredDisplayFeature? Feature(string name) => Features.FirstOrDefault(item => string.Equals(item.Name, name, StringComparison.Ordinal));
    public bool IsImage => string.Equals(Type, "image", StringComparison.Ordinal);
    public bool IsRecord => string.Equals(Type, "datarecord", StringComparison.Ordinal);
    public bool IsList => string.Equals(Type, "datalist", StringComparison.Ordinal);
}

/// <summary>
/// 原厂显示声明（<c>&lt;module&gt;Display.xml</c>）的解析结果。平台据此建显示对象与结果表，
/// 工具只发布原厂结果名对应的值；显示名、列名、模板都来自声明，工具不再另写一份。
/// </summary>
public sealed class ResultDisplayDeclaration
{
    private ResultDisplayDeclaration(IReadOnlyList<DeclaredDisplayObject> objects)
    {
        Objects = objects;
        ImageObjects = Array.AsReadOnly(objects.Where(item => item.IsImage).ToArray());
        Records = Array.AsReadOnly(objects.Where(item => item.IsRecord).ToArray());
        var columns = objects.Where(item => item.IsList)
            .Select(item => item.Feature("Colume"))
            .Where(feature => feature is not null)
            .SelectMany(feature => feature!.Value is { Length: > 0 } value
                ? value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                : Array.Empty<string>())
            .ToArray();
        Columns = Array.AsReadOnly(columns);
    }

    /// <summary>全部显示对象，保持声明顺序。</summary>
    public IReadOnlyList<DeclaredDisplayObject> Objects { get; }
    /// <summary>图像对象（原厂 <c>Object Type="image"</c>），结果区图像下拉按此顺序。</summary>
    public IReadOnlyList<DeclaredDisplayObject> ImageObjects { get; }
    /// <summary>历史记录对象（原厂 <c>Type="datarecord"</c>）。</summary>
    public IReadOnlyList<DeclaredDisplayObject> Records { get; }
    /// <summary>结果表列名（原厂 <c>datalist</c> 的 <c>Colume</c>），列名即结果值名。</summary>
    public IReadOnlyList<string> Columns { get; }

    public static ResultDisplayDeclaration Load(XElement? root)
    {
        if (root is null) throw new ArgumentNullException(nameof(root));
        var objects = new List<DeclaredDisplayObject>();
        foreach (var item in root.Descendants("Object"))
        {
            var name = (string?)item.Attribute("Name");
            var type = (string?)item.Attribute("Type");
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(type))
                throw new InvalidDataException("显示对象缺少 Name/Type：" + item);
            var features = new List<DeclaredDisplayFeature>();
            foreach (var feature in item.Elements("Features").Elements("Feature"))
            {
                var featureName = (string?)feature.Attribute("Name");
                if (string.IsNullOrWhiteSpace(featureName))
                    throw new InvalidDataException("显示对象 " + name + " 的特性缺少 Name。");
                var mapping = (string?)feature.Attribute("Mapping");
                var channels = string.IsNullOrWhiteSpace(mapping) || string.Equals(mapping, "NULL", StringComparison.Ordinal)
                    ? Array.Empty<string>()
                    : mapping.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                features.Add(new DeclaredDisplayFeature(featureName,
                    Array.AsReadOnly(channels),
                    (string?)feature.Attribute("Value"),
                    string.Equals((string?)feature.Attribute("ArrayMatch"), "true", StringComparison.OrdinalIgnoreCase)));
            }
            objects.Add(new DeclaredDisplayObject(name, type, Array.AsReadOnly(features.ToArray())));
        }
        if (objects.Count == 0) throw new InvalidDataException("显示声明里没有任何显示对象。");
        return new ResultDisplayDeclaration(Array.AsReadOnly(objects.ToArray()));
    }
}
