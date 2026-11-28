using System.Globalization;
using System.IO;
using System.Reflection;
using SunEyeVision.Plugin.Contracts.ParameterDeclarations;

namespace SunEyeVision.Tool.BlobAnalysis.Runtime;

/// <summary>
/// Blob 的原厂声明资产：AlgorithmTab 与 Group.xml 以嵌入资源随工具发布，
/// 运行时解析、展开、编译成参数页契约；不在代码里再造一份声明。
/// </summary>
public static class BlobDeclarations
{
    private static readonly Lazy<CompiledParameterPage> Compiled = new(Compile, LazyThreadSafetyMode.ExecutionAndPublication);

    public static CompiledParameterPage Page => Compiled.Value;

    private static CompiledParameterPage Compile()
    {
        var assembly = typeof(BlobDeclarations).Assembly;
        using var tab = Open(assembly, "BlobAnalysis.AlgorithmTab.xml");
        using var groups = Open(assembly, "BlobAnalysis.Group.xml");
        // 原厂 DisplayName 是语言键（如 RunParam_Threshold Mode），随工具发布声明用到的文案子集，
        // 参数页才能显示「阈值方式」而不是内部键。
        var culture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh" ? "zh-cn" : "en-us";
        using var language = Open(assembly, "BlobAnalysis.Language." + culture + ".xaml");
        var texts = ParameterLocalization.Parse(language, "BlobLanguage." + culture + ".xaml");
        var file = ParameterDeclarationParser.Parse(tab, "IMVSBlobFindModuAlgorithmTab.xml");
        var catalog = ParameterDeclarationParser.ParseGroups(groups, "Group.xml");
        var expanded = ParameterGroupLibrary.Expand(file, catalog);
        return ParameterDeclarationCompiler.Compile(expanded, texts, Defaults(expanded));
    }

    /// <summary>原厂把默认值写在每个控件的 DefaultValue/CurValue 上，编译器要求单独传入，从同一份声明收集。</summary>
    private static IReadOnlyDictionary<string,string?> Defaults(ParameterDeclarationFile file)
    {
        var values=new Dictionary<string,string?>(StringComparer.Ordinal);
        void Walk(IEnumerable<ParameterDeclarationElement> elements)
        {
            foreach(var element in elements)
                switch(element)
                {
                    case NumberDeclarationElement number: values[number.Name]=number.DefaultValue??number.CurValue; break;
                    case BooleanDeclarationElement boolean: values[boolean.Name]=boolean.DefaultValue??boolean.CurValue; break;
                    case EnumerationDeclarationElement enumeration: values[enumeration.Name]=enumeration.DefaultValue??enumeration.CurValue; break;
                    case SelectorDeclarationElement selector: values[selector.Name]=selector.DefaultValue??selector.CurValue; break;
                    case RangeDeclarationElement range: Walk(range.Bounds); break;
                    case CategoryDeclarationElement category: Walk(category.Elements); break;
                }
        }
        foreach(var tab in file.Tabs)
            foreach(var category in tab.Categories)
                Walk(category.Elements);
        return values;
    }

    private static Stream Open(Assembly assembly, string name)
        => assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Blob 缺少声明资源：{name}");
}
