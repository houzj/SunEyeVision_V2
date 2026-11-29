using System.Text.Json;
using SunEyeVision.Persistence;
using Xunit;

public sealed class SolutionFormatMigrationTests
{
    // 格式 5 → 6：引用绑定不再携带 OriginId / RebindingReason（绑定真值改由连接图派生）；
    // 变量绑定的 RebindingReason 属于生产绑定校验，不在本次迁移范围。
    private const string Version5 = """
    {"Id":"s","Name":"s","SchemaVersion":5,"Workflows":[{"Id":"f","Name":"f","Nodes":[{"Id":"n","Name":"n","ToolType":"tool",
    "Configuration":{"ToolId":"tool","Fields":{
      "image":{"Kind":"Reference","Reference":{"NodeId":"a","PortId":"output.image"},
        "Conversion":"Automatic","OriginId":"connection:abc","RebindingReason":"自动图像来源对应的连线已删除，请重新选择图像来源。"},
      "value":{"Kind":"Variable","Reference":{"Name":"v"},"Conversion":"Automatic","RebindingReason":"变量生产端已失效"}},
      "CurrentValues":{},"ParameterBindingOrder":[]}}],"Connections":[]}]}
    """;

    [Fact]
    public void Version5_reference_binding_loses_origin_and_reason_but_keeps_the_binding()
    {
        var upgraded = SolutionFormatPolicy.UpgradeToCurrent(Version5);
        using var document = JsonDocument.Parse(upgraded);
        Assert.Equal(SolutionFormatPolicy.Current, document.RootElement.GetProperty("SchemaVersion").GetInt32());

        var fields = document.RootElement.GetProperty("Workflows")[0].GetProperty("Nodes")[0]
            .GetProperty("Configuration").GetProperty("Fields");
        var reference = fields.GetProperty("image");
        Assert.Equal("Reference", reference.GetProperty("Kind").GetString());
        Assert.False(reference.TryGetProperty("OriginId", out _));
        // RebindingReason 属于变量生产端失效说明，迁移保留；只删 OriginId（连线 id 不再参与归属）。
        Assert.Equal("自动图像来源对应的连线已删除，请重新选择图像来源。", reference.GetProperty("RebindingReason").GetString());
        // 绑定本身（来源与转换方式）必须保留：迁移只删连线 id，不动语义。
        Assert.Equal("a", reference.GetProperty("Reference").GetProperty("NodeId").GetString());
        Assert.Equal("Automatic", reference.GetProperty("Conversion").GetString());

        // RebindingReason 仍属于全局变量生产端变化的失效说明，迁移不动它（引用与变量两类都保留）。
        Assert.Equal("变量生产端已失效", fields.GetProperty("value").GetProperty("RebindingReason").GetString());
    }

    [Fact]
    public void Upgrading_an_already_current_document_changes_nothing()
    {
        var upgraded = SolutionFormatPolicy.UpgradeToCurrent(Version5);
        Assert.Equal(upgraded, SolutionFormatPolicy.UpgradeToCurrent(upgraded));
        Assert.False(SolutionFormatPolicy.NeedsUpgrade(upgraded));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(9)]
    public void Versions_outside_the_readable_range_are_rejected(int version)
    {
        using var document = JsonDocument.Parse($"{{\"SchemaVersion\":{version}}}");
        Assert.Throws<JsonException>(() => SolutionFormatPolicy.ValidateReadable(document.RootElement));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    public void Readable_range_covers_the_migratable_version_and_current(int version)
    {
        using var document = JsonDocument.Parse($"{{\"SchemaVersion\":{version},\"GlobalVariables\":[]}}");
        SolutionFormatPolicy.ValidateReadable(document.RootElement);
    }
}
