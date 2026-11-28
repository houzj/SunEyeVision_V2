using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using SunEyeVision.Plugin.Contracts.Results;
using Xunit;

namespace SunEyeVision.UI.Tests.Results;

/// <summary>
/// 原厂 IMVSBlobFindModuDisplay.xml 的显示声明解析：图像对象、显示对象、历史记录与结果表列
/// 全部来自这一份声明（原厂 ModuleDisplayDecorator.cs:1120-1160 按同一清单建界面）。
/// </summary>
[Trait("Scope", "Framework")]
public sealed class ResultDisplayDeclarationTests
{
    private static ResultDisplayDeclaration Load()
    {
        // 合并运行时 AppContext.BaseDirectory 指向产品目录，资产按测试程序集位置定位。
        var path = Path.Combine(Path.GetDirectoryName(typeof(ResultDisplayDeclarationTests).Assembly.Location)!,
            "Results", "Assets", "blob-display.xml");
        using var stream = File.OpenRead(path);
        return ResultDisplayDeclaration.Load(XDocument.Load(stream).Root);
    }

    [Fact]
    public void Every_declared_object_is_read_with_its_type_and_features()
    {
        var display = Load();

        Assert.Equal(16, display.Objects.Count);
        Assert.Equal(
            new[] { "Display Input Image", "Display Blob Image", "Display Binary Image", "OutputMask" },
            display.ImageObjects.Select(item => item.Name));
        var showText = display.Objects.Single(item => item.Name == "Show Text");
        Assert.Equal("text", showText.Type);
        // 原厂图上文本模板：Content="Blob Area:{0}" Mapping="Area"（不是历史记录）。
        var content = Assert.IsType<DeclaredDisplayFeature>(showText.Feature("Content"));
        Assert.Equal("Blob Area:{0}", content.Value);
        Assert.Equal(new[] { "Area" }, content.Mapping);
    }

    [Fact]
    public void History_records_are_the_declared_datarecords_in_order()
    {
        var display = Load();

        Assert.Equal(2, display.Records.Count);
        var summary = Assert.IsType<DeclaredDisplayFeature>(display.Records[0].Feature("Content"));
        Assert.Equal("Module Status:{0}Blob Numer{1}Total Area{2}", summary.Value);
        Assert.Equal(new[] { "ModuStatus", "BlobNum", "TotalArea" }, summary.Mapping);
        Assert.False(summary.ArrayMatch);

        var perBlob = Assert.IsType<DeclaredDisplayFeature>(display.Records[1].Feature("Content"));
        Assert.Equal("BlobInfo{ID}:Area{0},Circumference{1},CentroidX{2},CentroidY{3},Angle{4}", perBlob.Value);
        Assert.Equal(new[] { "Area", "Perimeter", "CentroidX", "CentroidY", "Angle" }, perBlob.Mapping);
        Assert.True(perBlob.ArrayMatch);
    }

    [Fact]
    public void Result_table_columns_come_from_the_datalist_colume_feature()
    {
        var display = Load();

        Assert.Equal(
            new[] { "Area", "Perimeter", "CentroidX", "CentroidY", "Angle", "LongAxis", "ShortAxis", "Circularity", "Rectangularity" },
            display.Columns);
    }

    [Fact]
    public void Object_without_type_is_rejected_instead_of_guessed()
    {
        var root = XDocument.Parse("<ParamRoot><Object Name=\"Broken\" /></ParamRoot>").Root!;

        Assert.Throws<InvalidDataException>(() => ResultDisplayDeclaration.Load(root));
    }
}
