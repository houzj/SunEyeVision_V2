using System.Runtime.CompilerServices;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Diagnostics;
using System.IO;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Adapters.Display;
using SunEyeVision.Plugin.Wpf.Adapters.Fields;
using SunEyeVision.Plugin.Wpf.Native.Display.ImageViewport;

namespace SunEyeVision.Plugin.Wpf.Presenters.Display;

public sealed record NativeResultFrameReceipt(Guid OwnerId, long Epoch, ImageFrameAddress Frame, CoordinateFrame Coordinates);

/// <summary>Single owner of an original image view and its raster layers.</summary>
public sealed partial class NativeResultViewport : IDisposable
{
    private static readonly string RenderTimingLog = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SunEyeVision", "Logs", "result-render-timing.log");
    internal static void WriteRenderTiming(string stage, NativeResultFrameReceipt? receipt, long? revision = null, long? elapsedMs = null)
    {
        try
        {
            var line = $"{DateTime.Now:O} stage={stage} frame={receipt?.Frame.FrameId} epoch={receipt?.Epoch} revision={revision} elapsedMs={elapsedMs}{Environment.NewLine}";
            Directory.CreateDirectory(Path.GetDirectoryName(RenderTimingLog)!);
            File.AppendAllText(RenderTimingLog, line);
        }
        catch { }
    }
    private static readonly ConditionalWeakTable<FrameworkElement, NativeResultViewport> Owners = new();
    private readonly ImageViewBox _view;
    private readonly NativeResultRasterLimits _limits;
    private readonly Guid _ownerId = Guid.NewGuid();
    private readonly List<RegionLayer> _layers = new();
    private readonly List<ResourceDictionary> _resources = new();
    private NativeResultImageFrame? _frame;
    private Func<bool>? _imageCurrent;
    private long _request, _epoch;
    private bool _disposed;
    private DispatcherOperation? _refresh;
    private readonly DependencyPropertyDescriptor _templateDescriptor;
    private readonly Func<bool, BitmapSource> _prepareExport;
    internal bool AllowsUnloadedRoi {get;}
    public FrameworkElement View => _view;
    public ImageLayout? Layout => _frame?.OriginalLayout;
    public NativeResultFrameReceipt? CurrentFrame => _frame is {} frame ? new(_ownerId, _epoch, frame.Frame, frame.Coordinates) : null;
    /// <summary>当前呈现图像的像素尺寸；结果层 ROI 归一化投影使用。</summary>
    public (int Width,int Height)? ResultImageSize => _frame is {} frame ? (frame.Width, frame.Height) : null;
    public (int Width,int Height) OverlaySamplingSize
    {
        get
        {
            var width=(int)_view.GetImageViewWidth();
            var height=(int)_view.GetImageViewHeight();
            return (width>0?width:920,height>0?height:517);
        }
    }

