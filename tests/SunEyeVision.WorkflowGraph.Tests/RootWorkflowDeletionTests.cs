using SunEyeVision.Application;
using SunEyeVision.Application.Editing;
using SunEyeVision.Domain.Workflows;
using Xunit;
namespace SunEyeVision.WorkflowGraph.Tests;
/// <summary>
/// 用户报告的回归点：删除一条流程后，另一条流程里的节点会跟着消失。
/// 这里按"两条互不引用的根流程"直接复现删除动作，断言被删流程之外的节点与连线原样保留。
/// </summary>
public sealed class RootWorkflowDeletionTests
{
 [Fact] public void Deleting_a_root_flow_keeps_every_other_flow_node_and_connection()
 {
  using var f=new SessionGraphFixture();
  var first=f.Root;var a=f.Add();var b=f.Add("BlobAnalysis",240,100);var edge=f.Connect(a,b);
  var second=AddRoot(f.Session,"流程2");
  var draft=f.Session.PrepareGraphEdit(second.Id);var c=f.Session.CreateNode(draft,"ImageLoad",new CanvasPoint(10,20));
  var c2=f.Session.CreateNode(draft,"BlobAnalysis",new CanvasPoint(240,20));f.Session.CommitGraphEdit(draft,"流程2建节点");
  var secondEdge=f.Session.PrepareGraphEdit(second.Id);
  secondEdge.AddConnection(new ConnectionDefinition(Guid.NewGuid().ToString("N"),c.Id,c2.Id,"RightPort","LeftPort"));
  f.Session.CommitGraphEdit(secondEdge,"流程2连线");

  using(var deletion=f.Session.Editing.Host.BeginRootCollectionEdit())
  {
   deletion.Remove(second);
   f.Session.CommitEdit(DocumentEditProposal.Prepare(f.Session.Editing.Host,collection:deletion));
  }

  Assert.Single(f.Session.GetWorkflows());
  Assert.Equal(first.Id,f.Session.GetWorkflows().Single().Id);
  var nodes=f.Session.GetNodes(first.Id);
  Assert.Equal(2,nodes.Count);
  Assert.Contains(nodes,node=>node.Id==a.Id);
  Assert.Contains(nodes,node=>node.Id==b.Id);
  Assert.DoesNotContain(nodes,node=>node.Id==c.Id||node.Id==c2.Id);
  var connections=f.Session.GetConnections(first.Id);
  var kept=Assert.Single(connections);
  Assert.Equal(edge.Id,kept.Id);
  Assert.Equal(a.Id,kept.SourceNodeId);
  Assert.Equal(b.Id,kept.TargetNodeId);
 }

 [Fact] public void Undoing_a_root_flow_deletion_restores_that_flows_own_graph_only()
 {
  using var f=new SessionGraphFixture();
  var first=f.Root;var a=f.Add();var b=f.Add("BlobAnalysis",240,100);var edge=f.Connect(a,b);
  var second=AddRoot(f.Session,"流程2");
  var draft=f.Session.PrepareGraphEdit(second.Id);var c=f.Session.CreateNode(draft,"ImageLoad",new CanvasPoint(10,20));
  f.Session.CommitGraphEdit(draft,"流程2建节点");

  using(var deletion=f.Session.Editing.Host.BeginRootCollectionEdit())
  {
   deletion.Remove(second);
   f.Session.CommitEdit(DocumentEditProposal.Prepare(f.Session.Editing.Host,collection:deletion));
  }
  Assert.True(f.Session.Undo());

  var restored=f.Session.GetWorkflows().Single(flow=>flow.Id==second.Id);
  Assert.Equal(c.Id,Assert.Single(f.Session.GetNodes(restored.Id)).Id);
  var firstNodes=f.Session.GetNodes(first.Id);
  Assert.Equal(2,firstNodes.Count);
  Assert.Contains(firstNodes,node=>node.Id==a.Id);
  Assert.Contains(firstNodes,node=>node.Id==b.Id);
  Assert.Single(f.Session.GetConnections(first.Id));
 }

 private static WorkflowDefinition AddRoot(DocumentSession session,string name)
 {
  using var collection=session.Editing.Host.BeginRootCollectionEdit();
  var handle=collection.Add(name,session.GetWorkflows().Count(flow=>!flow.IsSubroutine));
  var receipt=session.CommitEdit(DocumentEditProposal.Prepare(session.Editing.Host,collection:collection));
  return receipt.AcceptedRoots[handle];
 }
}
