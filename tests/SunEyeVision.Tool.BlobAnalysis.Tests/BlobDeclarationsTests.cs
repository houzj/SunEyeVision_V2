using SunEyeVision.Tool.BlobAnalysis.Runtime;
using Xunit;

namespace SunEyeVision.Tool.BlobAnalysis.Tests;

/// <summary>设置属性名即原厂控件名：完整 XML 随工具发布后必须能解析、展开并编译成参数页契约。</summary>
public sealed class BlobDeclarationsTests
{
    [Fact]
    public void Every_settings_property_maps_to_a_compiled_control()
    {
        var controls = BlobDeclarations.Page.Schema.Inputs.Select(port => port.Id).ToHashSet(StringComparer.Ordinal);
        var missing = typeof(BlobSettings).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
            .Where(property => !property.GetCustomAttributes(true).Any(attribute => attribute.GetType().Name == "BlobNonFieldAttribute"))
            .Select(property => property.Name)
            .Where(name => !controls.Contains(name))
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

    [Fact]
    public void Declared_display_names_resolve_to_text_instead_of_language_keys()
    {
        var page = BlobDeclarations.Page;

        // 原厂 DisplayName 是语言键（RunParam_*），未解析时参数页会直接露出内部键。
        Assert.DoesNotContain(page.Presentation.Fields,
            field => field.DisplayName.StartsWith("RunParam_", StringComparison.Ordinal));
        Assert.DoesNotContain(page.Presentation.Fields,
            field => field.ChoiceLabels.Values.Any(label => label.StartsWith("RunParam_", StringComparison.Ordinal)));

        foreach (var id in new[] { "ThresholdType", "Polarity", "LowThreshold", "HightThreshold", "MinArea" })
        {
            var field = page.Presentation.Fields.Single(item => item.FieldId == id);
            Assert.False(string.IsNullOrWhiteSpace(field.DisplayName));
            Assert.NotEqual(id, field.DisplayName);
        }
    }
}
