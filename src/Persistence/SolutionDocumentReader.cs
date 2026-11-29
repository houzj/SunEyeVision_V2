using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using SunEyeVision.Domain.Persistence;
using SunEyeVision.Domain.Solutions;
using SunEyeVision.Domain.Workflows;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Persistence.Variables;

namespace SunEyeVision.Persistence;

/// <summary>Strictly materializes an independent candidate. Application performs admitted-definition validation and publishes it.</summary>
public static class SolutionDocumentReader
{
    public static SolutionReadCandidate Read(ReadOnlySpan<byte> utf8,IReadOnlyDictionary<string,FrozenToolDeclarations> declarations,
        FrozenVariableTypeCatalog variableTypes,JsonSerializerOptions sourceOptions,DecodedResourcesScope scope,IVariableValueExtensionCodec? extension=null,string? baseDirectory=null,
        Func<string,FieldSettings,ToolSchema,ToolSchema>? expandSettings=null)
    {
        ArgumentNullException.ThrowIfNull(declarations);ArgumentNullException.ThrowIfNull(variableTypes);
        ArgumentNullException.ThrowIfNull(sourceOptions);ArgumentNullException.ThrowIfNull(scope);
        scope.ClaimDecode();
        try
        {
            if(extension is not null && !ReferenceEquals(extension.Scope,scope)) throw new InvalidOperationException("Codec and candidate must use the same decode resource scope.");
            var options=SolutionSerializationOptions.Configure(sourceOptions,extension);
            var json=new UTF8Encoding(false,true).GetString(utf8).TrimStart('\uFEFF');
            SolutionDocumentValidator.CheckDuplicateKeys(json);
            // 旧格式先升级再校验：5→6 只删引用绑定的 OriginId/RebindingReason（绑定改由连接图派生）。
            // 升级后的字节同时作为候选的固有内容，避免"打开是旧格式、保存才变新格式"的两份真值。
            json=SolutionFormatPolicy.UpgradeToCurrent(json);
            var upgradedBytes=new UTF8Encoding(false).GetBytes(json);
            using(var inspected=JsonDocument.Parse(json))
            {
                SolutionFormatPolicy.ValidateReadable(inspected.RootElement);
                var suspended=SuspendedStructurePreflight.Inspect(inspected.RootElement);
                if(suspended.Count!=0)throw new SuspendedStructureException(suspended);
            }
            var root=JsonNode.Parse(json) as JsonObject ?? throw new JsonException("Solution root must be an object.");
            var diagnostics=new List<PersistenceDiagnostic>();
            SolutionDocumentValidator.Prepare(root,diagnostics,variableTypes,options);
            var files=EmbeddedFileCatalog.Parse(root);scope.RegisterNew(files);
            var resources=new SolutionResourceResolver(baseDirectory,files).Inspect(root,diagnostics,declarations);
            files.ValidateReferences(resources);
            var workflows=Array.AsReadOnly(((JsonArray?)root["Workflows"] ?? new JsonArray()).Select(flow=>ReadWorkflow(flow!,declarations,options,expandSettings)).ToArray());
            return new SolutionReadCandidate(scope,upgradedBytes)
            {
                EmbeddedFiles=files,
                Id=Required(root,"Id"),Name=Text(root,"Name",string.Empty),Description=Text(root,"Description",string.Empty),Version=Text(root,"Version","1.0"),
                AdditionalData=Value<Dictionary<string,JsonElement>?>(root,"AdditionalData",options,null),
                Workflows=workflows,GlobalVariables=List<GlobalVariable>(root,"GlobalVariables",options),Devices=List<Device>(root,"Devices",options),
                Communications=List<Communication>(root,"Communications",options),CommunicationEvents=List<CommunicationEventDefinition>(root,"CommunicationEvents",options),
                CommunicationSendEvents=List<CommunicationSendEventDefinition>(root,"CommunicationSendEvents",options),CommunicationHeartbeats=List<CommunicationHeartbeatDefinition>(root,"CommunicationHeartbeats",options),
                CommunicationTriggers=List<CommunicationTriggerDefinition>(root,"CommunicationTriggers",options),CommunicationResponses=Value(root,"CommunicationResponses",options,new CommunicationResponseConfiguration())!,
                DatabaseConfiguration=Value<DatabaseConfiguration?>(root,"DatabaseConfiguration",options,null),ExecutionStrategy=Value<ExecutionStrategy?>(root,"ExecutionStrategy",options,null),
                VersionHistory=List<SolutionVersion>(root,"VersionHistory",options),ResourcePlan=resources,Diagnostics=diagnostics.AsReadOnly()
            };
        }
        catch (Exception error) { scope.ReleaseAfterFailure(error); throw; }
    }
    private static WorkflowReadCandidate ReadWorkflow(JsonNode node,IReadOnlyDictionary<string,FrozenToolDeclarations> declarations,JsonSerializerOptions options,
        Func<string,FieldSettings,ToolSchema,ToolSchema>? expandSettings)
    {
        var root=node as JsonObject ?? throw new JsonException("Workflow must be an object.");
        var nodes=Array.AsReadOnly(((JsonArray?)root["Nodes"] ?? new JsonArray()).Select(n=>ReadNode(n!,declarations,expandSettings)).ToArray());
        var edges=Array.AsReadOnly(((JsonArray?)root["Connections"] ?? new JsonArray()).Select(e=>ReadEdge(e!,options)).ToArray());
        var comments=Array.AsReadOnly(((JsonArray?)root["Comments"] ?? new JsonArray()).Select(c=>ReadComment(c!)).ToArray());
        return new(Required(root,"Id"),Text(root,"Name",string.Empty),Bool(root,"IsSubroutine",false),
            Value(root,"RootConfiguration",options,new RootWorkflowConfiguration())!,Value(root,"WorkspaceSettings",options,new RootWorkspaceSettings())!,nodes,edges,ReadAdditionalData(root),comments);
    }
    private static CommentReadCandidate ReadComment(JsonNode node)
    {
        var root=node as JsonObject ?? throw new JsonException("Comment must be an object.");
        var width=Finite(root,"Width",0); var height=Finite(root,"Height",0);
        if(width<=0||height<=0) throw new JsonException("批注宽高必须是有限正数。");
        return new(Required(root,"Name"),Text(root,"Text",string.Empty),Finite(root,"X",0),Finite(root,"Y",0),width,height,
            (int)Finite(root,"ZIndex",0));
    }
    private static NodeReadCandidate ReadNode(JsonNode node,IReadOnlyDictionary<string,FrozenToolDeclarations> declarations,
        Func<string,FieldSettings,ToolSchema,ToolSchema>? expandSettings)
    {
        var root=node as JsonObject ?? throw new JsonException("Node must be an object.");
        var tool=Required(root,"ToolType");
        if(!declarations.TryGetValue(tool,out var declared)||declared.ToolId!=tool)throw new JsonException("Tool declaration is unavailable or mismatched: "+tool);
        if(root["Configuration"] is not JsonObject configuration)throw new JsonException("Node configuration is required.");
        using var document=JsonDocument.Parse(configuration.ToJsonString());var value=document.RootElement;
        var keys=value.EnumerateObject().Select(p=>p.Name).ToHashSet(StringComparer.Ordinal);
        if(!keys.SetEquals(new[]{"ToolId","Fields","CurrentValues","ParameterBindingOrder"}) || value.GetProperty("ToolId").GetString()!=tool)
            throw new JsonException("Configuration requires the same ToolId and exact fields.");
        var fieldsElement=value.GetProperty("Fields");
        var declaredPorts=ToolFieldSpace.Combine(declared.Schema,declared.SettingsSchema,declared.DisplaySchema).ToArray();
        // 动态子项（原厂 IDynamicChild）展开前，槽位端口尚未声明，未知身份要容忍；
        // 非动态工具没有"待展开"的端口，读入即严格：未知字段直接拒绝，避免静默丢数据。
        var fields=DeclaredFieldJson.Read(declared,fieldsElement,false,ignoreUnknown:expandSettings is not null)
            .ToDictionary(pair=>pair.Key,pair=>pair.Value,StringComparer.Ordinal);
        // 动态子项：先按静态声明读取数量，再按节点条数展开设置端口并重新解析。
        if(expandSettings is not null)
        {
            var probe=new SunEyeVision.Plugin.Contracts.FieldSettings(declaredPorts,fields);
            var expanded=expandSettings(tool,probe,declared.SettingsSchema);
            if(!string.Equals(expanded.Fingerprint,declared.SettingsSchema.Fingerprint,StringComparison.Ordinal))
            {
                declared=declared.WithSettingsSchema(expanded);
                declaredPorts=ToolFieldSpace.Combine(declared.Schema,declared.SettingsSchema,declared.DisplaySchema).ToArray();
            }
            // 展开完成后（无论端口是否变化）再严格解析一次：仍然未知的身份说明方案里有脏字段，必须报错。
            fields=DeclaredFieldJson.Read(declared,fieldsElement,false,ignoreUnknown:false)
                .ToDictionary(pair=>pair.Key,pair=>pair.Value,StringComparer.Ordinal);
        }
        // 原件显示特性取值是"每个特性独立回退"：读不到就给类型默认值
        // （ObjectBase.cs:861-885 的 GetValueByType → GetDefaultValue），根本没有 Required 维度，
        // 因此旧方案缺显示字段时对全部显示端口补声明默认值，不按 Required 过滤。
        foreach(var port in declared.DisplaySchema.Inputs)
            if(declared.DisplayDefaults.Read(port.Id) is ConstantSetting fallback)
                fields.TryAdd(port.Id,fallback);
        foreach(var pair in declared.SettingsDefaults.Capture())
            fields.TryAdd(pair.Key,pair.Value);
        var current=DeclaredFieldJson.Read(declared,value.GetProperty("CurrentValues"),true).ToDictionary(p=>p.Key,p=>p.Value as ConstantSetting ?? throw new JsonException("Current values require constants."),StringComparer.Ordinal);
        var order=value.GetProperty("ParameterBindingOrder").EnumerateArray().Select(p=>p.ValueKind==JsonValueKind.String?p.GetString()!:throw new JsonException("Binding order requires field identities.")).ToArray();
        var ports=declaredPorts;
        var config=new ToolConfiguration(tool,new FieldSettings(ports,fields),current,parameterBindingOrder:order);
        return new(Required(root,"Id"),Text(root,"Name",string.Empty),Text(root,"DispName",string.Empty),tool,Int(root,"GlobalIndex",-1),Int(root,"LocalIndex",-1),Bool(root,"IsEnabled",true),
            OptionalText(root,"SubroutineId"),OptionalText(root,"SelectedDisplayReference"),ReadDisplayOverlays(root),Finite(root,"PositionX",0),Finite(root,"PositionY",0),Finite(root,"Width",140),Finite(root,"Height",90),config,ReadAdditionalData(root));
    }
    private static ImageOverlaySelection? ReadDisplayOverlays(JsonObject root)
    {
        if(root["DisplayOverlays"] is null)return null;
        if(root["DisplayOverlays"] is not JsonObject value||value.Count!=2||value["Slots"] is not JsonArray slots)
            throw new JsonException("DisplayOverlays requires a background and fixed overlay slots.");
        string Canonical(string text)
        {
            var reference=ParameterSettingCanonical.Deserialize(text);
            if(reference.Selection is not (BindingSelection.AllItems or BindingSelection.AtConstant)||
                ParameterReferenceRules.SelectedType(reference)!=TypeRef.ResourceOf(ResourceKind.Image))
                throw new JsonException("DisplayOverlays references must select one declared image.");
            return ParameterSettingCanonical.Serialize(reference);
        }
        return new(Canonical(Required(value,"Background")),slots.Select(item=>item is null?null:Canonical(item.GetValue<string>())));
    }
    private static IReadOnlyDictionary<string,JsonElement>? ReadAdditionalData(JsonObject root)
    {
        if (root["AdditionalData"] is null) return null;
        if (root["AdditionalData"] is not JsonObject value) throw new JsonException("AdditionalData must be an object.");
        using var doc=JsonDocument.Parse(value.ToJsonString());
        return new System.Collections.ObjectModel.ReadOnlyDictionary<string,JsonElement>(doc.RootElement.EnumerateObject().ToDictionary(p=>p.Name,p=>p.Value.Clone(),StringComparer.Ordinal));
    }
    private static ConnectionReadCandidate ReadEdge(JsonNode node,JsonSerializerOptions options)
    {
        var root=node as JsonObject ?? throw new JsonException("Connection must be an object.");
        var manual=Value<List<CanvasPoint>?>(root,"ManualPathPoints",options,null);
        return new(Required(root,"Id"),Required(root,"SourceNodeId"),Required(root,"TargetNodeId"),Text(root,"SourcePort",string.Empty),Text(root,"TargetPort",string.Empty),manual is null?null:Array.AsReadOnly(manual.ToArray()));
    }
    private static IReadOnlyList<T> List<T>(JsonObject root,string name,JsonSerializerOptions options)
        => Array.AsReadOnly((Value<List<T>?>(root,name,options,null) ?? new List<T>()).ToArray());
    private static T? Value<T>(JsonObject root,string name,JsonSerializerOptions options,T? fallback)
        => root.TryGetPropertyValue(name,out var node) && node is not null ? JsonSerializer.Deserialize<T>(node.ToJsonString(),options) : fallback;
    private static string Required(JsonObject root,string name) => OptionalText(root,name) is { Length:>0 } value && !string.IsNullOrWhiteSpace(value) ? value : throw new JsonException(name+" is required.");
    private static string? OptionalText(JsonObject root,string name) => root[name] is null ? null : root[name]!.GetValue<string>();
    private static string Text(JsonObject root,string name,string fallback) => OptionalText(root,name) ?? fallback;
    private static int Int(JsonObject root,string name,int fallback) => root[name] is null ? fallback : root[name]!.GetValue<int>();
    private static bool Bool(JsonObject root,string name,bool fallback) => root[name] is null ? fallback : root[name]!.GetValue<bool>();
    private static double Finite(JsonObject root,string name,double fallback) { var number=root[name] is null?fallback:root[name]!.GetValue<double>();return double.IsFinite(number)?number:throw new JsonException("Node layout must be finite: "+name); }
}