    public NativeResultViewport(NativeResultRasterLimits? limits = null, NativeResultShapeLimits? shapeLimits = null)
        : this(new ImageViewBox(), limits ?? new(), shapeLimits ?? new(), true) { }
    private NativeResultViewport(ImageViewBox view, NativeResultRasterLimits limits, NativeResultShapeLimits shapeLimits, bool allowsUnloadedRoi)
    {
        AllowsUnloadedRoi=allowsUnloadedRoi;
        view.Dispatcher.VerifyAccess(); limits.Validate();
        if (Owners.TryGetValue(view, out _) || view.NativePrepareExport is not null || view.ImageDataSource is not null || view.ShapeList is not null || view.ROIList is not null
            || BindingOperations.IsDataBound(view, ImageViewBox.ImageDataSourceProperty)
            || BindingOperations.IsDataBound(view, ImageViewBox.ShapeListProperty)
            || BindingOperations.IsDataBound(view, ImageViewBox.ROIListProperty))
            throw new InvalidOperationException("原图像视口仍有显示所有者或绑定，不能并存第二条图像路径。");
        shapeLimits.Validate(); _shapeLimits = shapeLimits;
        _view = view; _limits = limits; _prepareExport = PrepareExport;
        // 结果叠加层是只读呈现层。按原件结果视图的交互边界，图形/文本不应
        // 抢占画布的平移命中测试；平移、缩放始终由 ImageViewBox 处理。
        // ROI 编辑视图另走 NativeRoiViewport，不复用此呈现器。
        view.ShapeHitTestVisible = false;
        view.ROIHitTestVisible = false;
        // 原厂 SetRoiVisible：参数窗口关闭时 ROIVisible=false（ModuleResultView.xaml.cs:2268-2272）。
        // 结果视口默认不显示 ROI 层，只有交互会话接管时才打开；结果图形走 ShapeList，不受影响。
        view.ROIVisible = false;
        view.ImageDragEanble = true;
        _templateDescriptor = DependencyPropertyDescriptor.FromProperty(Control.TemplateProperty, typeof(ImageViewBox));
        Owners.Add(view, this);
        try
        {
            view.NativePrepareExport = _prepareExport;
            foreach (var path in new[] { "Themes/Native/OriginalTheme.xaml", "Themes/Native/Display/ImageViewport/base/imageview/shape/shapeitemspagestyle.xaml",
                "Themes/Native/Display/ImageViewport/base/imageview/shape/crossshape/crossshapestyle.xaml",
                "Themes/Native/Display/ImageViewport/base/imageview/shape/multipointshape/multipointshapestyle.xaml" })
            {
                var resource = new ResourceDictionary { Source = new Uri("/SunEyeVision.Plugin.Wpf;component/" + path, UriKind.Relative) };
                _resources.Add(resource); view.Resources.MergedDictionaries.Add(resource);
            }
            view.Loaded += Loaded;
            view.SizeChanged += SizeChanged;
            view.PropertyChanged += ViewChanged;
            _templateDescriptor.AddValueChanged(view, TemplateChanged);
        }
        catch (Exception failure)
        {
            _disposed = true;
            var cleanup = _resources.Select<ResourceDictionary, Action>(resource => () => view.Resources.MergedDictionaries.Remove(resource)).ToList();
            cleanup.Add(() => view.Loaded -= Loaded); cleanup.Add(() => view.SizeChanged -= SizeChanged);
            cleanup.Add(() => view.PropertyChanged -= ViewChanged);
            cleanup.Add(() => _templateDescriptor.RemoveValueChanged(view, TemplateChanged)); cleanup.Add(() => Owners.Remove(view));
            cleanup.Add(() => { if (ReferenceEquals(view.NativePrepareExport, _prepareExport)) view.NativePrepareExport = null!; });
            try { ParameterCleanup.Run(cleanup); } catch (Exception error) { throw new AggregateException(failure, error); }
            throw;
        }
    }

    public static NativeResultViewport Attach(FrameworkElement originalView, NativeResultRasterLimits? limits = null,
        NativeResultShapeLimits? shapeLimits = null)
        => new(originalView as ImageViewBox ?? throw new ArgumentException("必须借原ImageViewBox实例。", nameof(originalView)), limits ?? new(), shapeLimits ?? new(), false);

    private bool Owns(long epoch, NativeResultImageFrame? frame)
        => !_disposed && epoch == _epoch && ReferenceEquals(frame, _frame) && Owners.TryGetValue(_view, out var owner) && ReferenceEquals(owner, this);
    private bool Current(NativeResultFrameReceipt receipt)
    {
        var frame = _frame; var proof = _imageCurrent;
        if (frame is null || receipt != CurrentFrame || !Owns(receipt.Epoch, frame)) return false;
        bool valid;
        try { valid = proof?.Invoke() == true; }
        catch (Exception failure)
        {
            // This proof owns the image, so failure invalidates this frame and all
            // its borrowers. Never retire a newer frame installed by the callback.
            if (Owns(receipt.Epoch, frame) && ReferenceEquals(proof, _imageCurrent) && receipt == CurrentFrame)
                try { Retire(); } catch (Exception cleanup) { throw new AggregateException(failure, cleanup); }
            throw;
        }
        return valid && Owns(receipt.Epoch, frame) && ReferenceEquals(proof, _imageCurrent) && receipt == CurrentFrame;
    }

