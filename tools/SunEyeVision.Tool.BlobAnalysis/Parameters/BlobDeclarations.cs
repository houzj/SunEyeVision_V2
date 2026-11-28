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
        return ParameterDeclarationCompiler.Compile(ParameterGroupLibrary.Expand(file, catalog), texts);
    }

    private static Stream Open(Assembly assembly, string name)
        => assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Blob 缺少声明资源：{name}");
}
