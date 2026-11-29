using System;
using System.Collections.Generic;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;

namespace SunEyeVision.Plugin.Runtime;

/// <summary>
/// 矩形主图形（原厂 ResultShow 的 rect 行）：合同声明的是中心、宽、高与角度四个标量，不是几何对象。
/// 宿主按这几个标量画测量矩形，因此这里保留标量，不构造 <see cref="OrientedRectangleGeometry"/>。
/// </summary>
public sealed record ResultRowRectangle(Point2 Center,double Width,double Height,double AngleDegrees);

/// <summary>
/// 一行结果显示的纯数据投影：身份、判定、主图形与已声明的可选几何。
/// 不含颜色、线宽、选中态与坐标域替换——那些属于宿主的绘制策略，声明里没有。
/// </summary>
public sealed record ResultRowProjection(long Identity,bool Passed,ResultRowRectangle? Rectangle,
    CircleGeometry? Circle,LineGeometry? Line,PointGeometry? Centroid,OrientedRectangleGeometry? InnerRectangle,
    // 原件 highLightEnable：只影响该行是否参与选中高亮，不影响是否绘制。
    bool HighlightEnabled=true);

/// <summary>
/// 按显示合同把冻结的发布值解析成行投影。行语义只在这里判一次：
/// 工具只声明、宿主只画。任何"声明与值不符"都直接抛，不降级成空图元。
/// </summary>
public static class ResultRowProjectionReader
{
    /// <param name="stillCurrent">宿主提供的存活检查：返回 false 时按"结果或样式已失效"中止，避免画出陈旧场景。</param>
    public static IReadOnlyList<ResultRowProjection> Project(DeclaredValueReader rows,ResultDisplayDescriptor descriptor,
        ResultDisplayAppearance appearance,Func<bool>? stillCurrent=null)
    {
        var count=rows.Count;
        var projected=new List<ResultRowProjection>(count);
        var identities=new HashSet<long>();
        var graphic=appearance.Graphic.Visible;
        // 贯穿线是与「线结果」平级的独立显示项（IMVSLineFindModuDisplay.xml:34），
        // 只勾贯穿线、关掉线结果时仍要出端点，所以它也算一种"要读直线"的理由。
        var needsLine=descriptor.Line is not null&&(graphic||appearance.ThroughLine is {Visible:true});
        var centroid=appearance.Centroids is {Visible:true} ? descriptor.Centroid : null;
        var inner=appearance.InnerRectangle is {Visible:true} ? descriptor.InnerRectangle : null;
        for(var index=0;index<count;index++)
        {
            if(stillCurrent?.Invoke()==false)throw new InvalidOperationException("显示准备期间结果或样式已失效。");
            var row=rows.GetElement(index);
            var identity=Member(row,descriptor.Identity).GetScalar<long>();
            if(!identities.Add(identity))throw new InvalidOperationException("结果显示对象身份重复。");
            // 声明了物理几何来源就必须真的是区域：取一次读租约即校验，读完立即释放。
            using(Member(row,descriptor.GeometrySource).AcquireRegionReader()){}
            var passed=Member(row,descriptor.Passed).GetScalar<bool>();
            ResultRowRectangle? rectangle=null;CircleGeometry? circle=null;LineGeometry? lineValue=null;
            // 主图形形状由声明决定：圆查找行是 circle（IMVSCircleFindModuDisplay.xml:18）、
            // 直线查找行是 line，其余走矩形的中心/宽/高/角度四件套。
            if(needsLine&&descriptor.Line is {} linePath)
            {
                var value=Member(row,linePath);
                if(value.IsMissing||value.IsNull||value.GetGeometry() is not LineGeometry declaredLine)
                    throw new InvalidOperationException("主图形缺少已声明的直线几何。");
                lineValue=declaredLine;
            }
            else if(graphic&&descriptor.Circle is {} circlePath)
            {
                var value=Member(row,circlePath);
                if(value.IsMissing||value.IsNull||value.GetGeometry() is not CircleGeometry declared)
                    throw new InvalidOperationException("主图形缺少已声明的圆几何。");
                circle=declared;
            }
            else if(graphic)
            {
                var bounds=Member(row,descriptor.Rectangle);
                var center=bounds.GetField("center");
                rectangle=new(new(center.GetField("x").GetScalar<double>(),center.GetField("y").GetScalar<double>()),
                    bounds.GetField("width").GetScalar<double>(),bounds.GetField("height").GetScalar<double>(),
                    bounds.GetField("angle-degrees").GetScalar<double>());
            }
            PointGeometry? centroids=null;
            if(centroid is not null)
            {
                // 质心是可选装饰：该行没给就跳过，不算声明违约。
                var value=Member(row,centroid);
                if(!value.IsMissing&&!value.IsNull&&value.GetGeometry() is PointGeometry point)centroids=point;
            }
            OrientedRectangleGeometry? innerRectangle=null;
            if(inner is not null)
            {
                // 内接矩形一旦声明就必须是有效有向矩形：给了别的形状即违约，直接抛。
                var value=Member(row,inner);
                if(!value.IsMissing&&!value.IsNull)
                {
                    if(value.GetGeometry() is not OrientedRectangleGeometry declaredInner)
                        throw new InvalidOperationException("内接矩形不是有效的有向矩形。");
                    innerRectangle=declaredInner;
                }
            }
            projected.Add(new(identity,passed,rectangle,circle,lineValue,centroids,innerRectangle,appearance.Graphic.HighLightEnabled));
        }
        return projected;
    }
    private static DeclaredValueReader Member(DeclaredValueReader row,ResultFieldPath path)=>row.GetField(path.MemberFieldPath[^1]);
}
