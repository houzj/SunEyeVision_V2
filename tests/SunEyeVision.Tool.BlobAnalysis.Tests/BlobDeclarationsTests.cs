using SunEyeVision.Tool.BlobAnalysis.Runtime;
using Xunit;

namespace SunEyeVision.Tool.BlobAnalysis.Tests;

/// <summary>原厂完整 XML 随工具发布后，运行时必须能解析、展开并编译成参数页契约。</summary>
public sealed class BlobDeclarationsTests
{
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
