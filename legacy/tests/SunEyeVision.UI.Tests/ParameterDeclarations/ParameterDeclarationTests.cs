using SunEyeVision.Plugin.Contracts.ParameterDeclarations;
using Xunit;

namespace SunEyeVision.UI.Tests.ParameterDeclarations;

/// <summary>
/// 参数页声明解析与公共组展开的框架级验证（S1）。
/// 夹具来源：原厂 4.4.0 参数页/参数/显示三份声明与公共组定义，文件名已中性化，
/// 内容逐字保留（含 0x 十六进制字面量）。解析层只读形状，不解释数值语义。
/// </summary>
[Trait("Scope", "Framework")]
public sealed class ParameterDeclarationTests
{
    // 注意：合并运行时 AppContext.BaseDirectory 会指向产品 Release 目录，
    // 夹具必须按测试程序集位置定位，不能依赖进程基础目录。
    private static string Asset(string name)
        => System.IO.Path.Combine(
            System.IO.Path.GetDirectoryName(typeof(ParameterDeclarationTests).Assembly.Location)!,
            "ParameterDeclarations", "Assets", name);

    private static ParameterDeclarationFile LoadBlob()
        => ParameterDeclarationParser.ParseFile(Asset("blob-analysis.parameter-tab.xml"));

    private static IReadOnlyDictionary<string, IReadOnlyList<ParameterDeclarationElement>> LoadGroups()
        => ParameterDeclarationParser.ParseGroupsFile(Asset("shared-groups.xml"));

    [Fact]
    public void Declaration_keeps_three_tabs_in_declared_order()
    {
        var file = LoadBlob();

        Assert.Equal(
            new[] { "Tab_Basic Params", "Tab_Run Params", "ResultShow" },
            file.Tabs.Select(tab => tab.Name));
        Assert.Equal(new[] { "ImageSourceGroup" }, file.Tabs[0].Categories.Select(category => category.Name).Take(1));
    }

    [Fact]
    public void Declaration_models_every_element_kind_used_by_the_tool()
    {
        var elements = LoadBlob().Tabs
            .SelectMany(tab => tab.Categories)
            .SelectMany(category => ParameterGroupLibrary.Flatten(category.Elements))
            .ToArray();

        Assert.Equal(96, elements.Length);
        Assert.Empty(elements.OfType<UnmodelledDeclarationElement>());
        Assert.Equal(31, elements.OfType<BooleanDeclarationElement>().Count());
        Assert.Equal(27, elements.OfType<RangeDeclarationElement>().Count());
        Assert.Equal(12, elements.OfType<NumberDeclarationElement>().Count(element => element.NumericKind == "Integer"));
        Assert.Equal(9, elements.OfType<ImageViewDeclarationElement>().Count());
        Assert.Equal(8, elements.OfType<GroupReferenceElement>().Count());
        Assert.Equal(6, elements.OfType<EnumerationDeclarationElement>().Count());
        Assert.Equal(2, elements.OfType<ExpandDeclarationElement>().Count());
        Assert.Single(elements.OfType<SelectorDeclarationElement>());
    }

    [Fact]
    public void Run_parameters_keep_declared_defaults_and_choices()
    {
        var run = LoadBlob().Tabs.Single(tab => tab.Name == "Tab_Run Params");
        var category = Assert.Single(run.Categories);

        Assert.Equal("Tab_Run Params", category.Name);
        Assert.True(category.CanTriggerRun);

        var threshold = Assert.IsType<EnumerationDeclarationElement>(category.Elements[0]);
        Assert.Equal("ThresholdType", threshold.Name);
        Assert.Equal("0x2", threshold.DefaultValue);
        Assert.Equal(6, threshold.Entries.Count);
        // 原件取值字面量混用十六进制与十进制，解析层原样保留，不在读取期归一。
        Assert.Equal(
            new[] { "BinaryImage", "SingleThreshold", "DoubleThreshold", "AutoThreshold", "FixedSoftThreshold", "RelativeSoftThreshold" },
            threshold.Entries.Select(entry => entry.Name));
    }

    [Fact]
    public void Trigger_rules_keep_conditions_and_targets()
    {
        var elements = LoadBlob().Tabs.SelectMany(tab => tab.Categories)
            .SelectMany(category => ParameterGroupLibrary.Flatten(category.Elements));
        var threshold = elements.OfType<EnumerationDeclarationElement>().Single(element => element.Name == "ThresholdType");

        Assert.Equal(6, threshold.Triggers.Rules.Count);
        var doubleThreshold = Assert.Single(threshold.Triggers.Rules,
            rule => rule.Conditions.Count == 1 && rule.Conditions[0].Value == "0x2");

        Assert.Equal("CurValue", doubleThreshold.Conditions[0].Property);
        Assert.Contains(doubleThreshold.Setters,
            setter => setter.TargetName == "Polarity" && setter.OperationName == "VisibleOperation");
        Assert.Contains(doubleThreshold.Setters,
            setter => setter.TargetName == "LowThreshold" && setter.OperationName == "VisibleOperation");
    }