    public bool BindImage(IReadOnlyImage image, Func<bool> isCurrent, bool preserveShapeLayers = false)
    {
        _view.Dispatcher.VerifyAccess(); ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(image); ArgumentNullException.ThrowIfNull(isCurrent);
        var request = ++_request;
        bool AttemptCurrent()
        {
            if (_disposed || request != _request) return false;
            var valid = isCurrent(); return valid && !_disposed && request == _request;
        }
        NativeResultImageFrame candidate;
        try { candidate = new(image, _limits, AttemptCurrent); }
        catch (NativeProjectionRetiredException) { return false; }
        NativeResultImageFrame? previous = null; var attached = false; long epoch = -1; Exception? failure = null;
        void Clean(Action action) { try { action(); } catch (Exception error) { failure = failure is null ? error : new AggregateException(failure, error); } }
        try
        {
            if (AttemptCurrent())
            {
                previous = _frame; epoch = ++_epoch; _frame = candidate; _imageCurrent = isCurrent; attached = true;
                foreach (var layer in _layers.ToArray())
                { if (!Owns(epoch, candidate)) break; layer.RetireFrame(); }
                if (Owns(epoch, candidate)) RetireRoi();
                if (Owns(epoch, candidate) && !preserveShapeLayers) RetireShapes(() => Owns(epoch, candidate));
                if (Owns(epoch, candidate)) _view.ImageName = null;
                if (Owns(epoch, candidate)) _view.ImageDataSource = candidate;
                if (Owns(epoch, candidate)) WriteRenderTiming("image-bound", new(_ownerId, epoch, candidate.Frame, candidate.Coordinates));
                if (Owns(epoch, candidate))
                    foreach (var cross in _shapeLayers.OfType<CrosshairLayer>().ToArray())
                    { if (!Owns(epoch, candidate)) break; cross.AttachFrame(new(_ownerId, epoch, candidate.Frame, candidate.Coordinates)); }
            }
        }
        catch (Exception error)
        {
            failure = error;
            if (attached && Owns(epoch, candidate)) Clean(() => Retire());
        }
        if (!attached) Clean(candidate.Dispose); else Clean(() => previous?.Dispose());
        var receipt = new NativeResultFrameReceipt(_ownerId, epoch, candidate.Frame, candidate.Coordinates);
        var valid = false;
        if (failure is null)
            try { valid = attached && AttemptCurrent() && Current(receipt); } catch (Exception error) { failure = error; }
        if (failure is not null)
        {
            if (attached && Owns(epoch, candidate)) Clean(() => Retire());
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
        }
        // 原厂图像变更路径（RenderControlBase.xaml.cs:944-953）设完图像就 return，不装形状。
        if (valid) QueueRefresh(includeShapes: false); else if (Owns(epoch, candidate)) Retire();
        return valid;
    }

    public RegionLayer CreateRegionLayer(int zIndex = 0)
    {
        _view.Dispatcher.VerifyAccess(); ObjectDisposedException.ThrowIf(_disposed, this);
        var layer = new RegionLayer(this, zIndex); _layers.Add(layer); return layer;
    }
    public byte[]? ReadPixel(int x, int y)
    {
        _view.Dispatcher.VerifyAccess(); ObjectDisposedException.ThrowIf(_disposed, this);
        var receipt = CurrentFrame; var frame = _frame;
        if (receipt is null || !Current(receipt)) return null;
        var value = frame!.ReadPixel(x, y);
        return Current(receipt) ? value : null;
    }
    private void Loaded(object sender, RoutedEventArgs args) { if (ReferenceEquals(args.OriginalSource, _view)) QueueRefresh(); }
    private void TemplateChanged(object? sender, EventArgs args) => QueueRefresh();
    /// <summary>
    /// 刷新入口。<paramref name="includeShapes"/> 对应原厂两条路径的差别：
    /// 图像变更路径（UpdateRender，RenderControlBase.xaml.cs:944-953）设完图像就 return，
    /// 不装配形状；形状装配只由 imageView_OnSetImageEnd（:1008）同步触发一次。
    /// </summary>
    private void QueueRefresh(bool includeShapes = true)
    {
        if (_disposed) return;
        RefreshCore(includeShapes);
    }



