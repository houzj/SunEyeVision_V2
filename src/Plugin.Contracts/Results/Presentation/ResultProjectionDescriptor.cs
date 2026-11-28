namespace SunEyeVision.Plugin.Contracts.Results.Presentation;

public enum ResultProjectionKind { None, PropertyList, StandardTable, Renderer }
public enum ResultCardinality { One, Many }

/// <summary>Schema-relative existing Port/record identities, not a second type system or runtime object path.</summary>
public sealed class ResultFieldPath
{
    public ResultFieldPath(string portId,IEnumerable<string>? memberFieldPath=null)
    {
        if(string.IsNullOrWhiteSpace(portId))throw new ArgumentException("A declared port is required.");
        PortId=portId;var members=(memberFieldPath??Array.Empty<string>()).ToArray();
        if(members.Any(string.IsNullOrWhiteSpace))throw new ArgumentException("Record member identities cannot be empty.");
        MemberFieldPath=Array.AsReadOnly(members);
    }
    public string PortId{get;} public IReadOnlyList<string> MemberFieldPath{get;}
    internal TypeRef Resolve(ToolSchema schema)
    {
        var type=schema.Outputs.SingleOrDefault(port=>port.Id==PortId)?.Type??throw new ArgumentException("Projection output is not declared.");
        foreach(var member in MemberFieldPath)type=Project(type,member);
        return type;
    }
    private static TypeRef Project(TypeRef type,string member)
    {
        if(type.Shape==ValueShape.Sequence)return TypeRef.SequenceOf(Project(type.Element!,member),type.Count);
        if(type.Shape!=ValueShape.Record)throw new ArgumentException("Projection can traverse only declared record members.");
        return type.Fields.SingleOrDefault(field=>field.Id==member)?.Type??throw new ArgumentException("Projection member is not declared.");
    }
}
public sealed record ResultColumnDescriptor(string Key,string DisplayName,ResultFieldPath? Value,
    string Unit="",int? DecimalPlaces=null,ResultFieldPath? ValidWhen=null,ResultFieldPath? Geometry=null,
    ResultFieldPath? GeometrySource=null,string? UnavailableReason=null,bool UseSinglePrecision=false,string? DisplayNameResourceKey=null,
    bool Highlight=true,
    // 原厂 ArrayMatch 列：值不是行记录成员，而是该顶层序列端口的第 i 项
    // （Display.xml 的 Colume 配 ArrayMatch="true"；行装配按 DataList.Colume[j] 取，
    // decompiled/.../ModuleDisplayDecorator.cs:1000）。为 null 时按 Value 取行内成员。
    string? ArraySourcePortId=null);

/// <summary>
/// 图表源（原件 Display.xml 的 datachart 对象）：一条已发布数值序列 + 系列名，
/// 以及原件 <c>Width</c> 特性（0 = 未声明，图表与结果表并存）。
/// </summary>
public sealed record ResultChartDescriptor(ResultFieldPath Values,string Label,int Width=0);

