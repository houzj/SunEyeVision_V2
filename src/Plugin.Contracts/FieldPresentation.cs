namespace SunEyeVision.Plugin.Contracts;

/// <summary>Finite UI-neutral layout; conditions address declared stable field IDs, never CLR paths.</summary>
public sealed record FieldCondition(string FieldId, object? Value, bool Negate = false);
/// <summary>State-dependent text shown beside one constant Boolean control.</summary>
public sealed record BooleanStateTips(string Selected,string Unselected="");
/// <param name="DecimalPlaces">Fixed fractional digits, or null for an explicitly unformatted numeric text composition.</param>
public sealed record FieldLayout(string Page, string Section, FieldCondition? VisibleWhen=null,
    string? PairWith=null, bool Advanced=false, double? Minimum=null, double? Maximum=null,
    int? DecimalPlaces=2, bool AllowReference=true,
    string? DialogGroup=null, string? DialogTitle=null, bool DialogPrimary=false,
    double Increment=1, double? PairMinimum=null, double? PairMaximum=null, FieldCondition? OrVisibleWhen=null,
    BooleanStateTips? BooleanTips=null, string? PairDisplayName=null, string? SourceCategory=null, bool ShowClearButton=true,
    // 原厂 Category 级开关：分组不显示标题 / 改本组参数即触发运行。
    bool NoHeader=false, bool CanTriggerRun=false,
    // 原厂 IsAbandon：端口与取值保留（算法兼容），但参数页不渲染这一行。
    bool Abandon=false,
    // 原厂 DisEnableOperation：条件成立时该行禁用（仍可见）。为空表示恒可用。
    FieldCondition? EnabledWhen=null);

public enum FieldEditorKind { Scalar, Choice, Record, Sequence, Geometry, Region, ResultPresentation, Image, FolderPath, Camera, Reference }
[Flags] public enum FieldEditModes { None=0, Constant=1, Reference=2, NumericGeometry=4, Gesture=8, DisplayExpression=16 }
public enum FieldDefaultPresence { Unset, ExplicitValueRequired, UseDeclaredDefault }
public enum RegionFieldMode { LocalGeometry, InheritedGeometry, InheritedRegion,
    InheritedRectangle, InheritedRectangleParameters, InheritedCircle, InheritedCircleParameters }
/// <summary>Immutable closed text values, enforced by ValueRules for constants and resolved references alike.</summary>
public sealed class TextChoiceConstraint
{
    public TextChoiceConstraint(IEnumerable<string> keys)
    {
        var values=keys.ToArray();
        if(values.Length==0||values.Any(string.IsNullOrWhiteSpace)||values.Distinct(StringComparer.Ordinal).Count()!=values.Length)
            throw new ArgumentException("Text choices require a nonempty closed set of unique keys.");
        Keys=Array.AsReadOnly(values);
    }
    public IReadOnlyList<string> Keys{get;}
}
public sealed record RegionFieldGroup(string Role, string ModeFieldId, string LocalGeometryFieldId,
    string GeometrySourceFieldId, string RegionSourceFieldId);

