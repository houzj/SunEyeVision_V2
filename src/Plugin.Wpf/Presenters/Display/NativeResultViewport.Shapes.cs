using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Adapters.Display;
using SunEyeVision.Plugin.Wpf.Adapters.Fields;
using SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.RenderInterface;
using SunEyeVision.Plugin.Wpf.Native.Display.ImageViewport.Base.ImageView;
using System.Diagnostics;

namespace SunEyeVision.Plugin.Wpf.Presenters.Display;

public sealed record NativeGeometryOverlay(ImageFrameAddress SourceFrame, GeometryValue Geometry,
    Color Stroke, double Thickness = 1, double Opacity = 1,Color? Fill=null,bool IncludeMeasurements=false,
    string? ToolTip=null,
    // 原厂 Through Line（IMVSLineFindModuDisplay.xml:34/48）：同一对端点延长到图像边界，
    // 由 LineShape.CalBoderPoint 计算（HikImageView.xaml.cs:3439-3455），仅对直线有意义。
    bool ThroughLine=false);
public sealed record NativeMeasuredRectangle(ImageFrameAddress SourceFrame, Point2 Center, double Width, double Height,
    double AngleDegrees, Color Stroke, double Thickness, double Opacity);
public sealed record NativeRoiResultOverlay(ImageFrameAddress SourceFrame,RecordValue Shape,Color Stroke,Color Fill,double Width,double Opacity,
    bool IncludeMeasurements=false,string? ToolTip=null);
public sealed record NativeResultShapeLimits(int MaximumShapes = 10000, int MaximumPolygonVertices = 1000000)
{
    internal void Validate()
    { if (MaximumShapes <= 0 || MaximumPolygonVertices <= 0) throw new ArgumentOutOfRangeException(nameof(NativeResultShapeLimits)); }
}

public sealed partial class NativeResultViewport
{
    private readonly NativeResultShapeLimits _shapeLimits;
    private readonly List<ShapeLayer> _shapeLayers = new();

    /// <summary>
    /// 持久的形状集合。原件 RenderControlBase.UpdateShapesWithCallBackData 只 ShapeList.Clear()
    /// 再 Add（RenderControlBase.xaml.cs:1032/1076/1092），集合实例始终唯一；
    /// 换实例会让 ShapeItemsPage 重绑 ItemsSource，原有可视元素全部丢弃。
    /// </summary>
    private ObservableCollection<object>? _shapeCollection;
    private long _shapeVersion, _installedShapeVersion = -1;
    private bool _installingShapes, _shapeDirty;
    private object? _installedShapeCollection;
    private ShapeItemsPage? _shapePage;
    private (int Width, int Height, double Ratio, double Thickness, double ViewWidth, double ViewHeight)? _shapeContext;
    private int ShapeBudget => Math.Min(_shapeLimits.MaximumShapes, GlobalRenderVariable.ShapeRenderingMaxNumber);
    private void ValidateShapeBudget(IEnumerable<PreparedNativeShapes> shapes)
    {
        var snapshot = shapes.ToArray();
        if (snapshot.Sum(shape => (long)shape.Count) > ShapeBudget
            || snapshot.Sum(shape => (long)shape.Vertices) > _shapeLimits.MaximumPolygonVertices)
            throw new ArgumentException("shape-budget: 完整合成场景超过原绘制或顶点预算。");
    }
    private void ValidateExportShapeBudget(NativeResultFrameReceipt receipt)
    {
        var active = new List<PreparedNativeShapes>();
        foreach (var layer in _shapeLayers.ToArray()) if (layer.Read(receipt) is {} prepared) active.Add(prepared);
        ValidateShapeBudget(active);
    }

