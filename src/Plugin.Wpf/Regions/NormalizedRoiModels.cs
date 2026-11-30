using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.RenderInterface;

namespace SunEyeVision.Plugin.Wpf.Regions;

// 原厂绘制控件在鼠标松开时用 Activator.CreateInstance(drawRoiType) 造模型
// （CircleCaliperROI.cs:254），因此 drawRoiType 必须是**可无参构造的具体类**，不能是接口。
// 这 15 个类对应原厂 Apps.XmlParser.ParamTab 下的归一化模型类型，全部实现 INormalized* 标记，
// 控件据此把「控件坐标 / ControlToImageRadio / 图宽高」写成 0–1（CircleCaliperROI.cs:252-258）。
// 字段语义与 ROICircleCaliper.cs:5-33 等结构体一致；此处只承载数值，不含业务逻辑。

/// <summary>普通矩形（IRectROI）。</summary>
public sealed class NormalizedRectROIModel : INormalizedRectROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Point CenterPoint { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public double Angle { get; set; }
}

/// <summary>不可旋转矩形（IUroRectROI，无角度）。</summary>
public sealed class NormalizedUroRectROIModel : INormalizedUroRectROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Point CenterPoint { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
}

/// <summary>中线矩形（ILineRectROI，继承 IRectROI）。</summary>
public sealed class NormalizedLineRectROIModel : INormalizedLineRectROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Point CenterPoint { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public double Angle { get; set; }
}

/// <summary>双序号矩形（ISeqRectROI，继承 IRectROI）。</summary>
public sealed class NormalizedSeqRectROIModel : INormalizedSeqRectROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Point CenterPoint { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public double Angle { get; set; }
}

/// <summary>多边形（IPolygonROI）。</summary>
public sealed class NormalizedPolygonROIModel : INormalizedPolygonROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<Point> PolygonPoints { get; set; } = new();
}

/// <summary>屏蔽多边形（IPolygonMaskROI）。</summary>
public sealed class NormalizedPolygonMaskROIModel : INormalizedPolygonMaskROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<Point> PolygonPoints { get; set; } = new();
}

/// <summary>完整圆环（ICircleROI）。</summary>
public sealed class NormalizedCircleROIModel : INormalizedCircleROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Point CenterPoint { get; set; }
    public double Radius { get; set; }
    public double MinRadius { get; set; }
}

/// <summary>扇形（ISectorROI）。</summary>
public sealed class NormalizedSectorROIModel : INormalizedSectorROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Point CenterPoint { get; set; }
    public double Radius { get; set; }
    public double MinRadius { get; set; }
    public double StartAngle { get; set; }
    public double EndAngle { get; set; }
    public double AngleRange { get; set; }
}

/// <summary>过 360° 扇形（IOverSectorROI）。</summary>
public sealed class NormalizedOverSectorROIModel : INormalizedOverSectorROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Point CenterPoint { get; set; }
    public double Radius { get; set; }
    public double MinRadius { get; set; }
    public double StartAngle { get; set; }
    public double AngleRange { get; set; }
    public bool IsClockwise { get; set; }
}

/// <summary>圆拟合（ICircleMesROI）。</summary>
public sealed class NormalizedCircleMesROIModel : INormalizedCircleMesROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Point CenterPoint { get; set; }
    public double Radius { get; set; }
}

/// <summary>直线（ILineROI）。</summary>
public sealed class NormalizedLineROIModel : INormalizedLineROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Point StartPoint { get; set; }
    public Point EndPoint { get; set; }
}

/// <summary>点（IPointROI）。</summary>
public sealed class NormalizedPointROIModel : INormalizedPointROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Point CenterPoint { get; set; }
}

/// <summary>圆卡尺（ICircleCaliperROI + ICaliper）。</summary>
public sealed class NormalizedCircleCaliperROIModel : INormalizedCircleCaliperROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Point CenterPoint { get; set; }
    public double Radius { get; set; }
    public double StartAngle { get; set; }
    public double CaliperWidth { get; set; }
    public double CaliperHeight { get; set; }
    public uint CaliperNum { get; set; }
}

/// <summary>直线卡尺（ILineCaliperROI + ICaliper）。</summary>
public sealed class NormalizedLineCaliperROIModel : INormalizedLineCaliperROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Point StartPoint { get; set; }
    public Point EndPoint { get; set; }
    public double CaliperWidth { get; set; }
    public double CaliperHeight { get; set; }
    public uint CaliperNum { get; set; }
    public double CaliperRotateAngle { get; set; }
}

/// <summary>扇形卡尺（ISectorCaliperROI + ICaliper）。</summary>
public sealed class NormalizedSectorCaliperROIModel : INormalizedSectorCaliperROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Point StartPoint { get; set; }
    public Point EndPoint { get; set; }
    public double Radius { get; set; }
    public bool IsLargeArc { get; set; }
    public bool IsClockwise { get; set; }
    public double CaliperWidth { get; set; }
    public double CaliperHeight { get; set; }
    public uint CaliperNum { get; set; }
}

/// <summary>多边形卡尺（IPolygonCaliperROI，与旋转矩形同几何）。</summary>
public sealed class NormalizedPolygonCaliperROIModel : INormalizedPolygonCaliperROI
{
    public ICommand DataChangedCommand { get; set; } = null!;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Point CenterPoint { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public double Angle { get; set; }
}
