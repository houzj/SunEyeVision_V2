using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.HalAdapter;
using SunEyeVision.Plugin.Contracts;
using Xunit;

namespace SunEyeVision.Plugin.SDK.Tests;

/// <summary>
/// 卡尺剖面测量：<see cref="CaliperBox"/> 的宽轴即测量矩形长轴，剖面垂直于宽轴（卡尺搜索方向）。
/// 证据：<c>GenMeasureRectangle2</c> 的 length1 沿 phi、length2 是剖面半长，见 HALCON 文档与
/// <c>RoiCaliperBoxes</c> 的类型注释。
/// </summary>
public sealed class CaliperMeasureTests
{
    private const int Size = 200;
    private const int BandTop = 110;
    private const int BandBottom = 129;

    private static HImage Image(byte[] pixels)
    {
        var pointer = Marshal.AllocHGlobal(pixels.Length);
        try
        {
            Marshal.Copy(pixels, 0, pointer, pixels.Length);
            HOperatorSet.GenImage1(out var image, "byte", Size, Size, pointer);
            using (image) return new HImage(image);
        }
        finally
        {
            Marshal.FreeHGlobal(pointer);
        }
    }

    private static HImage Band()
    {
        var pixels = new byte[Size * Size];
        for (var row = BandTop; row <= BandBottom; row++)
        for (var column = 0; column < Size; column++)
            pixels[row * Size + column] = 255;
        return Image(pixels);
    }

    /// <summary>下半幅白图（行 120 起）：只有一条边缘。</summary>
    private static HImage Half()
    {
        var pixels = new byte[Size * Size];
        for (var row = 120; row < Size; row++)
        for (var column = 0; column < Size; column++)
            pixels[row * Size + column] = 255;
        return Image(pixels);
    }

    /// <summary>白圆盘（半径 50，圆心 100,100）。</summary>
    private static HImage Disc()
    {
        var pixels = new byte[Size * Size];
        for (var row = 0; row < Size; row++)
        for (var column = 0; column < Size; column++)
        {
            var dx = column - 100;
            var dy = row - 100;
            if (dx * dx + dy * dy <= 2500) pixels[row * Size + column] = 255;
        }
        return Image(pixels);
    }

    private static CaliperMeasureOptions Options(int select = 1) => new()
    {
        Sigma = 1, Threshold = 15, Polarity = 3, Select = select
    };

    [Fact]
    public void Line_caliper_profile_runs_perpendicular_to_the_baseline()
    {
        using var image = Band();
        // 基线水平（宽轴角 0）、宽 3、高 60：剖面竖着穿过白带，两条边缘落在 110/129。
        var box = new CaliperBox(100, 120, 3, 60, 0);

        var first = CaliperMeasure.Find(new[] { box }, image, Options(2));
        var last = CaliperMeasure.Find(new[] { box }, image, Options(3));

        var top = Assert.Single(first);
        var bottom = Assert.Single(last);
        // 剖面沿竖直方向：两点的列坐标几乎不变，行坐标分别是白带上下边界。
        Assert.InRange(top.Column, 98.5, 101.5);
        Assert.InRange(bottom.Column, 98.5, 101.5);
        Assert.InRange(top.Row, BandTop - 1.5, BandTop + 1.5);
        Assert.InRange(bottom.Row, BandBottom - 1.5, BandBottom + 1.5);
    }

    [Fact]
    public void Circle_caliper_profile_runs_radially()
    {
        using var image = Disc();
        // 圆右侧的卡尺：宽轴沿切向（90°），高 20 沿径向 → 剖面水平穿过 x=100±10，边缘在 x≈150。
        var edges = CaliperMeasure.Find(new[] { new CaliperBox(150, 100, 4, 20, 90) }, image, Options());

        var edge = Assert.Single(edges);
        Assert.InRange(edge.Column, 149, 151);
        Assert.InRange(edge.Row, 98.5, 101.5);
    }

    [Fact]
    public void Edge_type_picks_the_strongest_first_last_or_nearest_edge()
    {
        using var image = Band();
        var box = new CaliperBox(100, 120, 3, 60, 0);

        var strongest = CaliperMeasure.Find(new[] { box }, image, Options(1));
        var first = CaliperMeasure.Find(new[] { box }, image, Options(2));
        var last = CaliperMeasure.Find(new[] { box }, image, Options(3));
        var nearest = CaliperMeasure.Find(new[] { box }, image, Options(4));

        // 白带对称于剖面中心：两条边缘幅度相同，最强取先出现的那条；首/末各取一端。
        Assert.Single(strongest);
        Assert.Single(first);
        Assert.Single(last);
        Assert.Single(nearest);
        Assert.InRange(Math.Abs(first[0].Row - last[0].Row), 18d, 21d);
        // 靠中间：剖面中心在 120，两条边缘等距，取先出现的那条，仍必须是边界而不是随便一条。
        Assert.True(Math.Abs(nearest[0].Row - BandTop) < 2 || Math.Abs(nearest[0].Row - BandBottom) < 2);
    }

    [Fact]
    public void Revert_swaps_the_first_and_last_selection_only()
    {
        using var image = Band();
        var box = new CaliperBox(100, 120, 3, 60, 0);

        var first = CaliperMeasure.Find(new[] { box }, image, Options(2));
        var last = CaliperMeasure.Find(new[] { box }, image, Options(3));
        var revertedFirst = CaliperMeasure.Find(new[] { box }, image, Options(2) with { Revert = true });
        var revertedLast = CaliperMeasure.Find(new[] { box }, image, Options(3) with { Revert = true });

        Assert.Equal(first[0].Row, revertedLast[0].Row, 3);
        Assert.Equal(last[0].Row, revertedFirst[0].Row, 3);
        Assert.InRange(Math.Abs(revertedFirst[0].Row - revertedLast[0].Row), 18d, 21d);
    }

    [Fact]
    public void Accept_filter_drops_edges_outside_the_allowed_side()
    {
        using var image = Half();
        var box = new CaliperBox(100, 120, 3, 60, 0);

        // 半幅白图：剖面只有一个边缘（行 120）。过滤返回 false 时整条卡尺不出点。
        Assert.Empty(CaliperMeasure.Find(new[] { box }, image, Options(), (row, _) => row < 100));
        var kept = CaliperMeasure.Find(new[] { box }, image, Options(), (row, _) => row > 100);

        var edge = Assert.Single(kept);
        Assert.InRange(edge.Row, 119, 121);
    }
}
