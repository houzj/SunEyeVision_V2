using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.ParameterDeclarations;
using SunEyeVision.Plugin.Wpf.Adapters.References;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Plugin.Wpf.Presenters.Regions;
using SunEyeVision.Plugin.Wpf.Presenters.Results;
using SunEyeVision.Tool.BlobAnalysis.Runtime;
using SunEyeVision.Tool.BlobAnalysis.Wpf.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Threading;
using System.Xml.Linq;
using System.Xml;

using static SunEyeVision.Plugin.Contracts.DeclaredParameterSchema;

namespace SunEyeVision.Tool.BlobAnalysis.Runtime
{

/// <summary>Blob 参数枚举：成员名与取值取自原厂 AlgorithmTab 的 EnumEntry 名与 Value。</summary>
public enum BlobThresholdType { BinaryImage = 1, SingleThreshold, DoubleThreshold, AutoThreshold, FixedSoftThreshold, RelativeSoftThreshold }
public enum BlobPolarity { DarkOnBright, BrightOnDark }
public enum BlobContourType { NoneContour, NoneSequentialContour, SequentialContour }

/// <summary>The ten canonical input leaves. Fixture and point editor ports are projections of these leaves.</summary>
public static class BlobFixtureInputs
{
    public const string PositionCorrectionModeId = "input.pose.mode";
    public const string ReferencePoint = "input.pose.reference.point";
    public const string RunPoint = "input.pose.run.point";
    private const FieldEditModes SourceModes = FieldEditModes.Constant | FieldEditModes.Reference;
    private static readonly string[] PoseNames = ["reference", "run"];
    private static readonly string[] Coordinates = ["x", "y"];
    private static readonly string[] Values = ["angle", "scale-x", "scale-y"];
    private static readonly (string Id, string[] Path)[] Leaves = PoseNames.SelectMany(pose =>
        Coordinates.Select(axis => Leaf(pose, "point", axis)).Concat(Values.Select(value => Leaf(pose, value)))).ToArray();

    public static IReadOnlyList<Port> Ports { get; } = Array.AsReadOnly(new[]
    {
        new Port(PositionCorrectionModeId, DataType.Integer, false, EditModes:FieldEditModes.Constant),
        new Port(ReferencePoint, FixtureDeclarations.Point, false, EditModes:SourceModes),
        new Port(RunPoint, FixtureDeclarations.Point, false, EditModes:SourceModes)
    }.Concat(Leaves.Select(leaf => new Port(leaf.Id, DataType.Number, false, Storage:NumericStorage.Float32, EditModes:SourceModes))).ToArray());
    public static IReadOnlyList<string> LeafIds { get; } = Array.AsReadOnly(Leaves.Select(leaf => leaf.Id).ToArray());
    public static IReadOnlyList<string> LeavesFor(string projection) => Array.AsReadOnly(Members(projection).Select(member => member.Id).ToArray());
    internal static bool IsProjection(string id) => id is BlobTool.PoseInput or ReferencePoint or RunPoint;

    private static (string Id, string[] Path) Leaf(params string[] path) => (BlobTool.PoseInput + "." + string.Join(".", path), path);
    private static string[] Prefix(string id) => id switch
    {
        BlobTool.PoseInput => [],
        ReferencePoint => ["reference", "point"],
        RunPoint => ["run", "point"],
        _ => throw new ArgumentException("未知位置修正组合。", nameof(id))
    };
    private static TypeRef ProjectionType(string id) => id == BlobTool.PoseInput ? FixtureDeclarations.Info : FixtureDeclarations.Point;
    private static (string Id, string[] Path)[] Members(string id)
    {
        var prefix = Prefix(id);
        return Leaves.Where(leaf => leaf.Path.Take(prefix.Length).SequenceEqual(prefix))
            .Select(leaf => (leaf.Id, leaf.Path.Skip(prefix.Length).ToArray())).ToArray();
    }

    internal static void Expand(string id, ParameterSetting setting, IDictionary<string, ParameterSetting> changes)
    {
        var type = ProjectionType(id);
        foreach (var (leaf, path) in Members(id))
        {
            ParameterSetting value = setting switch
            {
                UnsetSetting => new UnsetSetting(),
                ConstantSetting { Value:RecordValue record } when record.Declaration == type => new ConstantSetting(ReadNumber(record, path)),
                ReferenceSetting source when Matches(source.Reference, type)
                    => source with { Reference = Reference(source.Reference, source.Reference.MemberFieldPath.Concat(path)) },
                _ => throw new ArgumentException("位置修正组合要求对应类型的单个结构化来源。")
            };
            if (changes.ContainsKey(leaf)) throw new ArgumentException("同一编辑不能重复设置位置修正叶。");
            changes.Add(leaf, value);
        }
    }

    internal static ParameterSetting Project(FieldSettings fields, string id)
    {
        var members = Members(id);
        var settings = members.Select(member => fields.Read(member.Id)).ToArray();
        if (settings.All(setting => setting is ConstantSetting))
        {
            var numbers = members.Select((member, index) => (member.Path, ((ConstantSetting)settings[index]).Value))
                .ToDictionary(item => string.Join(".", item.Path), item => (double)item.Value!, StringComparer.Ordinal);
            return new ConstantSetting(Build(ProjectionType(id), [], path => numbers[string.Join(".", path)]));
        }
        ReferenceSetting? first = null;
        string? identity = null;
        for (var i = 0; i < members.Length; i++)
        {
            var path = members[i].Path;
            if (settings[i] is not ReferenceSetting source || source.Reference.MemberFieldPath.Count < path.Length ||
                !source.Reference.MemberFieldPath.TakeLast(path.Length).SequenceEqual(path))
                return new UnsetSetting();
            var reference = Reference(source.Reference, source.Reference.MemberFieldPath.SkipLast(path.Length));
            var key = ParameterSettingCanonical.Serialize(reference);
            if (first is null)
            {
                first = source with { Reference = reference };
                identity = key;
            }
            else if (key != identity || first.Conversion != source.Conversion || first.OriginId != source.OriginId ||
                first.RebindingReason != source.RebindingReason)
                return new UnsetSetting();
        }
        return first is not null && Matches(first.Reference, ProjectionType(id))
            ? first : new UnsetSetting();
    }

    internal static RecordValue? Read(InputValues values)
    {
        if (!LeafIds.Any(values.Contains)) return null;
        return Build(FixtureDeclarations.Info, [], path => values.Get<double>(Leaf(path).Id));
    }

    private static RecordValue Build(TypeRef type, string[] prefix, Func<string[], double> read)
    {
        var fields = new Dictionary<string, object?>();
        foreach (var port in type.Fields)
        {
            string[] path = [..prefix, port.Id];
            fields.Add(port.Id, port.Type.Shape == ValueShape.Record ? Build(port.Type, path, read) : read(path));
        }
        return new(type, fields);
    }

    private static double ReadNumber(RecordValue record, IReadOnlyList<string> path)
    {
        foreach (var member in path.Take(path.Count - 1)) record = record.Get<RecordValue>(member);
        return record.Get<double>(path[^1]);
    }

    private static OutputReference Reference(OutputReference reference, IEnumerable<string> path)
        => new(reference.NodeId, reference.PortId, reference.Type, path, reference.Selection, reference.ScopeId, reference.Storage);