    public GeometryLayer CreateGeometryLayer(int order = 0)
    {
        _view.Dispatcher.VerifyAccess(); ObjectDisposedException.ThrowIf(_disposed, this);
        var layer = new GeometryLayer(this, order); _shapeLayers.Add(layer); return layer;
    }
    /// <summary>Selection is an independently owned geometry layer, using the same original renderer.</summary>
    public GeometryLayer CreateSelectionLayer(int order = 100) => CreateGeometryLayer(order);
    public TextLayer CreateTextLayer(int order = 10)
    {
        _view.Dispatcher.VerifyAccess(); ObjectDisposedException.ThrowIf(_disposed, this);
        var layer = new TextLayer(this, order); _shapeLayers.Add(layer); return layer;
    }
    // 尺寸与比例变化不重装 ShapeList：原件 ImageViewBox.xaml:37 把 ControlToImageRadio /
    // ImageSourceWidth / ImageSourceHeight 全部绑定到 ShapeItemsPage 的同名 DP，
    // 各形状控件随 DP 变化自行重算几何，宿主无需重新装配。
    private void SizeChanged(object sender, SizeChangedEventArgs args) { }
    private void ViewChanged(object? sender, PropertyChangedEventArgs args) { }
    private static IEnumerable<T> Descendants<T>(DependencyObject root) where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        { var child = VisualTreeHelper.GetChild(root, i); if (child is T value) yield return value; foreach (var item in Descendants<T>(child)) yield return item; }
    }
    // Host lifetime protection: native tips may also be opened programmatically.
    // Capture the retiring page only; a Closed callback may install a new scene.
    private static bool CloseShapeToolTips(ShapeItemsPage? page, Func<bool> current)
    {
        if (page is null) return current();
        var tips = Descendants<FrameworkElement>(page)
            .Select(item => (Target: item, Tip: item.ToolTip as ToolTip))
            .Where(item => item.Tip is { IsOpen: true } && ReferenceEquals(item.Tip.PlacementTarget, item.Target))
            .Distinct().ToArray();
        var failures = new List<Exception>();
        foreach (var tip in tips)
        {
            // A native style may share a ToolTip. Never close it after it has
            // been retargeted to a newer canvas by an external Closed observer.
            try { if (ReferenceEquals(tip.Tip!.PlacementTarget, tip.Target) && tip.Tip.IsOpen) tip.Tip.SetCurrentValue(ToolTip.IsOpenProperty, false); }
            catch (Exception error) { failures.Add(error); }
        }
        if (failures.Count != 0) throw new AggregateException("原结果提示退场失败。", failures);
        return current();
    }
    /// <summary>
    /// 形状层变化后必须同步装配。
    /// 原件 RenderControlBase.xaml.cs:992 的 Dispatcher.BeginInvoke 之所以能异步，
    /// 是因为它还有 imageView_OnSetImageEnd（:1008）在图像设置完成时同步兜底装配；
    /// 本方的图像绑定（ResultImagePane.TryPresent）与几何提交（RefreshResultDisplayCore）
    /// 分属两个阶段，Present 之后形状才就绪，没有另一条同步路径兜底，
    /// 若在此排队就会跨帧，表现为「图像先变、图形随后追过去」。
    /// </summary>
    private void ShapesChanged()
    { ++_shapeVersion; WriteRenderTiming("shapes-changed", CurrentFrame, _shapeVersion); InstallShapes(false); }
    private void MutableShapeChanged()
    {
        var previous = _shapeVersion++;
        // Original CrossControl binds the same mutable object. Replacing the item
        // collection on every coordinate notification would unload its drag handle.
        if (!_installingShapes && _installedShapeVersion == previous
            && ReferenceEquals(_installedShapeCollection, _view.ShapeList)) _installedShapeVersion = _shapeVersion;
        else QueueRefresh();
    }
    private void InstallShapes(bool layoutRefresh)
    {
        var started = Stopwatch.GetTimestamp();
        if (_installingShapes) { _shapeDirty = true; return; }
        var receipt = CurrentFrame; if (receipt is null || !Current(receipt)) return;
        _installingShapes = true; _shapeDirty = false;
        try
        {
            var version = _shapeVersion;
            bool Still() => version == _shapeVersion && Current(receipt) && version == _shapeVersion;
            var active = new List<PreparedNativeShapes>(); var failures = new List<Exception>();
            foreach (var layer in _shapeLayers.OrderBy(layer => layer.Order).ToArray())
            {
                if (!Still()) return;
                try
                {
                    var prepared = layer.Read(receipt);
                    if (prepared is not null) active.Add(prepared);
                }
                catch (Exception failure) { failures.Add(failure); }
            }
            if (failures.Count != 0) throw new AggregateException("结果几何层失效检查失败。", failures);
            if (!Still()) return;
            ValidateShapeBudget(active);
            var page = Descendants<ShapeItemsPage>(_view).SingleOrDefault();
            var context = (Width: page?.ImageSourceWidth ?? 0, Height: page?.ImageSourceHeight ?? 0,
                Ratio: page?.ControlToImageRadio ?? 0, Thickness: page?.ThicknessScale ?? 0,
                ViewWidth: _view.ActualWidth, ViewHeight: _view.ActualHeight);
            if (layoutRefresh && ReferenceEquals(page, _shapePage) && context == _shapeContext && version == _installedShapeVersion
                && ReferenceEquals(_view.ShapeList, _installedShapeCollection)) return;
            if (!CloseShapeToolTips(_shapePage ?? page, Still)) return;
            if (_shapePage is not null && !ReferenceEquals(_shapePage, page) && !CloseShapeToolTips(page, Still)) return;
            var values = NativeShapeProjection.MergePointBatches(active.SelectMany(shape => shape.PresentationItems ?? shape.Items).ToArray());
            // Point pixels are separate from Canvas; rebuild the complete owned aggregate.
            _view.ClearExternShapes();
            // 原件形态：ShapeList 实例唯一，只 Clear 再填充（RenderControlBase.xaml.cs:1032）。
            _shapeCollection ??= new ObservableCollection<object>();
            if (!ReferenceEquals(_view.ShapeList, _shapeCollection)) _view.ShapeList = _shapeCollection;
            _shapeCollection.Clear();
            foreach (var value in values) _shapeCollection.Add(value);
            if (!Still()) return;
            _installedShapeCollection = _shapeCollection;
            _shapePage = page; _shapeContext = context; _installedShapeVersion = version;
            WriteRenderTiming("shapes-installed", receipt, version, (long)Stopwatch.GetElapsedTime(started).TotalMilliseconds);
        }
        finally
        {
            _installingShapes = false;
            if (_shapeDirty) { _shapeDirty = false; QueueRefresh(); }
        }
    }
    private void RefreshShapes()
    {
        var failures = new List<Exception>();
        foreach (var layer in _shapeLayers.ToArray())
            try { layer.Refresh(); } catch (Exception failure) { failures.Add(failure); }
        if (failures.Count != 0) throw new AggregateException(failures);
    }
    private void RetireShapes(Func<bool> stillOwns)
    {
        ++_shapeVersion; var page = _shapePage; var collection = _view.ShapeList;
        var retiring = _shapeLayers.Select(layer => layer.CaptureInvalidation()).ToArray();
        _shapePage = null; _shapeContext = null; _installedShapeVersion = -1; _installedShapeCollection = null;
        var cleanup = new List<Action> { () => { if (stillOwns()) CloseShapeToolTips(page, stillOwns); } };
        cleanup.AddRange(retiring.Select<Action, Action>(invalidate => () => { if (stillOwns()) invalidate(); }));
        cleanup.Add(() => { if (stillOwns() && ReferenceEquals(_view.ShapeList, collection)) { _view.ClearExternShapes(); _view.ShapeList = null; } }); ParameterCleanup.Run(cleanup);
    }

    public abstract class ShapeLayer : IDisposable
    {
        private NativeResultViewport? _owner;
        private NativeResultFrameReceipt? _receipt;
        private PreparedNativeShapes? _prepared;
        private Func<bool>? _proof;
        private long _revision = -1, _attempt;
        internal int Order { get; }
        private protected NativeResultViewport? Owner => _owner;
        private protected ShapeLayer(NativeResultViewport owner, int order) { _owner = owner; Order = order; }
        private protected bool Present(NativeResultFrameReceipt receipt, long revision, Func<bool> proof,
            Func<NativeResultViewport, Func<bool>, PreparedNativeShapes> prepare)
        {
            var owner = _owner ?? throw new ObjectDisposedException(GetType().Name); owner._view.Dispatcher.VerifyAccess();
            ArgumentNullException.ThrowIfNull(receipt); ArgumentNullException.ThrowIfNull(proof);
            if (revision < 0) throw new ArgumentOutOfRangeException(nameof(revision));
            if (!owner.Current(receipt) || revision <= _revision) return false;
            var attempt = ++_attempt;
            bool Current()
            {
                if (!ReferenceEquals(owner, _owner) || attempt != _attempt || !owner.Current(receipt)) return false;
                var valid = proof();
                return valid && ReferenceEquals(owner, _owner) && attempt == _attempt && owner.Current(receipt)
                    && ReferenceEquals(owner, _owner) && attempt == _attempt;
            }
            try
            {
                var prepared = prepare(owner, Current);
                if (!Current()) return false;
                var others = new List<PreparedNativeShapes>();
                foreach (var layer in owner._shapeLayers.Where(layer => !ReferenceEquals(layer, this)).ToArray())
                {
                    if (!Current()) return false;
                    var existing = layer.Read(receipt);
                    if (!Current()) return false;
                    if (existing is not null) others.Add(existing);
                }
                owner.ValidateShapeBudget(others.Append(prepared));
                _prepared = prepared; _proof = proof; _receipt = receipt; _revision = revision;
                owner.ShapesChanged();
                if (Current()) return true;
                if (ReferenceEquals(owner, _owner) && attempt == _attempt) Clear();
                return false;
            }
            catch (NativeProjectionRetiredException) { return false; }
            catch (Exception failure)
            {
                if (ReferenceEquals(owner, _owner) && attempt == _attempt)
                    try { Clear(); } catch (Exception cleanup) { throw new AggregateException(failure, cleanup); }
                throw;
            }
        }
        internal PreparedNativeShapes? Read(NativeResultFrameReceipt receipt)
        {
            if (_prepared is null || _receipt != receipt) return null;
            var owner = _owner; var proof = _proof; var attempt = _attempt; var prepared = _prepared;
            try
            {
                var valid = owner is not null && owner.Current(receipt) && proof?.Invoke() == true;
                if (!ReferenceEquals(owner, _owner) || attempt != _attempt) return null;
                valid = valid && owner!.Current(receipt);
                if (!ReferenceEquals(owner, _owner) || attempt != _attempt || !ReferenceEquals(proof, _proof) || receipt != _receipt) return null;
                if (valid) return prepared;
                Clear(); return null;
            }
            catch (Exception failure)
            {
                if (ReferenceEquals(owner, _owner) && attempt == _attempt)
                    try { Clear(); } catch (Exception cleanup) { throw new AggregateException(failure, cleanup); }
                throw;
            }
        }
        internal void Refresh() { if (_receipt is {} receipt) Read(receipt); }
        internal Action CaptureInvalidation()
        {
            var attempt = _attempt; var owner = _owner;
            return () => { if (attempt == _attempt && ReferenceEquals(owner, _owner)) Invalidate(); };
        }
        protected virtual void OnInvalidated() { }
        protected virtual void OnDisposed() { }
        internal void Invalidate() { ++_attempt; _revision = -1; _prepared = null; _proof = null; _receipt = null; OnInvalidated(); }
        public void Clear()
        {
            var owner = _owner; if (owner is null) return; owner._view.Dispatcher.VerifyAccess();
            var attempt = _attempt + 1;
            var installed = owner._installedShapeCollection;
            ParameterCleanup.Run(new Action[] { Invalidate,
                () =>
                {
                    if (!ReferenceEquals(owner, _owner) || attempt != _attempt) return;
                    // A callback may already have installed the complete scene without this layer.
                    // Replacing that scene again would unload another layer's new drag handle.
                    if (!ReferenceEquals(installed, owner._installedShapeCollection)
                        && ReferenceEquals(owner._installedShapeCollection, owner._view.ShapeList)
                        && owner._installedShapeVersion == owner._shapeVersion) return;
                    owner.ShapesChanged();
                } });
        }
        public void Dispose()
        {
            var owner = _owner; if (owner is null) return; owner._view.Dispatcher.VerifyAccess();
            _owner = null; ParameterCleanup.Run(new Action[] { Invalidate, () => owner._shapeLayers.Remove(this), owner.ShapesChanged, OnDisposed });
        }
    }
    public sealed class GeometryLayer : ShapeLayer
    {
        internal GeometryLayer(NativeResultViewport owner, int order) : base(owner, order) { }
        public bool Present(NativeResultFrameReceipt receipt, long revision, IReadOnlyList<NativeGeometryOverlay> values, Func<bool> isCurrent)
            => Present(receipt, revision, isCurrent, (owner, current) => NativeShapeProjection.Geometry(receipt, values,
                owner.ShapeBudget, owner._shapeLimits.MaximumPolygonVertices, current));
    }
    public sealed class TextLayer : ShapeLayer
    {
        internal TextLayer(NativeResultViewport owner, int order) : base(owner, order) { }
        public bool Present(NativeResultFrameReceipt receipt, long revision, IReadOnlyList<NativeTextOverlay> values, Func<bool> isCurrent)
            => Present(receipt, revision, isCurrent, (owner, current) =>
            { NativeResultRaster.CheckCurrent(current); var result = NativeShapeProjection.Texts(values, owner.ShapeBudget); NativeResultRaster.CheckCurrent(current); return result; });
    }
}
