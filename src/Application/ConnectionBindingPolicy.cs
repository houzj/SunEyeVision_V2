using SunEyeVision.Domain.Workflows;
using SunEyeVision.Plugin.Contracts;

namespace SunEyeVision.Application;

/// <summary>Detach only the data binding owned by the removed control connection.</summary>
internal static class ConnectionBindingPolicy
{
    internal static ToolConfiguration? AddAutomaticImageBinding(AdmittedToolConfiguration target,
        AdmittedToolConfiguration source, string workflowId, string sourceNodeId, string connectionId)
    {
        ArgumentNullException.ThrowIfNull(target); ArgumentNullException.ThrowIfNull(source);
        ArgumentException.ThrowIfNullOrWhiteSpace(workflowId); ArgumentException.ThrowIfNullOrWhiteSpace(sourceNodeId);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);
        if (target.Schema.WorkflowImageInputId is not { } fieldId ||
            target.Configuration.Fields.Read(fieldId) is not UnsetSetting) return null;
        foreach (var port in source.Schema.Outputs)
        {
            var members = ImageMembers(port.Type, Array.Empty<string>()).FirstOrDefault();
            if (members is null) continue;
            var reference = new OutputReference(sourceNodeId, port.Id, port.Type, members,
                scopeId: workflowId, storage: port.Storage);
            return target.WithFieldSettings(new Dictionary<string, ParameterSetting>
            {
                [fieldId] = new ReferenceSetting(reference)
            }).Configuration;
        }
        return null;
    }

    private static IEnumerable<string[]> ImageMembers(TypeRef type, string[] path)
    {
        if (type == TypeRef.ResourceOf(ResourceKind.Image)) { yield return path; yield break; }
        if (type.Shape != ValueShape.Record) yield break;
        foreach (var field in type.Fields)
            foreach (var child in ImageMembers(field.Type, path.Append(field.Id).ToArray())) yield return child;
    }

    /// <summary>
    /// 断线时只退订"由这条连线建立的"图像来源：原厂断开连线走 IO 退订（<c>VmProcedure.cs:846-856</c>，
    /// <c>IfDelete:true</c> 清 <c>RelateIO</c>），不按连线 id 记账。若目标已被改绑到别处，则不动。
    /// </summary>
    internal static ToolConfiguration? RemoveAutomaticImageBinding(AdmittedToolConfiguration admitted,
        string sourceNodeId)
    {
        ArgumentNullException.ThrowIfNull(admitted);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceNodeId);
        if (admitted.Schema.WorkflowImageInputId is not { } port ||
            admitted.Configuration.Fields.Read(port) is not ReferenceSetting setting ||
            setting.Reference.NodeId != sourceNodeId) return null;
        return admitted.WithFieldSettings(new Dictionary<string, ParameterSetting>
        {
            [port] = setting with { RebindingReason = "图像输入未连接。" }
        }).Configuration;
    }
}