    [Fact]
    public void Range_container_keeps_its_bounds_and_slot_index()
    {
        var range = LoadBlob().Tabs
            .SelectMany(tab => tab.Categories)
            .SelectMany(category => ParameterGroupLibrary.Flatten(category.Elements))
            .OfType<RangeDeclarationElement>()
            .Single(element => element.Name == "RangArea");

        Assert.Equal("IntegerBettween", range.RangeKind);
        Assert.Equal(2, range.Bounds.Count);
        Assert.Equal(new[] { "MinArea", "MaxArea" }, range.Bounds.Select(bound => bound.Name));
        // 槽位索引只作追溯，原样保留，不参与运行时（决策 3）。
        Assert.Equal(new[] { "0x060C", "0x060D" }, range.Bounds.Select(bound => bound.AlgorithmIndex));
    }

    [Fact]
    public void Shared_group_definitions_are_parsed_by_name()
    {
        var groups = LoadGroups();

        Assert.Equal(34, groups.Count);
        Assert.Contains("RoiSelectGroup", groups.Keys);
        Assert.Contains("AssistGroup", groups.Keys);
        Assert.Contains(groups["AssistGroup"], element => element.Name == "Assist0");
    }

    [Fact]
    public void Group_links_expand_into_the_host_page()
    {
        var expanded = ParameterGroupLibrary.Expand(LoadBlob(), LoadGroups());
        var basic = expanded.Tabs.Single(tab => tab.Name == "Tab_Basic Params");
        var elements = basic.Categories.SelectMany(category => ParameterGroupLibrary.Flatten(category.Elements)).ToArray();

        Assert.DoesNotContain(elements, element => element is GroupReferenceElement);
        Assert.Contains(elements, element => element.Name == "RoiSelect");
        Assert.Contains(elements, element => element.Name == "InheritWay");
        Assert.Contains(elements, element => element.Name == "Assist0");
    }

    [Fact]
    public void Common_declaration_keeps_all_four_action_collections_and_setter_fields()
    {
        const string declaration = """
            <AlgorithmTabRoot>
              <Tabs>
                <Tab Name="P">
                  <Categorys>
                    <Category Name="C">
                      <Items>
                        <Integer Name="Value">
                          <SubscribeVisible>False</SubscribeVisible>
                          <StayName>保持名</StayName>
                          <GroupRunParamEnable>False</GroupRunParamEnable>
                          <Initers>
                            <Setter><TargetName>A</TargetName><OperationName>Init</OperationName></Setter>
                          </Initers>
                          <ExternIniters>
                            <Setter><TargetName>B</TargetName><OperationName>ExternInit</OperationName></Setter>
                          </ExternIniters>
                          <DeIniters>
                            <Setter><TargetName>C</TargetName><OperationName>DeInit</OperationName></Setter>
                          </DeIniters>
                          <Triggers>
                            <Trigger>
                              <Property>CurValue</Property>
                              <Value>1</Value>
                              <Setters>
                                <Setter>
                                  <TargetName>D</TargetName>
                                  <OperationName>SetProperty</OperationName>
                                  <PropertyName>Text</PropertyName>
                                  <Value>abc</Value>
                                </Setter>
                              </Setters>
                            </Trigger>
                          </Triggers>
                        </Integer>
                      </Items>
                    </Category>
                  </Categorys>
                </Tab>
              </Tabs>
            </AlgorithmTabRoot>
            """;
        using var stream = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(declaration));
        var file = ParameterDeclarationParser.Parse(stream);
        var item = Assert.IsType<NumberDeclarationElement>(
            file.Tabs.Single().Categories.Single().Elements.Single());

