using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;
using SunEyeVision.Plugin.Wpf.Adapters.Regions;
using SunEyeVision.Plugin.Wpf.Controls.Native.Composition.Results.ResultShell;
using SunEyeVision.Plugin.Wpf.Presenters.Display;
using SunEyeVision.Plugin.Wpf.Regions;
using SunEyeVision.Plugin.Wpf.Presenters.Results;
using SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.RenderInterface;
using SunEyeVision.UI.Shell.Windows;

namespace SunEyeVision.UI.Services.Images;

internal sealed partial class ResultWorkspacePresenter
{
    // 原件 SetRectHighLight 的选中色固定 #FFFF00（ModuleResultView.xaml.cs:1793）。
    private static readonly ResultDisplayColor SelectedRectangleColor=new(0xFF,0xFF,0x00);
    private sealed record OutlineGroup(int Index, Point2[] Points, float[] Scores);
    private readonly Dictionary<string,int> _infoTabByNode=new();
    private string? _infoTabNode;
    // 必须在改写 HasDataList 之前保存：否则新节点已把选择改成 History，旧节点记成 1。
    private void SyncInfoTabMemory()
    {
        var node=_main.SelectedNode;
        if(node is null)return;
        if(_infoTabNode==node.Id)return;
        if(_infoTabNode is { } previous)_infoTabByNode[previous]=_shell.SelectedInfoTabIndex;
        _infoTabNode=node.Id;
        if(_infoTabByNode.TryGetValue(node.Id,out var index))
            _shell.SetCurrentValue(ResultWorkspaceShell.SelectedInfoTabIndexProperty,index);
    }

    /// <summary>系统级轮廓点按归属结果序号分组；同组点共用一份 Ok/Ng 颜色。</summary>
    private static IReadOnlyList<OutlineGroup> GroupOutline(ResultOutlineSet set)
    {
        var builders = new SortedDictionary<int, (List<Point2> Points, List<float> Scores)>();
        for (var index = 0; index < set.Count; index++)
        {
            var resultIndex = set.ResultIndices[index];
            if (!builders.TryGetValue(resultIndex, out var builder))
            {
                builder = (new List<Point2>(), new List<float>());
                builders.Add(resultIndex, builder);
            }
            builder.Points.Add(set.Points[index]);
            builder.Scores.Add(set.Scores[index]);
        }
        return builders.Select(pair => new OutlineGroup(pair.Key, pair.Value.Points.ToArray(),
            pair.Value.Scores.ToArray())).ToArray();
    }

    private static string? PointTip(string? label, RecordValue shape)
    {
        if (label is null || shape.Get<string>("kind") != "point")
            return null;
        var point = shape.Get<PointGeometry>("center").Point;
        return $"{label}:({(float)point.X},{(float)point.Y}) ";
    }

    private static DeclaredValueReader ReadPath(DeclaredValueReader root, ResultFieldPath path)
    {
        var value = root;
        foreach (var member in path.MemberFieldPath)
            value = value.GetField(member);
        return value;
    }