/// <summary>Bounded display declaration. Reads a published snapshot; never runs an algorithm or recomputes judgments.</summary>
public sealed class ResultProjectionDescriptor
{
    public ResultProjectionDescriptor(ResultProjectionKind kind,ResultCardinality cardinality,
        IEnumerable<ResultColumnDescriptor>? columns=null,ResultFieldPath? rows=null,string? elementIdentityFieldId=null,string? rendererKey=null,
        ResultChartDescriptor? chart=null)
    {
        if(!Enum.IsDefined(kind)||!Enum.IsDefined(cardinality))throw new ArgumentException("Unknown projection kind or cardinality.");
        Kind=kind;Cardinality=cardinality;Rows=rows;ElementIdentityFieldId=elementIdentityFieldId;RendererKey=rendererKey;Chart=chart;
        if(chart is not null&&(string.IsNullOrWhiteSpace(chart.Label)||chart.Width<0))
            throw new ArgumentException("A chart requires a series caption and a nonnegative width.");
        Columns=Array.AsReadOnly((columns??Array.Empty<ResultColumnDescriptor>()).ToArray());
        if(Columns.Any(column=>column is null||string.IsNullOrWhiteSpace(column.Key)||column.DisplayName is null||column.Unit is null
            ||(column.Value is null?(string.IsNullOrWhiteSpace(column.UnavailableReason)||column.ValidWhen is not null||column.Geometry is not null||column.GeometrySource is not null||column.DecimalPlaces is not null||column.Unit.Length!=0):column.UnavailableReason is not null)
            ||column.DecimalPlaces is <0 or >15||column.DisplayNameResourceKey is {} key&&string.IsNullOrWhiteSpace(key))
            ||Columns.Select(column=>column.Key).Distinct(StringComparer.Ordinal).Count()!=Columns.Count)
            throw new ArgumentException("Columns require unique keys, declared values and bounded formatting.");
        if(Columns.Any(column=>column.Value is null)&&kind!=ResultProjectionKind.StandardTable)throw new ArgumentException("Display-only unavailable columns require a standard table.");
        if(kind==ResultProjectionKind.None&&(Columns.Count!=0||rows is not null||elementIdentityFieldId is not null||rendererKey is not null||chart is not null))
            throw new ArgumentException("None has no display sources.");
        if(kind!=ResultProjectionKind.None&&cardinality==ResultCardinality.Many&&(rows is null||string.IsNullOrWhiteSpace(elementIdentityFieldId)))
            throw new ArgumentException("Collection rows require an explicit declared source and stable element identity.");
        if(cardinality==ResultCardinality.One&&(rows is not null||elementIdentityFieldId is not null))throw new ArgumentException("One-row projection reads scalar output sources directly.");
        if((kind==ResultProjectionKind.Renderer)!=!string.IsNullOrWhiteSpace(rendererKey))throw new ArgumentException("Only registered renderer projections declare a renderer key.");
    }
    public ResultProjectionKind Kind{get;} public ResultCardinality Cardinality{get;} public IReadOnlyList<ResultColumnDescriptor> Columns{get;}
    public ResultFieldPath? Rows{get;} public string? ElementIdentityFieldId{get;} public string? RendererKey{get;}
    /// <summary>原件 datachart 图表源；为空表示该工具的结果区没有图表。</summary>
    public ResultChartDescriptor? Chart{get;}
    public IReadOnlyList<Diagnostic> Validate(ToolSchema schema)
    {
        var issues=new List<Diagnostic>();
        try
        {
            if(Chart is {} chart)
            {
                var values=chart.Values.Resolve(schema);
                if(values.Shape!=ValueShape.Sequence||values.Element!.Shape!=ValueShape.Scalar
                    ||values.Element.Scalar is not (ScalarKind.Int64 or ScalarKind.Float64))
                    throw new ArgumentException("A chart source must be a declared sequence of numbers.");
            }
            if(Rows is not null)
            {
                var rows=Rows.Resolve(schema);
                if(rows.Shape!=ValueShape.Sequence||rows.Element!.Shape!=ValueShape.Record)throw new ArgumentException("Collection rows require a declared sequence of records.");
                var identity=rows.Element.Fields.SingleOrDefault(field=>field.Id==ElementIdentityFieldId);
                if(identity is null||!identity.Required||identity.Nullable||identity.Type.Shape!=ValueShape.Scalar
                    ||identity.Type.Scalar is not (ScalarKind.Int64 or ScalarKind.Text))throw new ArgumentException("Rows require a present immutable integer/text element identity; row number is not identity.");
            }
            TypeRef ResolveCell(ResultFieldPath path,string? arraySourcePortId=null)
            {
                var type=path.Resolve(schema);
                // 原厂 ArrayMatch 列直接取自顶层序列端口，元素类型即单元格类型。
                if(arraySourcePortId is not null)
                {
                    if(type.Shape!=ValueShape.Sequence)
                        throw new ArgumentException("An array column must reference a declared sequence output.");
                    return type.Element!;
                }
                if(Rows is null)return type;
                if(path.PortId!=Rows.PortId||!path.MemberFieldPath.Take(Rows.MemberFieldPath.Count).SequenceEqual(Rows.MemberFieldPath)
                    ||type.Shape!=ValueShape.Sequence)throw new ArgumentException("Each row cell must refer to the same declared row collection.");
                return type.Element!;
            }
            foreach(var column in Columns)
            {
                if(column.Value is null)continue; // Display-only: no schema or geometry source is fabricated.
                var cell=ResolveCell(column.Value,column.ArraySourcePortId);
                if(column.UseSinglePrecision&&(cell!=TypeRef.ScalarOf(ScalarKind.Float64)||column.DecimalPlaces is not null))
                    throw new ArgumentException("Single-precision display requires a floating-point cell without a fixed decimal format.");
                // StandardTable One is exactly one scalar per column. Complex declared values use
                // PropertyList/tree or a registered Renderer, never an implicit first sequence item.
                if(Kind==ResultProjectionKind.StandardTable&&Cardinality==ResultCardinality.One&&cell.Shape!=ValueShape.Scalar)
                    throw new ArgumentException("One-row standard table cells must be scalar; use a declared property/renderer view for complex values.");
                if(column.ValidWhen is not null&&ResolveCell(column.ValidWhen)!=TypeRef.ScalarOf(ScalarKind.Boolean))throw new ArgumentException("Validity is a published Boolean field, not a callback or business calculation.");
                if(column.Geometry is not null&&!ContainsGeometry(ResolveCell(column.Geometry)))throw new ArgumentException("Geometry source must contain declared geometry or a Region resource.");
                if(column.GeometrySource is {} origin)
                {
                    if(column.Geometry is null)throw new ArgumentException("A physical origin requires an explicit geometry field.");
                    var originType=origin.Resolve(schema);
                    if(Rows is {} rows&&origin.PortId==rows.PortId&&origin.MemberFieldPath.Take(rows.MemberFieldPath.Count).SequenceEqual(rows.MemberFieldPath))
                    {
                        if(originType.Shape!=ValueShape.Sequence)throw new ArgumentException("A row geometry origin must traverse the declared row sequence.");
                        originType=originType.Element!;
                    }
                    if(originType.Shape!=ValueShape.Resource||originType.Resource is not(ResourceKind.Region or ResourceKind.Image))
                        throw new ArgumentException("Physical geometry origins must explicitly name one image or region resource.");
                }
            }
        }
        catch(ArgumentException exception){issues.Add(new("result-projection",exception.Message));}
        return issues.AsReadOnly();
    }
    private static bool ContainsGeometry(TypeRef type)=>type.Shape==ValueShape.Geometry
        ||type.Shape==ValueShape.Resource&&type.Resource==ResourceKind.Region
        ||type.Element is not null&&ContainsGeometry(type.Element)||type.Fields.Any(field=>ContainsGeometry(field.Type));
}
