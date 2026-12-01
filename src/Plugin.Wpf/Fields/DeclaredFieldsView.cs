using SunEyeVision.Plugin.Wpf.Adapters.References;
using SunEyeVision.Plugin.Wpf.Presenters.Numeric;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;
using System.Collections.ObjectModel;
using NativeHost=SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamListView;
using SunEyeVision.Plugin.Wpf.Presenters.References;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Adapters.Resources;
using SunEyeVision.Plugin.Wpf.Adapters.Fields;
using SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation;
using SunEyeVision.Plugin.Wpf.Adapters.Text;
using SunEyeVision.Plugin.Wpf.Presenters.Display;
namespace SunEyeVision.Plugin.Wpf.Fields;

/// <summary>Finite page/section/conditional composition. No workflow access or publication.</summary>
public sealed partial class DeclaredFieldsView : UserControl,IDisposable
{
 private readonly List<DeclaredFieldAccess> _fields=new();
 private readonly Dictionary<string,DeclaredFieldAccess> _fieldsById=new(StringComparer.Ordinal);
 private readonly Dictionary<string,string> _numericModelPages=new(StringComparer.Ordinal);
 private string[] _numericPageKeys=[];
 private readonly Dictionary<string,DeclaredFieldRow> _editors=new(StringComparer.Ordinal);
 private readonly Dictionary<string,FrameworkElement> _rows=new(StringComparer.Ordinal);
 private readonly List<DeclaredRangeRow> _ranges=new();
 private readonly List<DeclaredFieldState> _fieldStates=new();
 private readonly List<NativeGraphicStylePresenter> _displayCompositions=new();
 private bool _disposed;
 private readonly ReferenceWindowOwner? _referenceWindowOwner;
 private readonly bool _ownsReferenceWindowOwner;
 private readonly Dictionary<string,NativeParameterPage> _groups=new(StringComparer.Ordinal);
 private readonly Dictionary<string,NativeParameterGroup> _groupMetadata=new(StringComparer.Ordinal);
 private readonly Dictionary<string,string> _groupPageKeys=new(StringComparer.Ordinal);
 private readonly Dictionary<string,List<Action>> _pendingPageActions=new(StringComparer.Ordinal);
 private readonly HashSet<FrameworkElement> _pendingContent=new(ReferenceEqualityComparer.Instance);
 /// <summary>模式切换时临时折叠的参数行；不改声明可见性，恢复时按原策略重算。</summary>
 private readonly HashSet<FrameworkElement> _modeHidden=new(ReferenceEqualityComparer.Instance);
 private readonly Dictionary<string,Action> _pageBuilders=new(StringComparer.Ordinal);
 private readonly HashSet<string> _builtPages=new(StringComparer.Ordinal);
 private readonly Action<string,DeclaredFieldsView>? _pageBuilt;
 private readonly Dictionary<string,(long RowsMs,long LayoutMs)> _lastBuildStageMs=new(StringComparer.Ordinal);
 private readonly Dictionary<string,long> _lastFieldBuildMs=new(StringComparer.Ordinal);
 // PROBE-KEEP：编辑器构造/选项装配二级计时，用于确认单字段成本构成（构造 vs 选项 vs 行装配）。
 private readonly Dictionary<string,long> _editorCtorMs=new(StringComparer.Ordinal);
 private readonly Dictionary<string,long> _editorOptionsMs=new(StringComparer.Ordinal);
 private readonly Dictionary<string,long> _rowAssemblyMs=new(StringComparer.Ordinal);
 private readonly List<(string Stage,long Ms)> _ctorMarks=new();
 private readonly Dictionary<string,string> _templateKinds=new(StringComparer.Ordinal);
 /// <summary>VM 对齐模板键（原厂 DataTemplate 键），供工具组合和生产探针复核，不保存参数值。</summary>
 public IReadOnlyDictionary<string,string> TemplateKinds=>_templateKinds;
 /// <summary>PROBE-KEEP：构造分段里程碑（资源/状态/访问器与页分组/收口），供宿主探针输出。活引用：页构建触发早于构造收口。</summary>
 public IReadOnlyList<(string Stage,long Ms)> ConstructionStages=>_ctorMarks;
 /// <summary>PROBE-KEEP：最近一次页构建的分段耗时（行控件创建/行装配布局），供宿主探针输出。</summary>
 public IReadOnlyDictionary<string,(long RowsMs,long LayoutMs)> LastBuildStageMs=>_lastBuildStageMs;
 public IReadOnlyDictionary<string,long> LastFieldBuildMs=>_lastFieldBuildMs;
 /// <summary>PROBE-KEEP：单字段编辑器构造耗时（含模板应用）。</summary>
 public IReadOnlyDictionary<string,long> LastEditorCtorMs=>_editorCtorMs;
 /// <summary>PROBE-KEEP：单字段编辑器选项装配耗时（文本表达式/图像来源）。</summary>
 public IReadOnlyDictionary<string,long> LastEditorOptionsMs=>_editorOptionsMs;
 /// <summary>PROBE-KEEP：单字段行装配耗时（边距绑定 + 行对象 + 入列）。</summary>
 public IReadOnlyDictionary<string,long> LastRowAssemblyMs=>_rowAssemblyMs;
 private readonly List<(NativeParameterPage Page,NativeHost Host)> _pages=new();
 /// <summary>整页内容页：原厂 DataTemplate 根承载，独占 Tab 内容区，不建原生参数行。</summary>
 private readonly IReadOnlyDictionary<string,FrameworkElement>? _pageContents;
 private readonly Dictionary<FrameworkElement,(NativeParameterPage Page,NativeParameterRow Row)> _positions=new();
 private readonly List<NativeAdvancedPresenter> _advanced=new();
 private readonly Dictionary<FrameworkElement,(NativeAdvancedPresenter? Advanced,FieldCondition? Condition)> _visibility=new();
 private readonly Dictionary<FrameworkElement,bool> _appliedVisibility=new(ReferenceEqualityComparer.Instance);
 private long _visibilityVersion;
 private bool _updatingVisibility,_visibilityPending;
 private long _visibilityElapsedMs;
 private int _visibilityUpdateCount;
 public long VisibilityElapsedMs=>_visibilityElapsedMs;
 public int VisibilityUpdateCount=>_visibilityUpdateCount;
 private readonly List<NativeParameterRow> _parameterRows=new();
 private readonly Dictionary<string,(FieldCondition Primary,FieldCondition? Alternative)> _fieldConditions=new(StringComparer.Ordinal);
 private readonly ParamsTabUserControl? _host;
 private readonly ParamTabHostModel? _hostModel;
 private NativeTabHeaderTextScope? _tabTextScope;
 private readonly List<string> _tabKeys=new();
 private string? _lastChangedPage;
 private readonly Dictionary<string,System.Collections.ObjectModel.ObservableCollection<object>> _pageSlots=new(StringComparer.Ordinal);
 internal string? SelectedPageKey => _hostModel is {TabsA.Count:>0} model&&model.TabIndex>=0&&model.TabIndex<model.TabsA.Count?model.TabsA[model.TabIndex].NameA:null;
 public int SelectedPageIndex
 {
  get=>_hostModel?.TabIndex??-1;
  set
  {
   // 零页时没有可选中项（TabIndex 保持 -1），任何索引都不成立，直接忽略：
   // 零字段工具的设置视图会合法地带着默认索引 0 重建。
   if(_hostModel is null||_hostModel.TabsA.Count==0)return;
   if(value<0||value>=_hostModel.TabsA.Count)throw new ArgumentOutOfRangeException(nameof(value));
   _hostModel.TabIndex=value;
   RealizePage(_tabKeys[value]);
  }
 }
 public bool HasInvalidActiveFields=>ChoiceReadinessError() is not null||_fields.Any(element=>IsFieldActive(element.FieldId)&&element.HasInvalidText)||AssistCompletenessError() is not null;
 public string? InvalidActiveFieldDiagnostic=>ChoiceReadinessError()
  ??_fields.FirstOrDefault(element=>IsFieldActive(element.FieldId)&&element.HasInvalidText)?.Error
  ??AssistCompletenessError();
 public string InvalidActiveFieldIds=>string.Join(",",_fields.Where(element=>IsFieldActive(element.FieldId)&&element.HasInvalidText).Select(element=>element.FieldId));
 public bool HasPendingActiveFields=>ChoiceReadinessError() is not null||_fields.Any(element=>IsFieldActive(element.FieldId)&&element.HasPendingEdits)||AssistCompletenessError() is not null;
 internal bool HasPendingActiveFieldsOutside(IReadOnlySet<string> excludedFields)=>ChoiceReadinessError() is not null
  ||_fields.Any(element=>!excludedFields.Contains(element.FieldId)&&IsFieldActive(element.FieldId)&&(element.HasInvalidText||element.HasPendingEdits))
  ||AssistCompletenessError() is not null;
 public IReadOnlyList<DeclaredFieldAccess> Fields=>_fields.AsReadOnly();
 internal IReadOnlyCollection<string> RealizedPageKeys=>Array.AsReadOnly(_builtPages.ToArray());
 public IReadOnlyCollection<string> DeclaredPageKeys=>Array.AsReadOnly(_pageBuilders.Keys.ToArray());
 public void RealizePage(string page)
 {
  ObjectDisposedException.ThrowIf(_disposed,this);
  if(_pageBuilders.TryGetValue(page,out var builder))builder();
 }
 /// <summary>原厂页签壳把 TabControl 放在自己的模板里，按可视树取第一个。</summary>
 private static TabControl? FindInnerTabControl(DependencyObject root)
 {
  var count=VisualTreeHelper.GetChildrenCount(root);
  for(var index=0;index<count;index++)
  {
   var child=VisualTreeHelper.GetChild(root,index);
   if(child is TabControl control)return control;
   if(FindInnerTabControl(child) is {} nested)return nested;
  }
  return null;
 }
 /// <summary>原厂页签壳切页回调：退役上页请求后物化新页，再抛 <see cref="PageChanged"/>。</summary>
 private void OnHostPageChanged()
 {
  if(_disposed||_hostModel is null)return;
  var index=_hostModel.TabIndex;
  if(index<0||index>=_tabKeys.Count)return;
  var key=_tabKeys[index];
  // 同页重复选择不重复通知：原厂 TabControl 在 ItemsSource 刷新时会重发 SelectionChanged。
  if(string.Equals(_lastChangedPage,key,StringComparison.Ordinal))return;
  _lastChangedPage=key;
  _referenceWindowOwner?.RetirePageRequest();
  _pageBuilders[key]();
  if(_disposed)return;
  PageChanged?.Invoke();
 }
 internal IReadOnlyCollection<string> RealizedFieldIds=>Array.AsReadOnly(_rows.Keys.ToArray());
 public event Action? PageChanged;
 private readonly Dictionary<string,FrameworkElement> _visualSources=new(StringComparer.Ordinal);
 private readonly List<Action> _visualSourceCleanup=[];
 public void BindFieldVisibilityTo(string fieldId,FrameworkElement source)
 {
  ObjectDisposedException.ThrowIf(_disposed,this);
  if(!_fieldsById.ContainsKey(fieldId))throw new ArgumentException("显隐来源引用未知字段："+fieldId);
  ArgumentNullException.ThrowIfNull(source);
  _visualSources.Add(fieldId,source);
  var property=System.ComponentModel.DependencyPropertyDescriptor.FromProperty(VisibilityProperty,source.GetType());
  EventHandler changed=(_,_)=>UpdateVisibility();
  property.AddValueChanged(source,changed);_visualSourceCleanup.Add(()=>property.RemoveValueChanged(source,changed));
  UpdateVisibility();
 }
 /// <summary>
/// 按字段集合显隐参数行。与 <see cref="SuppressFieldRows"/> 的永久隐藏不同，这里可恢复：
/// 折叠集合单独记录，恢复时按原有的声明可见性策略重算，不会丢失条件。
/// </summary>
public void SetFieldRowsVisibility(IEnumerable<string> fieldIds,bool visible)
{
 ObjectDisposedException.ThrowIf(_disposed,this);
 var ids=fieldIds.Distinct(StringComparer.Ordinal).ToArray();
 if(ids.Any(id=>!_fieldsById.ContainsKey(id)))throw new ArgumentException("显隐切换引用未知字段。");
 foreach(var id in ids.Where(id=>!_rows.ContainsKey(id)&&!IsWholePageField(id)))QueuePageAction(id,()=>SetFieldRowsVisibility(new[]{id},visible));
 var rows=ids.Where(_rows.ContainsKey).Select(id=>_rows[id]).Distinct().ToArray();
 foreach(var row in rows)
 {
  var changed=visible?_modeHidden.Remove(row):_modeHidden.Add(row);
  if(!changed)continue;
  if(!visible)(row as IParameterVisibility)?.PrepareForVisibility(false);
 }
 UpdateVisibility();
}
public void SuppressFieldRows(IEnumerable<string> fieldIds)
 {
  ObjectDisposedException.ThrowIf(_disposed,this);
  var ids=fieldIds.Distinct(StringComparer.Ordinal).ToArray();
  if(ids.Any(id=>!_fieldsById.ContainsKey(id)))throw new ArgumentException("隐藏行引用未知字段。");
  foreach(var id in ids.Where(id=>!_rows.ContainsKey(id)&&!IsWholePageField(id)))QueuePageAction(id,()=>SuppressFieldRows(new[]{id}));
  var rows=ids.Where(_rows.ContainsKey).Select(id=>_rows[id]).Distinct().ToArray();
  foreach(var row in rows)
  {
   _visibility.Remove(row);
   _appliedVisibility.Remove(row);
   (row as IParameterVisibility)?.PrepareForVisibility(false);
   row.Visibility=Visibility.Collapsed;
  }
  foreach(var (_,host) in _pages)host.RefreshGroups();
 }
 public void SetRowsVisibilityAfter(string anchorFieldId,bool visible)
 {
  ObjectDisposedException.ThrowIf(_disposed,this);
  if(!_rows.TryGetValue(anchorFieldId,out var anchor)||!_positions.TryGetValue(anchor,out var position))return;
  var rows=position.Page.Rows; var start=rows.IndexOf(position.Row);
  for(var i=start+1;i<rows.Count;i++)
  {
   var row=rows[i]; if(!string.Equals(row.GroupName.NameA,"ROI区域",StringComparison.Ordinal))continue;
   if(row.View is {} view)view.Visibility=visible?Visibility.Visible:Visibility.Collapsed;
  }
  foreach(var (_,host) in _pages)host.RefreshGroups();
 }
 internal bool HasDeclaredGroup(string group)
  => !_disposed&&_groups.ContainsKey(group);
 /// <summary>Reports whether a visual is already owned by this VM parameter root.</summary>
 public bool ContainsView(FrameworkElement view)
  => !_disposed&&(_positions.ContainsKey(view)||_pendingContent.Contains(view)||_rows.Values.Contains(view));