    private static bool Matches(OutputReference reference, TypeRef type)
    {
        var selected = ParameterReferenceRules.SelectedType(reference);
        return selected == type || selected.Shape == ValueShape.Sequence && selected.Element == type;
    }
}

public sealed record BlobInput(IReadOnlyImage Image, IReadOnlyRegion? Inspection,
    IReadOnlyRegion? Mask, RecordValue? Pose,RecordValue? LocalRoi=null,bool IsInheritedRoi=false,IReadOnlyImage? ImageMask=null,
    bool OutputMask=false,RecordValue? Fixture=null,bool IsInheritedMask=false)
{
    public static BlobInput Read(InputValues values,Action<string>? timingLog=null)
    {
        ArgumentNullException.ThrowIfNull(values);
        var outputMask = values.Contains(BlobImageRoi.OutputEnabledId) && values.Get<bool>(BlobImageRoi.OutputEnabledId);
        if (values.Contains(BlobImageRoi.ModeId) && values.Get<long>(BlobImageRoi.ModeId) == 1)
        {
            var result = new BlobInput(values.Get<IReadOnlyImage>(BlobTool.ImageInput), null, null, null,
                ImageMask: values.Get<IReadOnlyImage>(BlobImageRoi.ImageId), OutputMask:outputMask);
            BlobInputTimingProbe.Log(timingLog,"image-mask-input");
            return result;
        }
        var fixture = BlobFixtureInputs.Read(values);
        var localRoi = values.Contains(BlobLocalRoi.InputId) ? values.Get<RecordValue>(BlobLocalRoi.InputId) : RoiDocumentValue.Empty;
        BlobLocalRoi.Validate(localRoi);
        var roi = BlobRoiInheritance.Materialize(values, localRoi);
        var output = new BlobInput(values.Get<IReadOnlyImage>(BlobTool.ImageInput), null, null,
            fixture is null ? null : FixtureDeclarations.ToAffine2D(fixture,BlobSchema.ImageFrame),
            BlobMaskInheritance.Materialize(values,roi),
            values.Contains(BlobRoiInheritance.ModeId)&&values.Get<string>(BlobRoiInheritance.ModeId)!=BlobRoiInheritance.Local,
            OutputMask:outputMask,Fixture:fixture,
            IsInheritedMask:values.Contains(BlobMaskInheritance.ModeId)&&values.Get<bool>(BlobMaskInheritance.ModeId));
        BlobInputTimingProbe.Log(timingLog,"normal-input");
        return output;
    }
}

file static class BlobInputTimingProbe
{
    private static readonly bool Enabled = string.Equals(
        Environment.GetEnvironmentVariable("SUNEYEVISION_TIMING_PROBE"), "1", StringComparison.Ordinal);

    public static void Log(Action<string>? log,string branch)
    {
        if(!Enabled || log is null)return;
        log($"[ExecTimingProbe] tool=blob-entry stage=input-branch branch={branch}");
    }
}

/// <summary>Blob's sole persistent local ROI value. Scalars/records/sequences only; no image, editor or native handle.</summary>
public sealed partial class BlobParameterDefinition
{
    /// <summary>原厂 AlgorithmTab 编译产物是参数页唯一声明来源，工具不再另存一份字段清单。</summary>
    private static readonly CompiledParameterPage Declared = BlobDeclarations.Page;
    /// <summary>只承接设置模型里存在的字段；图像源、ROI 与定位端口由执行契约单独声明。</summary>
    private static readonly IReadOnlyDictionary<string,FieldPresentation> Fields = Declared.Presentation.Fields
        .Where(field=>ParameterTypes().ContainsKey(field.FieldId))
        .ToDictionary(field=>field.FieldId,StringComparer.Ordinal);
    public static BlobParameterDefinition Instance { get; } = new();
    private BlobParameterDefinition()
    {
        if(typeof(BlobSettings).GetProperties(BindingFlags.Public|BindingFlags.Instance)
            .Any(property=>!Fields.ContainsKey(property.Name)))
            throw new InvalidDataException("Blob settings fields must all be declared by the original parameter page.");
        _bindings=BuildSettingsBindings();
        SettingsSchema=BuildSettingsSchema();
    }
    internal static IReadOnlyDictionary<string,Type> ParameterTypes()
    {
        return typeof(BlobSettings).GetProperties(BindingFlags.Public|BindingFlags.Instance)
            .ToDictionary(p=>p.Name,p=>p.PropertyType,StringComparer.Ordinal);
    }
    internal static PropertyInfo? SettingsProperty(string id)=>typeof(BlobSettings).GetProperty(id);
    internal static Type ParameterType(string id)=>ParameterTypes().TryGetValue(id,out var type)?type
        :throw new InvalidDataException("Unknown Blob parameter: "+id);
    private static FieldPresentation Field(string id)=>Fields.TryGetValue(id,out var field)?field
        :throw new InvalidDataException("Unknown Blob parameter: "+id);
    private static FieldLayout Layout(string id)=>Field(id).Layout
        ??throw new InvalidDataException("Blob parameter has no page layout: "+id);
    public bool Contains(string id)=>Fields.ContainsKey(id);
    public string WorkflowImageInputId=>BlobTool.ImageInput;
    /// <summary>节点级输入行（图像源、位置来源）属于执行契约，参数页声明不重复登记。</summary>
    public FieldPresentation InputPresentation(Port port,int order)=>port.Id switch
    {
        BlobTool.ImageInput=>new FieldPresentation(port.Id,"输入源",DeclaredPage(ImageSourceField),order,FieldEditorKind.Image,
            displayType:DeclaredFieldTemplateKey.Reference){Layout=new FieldLayout(DeclaredPage(ImageSourceField),DeclaredSection(ImageSourceField))},
        BlobTool.PoseInput=>new FieldPresentation(port.Id,"位置来源",DeclaredPage(nameof(BlobSettings.Assist0)),order,FieldEditorKind.Reference,
            displayType:DeclaredFieldTemplateKey.Reference){Layout=new FieldLayout(DeclaredPage(nameof(BlobSettings.Assist0)),DeclaredSection(nameof(BlobSettings.Assist0)))},
        _=>throw new InvalidDataException("Unknown Blob node input presentation: "+port.Id)
    };
    /// <summary>原厂图像源控件名（ImageSourceGroup 的 ImageSource）。</summary>
    internal const string ImageSourceField = "ImageSource";
    /// <summary>声明解析出的页名：输入行与 ROI 组必须挂到声明给的页上，不能写死中文。</summary>
    internal static string DeclaredPage(string fieldId)=>DeclaredLayout(fieldId).Page;
    /// <summary>声明解析出的分组名：同上。</summary>
    internal static string DeclaredSection(string fieldId)=>DeclaredLayout(fieldId).Section;
    private static FieldLayout DeclaredLayout(string fieldId)
        =>(BlobDeclarations.Page.Presentation.Fields.SingleOrDefault(field=>field.FieldId==fieldId)
            ??throw new InvalidDataException("参数页声明没有字段："+fieldId)).Layout
          ??throw new InvalidDataException("参数页声明字段缺少页/段："+fieldId);
    public string Label(string id)=>Field(id).DisplayName;
    public string Page(string id)=>Layout(id).Page;
    public string Section(string id)=>Layout(id).Section;
    public string VmCategory(string id)=>Layout(id).VmCategory??Layout(id).Page;
    public bool Advanced(string id)=>Layout(id).Advanced;
    public T Default<T>(string id)
    {
        if(!Declared.DeclaredDefaults.TryGetValue(id,out var raw)||string.IsNullOrWhiteSpace(raw))
            throw new InvalidDataException("Blob parameter has no declared default: "+id);
        var type=typeof(T);
        if(type.IsEnum)return (T)Enum.ToObject(type,DeclaredNumber(raw));
        if(type==typeof(int))return (T)(object)checked((int)DeclaredNumber(raw));
        if(type==typeof(double))return (T)(object)double.Parse(raw,System.Globalization.CultureInfo.InvariantCulture);
        if(type==typeof(bool))return (T)(object)bool.Parse(raw);
        if(type==typeof(string))return (T)(object)raw;
        throw new InvalidDataException("Unsupported Blob default type for "+id+": "+type.Name);
    }
    private static long DeclaredNumber(string raw)=>raw.StartsWith("0x",StringComparison.OrdinalIgnoreCase)
        ?long.Parse(raw[2..],System.Globalization.NumberStyles.HexNumber,System.Globalization.CultureInfo.InvariantCulture)
        :long.Parse(raw,System.Globalization.CultureInfo.InvariantCulture);
    public double? Minimum(string id)=>Layout(id).Minimum;
    public double? Maximum(string id)=>Layout(id).Maximum;
    public int DecimalPlaces(string id)=>Layout(id).DecimalPlaces??2;
    public double Increment(string id)=>Layout(id).Increment;
}

public sealed partial class BlobParameterDefinition
{
    private readonly IReadOnlyList<SettingBinding> _bindings;
    /// <summary>设置模型属性与其字段身份、以及值读写映射；端口与呈现都取自原厂编译产物。</summary>
    private sealed record SettingBinding(string FieldId,
        Func<BlobSettings,object?> Read,Func<BlobSettings,object?,BlobSettings> Write);
    public ToolSchema SettingsSchema { get; }
    /// <summary>字段身份即原厂控件名，引用名与身份同名，不再另建别名表。</summary>
    public IReadOnlyDictionary<string,string> ParameterBindingNames { get; }=
        new System.Collections.ObjectModel.ReadOnlyDictionary<string,string>(
            Fields.Keys.ToDictionary(id=>id,id=>id,StringComparer.Ordinal));
    public string SettingsFieldId(string property)=>property;
    private static ToolSchema BuildSettingsSchema()
    {
        var ports=Declared.Schema.Inputs.Where(port=>Fields.ContainsKey(port.Id)).ToArray();
        return new ToolSchema(ports,Array.Empty<Port>(),new ToolPresentation(ports.Select(port=>Fields[port.Id])));
    }
    private IReadOnlyList<SettingBinding> BuildSettingsBindings()
    {
        var bindings=new List<SettingBinding>();
        foreach(var port in Declared.Schema.Inputs.Where(item=>Fields.ContainsKey(item.Id)))
        {
            var name=port.Id;var type=ParameterType(name);
            var settingsProperty=SettingsProperty(name)
                ??throw new InvalidDataException("Blob parameter has no settings field: "+name);
            bindings.Add(new(name,settings=>
            {
                var value=settingsProperty.GetValue(settings);
                // 原厂枚举记的是 EnumEntry.Value（int），与枚举成员值一一对应，按数字直通。
                return type.IsEnum?Convert.ToInt64(value,System.Globalization.CultureInfo.InvariantCulture).ToString(System.Globalization.CultureInfo.InvariantCulture)
                    :type==typeof(int)?(object)(long)(int)value!:value;
            },(settings,value)=>
            {
                // 记录不可变：写入先取浅拷贝，不改调用方实例。
                var copy=settings with { };
                object? converted=type.IsEnum?Enum.ToObject(type,FieldNumber(value))
                    :type==typeof(int)?checked((int)Convert.ToInt64(value,System.Globalization.CultureInfo.InvariantCulture)):value;
                settingsProperty.SetValue(copy,converted);
                return copy;
            }));
        }
        if(bindings.Select(b=>b.FieldId).Distinct(StringComparer.Ordinal).Count()!=bindings.Count)
            throw new InvalidDataException("Duplicate Blob settings field IDs.");
        return bindings.AsReadOnly();
    }
    private static long FieldNumber(object? value)=>value switch
    {
        long number=>number,
        int number=>number,
        string text=>DeclaredNumber(text),
        _=>throw new InvalidDataException("Blob enumeration field must carry an integral original value.")
    };
    public InputValues ReadSettings(BlobSettings settings)
    {
        var diagnostics=settings.Validate();
        if(diagnostics.Count!=0)throw new ArgumentException(string.Join("; ",diagnostics.Select(item=>item.Message)));
        return new(SettingsSchema.Inputs,_bindings.ToDictionary(b=>b.FieldId,b=>PrepareField(b,b.Read(settings)),StringComparer.Ordinal));
    }
    private object? PrepareField(SettingBinding field,object? value)
    {
        // Port 与范围校验取自平台解析结果，保持单一来源。
        var port=SettingsSchema.Inputs.Single(item=>item.Id==field.FieldId);
        value=ValueRules.Freeze(port,value);
        if(value is long or double)
        {
            var layout=SettingsSchema.Presentation!.Fields.Single(item=>item.FieldId==field.FieldId).Layout!;
            var number=Convert.ToDouble(value,CultureInfo.InvariantCulture);
            if(layout.Minimum is {} min&&number<min||layout.Maximum is {} max&&number>max)
                throw new ArgumentException("Blob settings field is outside XML editor bounds: "+field.FieldId);
        }
        return value;
    }
    public BlobSettings MaterializeSettings(InputValues resolved)
    {
        var values = new InputValues(SettingsSchema.Inputs, resolved.CopyValues());
        var result = new BlobSettings(false);
        foreach (var field in _bindings) result = field.Write(result, PrepareField(field,values.Get<object?>(field.FieldId)));
        var diagnostics = result.Validate();
        if (diagnostics.Count != 0) throw new ArgumentException(string.Join("; ", diagnostics.Select(item => item.Message)));
        return result.Freeze();
    }
    public BlobSettings ApplySettings(BlobSettings settings,IReadOnlyDictionary<string,object?> changes)
    {
        var copy=settings.Freeze();
        foreach(var change in changes)
        {
            var field=_bindings.SingleOrDefault(b=>b.FieldId==change.Key)??throw new ArgumentException("Unknown Blob settings field: "+change.Key);
            var value=PrepareField(field,change.Value);
            copy=field.Write(copy,value);
        }
        return copy.Freeze();
    }
}

/// <summary>Blob-owned inheritance configuration. Runtime fields remain the only persistent owner.
/// Coordinates are interpreted in the frozen input image's pixel space; angles are degrees.
/// These explicit platform conventions are not evidence of VM native coordinate equivalence.</summary>
public enum BlobConnectivity { Connected_8 = 8, Connected_4 = 4 }
public enum BlobSortFeature { SortFeatureArea = 1, SortFeaturePerimeter = 2, SortFeatureCircularity = 3, SortFeatureRect = 4, SortFeatureCentroidX = 5, SortFeatureCentroidY = 6, SortFeatureBoxAngle = 7, SortFeatureBoxWidth = 8, SortFeatureBoxHeight = 9, SortFeatureRectX = 10, SortFeatureRectY = 11, SortFeatureAxisAngle = 12, SortFeatureAxisRatio = 13 }
public enum BlobSortMode { SortModeAscend = 1, SortModeDecend = 2, SortModeNotSort = 3 }

/// <summary>Business settings only: no bindings, brushes, view state, backend handles or writable globals.</summary>
/// <remarks>
/// 单一设置模型：字段身份即原厂控件名，执行、参数页、保存恢复读同一份记录，不再区分"公共字段"与"闭包"两份模型。
/// 字段默认值不在此声明：唯一来源是原厂 AlgorithmTab 的 DefaultValue/CurValue，
/// 由 <see cref="BlobParameterDefinition"/> 从编译产物读取。
/// 原厂 Algorithm.xml 另有 5 项本方未建模：ScoreLimitEnable/High/Low 在 AlgorithmTab 中没有对应控件
/// （原厂冗余声明），RoiType/MulRoiType 属 ROI 选择器参数，由 ROI 声明承载。
/// </remarks>
public sealed record BlobSettings : IToolSettings<BlobSettings>
{
    public BlobSettings() : this(true) { }
    /// <summary>默认值唯一来源是原厂声明；这里逐字段读取，属性上不再另写一份默认值。</summary>
    internal BlobSettings(bool initializeDefaults)
    {
        if (!initializeDefaults) return;
        var definition=BlobParameterDefinition.Instance;
        LowThreshold=definition.Default<int>(nameof(LowThreshold));
        LowSoftThreshold=definition.Default<int>(nameof(LowSoftThreshold));
        HightSoftThreshold=definition.Default<int>(nameof(HightSoftThreshold));
        Softness=definition.Default<int>(nameof(Softness));
        SoftLeftRatio=definition.Default<int>(nameof(SoftLeftRatio));
        SoftRightRatio=definition.Default<int>(nameof(SoftRightRatio));
        SoftLowRatio=definition.Default<int>(nameof(SoftLowRatio));
        SoftHighRatio=definition.Default<int>(nameof(SoftHighRatio));
        HightThreshold=definition.Default<int>(nameof(HightThreshold));
        ThresholdType=definition.Default<BlobThresholdType>(nameof(ThresholdType));
        Polarity=definition.Default<BlobPolarity>(nameof(Polarity));
        SelectByArea=definition.Default<bool>(nameof(SelectByArea));
        MinArea=definition.Default<int>(nameof(MinArea));
        MaxArea=definition.Default<int>(nameof(MaxArea));
        SelectByCircularuty=definition.Default<bool>(nameof(SelectByCircularuty));
        MinCircularity=definition.Default<double>(nameof(MinCircularity));
        MaxCircularity=definition.Default<double>(nameof(MaxCircularity));
        SelectByRectangularity=definition.Default<bool>(nameof(SelectByRectangularity));
        MinRectangularity=definition.Default<double>(nameof(MinRectangularity));
        MaxRectangularity=definition.Default<double>(nameof(MaxRectangularity));
        FindNum=definition.Default<int>(nameof(FindNum));
        BolbImageEnable=definition.Default<bool>(nameof(BolbImageEnable));
        BinaryImageEnable=definition.Default<bool>(nameof(BinaryImageEnable));
        SortMode=definition.Default<BlobSortMode>(nameof(SortMode));
        SortFeature=definition.Default<BlobSortFeature>(nameof(SortFeature));
        connectivity=definition.Default<BlobConnectivity>(nameof(connectivity));
        Assist0=definition.Default<bool>(nameof(Assist0));
        RoiType=definition.Default<int>(nameof(RoiType));
        HoleMinArea=definition.Default<int>(nameof(HoleMinArea));
        BlobContourType=definition.Default<BlobContourType>(nameof(BlobContourType));
        SelectByHistInfo=definition.Default<bool>(nameof(SelectByHistInfo));
        SelectByBoxAngle=definition.Default<bool>(nameof(SelectByBoxAngle));
        MinBoxAngle=definition.Default<int>(nameof(MinBoxAngle));
        MaxBoxAngle=definition.Default<int>(nameof(MaxBoxAngle));
        SelectByRectWidth=definition.Default<bool>(nameof(SelectByRectWidth));
        MinRectWidth=definition.Default<int>(nameof(MinRectWidth));
        MaxRectWidth=definition.Default<int>(nameof(MaxRectWidth));
        SelectByRectHeight=definition.Default<bool>(nameof(SelectByRectHeight));
        MinRectHeight=definition.Default<int>(nameof(MinRectHeight));
        MaxRectHeight=definition.Default<int>(nameof(MaxRectHeight));
        SelectByPerimeter=definition.Default<bool>(nameof(SelectByPerimeter));
        MinPerimeter=definition.Default<int>(nameof(MinPerimeter));
        MaxPerimeter=definition.Default<int>(nameof(MaxPerimeter));
        SelectByShortAxis=definition.Default<bool>(nameof(SelectByShortAxis));
        MinShortAxis=definition.Default<int>(nameof(MinShortAxis));
        MaxShortAxis=definition.Default<int>(nameof(MaxShortAxis));
        SelectByLongAxis=definition.Default<bool>(nameof(SelectByLongAxis));
        MinLongAxis=definition.Default<int>(nameof(MinLongAxis));
        MaxLongAxis=definition.Default<int>(nameof(MaxLongAxis));
        SelectByCentraBias=definition.Default<bool>(nameof(SelectByCentraBias));
        MinCenterBias=definition.Default<double>(nameof(MinCenterBias));
        MaxCenterBias=definition.Default<double>(nameof(MaxCenterBias));
        AxisRatioEnable=definition.Default<bool>(nameof(AxisRatioEnable));
        MinAxisRatio=definition.Default<double>(nameof(MinAxisRatio));
        MaxAxisRatio=definition.Default<double>(nameof(MaxAxisRatio));
        MaxAreaInnerRectNum=definition.Default<int>(nameof(MaxAreaInnerRectNum));
        OverlapRatio=definition.Default<int>(nameof(OverlapRatio));
        MaxOutPixelNumEnable=definition.Default<bool>(nameof(MaxOutPixelNumEnable));
        MaxOutPixelNum=definition.Default<int>(nameof(MaxOutPixelNum));
        OKWhenNumIsZero=definition.Default<bool>(nameof(OKWhenNumIsZero));
        BlobNumLimitEnable=definition.Default<bool>(nameof(BlobNumLimitEnable));
        BlobNumLimitLow=definition.Default<int>(nameof(BlobNumLimitLow));
        BlobNumLimitHigh=definition.Default<int>(nameof(BlobNumLimitHigh));
        BlobAreaLimitEnable=definition.Default<bool>(nameof(BlobAreaLimitEnable));
        BlobAreaLimitLow=definition.Default<double>(nameof(BlobAreaLimitLow));
        BlobAreaLimitHigh=definition.Default<double>(nameof(BlobAreaLimitHigh));
        BlobTotalAreaLimitEnable=definition.Default<bool>(nameof(BlobTotalAreaLimitEnable));
        BlobTotalAreaLimitLow=definition.Default<double>(nameof(BlobTotalAreaLimitLow));
        BlobTotalAreaLimitHigh=definition.Default<double>(nameof(BlobTotalAreaLimitHigh));
        CentroidXLimitEnable=definition.Default<bool>(nameof(CentroidXLimitEnable));
        CentroidXLimitLow=definition.Default<double>(nameof(CentroidXLimitLow));
        CentroidXLimitHigh=definition.Default<double>(nameof(CentroidXLimitHigh));
        CentroidYLimitEnable=definition.Default<bool>(nameof(CentroidYLimitEnable));
        CentroidYLimitLow=definition.Default<double>(nameof(CentroidYLimitLow));
        CentroidYLimitHigh=definition.Default<double>(nameof(CentroidYLimitHigh));
        AngleLimitEnable=definition.Default<bool>(nameof(AngleLimitEnable));
        AngleLimitLow=definition.Default<double>(nameof(AngleLimitLow));
        AngleLimitHigh=definition.Default<double>(nameof(AngleLimitHigh));
        CenterXLimitEnable=definition.Default<bool>(nameof(CenterXLimitEnable));
        CenterXLimitLow=definition.Default<double>(nameof(CenterXLimitLow));
        CenterXLimitHigh=definition.Default<double>(nameof(CenterXLimitHigh));
        CenterYLimitEnable=definition.Default<bool>(nameof(CenterYLimitEnable));
        CenterYLimitLow=definition.Default<double>(nameof(CenterYLimitLow));
        CenterYLimitHigh=definition.Default<double>(nameof(CenterYLimitHigh));
        BoxHeightLimitEnable=definition.Default<bool>(nameof(BoxHeightLimitEnable));
        BoxHeightLimitLow=definition.Default<double>(nameof(BoxHeightLimitLow));
        BoxHeightLimitHigh=definition.Default<double>(nameof(BoxHeightLimitHigh));
        BoxWidthLimitEnable=definition.Default<bool>(nameof(BoxWidthLimitEnable));
        BoxWidthLimitLow=definition.Default<double>(nameof(BoxWidthLimitLow));
        BoxWidthLimitHigh=definition.Default<double>(nameof(BoxWidthLimitHigh));
        PerimeterLimitEnable=definition.Default<bool>(nameof(PerimeterLimitEnable));
        PerimeterLimitLow=definition.Default<double>(nameof(PerimeterLimitLow));
        PerimeterLimitHigh=definition.Default<double>(nameof(PerimeterLimitHigh));
        LongAxisLimitEnable=definition.Default<bool>(nameof(LongAxisLimitEnable));
        LongAxisLimitLow=definition.Default<double>(nameof(LongAxisLimitLow));
        LongAxisLimitHigh=definition.Default<double>(nameof(LongAxisLimitHigh));
        ShortAxisLimitEnable=definition.Default<bool>(nameof(ShortAxisLimitEnable));
        ShortAxisLimitLow=definition.Default<double>(nameof(ShortAxisLimitLow));
        ShortAxisLimitHigh=definition.Default<double>(nameof(ShortAxisLimitHigh));
        CircularityLimitEnable=definition.Default<bool>(nameof(CircularityLimitEnable));
        CircularityLimitLow=definition.Default<double>(nameof(CircularityLimitLow));
        CircularityLimitHigh=definition.Default<double>(nameof(CircularityLimitHigh));
        RectangularityLimitEnable=definition.Default<bool>(nameof(RectangularityLimitEnable));
        RectangularityLimitLow=definition.Default<double>(nameof(RectangularityLimitLow));
        RectangularityLimitHigh=definition.Default<double>(nameof(RectangularityLimitHigh));
    }