/// <summary>Presentation only points at declared stable fields; it never infers types or stores values.</summary>
public sealed class FieldPresentation
{
    /// <param name="displayType">
    /// 参数行模板键（原厂 XML 的 <c>DisplayType</c>，或 <c>ExternDisplayType</c> 的直给形态）。
    /// 非空时平台按它取模板，不再按端口类型推导；找不到模板直接报错。
    /// 为空走迁移期推导（原厂无此分支，迁移完成后删除）。
    /// </param>
    public FieldPresentation(string fieldId,string displayName,string group,int order,FieldEditorKind editor,
        IEnumerable<string>? choiceKeys=null,IReadOnlyDictionary<string,string>? choiceLabels=null,
        string? displayType=null)
    {
        if(string.IsNullOrWhiteSpace(fieldId)||!Enum.IsDefined(editor))throw new ArgumentException("A declared field and known editor kind are required.");
        FieldId=fieldId;DisplayName=displayName??throw new ArgumentNullException(nameof(displayName));Group=group??"";Order=order;Editor=editor;
        DisplayType=string.IsNullOrWhiteSpace(displayType)?null:displayType.Trim();
        var choices=(choiceKeys??Array.Empty<string>()).ToArray();
        if(choices.Any(string.IsNullOrWhiteSpace)||choices.Distinct(StringComparer.Ordinal).Count()!=choices.Length
            ||editor==FieldEditorKind.Choice&&choices.Length==0||editor!=FieldEditorKind.Choice&&choices.Length!=0)
            throw new ArgumentException("Only choice editors have a nonempty closed set of unique keys.");
        ChoiceKeys=Array.AsReadOnly(choices);
        var labels=choiceLabels?.ToDictionary(item=>item.Key,item=>item.Value,StringComparer.Ordinal)??new Dictionary<string,string>();
        if(labels.Any(item=>!choices.Contains(item.Key,StringComparer.Ordinal)||string.IsNullOrWhiteSpace(item.Value)))
            throw new ArgumentException("Choice display labels must address declared keys.");
        ChoiceLabels=new System.Collections.ObjectModel.ReadOnlyDictionary<string,string>(labels);
    }
    public FieldLayout? Layout { get; init; }
    public string FieldId{get;} public string DisplayName{get;} public string Group{get;} public int Order{get;}
    public IReadOnlyDictionary<string,string> ChoiceLabels{get;}
    public FieldEditorKind Editor{get;} public IReadOnlyList<string> ChoiceKeys{get;}
    /// <summary>参数行模板键（原厂 DisplayType）；为空表示尚未迁移，走推导。</summary>
    public string? DisplayType{get;}
}
public sealed class ToolPresentation
{
    public ToolPresentation(IEnumerable<FieldPresentation> fields,bool hasProfessionalView=false,IEnumerable<RegionFieldGroup>? regions=null,
        IEnumerable<string>? toolOwnedInputFields=null)
    {
        Fields=Array.AsReadOnly(fields.ToArray());Regions=Array.AsReadOnly((regions??Array.Empty<RegionFieldGroup>()).ToArray());HasProfessionalView=hasProfessionalView;
        ToolOwnedInputFields=(toolOwnedInputFields??Array.Empty<string>()).Distinct(StringComparer.Ordinal).ToHashSet(StringComparer.Ordinal);
        if(Fields.Any(field=>field is null)||Fields.Select(field=>field.FieldId).Distinct(StringComparer.Ordinal).Count()!=Fields.Count)
            throw new ArgumentException("Presentation fields must be unique.");
        if(ToolOwnedInputFields.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Tool-owned input fields must have stable identifiers.");
    }
    public IReadOnlyList<FieldPresentation> Fields{get;} public IReadOnlyList<RegionFieldGroup> Regions{get;} public bool HasProfessionalView{get;}
    public IReadOnlySet<string> ToolOwnedInputFields{get;}
    internal void Validate(IReadOnlyList<Port> inputs, IReadOnlyList<Port>? externalInputs = null)
    {
        // 呈现字段的端口可以来自本契约，也可以来自另一份契约（原厂 AlgorithmTab 引用 Algorithm 的端口）。
        var ports=inputs.Concat(externalInputs??Array.Empty<Port>())
            .GroupBy(port=>port.Id,StringComparer.Ordinal)
            .ToDictionary(group=>group.Key,group=>group.First(),StringComparer.Ordinal);
        if(ToolOwnedInputFields.Any(id=>!ports.ContainsKey(id)))
            throw new ArgumentException("Tool-owned input presentation references an undeclared input.");
        foreach(var field in Fields)
        {
            if(!ports.TryGetValue(field.FieldId,out var port))throw new ArgumentException("Presentation references an undeclared input.");
            if(field.Editor==FieldEditorKind.Choice&&port.Type!=TypeRef.ScalarOf(ScalarKind.Text))throw new ArgumentException("Choice keys require a text declaration.");
            if(field.Editor==FieldEditorKind.Choice&&(port.Choices is null||!field.ChoiceKeys.ToHashSet(StringComparer.Ordinal).SetEquals(port.Choices.Keys)))
                throw new ArgumentException("Choice presentation must match the authoritative Port value constraint.");
            var compatible=field.Editor switch {
                FieldEditorKind.Scalar=>port.Type.Shape==ValueShape.Scalar,
                FieldEditorKind.Choice=>port.Type.Shape==ValueShape.Scalar&&port.Type.Scalar==ScalarKind.Text,
                FieldEditorKind.FolderPath=>port.Type==TypeRef.ScalarOf(ScalarKind.Text)&&port.EditModes==FieldEditModes.Constant,
    // 相机选择与文件夹路径同形：常量文本，取值由宿主注入的设备列表约束。
    FieldEditorKind.Camera=>port.Type==TypeRef.ScalarOf(ScalarKind.Text)&&port.EditModes==FieldEditModes.Constant,
    // 纯引用字段（原厂 ButtonSelecter 订阅形态）：任意类型，只要声明了引用通道。
    FieldEditorKind.Reference=>(port.EditModes&FieldEditModes.Reference)!=0,
                FieldEditorKind.Record or FieldEditorKind.ResultPresentation=>port.Type.Shape==ValueShape.Record,
                FieldEditorKind.Sequence=>port.Type.Shape==ValueShape.Sequence,
                FieldEditorKind.Geometry=>IsGeometryDefinition(port.Type),
                FieldEditorKind.Region=>port.Type==TypeRef.ResourceOf(ResourceKind.Region)||IsGeometryDefinition(port.Type),
                FieldEditorKind.Image=>port.Type==TypeRef.ResourceOf(ResourceKind.Image),
                _=>false};
            if(!compatible)throw new ArgumentException("Editor kind disagrees with its declared field type.");
            if(field.Layout is {} layout)
            {
                if(layout.BooleanTips is {} tips && (port.Type!=TypeRef.ScalarOf(ScalarKind.Boolean)||!port.Required||port.Nullable
                    ||port.EditModes!=FieldEditModes.Constant||tips.Selected is null||tips.Unselected is null||layout.DialogGroup is not null))
                    throw new ArgumentException("State tips require a nonnullable constant Boolean outside a dialog composition.");
                if(string.IsNullOrWhiteSpace(layout.Page)||string.IsNullOrWhiteSpace(layout.Section)||layout.DecimalPlaces is <0 or >15)
                    throw new ArgumentException("Invalid field layout.");
                if(layout.VisibleWhen is {} condition)
                {if(!ports.TryGetValue(condition.FieldId,out var controller))throw new ArgumentException("Visibility references an undeclared field.");FreezeCondition(controller,condition.Value);}
                if(layout.OrVisibleWhen is {} alternative)
                {
                    if(layout.VisibleWhen is null||!ports.TryGetValue(alternative.FieldId,out var controller))
                        throw new ArgumentException("Alternative visibility requires a primary condition and a declared field.");
                    FreezeCondition(controller,alternative.Value);
                }
                if(layout.PairWith is {} paired&&(paired==port.Id||!ports.TryGetValue(paired,out var other)||other.Type!=port.Type||port.Type.Shape!=ValueShape.Scalar||port.Type.Scalar is not (ScalarKind.Int64 or ScalarKind.Float64)))
                    throw new ArgumentException("A range requires two distinct declared numeric fields of the same type.");
                if(layout.PairDisplayName is not null && (layout.PairWith is null || string.IsNullOrWhiteSpace(layout.PairDisplayName)))
                    throw new ArgumentException("A range display name requires a paired field and a nonempty label.");
                if(layout.Minimum is {} minimum&&!double.IsFinite(minimum)||layout.Maximum is {} maximum&&!double.IsFinite(maximum)||layout.Minimum>layout.Maximum)
                    throw new ArgumentException("Invalid visual numeric bounds.");
                if(layout.PairMinimum is not null || layout.PairMaximum is not null)
                {
                    if(layout.PairWith is null || layout.PairMinimum is not {} pairMinimum || layout.PairMaximum is not {} pairMaximum
                        || !double.IsFinite(pairMinimum) || !double.IsFinite(pairMaximum) || pairMinimum>pairMaximum)
                        throw new ArgumentException("A parent range requires a paired field and complete finite bounds.");
                }
                if(!double.IsFinite(layout.Increment)||layout.Increment<=0)
                    throw new ArgumentException("A numeric increment must be finite and positive.");
                if(layout.DialogPrimary&&layout.DialogGroup is null||layout.DialogGroup is not null&&(string.IsNullOrWhiteSpace(layout.DialogGroup)||string.IsNullOrWhiteSpace(layout.DialogTitle)))
                    throw new ArgumentException("A grouped style requires an explicit group and title.");
            }

        }
        foreach(var group in Fields.Where(field=>field.Layout?.DialogGroup is not null).GroupBy(field=>field.Layout!.DialogGroup))
        {
            var primary=group.Where(field=>field.Layout!.DialogPrimary).ToArray();
            if(primary.Length!=1||ports[primary[0].FieldId].Type!=TypeRef.ScalarOf(ScalarKind.Boolean)
                ||group.Select(field=>(field.Layout!.Page,field.Layout.Section,field.Layout.Advanced,field.Layout.DialogTitle)).Distinct().Count()!=1)
                throw new ArgumentException("A grouped style requires one Boolean primary and a consistent page, section and title.");
        }
        var roles=new HashSet<string>(StringComparer.Ordinal);
        foreach(var region in Regions)
        {
            if(region is null||string.IsNullOrWhiteSpace(region.Role)||!roles.Add(region.Role))throw new ArgumentException("Region roles must be unique.");
            var ids=new[]{region.ModeFieldId,region.LocalGeometryFieldId,region.GeometrySourceFieldId,region.RegionSourceFieldId};
            if(ids.Distinct(StringComparer.Ordinal).Count()!=4||ids.Any(id=>!ports.ContainsKey(id)))throw new ArgumentException("A region group requires four distinct declared inputs.");
            if(ports[region.ModeFieldId].Type!=TypeRef.ScalarOf(ScalarKind.Text)
                ||ports[region.LocalGeometryFieldId].Type!=ports[region.GeometrySourceFieldId].Type
                ||ports[region.LocalGeometryFieldId].Type.Shape!=ValueShape.Sequence
                ||!IsGeometryDefinition(ports[region.LocalGeometryFieldId].Type)
                ||ports[region.RegionSourceFieldId].Type!=TypeRef.ResourceOf(ResourceKind.Region))
                throw new ArgumentException("Region group declarations disagree with their typed roles.");
            var mode=ports[region.ModeFieldId];
            if(mode.Choices is null||!mode.Choices.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(Enum.GetNames<RegionFieldMode>())
                ||(ports[region.LocalGeometryFieldId].EditModes&FieldEditModes.Constant)==0
                ||(ports[region.GeometrySourceFieldId].EditModes&FieldEditModes.Reference)==0
                ||(ports[region.RegionSourceFieldId].EditModes&FieldEditModes.Reference)==0)
                throw new ArgumentException("Region modes and editing capabilities must agree with their four typed roles.");
        }
    }
    /// <summary>
    /// 条件取值校验：原厂同一控制器多取值合并成一条条件（Trigger.Value 支持 "|"），
    /// 因此取值可能是数组；数组按"任一相等"判定，逐项校验。
    /// </summary>
    private static void FreezeCondition(Port controller, object? value)
    {
        if(value is not object?[] many){ValueRules.Freeze(controller,value);return;}
        if(many.Length==0)throw new ArgumentException("A multi-value visibility condition must list at least one value.");
        foreach(var item in many)ValueRules.Freeze(controller,item);
    }
    private static bool IsGeometryDefinition(TypeRef type)=>type.Shape==ValueShape.Geometry
        ||type.Shape==ValueShape.Sequence&&IsGeometryDefinition(type.Element!)
        ||type.Shape==ValueShape.Record&&type.RecordId=="sdk.roi-shape"
            &&type.Fields.Any(field=>field.Id=="kind"&&field.Type==TypeRef.ScalarOf(ScalarKind.Text))
            &&type.Fields.Any(field=>field.Type.Shape==ValueShape.Geometry);
}
