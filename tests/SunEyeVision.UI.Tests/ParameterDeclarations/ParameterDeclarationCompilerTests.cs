using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.ParameterDeclarations;
using Xunit;

namespace SunEyeVision.UI.Tests.ParameterDeclarations;

/// <summary>
/// 声明 → 设置契约/呈现声明的编译验证（S1-c/d）。
/// 目标：只用原厂声明资产就能得到三页签、字段身份、默认值与区间配对，
/// 且折叠容器、显示行、触发器动作都有留痕，不被静默丢弃。
/// </summary>
[Trait("Scope", "Framework")]
public sealed class ParameterDeclarationCompilerTests
{
    // 注意：合并运行时 AppContext.BaseDirectory 会指向产品 Release 目录，
    // 夹具必须按测试程序集位置定位，不能依赖进程基础目录。
    private static string Asset(string name)
        => System.IO.Path.Combine(
            System.IO.Path.GetDirectoryName(typeof(ParameterDeclarationTests).Assembly.Location)!,
            "ParameterDeclarations", "Assets", name);

    private static CompiledParameterPage CompileBlob()
    {
        var file = ParameterDeclarationParser.ParseFile(Asset("blob-analysis.parameter-tab.xml"));
        var groups = ParameterDeclarationParser.ParseGroupsFile(Asset("shared-groups.xml"));
        var defaults = ParameterDeclarationParser.ParseParameterDefaultsFile(Asset("blob-analysis.parameters.xml"));
        return ParameterDeclarationCompiler.Compile(ParameterGroupLibrary.Expand(file, groups), declaredDefaults: defaults);
    }

    [Fact]
    public void Compiling_the_declaration_produces_the_three_declared_pages()
    {
        var compiled = CompileBlob();
        var tree = ParameterPresentationTree.Create(compiled.Presentation.Fields);

        Assert.Equal(
            new[] { "Tab_Basic Params", "Tab_Run Params", "ResultShow" },
            tree.Pages.Select(page => page.Key));
    }

    [Fact]
    public void Every_presentation_field_has_a_uniquely_declared_port_and_a_name()
    {
        var compiled = CompileBlob();
        var portIds = compiled.Schema.Inputs.Select(port => port.Id).ToHashSet(StringComparer.Ordinal);

        Assert.True(compiled.Presentation.Fields.Count >= 60);
        Assert.All(compiled.Presentation.Fields, field =>
        {
            Assert.Contains(field.FieldId, portIds);
            Assert.False(string.IsNullOrWhiteSpace(field.DisplayName));
            Assert.False(string.IsNullOrWhiteSpace(field.Layout?.Page));
            Assert.NotNull(field.DisplayType);
        });
    }

    [Fact]
    public void Hexadecimal_literals_are_normalized_into_declared_choices()
    {
        var compiled = CompileBlob();
        var threshold = compiled.Schema.Inputs.Single(port => port.Id == "ThresholdType");

        Assert.Equal(new[] { "1", "2", "3", "4", "5", "6" }, threshold.Choices?.Keys);
        var field = compiled.Presentation.Fields.Single(item => item.FieldId == "ThresholdType");
        Assert.Equal(DeclaredFieldTemplateKey.Enumeration, field.DisplayType);
        // 未加载语言资源时显示名保留原键，不返回空串。
        Assert.Equal("RunParam_Threshold Mode", field.DisplayName);
    }

    [Fact]
    public void Range_compiles_into_a_paired_layout_with_the_container_title()
    {
        var compiled = CompileBlob();
        var lower = compiled.Presentation.Fields.Single(field => field.FieldId == "MinArea");
        var upper = compiled.Presentation.Fields.Single(field => field.FieldId == "MaxArea");

        Assert.Equal("MaxArea", lower.Layout?.PairWith);
        Assert.Equal("RunParam_Area Range", lower.Layout?.PairDisplayName);
        Assert.Equal(DeclaredFieldTemplateKey.IntegerBettween, lower.DisplayType);
        Assert.Equal(DeclaredFieldTemplateKey.Integer, upper.DisplayType);
        Assert.Equal(0, lower.Layout?.DecimalPlaces);
        Assert.NotNull(lower.Layout?.PairMinimum);
        Assert.NotNull(lower.Layout?.PairMaximum);
    }