    [JsonRequired]
    public int LowThreshold { get; init; }
    [JsonRequired]
    public int LowSoftThreshold { get; init; }
    [JsonRequired]
    public int HightSoftThreshold { get; init; }
    [JsonRequired]
    public int Softness { get; init; }
    [JsonRequired]
    public int SoftLeftRatio { get; init; }
    [JsonRequired]
    public int SoftRightRatio { get; init; }
    [JsonRequired]
    public int SoftLowRatio { get; init; }
    [JsonRequired]
    public int SoftHighRatio { get; init; }
    [JsonRequired]
    public int HightThreshold { get; init; }
    [JsonRequired]
    public BlobThresholdType ThresholdType { get; init; }
    [JsonRequired]
    public BlobPolarity Polarity { get; init; }
    [JsonRequired]
    public bool SelectByArea { get; init; }
    [JsonRequired]
    public int MinArea { get; init; }
    [JsonRequired]
    public int MaxArea { get; init; }
    [JsonRequired]
    public bool SelectByCircularuty { get; init; }
    [JsonRequired]
    public double MinCircularity { get; init; }
    [JsonRequired]
    public double MaxCircularity { get; init; }
    [JsonRequired]
    public bool SelectByRectangularity { get; init; }
    [JsonRequired]
    public double MinRectangularity { get; init; }
    [JsonRequired]
    public double MaxRectangularity { get; init; }
    [JsonRequired]
    public int FindNum { get; init; }
    [JsonRequired]
    public bool BolbImageEnable { get; init; }
    [JsonRequired]
    public bool BinaryImageEnable { get; init; }
    [JsonRequired]
    public BlobSortMode SortMode { get; init; }
    [JsonRequired]
    public BlobSortFeature SortFeature { get; init; }
    [JsonRequired]
    public BlobConnectivity connectivity { get; init; }
    [JsonRequired]
    public bool Assist0 { get; init; }
    /// <summary>
    /// 原厂 ROISelecter 节点（IMVSBlobFindModuAlgorithmTab.xml:99-110）。
    /// 不标 JsonRequired：旧方案缺此字段时由构造函数补 0，保持本地绘制行为。
    /// </summary>
    public int RoiType { get; init; }
    [JsonRequired]
    public int HoleMinArea { get; init; }
    [JsonRequired]
    public BlobContourType BlobContourType { get; init; }
    [JsonRequired]
    public bool SelectByHistInfo { get; init; }
    [JsonRequired]
    public bool SelectByBoxAngle { get; init; }
    [JsonRequired]
    public int MinBoxAngle { get; init; }
    [JsonRequired]
    public int MaxBoxAngle { get; init; }
    [JsonRequired]
    public bool SelectByRectWidth { get; init; }
    [JsonRequired]
    public int MinRectWidth { get; init; }
    [JsonRequired]
    public int MaxRectWidth { get; init; }
    [JsonRequired]
    public bool SelectByRectHeight { get; init; }
    [JsonRequired]
    public int MinRectHeight { get; init; }
    [JsonRequired]
    public int MaxRectHeight { get; init; }
    [JsonRequired]
    public bool SelectByPerimeter { get; init; }
    [JsonRequired]
    public int MinPerimeter { get; init; }
    [JsonRequired]
    public int MaxPerimeter { get; init; }
    [JsonRequired]
    public bool SelectByShortAxis { get; init; }
    [JsonRequired]
    public int MinShortAxis { get; init; }
    [JsonRequired]
    public int MaxShortAxis { get; init; }
    [JsonRequired]
    public bool SelectByLongAxis { get; init; }
    [JsonRequired]
    public int MinLongAxis { get; init; }
    [JsonRequired]
    public int MaxLongAxis { get; init; }
    [JsonRequired]
    public bool SelectByCentraBias { get; init; }
    [JsonRequired]
    public double MinCenterBias { get; init; }
    [JsonRequired]
    public double MaxCenterBias { get; init; }
    [JsonRequired]
    public bool AxisRatioEnable { get; init; }
    [JsonRequired]
    public double MinAxisRatio { get; init; }
    [JsonRequired]
    public double MaxAxisRatio { get; init; }
    [JsonRequired]
    public int MaxAreaInnerRectNum { get; init; }
    [JsonRequired]
    public int OverlapRatio { get; init; }
    [JsonRequired]
    public bool MaxOutPixelNumEnable { get; init; }
    [JsonRequired]
    public int MaxOutPixelNum { get; init; }
    [JsonRequired]
    public bool OKWhenNumIsZero { get; init; }
    [JsonRequired]
    public bool BlobNumLimitEnable { get; init; }
    [JsonRequired]
    public int BlobNumLimitLow { get; init; }
    [JsonRequired]
    public int BlobNumLimitHigh { get; init; }
    [JsonRequired]
    public bool BlobAreaLimitEnable { get; init; }
    [JsonRequired]
    public double BlobAreaLimitLow { get; init; }
    [JsonRequired]
    public double BlobAreaLimitHigh { get; init; }
    [JsonRequired]
    public bool BlobTotalAreaLimitEnable { get; init; }
    [JsonRequired]
    public double BlobTotalAreaLimitLow { get; init; }
    [JsonRequired]
    public double BlobTotalAreaLimitHigh { get; init; }
    [JsonRequired]
    public bool CentroidXLimitEnable { get; init; }
    [JsonRequired]
    public double CentroidXLimitLow { get; init; }
    [JsonRequired]
    public double CentroidXLimitHigh { get; init; }
    [JsonRequired]
    public bool CentroidYLimitEnable { get; init; }
    [JsonRequired]
    public double CentroidYLimitLow { get; init; }
    [JsonRequired]
    public double CentroidYLimitHigh { get; init; }
    [JsonRequired]
    public bool AngleLimitEnable { get; init; }
    [JsonRequired]
    public double AngleLimitLow { get; init; }
    [JsonRequired]
    public double AngleLimitHigh { get; init; }
    [JsonRequired]
    public bool CenterXLimitEnable { get; init; }
    [JsonRequired]
    public double CenterXLimitLow { get; init; }
    [JsonRequired]
    public double CenterXLimitHigh { get; init; }
    [JsonRequired]
    public bool CenterYLimitEnable { get; init; }
    [JsonRequired]
    public double CenterYLimitLow { get; init; }
    [JsonRequired]
    public double CenterYLimitHigh { get; init; }
    [JsonRequired]
    public bool BoxHeightLimitEnable { get; init; }
    [JsonRequired]
    public double BoxHeightLimitLow { get; init; }
    [JsonRequired]
    public double BoxHeightLimitHigh { get; init; }
    [JsonRequired]
    public bool BoxWidthLimitEnable { get; init; }
    [JsonRequired]
    public double BoxWidthLimitLow { get; init; }
    [JsonRequired]
    public double BoxWidthLimitHigh { get; init; }
    [JsonRequired]
    public bool PerimeterLimitEnable { get; init; }
    [JsonRequired]
    public double PerimeterLimitLow { get; init; }
    [JsonRequired]
    public double PerimeterLimitHigh { get; init; }
    [JsonRequired]
    public bool LongAxisLimitEnable { get; init; }
    [JsonRequired]
    public double LongAxisLimitLow { get; init; }
    [JsonRequired]
    public double LongAxisLimitHigh { get; init; }
    [JsonRequired]
    public bool ShortAxisLimitEnable { get; init; }
    [JsonRequired]
    public double ShortAxisLimitLow { get; init; }
    [JsonRequired]
    public double ShortAxisLimitHigh { get; init; }
    [JsonRequired]
    public bool CircularityLimitEnable { get; init; }
    [JsonRequired]
    public double CircularityLimitLow { get; init; }
    [JsonRequired]
    public double CircularityLimitHigh { get; init; }
    [JsonRequired]
    public bool RectangularityLimitEnable { get; init; }
    [JsonRequired]
    public double RectangularityLimitLow { get; init; }
    [JsonRequired]
    public double RectangularityLimitHigh { get; init; }