 internal void RegisterExternalField(string fieldId,FrameworkElement view)
 {
  ObjectDisposedException.ThrowIf(_disposed,this);
  ArgumentException.ThrowIfNullOrWhiteSpace(fieldId);
  ArgumentNullException.ThrowIfNull(view);
  if(_rows.ContainsKey(fieldId))throw new ArgumentException("参数字段身份重复。",nameof(fieldId));
  // Flat-native composition may register a formal input before its declared
  // page is materialized. The row is already queued for that page and will
  // receive its position during the page transaction before PageBuilt runs.
  // Keep the element identity now so the same input can be addressed by the
  // tool-specific composition callback without inventing a second row.
  if(!_positions.ContainsKey(view)&&!_pendingContent.Contains(view))
      throw new ArgumentException("外部字段必须先安装到参数页。",nameof(view));
  _rows.Add(fieldId,view);
  // A tool-specific original composition may have been declared while the
  // page was being built, before FlatNative installed its formal input row.
  // Replay that element's queued anchor actions now that the real row owns the
  // element identity. This keeps the original host topology without creating a
  // second editor or a tool-side fallback visual.
  if(_pendingPageActions.Remove(fieldId,out var actions))
      foreach(var action in actions.ToArray())action();
 }

 public void AddToGroup(string group,UIElement content,int? index=null,FieldCondition? condition=null)
  {
   ObjectDisposedException.ThrowIf(_disposed,this);
   // 与 AddAfterField 同一条约束：同一元素只能归属一个父级，重复添加必须显式失败。
   if(content is FrameworkElement element)EnsureAttachable(element);
   AddToGroupCore(group,group,content,index,condition);
  }

