using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.RenderInterface;

namespace SunEyeVision.Plugin.Wpf.Regions;

/// <summary>
/// 把原厂绘制控件交出的归一化 <see cref="IROI"/> 落成本仓 ROI 文档几何（像素）。
/// 换算方向与原厂 <c>GetIROI</c> 相反：原厂控件在完成时已把「控件坐标 / ControlToImageRadio / 图宽高」写成 0–1，
/// 这里按形状乘回图像像素。逐形状公式见
/// <c>ROICircleCaliper.cs:17-27</c>、<c>ROILineCaliper.cs:25-35</c>、<c>ROISectorCaliper.cs:29-41</c>、
/// <c>ROISectorRing.cs</c>、<c>ROIBox.cs</c>、<c>ROIPolygon.cs</c>、<c>ROILine.cs</c>、<c>ROIPoint.cs</c>、<c>ROICicleMes.cs</c>。
/// </summary>
public static class NativeRoiGeometryFromIroi
{
    /// <summary>按 kind 把控件产出的 IROI 转成文档几何；形状与 kind 不一致时直接报错。</summary>
    public static RecordValue ToGeometry(string kind, IROI roi, int imageWidth, int imageHeight)
    {
        ArgumentNullException.ThrowIfNull(roi);
        if (imageWidth <= 0 || imageHeight <= 0) throw new ArgumentException("ROI 换算需要有效图像尺寸。");
        double W = imageWidth, H = imageHeight;
        // 几何字段是 Geometry<Point>，必须走 RoiGeometryEditing.Point 包装；直接给 Point2 会在 Freeze 时报
        // "Invalid value type for center (Geometry<Point>)"（RoiGeometryEditing.cs:18 是唯一包装点）。
        Point2 V(Point point) => new(point.X * W, point.Y * H);
        PointGeometry PG(Point point) => RoiGeometryEditing.Point(V(point));

        var values = new Dictionary<string, object?>(StringComparer.Ordinal) { ["kind"] = kind };
        switch (kind)
        {
            case "rectangle":
                Require<IRectROI>(kind, roi);
                var rect = (IRectROI)roi;
                values["center"] = PG(rect.CenterPoint);
                values["width"] = rect.Width * W;
                values["height"] = rect.Height * H;
                values["angle-degrees"] = rect.Angle;
                break;
            case "uro-box":
            case "line-box":
            case "seq-box":
            case "polygon-caliper":
                Require<IRectROI>(kind, roi);
                var rectVariant = (IRectROI)roi;
                values["center"] = PG(rectVariant.CenterPoint);
                values["width"] = rectVariant.Width * W;
                values["height"] = rectVariant.Height * H;
                values["angle-degrees"] = rectVariant.Angle;
                break;
            case "annulus":
                Require<ICircleROI>(kind, roi);
                var ring = (ICircleROI)roi;
                values["center"] = PG(ring.CenterPoint);
                values["inner-radius"] = ring.MinRadius * W;
                values["outer-radius"] = ring.Radius * W;
                values["start-radians"] = 0d;
                values["end-radians"] = 2 * Math.PI;
                break;
            case "sector":
                Require<ISectorROI>(kind, roi);
                var sector = (ISectorROI)roi;
                values["center"] = PG(sector.CenterPoint);
                values["inner-radius"] = sector.MinRadius * W;
                values["outer-radius"] = sector.Radius * W;
                values["start-radians"] = sector.StartAngle;
                values["end-radians"] = sector.EndAngle;
                break;
            case "over-sector":
                Require<IOverSectorROI>(kind, roi);
                var overSector = (IOverSectorROI)roi;
                values["center"] = PG(overSector.CenterPoint);
                values["radius"] = overSector.Radius * W;
                values["inner-radius"] = overSector.MinRadius * W;
                values["start-radians"] = overSector.StartAngle;
                values["end-radians"] = overSector.StartAngle + overSector.AngleRange;
                values["major-arc"] = overSector.AngleRange > Math.PI;
                values["clockwise"] = overSector.IsClockwise;
                break;
            case "polygon":
                Require<IPolygonROI>(kind, roi);
                var polygon = (IPolygonROI)roi;
                var vertices = polygon.PolygonPoints.Select(V).ToArray();
                if (vertices.Length < 3) throw new ArgumentException("多边形至少需要三个顶点。");
                values["vertices"] = new SequenceValue(
                    RoiDeclarations.Shape.Fields.Single(field => field.Id == "vertices").Type,
                    vertices.Select(point => (object?)RoiGeometryEditing.Point(point)));
                values["closed"] = true;
                break;
            case "line":
                Require<ILineROI>(kind, roi);
                var line = (ILineROI)roi;
                values["center"] = PG(Mid(line.StartPoint, line.EndPoint));
                values["direction-x"] = line.EndPoint.X - line.StartPoint.X;
                values["direction-y"] = line.EndPoint.Y - line.StartPoint.Y;
                values["line-start"] = PG(line.StartPoint);
                values["line-end"] = PG(line.EndPoint);
                break;
            case "point":
                Require<IPointROI>(kind, roi);
                values["center"] = PG(((IPointROI)roi).CenterPoint);
                break;
            case "circle":
                Require<ICircleMesROI>(kind, roi);
                var circleMes = (ICircleMesROI)roi;
                values["center"] = PG(circleMes.CenterPoint);
                values["radius"] = circleMes.Radius * W;
                break;
            case "circle-caliper":
                Require<ICircleCaliperROI>(kind, roi);
                var circleCaliper = (ICircleCaliperROI)roi;
                values["center"] = PG(circleCaliper.CenterPoint);
                values["radius"] = circleCaliper.Radius * W;
                values["start-radians"] = circleCaliper.StartAngle;
                values["end-radians"] = circleCaliper.StartAngle + 2 * Math.PI;
                values["caliper-width"] = circleCaliper.CaliperWidth * H;
                values["caliper-height"] = circleCaliper.CaliperHeight * W;
                values["caliper-num"] = (long)circleCaliper.CaliperNum;
                values["caliper-angle"] = 0d;
                break;
            case "line-caliper":
                Require<ILineCaliperROI>(kind, roi);
                var lineCaliper = (ILineCaliperROI)roi;
                values["center"] = PG(Mid(lineCaliper.StartPoint, lineCaliper.EndPoint));
                values["direction-x"] = lineCaliper.EndPoint.X - lineCaliper.StartPoint.X;
                values["direction-y"] = lineCaliper.EndPoint.Y - lineCaliper.StartPoint.Y;
                values["line-start"] = PG(lineCaliper.StartPoint);
                values["line-end"] = PG(lineCaliper.EndPoint);
                values["caliper-width"] = lineCaliper.CaliperWidth * W;
                values["caliper-height"] = lineCaliper.CaliperHeight * H;
                values["caliper-num"] = (long)lineCaliper.CaliperNum;
                values["caliper-angle"] = lineCaliper.CaliperRotateAngle;
                break;
            case "sector-caliper":
                Require<ISectorCaliperROI>(kind, roi);
                var sectorCaliper = (ISectorCaliperROI)roi;
                values["center"] = PG(Mid(sectorCaliper.StartPoint, sectorCaliper.EndPoint));
                values["direction-x"] = sectorCaliper.EndPoint.X - sectorCaliper.StartPoint.X;
                values["direction-y"] = sectorCaliper.EndPoint.Y - sectorCaliper.StartPoint.Y;
                values["line-start"] = PG(sectorCaliper.StartPoint);
                values["line-end"] = PG(sectorCaliper.EndPoint);
                values["radius"] = sectorCaliper.Radius * W;
                values["major-arc"] = sectorCaliper.IsLargeArc;
                values["clockwise"] = sectorCaliper.IsClockwise;
                values["caliper-width"] = sectorCaliper.CaliperWidth * H;
                values["caliper-height"] = sectorCaliper.CaliperHeight * W;
                values["caliper-num"] = (long)sectorCaliper.CaliperNum;
                values["caliper-angle"] = 0d;
                break;
            default:
                throw new NotSupportedException("该 ROI 形状尚未接入 IROI 换算：" + kind);
        }
        return RoiGeometryEditing.Checked(values);
    }

    private static void Require<T>(string kind, IROI roi)
    {
        if (roi is not T) throw new ArgumentException($"绘制结果与实际形状不符：期望 {kind}，实得 {roi.GetType().Name}。");
    }

    private static Point Mid(Point a, Point b) => new((a.X + b.X) / 2, (a.Y + b.Y) / 2);
}
