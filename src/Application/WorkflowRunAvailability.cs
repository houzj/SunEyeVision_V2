using System;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.Application;

/// <summary>一条"不能运行"的原因：定位到流程与节点，文案按原厂"模块ID 模块名 原因"结构给出。</summary>
/// <remarks>
/// 原厂判据：可运行是单一状态（<c>Category.CanTriggerRun</c>→<c>CanTriggerExecute</c>），
/// 未就绪提示由 <c>UnReadyModuleID + " " + UnReadyModuleName + " " + Lang["Param not Complete"]</c> 拼成
/// （<c>VmModuleSetDecorator.cs:124</c>、<c>VmModuleExtern.cs:2098</c>、<c>zh-cn.xaml:3784</c>）。
/// "模块ID"的精确格式（实机为 流程:序号）目前只有③级截图，这里用"流程名:全局序号"，待取证后再统一。
/// </remarks>
public sealed record WorkflowRunBlocker(
    string WorkflowId, string WorkflowName, string NodeId, int NodeOrdinal, string NodeName, string Reason)
{
    /// <summary>提示文案：节点类问题为"流程:序号 节点名 原因"；结构类问题没有节点，只给"流程 原因"。</summary>
    public string Text => string.IsNullOrEmpty(NodeId)
        ? $"{WorkflowName} {Reason}"
        : $"{WorkflowName}:{NodeOrdinal} {NodeName} {Reason}";
}

/// <summary>某个根流程"能不能运行、为什么不能"的唯一答案；各运行入口只渲染它，不各自判断。</summary>
public sealed record WorkflowRunAvailability(string WorkflowId, IReadOnlyList<WorkflowRunBlocker> Blockers)
{
    public bool CanRun => Blockers.Count == 0;

    /// <summary>面向用户的一句话：多条原因用分号连接，每条自带节点定位。</summary>
    public string Summary => CanRun ? string.Empty : string.Join("；", Blockers.Select(blocker => blocker.Text));
}