 /// <summary>Attach a row to a known page while preserving an input-only section title.</summary>
 internal void AddToPage(string page,string section,UIElement content,int? index=null,FieldCondition? condition=null)
  => AddToGroupCore(page,section,content,index,condition);

 private void AddToGroupCore(string pageOrGroup,string metadataKey,UIElement content,int? index,FieldCondition? condition)
 {
  ObjectDisposedException.ThrowIf(_disposed,this);
  if(!_groups.TryGetValue(pageOrGroup,out var page))throw new ArgumentException("Unknown declared presentation group.");
  if(content is not FrameworkElement view)throw new ArgumentException("参数组合必须提供真实FrameworkElement。");
  if(!_pages.Any(entry=>ReferenceEquals(entry.Page,page)))
  {
   QueueContent(view);
   var pageKey=_groupPageKeys.GetValueOrDefault(pageOrGroup)??pageOrGroup;
   QueuePageAction(pageKey,()=>{
       _pendingContent.Remove(view);
       // 页构建后重放排队动作时，输入视图可能已通过同一页的其它路径安装完成。
       // 同页重复安装按幂等跳过；跨页冲突仍由 EnsureAttachable 拒绝，避免掩盖真实配置错误。
       if(_positions.TryGetValue(view,out var installed)&&ReferenceEquals(installed.Page,page))return;
       AddToGroupCore(pageKey,metadataKey,view,index,condition);
   });
   return;
  }
  ValidateCondition(condition);
  // 与排队重放路径保持一致：同页重复安装按幂等跳过；跨页冲突仍由 EnsureAttachable 拒绝。
  if(_positions.TryGetValue(view,out var alreadyInstalled)&&ReferenceEquals(alreadyInstalled.Page,page))return;
  EnsureAttachable(view);
  // Reuse declared section metadata. Input-only sections use the same native
  // group host as settings rows, even when the settings schema has no element in
  // that section yet.
  var metadata=_groupMetadata.GetValueOrDefault(metadataKey)
      ?? (metadataKey==pageOrGroup&&index.HasValue&&page.Rows.FirstOrDefault()?.GroupName is {DisplayType:"CategoryNoHead"} existing
          ?existing:new NativeParameterGroup(metadataKey));
  // The input composition already owns the original Image/ROI subgroups.
  // Its host row is structural and must not add a second visible section title.
  if(view is SunEyeVision.Plugin.Wpf.Presenters.Parameters.DeclaredInputFieldsView)
      metadata=new NativeParameterGroup(metadata.NameA,true);
  var groupPositions=page.Rows.Select((row,rowIndex)=>(row,rowIndex))
      .Where(item=>ReferenceEquals(item.row.GroupName,metadata))
      .Select(item=>item.rowIndex).ToArray();
  var position=index is null
      ?page.Rows.Count
      :groupPositions.Length==0
          ?Math.Clamp(index.Value,0,page.Rows.Count)
          :
      Math.Min(groupPositions.Min()+index.Value,groupPositions.Max()+1);
  if(position<0||position>page.Rows.Count)throw new ArgumentOutOfRangeException(nameof(index));
  var row=BorrowRow(metadata,view);InstallRow(page,position,row,view);
  _visibility.Add(view,(null,condition));UpdateVisibility();
 }
 public void AddAfterField(string fieldId,FrameworkElement content,FieldCondition? condition=null,bool followAnchorVisibility=true,bool insertBefore=false,string? groupOverride=null)
 {
  ObjectDisposedException.ThrowIf(_disposed,this);EnsureAttachable(content);
  if(!_rows.TryGetValue(fieldId,out var anchor))
  {
   if(!_fieldsById.ContainsKey(fieldId))throw new ArgumentException("附加内容引用未知字段。");
   QueueContent(content);QueuePageAction(fieldId,()=>{_pendingContent.Remove(content);AddAfterField(fieldId,content,condition,followAnchorVisibility,insertBefore,groupOverride);});return;
  }
  ValidateCondition(condition);
  if(!_positions.TryGetValue(anchor,out var position))throw new InvalidOperationException("字段不属于当前原参数行宿主。");
  BindNativeRowMargin(content,_pages.Single(entry=>ReferenceEquals(entry.Page,position.Page)).Host);
  var advanced=_visibility.TryGetValue(anchor,out var policy)?policy.Advanced:null;
  _visibility.Add(content,(advanced,condition));
  if(followAnchorVisibility)_rowGateAnchors.Add(content,fieldId);
  var group=groupOverride is null
      ?position.Row.GroupName
      :_groupMetadata.GetValueOrDefault(groupOverride)??new NativeParameterGroup(groupOverride);
  var row=BorrowRow(group,content);
  try
  {
   content.Visibility=(advanced?.IsExpanded??true)&&(!followAnchorVisibility||IsFieldActive(fieldId))&&(condition is null||Meets(condition))?Visibility.Visible:Visibility.Collapsed;
   ObjectDisposedException.ThrowIf(_disposed,this);
   InstallRow(position.Page,position.Page.Rows.IndexOf(position.Row)+(insertBefore?0:1),row,content);
  }
  catch
  {
   if(!_positions.ContainsKey(content)){_visibility.Remove(content);_rowGateAnchors.Remove(content);_parameterRows.Remove(row);row.Dispose();}
   throw;
  }
  UpdateVisibility();
 }
 /// <summary>
 /// 把复合编辑控件放进 ROISelecter 节点自己的模板槽，不按字段锚点插行。
 /// </summary>
 public void AttachRoiSelecter(string fieldId,FrameworkElement content)
 {
  ObjectDisposedException.ThrowIf(_disposed,this);
  if(!_editors.TryGetValue(fieldId,out var row))
   throw new InvalidOperationException($"ROISelecter 节点 {fieldId} 尚未物化，不能挂接编辑控件。");
  row.UseRoiSelecter(content);
 }
 public bool TrySetRoiSelecterValue(string fieldId,long value)
 {
  ObjectDisposedException.ThrowIf(_disposed,this);
  return _editors.TryGetValue(fieldId,out var row)&&row.TrySetConstant(value);
 }
 private bool IsWholePageField(string fieldId)
  =>_pageContents is not null&&_numericModelPages.TryGetValue(fieldId,out var fieldPage)&&_pageContents.ContainsKey(fieldPage);
 private void QueuePageAction(string fieldOrPage,Action action)
 {
  var page=_groupPageKeys.TryGetValue(fieldOrPage,out var groupPage)?groupPage:
      _numericModelPages.GetValueOrDefault(fieldOrPage)??fieldOrPage;
  if(_pageContents?.ContainsKey(page)==true)
   throw new InvalidOperationException($"整页内容页“{page}”不支持行锚点内容；请直接挂载到整页内容视图。");
  if(_builtPages.Contains(page)){action();return;}
  if(!_pendingPageActions.TryGetValue(page,out var actions))_pendingPageActions.Add(page,actions=[]);
  actions.Add(action);
 }
 private void QueueContent(FrameworkElement content)
 {
  if(!_pendingContent.Add(content))throw new ArgumentException("组合内容已排入另一个参数页。",nameof(content));
 }
 private void EnsureAttachable(FrameworkElement view)
 {
  if(_positions.ContainsKey(view)||_visibility.ContainsKey(view)||_pendingContent.Contains(view)||_rows.Values.Contains(view)||view.Parent is not null||VisualTreeHelper.GetParent(view) is not null)
   throw new ArgumentException($"控件已经属于一个参数行或其他活动视图。（控件={view.GetType().Name}#{view.GetHashCode()} 父级={(view.Parent ?? (object?)VisualTreeHelper.GetParent(view))?.GetType().Name ?? "null"}）");
 }
 private void InstallRow(NativeParameterPage page,int index,NativeParameterRow row,FrameworkElement view)
 {
  _positions.Add(view,(page,row));
  try{page.Rows.Insert(index,row);}
  catch
  {
   if(!page.Rows.Contains(row)){_positions.Remove(view);_parameterRows.Remove(row);row.Dispose();}
   throw;
  }
  ObjectDisposedException.ThrowIf(_disposed,this);
 }
 private NativeParameterRow BorrowRow(NativeParameterGroup group,FrameworkElement view,Func<NativeParameterItemState>? state=null)
 {
  var row=new NativeParameterRow(group,view,state,()=>{if(!_disposed)ReferenceExpansionCoordinator.ClearSelectionFor(_referenceWindowOwner);});
  _parameterRows.Add(row);return row;
 }
 private static void BindNativeRowMargin(FrameworkElement view,NativeHost page)
 {
   if(view is NativeUiConditionalFields conditional)
  {
   BindNativeRowMargin(conditional.Switch,page);BindNativeRowMargin(conditional.Dependent,page);return;
  }
  // 行宿主（DeclaredFieldRow/DeclaredRangeRow）的 LeftRightControl 自绑定 ChildMargin/ChildLeftWidth，无需再补绑定；
  // 工具显式提供的 LeftRightControl 组合槽仍按原规则补齐列宽绑定。
  if(view is SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamTab.LeftRightControl native
     &&native.ReadLocalValue(SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamTab.LeftRightControl.ChildLeftWidthProperty)==DependencyProperty.UnsetValue)
   BindingOperations.SetBinding(native,SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamTab.LeftRightControl.ChildLeftWidthProperty,
       new Binding(nameof(NativeHost.ChildLeftWidth)){Source=page});
 }
 public bool TryValidate(out string error)
 {
  if(ChoiceReadinessError() is {} unavailable){error=unavailable;return false;}
  var checkedRanges=new HashSet<FrameworkElement>();
  foreach(var element in _fields.Where(element=>IsFieldActive(element.FieldId)))
  {
   var view=element.View;
   if(view is DeclaredRangeRow&&!checkedRanges.Add(view))continue;
   if(!element.TryCommitPending())
   {
    error=_fields.FirstOrDefault(other=>view is not null&&ReferenceEquals(other.View,view)&&other.HasInvalidText)?.Error??element.Error;
    if(error.Length==0)error="参数未能提交。";
    return false;
   }
  }
  error=_fields.FirstOrDefault(element=>IsFieldActive(element.FieldId)&&element.HasInvalidText)?.Error??AssistCompletenessError()??"";return error.Length==0;
 }
 public DeclaredFieldsView(IEnumerable<(Port Port,FieldPresentation Presentation,ParameterSetting Value)> fields,
  Action<IReadOnlyDictionary<string,ParameterSetting>> writeDraft,ReferenceFieldOptions? references=null,
  Func<string,ConstantSetting?>? constantBackup=null,Func<OutputReference,string>? formatReference=null,
  IReadOnlyDictionary<string,NativeIntegerRadioOptions>? integerRadios=null,
  Func<FieldGroupCandidate,string?>? validateComposition=null,Func<bool>? isCurrent=null,
  IReadOnlyDictionary<string,Func<IReadOnlyList<DeclaredReferenceCandidate>>>? imageSources=null,
  IReadOnlyDictionary<string,IReadOnlyList<FieldCondition>>? parentConditions=null,IReadOnlySet<string>? inlineConstants=null,
  IReadOnlyDictionary<string,TextExpressionOptions>? textExpressions=null,
  IReadOnlyList<NativeGraphicDisplayOptions>? graphicDisplays=null,
  IReadOnlyList<NativeTextDisplayOptions>? textDisplays=null,
  IReadOnlyList<NativeAssistOptions>? assistCompositions=null,
  IReadOnlyDictionary<string,double>? pageLabelWidths=null,
  IReadOnlyDictionary<string,DeclaredChoiceDisplayOptions>? choiceDisplays=null,
  IReadOnlyList<NativeVisibilityDisplayOptions>? visibilityDisplays=null,
  Action<string,DeclaredFieldsView>? pageBuilt=null,int selectedPageIndex=0,bool eagerlyComposePages=false,
        IReadOnlyDictionary<string,ICameraSelectionSource>? cameraSources=null,
        IReadOnlyList<string>? pageOnlyPages=null,
        /// <summary>
        /// 不呈现的页：原厂整个 Tab 被注释掉时该页不建页签、不组装内容；
        /// 字段与取值仍按契约保留（<see cref="ToolSettingsViewOptions.HiddenPages"/>）。
        /// </summary>
        IReadOnlyList<string>? hiddenPages=null,
        IReadOnlyDictionary<string,FrameworkElement>? pageContents=null,
        // 原厂 Category 与参数行同源：RoiGroups/AssistGroups 声明的分组即使组内没有设置字段，
        // 也是参数页的合法分组（ROI 字段是 toolOwnedInputFields，不进 fields）。
        // 缺了这份注册，工具调用 AddToGroup("Tab_ROI Area") 会抛「Unknown declared presentation group.」。
        IReadOnlyList<(string Page,string Section)>? extraSections=null)
 {
  ArgumentNullException.ThrowIfNull(writeDraft);
  _pageBuilt=pageBuilt;_pageContents=pageContents;
  if(references is not null){_ownsReferenceWindowOwner=references.WindowOwner is null;_referenceWindowOwner=references.WindowOwner??new ReferenceWindowOwner(this,()=>!_disposed,new(),false);references=references with{WindowOwner=_referenceWindowOwner};}
  _writeGroup=writeDraft;_validateComposition=validateComposition;_isCurrent=isCurrent;_groupReferences=references;
  Resources.MergedDictionaries.Add(EditorResources.Shared);Background=new SolidColorBrush(Color.FromRgb(242,243,245));Foreground=new SolidColorBrush(Color.FromRgb(102,102,102));FontSize=14;FontWeight=FontWeights.Normal;
  try
  {
  var all=fields.OrderBy(element=>element.Presentation.Order).ToArray();
  var declarations=all.ToDictionary(element=>element.Port.Id,StringComparer.Ordinal);
  _choiceDisplays=choiceDisplays?.ToDictionary(entry=>entry.Key,entry=>entry.Value,StringComparer.Ordinal)??new Dictionary<string,DeclaredChoiceDisplayOptions>(StringComparer.Ordinal);
  foreach(var (id,option) in _choiceDisplays)
  {
   if(!declarations.TryGetValue(id,out var element)||option is null||element.Presentation.Editor!=FieldEditorKind.Choice)
    throw new ArgumentException("枚举展示配置引用了未知或非枚举字段。");
   option.ValidatePort(element.Port);
  }
  if(pageLabelWidths is not null&&pageLabelWidths.Any(entry=>string.IsNullOrWhiteSpace(entry.Key)
      ||!double.IsFinite(entry.Value)||entry.Value<0||entry.Value>500
      ||!all.Any(element=>(element.Presentation.Layout?.Page??element.Presentation.Group)==entry.Key)))
   throw new ArgumentException("页面标签列宽必须引用已有页面并处于有效范围。",nameof(pageLabelWidths));
  _groupPresentations=all.ToDictionary(element=>element.Port.Id,element=>element.Presentation,StringComparer.Ordinal);
  var paired=new HashSet<string>(StringComparer.Ordinal);
  var radios=integerRadios?.ToDictionary(x=>x.Key,x=>x.Value,StringComparer.Ordinal)??new(StringComparer.Ordinal);
  var assist=ConfigureAssists(declarations,assistCompositions,radios,parentConditions,inlineConstants,imageSources,
      graphicDisplays,textDisplays,textExpressions);
  parentConditions=assist.Parents;inlineConstants=assist.Inline;
  foreach(var option in _assists)
  {
   var ids=new[]{option.EnabledFieldId,option.ModeFieldId}.Concat(AssistSources(option)).ToArray();
   var own=ids.ToHashSet(StringComparer.Ordinal);var anchor=Array.FindIndex(all,element=>element.Port.Id==option.EnabledFieldId);
   all=all.Take(anchor).Where(element=>!own.Contains(element.Port.Id)).Concat(ids.Select(id=>declarations[id]))
       .Concat(all.Skip(anchor).Where(element=>!own.Contains(element.Port.Id))).ToArray();
  }
  _integerRadios=radios;
  foreach(var option in radios)
  {
   if(!declarations.TryGetValue(option.Key,out var declared)||option.Value is null)throw new ArgumentException("整数单选选项引用了未知字段。");
   option.Value.ValidatePort(declared.Port);
   if(declared.Presentation.Layout?.PairWith is not null||declared.Presentation.Layout?.DialogGroup is not null)
    throw new ArgumentException("整数单选不能同时声明范围配对或显示弹层。");
  }
  // Validate the complete topology before constructing any original view or subscribing listeners.
  foreach(var element in all)
  {
   if(element.Presentation.FieldId!=element.Port.Id)throw new ArgumentException("字段与布局身份不一致。");
   if(element.Presentation.Layout?.PairWith is not {} id)continue;
   if(id==element.Port.Id||!declarations.TryGetValue(id,out var other))throw new ArgumentException("配对字段缺失或自引用。");
   var a=element.Presentation.Layout;var b=other.Presentation.Layout;
   if(b is null||b.PairWith is not null||!paired.Add(element.Port.Id)||!paired.Add(id))throw new ArgumentException("范围端点重复、形成链或循环。");
   if(a.Page!=b.Page||a.Section!=b.Section||a.Advanced!=b.Advanced||a.VisibleWhen!=b.VisibleWhen||a.OrVisibleWhen!=b.OrVisibleWhen||element.Presentation.Group!=other.Presentation.Group)
    throw new ArgumentException("范围两端必须属于相同页面、分组、层级与活动条件。");
   if(a.DialogGroup is not null||b.DialogGroup is not null)throw new ArgumentException("范围与显示弹层组合冲突。");
   if(element.Port.Type.Shape!=ValueShape.Scalar||element.Port.Type.Scalar is not (ScalarKind.Int64 or ScalarKind.Float64)||element.Port.Type!=other.Port.Type)
    throw new ArgumentException("原双端范围要求相同数值语义类型。");
   if(a.DecimalPlaces!=b.DecimalPlaces||a.DecimalPlaces is <0 or >9||a.Increment!=b.Increment||!double.IsFinite(a.Increment)||a.Increment<=0)
    throw new ArgumentException("原双端范围无法表达冲突的精度或步长。");
   foreach(var layout in new[]{a,b})if(layout.Minimum is {} min&&!double.IsFinite(min)||layout.Maximum is {} max&&!double.IsFinite(max)||layout.Minimum>layout.Maximum)
    throw new ArgumentException("范围声明边界必须有限且有序。");
   if(a.Minimum>b.Maximum)throw new ArgumentException("配对范围没有可行值。");
  }
  if(radios.Keys.Any(paired.Contains))throw new ArgumentException("整数单选不能同时作为范围的任一端点。");
  if(_assists.SelectMany(option=>new[]{option.EnabledFieldId,option.ModeFieldId}.Concat(AssistSources(option))).Any(paired.Contains))
   throw new ArgumentException("Assist角色不能同时作为范围的任一端点。");
  _pairedFields.UnionWith(paired);
  var textDisplayOptions=textDisplays?.ToArray()??[];
  if(textDisplayOptions.Any(option=>option is null))throw new ArgumentException("文本显示组合不能为空。");
  var textCoordinates=textDisplayOptions.SelectMany(option=>new[]{option.PositionXFieldId,option.PositionYFieldId}).ToHashSet(StringComparer.Ordinal);
  var assistNumbers=_assists.SelectMany(option=>AssistNumbers(option.Base).Concat(AssistNumbers(option.Run))).ToHashSet(StringComparer.Ordinal);
  var imageProviders=ConfigureComposition(declarations,imageSources,parentConditions,radios,paired,inlineConstants,textCoordinates,assistNumbers);
  var textOptions=textExpressions?.ToDictionary(pair=>pair.Key,pair=>pair.Value,StringComparer.Ordinal)??new(StringComparer.Ordinal);
  foreach(var (id,option) in textOptions)
  {
   if(option is null||!declarations.TryGetValue(id,out var element))throw new ArgumentException("文本表达式配置引用未知字段。");
   option.Validate(element.Port);
   if(paired.Contains(id)||radios.ContainsKey(id)||imageProviders.ContainsKey(id)||_inlineConstants.Contains(id)
       ||element.Presentation.Layout?.DialogPrimary==true)throw new ArgumentException("文本表达式与其他字段组合冲突。");
   if(element.Value is ConstantSetting {Value:string text})
   {
    if(!CurrentGroup())throw new InvalidOperationException("文本初值所属范围已失效。");
    var error=option.ValidateText?.Invoke(text);
    if(!CurrentGroup())throw new InvalidOperationException("文本初值验证期间范围已改变。");
    if(!string.IsNullOrEmpty(error))throw new ArgumentException(error);
   }
  }
  _textExpressions=textOptions;
  var graphicOptions=ValidateGraphics(declarations,graphicDisplays,paired,radios,imageProviders,textOptions);
  var graphicIds=graphicOptions.Values.SelectMany(GraphicIds).ToHashSet(StringComparer.Ordinal);
  var visibilityIds=new HashSet<string>(StringComparer.Ordinal);
  foreach(var option in visibilityDisplays??Array.Empty<NativeVisibilityDisplayOptions>())
  {
   if(!visibilityIds.Add(option.VisibleFieldId)||graphicIds.Contains(option.VisibleFieldId)||!declarations.TryGetValue(option.VisibleFieldId,out var declared)
       ||declared.Port.Type!=DataType.Boolean||!declared.Port.Required||declared.Port.EditModes!=FieldEditModes.Constant||declared.Presentation.Layout?.DialogGroup is not null)
       throw new ArgumentException("眼睛行必须具有唯一正式常量布尔字段。");
  }
  graphicIds.UnionWith(visibilityIds);
  ValidateTextDisplays(declarations,textDisplayOptions,graphicIds,paired,radios,imageProviders,inlineConstants,textOptions);
  foreach(var option in textDisplayOptions)
  {
   var ids=TextIds(option);var own=ids.ToHashSet(StringComparer.Ordinal);
   var anchor=Array.FindIndex(all,element=>element.Port.Id==option.ContentFieldId);
   all=all.Take(anchor).Where(element=>!own.Contains(element.Port.Id)).Concat(ids.Select(id=>declarations[id]))
       .Concat(all.Skip(anchor).Where(element=>!own.Contains(element.Port.Id))).ToArray();
  }
  _numericPageKeys=all.Select(element=>element.Presentation.Layout?.Page??element.Presentation.Group).Distinct(StringComparer.Ordinal).ToArray();
  var states=new Dictionary<string,DeclaredFieldState>(StringComparer.Ordinal);
  foreach(var element in all)
  {
   if(element.Presentation.Layout is {VisibleWhen:{} activity} layout)
    _fieldConditions.Add(element.Port.Id,(activity,layout.OrVisibleWhen));
   var state=new DeclaredFieldState(element.Port,element.Value,value=>writeDraft(new Dictionary<string,ParameterSetting>{{element.Port.Id,value}}),constantBackup?.Invoke(element.Port.Id),
       propose:proposal=>ProposeSingle(element.Port.Id,proposal),readCurrentValue:references?.ReadCurrentValue is {} read?()=>read(element.Port):null,referenceBehavior:references?.ReadBehavior?.Invoke(element.Port)??ParameterReferenceBehavior.StrictExactlyOne);
   _fieldStates.Add(state);states.Add(element.Port.Id,state);
   _numericModelPages[element.Port.Id]=element.Presentation.Layout?.Page??element.Presentation.Group;
   if(!radios.ContainsKey(element.Port.Id)&&!_inlineConstants.Contains(element.Port.Id)
       &&(paired.Contains(element.Port.Id)||element.Port.EditModes!=FieldEditModes.Reference)&&element.Port.Choices is null&&element.Port.Type.Shape==ValueShape.Scalar
       &&element.Port.Type.Scalar is ScalarKind.Int64 or ScalarKind.Float64)state.EnableNumericModel(element.Presentation.Layout);
  }
   foreach(var element in all)
   {
    var item=new DeclaredFieldAccess(states[element.Port.Id],CurrentGroup);_fieldsById.Add(element.Port.Id,item);_fields.Add(item);item.Changed+=UpdateVisibility;
   }
   // 页签外壳用原厂 ParamsTabUserControl：页签项来自桥接模型，页内容是本方已装配好的面板
   // （Panal 形态，Collection[0] 即面板本身），面板内部的行、边距、分组与门控保持原状。
   var host=_host=new ParamsTabUserControl();
   var model=_hostModel=new ParamTabHostModel(OnHostPageChanged);
   host.DataContext=model;
   var presentationTree=ParameterPresentationTree.Create(all.Select(element=>element.Presentation),pageOnlyPages);
   foreach(var pageNode in presentationTree.Pages)
   {
    var pageRows=new NativeParameterPage();_groups[pageNode.Key]=pageRows;
    _groupPageKeys[pageNode.Key]=pageNode.Key;
    foreach(var section in pageNode.Sections){_groups.TryAdd(section.Key,pageRows);_groupPageKeys.TryAdd(section.Key,pageNode.Key);}
   foreach(var extra in extraSections??Array.Empty<(string Page,string Section)>())
    if(StringComparer.Ordinal.Equals(extra.Page,pageNode.Key))
     {
      _groups.TryAdd(extra.Section,pageRows);_groupPageKeys.TryAdd(extra.Section,pageNode.Key);
      // 分组元数据必须与分组键一同注册：AddToGroupCore（:236）找不到元数据就
      // new NativeParameterGroup(key)，同一分组的每个控件会各自成组、标题重复渲染。
      _groupMetadata.TryAdd(extra.Section,new NativeParameterGroup(extra.Section));
     }
    // 原厂整段注释掉的 Tab 不建页签、不组装内容；分组仍已登记，工具按声明归组时不报未知分组。
    if(hiddenPages?.Contains(pageNode.Key,StringComparer.Ordinal)==true)continue;
    var slot=new System.Collections.ObjectModel.ObservableCollection<object>();_tabKeys.Add(pageNode.Key);_pageSlots.Add(pageNode.Key,slot);
    model.TabsA.Add(new ParamTabHostItem{NameA=pageNode.Key,TabTypeA=TabTypeEnum.Panal,Collection=slot});
    _pageBuilders.Add(pageNode.Key,() =>
    {
     if(_disposed||!_builtPages.Add(pageNode.Key))return;
    
     try
     {
      // 原厂整页内容（如 FeatureMatchConfigPanal 独占"特征模板"Tab）：面板作为 DataTemplate 根
      // 直接铺满页内容区，不经 NativeParameterRow 行宿主；字段状态仍在 _fieldStates 中保留。
      if(_pageContents?.TryGetValue(pageNode.Key,out var pageContent)==true)
      {
       slot.Add(pageContent);
       _pageBuilt?.Invoke(pageNode.Key,this);
       UpdateVisibility();
       return;
      }
      var pageFields=pageNode.Fields.Select(element=>declarations[element.FieldId]).ToArray();var pageIds=pageFields.Select(element=>element.Port.Id).ToHashSet(StringComparer.Ordinal);
      var body=new NativeHost();if(pageLabelWidths?.TryGetValue(pageNode.Key,out var width)==true)body.ChildLeftWidth=width;
      _pages.Add((pageRows,body));
      // PROBE-KEEP：页构建细分计时（行控件创建/行装配布局），经 LastBuildStageMs 由宿主 PageBuilt 埋点输出。
      var buildProbe=System.Diagnostics.Stopwatch.StartNew();
      foreach(var option in graphicOptions.Values.Where(option=>GraphicIds(option).All(pageIds.Contains)))
      {
       var ids=GraphicIds(option);var graphic=new NativeGraphicStylePresenter(option,ids.ToDictionary(id=>id,id=>states[id],StringComparer.Ordinal),_groupPresentations,CurrentGroup);
       _displayCompositions.Add(graphic);
       foreach(var id in ids)
       {
        var fieldId=id;_rows.Add(id,graphic);
        _fieldsById[id].AttachVisual(new(id,graphic,()=>states[fieldId].Accepted,()=>states[fieldId].HasInvalidInput,()=>graphic.HasPendingEdits(fieldId),()=>states[fieldId].Error,()=>graphic.Input(fieldId),
         value=>graphic.TrySetConstant(fieldId,value),()=>graphic.TryCommitPending(fieldId),handler=>states[fieldId].Changed+=handler,handler=>states[fieldId].Changed-=handler,()=>!states[fieldId].IsDisposed));
       }
      }
      foreach(var id in visibilityIds.Where(pageIds.Contains))
      {
       var state=states[id];var roles=new NativeGraphicDisplayOptions(id,id,id,id,id,ShowStyleButton:false);
       var graphic=new NativeGraphicStylePresenter(roles,new Dictionary<string,DeclaredFieldState>{{id,state}},_groupPresentations,CurrentGroup,visibilityOnly:true);
       _displayCompositions.Add(graphic);_rows.Add(id,graphic);
       _fieldsById[id].AttachVisual(new(id,graphic,()=>state.Accepted,()=>state.HasInvalidInput,()=>false,()=>state.Error,()=>graphic.Input(id),
        value=>graphic.TrySetConstant(id,value),()=>!state.HasInvalidInput,handler=>state.Changed+=handler,handler=>state.Changed-=handler,()=>!state.IsDisposed));
      }
      foreach(var element in pageFields)
      {
       var fieldProbe=System.Diagnostics.Stopwatch.StartNew();
       try
       {
       var templateKey=DeclaredFieldTemplateRegistry.ResolveTemplateKey(
        element.Port,
        element.Presentation,
        isNumericPair:element.Presentation.Layout?.PairWith is not null,
        hasIntegerRadio:radios.ContainsKey(element.Port.Id),
        inlineConstantReference:_inlineConstants.Contains(element.Port.Id),
        isDialogPrimary:element.Presentation.Layout?.DialogPrimary==true);
       _templateKinds[element.Port.Id]=templateKey;
       if(graphicIds.Contains(element.Port.Id))continue;
       if(element.Presentation.Layout?.PairWith is {} id)
       {
        var other=declarations[id];var left=states[element.Port.Id];var right=states[id];
        // 范围行：视觉（SliderArrange between）由模板在实现时声明，构建期只创建轻量宿主与会话。
        var range=new DeclaredRangeRow(left,right,element.Presentation,other.Presentation,writeDraft,references,formatReference,SubmitRange,BeginRange);
        _ranges.Add(range);
        foreach(var (state,endpoint) in new[]{(left,0),(right,1)})
        {
         var i=endpoint;
         _fieldsById[state.Port.Id].AttachVisual(new(state.Port.Id,range,()=>state.Accepted,()=>state.HasInvalidInput,()=>range.HasPendingEdits(i),()=>state.Error,()=>range.Input(i),
          value=>range.TrySetConstant(i,value),()=>range.TryCommitPending(),handler=>state.Changed+=handler,handler=>state.Changed-=handler,()=>!state.IsDisposed));
        }
        _rows.Add(left.Port.Id,range);_rows.Add(right.Port.Id,range);
       }
       else if(!paired.Contains(element.Port.Id))
       {
        // 行宿主只创建行视图模型（ContentControl），视觉由模板选择器在实现时实例化；会话类逻辑在行 Loaded 后挂接。
        var fieldId=element.Port.Id;
        var ctorProbe=System.Diagnostics.Stopwatch.StartNew();
        var row=new DeclaredFieldRow(states[element.Port.Id],element.Presentation.DisplayName,references,formatReference,element.Presentation.ChoiceLabels,element.Presentation,
         integerRadioOptions:radios.GetValueOrDefault(element.Port.Id),inlineConstantReference:_inlineConstants.Contains(element.Port.Id),choiceDisplay:_choiceDisplays.GetValueOrDefault(element.Port.Id),
         showClearButton:element.Presentation.Layout?.ShowClearButton ?? true);
        _editors[element.Port.Id]=row;
        var ctorMs=ctorProbe.ElapsedMilliseconds;ctorProbe.Restart();
        if(textOptions.TryGetValue(element.Port.Id,out var textOption))row.UseTextExpressions(textOption);
        if(cameraSources is not null&&cameraSources.TryGetValue(element.Port.Id,out var cameraSource))row.UseCameraSelector(cameraSource);
        if(imageProviders.TryGetValue(element.Port.Id,out var provider))row.UseImageSourceSelector(() =>
        {if(!CurrentGroup())throw new InvalidOperationException("图像来源编辑范围已失效。");var candidates=provider();if(!CurrentGroup())throw new InvalidOperationException("图像来源编辑范围已重绑。");return candidates;});
        _fieldsById[fieldId].AttachVisual(new(row));
        _editorCtorMs[element.Port.Id]=ctorMs;_editorOptionsMs[element.Port.Id]=ctorProbe.ElapsedMilliseconds;
        _rows.Add(fieldId,row);
       }
       }
       finally{_lastFieldBuildMs[$"{element.Port.Id}|{element.Presentation.DisplayName}|{element.Port.Type}"]=fieldProbe.ElapsedMilliseconds;}
      }
      var rowsMs=buildProbe.ElapsedMilliseconds;
      foreach(var sectionNode in pageNode.Sections)
      {
       var section=sectionNode.Fields.Select(element=>declarations[element.FieldId]).ToArray();
       // 原厂 Category 级的「不显示标题」由声明直给（ParameterPresentationSection.NoHeader），
       // 折叠区（原厂 Expand）同样不显示标题行；不再由工具按锚点字段指定。
       var metadata=new NativeParameterGroup(sectionNode.Key,sectionNode.IsAdvanced||sectionNode.NoHeader);
       _groupMetadata[sectionNode.Key]=metadata;
       NativeAdvancedPresenter? advanced=null;
       if(sectionNode.IsAdvanced)
       {
        advanced=new NativeAdvancedPresenter();_advanced.Add(advanced);advanced.Changed+=UpdateVisibility;
        var buttonRow=BorrowRow(metadata,advanced);pageRows.Rows.Add(buttonRow);_positions.Add(advanced,(pageRows,buttonRow));
        _advancedFields.Add(advanced,section.Select(element=>element.Port.Id).ToArray());_visibility.Add(advanced,(null,null));
       }
       var rightEnds=section.Where(f=>f.Presentation.Layout?.PairWith is not null).Select(f=>f.Presentation.Layout!.PairWith!).ToHashSet();
       foreach(var element in section)
       {
        if(rightEnds.Contains(element.Port.Id)||element.Presentation.Layout?.DialogGroup is {} dialog&&!element.Presentation.Layout.DialogPrimary)continue;
        var rowProbe=System.Diagnostics.Stopwatch.StartNew();
        var view=_rows[element.Port.Id];BindNativeRowMargin(view,body);
        var affected=element.Presentation.Layout?.DialogGroup is {} displayGroup?section.Where(item=>item.Presentation.Layout?.DialogGroup==displayGroup).Select(item=>item.Port.Id).ToArray():
         element.Presentation.Layout?.PairWith is {} other?new[]{element.Port.Id,other}:new[]{element.Port.Id};
        var row=BorrowRow(metadata,view,()=>NativeParameterRow.ProjectState(affected.Select(id=>states[id])));pageRows.Rows.Add(row);_positions.Add(view,(pageRows,row));
        _rowAssemblyMs[element.Port.Id]=rowProbe.ElapsedMilliseconds;
        _visibility.Add(view,(advanced,null));_rowGateAnchors.Add(view,element.Port.Id);
       }
      }
      // Attach once after the declared rows are assembled. Later slot edits still use the live collection.
      body.SetRows(pageRows.Rows);
      var layoutMs=buildProbe.ElapsedMilliseconds-rowsMs;_lastBuildStageMs[pageNode.Key]=(rowsMs,layoutMs);
      slot.Add(body);
      if(_pendingPageActions.Remove(pageNode.Key,out var actions))foreach(var action in actions.ToArray())action();
      // Formal input rows and other queued page slots must exist before the
      // tool-specific page composition callback observes the page. VM builds
      // the parameter root first, then lets the tool attach ROI/model panels.
      _pageBuilt?.Invoke(pageNode.Key,this);
      UpdateVisibility();
     }
     catch(Exception failure)
     {
      try{Dispose();}catch(Exception cleanup){throw new AggregateException("参数页组装失败，完整会话清理也失败。",failure,cleanup);}
      throw;
     }
    });
   }
   Content=host;
   // 页签标题的继承文本还原依赖 TabItem.Template 的 Content 部件，原厂壳的 TabControl 在模板内，
   // 等外壳装载后再挂接；只做一次，重复装载保持幂等。
   host.Loaded+=(_,_)=>
   {
    if(_disposed||_tabTextScope is not null)return;
    if(FindInnerTabControl(host) is {} inner)_tabTextScope=new NativeTabHeaderTextScope(inner);
   };
   // 零页是合法状态（工具没有任何已声明字段，例如空参数页），此时没有可选中项，
   // 不能按默认索引 0 校验——那会让空工具在构建设置视图时直接抛异常。
   if(model.TabsA.Count!=0)
   {
    if(selectedPageIndex<0||selectedPageIndex>=model.TabsA.Count)throw new ArgumentOutOfRangeException(nameof(selectedPageIndex));
    model.TabIndex=selectedPageIndex;
   }
   // 原厂壳只在 SelectedIndex 真正变化时触发选择回调；初始页要显式物化，保证每个合法起始索引契约一致。
   if(model.TabsA.Count!=0){_lastChangedPage=_tabKeys[model.TabIndex];_pageBuilders[_lastChangedPage]();}
   UpdateVisibility();
   if(eagerlyComposePages)
   {
    // The caller can request all declared pages before exposing this view.
    foreach(var page in _pageBuilders.Keys.ToArray())_pageBuilders[page]();
   }
  }
  catch(Exception failure){try{Dispose();}catch(Exception cleanup){throw new AggregateException("参数宿主构造与清理均失败。",failure,cleanup);}throw;}
 }
 // Logical declaration activity is independent of selected tabs, collapsed Advanced sections, or attachment state.
 private bool IsFieldActive(string fieldId)=>(!_fieldConditions.TryGetValue(fieldId,out var condition)||Meets(condition.Primary)
  ||condition.Alternative is {} alternative&&Meets(alternative))
  &&(!_visualSources.TryGetValue(fieldId,out var visualSource)||visualSource.Visibility==Visibility.Visible)
  &&(!_parentConditions.TryGetValue(fieldId,out var parents)||parents.All(Meets));
 private bool Meets(FieldCondition condition)
 {
  var source=_fieldsById.GetValueOrDefault(condition.FieldId);
  // UI never resolves a reference: its dependents remain explicitly visible and active for review.
  if(source?.Setting is ReferenceSetting)return true;
  if(source?.Setting is not ConstantSetting literal)return false;
  // 原厂 MultiTrigger 的「同一控制器多取值 → 同一目标」：如阈值类型 Single/Double/Auto 都显示下阈值。
  // 单值条件保持原语义，多值（数组）条件按「任一相等」判定。
  var hit=condition.Value is object?[] many
      ? System.Array.Exists(many,value=>Equals(literal.Value,value))
      : Equals(literal.Value,condition.Value);
  return hit!=condition.Negate;
 }
 /// <summary>
 /// 原厂 DisEnableOperation：条件成立时禁用该行（仍可见）。
 /// 禁用不隐藏，因此与可见性分开处理，避免影响行布局与取值。
 /// </summary>
 private void ApplyEnabled(string fieldId,FrameworkElement row)
 {
  if(_disposed)return;
  var condition=(row as DeclaredFieldRow)?.Presentation?.Layout?.EnabledWhen;
  var enabled=condition is null||Meets(condition);
  if(row.IsEnabled!=enabled)row.IsEnabled=enabled;
 }
 private void UpdateVisibility()
 {
  if(_disposed)return;
  _visibilityUpdateCount++;
  var visibilityProbe=System.Diagnostics.Stopwatch.StartNew();
  _visibilityVersion++;_visibilityPending=true;if(_updatingVisibility){_visibilityElapsedMs+=visibilityProbe.ElapsedMilliseconds;return;}
  _updatingVisibility=true;var failures=new List<Exception>();
  try
  {
   while(_visibilityPending&&!_disposed)
   {
    _visibilityPending=false;var version=_visibilityVersion;
    bool Current()=>!_disposed&&version==_visibilityVersion;
    HashSet<FrameworkElement>? hiddenRows=null;
    foreach(var (id,source) in _visualSources)
     if(source.Visibility!=Visibility.Visible&&_rows.TryGetValue(id,out var row))
      (hiddenRows??=new(ReferenceEqualityComparer.Instance)).Add(row);
    var targets=_visibility.ToArray().Select(item=>(item.Key,Visible:(item.Value.Advanced?.IsExpanded??true)
     &&(item.Value.Condition is not {} condition||Meets(condition))
     &&hiddenRows?.Contains(item.Key)!=true
     &&!_modeHidden.Contains(item.Key)
     &&(!_rowGateAnchors.TryGetValue(item.Key,out var anchor)||IsFieldActive(anchor))
     &&(!_advancedFields.TryGetValue(item.Key,out var members)||members.Any(IsFieldActive)))).ToArray();
    void ApplyVisibility(FrameworkElement row,bool visible)
    {
     if(!Current()||!_visibility.ContainsKey(row))return;
     var value=visible?Visibility.Visible:Visibility.Collapsed;
     if(_appliedVisibility.TryGetValue(row,out var applied)&&applied==visible&&row.Visibility==value)return;
     // Preparing may notify observers synchronously. Retry from the latest pass if they supersede this transition.
     _appliedVisibility.Remove(row);
     ParameterCleanup.Run(new Action[]{
      ()=> (row as IParameterVisibility)?.PrepareForVisibility(visible),
      ()=>{if(Current()&&_visibility.ContainsKey(row))row.Visibility=value;}
     });
     if(Current()&&_visibility.ContainsKey(row)&&row.Visibility==value)_appliedVisibility[row]=visible;
    }
    try
    {
     ParameterCleanup.Run(targets.Select(item=>(Action)(()=>ApplyVisibility(item.Key,item.Visible)))
     // 禁用态随同一轮刷新：条件成立即禁用，不隐藏。
     .Concat(_rows.ToArray().Select(pair=>(Action)(()=>{if(Current())ApplyEnabled(pair.Key,pair.Value);})))
     .Concat(_parameterRows.ToArray().Select(row=>(Action)(()=>{if(Current())row.Refresh();})))
     .Concat(_pages.ToArray().Select(page=>(Action)(()=>{if(Current())page.Host.RefreshGroups(Current);}))));
    }
    catch(Exception failure){failures.Add(failure);}
   }
  }
  finally{_updatingVisibility=false;_visibilityElapsedMs+=visibilityProbe.ElapsedMilliseconds;}
  ParameterCleanup.Run(failures.Select(failure=>(Action)(()=>System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw())));
 }
 public void Dispose()
 {
  if(_disposed)return;_disposed=true;_visibilityVersion++;_visibilityPending=false;
  var cleanup=new List<Action>();
  foreach(var advanced in _advanced.ToArray()){advanced.Changed-=UpdateVisibility;cleanup.Add(advanced.Dispose);}
  cleanup.AddRange(_parameterRows.ToArray().Select(row=>(Action)row.Dispose));
  foreach(var (page,host) in _pages.ToArray()){cleanup.Add(()=>host.SetRows(null));cleanup.Add(page.Dispose);}
  if(_tabTextScope is not null){var scope=_tabTextScope;cleanup.Add(()=>scope.Dispose());}
  cleanup.AddRange(_displayCompositions.ToArray().Select(composition=>(Action)composition.Dispose));
  foreach(var element in _fields.ToArray())cleanup.Add(()=>element.Changed-=UpdateVisibility);
  cleanup.AddRange(_ranges.ToArray().Select(range=>(Action)range.Dispose));
  cleanup.AddRange(_editors.Values.ToArray().Select(editor=>(Action)editor.Dispose));
  cleanup.AddRange(_fieldStates.ToArray().Select(state=>(Action)state.Dispose));
  cleanup.Add(()=>
  {
  _tabKeys.Clear();_pageSlots.Clear();_hostModel?.TabsA.Clear();_numericModelPages.Clear();_groupMetadata.Clear();_parameterRows.Clear();_pages.Clear();_positions.Clear();_visibility.Clear();_advanced.Clear();_ranges.Clear();_editors.Clear();_rows.Clear();
   _appliedVisibility.Clear();
   _groups.Clear();_groupPageKeys.Clear();_pendingPageActions.Clear();_pendingContent.Clear();_pageBuilders.Clear();_builtPages.Clear();
   _fieldStates.Clear();_displayCompositions.Clear();_fields.Clear();_fieldsById.Clear();_fieldConditions.Clear();_groups.Clear();
   _pairedFields.Clear();_validateComposition=null;_groupReferences=null;_isCurrent=null;_writeGroup=null!;
   foreach(var release in _visualSourceCleanup)release();_visualSourceCleanup.Clear();_visualSources.Clear();
   _parentConditions.Clear();_rowGateAnchors.Clear();_advancedFields.Clear();_inlineConstants.Clear();
   _groupPresentations=new Dictionary<string,FieldPresentation>();
   _textExpressions=new Dictionary<string,TextExpressionOptions>();
   _assists=[];
   PageChanged=null;Content=null;
  });
  if(_ownsReferenceWindowOwner&&_referenceWindowOwner is not null)cleanup.Add(_referenceWindowOwner.Dispose);
  ParameterCleanup.Run(cleanup);
 }
}
