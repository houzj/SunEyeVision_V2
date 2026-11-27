using System;
using SunEyeVision.Application;
using SunEyeVision.Domain.Workflows;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;
using SunEyeVision.Plugin.Runtime;
using SunEyeVision.Plugin.Wpf.Presenters.Results;
using SunEyeVision.UI.Services.Editing;
namespace SunEyeVision.UI.Shell.Windows;
public partial class MainWindowViewModel
{
 internal sealed record ResultDisplayState(ResultDisplayDescriptor? Descriptor,ResultDisplayAppearance Appearance,long Revision,Func<bool> IsCurrent,ResultGeometrySnapshot? Geometry,Func<ResultDisplayTextLease> BorrowText,ResultOutlineSet? Outline=null);
 private sealed class DisplayPreview : IDisposable
 {
  internal required MainWindowViewModel Main;
  internal required DocumentSession Session;
  internal required NodeDefinition Node;
  internal required ProductionEditorContext Context;
  internal required RuntimeNodeConfigurationControl Control;
  private bool _disposed;
  internal bool Current=>!_disposed&&ReferenceEquals(Main._displayPreview,this)&&ReferenceEquals(DocumentManager.CurrentSession,Session)
   &&ReferenceEquals(Main.SelectedNode,Node)&&Context.IsValid&&Control.IsLoaded&&Control.IsVisible
   &&!Control.HasPendingExecutionEdits&&Control.TryGetResultDisplayBinding(out var node,out _)&&ReferenceEquals(node,Node);
  internal void Edited(){Main.RefreshEditorDebugResult();Main.NotifyResultDisplayChanged();}
  internal void Bound(NodeDefinition node,long binding)=>Edited();
  internal void Loaded(object sender,System.Windows.RoutedEventArgs args)=>Edited();
  internal void Visibility(object sender,System.Windows.DependencyPropertyChangedEventArgs args)=>Edited();
  public void Dispose()
  {
   if(_disposed)return;_disposed=true;
   Control.ResultDisplayEdited-=Edited;Control.ResultDisplayBound-=Bound;Control.Loaded-=Loaded;Control.IsVisibleChanged-=Visibility;
   if(ReferenceEquals(Main._displayPreview,this)){Main._displayPreview=null;Main.NotifyResultDisplayChanged();}
  }
 }
 private DisplayPreview? _displayPreview;
 private long _resultDisplayRevision;
 internal event Action? ResultDisplayChanged;
 internal void NotifyResultDisplayChanged()
 {
  ++_resultDisplayRevision;UpdateCurrentSolutionInfo();SyncNodeRoiEditing();
  foreach(Action callback in ResultDisplayChanged?.GetInvocationList()??Array.Empty<Delegate>())
   try{callback();}catch(Exception error){AddLog("结果显示刷新失败："+error.Message);}
 }
 private IDisposable InstallResultDisplayPreview(DocumentSession document,NodeDefinition node,ProductionEditorContext context,RuntimeNodeConfigurationControl control)
 {
  var previous=_displayPreview;var next=new DisplayPreview{Main=this,Session=document,Node=node,Context=context,Control=control};
  _displayPreview=next;previous?.Dispose();
  control.ResultDisplayEdited+=next.Edited;control.ResultDisplayBound+=next.Bound;control.Loaded+=next.Loaded;control.IsVisibleChanged+=next.Visibility;
  NotifyResultDisplayChanged();return next;
 }
 /// <summary>
 /// 原厂 ModuleResultView 的页签可见性只看声明，不依赖已有执行结果；
 /// 节点/文档切换的过渡态返回 null，由调用方退回最近一次状态。
 /// </summary>
 internal bool? SelectedNodeDeclaresDataList()
 {
  var session=DocumentManager.CurrentSession;var node=SelectedNode;var workflowId=WorkflowTabViewModel.SelectedTab?.CurrentWorkflowId;
  if(session is null||node is null||workflowId is null)return null;
  try{return session.GetNodeResultPresentation(workflowId,node).Display is not null;}
  catch(InvalidOperationException){return null;}
 }
 internal ResultDisplayState? CaptureCurrentResultDisplay(IResultPublication expectedPublication)
 {
  var session=DocumentManager.CurrentSession;var node=SelectedNode;var workflowId=WorkflowTabViewModel.SelectedTab?.CurrentWorkflowId;
  var snapshot=_resultPublicationSnapshot;var revision=_resultDisplayRevision;
  // 保留快照=最近完成执行（呈现即保留，执行域退役后数据租约仍有效）。
  // 显示合同（描述/外观）仍按当前节点配置读取：参数编辑不换数据，显示设置编辑即时生效。
  var retained= snapshot is not null && IsRetainedEditorDebugSnapshot(snapshot)
      && ReferenceEquals(snapshot,_retainedEditorDebugSnapshot);
  if(session is null||node is null||workflowId is null||snapshot is null||!OwnsSelectedDocumentNode(node)
   ||(snapshot.Identity.DocumentSessionId!=session.ResultOwnerId&&!ReferenceEquals(CurrentEditorDebugSnapshot,snapshot)&&!IsRetainedEditorDebugSnapshot(snapshot))||snapshot.Identity.NodeId!=node.Id||snapshot.SourceWorkflowId!=workflowId
   ||!ReferenceEquals(_resultPublication,expectedPublication)||snapshot.Identity!=expectedPublication.Stamp.Invocation)return null;
  var preview=_displayPreview;
  // A retained snapshot is the last completed execution.  Once the editor has
  // pending ROI/parameter edits, its draft must not restyle or relabel that
  // snapshot.  VM keeps the result layer bound to the completed invocation
  // until the next execution replaces it.  Only the live debug snapshot may
  // use the editor draft because it was produced from that accepted draft.
  var liveDebug=ReferenceEquals(snapshot,CurrentEditorDebugSnapshot);
  var draft=liveDebug&&preview?.Current==true?preview.Context.PreparedDraft:null;
  var configuration=draft?.Configuration??node.Configuration;
  var presentation=session.GetNodeResultPresentation(workflowId,node,draft);
  // 没有行显示合同（原厂该工具没有 datalist）时描述符为空：结果仍按外观与输出几何组绘制。
  if(presentation.Appearance is not {} appearance)return null;
  var descriptor=presentation.Display;
  if(descriptor is not null)try{descriptor.Validate(snapshot.Schema);}catch(ArgumentException){return null;}
  bool Current()
  {
   // 显示合同按"同一发布对象+会话/节点/选择/显示配置版本不变"判定；
   // publication 的执行域当前性不参与（配置编辑后保持上一轮结果显示）。
   if(revision!=_resultDisplayRevision||!ReferenceEquals(DocumentManager.CurrentSession,session)||!ReferenceEquals(SelectedNode,node)
    ||!ReferenceEquals(_resultPublication,expectedPublication)||!OwnsSelectedDocumentNode(node))return false;
   if(draft is not null&&(!ReferenceEquals(_displayPreview,preview)||preview?.Current!=true||!ReferenceEquals(preview.Context.PreparedDraft,draft)
    ||!ReferenceEquals(draft.Configuration,configuration)))return false;
   // 配置提交会替换节点实例：保留快照的显示合同随当前配置读取，身份比较跳过旧实例。
   if(!retained&&draft is null&&!ReferenceEquals(node.Configuration,configuration))return false;
   return IsCurrentPresentedSnapshot(session,workflowId,node,snapshot);
  }
  if(!Current())return null;
  return new(descriptor,appearance,revision,Current,(snapshot.Output as IToolResultGeometryOutput)?.ResultGeometry,()=>
  {
   if(!Current())throw new InvalidOperationException("文字显示来源已失效。");
   var lease=new ResultDisplayTextLease(snapshot,appearance.Text);
   if(Current())return lease;lease.Dispose();throw new InvalidOperationException("文字显示来源已变化。");
   },(snapshot.Output as IToolResultOutlineOutput)?.ResultOutline);
 }
}