    /// <summary>记录本身不可变，Freeze 即自身。</summary>
    public BlobSettings Freeze() => this;

    internal static bool InRange(double value, double low, double high) => value >= low && value <= high;

    public IReadOnlyList<Diagnostic> Validate()
    {
        var errors = new List<Diagnostic>();
        void Check(bool condition, string message) { if (!condition) errors.Add(new("BLOB_SETTINGS_INVALID", message)); }
        var definition = BlobParameterDefinition.Instance;
        bool Number(string field, double value)
        {
            var valid = double.IsFinite(value) && value >= definition.Minimum(field) && value <= definition.Maximum(field);
            if (!valid) errors.Add(new("BLOB_SETTINGS_INVALID", $"{definition.Label(field)}必须在{definition.Minimum(field)}至{definition.Maximum(field)}之间。", field));
            return valid;
        }
        Check(Enum.IsDefined(ThresholdType) && Enum.IsDefined(Polarity) && Enum.IsDefined(SortMode) && Enum.IsDefined(SortFeature) && Enum.IsDefined(connectivity), "不支持的Blob分割、极性或排序模式。");
        if (ThresholdType != BlobThresholdType.BinaryImage) Number(nameof(LowThreshold), LowThreshold);
        if (ThresholdType == BlobThresholdType.DoubleThreshold)
        {
            Number(nameof(HightThreshold), HightThreshold);
        }
        Number(nameof(LowSoftThreshold),LowSoftThreshold);
        Number(nameof(HightSoftThreshold),HightSoftThreshold);
        Number(nameof(Softness),Softness);
        Number(nameof(SoftLeftRatio),SoftLeftRatio);
        Number(nameof(SoftRightRatio),SoftRightRatio);
        Number(nameof(SoftLowRatio),SoftLowRatio);
        Number(nameof(SoftHighRatio),SoftHighRatio);
        Number(nameof(FindNum), FindNum);
        // 填充面积阈值、最大内接矩形数量、最小重叠率、最大超界像素同样受XML上下限约束。
        Number(nameof(HoleMinArea), HoleMinArea);
        Number(nameof(MaxAreaInnerRectNum), MaxAreaInnerRectNum);
        Number(nameof(OverlapRatio), OverlapRatio);
        Number(nameof(MaxOutPixelNum), MaxOutPixelNum);
        void Range(bool enabled, string minField, double min, string maxField, double max)
        {
            Number(minField, min); Number(maxField, max);
            if(enabled&&minField!=nameof(MinArea))Check(min <= max, "筛选下限不能超过上限。");
        }
        Range(SelectByArea, nameof(MinArea), MinArea, nameof(MaxArea), MaxArea);
        Range(SelectByCircularuty, nameof(MinCircularity), MinCircularity, nameof(MaxCircularity), MaxCircularity);
        Range(SelectByRectangularity, nameof(MinRectangularity), MinRectangularity, nameof(MaxRectangularity), MaxRectangularity);
        return errors;
    }
}

/// <summary>One capability decision shared by formal editing and both execution entry points.</summary>
public static class BlobThresholdCapabilities
{
    public static IReadOnlyList<string> ControlledFields { get; } = Array.AsReadOnly(new[]
    {
        nameof(BlobSettings.LowThreshold), nameof(BlobSettings.HightThreshold), nameof(BlobSettings.LowSoftThreshold),
        nameof(BlobSettings.HightSoftThreshold), nameof(BlobSettings.Softness), nameof(BlobSettings.SoftLeftRatio),
        nameof(BlobSettings.SoftRightRatio), nameof(BlobSettings.SoftLowRatio), nameof(BlobSettings.SoftHighRatio)
    });