        Assert.False(item.SubscribeVisible);
        Assert.Equal("保持名", item.StayName);
        Assert.False(item.GroupRunParamEnable);
        Assert.Single(item.Triggers.Initers);
        Assert.Single(item.Triggers.ExternIniters);
        Assert.Single(item.Triggers.DeIniters);
        var setter = item.Triggers.Rules.Single().Setters.Single();
        Assert.Equal("Text", setter.PropertyName);
        Assert.Equal("abc", setter.Value);
    }

    [Fact]
    public void Bottom_commands_expand_into_named_items_with_their_action()
    {
        var expanded = ParameterGroupLibrary.Expand(LoadBlob(), LoadGroups());
        var commands = expanded.Bottom.Commands.OfType<CommandDeclarationElement>().ToArray();

        Assert.Contains(commands, item => item.Name == "Execute" && item.OperationParameters == "SelfExcuteModule");
        Assert.Contains(commands, item => item.Name == "ContinuousExecute" && item.OperationParameters == "ContinuousSelfExcuteModule");
        Assert.Contains(commands, item => item.Name == "StopExecute" && item.OperationParameters == "StopSelfExcuteModule");
        // 无 Name 的确认命令用动作参数构成身份，不静默丢弃。
        Assert.Contains(commands, item =>
            item.OperationParameters == "CloseParamsTabControl" && item.Name.StartsWith("@BottomCommand", StringComparison.Ordinal));
        // 命令自身也是参数项：停流命令初始隐藏。
        Assert.Contains(commands, item => item.Name == "StopExecute" && !item.CustomVisible);
        Assert.Empty(expanded.Bottom.Commands.OfType<GroupReferenceElement>());
    }

    [Fact]
    public void Shape_selector_keeps_module_switches_display_options_and_avoid_mode()
    {
        const string declaration = """
            <AlgorithmTabRoot>
              <Tabs><Tab Name="P"><Categorys><Category Name="C"><Items>
                <ROISelecter Name="RoiType">
                  <SelectType>Avoid</SelectType>
                  <RoiMaxNum>4</RoiMaxNum>
                  <ROISelection>Box Polygon</ROISelection>
                  <Box_ModuleEnable>True</Box_ModuleEnable>
                  <Polygon_ModuleEnable>False</Polygon_ModuleEnable>
                  <IsCurROI>False</IsCurROI>
                  <IsDisplaySeq>True</IsDisplaySeq>
                  <IsShowCaliperParam>False</IsShowCaliperParam>
                  <IsDisplayLabel>True</IsDisplayLabel>
                  <DisplayLabel>标签</DisplayLabel>
                </ROISelecter>
              </Items></Category></Categorys></Tab></Tabs>
            </AlgorithmTabRoot>
            """;
        using var stream = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(declaration));
        var selector = Assert.IsType<SelectorDeclarationElement>(
            ParameterDeclarationParser.Parse(stream).Tabs.Single().Categories.Single().Elements.Single());

        Assert.Equal("4", selector.RoiMaxNum);
        Assert.True(selector.IsAvoid);
        Assert.True(selector.ShapeModuleEnable["Box_ModuleEnable"]);
        Assert.False(selector.ShapeModuleEnable["Polygon_ModuleEnable"]);
        Assert.Equal(2, selector.ShapeModuleEnable.Count);
        Assert.False(selector.IsCurRoi);
        Assert.True(selector.IsDisplaySeq);
        Assert.False(selector.IsShowCaliperParam);
        Assert.True(selector.IsDisplayLabel);
        Assert.Equal("标签", selector.DisplayLabel);
    }

    [Fact]
    public void Image_view_rows_default_to_pan_visible_and_keep_the_bridge_object()
    {
        const string declaration = """
            <AlgorithmTabRoot>
              <Tabs>
                <Tab Name="P">
                  <Categorys>
                    <Category Name="C">
                      <Items>
                        <ImageViewConfig Name="BlobFiled">
                          <DisplayName>Blob</DisplayName>
                          <BrigdgeSetter>
                            <OperationName>GetDisplayObjectOperation</OperationName>
                            <OperationParams>Blob</OperationParams>
                          </BrigdgeSetter>
                        </ImageViewConfig>
                      </Items>
                    </Category>
                  </Categorys>
                </Tab>
              </Tabs>
            </AlgorithmTabRoot>
            """;
        using var stream = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(declaration));
        var item = Assert.IsType<ImageViewDeclarationElement>(
            ParameterDeclarationParser.Parse(stream).Tabs.Single().Categories.Single().Elements.Single());

        // 原厂 ImageViewConfig.PanVisible 缺省为 true（ParamTab/ImageViewConfig.cs）。
        Assert.True(item.PanVisible);
        Assert.Equal("Blob", item.BoundDisplayObject);
    }

    [Fact]
    public void Display_name_keys_resolve_to_text_and_never_fall_back_to_empty()
    {
        const string resource = """
            <ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                                xmlns:sys="clr-namespace:System;assembly=System.Runtime"
                                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
              <sys:String x:Key="RunParam_Threshold Mode">阈值模式</sys:String>
              <sys:String x:Key="RunParam_Both">任意极性</sys:String>
            </ResourceDictionary>
            """;
        using var stream = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(resource));
        var localization = ParameterLocalization.Parse(stream);

        Assert.Equal("阈值模式", localization.Resolve("RunParam_Threshold Mode"));
        // 未命中的键原样返回，不返回空串。
        Assert.Equal("Unknown_Key", localization.Resolve("Unknown_Key"));
        Assert.Equal("默认", localization.Resolve(null, "默认"));
    }

    [Fact]
    public void Leaf_control_names_are_the_parameter_keys_while_containers_are_not()
    {
        var defaults = ParameterDeclarationParser.ParseParameterDefaultsFile(Asset("blob-analysis.parameters.xml"));
        var elements = LoadBlob().Tabs
            .SelectMany(tab => tab.Categories)
            .SelectMany(category => ParameterGroupLibrary.Flatten(category.Elements))
            .OfType<RangeDeclarationElement>()
            .Single(element => element.Name == "RangArea");

        // 决策 3 的判据：叶子控件名是参数键，区间容器名只是界面分组。
        Assert.Contains("MinArea", defaults.Keys);
        Assert.Contains("MaxArea", defaults.Keys);
        Assert.DoesNotContain("RangArea", defaults.Keys);
        Assert.All(elements.Bounds, bound => Assert.Contains(bound.Name, defaults.Keys));
    }
}
