using System;
using System.Linq;
using SunEyeVision.Application;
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
        var committed = fixture.Session.CommitGraphEdit(add, "添加批注");
        // 批注不在节点/连线变更集里，必须由 Comments 方面上报，画布投影才重建批注集合。
        Assert.Contains(committed!.ChangedWorkflows, item =>
            item.Workflow.Id == fixture.Root.Id && (item.Aspects & WorkflowChangedAspect.Comments) != 0);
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

    /// <summary>原件 ItemsPage.cs:675 新增批注 ZIndex 固定 0；层级只有置顶 1、置底 0（VmCommentDecorator.cs:96-110）。</summary>
    [Fact]
    public void Comment_layer_toggles_between_top_and_bottom_and_is_undoable()
    {
        using var fixture = new SessionGraphFixture();
        fixture.Add();
        var add = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        add.AddComment("note-1", "说明", 10, 10, 120, 40);
        fixture.Session.CommitGraphEdit(add, "添加注释");
        Assert.Equal(0, Assert.Single(Comments(fixture)).ZIndex);

        var top = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        top.SetCommentLayer("note-1", 1);
        fixture.Session.CommitGraphEdit(top, "注释置顶");
        Assert.Equal(1, Assert.Single(Comments(fixture)).ZIndex);
        Assert.True(fixture.Session.Undo());
        Assert.Equal(0, Assert.Single(Comments(fixture)).ZIndex);

        var all = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        all.SetAllCommentsLayer(1);
        fixture.Session.CommitGraphEdit(all, "注释置顶");
        Assert.Equal(1, Assert.Single(Comments(fixture)).ZIndex);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            var invalid = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
            invalid.SetAllCommentsLayer(2);
        });
    }

    /// <summary>原件 DiagramPage.xaml.cs:282-289 清空注释；最小尺寸取 CommentBox.MinWidth/MinHeight=20。</summary>
    [Fact]
    public void Clearing_comments_and_resizing_are_undoable()
    {
        using var fixture = new SessionGraphFixture();
        fixture.Add();
        var add = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        add.AddComment("note-1", "说明", 10, 10, 120, 40);
        fixture.Session.CommitGraphEdit(add, "添加注释");

        var resize = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        resize.ResizeComment("note-1", 220, 90);
        fixture.Session.CommitGraphEdit(resize, "缩放注释");
        Assert.Equal(220, Assert.Single(Comments(fixture)).Width);
        Assert.True(fixture.Session.Undo());
        Assert.Equal(120, Assert.Single(Comments(fixture)).Width);

        Assert.Throws<ArgumentException>(() =>
        {
            var tooSmall = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
            tooSmall.ResizeComment("note-1", 19, 90);
        });

        var clear = fixture.Session.PrepareGraphEdit(fixture.Root.Id);
        clear.ClearComments();
        fixture.Session.CommitGraphEdit(clear, "清空注释");
        Assert.Empty(Comments(fixture));
        Assert.True(fixture.Session.Undo());
        Assert.Equal("note-1", Assert.Single(Comments(fixture)).Name);
    }

    private static IReadOnlyList<WorkflowComment> Comments(SessionGraphFixture fixture)
        => fixture.Session.GetWorkflows().Single(flow => flow.Id == fixture.Root.Id).Comments;
}