    public static bool IsSupported(BlobThresholdType mode)=>mode is BlobThresholdType.SingleThreshold or BlobThresholdType.DoubleThreshold
        or BlobThresholdType.AutoThreshold or BlobThresholdType.FixedSoftThreshold or BlobThresholdType.RelativeSoftThreshold or BlobThresholdType.BinaryImage;
    public static bool IsSupported(string? mode)=>Enum.TryParse<BlobThresholdType>(mode,out var parsed)&&IsSupported(parsed);
    // Native mode 3 overwrites its local polarity from endpoint order; the saved Polarity is retained but ignored.
    internal static bool IsInverse(BlobSettings settings)=>settings.ThresholdType==BlobThresholdType.DoubleThreshold
        ?settings.LowThreshold>settings.HightThreshold:settings.Polarity==BlobPolarity.BrightOnDark;
    public static bool IsThresholdFieldActive(BlobThresholdType mode,string property)=>property switch
    {
        nameof(BlobSettings.LowThreshold)=>mode is BlobThresholdType.SingleThreshold or BlobThresholdType.DoubleThreshold,
        nameof(BlobSettings.HightThreshold)=>mode==BlobThresholdType.DoubleThreshold,
        nameof(BlobSettings.LowSoftThreshold) or nameof(BlobSettings.HightSoftThreshold)=>mode==BlobThresholdType.FixedSoftThreshold,
        nameof(BlobSettings.Softness)=>mode is BlobThresholdType.FixedSoftThreshold or BlobThresholdType.RelativeSoftThreshold,
        nameof(BlobSettings.SoftLeftRatio) or nameof(BlobSettings.SoftRightRatio) or nameof(BlobSettings.SoftLowRatio) or nameof(BlobSettings.SoftHighRatio)=>mode==BlobThresholdType.RelativeSoftThreshold,
        _=>false
    };
}

/// <summary>Blob 结果页图形显示声明：只给组名与角色，控件由平台按声明生成。</summary>
public static class BlobDisplayDeclaration
{
    public static IReadOnlyList<string> GraphicGroups{get;}=Array.AsReadOnly(new[]
    {
        BlobResultDisplay.Graphic,
        BlobResultDisplay.InnerRectangle,
        BlobResultDisplay.Inspection,
        BlobResultDisplay.ReferencePoint,
        BlobResultDisplay.RunPoint,
        BlobResultDisplay.Mask,
        BlobResultDisplay.Annulus,
        // 原件 IMVSBlobFindModuDisplay.xml 的 Contour Point 是 outlinepoint，
        // 带 okcolor/ngcolor/opacity/linewidth，属于图形组而不是纯可见性项。
        BlobResultDisplay.Outline
        });

        public static IReadOnlyList<string> VisibilityGroups{get;}=Array.AsReadOnly(new[]
        {
        BlobResultDisplay.Text
        });

    public static string TextGroup=>BlobResultDisplay.Text;

    public static IReadOnlyList<string> GraphicRoles{get;}=Array.AsReadOnly(new[]
    {
        "visible","ok","ng","opacity","width"
    });

    public static IReadOnlyList<string> TextRoles{get;}=Array.AsReadOnly(new[]
    {
        "content","ok","ng","size","opacity","x","y"
    });

    public static string FieldId(string group,string role)=>BlobResultDisplay.Field(group,role);

    /// <summary>供平台按声明生成的实例包装；静态成员保持不变，测试可直接断言。</summary>
    public static SunEyeVision.Plugin.Wpf.Presenters.Display.IDisplayDeclaration Instance{get;}=new Declaration();

    private sealed class Declaration : SunEyeVision.Plugin.Wpf.Presenters.Display.IDisplayDeclaration
    {
        public IReadOnlyList<string> GraphicGroups=>BlobDisplayDeclaration.GraphicGroups;
        public IReadOnlyList<string> VisibilityGroups=>BlobDisplayDeclaration.VisibilityGroups;
        public string? TextGroup=>BlobDisplayDeclaration.TextGroup;
        public IReadOnlyList<string> GraphicRoles=>BlobDisplayDeclaration.GraphicRoles;
        public IReadOnlyList<string> TextRoles=>BlobDisplayDeclaration.TextRoles;
        public string FieldId(string group,string role)=>BlobDisplayDeclaration.FieldId(group,role);
    }
}

}

namespace SunEyeVision.Tool.BlobAnalysis.Wpf.Design
{

}

namespace SunEyeVision.Tool.BlobAnalysis.Wpf.Views
{

/// <summary>The same real three-page composition for runtime and the XAML designer.</summary>
internal sealed class BlobUiComposition : IDisposable
{
    /// <summary>位置修正行（原厂 <c>AssistGroup</c> 的 <c>Assist0</c>）的字段身份即设置模型属性名。</summary>
    private static string PositionCorrectionField => BlobParameterDefinition.Instance.SettingsFieldId(nameof(BlobSettings.Assist0));
    private static readonly string[] RoiSourcePresentationFields =
    ["RoiRectangleSource","RoiCenterX","RoiCenterY","RoiWidth","RoiHeight","RoiAngle",
     "RoiAnnulusSource","RoiAnnulusCenterX","RoiAnnulusCenterY","RoiAnnulusInner","RoiAnnulusOuter",
     "RoiAnnulusStart","RoiAnnulusSweep"];
    private readonly DeclaredSettingsView _editor;
    internal IToolSettingsDraft Draft {get;}
    private readonly ToolSettingsViewOptions _sourceOptions;
    private readonly ToolSettingsViewOptions _baseOptions;
    private NativeAssistUiDraftControls? _assistUi;
    private readonly FrameworkElement _assistPointVisibility = new() { Visibility = Visibility.Collapsed };
    private BlobSupportedWindowState? _supportedState;
    internal NativeRoiEditHost? _roiOwner;
    private Action? _syncRoiType;
    private NativeRoiUiDraftControls? _roiUi;
    private DeclaredInputFieldsView? _blobInputs;
    private DeclaredFieldAccess? _positionCorrectionRow;
    private readonly NativeParameterGroupTemplate _roiAreaGroup;
    private readonly ToolSettingsViewOptions _composed;
    private bool _disposed,_bound;
    private int _buildingPages;
    private DeclaredFieldsView? _pageHost;
    private string? _compositionError;
    private readonly Dictionary<string,long> _stageMs=new(StringComparer.Ordinal);

