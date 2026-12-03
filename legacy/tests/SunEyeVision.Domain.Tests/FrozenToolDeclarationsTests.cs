using SunEyeVision.Domain.Persistence;
using SunEyeVision.Plugin.Contracts;
using Xunit;

public sealed class FrozenToolDeclarationsTests
{
    [Fact] public void Captured_collections_do_not_follow_caller_mutation()
    {
        var schema=new ToolSchema(Array.Empty<Port>(),Array.Empty<Port>());
        var settings=new ToolSchema(new[]{new Port("threshold",TypeRef.ScalarOf(ScalarKind.Int64),Storage:NumericStorage.Int32)},Array.Empty<Port>());
        var behavior=new Dictionary<string,ParameterReferenceBehavior>{{"threshold",ParameterReferenceBehavior.StrictExactlyOne}};
        var resources=new List<ResourceFieldDeclaration>();
        var manualSources=new List<ManualReferenceSource>{new("output.image",new[]{"data"})};
        var frozen=new FrozenToolDeclarations("tool",schema,settings,schema,behavior,new(null,resources,"fingerprint"),manualSources);
        behavior.Clear(); manualSources.Clear(); Assert.Single(frozen.ReferenceBehaviors); Assert.Empty(frozen.HostDeclarations.ResourceFields);
        var captured=Assert.Single(frozen.ManualReferenceSources); Assert.Equal("output.image",captured.PortId); Assert.Equal(new[]{"data"},captured.MemberPath);
    }
    [Fact] public void Unknown_reference_behavior_is_rejected()
    {
        var schema=new ToolSchema(new[]{new Port("x",TypeRef.ScalarOf(ScalarKind.Text))},Array.Empty<Port>());
        var empty=new ToolSchema(Array.Empty<Port>(),Array.Empty<Port>());
        Assert.Throws<ArgumentException>(()=>new FrozenToolDeclarations("tool",empty,schema,empty,new Dictionary<string,ParameterReferenceBehavior>{{"missing",ParameterReferenceBehavior.StrictExactlyOne}},new(null,Array.Empty<ResourceFieldDeclaration>(),"fingerprint"),Array.Empty<ManualReferenceSource>()));
    }

    [Fact] public void Same_identity_in_execution_and_settings_is_one_field()
    {
        // 原厂 Algorithm.xml（端口）与 AlgorithmTab.xml（参数页）是同一批字段的两份声明：
        // 参数在执行契约里以可选输入再出现一次，冻结方案声明时必须按身份归并而不是判冲突。
        var parameter=new Port("proc.step",TypeRef.ScalarOf(ScalarKind.Text));
        var execution=new ToolSchema(new[]{parameter with {Required=false}},Array.Empty<Port>());
        var settings=new ToolSchema(new[]{parameter},Array.Empty<Port>());
        var frozen=new FrozenToolDeclarations("tool",execution,settings,new ToolSchema(Array.Empty<Port>(),Array.Empty<Port>()),
            new Dictionary<string,ParameterReferenceBehavior>(),new(null,Array.Empty<ResourceFieldDeclaration>(),"fingerprint"),Array.Empty<ManualReferenceSource>());
        Assert.Equal("proc.step",Assert.Single(frozen.SettingsSchema.Inputs).Id);
    }

    [Fact] public void Display_identity_may_not_repeat_a_parameter_identity()
    {
        // 显示默认值按身份并入参数字段，重名会让两套默认值互相覆盖，必须直接报错。
        var parameter=new Port("proc.step",TypeRef.ScalarOf(ScalarKind.Text));
        var schema=new ToolSchema(new[]{parameter},Array.Empty<Port>());
        var empty=new ToolSchema(Array.Empty<Port>(),Array.Empty<Port>());
        var error=Assert.Throws<ArgumentException>(()=>new FrozenToolDeclarations("tool",empty,schema,schema,
            new Dictionary<string,ParameterReferenceBehavior>(),new(null,Array.Empty<ResourceFieldDeclaration>(),"fingerprint"),Array.Empty<ManualReferenceSource>()));
        Assert.Contains("显示字段不得与执行或参数身份重复",error.Message);
    }

    [Fact] public void Conflicting_types_for_the_same_identity_are_rejected()
    {
        var execution=new ToolSchema(new[]{new Port("proc.step",TypeRef.ScalarOf(ScalarKind.Int64))},Array.Empty<Port>());
        var settings=new ToolSchema(new[]{new Port("proc.step",TypeRef.ScalarOf(ScalarKind.Text))},Array.Empty<Port>());
        var empty=new ToolSchema(Array.Empty<Port>(),Array.Empty<Port>());
        var error=Assert.Throws<ArgumentException>(()=>new FrozenToolDeclarations("tool",execution,settings,empty,
            new Dictionary<string,ParameterReferenceBehavior>(),new(null,Array.Empty<ResourceFieldDeclaration>(),"fingerprint"),Array.Empty<ManualReferenceSource>()));
        Assert.Contains("类型或存储精度不一致",error.Message);
    }
}