    private void RefreshCore(bool includeShapes)
    {
        var started = Stopwatch.GetTimestamp();
        // 原件 RenderControlBase.UpdateShapesWithCallBackData（:1028-1057）在同一调用栈内完成
        // ClearExternShapes / ShapeList.Clear / ShapeList.Add 与 NeedRefreshShapes 通知，
        // 不做 Dispatcher 排队。排队会把形状装配推迟到图像渲染之后的下一帧，
        // 视觉上就是「图像先变、图形随后追过去」。
        _refresh = null;
        var receipt = CurrentFrame;
        if (receipt is null || !Current(receipt) || !_view.IsLoaded) return;
        _view.ApplyTemplate();
        if (!Current(receipt)) return;
        if (_view.Source is null) _view.Init();
        if (!Current(receipt)) return;
        var failures = new List<Exception>();
        foreach (var layer in _layers.ToArray())
        {
            if (!Current(receipt)) break;
            try { layer.Install(); } catch (Exception failure) { failures.Add(failure); }
        }
        if (includeShapes && Current(receipt)) try { InstallShapes(true); } catch (Exception failure) { failures.Add(failure); }
        if (Current(receipt))
            try
            {
                foreach (var cross in _shapeLayers.OfType<CrosshairLayer>().ToArray())
                { if (!Current(receipt)) break; cross.RefreshInteractions(); }
            }
            catch (Exception failure) { failures.Add(failure); }
        if (Current(receipt)) try { _roiAttachment?.RefreshProjection(); } catch (Exception failure) { failures.Add(failure); }
        if (failures.Count != 0) throw new AggregateException("结果图层重装失败。", failures);
        WriteRenderTiming(includeShapes ? "refresh-with-shapes" : "refresh-image-only", receipt, elapsedMs: (long)Stopwatch.GetElapsedTime(started).TotalMilliseconds);
    }
    public void RefreshCurrentness()
    {
        _view.Dispatcher.VerifyAccess(); if (_disposed) return;
        var receipt = CurrentFrame;
        if (receipt is not null && !Current(receipt)) { if (receipt == CurrentFrame) Clear(); return; }
        foreach (var layer in _layers.ToArray()) layer.RefreshCurrentness();
        RefreshShapes();
        if (_roiAttachment is {} editing && !editing.IsCurrent) DetachRoi(editing);
    }
    public void Clear(bool preserveShapeLayers = false)
    {
        _view.Dispatcher.VerifyAccess(); ObjectDisposedException.ThrowIf(_disposed, this); Retire(preserveShapeLayers);
    }
    private void Retire(bool preserveShapeLayers = false)
    {
        ++_request; var epoch = ++_epoch; var frame = _frame; _frame = null; _imageCurrent = null;
        var refresh = _refresh; _refresh = null;
        var actions = new List<Action> { () => refresh?.Abort() };
        actions.Add(() => { if (epoch == _epoch) { RetireRoi(); _view.ROIList = null; } });
        actions.AddRange(_layers.ToArray().Select<RegionLayer, Action>(layer => () => { if (epoch == _epoch) layer.RetireFrame(); }));
        if (!preserveShapeLayers)
            actions.Add(() => { if (epoch == _epoch) RetireShapes(() => epoch == _epoch); });
        actions.Add(() => { if (epoch == _epoch && Owners.TryGetValue(_view, out var owner) && ReferenceEquals(owner, this)) _view.ImageDataSource = null; });
        actions.Add(() => { if (epoch == _epoch && Owners.TryGetValue(_view, out var owner) && ReferenceEquals(owner, this)) _view.ImageName = null; });
        actions.Add(() => frame?.Dispose()); ParameterCleanup.Run(actions);
    }
    public void Dispose()
    {
        _view.Dispatcher.VerifyAccess(); if (_disposed) return; _disposed = true;
        _view.Loaded -= Loaded;
        _view.SizeChanged -= SizeChanged; _view.PropertyChanged -= ViewChanged;
        var actions = new List<Action> { () => _templateDescriptor.RemoveValueChanged(_view, TemplateChanged), () => Retire() };
        actions.Add(() => { if (ReferenceEquals(_view.NativePrepareExport, _prepareExport)) _view.NativePrepareExport = null!; });
        actions.AddRange(_layers.ToArray().Select<RegionLayer, Action>(layer => layer.Dispose));
        actions.AddRange(_shapeLayers.ToArray().Select<ShapeLayer, Action>(layer => layer.Dispose));
        actions.AddRange(_resources.Select<ResourceDictionary, Action>(resource => () => _view.Resources.MergedDictionaries.Remove(resource)));
        actions.Add(() => Owners.Remove(_view)); ParameterCleanup.Run(actions);
    }

