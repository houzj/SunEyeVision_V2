using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Manifest;
using SunEyeVision.Plugin.Runtime;
using Xunit;

namespace SunEyeVision.Tools.LogicData.Tests;

/// <summary>
/// 历史记录文本：原厂 datarecord 的标量记录与 ArrayMatch 逐实例记录
/// （Object.cs:1051-1087、ModuleDisplayDecorator.cs:781-820）。
/// </summary>
public sealed class ResultHistoryTests
{
    private sealed class Output(IReadOnlyDictionary<string, object?> values) : IToolOutput
    {
        public IReadOnlyDictionary<string, object?> ToValues() => values;
    }

    private sealed class Release : IDisposable
    {
        public void Dispose() { }
    }

    [Fact]
    public void Array_match_records_expand_one_line_per_instance_and_replace_the_id_placeholder()
    {
        var point = TypeRef.RecordOf("test.point", new[]
        {
            new Port("x", DataType.Number), new Port("y", DataType.Number)
        });
        var box = TypeRef.RecordOf("test.box", new[] { new Port("center", point) });
        var row = TypeRef.RecordOf("test.row", new[]
        {
            new Port("score", DataType.Number), new Port("box", box)
        });
        var rows = TypeRef.SequenceOf(row);
        var schema = new ToolSchema(Array.Empty<Port>(), new[] { new Port("rows", rows) },
            rowRecords: new[]
            {
                new ToolResultRowRecord("R{ID}:Score{0} Center({1})", "rows", new[] { "score", "box/center/x" })
            });
        RecordValue Row(double score, double centerX) => new(row, new Dictionary<string, object?>
        {
            ["score"] = score,
            ["box"] = new RecordValue(box, new Dictionary<string, object?>
            {
                ["center"] = new RecordValue(point, new Dictionary<string, object?> { ["x"] = centerX, ["y"] = 2d })
            })
        });
        var sequence = new SequenceValue(rows, new object?[] { Row(0.5d, 1d), Row(0.25d, 3d) });

        var owner = new ToolExecutionOwner();
        var identity = owner.Begin("history-node", Guid.NewGuid(), "result-history-test");
        using var snapshot = DeclaredOutputSnapshot.Capture(schema, 0, identity, "history-node",
            new ToolOutcome(true, new Output(new Dictionary<string, object?> { ["rows"] = sequence }),
                BusinessJudgment.NotEvaluated, Array.Empty<Diagnostic>()),
            new Release(), 0);

        // 原厂 {ID} 是实例序号，从 0 起（Feature.cs:192 + FeatureBase.cs:696）。
        Assert.Equal(new[] { "R0:Score0.5 Center(1)", "R1:Score0.25 Center(3)" }, snapshot.ResultRecords);
    }

    [Fact]
    public void Scalar_record_and_row_records_share_the_history_in_declaration_order()
    {
        var row = TypeRef.RecordOf("test.row", new[] { new Port("id", DataType.Integer) });
        var rows = TypeRef.SequenceOf(row);
        var schema = new ToolSchema(Array.Empty<Port>(),
            new[] { new Port("count", DataType.Integer), new Port("rows", rows) },
            resultRecords: new[] { new ToolResultRecord("Count:{0}", new[] { "count" }) },
            rowRecords: new[] { new ToolResultRowRecord("Row{ID}:{0}", "rows", new[] { "id" }) });
        var sequence = new SequenceValue(rows, new object?[]
        {
            new RecordValue(row, new Dictionary<string, object?> { ["id"] = 7L })
        });

        var owner = new ToolExecutionOwner();
        var identity = owner.Begin("history-node", Guid.NewGuid(), "result-history-test");
        using var snapshot = DeclaredOutputSnapshot.Capture(schema, 0, identity, "history-node",
            new ToolOutcome(true, new Output(new Dictionary<string, object?>
                {
                    ["count"] = 7L, ["rows"] = sequence
                }), BusinessJudgment.NotEvaluated, Array.Empty<Diagnostic>()),
            new Release(), 0);

        Assert.Equal(new[] { "Count:7", "Row0:7" }, snapshot.ResultRecords);
    }
}
