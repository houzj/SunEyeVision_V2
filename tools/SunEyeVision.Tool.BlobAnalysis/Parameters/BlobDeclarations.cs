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
        var assembly=typeof(BlobDeclarations).Assembly;
        using var tab=Open(assembly,"BlobAnalysis.AlgorithmTab.xml");
        using var groups=Open(assembly,"BlobAnalysis.Group.xml");
        // 原厂 DisplayName 是语言键（如 RunParam_Threshold Mode）。语言包由平台加载
        // （HostShell/ExeEntry/VisionMaster/Program.cs:277），显示名走宿主注入的解析器，
        // 工具不再自带语言子集；无宿主时按声明原文返回，不吞成空文案。
        return ParameterPageCompiler.Compile(tab,"IMVSBlobFindModuAlgorithmTab.xml",
            groups,"Group.xml",ParameterLocalization.FromHost());
    }

    private static Stream Open(Assembly assembly, string name)
        => assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Blob 缺少声明资源：{name}");
}