    /// <summary>Only this lease may replace or remove its own raster. Disposing it never clears another layer.</summary>
    public sealed class RegionLayer : IDisposable
    {
        private NativeResultViewport? _owner;
        private readonly Image _image = new() { IsHitTestVisible = false };
        private NativeResultFrameReceipt? _receipt;
        private Func<bool>? _current;
        private long _revision = -1, _attempt;
        private Panel? _installedParent;
        internal RegionLayer(NativeResultViewport owner, int zIndex)
        { _owner = owner; Panel.SetZIndex(_image, zIndex); RenderOptions.SetBitmapScalingMode(_image, BitmapScalingMode.NearestNeighbor); }
        public bool Present(NativeResultFrameReceipt receipt, long revision, IReadOnlyRegion region, Color color, Func<bool> isCurrent)
            =>PresentCore(receipt,revision,isCurrent,(owner,current)=>
            {
                var frame=owner._frame!;
                var runs=NativeResultRaster.Read(region,receipt.Frame,receipt.Coordinates,frame.Width,frame.Height,owner._limits,current);
                var pixels=NativeResultRaster.Paint(frame.Width,frame.Height,runs,color,owner._limits,current);
                return (pixels,frame.Width,frame.Height);
            });

        public bool PresentImage(NativeResultFrameReceipt receipt,long revision,IReadOnlyImage image,byte opacity,Func<bool> isCurrent)
            =>PresentCore(receipt,revision,isCurrent,(owner,current)=>
            {
                using var frame=new NativeResultImageFrame(image,owner._limits,current);
                var (width,height)=owner.OverlaySamplingSize;
                if(frame.Width<width||frame.Height<height)
                {
                    var ratio=(double)width/height;
                    if(ratio>(double)frame.Width/frame.Height)
                    {width=frame.Width;height=Math.Max(1,(int)(width/ratio));}
                    else
                    {height=frame.Height;width=Math.Max(1,(int)(ratio*height));}
                }
                var pixels=NativeResultRaster.SampleOverlay(frame,width,height,opacity,owner._limits,current);
                return (pixels,width,height);
            });