    private readonly TaskCompletionSource<bool> _ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
    internal IReadOnlyDictionary<string,long> StageMs=>_stageMs;
    internal Task ReadyTask=>_ready.Task;
    internal bool IsReady=>!_disposed&&_bound&&_buildingPages==0&&_compositionError is null;
    internal string? CompositionError=>_compositionError;
    internal event Action? Changed;
    internal bool HasPending=>_roiOwner?.HasPending==true||_roiUi?.HasPendingEdits==true||_assistUi is {HasPendingEdits:true,Visibility:Visibility.Visible};
    internal long RoiRevision=>_roiOwner?.Revision??0;
    internal BlobUiComposition(DeclaredSettingsView editor,IToolSettingsDraft draft,ToolSettingsViewOptions options)
    {
        _editor=editor;Draft=draft;_sourceOptions=options;
        _roiAreaGroup=new NativeParameterGroupTemplate("ROI Area",new(false,0));
        _roiAreaGroup.RegisterProjection(ProjectRoiAreaGroup);
        // 13 个 ROI 订阅槽的端口由执行契约声明，参数页据此为 <Field> 呈现行补端口建行。
        _baseOptions=BlobRunUi.Configure(options with {PresentationPorts=BlobRoiInheritance.Ports});
        try
        {
            _composed=BlobDisplayUi.Configure(_baseOptions,_assistPointVisibility) with {ValidateUiState=ValidateUiState,PageBuilt=BuildPage};
            RefreshSupported();editor.Bind(draft,_composed);_bound=true;
            editor.Changed+=RefreshSupported;
            editor.SelectedPageChanged+=OnPageChanged;editor.IsVisibleChanged+=OnVisibility;editor.Unloaded+=OnUnloaded;
            _ready.TrySetResult(true);
        }
        catch(Exception failure){try{Dispose();}catch(Exception cleanup){throw new AggregateException(failure,cleanup);}throw;}
    }
    private void Notify(){if(!_disposed)Changed?.Invoke();}
    private void ProjectRoiInputVisibility(bool enabled)
    {
        var inputIds=_blobInputs?.InputFields.Select(field=>field.FieldId)
            .Where(id=>BlobRoiInheritance.Ports.Any(port=>port.Id==id)).ToArray()??Array.Empty<string>();
        if(inputIds.Length!=0)_blobInputs!.SetFieldRowsVisibility(inputIds,enabled);
        var roiPortIds=BlobRoiInheritance.Ports.Select(port=>port.Id).ToHashSet(StringComparer.Ordinal);
        var settingsIds=_pageHost?.Fields.Select(field=>field.FieldId)
            .Where(id=>RoiSourcePresentationFields.Contains(id,StringComparer.Ordinal)||roiPortIds.Contains(id)).ToArray()??Array.Empty<string>();
        if(settingsIds.Length!=0)_pageHost!.SetFieldRowsVisibility(settingsIds,enabled);
        if(_pageHost is not null)
            foreach(var field in _pageHost.Fields.Where(field=>RoiSourcePresentationFields.Contains(field.FieldId,StringComparer.Ordinal)||roiPortIds.Contains(field.FieldId)))
                if(field.View is {} view)
                    _roiAreaGroup.RegisterItem("settings:"+field.FieldId,view,
                        state=>view.Visibility=state.Enabled?Visibility.Visible:Visibility.Collapsed);
        if(_blobInputs is not null)
            foreach(var field in _blobInputs.InputFields.Where(field=>BlobRoiInheritance.Ports.Any(port=>port.Id==field.FieldId)))
                _roiAreaGroup.RegisterItem("input:"+field.FieldId,field.Editor,
                    state=>field.Editor.Visibility=state.Enabled?Visibility.Visible:Visibility.Collapsed);
        var settingsRows=_pageHost?.Fields.Where(field=>RoiSourcePresentationFields.Contains(field.FieldId,StringComparer.Ordinal)||roiPortIds.Contains(field.FieldId))
            .Select(field=>$"{field.FieldId}={field.View?.Visibility}")??Array.Empty<string>();
        var inputRows=_blobInputs?.InputFields.Where(field=>BlobRoiInheritance.Ports.Any(port=>port.Id==field.FieldId))
            .Select(field=>$"{field.FieldId}={field.Editor.Visibility}")??Array.Empty<string>();
        SunEyeVision.Foundation.Logging.PluginLogger.Info(
            $"correction={enabled};settings=[{string.Join(',',settingsRows)}];inputs=[{string.Join(',',inputRows)}]",
            "Blob.RoiVisibilityProbe");
    }
    private void ProjectRoiAreaGroup(NativeParameterGroupState state)
    {
        _roiUi?.SetPositionCorrectionEnabled(state.Enabled);
        ProjectRoiInputVisibility(state.Enabled);
        _assistPointVisibility.Visibility=state.Enabled?Visibility.Visible:Visibility.Collapsed;
        if(_assistUi is {} assist)
        {
            assist.SetPositionCorrectionEnabled(state.Enabled);
            // 原厂 Assist0 的 or 分支（Group.xml:282-357）：位置修正关闭或被隐藏时
            // 清空修正信息与各修正点来源，不是只折叠界面。
            if(!state.Enabled)assist.ClearValues();
        }
    }
    private void OnInputChanged(){RefreshSupported();Notify();}
    private bool ReadPositionCorrectionEnabled()
    {
        if (_positionCorrectionRow?.Setting is ConstantSetting { Value: true }) return true;
        if (_positionCorrectionRow?.Setting is ConstantSetting { Value: false }) return false;
        var id=BlobParameterDefinition.Instance.SettingsFieldId(nameof(BlobSettings.Assist0));
        return Draft.CaptureFields().Read(id) is ConstantSetting { Value: true };
    }
    private void OnPositionCorrectionChanged()
    {
        if (_disposed) return;
        _roiAreaGroup.Project(new NativeParameterGroupState(ReadPositionCorrectionEnabled(),0));
        RefreshSupported();
    }
    internal void RefreshAcceptedInputs()
    {
        if(_disposed||_roiUi is null||_supportedState is null)return;
        _supportedState.RefreshAcceptedInputs(_roiUi);
    }
    private void RefreshSupported()
    {
        if(_disposed)return;
        try
        {
            var mode = _baseOptions.ReadInputSetting?.Invoke(BlobImageRoi.ModeId)
                ?? (_baseOptions.InputContent as DeclaredInputFieldsView)?.ReadUnpresentedInput(BlobImageRoi.ModeId)
                ?? new UnsetSetting();
            var correctionEnabled = ReadPositionCorrectionEnabled();
            var assistMode=mode is ConstantSetting {Value:long value}? (int)value : 0;
            _roiAreaGroup.Project(new NativeParameterGroupState(correctionEnabled,assistMode));
        }
        catch (Exception error) when (error is ArgumentException or InvalidOperationException)
        {
            _assistPointVisibility.Visibility = Visibility.Collapsed;
        }
        if(_assistUi is {} assist)
            assist.SetPositionCorrectionEnabled(_assistPointVisibility.Visibility==Visibility.Visible);
        if(_supportedState is {} state)state.Refresh();
        else BlobSupportedWindowState.ProjectSources(Draft,_baseOptions.InputContent as DeclaredInputFieldsView,()=>!_disposed);
    }
    private string? ValidateUiState()
    {
        if(_disposed||!ReferenceEquals(_editor.Draft,Draft))return "参数窗口已失效，请重新打开。";
        var hostError=_sourceOptions.ValidateUiState?.Invoke();
        if(!string.IsNullOrEmpty(hostError))return hostError;
        return BlobSupportedWindowState.ValidateSettings(Draft)??ValidateOrderedRanges()
            ??(_supportedState is not null?_supportedState.Validate():_baseOptions.InputContent is DeclaredInputFieldsView inputs?BlobSupportedWindowState.ValidateInputs(inputs,Draft)
                :_baseOptions.InputContentFactory is not null?"基本参数输入页尚未建立，无法核验原有输入保护；请先打开基本参数页再确认或执行。":null);
    }
    private string? ValidateOrderedRanges()
    {
        var fields=Draft.CaptureFields();
        string Id(string property)=>BlobParameterDefinition.Instance.SettingsFieldId(property);
        var pairs=new List<(string Low,string High,string Name)>();
        if(fields.Read(Id(nameof(BlobSettings.ThresholdType))) is ConstantSetting{Value:"FixedSoftThreshold"})
            pairs.Add((Id(nameof(BlobSettings.LowSoftThreshold)),Id(nameof(BlobSettings.HightSoftThreshold)),"固定软阈值"));
        if(fields.Read(Id(nameof(BlobSettings.SelectByArea))) is ConstantSetting{Value:true})
            pairs.Add((Id(nameof(BlobSettings.MinArea)),Id(nameof(BlobSettings.MaxArea)),"面积"));
        foreach(var pair in pairs)
        {
            // Subscription values are resolved by the invocation. Last accepted current values
            // do not describe a newly selected source or index. Native model/readback checks are distinct from binding proposals.
            if(fields.Read(pair.Low) is not ConstantSetting lower||fields.Read(pair.High) is not ConstantSetting upper)continue;
            if(lower.Value is not long low||upper.Value is not long high)return pair.Name+"范围常量类型无效。";
            if(low>high)return pair.Name+"使用原有序范围控件，当前下限超过上限；原设置保持不变。";
        }
        return null;
    }
    private void BuildPage(string page,DeclaredFieldsView fields,FrameworkElement? pageInput)
    {
        ObjectDisposedException.ThrowIf(_disposed,this);
        if(ReferenceEquals(_pageHost,fields)&&_compositionError is not null)return;
        _buildingPages++;
        try
        {
            if(!ReferenceEquals(_pageHost,fields))ResetPageHost(fields);
            BuildPageCore(page,fields,pageInput);
        }
        catch(Exception error)
        {
            _compositionError=error.Message;
            SunEyeVision.Foundation.Logging.PluginLogger.Error(error.Message,nameof(BlobUiComposition),error);
            try{ReleaseInputComposition();}
            catch(Exception cleanup)
            {
                SunEyeVision.Foundation.Logging.PluginLogger.Error(cleanup.Message,nameof(BlobUiComposition),cleanup);
            }
        }
        finally
        {
            _buildingPages--;
        }
        if(_bound)Notify();
    }
    private void BuildPageCore(string page,DeclaredFieldsView fields,FrameworkElement? pageInput)
    {
        ObjectDisposedException.ThrowIf(_disposed,this);
        void Measure(string stage,Action action)
        {
            var clock=Stopwatch.StartNew();
            try{action();}
            finally{_stageMs[$"{page}:{stage}"]=clock.ElapsedMilliseconds;}
        }
        var basicPage=Draft.Schema.Inputs.Count==0?null:_baseOptions.InputSection;
        // The input page is identified by the actual input view as well as its
        // metadata key.  A lazy settings host may report the page key before
        // the schema's section key is normalized; the concrete input view is
        // the authoritative signal and keeps the composition from disappearing
        // on a second editor opened with page zero selected.
        if((StringComparer.Ordinal.Equals(page,basicPage)||pageInput is DeclaredInputFieldsView)&&_roiUi is null)
        {
            var input=pageInput??_baseOptions.InputContent;
            if(input is DeclaredInputFieldsView inputs)
            {
                _blobInputs=inputs;
                if(_positionCorrectionRow is not null)_positionCorrectionRow.Changed-=OnPositionCorrectionChanged;
                _positionCorrectionRow=fields.Fields.FirstOrDefault(field=>field.FieldId==PositionCorrectionField);
                var redundantRoiRows=fields.Fields.Where(field=>BlobRoiInheritance.Ports.Any(port=>port.Id==field.FieldId)).Select(field=>field.FieldId).ToArray();
                if(redundantRoiRows.Length!=0)fields.SuppressFieldRows(redundantRoiRows);
                if(_positionCorrectionRow is not null)_positionCorrectionRow.Changed+=OnPositionCorrectionChanged;
                var correctionEnabled=ReadPositionCorrectionEnabled();
                _roiAreaGroup.Project(new NativeParameterGroupState(correctionEnabled,0));
                Measure("ROI组合",() =>
                {
                    // 原厂 ROISelecter 是普通节点：ROI 控件挂进 RoiType 节点的模板槽，
                    // 不再按 Assist0 锚点插行；节点顺序与身份仍由编译器给出。
                    var roiSection=BlobParameterDefinition.DeclaredSection(nameof(BlobSettings.Assist0));
                    _=NativeRoiGroupComposer.ComposeForPage(inputs,BlobRoiInheritance.Declaration,
                        BlobParameterDefinition.Instance.SettingsSchema,roiSection,
                        (_,content,group)=>
                        {
                            if(content is NativeRoiUiDraftControls controls)
                                fields.AttachRoiSelecter(nameof(BlobSettings.RoiType),controls);
                            else
                                fields.AddToGroup(group??roiSection,content);
                        },
                        integerRadios:BlobDeclarations.Page.IntegerRadios.ToDictionary(pair=>pair.Key,
                            pair=>new NativeIntegerRadioOptions(
                                pair.Value.Choices.Select(choice=>new NativeIntegerRadioChoice(choice.Value,choice.Label)),
                                pair.Value.UseFiveSlotTemplate),StringComparer.Ordinal),
                        observe:value=>_roiUi=value);
                    var pose=BlobRoiUi.Assist(inputs);
                    _assistUi=pose;
                    _roiOwner=new NativeRoiEditHost(inputs,_roiUi!,_baseOptions.RoiFrames,BlobRoiDeclaration.Create(inputs),_baseOptions.RoiDrawBlockReason);
                    // 形状按钮写回 RoiType 节点（RoiType.cs:3-27 的原厂整数值）。
                    _syncRoiType=() =>
                    {
                        if(_disposed)return;
                        var value=_roiOwner?.ShapeTypeValue??0L;
                        // RoiType 行初始隐藏，行宿主不会接纳不可见编辑；形状按钮直接写草稿。
                        Draft.ApplyFields(new Dictionary<string,ParameterSetting>(StringComparer.Ordinal)
                        {
                            [nameof(BlobSettings.RoiType)]=new ConstantSetting(value)
                        },_=>{ });
                    };
                    _roiOwner.ShapeChanged+=_syncRoiType;
                    _supportedState=new BlobSupportedWindowState(Draft,inputs,pose);
                    _roiAreaGroup.Project(new NativeParameterGroupState(
                        ReadPositionCorrectionEnabled(),0));
                    fields.BindFieldVisibilityTo(PositionCorrectionField,_roiUi!.GraphicVisibilitySource);
                    // The row's visibility already follows the correction field
                    // through BindFieldVisibilityTo/followAnchorVisibility. Do
                    // not add a second conditional gate: that gate prevents the
                    // collapsed VM control from being materialized in the WPF
                    // visual tree when the editor opens with correction off.
                    if(pose is null)
                    {
                        _roiUi.Changed+=OnInputChanged;
                        _roiOwner.Changed+=Notify;
                        return;
                    }
                    // FlatNative may already have transferred input.pose into the
                    // VM settings root. Reuse that original row instead of
                    // attaching the same Visual a second time.
                    if(!fields.ContainsView(pose))
                        fields.AddAfterField(PositionCorrectionField,pose);
                    // Keep the AssistGroup row under the native visibility projection.
                    // ItemsControl realizes collapsed containers, so forcing Visible here
                    // bypasses ParamItemStyle and leaves ROI fields shown when correction is off.
                    pose.Visibility=_assistPointVisibility.Visibility;
                    pose.Changed+=OnInputChanged;
                    if(_roiUi is not null)_roiUi.Changed+=OnInputChanged;
                    _roiOwner.Changed+=Notify;
                });
            }
        }
        _baseOptions.PageBuilt?.Invoke(page,fields,pageInput);
    }

