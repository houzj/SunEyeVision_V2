using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;
namespace SunEyeVision.Plugin.Contracts;
public enum DataType { Boolean, Integer, Number, Text, NumberArray, Image }
public sealed record Port(string Id, TypeRef Type, bool Required=true, bool Nullable=false, NumericStorage? Storage=null,
    FieldEditModes EditModes=FieldEditModes.None,FieldDefaultPresence DefaultPresence=FieldDefaultPresence.Unset,TextChoiceConstraint? Choices=null);
/// <summary>A control-flow output. It carries no value and gets no port identity: after a run the
/// tool reports which indexes it took, in declaration order, and the host maps those indexes to the
/// node's outgoing edges. This keeps branch selection inside the tool and successor resolution
/// outside it, which is how the original platform splits the two.</summary>
public sealed record ControlOutput(string Id, string DisplayName);
public sealed class ToolSchema
{
    public ToolSchema(IEnumerable<Port> inputs, IEnumerable<Port> outputs,ToolPresentation? presentation=null,string? workflowImageInputId=null,
        IEnumerable<OutputDisplayNode>? outputDisplay=null, IEnumerable<ControlOutput>? controlOutputs=null,
        IEnumerable<RoiGroupDeclaration>? roiGroups=null, IEnumerable<RoiAssistDeclaration>? assistGroups=null,
        IEnumerable<Port>? externalInputs=null, IEnumerable<Manifest.ToolResultRecord>? resultRecords=null,
        IEnumerable<Manifest.ToolResultImageObject>? imageObjects=null,
        IEnumerable<Manifest.ToolResultRowRecord>? rowRecords=null)
    {
        RoiGroups=Array.AsReadOnly((roiGroups??Array.Empty<RoiGroupDeclaration>()).ToArray());
        AssistGroups=Array.AsReadOnly((assistGroups??Array.Empty<RoiAssistDeclaration>()).ToArray());
        ExternalInputs=Array.AsReadOnly((externalInputs??Array.Empty<Port>()).ToArray());
        Inputs=Array.AsReadOnly(inputs.ToArray()); Outputs=Array.AsReadOnly(outputs.ToArray());
        // 外部端口由另一份契约声明（原厂 Algorithm.xml 的端口 + AlgorithmTab.xml 的界面），
        // 本契约只借它校验呈现，不重复登记身份。
        if (ExternalInputs.Any(port => port is null || string.IsNullOrWhiteSpace(port.Id))
            || ExternalInputs.Select(port => port.Id).Distinct(StringComparer.Ordinal).Count() != ExternalInputs.Count
            || ExternalInputs.Any(port => Inputs.Concat(Outputs).Any(own => own.Id == port.Id)))
            throw new ArgumentException("External ports must be unique and disjoint from this contract.", nameof(externalInputs));
        if (workflowImageInputId is not null && !Inputs.Any(port => port is not null && port.Id == workflowImageInputId && port.Type == TypeRef.ResourceOf(ResourceKind.Image)))
            throw new ArgumentException("Workflow image fallback must name a declared image input.", nameof(workflowImageInputId));
        WorkflowImageInputId=workflowImageInputId;
        foreach(var group in new[]{Inputs,Outputs})
            if(group.Any(p=>p is null || string.IsNullOrWhiteSpace(p.Id)) || group.Select(p=>p.Id).Distinct(StringComparer.Ordinal).Count()!=group.Count)
                throw new ArgumentException("Port identities must be nonempty and unique.");
        if (Inputs.Concat(Outputs).Any(p => p.Type is null))
            throw new ArgumentException("Ports require a declared type.");
        foreach(var port in Inputs.Concat(Outputs))NumericStorageRules.ValidateDeclaration(port);
        foreach(var port in Inputs.Concat(Outputs))
            if((port.EditModes&~(FieldEditModes.Constant|FieldEditModes.Reference|FieldEditModes.NumericGeometry|FieldEditModes.Gesture|FieldEditModes.DisplayExpression))!=0
                ||!Enum.IsDefined(port.DefaultPresence))throw new ArgumentException("Unknown editing capability or default-presence policy.");
        if(Inputs.Concat(Outputs).Any(port=>(port.EditModes&FieldEditModes.DisplayExpression)!=0&&(port.Type!=DataType.Text||port.Choices is not null)))
            throw new ArgumentException("Display expressions require a scalar non-enum text declaration.");
        if(Inputs.Concat(Outputs).Any(port=>port.Choices is not null&&port.Type!=TypeRef.ScalarOf(ScalarKind.Text)))throw new ArgumentException("Closed text choices require a scalar text port.");
        presentation?.Validate(Inputs, ExternalInputs);Presentation=presentation;
        OutputDisplay=OutputDisplayNode.Freeze(outputDisplay??Array.Empty<OutputDisplayNode>());
        OutputDisplayNode.Validate(OutputDisplay,Outputs);
        // 原厂 datarecord 的映射通道是「结果项名字」（Object.cs:1075-1078 在 result.pInfo 里按
        // strParamName 查），复合结果的子项在原件同样是独立结果项（如 BlobImageWidth），
        // 因此通道允许 `端口/成员/...` 逐级下钻。原件不校验结果项的类型（数组项也照原样映射，
        // 如像素统计的 Count），所以这里只在路径取不到时报错，不限制终点类型。
        ResultRecords=Array.AsReadOnly((resultRecords??Array.Empty<Manifest.ToolResultRecord>()).ToArray());
        foreach(var record in ResultRecords)
            foreach(var channel in record.Mapping)
            {
                var segments=channel.Split('/');
                var port=Outputs.SingleOrDefault(item=>item.Id==segments[0])
                    ??throw new ArgumentException("历史记录映射必须指向已声明的结果输出端口："+channel);
                var type=port.Type;
                for(var index=1;index<segments.Length;index++)
                {
                    var member=type.Shape==ValueShape.Record?type.Fields.SingleOrDefault(field=>field.Id==segments[index]):null;
                    if(member is null)throw new ArgumentException("历史记录映射的成员不存在："+channel);
                    type=member.Type;
                }
            }
        // 原件图像下拉的对象名与顺序来自 Display.xml 的 image/pixelinfoimage 对象，
        // 各自映射到一个已声明的图像输出端口。
        // 顺序规则（DisplayImageListDecorator.cs:268）：除 OutputMask 外的对象在前、OutputMask 统一排末尾；
        // OrderBy 是稳定排序，组内仍按声明顺序。
        ImageObjects=Array.AsReadOnly((imageObjects??Array.Empty<Manifest.ToolResultImageObject>())
            .OrderBy(item=>item.IsMask).ToArray());
        if(ImageObjects.Select(item=>item.PortId).Distinct(StringComparer.Ordinal).Count()!=ImageObjects.Count)
            throw new ArgumentException("图像对象声明的端口身份重复。");
        foreach(var item in ImageObjects)
            if(!Outputs.Any(port=>port.Id==item.PortId))
                throw new ArgumentException("图像对象必须指向已声明的结果输出端口："+item.PortId);
        // 逐行记录（原厂 ArrayMatch）按行序列展开，成员相对行记录逐级解析。
        RowRecords=Array.AsReadOnly((rowRecords??Array.Empty<Manifest.ToolResultRowRecord>()).ToArray());
        foreach(var record in RowRecords)
        {
            var rowsPort=Outputs.SingleOrDefault(port=>port.Id==record.RowsPortId)
                ??throw new ArgumentException("逐行历史记录必须指向已声明的行端口："+record.RowsPortId);
            if(rowsPort.Type.Shape!=ValueShape.Sequence||rowsPort.Type.Element!.Shape!=ValueShape.Record)
                throw new ArgumentException("逐行历史记录的行端口必须是记录序列："+record.RowsPortId);
            foreach(var member in record.Members)
            {
                var type=rowsPort.Type.Element!;
                foreach(var segment in member.Split('/'))
                    type=OutputDisplayNode.ResolveMember(type,segment);
            }
        }
        ControlOutputs=Array.AsReadOnly((controlOutputs??Array.Empty<ControlOutput>()).ToArray());
        if (ControlOutputs.Any(item => item is null || string.IsNullOrWhiteSpace(item.Id) || string.IsNullOrWhiteSpace(item.DisplayName))
            || ControlOutputs.Select(item => item.Id).Distinct(StringComparer.Ordinal).Count() != ControlOutputs.Count)
            throw new ArgumentException("Control output identities and display names must be nonempty and unique.");
        if (Inputs.Concat(Outputs).Any(port => ControlOutputs.Any(item => item.Id == port.Id)))
            throw new ArgumentException("Control outputs must not reuse a data port identity.");
        // IDs may contain punctuation. Length-prefixed fields avoid delimiter collisions
        // between one compound ID and several different ports.
        using var buffer=new MemoryStream();
        using(var writer=new BinaryWriter(buffer,Encoding.UTF8,true))
        {
            writer.Write(workflowImageInputId??"");
            foreach(var group in new[]{Inputs,Outputs})
            {
                writer.Write(group.Count);
                foreach(var port in group)
                {
                    writer.Write(port.Id);writer.Write(port.Type.Fingerprint);
                    writer.Write(port.Required);writer.Write(port.Nullable);
                    writer.Write(port.Storage is null?-1:(int)port.Storage.Value);
                    writer.Write((int)port.EditModes);writer.Write((int)port.DefaultPresence);
                    writer.Write(port.Choices?.Keys.Count??0);foreach(var choice in port.Choices?.Keys.OrderBy(key=>key,StringComparer.Ordinal)??Enumerable.Empty<string>())writer.Write(choice);
                }
            }
            // Labels/layout do not affect compatibility. Region-role relationships affect which source is consumed.
            var regions=presentation?.Regions??Array.Empty<RegionFieldGroup>();writer.Write(regions.Count);
            foreach(var region in regions.OrderBy(region=>region.Role,StringComparer.Ordinal)){writer.Write(region.Role);writer.Write(region.ModeFieldId);writer.Write(region.LocalGeometryFieldId);writer.Write(region.GeometrySourceFieldId);writer.Write(region.RegionSourceFieldId);}
            // Control outputs join the fingerprint only when declared. A tool without branch
            // capability must keep the exact fingerprint its saved solutions were written with,
            // so extending this declaration can never invalidate an existing solution.
            if (ControlOutputs.Count > 0)
            {
                writer.Write(ControlOutputs.Count);
                foreach (var output in ControlOutputs) { writer.Write(output.Id); writer.Write(output.DisplayName); }
            }
        }
        Fingerprint=Convert.ToHexString(SHA256.HashData(buffer.ToArray()));
    }
    public IReadOnlyList<Port> Inputs { get; }
    /// <summary>由其他契约声明、本契约呈现可引用的端口；不参与本契约的身份登记。</summary>
    public IReadOnlyList<Port> ExternalInputs { get; }
    public IReadOnlyList<Port> Outputs { get; }
    public ToolPresentation? Presentation { get; }
    public IReadOnlyList<OutputDisplayNode> OutputDisplay {get;}
    /// <summary>历史结果“模块数据”列的行声明（原厂 datarecord）；空表示该工具不产生历史文本。</summary>
    public IReadOnlyList<Manifest.ToolResultRecord> ResultRecords {get;}
    /// <summary>结果区图像下拉的图像对象声明（原厂 Display.xml 的 image/pixelinfoimage）。</summary>
    public IReadOnlyList<Manifest.ToolResultImageObject> ImageObjects {get;}
    /// <summary>逐行历史记录声明（原厂 datarecord 的 ArrayMatch）；空表示没有逐实例记录。</summary>
    public IReadOnlyList<Manifest.ToolResultRowRecord> RowRecords {get;}
    /// <summary>Declared control-flow outputs; empty for tools that cannot branch. Their order
    /// defines the branch indexes a run reports, which the host maps to outgoing edges.</summary>
    public IReadOnlyList<ControlOutput> ControlOutputs {get;}
    /// <summary>端口显示节点；端口只作为分组子行出现时也返回该节点，成员名沿用逐级 FieldId 下钻。</summary>
    public OutputDisplayNode? FindOutputDisplay(string portId,IEnumerable<string>? members=null)
    {
        var node=FindPortDisplay(portId);
        foreach(var member in members??Array.Empty<string>())node=node?.Children.SingleOrDefault(item=>item.FieldId==member);
        return node;
    }
    private OutputDisplayNode? FindPortDisplay(string portId)
        =>OutputDisplay.Select(item=>FindPortDisplay(item,portId,null)).FirstOrDefault(item=>item is not null);
    private static OutputDisplayNode? FindPortDisplay(OutputDisplayNode node,string portId,string? inheritedPort)
    {
        var target=node.PortId??inheritedPort??node.FieldId;
        if(target==portId)return node;
        foreach(var child in node.Children)
            if(FindPortDisplay(child,portId,target) is {} found)return found;
        return null;
    }
    public string? WorkflowImageInputId { get; }
    /// <summary>参数页 ROI 组声明；空表示该工具没有 ROI 组。</summary>
    public IReadOnlyList<RoiGroupDeclaration> RoiGroups { get; }
    /// <summary>参数页位置修正组声明；空表示该工具没有位置修正组。</summary>
    public IReadOnlyList<RoiAssistDeclaration> AssistGroups { get; }
    public string Fingerprint { get; }
}
public sealed class InputValues
{
    private readonly Dictionary<string,object?> _values;
    private readonly IReadOnlyDictionary<string,Port> _ports;
    /// <summary>Frozen declarations only. Inspecting them does not read/copy values or touch resources.</summary>
    public IReadOnlyDictionary<string,Port> Declarations=>_ports;
    public InputValues(IEnumerable<Port> ports,IReadOnlyDictionary<string,object?> values)
        : this(ports, values, false) { }
    /// <summary>Captures only outputs actually produced by a failed invocation, retaining the complete declaration.
    /// Present values undergo normal validation; missing required outputs remain explicitly missing.</summary>
    public static InputValues CaptureAvailableOutputs(IEnumerable<Port> outputs,IReadOnlyDictionary<string,object?> values)
        => new(outputs, values, true);
    private InputValues(IEnumerable<Port> ports,IReadOnlyDictionary<string,object?> values,bool allowMissingOutputs)
    {
        var specs=ports.ToDictionary(p=>p.Id,StringComparer.Ordinal);
        _ports=new ReadOnlyDictionary<string,Port>(specs);
        if(values.Keys.Any(k=>!specs.ContainsKey(k)))throw new ArgumentException("Undeclared input/output identity.");
        _values=new(StringComparer.Ordinal);
        foreach(var p in specs.Values)
        {
            if(!values.TryGetValue(p.Id,out var v)){ if(p.Required&&!allowMissingOutputs)throw new ArgumentException($"Missing required port {p.Id}"); continue; }
            _values[p.Id]=ValueRules.Freeze(p,v);
        }
    }
    public bool Contains(string id)=>_values.ContainsKey(id);
    public DeclaredValueReader Read(string id)
    {
        if(!_ports.TryGetValue(id,out var port))throw new KeyNotFoundException(id);
        return _values.TryGetValue(id,out var value)?new(port.Type,value):new(port.Type,null,true);
    }
    public T Get<T>(string id)
    {
        if(!_values.TryGetValue(id,out var v))throw new KeyNotFoundException(id);
        if(v is T t)return (T)ValueRules.Copy(t)!;
        if(v is null && default(T) is null)return default!;
        throw new InvalidOperationException($"Port {id} is not {typeof(T).Name}");
    }
    public IReadOnlyDictionary<string,object?> CopyValues()=>new ReadOnlyDictionary<string,object?>(_values.ToDictionary(p=>p.Key,p=>ValueRules.Copy(p.Value),StringComparer.Ordinal));
    public IEnumerable<IReadOnlyImage> Images()=>_values.Values.SelectMany(ValueRules.Images).Distinct(ReferenceEqualityComparer.Instance).Cast<IReadOnlyImage>();
    public IEnumerable<IReadOnlyRegion> Regions()=>_values.Values.SelectMany(ValueRules.Regions).Distinct(ReferenceEqualityComparer.Instance).Cast<IReadOnlyRegion>();
}
public static class ValueRules
{
    public static object? Freeze(Port port,object? value)
    {
        NumericStorageRules.ValidateValue(port,value);
        if(value is not null&&port.Choices is not null&&(value is not string text||!port.Choices.Keys.Contains(text,StringComparer.Ordinal)))
            throw new ArgumentException($"Value is outside the closed text choices for {port.Id}");
        if(value is null)return port.Nullable?null:throw new ArgumentException($"Port {port.Id} disallows null");
        if(port.Type.Shape==ValueShape.Record)
        {
            if(value is RecordValue record && record.Declaration==port.Type)return record;
            if(value is IReadOnlyDictionary<string,object?> fields)return new RecordValue(port.Type,fields);
            throw new ArgumentException($"Invalid record for {port.Id}");
        }
        if(port.Type.Shape==ValueShape.Sequence && !(port.Type.Element==(TypeRef)DataType.Number && value is double[]))
        {
            if(value is SequenceValue sequence && sequence.Declaration==port.Type)return sequence;
            if(value is Array sourceArray && sourceArray.Rank==1)return new SequenceValue(port.Type,sourceArray.Cast<object?>());
            throw new ArgumentException($"Invalid sequence for {port.Id}");
        }
        bool valid = port.Type.Shape switch {
            ValueShape.Scalar => port.Type.Scalar switch {
                ScalarKind.Boolean => value is bool, ScalarKind.Int64 => value is long,
                ScalarKind.Float64 => value is double d && double.IsFinite(d), ScalarKind.Text => value is string,
                _ => false },
            ValueShape.Sequence => port.Type.Element == (TypeRef)DataType.Number &&
                value is double[] a && port.Type.Count.Accepts(a.Length) && a.All(double.IsFinite),
            ValueShape.Resource => port.Type.Resource switch {
                ResourceKind.Image => value is IReadOnlyImage,
                ResourceKind.Region => value is IReadOnlyRegion,
                _ => false },
            ValueShape.Geometry => value is GeometryValue geometry && geometry.Kind==port.Type.Geometry && geometry.Frame==port.Type.Frame,
            _ => false };
        if(!valid)throw new ArgumentException($"Invalid value type for {port.Id} ({port.Type})");
        if(value is IReadOnlyImage image)ResourceContractRules.ValidateImage(image);
        if(value is IReadOnlyRegion region)ResourceContractRules.ValidateRegion(region);
        return value is double[] array?array.Clone():value;
    }
    internal static object? Copy(object? value)=>value is double[] array?array.Clone():value;
    internal static IEnumerable<IReadOnlyImage> Images(object? value)
    {
        if(value is IReadOnlyImage image)yield return image;
        else if(value is RecordValue record){foreach(var item in record.Images())yield return item;}
        else if(value is SequenceValue sequence){foreach(var element in sequence)foreach(var item in Images(element))yield return item;}
    }
    internal static IEnumerable<IReadOnlyRegion> Regions(object? value)
    {
        if(value is IReadOnlyRegion region)yield return region;
        else if(value is IReadOnlyImage image)yield return image.EffectiveDomain;
        else if(value is RecordValue record){foreach(var item in record.Regions())yield return item;}
        else if(value is SequenceValue sequence){foreach(var element in sequence)foreach(var item in Regions(element))yield return item;}
    }
}
public sealed class OutputReference
{
    public OutputReference(string nodeId,string portId,TypeRef type,IEnumerable<string>? memberFieldPath=null,
        BindingSelection? selection=null,string? scopeId=null,NumericStorage? storage=null)
    {
        if(string.IsNullOrWhiteSpace(nodeId)||string.IsNullOrWhiteSpace(portId))throw new ArgumentException("Stable node and field identities are required.");
        if(scopeId is not null && string.IsNullOrWhiteSpace(scopeId))throw new ArgumentException("An explicit scope identity cannot be empty.",nameof(scopeId));
        NodeId=nodeId;PortId=portId;Type=type??throw new ArgumentNullException(nameof(type));
        NumericStorageRules.ValidateDeclaration(new Port(portId,type,Storage:storage));
        Storage=NumericStorageRules.Effective(type,storage);
        MemberFieldPath=Array.AsReadOnly((memberFieldPath??Array.Empty<string>()).ToArray());
        if(MemberFieldPath.Any(string.IsNullOrWhiteSpace))throw new ArgumentException("Member field identities must be nonempty.");
        Selection=selection??BindingSelection.All;ScopeId=scopeId;
    }
    public string NodeId {get;}
    public string PortId {get;}
    public TypeRef Type {get;}
    public NumericStorage? Storage {get;}
    public string? ScopeId {get;}
    public IReadOnlyList<string> MemberFieldPath {get;}
    public BindingSelection Selection {get;}
}
public static class BindingValidator
{
    public static Diagnostic? Validate(OutputReference reference,ToolSchema source)
    {
        var p=source.Outputs.SingleOrDefault(p=>p.Id==reference.PortId);
        return p is null?new("missing-output","Output removed",reference.PortId):p.Type!=reference.Type?new("type-changed","Output type changed",reference.PortId):null;
    }
}
