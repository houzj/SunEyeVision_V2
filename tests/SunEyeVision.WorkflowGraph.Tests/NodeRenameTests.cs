using System;
using Xunit;

namespace SunEyeVision.WorkflowGraph.Tests;

/// <summary>
/// 节点改名规则按原件 <c>VmModuleBaseDecorator.cs:363-400</c>：禁用
/// <c>? ; . [ ] &lt; &gt; ( ) `</c> 十个字符（<c>Lang_ModuleNameErrorInclude</c>），空名拒绝，
/// 合法改名作为一次历史提交。
/// </summary>
public sealed class NodeRenameTests
{
    [Fact]
    public void Rename_rejects_the_characters_the_original_module_name_rejects()
    {
        using var fixture = new SessionGraphFixture();
        var node = fixture.Add();
        var before = fixture.Session.HistoryEntries.Count;

        foreach (var character in "?;.[]<>()`")
        {
            var edit = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
            var error = Assert.Throws<ArgumentException>(() => edit.RenameNode(node, $"名{character}称"));
            Assert.Contains(character.ToString(), error.Message);
        }

        Assert.Equal(node.DispName, fixture.Session.GetNodes(fixture.Root.Id).Single(candidate => candidate.Id == node.Id).DispName);
        Assert.Equal(before, fixture.Session.HistoryEntries.Count);
    }

    [Fact]
    public void Rename_commits_valid_name_as_one_undoable_step()
    {
        using var fixture = new SessionGraphFixture();
        var node = fixture.Add();
        var before = fixture.Session.HistoryEntries.Count;

        var edit = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        edit.RenameNode(node, " 检测区域 ");
        fixture.Session.CommitGraphEdit(edit, "重命名节点");
        Assert.Equal("检测区域", node.DispName);
        Assert.Equal(before + 1, fixture.Session.HistoryEntries.Count);

        Assert.True(fixture.Session.Undo());
        Assert.NotEqual("检测区域", node.DispName);
        Assert.True(fixture.Session.Redo());
        Assert.Equal("检测区域", node.DispName);
    }

    [Fact]
    public void Empty_or_unchanged_name_produces_no_history_entry()
    {
        using var fixture = new SessionGraphFixture();
        var node = fixture.Add();
        var before = fixture.Session.HistoryEntries.Count;

        var empty = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        Assert.Throws<ArgumentException>(() => empty.RenameNode(node, "   "));

        var unchanged = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        unchanged.RenameNode(node, node.DispName);
        Assert.Null(fixture.Session.CommitGraphEdit(unchanged, "重命名节点"));
        Assert.Equal(before, fixture.Session.HistoryEntries.Count);
    }
}
