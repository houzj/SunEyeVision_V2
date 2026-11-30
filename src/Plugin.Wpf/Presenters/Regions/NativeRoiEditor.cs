using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using SunEyeVision.Plugin.Wpf.Adapters.Regions;
using SunEyeVision.Plugin.Wpf.Native.Common.Localization;
using SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamTabControl;
using SunEyeVision.Plugin.Wpf.Native.Display.PresentationControls;
using Numbers=SunEyeVision.Plugin.Wpf.Native.Numeric.ParameterPresentation.ParamTabControl;

namespace SunEyeVision.Plugin.Wpf.Presenters.Regions;

/// <summary>Original Box selector branch, expand namescope and five-field parameter stack.</summary>
public sealed class NativeRoiEditor : Decorator,IDisposable
{
    private sealed record Input(Numbers.SliderArrangeFloat View,Numbers.NumericControl Leaf,TextBox Text)
    {internal string Baseline="";internal string? Raw;}
    private readonly List<Input> _inputs=new();
    private readonly NativePolygonRoiInputs _polygon;
    private NativeRoiSession? _session;
    private NativeRoiSession? _projectedSession;
    private NativeRoiProjection? _projectedItem;
    private RoiEditStamp? _projectedStamp;
    private IDisposable? _registration;
    private NativeMessageBox? _drawLimitWarning;
    private bool _disposed,_projecting,_committing;
    private long _generation;
    private long _uiGeneration;
    private DispatcherOperation? _resume;
    private bool _suspended;
    private string?[]? _savedRaw;
    private NativeMessageBox? _drawFeedbackWarning;
    public RoiSelectControl NativeView {get;}=new();
    public string Error {get;private set;}="";
    public bool HasInvalidText=>Error.Length!=0;
    public bool HasPendingEdits=>!_disposed&&(_savedRaw?.Any(raw=>raw is not null)==true||_inputs.Any(input=>input.Raw is not null||DisplayBaseline(input)!=input.Baseline)||_polygon.HasPendingEdits);
    public NativeRoiPendingInput? CapturePendingInput()
    {
        if(_disposed||_session is not {} session||CurrentItem is not {} item||!HasPendingEdits)return null;
        var raw=_savedRaw??_inputs.Select(input=>input.Raw??(DisplayBaseline(input)!=input.Baseline?input.Text.Text:null)).ToArray();
        return new(this,session,item,raw,_polygon.CapturePending());
    }
    public bool RestorePendingInput(NativeRoiPendingInput pending)
    {
        if(_disposed||!ReferenceEquals(pending.Owner,this)||_session is not {IsCurrent:true} session||CurrentItem is not {} item
            ||pending.Group!=item.Group||pending.Id!=item.Id||pending.OriginalStamp.ScopeId!=session.Stamp.ScopeId
            ||!item.MatchesGeometry(pending.Geometry,item.AcceptedGeometry))return false;
        _projecting=true;
        try
        {
            AttachInputs();
            if(_inputs.Count!=0&&pending.Raw.Length!=_inputs.Count)return false;
            if(!_polygon.RestorePending(pending.PolygonRaw))return false;
            for(var i=0;i<_inputs.Count;i++)if(pending.Raw[i] is {} raw){_inputs[i].Raw=raw;_inputs[i].Text.SetCurrentValue(TextBox.TextProperty,raw);}
            if(_suspended||_inputs.Count==0)_savedRaw=pending.Raw.ToArray();
        }
        finally{_projecting=false;}
        PendingChanged?.Invoke();return true;
    }
    public Func<bool>? PrepareInteraction {get;set;}
    public Func<string?>? InteractionFailureText {get;set;}
    /// <summary>阻断来自显示选择（非输入图）时为真：按钮点击不弹框，提示延迟到图像落笔。</summary>
    public bool DeferInteractionFeedback {get;set;}
    private void OnPreparingFocus(object sender,KeyboardFocusChangedEventArgs args)
    {if(!_disposed&&!_projecting&&!_committing&&PrepareInteraction?.Invoke()==false)args.Handled=true;}
    public string? Title {get;set;}
    public bool AllowUnboundFullDomain {get;set;}=true;
    public bool PolygonOnly {get;set;}
    /// <summary>
    /// 本编辑器负责的区域组名（原厂每个 <c>ROISelecter</c> 各持一份 <c>CurROIData</c>，
    /// ROI 区与屏蔽区互不串值，见 <c>ROISelecter.cs:258</c>、<c>ROISelecter_Extern.cs:5</c>）。
    /// 为空时不过滤（兼容设计期单编辑器样例）。
    /// </summary>
    public string? Group {get;set;}
    /// <summary>
    /// 用户点选的形状按钮（原厂 <code>ROISelecter</code> 的 <c>*A</c> 字段：只表示"点了哪个按钮"，
    /// 与当前 ROI 的实际类型无关；后者由 <c>*Enable_ModuleEnableA</c> 表达）。
    /// </summary>
    public string? SelectedShape {get;private set;}
    internal void SetSelectedShape(string? kind)
    {
        if(SelectedShape==kind)return;
        SelectedShape=kind;
        // 原厂 SelectNone()（ROISelecter.cs:1439-1460）一次清空全部按钮态，这里由单值表达，整组通知。
        switch(NativeView.DataContext)
        {
            case Context context:context.RaiseSelectionChanged();break;
            case UnboundContext unbound:unbound.RaiseShapesChanged();break;
        }
    }
    internal void SelectNoneShape()=>SetSelectedShape(null);
    /// <summary>本组当前选中的区域；选中项属于其它组时返回 null，等价原厂各控件独立的 <c>CurROIData</c>。</summary>
    private NativeRoiProjection? CurrentItem
        =>_session is {} session&&session.CurROIData is {} item&&(Group is null||string.Equals(item.Group,Group,StringComparison.Ordinal))?item:null;
    /// <summary>允许绘制的形状集合，对应原厂 ROISelection；为空时退回按 PolygonOnly 的默认。</summary>
    public IReadOnlyList<string> AvailableShapes {get;private set;}=Array.Empty<string>();
    /// <summary>按声明设置可绘制形状，并让工具条按钮可见性重算。</summary>
    public void SetAvailableShapes(IReadOnlyList<string>? shapes)
    {
        AvailableShapes=shapes?.ToArray()??Array.Empty<string>();
        // 未绑定与已绑定两种上下文都持有形状选择，任一在用时都要重算。
        switch(NativeView.DataContext)
        {
            case UnboundContext unbound:unbound.RaiseShapesChanged();break;
            case Context bound:bound.RaiseShapesChanged();break;
        }
    }
    public bool UnboundFullDomain {get;set;}
    // 原厂两段式：阻断态（无 session）点形状按钮仍呈现选中样式（用户实机对照）。
    // UnboundContext 每次 Bind(null) 都会重建，选中态必须落在 owner 上才能跨重建保持。
    internal string? UnboundShape {get;set;}
    /// <summary>
    /// 未绑定会话时「整图」按钮的选中态（原厂 <c>FullScreenA</c>）：只有用户点过才为真，
    /// 不能由 FullDomain 覆盖度推导（<code>ROISelecter.cs:72,282-296</code>：FullScreen 字段除点击外无赋值）。
    /// </summary>
    internal bool UnboundFullScreen {get;set;}
    /// <summary>
    /// 原厂 RoiSelecter 的选中形状：有绘制会话时取当前绘制种类，无会话时取阻断态选中项。
    /// 供运行参数页的「颜色区域选择」行与基本参数页的 ROI 行共用同一份状态。
    /// </summary>
    public string? ActiveShape=>_session is {} session?session.ActiveDraw?.Kind:UnboundShape;
    /// <summary>形状状态变化（点按钮或会话开始/结束绘制）。</summary>
    public event Action? ShapeChanged;
    /// <summary>
    /// 原厂 RoiSelecter 的点击语义：同一形状再点取消，其余开始绘制该形状；
    /// 无会话时只改选中样式（两段式，等图像落定时按选中形状起画）。
    /// </summary>
    public bool ToggleShape(string kind)
    {
        if(_disposed||string.IsNullOrWhiteSpace(kind))return false;
        if(_session is not {} session||!session.IsCurrent)
        {
            var next=string.Equals(UnboundShape,kind,StringComparison.Ordinal)?null:kind;
            if(string.Equals(UnboundShape,next,StringComparison.Ordinal))return false;
            UnboundShape=next;if(next is not null)UnboundFullScreen=false;RaiseShapeChanged();return true;
        }
        session.ValueChangedCommand.Execute(ToRoiType(kind));
        RaiseShapeChanged();return true;
    }
    internal static Native.Dependencies.ParameterSchema.ParamTab.RoiType ToRoiType(string kind)=>kind switch
    {
        "rectangle"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.Box,
        "annulus"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.SectorRing,
        "sector"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.Sector,
        "over-sector"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.OverSector,
        "uro-box"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.UroBox,
        "line-box"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.LineBox,
        "seq-box"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.SeqBox,
        "polygon-caliper"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.PolygonCaliper,
        "sector-caliper"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.SectorCaliper,
        "circle-caliper"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.CircleCaliper,
        "line-caliper"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.LineCaliper,
        "point"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.Point,
        "line"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.Line,
        "circle"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.CircleMes,
        "polygon"=>Native.Dependencies.ParameterSchema.ParamTab.RoiType.Polygon,
        _=>throw new NotSupportedException("该原绘制类型尚未接入："+kind)
    };
    private void RaiseShapeChanged()
    {
        ShapeChanged?.Invoke();
        switch(NativeView.DataContext)
        {
            case UnboundContext unbound:unbound.RaiseShapesChanged();break;
            case Context bound:bound.RaiseShapesChanged();break;
        }
    }
    public event Action? PendingChanged;
    private void OnPendingChanged(object sender,TextChangedEventArgs args)
    {if(!_disposed&&!_projecting&&!_committing&&!_suspended)PendingChanged?.Invoke();}
    public NativeRoiEditor()
    {
        PreviewGotKeyboardFocus+=OnPreparingFocus;
        AddHandler(System.Windows.Controls.Primitives.TextBoxBase.TextChangedEvent,new TextChangedEventHandler(OnPendingChanged));
        _polygon=new(NativeView,()=>!_disposed&&!_projecting&&!_suspended&&(IsLoaded||System.ComponentModel.DesignerProperties.GetIsInDesignMode(this)));
        Language=XmlLanguage.GetLanguage("en-US");Child=NativeView;
        NativeView.LayoutUpdated+=OnLayout;PreviewKeyDown+=OnKey;Loaded+=OnLoaded;Unloaded+=OnUnloaded;
        // 原厂 ROISelecter.cs:214-227：CustomVisible=false 时停止绘制，不是只把行收起。
        IsVisibleChanged+=(_,_)=>{if(!IsVisible)_session?.CancelDraw();};
    }
    public void Bind(NativeRoiSession? session)
    {
        Dispatcher.VerifyAccess();if(_disposed)throw new ObjectDisposedException(nameof(NativeRoiEditor));
        CloseDrawLimitWarning();CloseDrawFeedbackWarning();
        _resume?.Abort();_resume=null;_savedRaw=null;_suspended=false;_registration?.Dispose();_registration=null;
        if(_session is not null){_session.Changed-=Project;_session.PropertyChanged-=OnDrawStateChanged;_session.DrawLimitReached-=ShowDrawLimitWarning;}
        _session=session;_projectedSession=null;_projectedItem=null;_projectedStamp=null;
        if(session is not null){UnboundShape=null;UnboundFullScreen=false;}
        if(session is not null){_registration=session.RegisterEditorCommit(()=>TryCommitPending());session.Changed+=Project;session.PropertyChanged+=OnDrawStateChanged;session.DrawLimitReached+=ShowDrawLimitWarning;}
        Project();
    }
    private void ShowDrawLimitWarning(NativeRoiSession session)
    {
        bool Current() => !_disposed && !_suspended && IsLoaded && IsVisible
            && ReferenceEquals(_session, session) && session.IsCurrent;
        if (_drawLimitWarning is not null || !Current() || Window.GetWindow(this) is not { IsVisible: true } owner)
            return;

        void CloseWhenHidden(object sender, DependencyPropertyChangedEventArgs args)
        {
            if (!IsVisible)
                CloseDrawLimitWarning();
        }

        IsVisibleChanged += CloseWhenHidden;
        session.InteractionRetiring += CloseDrawLimitWarning;
        try
        {
            NativeMessageBox.ShowOwnedWarning(owner,
                AppLocalizationService.GetLang("Lang_RoiMaxNumLimit", "已超配置ROI数量的最大上限"),
                warning => _drawLimitWarning = warning, Current,
                AppLocalizationService.GetLang("Lang_ParamSet", "参数设置"));
        }
        finally
        {
            session.InteractionRetiring -= CloseDrawLimitWarning;
            IsVisibleChanged -= CloseWhenHidden;
            _drawLimitWarning = null;
        }
    }
    private void CloseDrawLimitWarning()
    {
        var warning = _drawLimitWarning;
        _drawLimitWarning = null;
        if (warning?.IsVisible == true)
            warning.Close();
    }
    private void CloseDrawFeedbackWarning()
    {
        var warning=_drawFeedbackWarning;_drawFeedbackWarning=null;
        if(warning?.IsVisible==true)warning.Close();
    }
    public void ShowInteractionFeedback()
    {
        if(_disposed||!IsLoaded||!IsVisible||_drawFeedbackWarning is not null
            ||Window.GetWindow(this) is not {IsVisible:true} owner)return;
        var message=InteractionFailureText?.Invoke()
            ??AppLocalizationService.GetLang("RoiDrawTips","无效的绘制操作：请检查绘制图像是否为模块的输入图像");
        NativeMessageBox.ShowOwnedWarning(owner,message,warning=>_drawFeedbackWarning=warning,
            ()=>!_disposed&&IsLoaded&&IsVisible&&ReferenceEquals(Window.GetWindow(this),owner),
            AppLocalizationService.GetLang("Lang_ParamSet","参数设置"));
    }
    private void Project()=>Project(false);
    private void OnDrawStateChanged(object? sender,System.ComponentModel.PropertyChangedEventArgs args)
    {
        if(_disposed||!ReferenceEquals(sender,_session))return;
        if(args.PropertyName!=nameof(NativeRoiSession.ActiveDraw))return;
        if(NativeView.DataContext is Context context)context.RefreshTools();
        // 绘制开始/结束都会改变选中形状，运行参数页的形状行要跟着走。
        ShapeChanged?.Invoke();
    }
    private void Project(bool force)
    {
        if(_disposed)return;
        if (_drawLimitWarning is not null && _session?.IsCurrent != true)
            CloseDrawLimitWarning();
        // Same-root rejection/no-op notifications must not erase the active raw transaction.
        // Explicit Bind resets this lease; a changed version/selection still projects immediately.
        if(!force&&_committing&&_session?.IsCurrent==true&&ReferenceEquals(_projectedSession,_session)
            &&_projectedStamp==_session.Stamp&&ReferenceEquals(_projectedItem,CurrentItem))return;
        _generation++;_resume?.Abort();_resume=null;_savedRaw=null;_suspended=!(IsLoaded||System.ComponentModel.DesignerProperties.GetIsInDesignMode(this));_projecting=true;
        try
        {
            Error="";foreach(var input in _inputs)input.Raw=null;
            var session=_session;
            _polygon.Bind(session,session?.CurROIData as NativePolygonRoiProjection);
            NativeView.IsEnabled=session?.IsCurrent==true||session is null&&PrepareInteraction is not null;
            NativeView.ImageWidth=session?.ImageWidth??0;NativeView.ImageHeight=session?.ImageHeight??0;
            NativeView.DataContext=session is null?(PrepareInteraction is null?null:new UnboundContext(this,_generation)):new Context(this,session,_generation,CurrentItem);
            NativeView.ApplyTemplate();NativeView.UpdateLayout();AttachInputs();
            foreach(var input in _inputs)input.Baseline=DisplayBaseline(input);
            _projectedSession=session;_projectedItem=session?.CurROIData;_projectedStamp=session?.IsCurrent==true?session.Stamp:null;
        }
        finally{_projecting=false;}
    }
    private void OnLayout(object? sender,EventArgs args){if(!_disposed&&!_projecting&&!_committing)AttachInputs();}
    private void OnLoaded(object sender,RoutedEventArgs args)
    {
        if(!ReferenceEquals(args.OriginalSource,this)||_disposed)return;
        // Replace only the command lease; keep the same raw input and parameter stack.
        var session=_session;var item=session?.CurROIData;
        var raw=_savedRaw??_inputs.Select(input=>input.Raw).ToArray();_savedRaw=raw;_suspended=true;
        _projecting=true;
        try
        {
            NativeView.DataContext=session is null?(PrepareInteraction is null?null:new UnboundContext(this,_generation)):new Context(this,session,_generation,CurrentItem);
            NativeView.UpdateLayout();AttachInputs();
            for(var i=0;i<Math.Min(raw.Length,_inputs.Count);i++)
                if(raw[i] is {} value){_inputs[i].Raw=value;_inputs[i].Text.SetCurrentValue(TextBox.TextProperty,value);}
        }
        finally{_projecting=false;}
        var uiGeneration=_uiGeneration;var generation=_generation;
        _resume?.Abort();
        _resume=Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle,new Action(()=>
        {
            if(_disposed||!IsLoaded||uiGeneration!=_uiGeneration||generation!=_generation||!ReferenceEquals(session,_session)||!ReferenceEquals(item,session?.CurROIData))return;
            _resume=null;_projecting=true;
            try{for(var i=0;i<Math.Min(raw.Length,_inputs.Count);i++)if(raw[i] is {} value){_inputs[i].Raw=value;_inputs[i].Text.SetCurrentValue(TextBox.TextProperty,value);}}
            finally{_projecting=false;_suspended=false;_savedRaw=null;}
        }));
    }
    private void OnUnloaded(object sender,RoutedEventArgs args)
    {
        if(!ReferenceEquals(args.OriginalSource,this)||_disposed)return;
        if(!_suspended)_savedRaw=_inputs.Select(input=>input.Raw).ToArray();_suspended=true;
        CloseDrawLimitWarning();CloseDrawFeedbackWarning();
        _polygon.Suspend();_uiGeneration++;_resume?.Abort();_resume=null;
        _projecting=true;
        try{foreach(var input in _inputs)((ComboBox)input.View.FindName("CBox")).SetCurrentValue(ComboBox.IsDropDownOpenProperty,false);}
        finally{_projecting=false;}
    }
    private void AttachInputs()
    {
        _polygon.Attach();
        var views=Descendants<Numbers.SliderArrangeFloat>(NativeView).ToArray();
        if(views.SequenceEqual(_inputs.Select(input=>input.View)))return;
        foreach(var input in _inputs){input.Text.TextChanged-=OnText;input.Leaf.Loaded-=OnLeafLoaded;}
        _inputs.Clear();
        foreach(var view in views)
        {
            view.ApplyTemplate();var leaf=view.EnsureTemplateInputs().Left;
            var text=(TextBox)leaf.FindName("ValueText");
            var input=new Input(view,leaf,text);input.Baseline=DisplayBaseline(input);_inputs.Add(input);
            text.TextChanged+=OnText;leaf.Loaded+=OnLeafLoaded;
        }
    }
    private void OnLeafLoaded(object sender,RoutedEventArgs args)
    {
        var input=_inputs.SingleOrDefault(input=>ReferenceEquals(input.Leaf,sender));
        if(input?.Raw is {} raw){_projecting=true;try{input.Text.SetCurrentValue(TextBox.TextProperty,raw);}finally{_projecting=false;}}
    }
    private void OnText(object sender,TextChangedEventArgs args)
    {
        if(_projecting||_committing||_suspended)return;
        var input=_inputs.SingleOrDefault(input=>ReferenceEquals(input.Text,sender));
        if(input is not null&&input.Text.IsKeyboardFocused){input.Raw=input.Text.Text==input.Baseline?null:input.Text.Text;Error="";}
    }
    private static string DisplayBaseline(Input input)=>input.View.StartValue.ToString(BindingOperations.GetBinding(input.Leaf,Numbers.NumericControl.TextProperty)?.StringFormat??"0.00",CultureInfo.InvariantCulture);
    public bool TryCommitPending()
    {
        if(_disposed||_committing||_session?.IsCurrent!=true)return false;
        var session=_session;
        if(CurrentItem is not {} item)return _inputs.All(input=>input.Raw is null);
        if(item is NativePolygonRoiProjection)
        {
            var polygonGeneration=_generation;_committing=true;
            try
            {
                var accepted=_polygon.TryCommit();
                if(!_disposed&&polygonGeneration==_generation&&ReferenceEquals(_session,session)&&ReferenceEquals(CurrentItem,item))
                {Error=_polygon.Error;if(accepted)Project(true);}
                return accepted;
            }
            finally{_committing=false;}
        }
        AttachInputs();if(_inputs.Count==0)return true;
        var fields=item.Fields;
        if(_inputs.Count!=fields.Count){Error="原区域参数栈缺少真实数值字段。";return false;}
        var inputs=_inputs.ToArray();var accepting=false;var generation=_generation;var uiGeneration=_uiGeneration;
        bool Current()=>!_disposed&&generation==_generation&&uiGeneration==_uiGeneration&&ReferenceEquals(session,_session)
            &&session.IsCurrent&&ReferenceEquals(item,CurrentItem);
        var changed=new Dictionary<int,double>();var raw=(_savedRaw??inputs.Select(input=>input.Raw).ToArray()).ToArray();
        if(raw.Length!=inputs.Length){Error="区域原文与当前参数栈不匹配。";return false;}
        _committing=true;
        try
        {
            // Parse the whole dirty group before updating any of the three original binding layers.
            for(var i=0;i<fields.Count;i++)
            {
                if(raw[i] is not {} value)continue;
                if(!double.TryParse(value,NumberStyles.Float,CultureInfo.InvariantCulture,out var number)||!double.IsFinite(number)
                    ||number<inputs[i].View.Minimum||number>inputs[i].View.Maximum)
                    throw new ArgumentException("请输入原Box范围内的有限数值。");
                changed.Add(i,number);
            }
            // Native arrows/sliders update StartValue before their final command, rather than typing text.
            for(var i=0;i<fields.Count;i++)
                if(raw[i] is null&&DisplayBaseline(inputs[i])!=inputs[i].Baseline)
                    changed[i]=inputs[i].View.StartValue;
            if(changed.Count==0){item.Cancel();return Current();}
            item.Cancel();if(!Current())return false;
            foreach(var (i,value) in changed)
            {
                var input=inputs[i];input.Text.SetCurrentValue(TextBox.TextProperty,raw[i]??value.ToString("F2",CultureInfo.InvariantCulture));
                if(!Current())return false;
                var inner=input.Text.GetBindingExpression(TextBox.TextProperty)??throw new ArgumentException("原Box内层文字绑定缺失。");
                inner.UpdateSource();if(!Current())return false;
                var middle=input.Leaf.GetBindingExpression(Numbers.NumericControl.TextProperty)??throw new ArgumentException("原Box数值绑定缺失。");
                middle.UpdateSource();if(!Current())return false;
                input.View.SetCurrentValue(Numbers.SliderArrangeBase.StartValueProperty,value);if(!Current())return false;
                var outer=BindingOperations.GetBindingExpressionBase(input.View,Numbers.SliderArrangeBase.StartValueProperty);
                if(outer is null||outer.Status!=BindingStatus.Active)
                    throw new ArgumentException("原Box外层几何绑定缺失或失效。");
                if(fields[i].MultiBinding&&outer is MultiBindingExpression multi)multi.UpdateSource();
                else if(!fields[i].MultiBinding&&outer is BindingExpression single)single.UpdateSource();
                else throw new ArgumentException("原Box外层几何绑定类型不符。");
                if(!Current())return false;
                if(Validation.GetHasError(input.Text)||Validation.GetHasError(input.Leaf)||Validation.GetHasError(input.View))
                    throw new ArgumentException("原Box数值绑定校验未通过。");
            }
            if(!Current())return false;
            // Keep unedited high precision components from the authoritative record.
            item.Cancel();if(!Current())return false;item.StageFields(changed);if(!Current())return false;
            accepting=true;
            if(!session.TryCommit(item)){if(Current()){Error=session.Error;RestoreRaw(raw,item);}return false;}
            if(!_disposed&&generation==_generation)Project(true);
            return true;
        }
        catch(Exception error)when(!accepting&&(error is ArgumentException or FormatException or OverflowException))
        {item.Cancel();if(Current()){Error=error.Message;RestoreRaw(raw,item);}return false;}
        finally{try{if(!accepting)item.Cancel();}finally{_committing=false;}}
    }
    private void RestoreRaw(string?[] raw,NativeRoiProjection item)
    {
        var session=_session;var generation=_generation;var uiGeneration=_uiGeneration;var inputs=_inputs.ToArray();
        bool Current()=>!_disposed&&generation==_generation&&uiGeneration==_uiGeneration&&ReferenceEquals(session,_session)
            &&session?.IsCurrent==true&&ReferenceEquals(CurrentItem,item);
        if(!Current()||raw.Length!=inputs.Length)return;_projecting=true;
        try
        {
            foreach(var input in inputs)
            {
                var binding=BindingOperations.GetBindingExpressionBase(input.View,Numbers.SliderArrangeBase.StartValueProperty);
                if(binding is BindingExpression single)single.UpdateTarget();else if(binding is MultiBindingExpression multi)multi.UpdateTarget();
                if(!Current())return;
            }
            for(var i=0;i<inputs.Length;i++)if(raw[i] is {} value)
            {
                inputs[i].Raw=value;inputs[i].Text.SetCurrentValue(TextBox.TextProperty,value);if(!Current())return;
            }
        }
        finally{_projecting=false;}
    }
    private void OnKey(object sender,KeyEventArgs args)
    {
        if(args.Key!=Key.Enter||(!_inputs.Any(input=>input.Text.IsKeyboardFocused)&&!_polygon.HasFocus))return;
        args.Handled=true;
        if(TryCommitPending())
        {foreach(var input in _inputs)((ComboBox)input.View.FindName("CBox")).SetCurrentValue(ComboBox.IsDropDownOpenProperty,false);Keyboard.ClearFocus();}
    }
    public void Dispose()
    {
        if(_disposed)return;_disposed=true;_generation++;_resume?.Abort();_resume=null;_savedRaw=null;
        CloseDrawLimitWarning();CloseDrawFeedbackWarning();
        _registration?.Dispose();_registration=null;if(_session is not null){_session.Changed-=Project;_session.PropertyChanged-=OnDrawStateChanged;_session.DrawLimitReached-=ShowDrawLimitWarning;}
        _session=null;_projectedSession=null;_projectedItem=null;_projectedStamp=null;NativeView.LayoutUpdated-=OnLayout;PreviewKeyDown-=OnKey;Loaded-=OnLoaded;Unloaded-=OnUnloaded;
        foreach(var input in _inputs){input.Text.TextChanged-=OnText;input.Leaf.Loaded-=OnLeafLoaded;}
        PreviewGotKeyboardFocus-=OnPreparingFocus;
        RemoveHandler(System.Windows.Controls.Primitives.TextBoxBase.TextChangedEvent,new TextChangedEventHandler(OnPendingChanged));PrepareInteraction=null;InteractionFailureText=null;PendingChanged=null;CloseDrawFeedbackWarning();
        _inputs.Clear();_polygon.Dispose();NativeView.DataContext=null;Child=null;
    }
    private static IEnumerable<T> Descendants<T>(DependencyObject root)where T:DependencyObject
    {
        for(var i=0;i<VisualTreeHelper.GetChildrenCount(root);i++)
        {var child=VisualTreeHelper.GetChild(root,i);if(child is T match)yield return match;foreach(var nested in Descendants<T>(child))yield return nested;}
    }
    // This is only an original-toolbox command route. It contains no image or editable geometry.
    private sealed class UnboundContext : System.ComponentModel.INotifyPropertyChanged
    {
        private readonly NativeRoiEditor _owner;
        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
        public UnboundContext(NativeRoiEditor owner,long generation)
        {
            _owner=owner;
            ValueChangedCommand=new RequestCommand(()=>!owner._disposed&&!owner._projecting&&!owner._suspended&&owner.IsLoaded&&generation==owner._generation,
                // 原厂两段式（用户实机对照）：显示图不是输入图时点形状按钮只选中不弹框，
                // 提示延迟到用户在图像上落笔时（owner 经图像点击通道触发）。
                value=>{if(owner.PrepareInteraction?.Invoke()==true&&owner.NativeView.DataContext is Context current)current.ValueChangedCommand.Execute(value);else if(!owner.DeferInteractionFeedback)owner.ShowInteractionFeedback();},owner.ShowInteractionFeedback);
        }
        public object? CurROIData=>null;
        public bool IsHaveData=>false;
        // 图标态 = 「该形状当前有 ROI」（原厂 <code>ROISelecter.cs:1697-1710,1731-1799</code>：按当前生效 ROI 的
        // 类型点亮，列表为空则只亮整图）。未绑定会话时没有任何已绘制 ROI，所以各形状恒为 false；
        // 绑定会话后由 NativeRoiSession 的 XxxEnable_ModuleEnableA 按选中 ROI 给出。
        public bool BoxEnable_ModuleEnableA=>false;
        public bool SectorEnable_ModuleEnableA=>false;
        public bool SectorRingEnable_ModuleEnableA=>false;
        public bool PolygonEnable_ModuleEnableA=>false;
        public bool OverSectorEnable_ModuleEnableA=>false;
        public bool UroBoxEnable_ModuleEnableA=>false;
        public bool LineBoxEnable_ModuleEnableA=>false;
        public bool SeqBoxEnable_ModuleEnableA=>false;
        public bool PolygonCaliperEnable_ModuleEnableA=>false;
        public bool SectorCaliperEnable_ModuleEnableA=>false;
        public bool CircleCaliperEnable_ModuleEnableA=>false;
        public bool LineCaliperEnable_ModuleEnableA=>false;
        public bool PointEnable_ModuleEnableA=>false;
        public bool LineEnable_ModuleEnableA=>false;
        public bool CircleMesEnable_ModuleEnableA=>false;
        // 形状选中态以 owner.UnboundShape 为单一事实源（radio 互斥），跨 Bind(null) 重建保持；
        // kind 取值与 session 侧 ActiveDraw.Kind 一致。
        public bool BoxA {get=>_owner.UnboundShape=="rectangle";set=>SetShape("rectangle",value);}
        public bool SectorA {get=>_owner.UnboundShape=="sector";set=>SetShape("sector",value);}
        public bool OverSectorA {get=>_owner.UnboundShape=="over-sector";set=>SetShape("over-sector",value);}
        public bool UroBoxA {get=>_owner.UnboundShape=="uro-box";set=>SetShape("uro-box",value);}
        public bool LineBoxA {get=>_owner.UnboundShape=="line-box";set=>SetShape("line-box",value);}
        public bool SeqBoxA {get=>_owner.UnboundShape=="seq-box";set=>SetShape("seq-box",value);}
        public bool PolygonCaliperA {get=>_owner.UnboundShape=="polygon-caliper";set=>SetShape("polygon-caliper",value);}
        public bool SectorCaliperA {get=>_owner.UnboundShape=="sector-caliper";set=>SetShape("sector-caliper",value);}
        public bool CircleCaliperA {get=>_owner.UnboundShape=="circle-caliper";set=>SetShape("circle-caliper",value);}
        public bool LineCaliperA {get=>_owner.UnboundShape=="line-caliper";set=>SetShape("line-caliper",value);}
        public bool PointA {get=>_owner.UnboundShape=="point";set=>SetShape("point",value);}
        public bool LineA {get=>_owner.UnboundShape=="line";set=>SetShape("line",value);}
        public bool CircleMesA {get=>_owner.UnboundShape=="circle";set=>SetShape("circle",value);}
        public bool SectorRingA {get=>_owner.UnboundShape=="annulus";set=>SetShape("annulus",value);}
        public bool PolygonA {get=>_owner.UnboundShape=="polygon";set=>SetShape("polygon",value);}
        // 原厂 RoiSelectControl 的 21 槽位里以下四种也占位（:47、:50、:77、:80），
        // 这里如实记录所选 kind，由绘制层决定是否支持；不伪造"已选中"以外的语义。
        public bool DoubleBoxA {get=>_owner.UnboundShape=="double-box";set=>SetShape("double-box",value);}
        public bool QuadraBoxA {get=>_owner.UnboundShape=="quadra-box";set=>SetShape("quadra-box",value);}
        public bool MatrixCircleA {get=>_owner.UnboundShape=="matrix-circle";set=>SetShape("matrix-circle",value);}
        public bool CoordinateA {get=>_owner.UnboundShape=="coordinate";set=>SetShape("coordinate",value);}
        private void SetShape(string kind,bool value)
        {
            if(_owner.UnboundShape==kind==value)return;
            _owner.UnboundShape=value?kind:null;
            // 形状与整图是同一组单选：选形状即取消整图选中（原厂 DoRadioButton 先 SelectNone 再置自身，:1902-1961）。
            if(value)_owner.UnboundFullScreen=false;
            // 整对象通知：形状集合已从 4 个扩到原厂 15 个，逐属性列名字容易漏。
            PropertyChanged?.Invoke(this,new(null));
        }
        public bool FullScreenEnableA=>_owner.AllowUnboundFullDomain;
        public bool FullScreen_ModuleEnableA=>_owner.UnboundFullDomain;
        public bool FullScreenA
        {
            get=>_owner.UnboundFullScreen;
            set
            {
                if(_owner.UnboundFullScreen==value)return;
                _owner.UnboundFullScreen=value;
                if(value)_owner.UnboundShape=null;
                PropertyChanged?.Invoke(this,new(null));
            }
        }
        public bool IsAvoid=>!_owner.AllowUnboundFullDomain;public bool Is3DROI=>false;
        public string ROISelectionA=>_owner.AvailableShapes.Count!=0
            ?string.Join(" ",_owner.AvailableShapes)
            :_owner.PolygonOnly?"Polygon":"Box SectorRing Sector Polygon";
        internal void RaiseShapesChanged()=>PropertyChanged?.Invoke(this,new(nameof(ROISelectionA)));
        public string DisplayNameA=>_owner.Title??"ROI形状";public string DescriptionA=>DisplayNameA;
        public ICommand ValueChangedCommand {get;}
        public ICommand ROIValueChangedCommand=>ValueChangedCommand;
    }
    private sealed class Context : System.ComponentModel.INotifyPropertyChanged
    {
        private readonly NativeRoiSession _session;
        private readonly NativeRoiEditor _owner;
        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
        private static readonly string[] SelectionNames={nameof(FullScreenA),nameof(BoxA),nameof(SectorRingA),nameof(PolygonA),nameof(SectorA),nameof(UroBoxA),nameof(LineBoxA),nameof(SeqBoxA),nameof(PolygonCaliperA),nameof(SectorCaliperA),nameof(CircleCaliperA),nameof(LineCaliperA),nameof(PointA),nameof(LineA),nameof(CircleMesA)};
        internal void RefreshTools()=>RaiseSelectionChanged();
        internal void RaiseSelectionChanged()
        {
            foreach(var name in SelectionNames)PropertyChanged?.Invoke(this,new(name));
        }
        /// <summary>按钮点选：true 置本形状并互斥，false 仅当自己处于选中时清空（原厂 DoRadioButton，ROISelecter.cs:1902-1961）。</summary>
        private void SelectShape(string kind,bool value)
        {
            if(value)_owner.SetSelectedShape(kind);
            else if(_owner.SelectedShape==kind)_owner.SetSelectedShape(null);
        }
        public Context(NativeRoiEditor owner,NativeRoiSession session,long generation,NativeRoiProjection? item)
        {
            _owner=owner;_session=session;var uiGeneration=owner._uiGeneration;
            ValueChangedCommand=new RequestCommand(()=>!owner._disposed&&!owner._projecting&&!owner._committing&&!owner._suspended&&owner.IsLoaded
                &&uiGeneration==owner._uiGeneration&&generation==owner._generation&&ReferenceEquals(owner._session,session)&&session.IsCurrent,
                value=>
                {
                    try{if(owner.PrepareInteraction?.Invoke()!=false&&!owner._disposed&&!owner._suspended&&uiGeneration==owner._uiGeneration&&ReferenceEquals(owner._session,session)&&session.IsCurrent)session.ValueChangedCommand.Execute(value);else owner.ShowInteractionFeedback();}
                    finally{RefreshTools();}
                },owner.ShowInteractionFeedback);
            ROIValueChangedCommand=new CommitCommand(()=>
            {if(!owner._disposed&&!owner._projecting&&!owner._committing&&!owner._suspended&&owner.IsLoaded&&uiGeneration==owner._uiGeneration&&owner._generation==generation&&ReferenceEquals(owner._session,session)&&ReferenceEquals(_owner.CurrentItem,item))owner.TryCommitPending();});
        }
        public NativeRoiProjection? CurROIData=>_owner.CurrentItem;
        private NativeRoiProjection? Item=>_owner.CurrentItem;
        public bool IsHaveData=>Item is not null;
        public bool BoxEnable_ModuleEnableA=>Item is NativeBoxRoiProjection;
        public bool SectorEnable_ModuleEnableA=>Item is NativeSectorRoiProjection;
        public bool BoxA {get=>_owner.SelectedShape=="rectangle";set=>SelectShape("rectangle",value);}
        public bool SectorA {get=>_owner.SelectedShape=="sector";set=>SelectShape("sector",value);}
        public bool SectorRingEnable_ModuleEnableA=>Item is NativeRingRoiProjection;
        public bool SectorRingA {get=>_owner.SelectedShape=="annulus";set=>SelectShape("annulus",value);}
        public bool OverSectorA {get=>_owner.SelectedShape=="over-sector";set=>SelectShape("over-sector",value);}
        public bool UroBoxA {get=>_owner.SelectedShape=="uro-box";set=>SelectShape("uro-box",value);}
        public bool LineBoxA {get=>_owner.SelectedShape=="line-box";set=>SelectShape("line-box",value);}
        public bool SeqBoxA {get=>_owner.SelectedShape=="seq-box";set=>SelectShape("seq-box",value);}
        public bool PolygonCaliperEnable_ModuleEnableA=>Item is NativePolygonCaliperRoiProjection;
        public bool PolygonCaliperA {get=>_owner.SelectedShape=="polygon-caliper";set=>SelectShape("polygon-caliper",value);}
        public bool SectorCaliperEnable_ModuleEnableA=>Item is NativeSectorCaliperRoiProjection;
        public bool SectorCaliperA {get=>_owner.SelectedShape=="sector-caliper";set=>SelectShape("sector-caliper",value);}
        public bool CircleCaliperEnable_ModuleEnableA=>Item is NativeCircleCaliperRoiProjection;
        public bool CircleCaliperA {get=>_owner.SelectedShape=="circle-caliper";set=>SelectShape("circle-caliper",value);}
        public bool LineCaliperEnable_ModuleEnableA=>Item is NativeLineCaliperRoiProjection;
        public bool LineCaliperA {get=>_owner.SelectedShape=="line-caliper";set=>SelectShape("line-caliper",value);}
        public bool PointEnable_ModuleEnableA=>Item is NativePointRoiProjection;
        public bool PointA {get=>_owner.SelectedShape=="point";set=>SelectShape("point",value);}
        public bool LineEnable_ModuleEnableA=>Item is NativeLineRoiProjection;
        public bool LineA {get=>_owner.SelectedShape=="line";set=>SelectShape("line",value);}
        public bool CircleMesEnable_ModuleEnableA=>Item is NativeCircleMesRoiProjection;
        public bool CircleMesA {get=>_owner.SelectedShape=="circle";set=>SelectShape("circle",value);}
        public bool PolygonEnable_ModuleEnableA=>Item is NativePolygonRoiProjection;
        public bool PolygonA {get=>_owner.SelectedShape=="polygon";set=>SelectShape("polygon",value);}
        // 会话侧尚无这四种形状的绘制实现（NativeRoiScene 无对应成员），槽位存在但恒为未选中；
        // 一旦有工具声明这些形状，需先补会话绘制再放开，不允许静默画不出东西。
        public bool DoubleBoxA{get=>false;set{}}
        public bool QuadraBoxA{get=>false;set{}}
        public bool MatrixCircleA{get=>false;set{}}
        public bool CoordinateA{get=>false;set{}}
        public bool FullScreenEnableA=>!_owner.PolygonOnly&&_session.FullScreenEnableA;
        // 整图只属于主绘制组（原厂 FullScreenEnable 仅在主 ROISelecter 上开启，屏蔽区为 False）。
        public bool FullScreen_ModuleEnableA=>!_owner.PolygonOnly&&_session.FullScreen_ModuleEnableA;
        public bool FullScreenA {get=>!_owner.PolygonOnly&&_session.FullScreenA;set=>_session.FullScreenA=value;}
        public bool Line_ModuleEnableA=>Item is NativeLineRoiProjection;
        public bool Point_ModuleEnableA=>Item is NativePointRoiProjection;
        public bool CircleMes_ModuleEnableA=>Item is NativeCircleMesRoiProjection;
        public bool LineCaliper_ModuleEnableA=>Item is NativeLineCaliperRoiProjection;
        public bool CircleCaliper_ModuleEnableA=>Item is NativeCircleCaliperRoiProjection;
        public bool SectorCaliper_ModuleEnableA=>Item is NativeSectorCaliperRoiProjection;
        public bool PolygonCaliper_ModuleEnableA=>Item is NativePolygonCaliperRoiProjection;
        public bool OverSector_ModuleEnableA=>Item is NativeOverSectorRoiProjection;
        public bool UroBox_ModuleEnableA=>Item is NativeRectVariantRoiProjection v&&v.Kind=="uro-box";
        public bool LineBox_ModuleEnableA=>Item is NativeRectVariantRoiProjection v&&v.Kind=="line-box";
        public bool SeqBox_ModuleEnableA=>Item is NativeRectVariantRoiProjection v&&v.Kind=="seq-box";
        // 屏蔽区固定 Avoid（原厂 ROISelecter_Extern 的 SelectType=Avoid）。
        public bool IsAvoid=>_owner.PolygonOnly||_session.IsAvoid;
        public bool Is3DROI=>false;
        public string ROISelectionA=>_owner.AvailableShapes.Count!=0
            ?string.Join(" ",_owner.AvailableShapes)
            :_owner.PolygonOnly?"Polygon":_session.ROISelectionA;
        internal void RaiseShapesChanged()=>PropertyChanged?.Invoke(this,new(nameof(ROISelectionA)));
        public string DisplayNameA=>_owner.Title??_session.DisplayNameA;
        public string DescriptionA=>_session.DescriptionA;
        public ICommand ValueChangedCommand {get;}
        public ICommand ROIValueChangedCommand {get;}
    }
    private sealed class RequestCommand(Func<bool> current,Action<object?> execute,Action rejected):ICommand
    {
        // 原件 ROI 入口命令保持可点击，当前加载/帧状态由执行体和宿主反馈处理。
        // 将 _suspended 等生命周期状态直接作为 WPF CanExecute 会在初始绑定时
        // 把 ToggleButton 锁死，而当前命令没有 CanExecuteChanged 通知可重新查询。
        public bool CanExecute(object? parameter)=>true;
        public void Execute(object? parameter){if(current())execute(parameter);else rejected();}
        public event EventHandler? CanExecuteChanged{add{}remove{}}
    }
    private sealed class CommitCommand(Action execute):ICommand
    {
        public bool CanExecute(object? parameter)=>true;
        public void Execute(object? parameter)=>execute();
        public event EventHandler? CanExecuteChanged{add{}remove{}}
    }
}
