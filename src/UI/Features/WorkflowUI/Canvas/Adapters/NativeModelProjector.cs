using System;
using System.Collections.Generic;
using SunEyeVision.Application;
using SunEyeVision.Domain.Workflows;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.UI.Features.WorkflowUI.Canvas.Adapters;

/// <summary>
/// 把自研 <see cref="DocumentSession"/> 的流程/节点/连线/位置投影到托管内核，
/// 使原厂 <c>VmSolution</c> 与画布能显示同一份方案。
/// </summary>
/// <remarks>
/// 原厂方案文件由服务端整体序列化，自研方案是 JSON Schema 5–8，两套解析器不能互读
/// （实测：主窗拒绝内核 .Sev，VmSolution 也读不了自研文件）。因此改为“投影”：
/// 自研模型仍是编辑期真源，投影后内核才有一份可供原厂控件显示的同构数据。
/// 节点编号由内核 <c>nextNodeId</c> 单调分配，不再使用自研的 GlobalIndex 空缺池。
/// </remarks>
internal static class NativeModelProjector
{
    /// <summary>自研工具标识 → 原厂模块 DLL。缺失的工具不会静默跳过，会记入未映射清单。</summary>
    /// <remarks>标识取自各工具 <c>public const string Id</c>；图像源实际是 <c>ImageLoad</c>（不是 ImageSource）。</remarks>
    private static readonly Dictionary<string, string> ToolDllNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ImageLoad"] = "ImageSourceModule.dll",
        ["BlobAnalysis"] = "IMVSBlobFindModu.dll",
        ["BlobLabels"] = "IMVSBlobFindLabelsModu.dll",
        ["CircleCircleMeasure"] = "IMVSC2CMeasureModu.dll",
        ["CircleFind"] = "IMVSCircleFindModu.dll",
        ["ColorExtract"] = "IMVSColorExtractModu.dll",
        ["ContourMatch"] = "IMVSContourMatchModu.dll",
        ["DataClassification"] = "DataClassificationModule.dll",
        ["DivideImage"] = "IMVSDivideImageModu.dll",
        ["FrameMean"] = "IMVSFrameMeanModu.dll",
        ["GrayMatch"] = "IMVSGrayMatchModuVA.dll",
        ["If"] = "IfModule.dll",
        ["IntensityMeasure"] = "IMVSIntensityMeasureModu.dll",
        ["LineFind"] = "IMVSLineFindModu.dll",
        ["MachineLearningClassifier"] = "IMVSMachineLearningClassifierModu.dll",
        ["MarkFind"] = "IMVSMarkFindModu.dll",
        ["PixelCount"] = "IMVSPixelCountModuVA.dll",
        ["PointPointMeasure"] = "IMVSP2PMeasureModu.dll"
    };

    /// <summary>投影结果：自研节点 Id → 内核节点号，以及未映射的工具标识。</summary>
    internal sealed record ProjectionResult(IReadOnlyDictionary<string, uint> NodeIds, IReadOnlyList<string> UnmappedTools);

    internal static ProjectionResult Project(DocumentSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        var handle = CVmObjectBase.mhandle;
        var nodeIds = new Dictionary<string, uint>(StringComparer.Ordinal);
        var unmapped = new List<string>();
        var seenUnmapped = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // 先清空内核里已有的流程，保证投影是幂等的。
        ServerSDKAPI.IMVS_CloseSolution(handle);

        foreach (WorkflowDefinition workflow in session.GetWorkflows())
        {
            var processInfo = default(ImvsSdkDefine.IMVS_PROCESS_INFO);
            int processCode = ServerSDKAPI.IMVS_AddOneProcess(handle, workflow.Name, ref processInfo);
            if (processCode != 0)
            {
                SunEyeVision.SourceCommon.Log.LogHelper.Info($"[NativeProjector] 建流程失败 code={processCode} name={workflow.Name}");
                continue;
            }
            IReadOnlyList<NodeDefinition> nodes = session.GetNodes(workflow.Id);
            SunEyeVision.SourceCommon.Log.LogHelper.Info($"[NativeProjector] 流程 {workflow.Name} pid={processInfo.nProcID} 节点数={nodes.Count}");
            foreach (NodeDefinition node in nodes)
            {
                if (!ToolDllNames.TryGetValue(node.ToolType, out string? dllName))
                {
                    if (seenUnmapped.Add(node.ToolType))
                    {
                        unmapped.Add(node.ToolType);
                    }
                    continue;
                }
                var input = new ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO
                {
                    nParentNodeType = 1u,
                    nParentNodeID = processInfo.nProcID,
                    strModuleDllName = StringUtil.UTF8GetFixLenBytes(dllName, 64),
                    strDisplayName = StringUtil.UTF8GetFixLenBytes(node.DispName, 256),
                    nWaitTime = 5000u,
                    nReserved = new uint[4]
                };
                var info = default(ImvsSdkDefine.IMVS_MODULE_INFO);
                int moduleCode = ServerSDKAPI.IMVS_AddOneModule(handle, ref input, ref info);
                SunEyeVision.SourceCommon.Log.LogHelper.Info($"[NativeProjector] 建模块 {node.ToolType} dll={dllName} code={moduleCode} nodeId={info.nNodeID}");
                if (moduleCode == 0)
                {
                    nodeIds[node.Id] = info.nNodeID;
                }
            }

            foreach (ConnectionDefinition connection in session.GetConnections(workflow.Id))
            {
                if (nodeIds.TryGetValue(connection.SourceNodeId, out uint source)
                    && nodeIds.TryGetValue(connection.TargetNodeId, out uint target))
                {
                    ServerSDKAPI.IMVS_ConnectOneModule(handle, source, target);
                }
            }

            foreach (NodeDefinition node in nodes)
            {
                if (nodeIds.TryGetValue(node.Id, out uint moduleId))
                {
                    ApplyPosition(handle, moduleId, node.PositionX, node.PositionY);
                }
            }
        }

        SunEyeVision.SourceModel.Model.VmSolution.Instance.ReloadFromKernel();
        var solution = SunEyeVision.SourceModel.Model.VmSolution.Instance;
        var children = ((SunEyeVision.SourceContracts.IChildren)solution).Children;
        int firstModules = children.Count > 0 && children[0] is SunEyeVision.SourceModel.Model.VmProcedure first ? first.Modules.Count : -1;
        SunEyeVision.SourceCommon.Log.LogHelper.Info($"[NativeProjector] 投影完成 流程={children.Count} 首流程模块数={firstModules} 节点映射={nodeIds.Count}");
        return new ProjectionResult(nodeIds, unmapped);
    }

    /// <summary>把画布坐标写进原厂 UI 参数 Position（与原厂 VmModuleSet.LoadConnections 读取的键一致）。</summary>
    private static void ApplyPosition(IntPtr handle, uint moduleId, double x, double y)
    {
        byte[] payload = new byte[8];
        BitConverter.GetBytes((int)Math.Round(x)).CopyTo(payload, 0);
        BitConverter.GetBytes((int)Math.Round(y)).CopyTo(payload, 4);
        IntPtr buffer = System.Runtime.InteropServices.Marshal.AllocHGlobal(payload.Length);
        try
        {
            System.Runtime.InteropServices.Marshal.Copy(payload, 0, buffer, payload.Length);
            ServerSDKAPI.IMVS_SetUIParamValue(handle, moduleId, "Position", buffer, (uint)payload.Length, 1000u);
        }
        finally
        {
            System.Runtime.InteropServices.Marshal.FreeHGlobal(buffer);
        }
    }
}
