using SunEyeVision.Plugin.Contracts;

namespace SunEyeVision.Plugin.Wpf.Regions;

/// <summary>UI geometry edits use the existing neutral ROI record; this is not a second runtime geometry store.</summary>
public static class RoiGeometryEditing
{
    public static IReadOnlyList<string> Kinds {get;}=Array.AsReadOnly(new[]{"point","line","line-caliper","circle","circle-caliper","sector-caliper","polygon-caliper","uro-box","line-box","seq-box","over-sector","rectangle","arc","annulus","polygon"});
    public static string Label(string kind)=>kind switch {"point"=>"点","line"=>"直线","circle"=>"圆","rectangle"=>"旋转矩形","arc"=>"圆弧","annulus"=>"圆环","polygon"=>"多边形",_=>kind};
    public static Dictionary<string,object?> Values(RecordValue shape)=>shape.Declaration.Fields.Where(field=>shape.Contains(field.Id)).ToDictionary(field=>field.Id,field=>shape.Get<object?>(field.Id));
    public static Point2 Center(RecordValue shape)
    {
        if(shape.Get<string>("kind")=="polygon")
        {var points=Vertices(shape);return new(points.Average(p=>p.X),points.Average(p=>p.Y));}
        return shape.Get<PointGeometry>("center").Point;
    }
    public static Point2[] Vertices(RecordValue shape)=>shape.Get<SequenceValue>("vertices").Cast<PointGeometry>().Select(point=>point.Point).ToArray();
    public static PointGeometry Point(Point2 point)=>new(RoiDeclarations.ImageFrame,point);
    /// <summary>原厂 ROILine.cs:5-31 的归一化端点，ROI 编辑以此为准。</summary>
    public static (Point2 Start,Point2 End) Line(RecordValue shape)
        => (shape.Get<PointGeometry>("line-start").Point,shape.Get<PointGeometry>("line-end").Point);
    public static double ArcSweep(RecordValue shape)
    {
        var delta=shape.Get<double>("end-radians")-shape.Get<double>("start-radians");
        delta=((delta+Math.PI)%(2*Math.PI)+2*Math.PI)%(2*Math.PI)-Math.PI;
        if(Math.Abs(delta)>=Math.PI-1e-9||!shape.Contains("major-arc")||!shape.Get<bool>("major-arc"))return delta;
        return (delta>=0?-1:1)*(2*Math.PI-Math.Abs(delta));
    }
    /// <param name="caliperCount">
    /// 卡尺数量：原厂「卡尺数量」参数行与几何成员是同一份值（<c>Integer_CircleFind.cs:14-27</c> 的
    /// ROIBindingPath=CaliperNum），绘制新卡尺时按该值落几何；为空时用几何默认值（圆 30 / 线 6）。
    /// </param>
    public static RecordValue Create(string kind,Point2 start,Point2 end,IReadOnlyList<Point2>? polygon=null,int? caliperCount=null)
    {
        var values=new Dictionary<string,object?>{{"kind",kind},{"center",Point(start)}};
        var dx=end.X-start.X;var dy=end.Y-start.Y;var distance=Math.Sqrt(dx*dx+dy*dy);
        switch(kind)
        {
            case "point":break;
            case "line":
                values["direction-x"]=dx/distance;values["direction-y"]=dy/distance;
                // 原厂 ROILine.cs:5-31 的四个归一化端点，作为 ROI 编辑的权威几何；SDK line 的 center+direction 保留给变量契约。
                values["line-start"]=Point(start);values["line-end"]=Point(end);
                break;
            case "over-sector":
                values["radius"]=distance;values["inner-radius"]=0d;values["start-radians"]=0d;
                values["end-radians"]=Math.PI/2;values["major-arc"]=false;values["clockwise"]=false;
                break;
            case "uro-box":
            case "line-box":
            case "seq-box":
                values["center"]=Point(new((start.X+end.X)/2,(start.Y+end.Y)/2));
                values["width"]=Math.Abs(dx);values["height"]=Math.Abs(dy);values["angle-degrees"]=0d;
                break;
            case "polygon-caliper":
                values["center"]=Point(new((start.X+end.X)/2,(start.Y+end.Y)/2));
                values["width"]=Math.Abs(dx);values["height"]=Math.Abs(dy);values["angle-degrees"]=0d;
                break;
            case "sector-caliper":
                values["direction-x"]=dx/distance;values["direction-y"]=dy/distance;
                values["line-start"]=Point(start);values["line-end"]=Point(end);values["radius"]=distance;
                values["caliper-width"]=5d;values["caliper-height"]=Math.Max(3d,distance/4d);values["caliper-num"]=(long)(caliperCount??6);values["caliper-angle"]=0d;
                values["major-arc"]=false;values["clockwise"]=false;
                break;
            case "circle-caliper":
                values["radius"]=distance;values["start-radians"]=0d;values["end-radians"]=2*Math.PI;
                values["caliper-width"]=5d;values["caliper-height"]=Math.Max(3d,distance/3d);values["caliper-num"]=(long)(caliperCount??30);values["caliper-angle"]=0d;
                break;
            case "line-caliper":
                values["direction-x"]=dx/distance;values["direction-y"]=dy/distance;
                values["line-start"]=Point(start);values["line-end"]=Point(end);
                // 原厂 LineCaliperROI.cs:15-19：宽默认 5、最小 1；高最小 3；数量默认 6（:251）。
                values["caliper-width"]=5d;values["caliper-height"]=Math.Max(3d,distance/14d);values["caliper-num"]=(long)(caliperCount??6);values["caliper-angle"]=0d;
                break;
            case "circle":values["radius"]=distance;break;
            case "rectangle":values["center"]=Point(new((start.X+end.X)/2,(start.Y+end.Y)/2));values["width"]=Math.Abs(dx);values["height"]=Math.Abs(dy);values["angle-degrees"]=0d;break;
            case "arc":values["radius"]=distance;values["start-radians"]=0d;values["end-radians"]=Math.PI;values["major-arc"]=false;break;
            case "annulus":values["inner-radius"]=distance/2;values["outer-radius"]=distance;values["start-radians"]=0d;values["end-radians"]=2*Math.PI;break;
            case "polygon":values.Remove("center");values["vertices"]=new SequenceValue(RoiDeclarations.Shape.Fields.Single(field=>field.Id=="vertices").Type,
                (polygon??Array.Empty<Point2>()).Select(point=>(object?)Point(point)));values["closed"]=true;break;
            default:throw new ArgumentException("未知区域形状。");
        }
        return Checked(values);
    }
    public static RecordValue Checked(IReadOnlyDictionary<string,object?> values)
    {
        var shape=new RecordValue(RoiDeclarations.Shape,values);Validate(shape);return shape;
    }
    public static void Validate(RecordValue shape)
    {
        if(shape.Declaration!=RoiDeclarations.Shape)throw new ArgumentException("区域值必须符合既有ROI声明。");
        // Sector has an explicit identity in the native composition; it is not inferred from an annulus sweep.
        var kind=shape.Get<string>("kind");if(!Kinds.Contains(kind)&&kind!="sector")throw new ArgumentException("请选择已声明的区域形状。");
        double Number(string key)=>shape.Get<double>(key);
        void Positive(string key){if(!double.IsFinite(Number(key))||Number(key)<=0)throw new ArgumentException("尺寸必须为正数："+key);}
        if(kind=="polygon")
        {
            var points=Vertices(shape);if(points.Length<3||points.Distinct().Count()<3)throw new ArgumentException("多边形至少需要三个不同的顶点。");
            return;
        }
        _=Center(shape);
        if(kind is "line" or "line-caliper" or "sector-caliper")
        {
            if(Math.Abs(Number("direction-x"))+Math.Abs(Number("direction-y"))<1e-12)throw new ArgumentException("直线方向不能为零。");
            if(!shape.Contains("line-start")||!shape.Contains("line-end"))throw new ArgumentException("直线缺少原厂端点几何。");
            var (start,end)=Line(shape);
            if(Math.Abs(start.X-end.X)+Math.Abs(start.Y-end.Y)<1e-12)throw new ArgumentException("直线端点不能重合。");
            if(kind=="line-caliper")
            {
                if(Number("caliper-width")<1d)throw new ArgumentException("卡尺宽度不能小于1。");
                if(Number("caliper-height")<3d)throw new ArgumentException("卡尺高度不能小于3。");
                if(shape.Get<long>("caliper-num")<1)throw new ArgumentException("卡尺数量至少为1。");
            }
        }
        if(kind is "circle" or "arc" or "circle-caliper")Positive("radius");
        if(kind is "polygon-caliper" or "uro-box" or "line-box" or "seq-box"){Positive("width");Positive("height");}
        if(kind=="over-sector"){Positive("radius");if(Number("inner-radius")<0||Number("inner-radius")>=Number("radius"))throw new ArgumentException("超扇形内半径必须不小于0且小于外半径。");}
        if(kind=="sector-caliper")
        {
            if(Number("radius")<=0d)throw new ArgumentException("扇区卡尺半径必须为正数。");
            if(Number("caliper-width")<=0d||Number("caliper-height")<=0d)throw new ArgumentException("卡尺宽高必须为正数。");
            if(shape.Get<long>("caliper-num")<1)throw new ArgumentException("卡尺数量至少为1。");
        }
        if(kind=="circle-caliper")
        {
            if(Number("caliper-width")<=0d)throw new ArgumentException("卡尺宽度必须为正数。");
            if(Number("caliper-height")<=0d)throw new ArgumentException("卡尺高度必须为正数。");
            if(shape.Get<long>("caliper-num")<1)throw new ArgumentException("卡尺数量至少为1。");
        }
        if(kind=="rectangle"){Positive("width");Positive("height");}
        if(kind is "annulus" or "sector")
        {Positive("outer-radius");if(Number("inner-radius")<0||Number("inner-radius")>=Number("outer-radius"))throw new ArgumentException("内半径必须不小于0且小于外半径。");}
        if(kind is "arc" or "annulus" or "sector")
        {var sweep=kind=="arc"?ArcSweep(shape):Number("end-radians")-Number("start-radians");if(!double.IsFinite(sweep)||Math.Abs(sweep)<1e-12||Math.Abs(sweep)>2*Math.PI+1e-9||(kind=="sector"&&sweep<=0))throw new ArgumentException("角度范围必须大于0且不超过整圆。");}
    }
    public static RecordValue Translate(RecordValue shape,double dx,double dy)
    {
        var values=Values(shape);
        if(shape.Get<string>("kind")=="polygon")values["vertices"]=new SequenceValue(RoiDeclarations.Shape.Fields.Single(field=>field.Id=="vertices").Type,
            Vertices(shape).Select(point=>(object?)Point(new(point.X+dx,point.Y+dy))));
        else{var point=Center(shape);values["center"]=Point(new(point.X+dx,point.Y+dy));}
        return Checked(values);
    }
    public static RecordValue Manipulate(RecordValue shape,RoiEditAction action,Point2 anchor,Point2 current)
    {
        if(action is RoiEditAction.Move or RoiEditAction.Select)return Translate(shape,current.X-anchor.X,current.Y-anchor.Y);
        var values=Values(shape);var kind=shape.Get<string>("kind");var center=Center(shape);
        var dx=current.X-center.X;var dy=current.Y-center.Y;var radius=Math.Sqrt(dx*dx+dy*dy);
        if(action==RoiEditAction.Rotate)
        {
            var delta=Math.Atan2(dy,dx)-Math.Atan2(anchor.Y-center.Y,anchor.X-center.X);
            if(kind=="rectangle")values["angle-degrees"]=shape.Get<double>("angle-degrees")+delta*180/Math.PI;
            else if(kind=="line")
            {var x=shape.Get<double>("direction-x");var y=shape.Get<double>("direction-y");values["direction-x"]=x*Math.Cos(delta)-y*Math.Sin(delta);values["direction-y"]=x*Math.Sin(delta)+y*Math.Cos(delta);}
            else if(kind is "arc" or "annulus" or "sector"){values["start-radians"]=shape.Get<double>("start-radians")+delta;values["end-radians"]=shape.Get<double>("end-radians")+delta;}
            else if(kind=="polygon")values["vertices"]=new SequenceValue(RoiDeclarations.Shape.Fields.Single(field=>field.Id=="vertices").Type,
                Vertices(shape).Select(point=>(object?)Point(new(center.X+(point.X-center.X)*Math.Cos(delta)-(point.Y-center.Y)*Math.Sin(delta),center.Y+(point.X-center.X)*Math.Sin(delta)+(point.Y-center.Y)*Math.Cos(delta)))));
        }
        else if(kind is "circle" or "arc")values["radius"]=radius;
        else if(kind is "annulus" or "sector")values["outer-radius"]=radius;
        else if(kind=="rectangle")
        {var angle=-shape.Get<double>("angle-degrees")*Math.PI/180;values["width"]=2*Math.Abs(dx*Math.Cos(angle)-dy*Math.Sin(angle));values["height"]=2*Math.Abs(dx*Math.Sin(angle)+dy*Math.Cos(angle));}
        else if(kind=="point")values["center"]=Point(current);
        else if(kind=="line"){values["direction-x"]=dx/radius;values["direction-y"]=dy/radius;}
        else if(kind=="polygon")
        {
            var points=Vertices(shape);var selected=Enumerable.Range(0,points.Length).MinBy(index=>Math.Pow(points[index].X-anchor.X,2)+Math.Pow(points[index].Y-anchor.Y,2));points[selected]=current;
            values["vertices"]=new SequenceValue(RoiDeclarations.Shape.Fields.Single(field=>field.Id=="vertices").Type,points.Select(point=>(object?)Point(point)));
        }
        return Checked(values);
    }
    public static IReadOnlyList<(Point2[] Points,bool Closed)> Outlines(RecordValue shape,double lineExtent=1000)
    {
        var kind=shape.Get<string>("kind");if(kind=="polygon")return new[]{(Vertices(shape),true)};
        var center=Center(shape);double N(string key)=>shape.Get<double>(key);
        if(kind=="point")return new[]{(new[]{new Point2(center.X-3,center.Y),new Point2(center.X+3,center.Y)},false),(new[]{new Point2(center.X,center.Y-3),new Point2(center.X,center.Y+3)},false)};
        if(kind=="line")return new[]{(new[]{new Point2(center.X-N("direction-x")*lineExtent,center.Y-N("direction-y")*lineExtent),new Point2(center.X+N("direction-x")*lineExtent,center.Y+N("direction-y")*lineExtent)},false)};
        if(kind=="rectangle")
        {
            var angle=N("angle-degrees")*Math.PI/180;var width=N("width")/2;var height=N("height")/2;
            return new[]{(new[]{(-width,-height),(width,-height),(width,height),(-width,height)}.Select(p=>new Point2(center.X+p.Item1*Math.Cos(angle)-p.Item2*Math.Sin(angle),center.Y+p.Item1*Math.Sin(angle)+p.Item2*Math.Cos(angle))).ToArray(),true)};
        }
        var start=kind=="circle"?0:N("start-radians");var end=kind=="circle"?2*Math.PI:kind=="arc"?start+ArcSweep(shape):N("end-radians");
        Point2[] Arc(double radius)=>Enumerable.Range(0,73).Select(i=>{var t=start+(end-start)*i/72;return new Point2(center.X+radius*Math.Cos(t),center.Y+radius*Math.Sin(t));}).ToArray();
        if(kind is "annulus" or "sector")
        {var outer=Arc(N("outer-radius"));var inner=Arc(N("inner-radius")).Reverse().ToArray();return Math.Abs(end-start)>=2*Math.PI-1e-9?new[]{(outer,true),(inner,true)}:new[]{(outer.Concat(inner).ToArray(),true)};}
        return new[]{(Arc(N("radius")),kind=="circle")};
    }
}