        private bool PresentCore(NativeResultFrameReceipt receipt,long revision,Func<bool> isCurrent,
            Func<NativeResultViewport,Func<bool>,(byte[] Pixels,int Width,int Height)> create)
        {
            var owner = _owner ?? throw new ObjectDisposedException(nameof(RegionLayer)); owner._view.Dispatcher.VerifyAccess();
            ArgumentNullException.ThrowIfNull(receipt); ArgumentNullException.ThrowIfNull(isCurrent);
            if (revision < 0) throw new ArgumentOutOfRangeException(nameof(revision));
            if (!owner.Current(receipt) || revision <= _revision) return false;
            var attempt = ++_attempt;
            bool Current()
            {
                if (!ReferenceEquals(owner, _owner) || attempt != _attempt || !owner.Current(receipt)
                    || !ReferenceEquals(owner, _owner) || attempt != _attempt) return false;
                var valid = isCurrent();
                if (!valid || !ReferenceEquals(owner, _owner) || attempt != _attempt) return false;
                valid = owner.Current(receipt);
                return valid && ReferenceEquals(owner, _owner) && attempt == _attempt;
            }
            try
            {
                var (pixels,width,height)=create(owner,Current);
                var source = BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgra32, null, pixels, checked(width * 4)); source.Freeze();
                if (!Current()) return false;
                _receipt = receipt; _current = isCurrent; _revision = revision; _image.Source = source;
                if (!Current()) { if (attempt == _attempt) RetireFrame(); return false; }
                Install(); owner.QueueRefresh(includeShapes: false); return Current();
            }
            catch (NativeProjectionRetiredException) { return false; }
            catch (Exception failure)
            {
                if (ReferenceEquals(owner, _owner) && attempt == _attempt)
                    try { RetireFrame(); } catch (Exception cleanup) { throw new AggregateException(failure, cleanup); }
                throw;
            }
        }
        internal void Install()
        {
            var owner = _owner; var receipt = _receipt; var proof = _current;
            var attempt = _attempt;
            try { InstallCore(); }
            catch (Exception failure)
            {
                if (ReferenceEquals(owner, _owner) && attempt == _attempt)
                    try { RetireFrame(); } catch (Exception cleanup) { throw new AggregateException(failure, cleanup); }
                throw;
            }
            void InstallCore()
            {
            if (owner is null || receipt is null || _image.Source is null || !owner.Current(receipt)) return;
            var valid = proof?.Invoke() == true;
            if (!valid || !ReferenceEquals(owner, _owner) || !ReferenceEquals(proof, _current) || receipt != _receipt) return;
            valid = owner.Current(receipt);
            if (!valid || !ReferenceEquals(owner, _owner) || !ReferenceEquals(proof, _current) || receipt != _receipt) return;
            var parent = owner._view.Template?.FindName("ImageLayers", owner._view) as Panel;
            if (parent is null) return;
            var previous = _image.Parent as Panel ?? _installedParent;
            if (previous is not null && !ReferenceEquals(previous, parent)) previous.Children.Remove(_image);
            if (!ReferenceEquals(owner, _owner) || !ReferenceEquals(proof, _current) || receipt != _receipt) return;
            owner._view.AddImageLayer(_image);
            if (ReferenceEquals(owner, _owner) && ReferenceEquals(proof, _current) && receipt == _receipt) _installedParent = _image.Parent as Panel;
            }
        }
        internal void RefreshCurrentness()
        {
            var owner = _owner; var receipt = _receipt; var proof = _current; var attempt = _attempt;
            if (owner is null || receipt is null) return;
            var valid = owner.Current(receipt) && proof?.Invoke() == true;
            if (!valid && ReferenceEquals(owner, _owner) && attempt == _attempt && ReferenceEquals(proof, _current)) RetireFrame();
        }
        internal void RetireFrame()
        {
            var attempt = ++_attempt; _revision = -1; _receipt = null; _current = null;
            var owner = _owner; var parent = _image.Parent as Panel ?? _installedParent; _installedParent = null;
            ParameterCleanup.Run(new Action[] { () => _image.Source = null,
                () => { if (attempt == _attempt && ReferenceEquals(owner, _owner)) parent?.Children.Remove(_image); } });
        }
        public void Clear()
        {
            var owner = _owner; if (owner is null) return; owner._view.Dispatcher.VerifyAccess(); RetireFrame();
        }
        public void Dispose()
        {
            var owner = _owner; if (owner is null) return; owner._view.Dispatcher.VerifyAccess();
            _owner = null; ++_attempt; _receipt = null; _current = null; var parent = _image.Parent as Panel ?? _installedParent; _installedParent = null;
            ParameterCleanup.Run(new Action[] { () => _image.Source = null, () => parent?.Children.Remove(_image), () => owner._layers.Remove(this) });
        }
    }
}
