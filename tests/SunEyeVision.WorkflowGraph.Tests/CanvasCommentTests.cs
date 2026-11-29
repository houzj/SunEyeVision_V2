using System;
using System.Linq;
using SunEyeVision.Domain.Workflows;
using Xunit;

namespace SunEyeVision.WorkflowGraph.Tests;

/// <summary>
/// 画布批注走与节点相同的图编辑提交与历史：新增/移动/删除都可撤销重做。
/// 原件字段见 CommentBox.cs:291-303（Name/Text/Width/Height/ZIndex/OriginPoint）。
/// </summary>
public sealed class CanvasCommentTests
{
    [Fact]
    public void Comment_add_move_and_delete_are_undoable_and_redoable()
    {
        using var fixture = new SessionGraphFixture();
        fixture.Add();

        var add = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        add.AddComment("note-1", "检查这个区域", 10, 20, 180, 60);
        fixture.Session.CommitGraphEdit(add, "添加批注");
        var created = Assert.Single(Comments(fixture));
        Assert.Equal("note-1", created.Name);
        Assert.Equal("检查这个区域", created.Text);
        Assert.Equal(180, created.Width);
        Assert.Equal(60, created.Height);

        var move = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        move.MoveComment("note-1", 50, 60);
        fixture.Session.CommitGraphEdit(move, "移动批注");
        Assert.Equal(50, Assert.Single(Comments(fixture)).X);

        Assert.True(fixture.Session.Undo());
        Assert.Equal(10, Assert.Single(Comments(fixture)).X);
        Assert.True(fixture.Session.Undo());
        Assert.Empty(Comments(fixture));
        Assert.True(fixture.Session.Redo());
        Assert.Equal(10, Assert.Single(Comments(fixture)).X);

        var edit = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        edit.SetCommentText("note-1", "改过的文字");
        fixture.Session.CommitGraphEdit(edit, "编辑批注");
        Assert.Equal("改过的文字", Assert.Single(Comments(fixture)).Text);

        var delete = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        delete.DeleteComment("note-1");
        fixture.Session.CommitGraphEdit(delete, "删除批注");
        Assert.Empty(Comments(fixture));
        Assert.True(fixture.Session.Undo());
        Assert.Equal("改过的文字", Assert.Single(Comments(fixture)).Text);
    }

    [Fact]
    public void Duplicate_comment_name_is_rejected()
    {
        using var fixture = new SessionGraphFixture();
        fixture.Add();
        var first = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        first.AddComment("same", "a", 0, 0, 100, 40);
        fixture.Session.CommitGraphEdit(first, "添加批注");
        var second = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        Assert.Throws<InvalidOperationException>(() => second.AddComment("same", "b", 0, 0, 100, 40));
    }

    private static IReadOnlyList<WorkflowComment> Comments(SessionGraphFixture fixture)
        => fixture.Session.GetWorkflows().Single(flow => flow.Id == fixture.Root.Id).Comments;
}