    [Fact]
    public void Container_and_display_controls_are_deferred_instead_of_dropped()
    {
        var compiled = CompileBlob();

        Assert.Equal(2, compiled.Deferred.OfType<ExpandDeclarationElement>().Count());
        Assert.Equal(9, compiled.Deferred.OfType<ImageViewDeclarationElement>().Count());
        Assert.DoesNotContain(compiled.Deferred, element => element is GroupReferenceElement);
    }

    [Fact]
    public void Trigger_operations_are_recorded_for_the_trigger_stage()
    {
        var compiled = CompileBlob();

        Assert.Contains(compiled.DeferredOperations, setter => setter.OperationName == "VisibleOperation");
        Assert.Contains(compiled.DeferredOperations, setter => setter.OperationName == "SetValueNullOperaion");
        Assert.True(compiled.DeferredOperations.Count > 50);
    }

    [Fact]
    public void Declared_defaults_are_carried_through_untouched()
    {
        var compiled = CompileBlob();

        Assert.Equal("2", compiled.DeclaredDefaults["ThresholdType"]);
        Assert.Contains("MinArea", compiled.DeclaredDefaults.Keys);
    }

    [Fact]
    public void Host_supplied_image_source_compiles_into_a_reference_image_row()
    {
        var compiled = CompileBlob();
        var port = compiled.Schema.Inputs.Single(item => item.Id == "ImageSource");

        Assert.Equal(TypeRef.ResourceOf(ResourceKind.Image), port.Type);
        Assert.True(port.EditModes.HasFlag(FieldEditModes.Reference));
        Assert.Null(port.Choices);

        var field = compiled.Presentation.Fields.Single(item => item.FieldId == "ImageSource");
        Assert.Equal(FieldEditorKind.Image, field.Editor);
        Assert.Equal(DeclaredFieldTemplateKey.Reference, field.DisplayType);

        // 候选由宿主注入，不再作为"未处理"留痕。
        Assert.DoesNotContain(compiled.Deferred, element => element.Name == "ImageSource");
    }

    [Fact]
    public void Rows_accept_a_reference_branch_unless_the_declaration_forbids_it()
    {
        var compiled = CompileBlob();

        // 原厂 NameValueItem.SubscribeVisible 缺省 true，行可切到订阅态。
        Assert.True(compiled.Schema.Inputs.Single(port => port.Id == "ThresholdType")
            .EditModes.HasFlag(FieldEditModes.Reference));
        Assert.True(compiled.Schema.Inputs.Single(port => port.Id == "MinArea")
            .EditModes.HasFlag(FieldEditModes.Reference));

        const string declaration = """
            <AlgorithmTabRoot>
              <Tabs><Tab Name="P"><Categorys><Category Name="C"><Items>
                <Integer Name="Fixed">
                  <SubscribeVisible>False</SubscribeVisible>
                </Integer>
              </Items></Category></Categorys></Tab></Tabs>
            </AlgorithmTabRoot>
            """;
        using var stream = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(declaration));
        var restricted = ParameterDeclarationCompiler.Compile(ParameterDeclarationParser.Parse(stream));

