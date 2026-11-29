using System.Collections.ObjectModel;
using SunEyeVision.Plugin.Contracts;

namespace SunEyeVision.Domain.Persistence;

/// <summary>Detached admitted declarations used only for one persistence operation; no runtime object or directory is retained.</summary>
public sealed class FrozenToolDeclarations
{
    public FrozenToolDeclarations(string toolId, ToolSchema schema, ToolSchema settingsSchema, ToolSchema displaySchema,
        IReadOnlyDictionary<string, ParameterReferenceBehavior> referenceBehaviors, ToolHostDeclarationSnapshot hostDeclarations,
        IReadOnlyList<ManualReferenceSource> manualReferenceSources, InputValues? displayDefaults=null, InputValues? settingsDefaults=null)
    {
        _displayDefaults=displayDefaults;
        if(string.IsNullOrWhiteSpace(toolId))throw new ArgumentException("Tool identity is required.",nameof(toolId));
        ToolId=toolId; Schema=schema ?? throw new ArgumentNullException(nameof(schema));
        SettingsSchema=settingsSchema ?? throw new ArgumentNullException(nameof(settingsSchema));
        DisplaySchema=displaySchema ?? throw new ArgumentNullException(nameof(displaySchema));
        var defaults=displayDefaults?.CopyValues().ToDictionary(
            pair=>pair.Key,pair=>(ParameterSetting)new ConstantSetting(pair.Value),StringComparer.Ordinal);
        DisplayDefaults=new FieldSettings(DisplaySchema.Inputs,defaults??new Dictionary<string,ParameterSetting>());
        var recoverable=SettingsSchema.Inputs.Where(port=>port.DefaultPresence==FieldDefaultPresence.UseDeclaredDefault).ToArray();
        SettingsDefaults=new FieldSettings(recoverable,recoverable
            .Where(port=>settingsDefaults?.Contains(port.Id)==true)
            .ToDictionary(port=>port.Id,port=>(ParameterSetting)new ConstantSetting(settingsDefaults!.Get<object>(port.Id)),StringComparer.Ordinal));
        ArgumentNullException.ThrowIfNull(referenceBehaviors); ArgumentNullException.ThrowIfNull(hostDeclarations);
        // 执行契约与设置契约是同一批字段的两份声明（原厂 Algorithm.xml 端口 + AlgorithmTab.xml 参数页），
        // 同一身份出现两次即同一个字段；显示字段默认值按身份并入参数默认值，必须独占身份。
        // 与运行期准入（Application.AdmittedToolConfiguration）用同一套规则，避免"能建节点、能运行、存不了方案"。
        _ = ToolFieldSpace.Combine(Schema, SettingsSchema, DisplaySchema);
        var copied=new Dictionary<string,ParameterReferenceBehavior>(StringComparer.Ordinal);
        foreach(var pair in referenceBehaviors)
        {
            var target=SettingsSchema.Inputs.SingleOrDefault(p=>p.Id==pair.Key) ?? throw new ArgumentException("Reference behavior requires a settings field.");
            ParameterReferenceRules.ValidateTarget(target,pair.Value);copied.Add(pair.Key,pair.Value);
        }
        ReferenceBehaviors=new ReadOnlyDictionary<string,ParameterReferenceBehavior>(copied);
        if(string.IsNullOrWhiteSpace(hostDeclarations.Fingerprint))throw new ArgumentException("Host declaration fingerprint is required.");
        var resources=hostDeclarations.ResourceFields?.ToArray() ?? throw new ArgumentException("Resource declarations are missing.");
        if(resources.Any(f=>f is null||string.IsNullOrWhiteSpace(f.FieldId)||!Enum.IsDefined(f.Purpose)||!Enum.IsDefined(f.Cardinality)) || resources.Select(f=>f.FieldId).Distinct(StringComparer.Ordinal).Count()!=resources.Length)
            throw new ArgumentException("Resource declaration identities are invalid or duplicated.");
        var input=hostDeclarations.HostInputs;
        ToolHostDeclarationRules.ValidateEmbedding(resources,SettingsSchema);
        var detached=input is null ? null : new HostInputDeclaration(input.CapabilityId,input.Version,input.Ports,input.Services);
        HostDeclarations=new ToolHostDeclarationSnapshot(detached,Array.AsReadOnly(resources),hostDeclarations.Fingerprint);
        ArgumentNullException.ThrowIfNull(manualReferenceSources);
        ManualReferenceSources=Array.AsReadOnly(manualReferenceSources
            .Select(source => new ManualReferenceSource(source.PortId, source.MemberPath)).ToArray());
    }
    public string ToolId { get; }
    private readonly InputValues? _displayDefaults;
    public ToolSchema Schema { get; }
    public ToolSchema SettingsSchema { get; }    public ToolSchema DisplaySchema { get; }
    public FieldSettings DisplayDefaults { get; }
    public FieldSettings SettingsDefaults { get; }

    /// <summary>Derives a declaration snapshot with a node-specific settings schema (dynamic children).
    /// Display defaults and reference behaviors are retained; dynamic ports fall back to the default
    /// reference behavior.</summary>
    public FrozenToolDeclarations WithSettingsSchema(ToolSchema settingsSchema) =>
        new(ToolId, Schema, settingsSchema, DisplaySchema, ReferenceBehaviors, HostDeclarations, ManualReferenceSources,
            _displayDefaults, null);
    public IReadOnlyDictionary<string,ParameterReferenceBehavior> ReferenceBehaviors { get; }
    public ToolHostDeclarationSnapshot HostDeclarations { get; }
    public IReadOnlyList<ManualReferenceSource> ManualReferenceSources { get; }
}
