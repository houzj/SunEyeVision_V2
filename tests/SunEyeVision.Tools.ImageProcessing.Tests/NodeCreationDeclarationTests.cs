using SunEyeVision.Application;
using SunEyeVision.Domain.Persistence;
using SunEyeVision.Domain.Workflows;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;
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

    /// <summary>
    /// 保存方案的字段身份校验（<c>Domain.Persistence.FrozenToolDeclarations:26-28</c>）对全量工具必须成立：
    /// 执行 / 设置 / 显示三份 Schema 的字段身份<b>并集</b>唯一。
    /// 历史缺陷形态：圆查找、直线查找把 ROI/Assist 端口同时写进执行契约与设置契约，节点能建、能跑，
    /// 唯独"保存方案"抛 <c>Combined input, settings and display field identities must be unique.</c>。
    /// 本用例按保存路径的同一构造逐工具冻结一次声明，等价于保存前的校验。
    /// </summary>
    [Fact]
    public void Every_tool_freezes_persistence_declarations_like_a_real_save()
    {
        var directory = ProductRuntimeTestHost.CreateRuntimeDirectory();
        var failures = new List<string>();
        foreach (var toolId in directory.ToolIds.OrderBy(id => id, StringComparer.Ordinal))
        {
            var definition = directory.TryCreateDefinition(toolId)
                ?? throw new InvalidOperationException("运行时目录缺少工具定义：" + toolId);
            var settings = definition as IToolSettingsFields
                ?? throw new InvalidOperationException("工具未声明正式设置字段：" + toolId);
            var manual = (definition as IToolManualReferenceSources)?.ManualReferenceSources
                ?? Array.Empty<ManualReferenceSource>();
            var execution = definition.Describe();
            var display = ResultDisplayFields.Schema(definition);
            try
            {
                // 与 Application.DocumentSessionManager.FreezeDeclarations 同一组参数、同一处校验。
                _ = new FrozenToolDeclarations(toolId, execution, settings.SettingsSchema,
                    display, ParameterReferenceRules.Freeze(definition),
                    ToolHostDeclarationRules.Capture(definition), manual,
                    (definition as IToolDisplaySettingsProvider)?.CreateDisplaySettings(),
                    settings.SettingsSchema.Inputs.Any(port => port.DefaultPresence == FieldDefaultPresence.UseDeclaredDefault)
                        ? settings.ReadSettings(definition.CreateSettings()) : null);
            }
            catch (Exception error)
            {
                // 诊断附上重复身份，便于直接定位是哪个端口写了两份。
                var duplicated = execution.Inputs.Concat(settings.SettingsSchema.Inputs).Concat(display.Inputs)
                    .GroupBy(port => port.Id, StringComparer.Ordinal).Where(group => group.Count() > 1)
                    .Select(group => group.Key).ToArray();
                failures.Add(toolId + " → " + error.GetType().Name + ": " + error.Message
                    + (duplicated.Length == 0 ? "" : "（重复：" + string.Join(",", duplicated) + "）"));
            }
        }
        Assert.True(failures.Count == 0, "以下工具无法冻结方案声明（保存会失败）：\n" + string.Join("\n", failures));
    }

    /// <summary>
    /// 守卫自检：字段身份空间的两种冲突必须被保存校验挡住，同一字段的两份声明必须被当作一个字段。
    /// </summary>
    [Fact]
    public void Save_guard_distinguishes_one_field_declared_twice_from_a_real_conflict()
    {
        var empty = new ToolSchema(Array.Empty<Port>(), Array.Empty<Port>());
        var parameter = new Port("proc.step", TypeRef.ScalarOf(ScalarKind.Text));
        FrozenToolDeclarations Freeze(ToolSchema execution, ToolSchema settings, ToolSchema display) =>
            new("Probe", execution, settings, display, new Dictionary<string, ParameterReferenceBehavior>(),
                new ToolHostDeclarationSnapshot(null, Array.Empty<ResourceFieldDeclaration>(), "probe"),
                Array.Empty<ManualReferenceSource>());

        // 原厂形态：参数在执行契约（可选副本）与设置契约各声明一次，是同一个字段，必须允许。
        _ = Freeze(new ToolSchema(new[] { parameter with { Required = false } }, Array.Empty<Port>()),
            new ToolSchema(new[] { parameter }, Array.Empty<Port>()), empty);

        // 显示字段按身份并入参数默认值，重名必须报错。
        var displayConflict = Assert.Throws<ArgumentException>(() =>
            Freeze(empty, new ToolSchema(new[] { parameter }, Array.Empty<Port>()),
                new ToolSchema(new[] { parameter }, Array.Empty<Port>())));
        Assert.Contains("显示字段不得与执行或参数身份重复", displayConflict.Message, StringComparison.Ordinal);

        // 同名不同类型是真实冲突（会写坏字段值），不能静默取其一。
        var typeConflict = Assert.Throws<ArgumentException>(() => Freeze(
            new ToolSchema(new[] { new Port("proc.step", TypeRef.ScalarOf(ScalarKind.Int64)) }, Array.Empty<Port>()),
            new ToolSchema(new[] { parameter }, Array.Empty<Port>()), empty));
        Assert.Contains("类型或存储精度不一致", typeConflict.Message, StringComparison.Ordinal);
    }
}