        Assert.Equal(FieldEditModes.Constant, restricted.Schema.Inputs.Single().EditModes);
    }

    [Fact]
    public void Visibility_merges_values_of_the_same_controller_into_one_condition()
    {
        var compiled = CompileBlob();
        object[] Values(string fieldId)
            => Assert.IsType<object[]>(compiled.Presentation.Fields.Single(field => field.FieldId == fieldId)
                .Layout!.VisibleWhen!.Value);

        // 原厂阈值模式：Polarity 出现在 1/2/4/5/6；LowThreshold 在 2/3；HightThreshold 仅 3。
        var polarity = compiled.Presentation.Fields.Single(field => field.FieldId == "Polarity").Layout!.VisibleWhen!;
        Assert.Equal("ThresholdType", polarity.FieldId);
        Assert.Equal(new object[] { "1", "2", "4", "5", "6" }, Values("Polarity"));
        Assert.Equal(new object[] { "2", "3" }, Values("LowThreshold"));
        Assert.Equal(new object[] { "3" }, Values("HightThreshold"));
    }

    [Fact]
    public void Custom_visible_false_is_initial_hidden_not_permanently_abandoned()
    {
        var compiled = CompileBlob();

        // 原厂：CustomVisible=false 表示初始不可见，由触发器翻回（VisibleOperation.cs:25-35）。
        Assert.Contains("Polarity", compiled.InitiallyHidden);
        Assert.Contains("LowThreshold", compiled.InitiallyHidden);
        Assert.All(compiled.Presentation.Fields, field => Assert.False(field.Layout?.Abandon ?? false));
    }

    [Fact]
    public void Range_container_visibility_reaches_both_endpoints()
    {
        var compiled = CompileBlob();
        var lower = compiled.Presentation.Fields.Single(field => field.FieldId == "MinArea").Layout!.VisibleWhen!;
        var upper = compiled.Presentation.Fields.Single(field => field.FieldId == "MaxArea").Layout!.VisibleWhen!;

        // 原厂 RangArea 由 SelectByArea 的 HiddenOperation 控制：容器条件落到整行（两个端点）。
        Assert.Equal("SelectByArea", lower.FieldId);
        Assert.True(lower.Negate);
        Assert.Equal(lower, upper);
    }

    [Fact]
    public void Integer_radio_rows_compile_with_original_slot_templates()
    {
        var compiled = CompileBlob();

        // 原厂槽位由类名决定：RoiSelect 是 RadioSelecter（2 槽），InheritWay 是 RadioSelecter3（5 槽，
        // 即便只有 4 个选项也仍是 5 槽模板；NameValueItem.cs:315-321、RadioSelecterEx2.cs:12）。
        var roi = compiled.IntegerRadios["RoiSelect"];
        Assert.False(roi.UseFiveSlotTemplate);
        Assert.Equal(new[] { 0, 1 }, roi.Choices.Select(choice => choice.Value));
        var inherit = compiled.IntegerRadios["InheritWay"];
        Assert.True(inherit.UseFiveSlotTemplate);
        Assert.Equal(new[] { 0, 1, 2, 3 }, inherit.Choices.Select(choice => choice.Value));

        // 原厂 CurValue 是 int（RadioSelecter.cs:13-15），端口按 Int64 常量字段声明，不带文本枚举约束。
        var port = compiled.Schema.Inputs.Single(item => item.Id == "RoiSelect");
        Assert.Equal(TypeRef.ScalarOf(ScalarKind.Int64), port.Type);
        Assert.Equal(FieldEditModes.Constant, port.EditModes);
        Assert.Null(port.Choices);
        Assert.Equal("RadioSelecter", compiled.Presentation.Fields.Single(field => field.FieldId == "RoiSelect").DisplayType);
        Assert.Equal("RadioSelecter3", compiled.Presentation.Fields.Single(field => field.FieldId == "InheritWay").DisplayType);
        Assert.DoesNotContain(compiled.Deferred, element => element.Name is "RoiSelect" or "InheritWay");
    }

    [Fact]
    public void Button_selecter_rows_compile_as_opaque_string_reference_rows()
    {
        var compiled = CompileBlob();

        // 原厂 ButtonSelecter.CurValue 是不透明字符串（ButtonSelecter.cs:32,84），取值由弹窗树运行期给出；
        // 平台对应「常量|订阅」引用行（FieldPresentation.cs 的 FieldEditorKind.Reference）。
        var field = compiled.Presentation.Fields.Single(item => item.FieldId == "CorrectInfo");
        var port = compiled.Schema.Inputs.Single(item => item.Id == "CorrectInfo");
        Assert.Equal(FieldEditorKind.Reference, field.Editor);
        Assert.Equal(DeclaredFieldTemplateKey.Reference, field.DisplayType);
        Assert.Equal(TypeRef.ScalarOf(ScalarKind.Text), port.Type);
        Assert.Null(port.Choices);
        Assert.Equal(FieldEditModes.Constant | FieldEditModes.Reference, port.EditModes);
        Assert.DoesNotContain(compiled.Deferred, element => element.Name == "CorrectInfo");
    }

    [Fact]
    public void Compiled_page_binds_to_declared_field_triples()
    {
        var compiled = CompileBlob();
        var bound = SunEyeVision.Plugin.Wpf.Presenters.Parameters.CompiledPageBinder.Bind(compiled);
        Assert.Equal(compiled.Schema.Inputs.Count, bound.Count);
        Assert.All(bound, item => Assert.Equal(item.Port.Id, item.Presentation.FieldId));
        var find = bound.Single(item => item.Port.Id == "FindNum");
        Assert.IsType<ConstantSetting>(find.Value);
    }

    [Fact]
    public void Bottom_command_group_expands_into_declared_commands()
    {
        var compiled = CompileBlob();

        // 原厂 Group.xml:2938-2979 的 BottomCommandGroup：连续执行 / 停止 / 单次 / Confirm。
        Assert.Equal(
            new[] { "ContinuousExecuteBottomCommand", "StopExecuteBottomCommand", "ExecuteOnceBottomCommand", "BottomCommand" },
            compiled.BottomCommands.Select(command => command.TemplateKey));
        Assert.Equal("ContinuousSelfExcuteModule", compiled.BottomCommands[0].OperationParameters);
        Assert.Equal("StopSelfExcuteModule", compiled.BottomCommands[1].OperationParameters);
        Assert.Equal("SelfExcuteModule", compiled.BottomCommands[2].OperationParameters);
        Assert.Equal("CloseParamsTabControl", compiled.BottomCommands[3].OperationParameters);
        Assert.True(compiled.BottomCommands[1].InitiallyHidden);
        Assert.All(compiled.BottomCommands, command => Assert.Equal("ExcuteMethodOperation", command.Operation));
    }

    [Fact]
    public void Custom_visible_gate_keeps_the_controller_visible_requirement()
    {
        // 原厂 MultiTrigger：CurValue=True 且 CustomVisible=True → 显示从属字段（MultiTrigger.cs:137-140）。
        // 控制器本身由 Mode==1 才显示，从属字段就必须与这条条件相与。
        const string declaration = """
            <AlgorithmTabRoot>
              <Tabs><Tab Name="P"><Categorys><Category Name="C"><Items>
                <Enumeration Name="Mode">
                  <EnumEntrys>
                    <EnumEntry><DisplayName>Off</DisplayName><Value>0</Value></EnumEntry>
                    <EnumEntry><DisplayName>On</DisplayName><Value>1</Value></EnumEntry>
                  </EnumEntrys>
                  <Triggers>
                    <Trigger>
                      <Property>CurValue</Property>
                      <Value>1</Value>
                      <Setters><Setter><TargetName>Alpha</TargetName><OperationName>VisibleOperation</OperationName></Setter></Setters>
                    </Trigger>
                  </Triggers>
                </Enumeration>
                <Boolean Name="Alpha">
                  <CustomVisible>False</CustomVisible>
                  <Triggers>
                    <MultiTrigger>
                      <Conditions>
                        <Condition><Property>CurValue</Property><Value>True</Value></Condition>
                        <Condition><Property>CustomVisible</Property><Value>True</Value></Condition>
                      </Conditions>
                      <Setters><Setter><TargetName>Beta</TargetName><OperationName>VisibleOperation</OperationName></Setter></Setters>
                    </MultiTrigger>
                  </Triggers>
                </Boolean>
                <Integer Name="Beta" />
              </Items></Category></Categorys></Tab></Tabs>
            </AlgorithmTabRoot>
            """;
        using var stream = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(declaration));
        var compiled = ParameterDeclarationCompiler.Compile(ParameterDeclarationParser.Parse(stream));

        var beta = compiled.Presentation.Fields.Single(field => field.FieldId == "Beta");
        Assert.Equal("Alpha", beta.Layout!.VisibleWhen!.FieldId);
        Assert.Equal(new object[] { true }, Assert.IsType<object[]>(beta.Layout.VisibleWhen.Value));
        var gate = Assert.Single(compiled.VisibilityGates["Beta"]);
        Assert.Equal("Mode", gate.FieldId);
        Assert.Equal(new object[] { "1" }, Assert.IsType<object[]>(gate.Value));
    }
}
