using SunEyeVision.Tool.BlobAnalysis.Runtime;
using Xunit;

namespace SunEyeVision.Tool.BlobAnalysis.Tests;

/// <summary>原厂完整 XML 随工具发布后，运行时必须能解析、展开并编译成参数页契约。</summary>
public sealed class BlobDeclarationsTests
{
    [Fact]
    public void Every_settings_property_maps_to_a_compiled_control()
    {
        var controls = BlobDeclarations.Page.Schema.Inputs.Select(port => port.Id).ToHashSet(StringComparer.Ordinal);
        var definition = SunEyeVision.Tool.BlobAnalysis.Runtime.BlobParameterDefinition.Instance;
        var missing = typeof(BlobSettings).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
            .Where(property => !property.GetCustomAttributes(true).Any(attribute => attribute.GetType().Name == "BlobNonFieldAttribute"))
            .Select(property => property.Name)
            .Where(name => !controls.Contains(definition.ControlNameForSettings(name)))
            .ToArray();
        Assert.Empty(missing);
    }

    [Fact]
    public void Original_assets_compile_into_a_parameter_page()
    {
        var page = BlobDeclarations.Page;
        Assert.NotEmpty(page.Schema.Inputs);
        Assert.NotEmpty(page.Presentation.Fields);
        Assert.NotEmpty(page.BottomCommands);
        Assert.Contains(page.BottomCommands, command => command.TemplateKey == "ExecuteOnceBottomCommand");
    }
}