    private void ResetPageHost(DeclaredFieldsView next)
    {
        ReleaseInputComposition();
        _pageHost=next;_compositionError=null;RefreshSupported();
    }
    private void ReleaseInputComposition()
    {
        if(_positionCorrectionRow is not null)
        {
            _positionCorrectionRow.Changed-=OnPositionCorrectionChanged;
            _positionCorrectionRow=null;
        }
        var oldOwner=_roiOwner;_roiOwner=null;
        if(oldOwner is not null&&_syncRoiType is not null)oldOwner.ShapeChanged-=_syncRoiType;
        _syncRoiType=null;
        var oldSupported=_supportedState;_supportedState=null;
        var oldAssist=_assistUi;_assistUi=null;
        var oldRoi=_roiUi;_roiUi=null;
        if(oldOwner is not null)oldOwner.Changed-=Notify;
        if(oldAssist is not null)oldAssist.Changed-=OnInputChanged;
        if(oldRoi is not null)oldRoi.Changed-=OnInputChanged;
        var errors=new List<Exception>();
        // 先清容器再销毁编辑器：编辑器销毁时若仍挂在画布上，WPF 会拒绝重新归属。
        foreach(var (name,action) in new (string,Action)[]
        {
            ("roi",()=>oldRoi?.Dispose()),("owner",()=>oldOwner?.Dispose()),
            ("supported",()=>oldSupported?.Dispose()),("assist",()=>oldAssist?.Dispose())
        })
            try{action();}catch(Exception error){errors.Add(new InvalidOperationException(name+" 清理失败",error));}
        if(errors.Count!=0)throw new AggregateException("基本参数交互清理失败。",errors);
    }
    internal bool TryCapture(out FieldSettings fields,out string error)
    {
        fields=null!;
        if(!IsReady){error="参数组合仍在组装，请稍候。";return false;}
        if(!ReferenceEquals(_editor.Draft,Draft)){error="参数窗口已失效，请重新打开。";return false;}
        if(_roiUi is not null&&!_roiUi.TryCaptureActiveSources(out error))return false;
        if(_roiOwner is not null&&!_roiOwner.TryCapture(out error))return false;
        return _editor.TryCapture(out fields,out error);
    }
    private void OnPageChanged(object? sender,EventArgs args)=>_assistUi?.RetireInteractions();
    private void OnVisibility(object sender,DependencyPropertyChangedEventArgs args){if(!_editor.IsVisible)_assistUi?.RetireInteractions();}
    private void OnUnloaded(object sender,RoutedEventArgs args)=>_assistUi?.RetireInteractions();
    public void Dispose()
    {
        if(_disposed)return;_disposed=true;Changed=null;
        if(!_ready.Task.IsCompleted)_ready.TrySetCanceled();
        _editor.Changed-=RefreshSupported;_editor.SelectedPageChanged-=OnPageChanged;_editor.IsVisibleChanged-=OnVisibility;_editor.Unloaded-=OnUnloaded;
        var errors=new List<Exception>();foreach(var action in new Action[]{ReleaseInputComposition,_roiAreaGroup.Dispose,()=>{if(!_bound&&_baseOptions.InputContent is IDisposable input)input.Dispose();}})
            try{action();}catch(Exception error){errors.Add(error);}
        if(errors.Count!=0)throw new AggregateException("Blob界面作用域清理失败。",errors);
    }
}



/// <summary>Read-only capability projection over the real draft; never stores settings or runtime values.</summary>
internal sealed class BlobSupportedWindowState : IDisposable
{
    private readonly IToolSettingsDraft _draft;
    private readonly DeclaredInputFieldsView _inputs;
    private readonly NativeAssistUiDraftControls? _assist;
    private bool _disposed, _refreshing, _correctionEnabled;
    internal BlobSupportedWindowState(IToolSettingsDraft draft,DeclaredInputFieldsView inputs,NativeAssistUiDraftControls? assist)
    {
        _draft=draft;_inputs=inputs;_assist=assist;
        _correctionEnabled = draft.CaptureFields().Read(Id(nameof(BlobSettings.Assist0))) is ConstantSetting { Value:true };
        foreach(var field in inputs.Fields)field.Changed+=Refresh;
        Refresh();
    }
    private static string Id(string property)=>BlobParameterDefinition.Instance.SettingsFieldId(property);
    internal string? Validate()
    {
        ObjectDisposedException.ThrowIf(_disposed,this);
        if (_assist is { Visibility: Visibility.Visible } assist && assist.CommitActiveSources() is {} sourceError)
            return sourceError;
        return ValidateInputs(_inputs, _draft);
    }
    internal static string? ValidateInputs(DeclaredInputFieldsView inputs, IToolSettingsDraft draft)
    {
        if (BlobImageRoi.IsImageMode(inputs.ReadUnpresentedInput(BlobImageRoi.ModeId)))
        {
            var mask = inputs.Fields.Single(field => field.FieldId == BlobImageRoi.ImageId);
            if (mask.Setting is UnsetSetting) return "请选择屏蔽图像。";
            return mask.TryCommitPending() ? null : mask.Error;
        }
        var roiValues=new Dictionary<string,ParameterSetting>(StringComparer.Ordinal);
        foreach(var port in BlobRoiInheritance.Ports)
        {
            var setting=port.Id==BlobRoiInheritance.ModeId
                ?inputs.ReadUnpresentedInput(port.Id)
                :inputs.Fields.FirstOrDefault(field=>field.FieldId==port.Id)?.Setting??new UnsetSetting();
            if(setting is not UnsetSetting)roiValues.Add(port.Id,setting);
        }
        var roiDiagnostics=BlobRoiInheritance.ValidateConfiguration(new FieldSettings(BlobRoiInheritance.Ports,roiValues));
        if(roiDiagnostics.Count!=0)return roiDiagnostics[0].Message;
        if (BlobMaskInheritance.IsInherited(inputs.ReadUnpresentedInput(BlobMaskInheritance.ModeId)))
        {
            var mask=inputs.Fields.Single(field=>field.FieldId==BlobMaskInheritance.SourceId);
            if (mask.Setting is UnsetSetting) return "请选择继承屏蔽区来源。";
            if (!mask.TryCommitPending()) return mask.Error;
        }
        var correction = draft.CaptureFields().Read(Id(nameof(BlobSettings.Assist0))) is ConstantSetting { Value:true };
        if (correction && BlobFixtureInputs.LeafIds.Any(id => inputs.ReadInputProjection(id) is UnsetSetting))
            return "请选择完整的位置修正来源。";
        return null;
    }
    // These guards must also run before the lazy Basic page has created its input-owned state.
    internal static string? ValidateSettings(IToolSettingsDraft draft)
    {
        var values=draft.CaptureFields();
        if(!BlobThresholdCapabilities.IsSupported((values.Read(Id(nameof(BlobSettings.ThresholdType))) as ConstantSetting)?.Value as string))
            return "当前阈值模式尚未就绪；原设置保留，不能确认或执行。";
        // Result judgments and boundary output are formal settings consumed by
        // BlobAlgorithm. Their enabled state is not an unsupported UI capability.
        return null;
    }
    internal void Refresh()
    {
        if (_disposed || _refreshing) return;
        _refreshing = true;
        try
        {
            var enabled = _draft.CaptureFields().Read(Id(nameof(BlobSettings.Assist0))) is ConstantSetting { Value:true };
            if (_correctionEnabled && !enabled)
            {
                var pose = _assist?.Children.OfType<SunEyeVision.Plugin.Wpf.Fields.DeclaredFieldRow>()
                    .SingleOrDefault(field => field.FieldId == BlobTool.PoseInput);
                if (pose is not null && !pose.TryClear())
                    throw new InvalidOperationException("位置修正来源清理未被参数草稿接纳。");
            }
            _correctionEnabled = enabled;
            ProjectSources(_draft,_inputs,()=>!_disposed);
        }
        finally { _refreshing = false; }
    }
    internal void RefreshAcceptedInputs(NativeRoiUiDraftControls roi)
    {
        if (_disposed) return;
        roi.RefreshAcceptedModes(()=>
        {
            _inputs.RefreshInputProjection(BlobTool.ImageInput);
            _inputs.RefreshInputProjection(BlobImageRoi.OutputEnabledId,new ConstantSetting(false));
            _inputs.RefreshInputProjection(BlobImageRoi.ImageId);
        });
        Refresh();
    }
    // Refresh the shared sources without forcing the lazy Basic input page into existence.
    internal static void ProjectSources(IToolSettingsDraft draft,DeclaredInputFieldsView? inputs,
        Func<bool> current)
    {
        if (inputs is null) return;
        try
        {
            var revision=draft.Revision;
            if(!current())return;
            if (inputs.Fields.Any(field => field.FieldId == BlobMaskInheritance.SourceId))
                inputs.RefreshInputProjection(BlobMaskInheritance.SourceId);
            foreach (var field in inputs.Fields.Where(field => BlobRoiInheritance.Ports.Any(port => port.Id == field.FieldId)).ToArray())
            {
                if (!current() || revision != draft.Revision) return;
                inputs.RefreshInputProjection(field.FieldId);
            }
            foreach (var field in inputs.Fields.Where(field => field.FieldId.StartsWith(BlobTool.PoseInput, StringComparison.Ordinal)).ToArray())
            {
                if (!current() || revision != draft.Revision) return;
                // VM's SelectWay is a real persisted radio with default value 0.
                // The projection may be unset while the optional fixture leaves are
                // dormant, but that must not clear the selected radio or make the
                // three choices appear inert after the enable switch is accepted.
                inputs.RefreshInputProjection(field.FieldId,
                    field.FieldId == BlobFixtureInputs.PositionCorrectionModeId ? new ConstantSetting(0L) : null);
                if (field.FieldId is not (BlobTool.PoseInput or BlobFixtureInputs.ReferencePoint or BlobFixtureInputs.RunPoint)) continue;
                var members = BlobFixtureInputs.LeavesFor(field.FieldId).Select(inputs.ReadInputProjection).ToArray();
                field.SetReferenceSummary(field.Setting is UnsetSetting && members.Any(member => member is not UnsetSetting)
                    ? "(" + string.Join(", ", members.Select(Describe)) + ")" : null);
            }
            string Describe(ParameterSetting value)
            {
                try { return inputs.DescribeInputSource(value); }
                catch (Exception error) when (error is ArgumentException or InvalidOperationException) { return "来源不可用"; }
            }
        }
        catch(Exception error)when(error is ArgumentException or InvalidOperationException) { }
    }
    public void Dispose()
    {
        if(_disposed)return;_disposed=true;
        foreach(var field in _inputs.Fields)field.Changed-=Refresh;
    }
}



/// <summary>
/// VM 参数树中的运行参数页接缝。
///
/// 运行参数已经由 BlobParameters.xml、BlobParameterDefinition 和
/// DeclaredFieldsView 组成；这里仅挂接运行态能力，不再保留一套按代码
/// 逐行创建的备用参数界面。这样运行参数的字段身份、模板和释放路径只有
/// 一个来源，避免旧元数据分支重新引入旧控件组合。
/// </summary>
internal static class BlobRunUi
{
    internal static ToolSettingsViewOptions Configure(ToolSettingsViewOptions options)
    {
        var definition=BlobParameterDefinition.Instance;
        // 阈值显隐完全由原厂触发器的编译结果承担（FieldLayout.VisibleWhen：
        // Polarity ∈ {1,2,4,5,6}、LowThreshold ∈ {2,3}、HightThreshold={3}），
        // 工具不再另写一张活动表；这里只登记原厂折叠区不暴露的行。
        var conditions=options.ParentConditions?.ToDictionary(pair=>pair.Key,pair=>pair.Value,StringComparer.Ordinal)
            ??new Dictionary<string,IReadOnlyList<FieldCondition>>(StringComparer.Ordinal);
        // The original advanced expander never exposes OverlapRatio.
        var suppressed = new HashSet<string>(options.SuppressedFieldRows ?? Enumerable.Empty<string>(), StringComparer.Ordinal)
        {
            definition.SettingsFieldId(nameof(BlobSettings.OverlapRatio))
        };
        // 原厂 MultiTrigger 的 CustomVisible 门条件是 AND 附加项，由编译器折出后随声明下发，
        // 工具不再自行推导；与手工活动条件合并后交给参数页。
        return options with
        {
            ParentConditions = conditions,
            VisibilityGates = BlobDeclarations.Page.VisibilityGates,
            SuppressedFieldRows = suppressed
        };
    }

}



/// <summary>Real tool view; the document owner controls execution, capture and disposal.</summary>
public partial class BlobParameterEditor : UserControl,IToolSettingsView,IToolSettingsViewReady,IToolSettingsViewInputProjection
{
    private static readonly DependencyPropertyKey SelectedPageIndexPropertyKey=DependencyProperty.RegisterReadOnly(nameof(SelectedPageIndex),typeof(int),typeof(BlobParameterEditor),new PropertyMetadata(0));
    public static readonly DependencyProperty SelectedPageIndexProperty=SelectedPageIndexPropertyKey.DependencyProperty;
    public int SelectedPageIndex=>(int)GetValue(SelectedPageIndexProperty);
    private BlobUiComposition? _composition;
    private BlobUiComposition? Composition=>_composition;
    public Task ReadyTask=>Composition?.ReadyTask??Task.CompletedTask;
    public string? CompositionError=>Composition?.CompositionError;
    public IReadOnlyDictionary<string,long> CompositionStageMs=>Composition?.StageMs??new Dictionary<string,long>();
    private Action? _uiOnlyChanged;
    private bool _disposed;
    private void SelectedPageChanged(object? sender,EventArgs args)=>SetValue(SelectedPageIndexPropertyKey,Editor.SelectedPageIndex);
    public BlobParameterEditor()
    {InitializeComponent();Editor.SelectedPageChanged+=SelectedPageChanged;SelectedPageChanged(this,EventArgs.Empty);}
    public BlobParameterEditor(IToolSettingsDraft draft,ToolSettingsViewOptions options):this()
    {
        try
        {
            _composition=new(Editor,draft,options);_composition.Changed+=OnUiOnlyChanged;
            SelectedPageChanged(Editor,EventArgs.Empty);
        }
        catch(Exception failure)
        {
            try{Dispose();}catch(Exception cleanup){throw new AggregateException(failure,cleanup);}
            throw;
        }
    }
    public FrameworkElement View=>this;
    public void RefreshAcceptedInputs()=>Composition?.RefreshAcceptedInputs();
    public bool HasInvalidInput=>Editor.HasInvalidInput||Composition?.IsReady!=true||Composition?.CompositionError is not null;
    public bool HasPendingEdits=>Editor.HasPendingEdits||Composition?.HasPending==true;
    public bool HasPendingEditsOutside(IReadOnlySet<string> excludedFields)=>Editor.HasPendingEditsOutside(excludedFields)
        ||Composition is not {IsReady:true,HasPending:false};
    public long AcceptedRevision=>Editor.AcceptedRevision+(Composition?.RoiRevision??0);
    public IReadOnlyList<string> AcceptedFieldOrder=>Editor.AcceptedFieldOrder;
    public FieldSettings CaptureAcceptedFields()=>Editor.CaptureAcceptedFields();
    public IReadOnlyList<NumericModelReadResult> ReadNumericModels(NumericModelReadScope scope,string? fieldId=null)
        =>Editor.ReadNumericModels(scope,fieldId);
    public event Action? Changed {add{Editor.Changed+=value;_uiOnlyChanged+=value;}remove{Editor.Changed-=value;_uiOnlyChanged-=value;}}
    public bool TryCapture(out FieldSettings fields,out string error)
    {
        if(Composition is {} composition&&composition.CompositionError is {} failure){fields=null!;error=failure;return false;}
        if(Composition is {} ready&&!ready.IsReady){fields=null!;error="参数组合仍在组装，请稍候。";return false;}
        return Composition is {} current?current.TryCapture(out fields,out error):Editor.TryCapture(out fields,out error);
    }
    private void OnUiOnlyChanged(){if(!_disposed){_uiOnlyChanged?.Invoke();System.Windows.Input.CommandManager.InvalidateRequerySuggested();}}
    public void Dispose()
    {
        if(_disposed)return;_disposed=true;Editor.SelectedPageChanged-=SelectedPageChanged;_uiOnlyChanged=null;
        var composition=Composition;if(composition is not null)composition.Changed-=OnUiOnlyChanged;
        try{composition?.Dispose();}finally{Editor.Dispose();}
    }
}
}
namespace SunEyeVision.Tool.BlobAnalysis.Wpf.Views
{
internal static class BlobDisplayUi
{
    internal static ToolSettingsViewOptions Configure(ToolSettingsViewOptions options,FrameworkElement pointVisibility)
    {
        var text=SunEyeVision.Tool.BlobAnalysis.Runtime.BlobResultDisplay.Text;
        string Id(string group,string role)=>SunEyeVision.Tool.BlobAnalysis.Runtime.BlobResultDisplay.Field(group,role);
        var expressions=options.TextExpressions?.ToDictionary(item=>item.Key,item=>item.Value,StringComparer.Ordinal)??new();
        var contentId=Id(text,"content");var sourceOptions=expressions.GetValueOrDefault(contentId);
        expressions[contentId]=new(sourceOptions?.ReadCandidates??(()=>new(Array.Empty<SunEyeVision.Plugin.Wpf.Adapters.References.DeclaredReferenceCandidate>(),
            _=>throw new InvalidOperationException("文本来源尚未就绪。"),()=>true)),CreateSetting:proposal=>
        {
            var slots=proposal.Accepted is DisplayExpressionSetting existing?existing.Slots.ToList():new List<DisplayExpressionSlot>();
            if(proposal.Selected is {} selected)
            {
                if(proposal.Token is not {Length:>0} token)throw new ArgumentException("文本来源标记无效。");
                var reference=selected.Reference(BindingSelection.All);
                if(proposal.Text.Split("{"+token+"}",StringSplitOptions.None).Length>2&&slots.Any(slot=>slot.Token==token&&slot.Reference is {} old&&SunEyeVision.Plugin.Contracts.Results.Presentation.ResultDisplayFields.SameReferenceIdentity(old,reference)==false))
                    throw new ArgumentException("文本来源名称不唯一，请使用不同的来源名称。");
                slots.RemoveAll(slot=>slot.Token==token);slots.Add(new(token,reference));
            }
            return SunEyeVision.Tool.BlobAnalysis.Runtime.BlobResultDisplay.ParseContent(proposal.Text,slots);
        });
        var visibilitySources = options.FieldVisibilitySources?.ToDictionary(pair=>pair.Key,pair=>pair.Value,StringComparer.Ordinal)
            ?? new Dictionary<string,FrameworkElement>(StringComparer.Ordinal);
        visibilitySources.Add(Id(BlobResultDisplay.ReferencePoint,"visible"),pointVisibility);
        visibilitySources.Add(Id(BlobResultDisplay.RunPoint,"visible"),pointVisibility);
        return SunEyeVision.Plugin.Wpf.Presenters.Display.DisplayOptionsFactory.Apply(
            options with {TextExpressions=expressions, FieldVisibilitySources=visibilitySources},
            BlobDisplayDeclaration.Instance);
    }

}
}
