using SunEyeVision.Plugin.Contracts.ParameterDeclarations;
using Xunit;

namespace SunEyeVision.UI.Tests.ParameterDeclarations;

/// <summary>
/// 触发器引擎的行为验证，基线来自 Blob 声明的真实规则：
/// ThresholdType 的 6 个取值分别显示 Polarity / LowThreshold / HightThreshold /
/// ThresholdRangArea / Softness / SoftLeftRatio / SoftRightRatio / SoftLowRatio / SoftHighRatio。
/// 依据 NameValueItem.cs:652-690 的两阶段结算（先回滚、再应用）。
/// </summary>
[Trait("Scope", "Framework")]
public sealed class ParameterTriggerEngineTests
{
    // 注意：合并运行时 AppContext.BaseDirectory 会指向产品 Release 目录，
    // 夹具必须按测试程序集位置定位，不能依赖进程基础目录。
    private static string Asset(string name)
        => System.IO.Path.Combine(
            System.IO.Path.GetDirectoryName(typeof(ParameterDeclarationTests).Assembly.Location)!,
            "ParameterDeclarations", "Assets", name);

    private static ParameterTriggerEngine CreateEngine()
    {
        var file = ParameterDeclarationParser.ParseFile(Asset("blob-analysis.parameter-tab.xml"));
        var groups = ParameterDeclarationParser.ParseGroupsFile(Asset("shared-groups.xml"));
        return ParameterTriggerEngine.Create(ParameterGroupLibrary.Expand(file, groups));
    }

    [Fact]
    public void Initial_visibility_comes_from_the_declaration()
    {
        var engine = CreateEngine();

        Assert.False(engine.IsVisible("Polarity"));
        Assert.False(engine.IsVisible("LowThreshold"));
        Assert.False(engine.IsVisible("HightThreshold"));
        Assert.False(engine.IsVisible("Softness"));
    }

    [Fact]
    public void Selecting_relative_soft_threshold_shows_its_six_rows()
    {
        var engine = CreateEngine();
        engine.SetValue("ThresholdType", "0x6");

        foreach (var field in new[] { "Polarity", "Softness", "SoftLeftRatio", "SoftRightRatio", "SoftLowRatio", "SoftHighRatio" })
            Assert.True(engine.IsVisible(field), field);
        Assert.False(engine.IsVisible("LowThreshold"));
    }

    [Fact]
    public void Switching_rules_reverts_rows_that_the_previous_rule_showed()
    {
        var engine = CreateEngine();
        engine.SetValue("ThresholdType", "0x6");
        Assert.True(engine.IsVisible("Softness"));

        // 切到双阈值：上一规则显示的软阈值行必须回滚，双阈值行显示。
        engine.SetValue("ThresholdType", "0x2");
        Assert.True(engine.IsVisible("Polarity"));
        Assert.True(engine.IsVisible("LowThreshold"));
        Assert.False(engine.IsVisible("Softness"));
        Assert.False(engine.IsVisible("SoftLeftRatio"));
        Assert.False(engine.IsVisible("SoftHighRatio"));
    }

    [Fact]
    public void Reverting_restores_the_declared_initial_visibility()
    {
        var engine = CreateEngine();
        engine.SetValue("ThresholdType", "0x2");
        Assert.True(engine.IsVisible("LowThreshold"));

        engine.SetValue("ThresholdType", "0x1");
        Assert.True(engine.IsVisible("Polarity"));
        Assert.False(engine.IsVisible("LowThreshold"));
    }

    [Fact]
    public void Operations_outside_visibility_are_recorded_not_executed()
    {
        var engine = CreateEngine();

        // 位置修正组用 SetValueNullOperaion 清空取值；本引擎只登记，不静默执行。
        Assert.Contains("SetValueNullOperaion", engine.UnsupportedOperations);
    }
}