    private sealed class DisplayScene : IDisposable
    {
        internal readonly IResultValueLease? Values;
        internal readonly SunEyeVision.Plugin.Runtime.ResultDisplayTextLease? Text;
        internal readonly NativeResultViewport.DisplaySceneLayer Layer;
        internal bool Disposed;
        internal readonly long Attempt;
        internal DisplayScene(IResultValueLease? values,NativeResultViewport.DisplaySceneLayer layer,long attempt,SunEyeVision.Plugin.Runtime.ResultDisplayTextLease? text=null){Values=values;Layer=layer;Attempt=attempt;Text=text;}
        public void Dispose(){if(Disposed)return;Disposed=true;Run([Layer.Dispose,()=>Values?.Dispose(),()=>Text?.Dispose()]);}
    }
    private DispatcherOperation? _displayRefresh;
    private long _displayRequest,_displayAttempt;
    private object? _loggedGeometryMiss;
    private void QueueResultDisplay()
    {
        if(_disposed)return;var request=++_displayRequest;
        _displayRefresh?.Abort();
        _displayRefresh=_shell.Dispatcher.BeginInvoke(DispatcherPriority.Render,new Action(()=>
        {if(_disposed||request!=_displayRequest)return;_displayRefresh=null;RefreshResultDisplay();}));
    }
    private void RefreshResultDisplay()
    {
        var request=_displayRequest;var epoch=_epoch;var attempt=++_displayAttempt;
        var owners=new[]{_input,_output}.Select(pane=>(Pane:pane,Scene:pane.Display,Generation:pane.Generation)).ToArray();
        try{RefreshResultDisplayCore();}
        catch(Exception error)
        {
            foreach(var owner in owners)
            {
                if(_disposed||request!=_displayRequest||epoch!=_epoch||attempt!=_displayAttempt)return;
                if(owner.Pane.Generation!=owner.Generation)continue;
                var current=owner.Pane.Display;
                if(!ReferenceEquals(current,owner.Scene)&&current?.Attempt!=attempt)continue;
                owner.Pane.Display=null;
                try{current?.Dispose();}catch(Exception cleanup){error=new AggregateException(error,cleanup);}
            }
            if(!_disposed&&request==_displayRequest&&epoch==_epoch&&attempt==_displayAttempt)
                try{_main.AddLog("结果图文准备失败："+error.Message);}catch{}
        }
    }
    private void RefreshResultDisplayCore()
    {
        var attempt=_displayAttempt;
        var publication=_main.CurrentResultPublication;var epoch=_epoch;var request=_displayRequest;
        var state=publication is null?null:_main.CaptureCurrentResultDisplay(publication);
        // 原厂 ModuleResultView.xaml.cs:1073-1090：页签可见性只看是否声明 datalist，与当前内容是否为空无关。
        SyncInfoTabMemory();
        _shell.SetCurrentValue(ResultWorkspaceShell.HasDataListProperty,
            _main.SelectedNodeDeclaresDataList()??state?.Descriptor is not null);
        // 场景按"同一发布对象+同一显示合同"判定存活；publication 的执行域当前性不参与。
        // 配置编辑使发布陈旧后重入不重建不清理（原件 UpdateModuleViewResultShow 用旧数据保持显示），
        // 只有新执行产生新发布对象才走场景替换。
        bool Current()=>!_disposed&&epoch==_epoch&&request==_displayRequest&&attempt==_displayAttempt&&ReferenceEquals(publication,_main.CurrentResultPublication)
            &&state?.IsCurrent()==true&&!_disposed&&epoch==_epoch&&request==_displayRequest&&attempt==_displayAttempt;
        foreach(var pane in new[]{_input,_output})
        {
            if(_disposed||epoch!=_epoch||request!=_displayRequest||attempt!=_displayAttempt)return;
            var original=pane.Display;var paneGeneration=pane.Generation;
            bool Attempt()=>!_disposed&&epoch==_epoch&&request==_displayRequest&&attempt==_displayAttempt&&paneGeneration==pane.Generation&&ReferenceEquals(pane.Display,original);
            void ClearOriginal(){if(!Attempt())return;pane.Display=null;original?.Dispose();}
            if(state is null||publication is null||!Current()||pane.Image.CurrentFrame is not {} receipt)
            {
                // A source-navigation refresh can transiently invalidate the
                // display descriptor while the same publication is still the
                // current result. Keep the last output scene during that
                // rebind; execution/publication retirement remains the only
                // path that removes a completed result.
                if(state is null&&publication is not null&&ReferenceEquals(pane,_output)&&original is not null)
                    continue;
                ClearOriginal();continue;
            }
            var frozen = state.Geometry;
            // 原件 ModuleResultView.xaml:142 的 ShapeList 始终绑定模块结果，
            // imageListCombobox_SelectionChanged 只在 SelectedValue==null 时清空（:2152-2153）：
            // 换显示图像从不重建或隐藏形状，模块几何按像素坐标绘制到当前背景上。
            // 声明坐标域（如参数合同的 "image:input"）是合同标签，与显示帧实际来源 id 无关；
            // 绑定与重声明一律使用当前显示帧的物理帧与坐标域，不做逻辑域相等比较。
            var appearance = state.Appearance;
            // 没有行显示合同时（原厂该工具没有 datalist），只按外观槽位与输出几何组绘制。
            var descriptor = state.Descriptor;
            var innerPath = descriptor is not null && appearance.InnerRectangle is { Visible: true } ? descriptor.InnerRectangle : null;
            var centroidPath = descriptor is not null && appearance.Centroids is { Visible: true } ? descriptor.Centroid : null;
            // 轮廓点是系统类型：显示只受「轮廓点」显示项开关与工具是否产出点集控制。
            var showOutline = appearance.Outline is { Visible: true } && state.Outline is not null;
            var showRows = descriptor is not null
                && (appearance.Graphic.Visible || centroidPath is not null || innerPath is not null || showOutline);
            var showText = descriptor is not null && appearance.Text.Visible;
            var roiGroups = frozen?.Groups
                .Where(group => group.Coverage == ResultGeometryCoverage.Explicit && group.Shapes.Count != 0)
                .Select(group => (Group:group, Style:RoiStyle(appearance,group.Role)))
                .Where(item => item.Style?.Visible == true).ToArray() ?? [];
            // 结果几何存在但没有可绘制组时，一次性说明是几何缺失还是显示开关关闭，避免用户猜。
            if(roiGroups.Length==0&&frozen is not null&&frozen.Groups.Count!=0&&!ReferenceEquals(_loggedGeometryMiss,frozen))
            {
                _loggedGeometryMiss=frozen;
                _main.AddLog("结果几何未显示：组="+string.Join(";",frozen.Groups.Select(group=>$"{group.Role}/{group.Coverage}/{group.Shapes.Count}"))
                    +"；检测区域样式="+(appearance.Inspection is {} inspection
                        ?$"visible={inspection.Visible},width={inspection.Width},fill={(inspection.Fill is null?"无":"有")}"
                        :"未声明"));
            }
            if (!showRows && !showText && roiGroups.Length == 0)
            {ClearOriginal();continue;}
            IResultValueLease? values=null;DisplayScene? candidate=null;SunEyeVision.Plugin.Runtime.ResultDisplayTextLease? textLease=null;
            try
            {
                DeclaredValueReader? rows = null;
                if (showRows || showText)
                {
                    descriptor!.Validate(publication.Schema);values=publication.Borrow();
                    if(values.Values is null||values.Stamp!=publication.Stamp||!Current()){values.Dispose();values=null;ClearOriginal();continue;}
                    rows=values.Values.Read(descriptor!.Rows.PortId);
                    foreach(var member in descriptor!.Rows.MemberFieldPath)rows=rows.GetField(member);
                }
                if(appearance.Text.Visible)
                {
                    textLease=state.BorrowText();
                    var capturedText=textLease;
                    capturedText.SetInvalidatedCallback(()=>
                    {
                        if(_shell.Dispatcher.HasShutdownStarted||_shell.Dispatcher.HasShutdownFinished)return;
                        try{_shell.Dispatcher.BeginInvoke(DispatcherPriority.Render,new Action(()=>
                        {if(!_disposed&&pane.Generation==paneGeneration&&ReferenceEquals(pane.Display?.Text,capturedText))QueueResultDisplay();}));}
                        catch(TaskCanceledException){}
                        catch(InvalidOperationException) when(_shell.Dispatcher.HasShutdownStarted||_shell.Dispatcher.HasShutdownFinished){}
                    });
                }
                var roi=new List<NativeRoiResultOverlay>();
                if(frozen is not null)
                {
                    foreach(var (group,visibleStyle) in roiGroups)
                    {
                        var style=visibleStyle!;
                        var fill=style.Fill is {} color && !group.OutlineOnly ? Color(color) : Colors.Transparent;
                        var passed=style.FixedJudgment??frozen!.Passed;
                        foreach(var shape in group.Shapes)roi.Add(new(receipt.Frame,shape,Color(passed?style.Ok:style.Ng),fill,style.Width,style.Opacity,
                            IncludeMeasurements:style.ShowMeasurements,ToolTip:PointTip(style.PointLabel,shape)));
                    }
                }
                var outlines=new List<NativeOutlineOverlay>();
                var rectangles=new List<NativeMeasuredRectangle>();
                var geometry=new List<NativeGeometryOverlay>();var texts=new List<NativeTextOverlay>();var ids=new HashSet<long>();long textCharacters=0;
                var selection = _sceneSelection;
                // A result-row selection is identified by the published element-id.
                // Its geometry targets are an overlay projection and may carry the
                // source frame while the current pane is showing the derived frame.
                // Do not discard a valid row selection merely because those overlay
                // frames do not compare equal.
                // Highlight() accepts a selection only after checking the current
                // publication. Once stored in _sceneSelection, the identity must
                // survive display-state rebinding instead of being revalidated by
                // a second stamp comparison here.
                var selectedId = selection?.ElementIdentity as long?;
                DeclaredValueReader Member(DeclaredValueReader row,ResultFieldPath path)=>row.GetField(path.MemberFieldPath.Last());
                var rowCount=showRows?rows!.Count:0;
                for(var i=0;i<rowCount;i++)
                {
                    if(!Current())throw new InvalidOperationException("显示准备期间结果或样式已失效。");
                    var row=rows!.GetElement(i);var id=Member(row,descriptor!.Identity).GetScalar<long>();
                    if(!ids.Add(id))throw new InvalidOperationException("结果显示对象身份重复。");
                    using var region=Member(row,descriptor!.GeometrySource).AcquireRegionReader();
                    // 形状按像素坐标绘制到当前背景上（原件同义），源帧取当前显示帧。
                    var shapeFrame=receipt.Frame;
                    var passed=Member(row,descriptor!.Passed).GetScalar<bool>();
                    var selected = id == selectedId;
                    var selectedColor = selected ? descriptor!.SelectedRectangleColor : null;
                    // 原厂 SetRectHighLight 只改颜色（#FFFF00），不改线宽；此前的 +1/max(3) 是自拟增强，
                    // 会让选中框比声明线宽更粗，且在没有声明选中色的工具上仍画成 OK/NG 色（等于没高亮）。
                    var selectedWidth = appearance.Graphic.Width;
                    if(appearance.Graphic.Visible)
                    {
                        // 主图形形状由声明决定：原厂 ResultShow 的圆查找行是 circle
                        // （IMVSCircleFindModuDisplay.xml:18）、直线查找行是 line，其余走矩形四件套。
                        var graphicColor = Color(selected ? selectedColor ?? SelectedRectangleColor
                            : passed ? appearance.Graphic.Ok : appearance.Graphic.Ng);
                        if (descriptor!.Circle is {} circlePath)
                        {
                            var value = Member(row, circlePath);
                            if (value.IsMissing || value.IsNull || value.GetGeometry() is not CircleGeometry circle)
                                throw new InvalidOperationException("主图形缺少已声明的圆几何。");
                            geometry.Add(new(receipt.Frame,
                                new CircleGeometry(receipt.Coordinates, circle.Center, circle.Radius),
                                graphicColor, selectedWidth, appearance.Graphic.Opacity));
                        }
                        else if (descriptor!.Line is {} linePath)
                        {
                            var value = Member(row, linePath);
                            if (value.IsMissing || value.IsNull || value.GetGeometry() is not SunEyeVision.Plugin.Contracts.LineGeometry line)
                                throw new InvalidOperationException("主图形缺少已声明的直线几何。");
                            geometry.Add(new(receipt.Frame,
                                new SunEyeVision.Plugin.Contracts.LineGeometry(receipt.Coordinates, line.Start, line.End),
                                graphicColor, selectedWidth, appearance.Graphic.Opacity));
                        }
                        else
                        {
                            var bounds=Member(row,descriptor!.Rectangle);
                            var center=bounds.GetField("center");
                            rectangles.Add(new(shapeFrame,
                                new(center.GetField("x").GetScalar<double>(),center.GetField("y").GetScalar<double>()),
                                bounds.GetField("width").GetScalar<double>(),bounds.GetField("height").GetScalar<double>(),
                                bounds.GetField("angle-degrees").GetScalar<double>(),
                                graphicColor, selectedWidth,appearance.Graphic.Opacity));
                        }
                    }
                    if (centroidPath is not null && appearance.Centroids is {} centroidStyle)
                    {
                        var centroid = Member(row, centroidPath);
                        if (!centroid.IsMissing && !centroid.IsNull && centroid.GetGeometry() is PointGeometry point)
                            geometry.Add(new(receipt.Frame,
                                new PointGeometry(receipt.Coordinates, point.Point),
                                Color(selectedColor ?? (passed ? centroidStyle.Ok : centroidStyle.Ng)),
                                selected ? Math.Max(centroidStyle.Width + 1, 3) : centroidStyle.Width, centroidStyle.Opacity,
                                IncludeMeasurements:false));
                    }
                    if (innerPath is not null && appearance.InnerRectangle is {} style)
                    {
                        var inner = Member(row, innerPath);
                        if (!inner.IsMissing && !inner.IsNull)
                        {
                            if (inner.GetGeometry() is not OrientedRectangleGeometry rectangle)
                                throw new InvalidOperationException("内接矩形不是有效的有向矩形。");
                            // 声明域是合同标签；按原件语义形状画在当前背景上，重声明到显示帧坐标域。
                            var declared = new OrientedRectangleGeometry(receipt.Coordinates, rectangle.Center,
                                rectangle.Width, rectangle.Height, rectangle.AngleRadians);
                            geometry.Add(new(receipt.Frame, declared, Color(selectedColor ?? (passed ? style.Ok : style.Ng)), style.Width, style.Opacity,
                                IncludeMeasurements:true));
                        }
                    }
                }
                if(state.Outline is {} outlineSet && appearance.Outline is {} outlineStyle)
                {
                    // 系统级轮廓点：按归属结果序号分组，逐点分数交给原生多点图形做三色渲染。
                    foreach(var group in GroupOutline(outlineSet))
                    {
                        var resultIndex = group.Index;
                        var passed = resultIndex >= 0 && resultIndex < rowCount
                            && Member(rows!.GetElement(resultIndex), descriptor!.Passed).GetScalar<bool>();
                        outlines.Add(new(receipt.Frame, receipt.Coordinates, group.Points, resultIndex, passed,
                            Color(outlineStyle.Ok), Color(outlineStyle.Ng), group.Scores,
                            outlineStyle.Opacity, outlineStyle.Width));
                    }
                }
                if(textLease is not null)
                {
                    var textStyle=appearance.Text;
                    var statusCount=rows!.Count;
                    if(textStyle.Content.Length>1_000_000)throw new ArgumentException("text-budget: 场景文字超过资源预算。");
                    var textCount=Math.Min(textLease.GetContentCount(),GlobalRenderVariable.ShapeRenderingMaxNumber);
                    for(var i=0;i<textCount;i++)
                    {
                        if(!Current())throw new InvalidOperationException("文字准备期间结果或样式已失效。");
                        var evaluated=textLease.Evaluate(i);var content=evaluated.Content;
                        if(content.Length==0)continue;
                        textCharacters+=content.Length;
                        if(textCharacters>1_000_000)throw new ArgumentException("text-budget: 场景文字超过资源预算。");
                        var passed=statusCount!=0&&Member(rows.GetElement(i<statusCount?i:0),descriptor!.Passed).GetScalar<bool>();
                        texts.Add(new(content,new Point(evaluated.X,evaluated.Y),
                            checked((int)textStyle.FontSize),Color(passed?textStyle.Ok:textStyle.Ng),textStyle.Opacity));
                    }
                }
                if(!Current()||textLease?.IsCurrent==false||pane.Image.CurrentFrame!=receipt){values?.Dispose();values=null;ClearOriginal();continue;}
                if(!Attempt()){values?.Dispose();values=null;continue;}
                var layer=pane.Image.Viewport.CreateDisplaySceneLayer();candidate=new(values,layer,attempt,textLease);values=null;textLease=null;
                if(!Attempt()){candidate.Dispose();continue;}
                pane.Display=candidate;original?.Dispose();
                bool Owns()=>Current()&&candidate.Text?.IsCurrent!=false&&epoch==_epoch&&request==_displayRequest&&attempt==_displayAttempt&&paneGeneration==pane.Generation&&ReferenceEquals(pane.Display,candidate)&&!candidate.Disposed&&pane.Image.CurrentFrame==receipt;
                if(!Owns()||!layer.Present(receipt,++_layerRevision,geometry,texts,Owns,roi,outlines,rectangles))
                {if(ReferenceEquals(pane.Display,candidate))pane.Display=null;candidate.Dispose();}
            }
            catch(Exception error)
            {
                // A runtime preparation failure clears this entire scene; never preserve half of a new publication.
                var cleanup=new List<Action>();if(values is not null)cleanup.Add(values.Dispose);
                if(textLease is not null){cleanup.Add(textLease.Dispose);textLease=null;}
                if(candidate is not null){if(ReferenceEquals(pane.Display,candidate))pane.Display=null;cleanup.Add(candidate.Dispose);}
                else cleanup.Add(ClearOriginal);
                try{Run(cleanup);}catch(Exception failure){error=new AggregateException(error,failure);}
                if(!_disposed&&epoch==_epoch&&request==_displayRequest&&attempt==_displayAttempt)_main.AddLog("结果图文未显示："+error.Message);
            }
            finally{textLease?.Dispose();}
        }
    }
    private static ResultGraphicAppearance? RoiStyle(ResultDisplayAppearance appearance, ResultGeometryRole role) => role switch
    {
        ResultGeometryRole.Inspection => appearance.Inspection,
        ResultGeometryRole.Mask => appearance.Mask,
        ResultGeometryRole.Annulus => appearance.Annulus,
        ResultGeometryRole.ReferencePoint => appearance.ReferencePoint,
        ResultGeometryRole.RunPoint => appearance.RunPoint,
        // 原厂 CaliperBox / DetectCaliperBox：圆查找、直线查找的结果显示各占一行（rect）。
        ResultGeometryRole.CaliperBox => appearance.CaliperBox,
        ResultGeometryRole.DetectCaliperBox => appearance.DetectCaliperBox,
        _ => null
    };
    private static Color Color(ResultDisplayColor color)=>System.Windows.Media.Color.FromArgb(color.Alpha,color.Red,color.Green,color.Blue);
}
