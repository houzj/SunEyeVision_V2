using SunEyeVision.Plugin.Wpf.Native.Common.Localization;
using Xunit;

namespace SunEyeVision.UI.Tests.Session;

/// <summary>
/// 结果区「帮助」页签：工具只声明帮助键，文案由平台语言包解析
/// （原厂 ModuleDisplayDecorator.cs:556-572 取 <c>&lt;ModuleTypeName&gt;_HELP</c>）。
/// </summary>
[Trait("Scope", "Framework")]
public sealed class ResultHelpContentTests
{
    [Fact]
    public void Blob_node_help_is_read_from_the_language_pack() => UiRuntime.Run(() =>
    {
        using var fixture = new DocumentUiFixture();
        var blob = fixture.Add("BlobAnalysis", 350, 240);

        fixture.Main.SelectedNode = blob;
        UiRuntime.Pump();

        var expected = AppLocalizationService.GetLang("IMVSBlobFindModu_HELP");
        Assert.NotNull(expected);
        Assert.Equal(expected, fixture.Main.ResultHelpContent);
        Assert.Contains("功能：", fixture.Main.ResultHelpContent);
    });

    [Fact]
    public void Tool_without_a_help_declaration_shows_no_tool_text() => UiRuntime.Run(() =>
    {
        using var fixture = new DocumentUiFixture();
        var source = fixture.Add();

        fixture.Main.SelectedNode = source;
        UiRuntime.Pump();

        Assert.Null(fixture.Main.ResultHelpContent);
    });
}
