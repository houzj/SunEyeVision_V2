using SunEyeVision.Application;
using SunEyeVision.Domain.Workflows;
using SunEyeVision.TestShared;
using Xunit;

namespace SunEyeVision.Tools.ImageProcessing.Tests;

/// <summary>
/// 拖放节点回归：产品载荷里每个已注册工具都必须能创建节点。
/// 参数端口与执行端口同名属正常（原厂 Algorithm.xml/AlgorithmTab.xml 两份声明），
/// 合并字段身份时必须去重；这里逐工具创建一次，任何重复键都会直接暴露工具 id。
/// </summary>
public sealed class NodeCreationDeclarationTests
{
    [Fact]
    public void Every_registered_tool_can_create_a_node_without_declaration_key_collisions()
    {
        var directory = ProductRuntimeTestHost.CreateRuntimeDirectory();
        using var session = DocumentSession.CreateNew(directory);
        var flow = session.GetWorkflows().Single();
        var failures = new List<string>();
        foreach (var toolId in directory.ToolIds.OrderBy(id => id, StringComparer.Ordinal))
        {
            try
            {
                var graph = session.PrepareGraphEdit(flow.Id);
                session.CreateNode(graph, toolId, new CanvasPoint(100, 100));
                // 拖放实际走的是“创建 + 提交”两步；提交时才把声明展开成节点字段。
                session.CommitGraphEdit(graph, "添加" + toolId);
            }
            catch (Exception error)
            {
                failures.Add(toolId + " → " + error.GetType().Name + ": " + error.Message);
            }
        }
        Assert.True(failures.Count == 0, "以下工具创建节点失败：\n" + string.Join("\n", failures));
    }

    /// <summary>
    /// 声明冲突扫描：参数、执行、显示三份 Schema 各自不得有重复端口 id，
    /// 且显示字段不得与参数字段同名（提交时会把显示默认值 Add 进参数默认值字典，
    /// 同名即抛 "An item with the same key has already been added"）。
    /// </summary>
    [Fact]
    public void Every_tool_declares_unique_field_identities_across_parameter_execution_and_display()
    {
        var directory = ProductRuntimeTestHost.CreateRuntimeDirectory();
        var failures = new List<string>();
        foreach (var toolId in directory.ToolIds.OrderBy(id => id, StringComparer.Ordinal))
        {
            var definition = directory.TryCreateDefinition(toolId)
                ?? throw new InvalidOperationException("运行时目录缺少工具定义：" + toolId);
            var parameterIds = (definition as SunEyeVision.Plugin.Contracts.IToolSettingsFields)?
                .SettingsSchema.Inputs.Select(port => port.Id).ToArray() ?? Array.Empty<string>();
            var executionIds = definition.Describe().Inputs.Select(port => port.Id).ToArray();
            var displayIds = SunEyeVision.Plugin.Contracts.Results.Presentation.ResultDisplayFields
                .Schema(definition).Inputs.Select(port => port.Id).ToArray();
            foreach (var (name, ids) in new[]
                     {
                         ("参数", parameterIds), ("执行", executionIds), ("显示", displayIds)
                     })
            {
                var duplicates = ids.GroupBy(id => id, StringComparer.Ordinal)
                    .Where(group => group.Count() > 1).Select(group => group.Key).ToArray();
                if (duplicates.Length != 0)
                    failures.Add($"{toolId} {name}声明重复：{string.Join(",", duplicates)}");
            }
            var collisions = displayIds.Intersect(parameterIds, StringComparer.Ordinal).ToArray();
            if (collisions.Length != 0)
                failures.Add($"{toolId} 显示字段与参数字段同名：{string.Join(",", collisions)}");
        }
        Assert.True(failures.Count == 0, "以下工具的声明存在冲突：\n" + string.Join("\n", failures));
    }
}
