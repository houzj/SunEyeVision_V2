namespace SunEyeVision.Plugin.Contracts.Results.Presentation;

/// <summary>Presentation-only fields: persisted with the tool, never invocation inputs or algorithm parameters.</summary>
public interface IToolDisplaySettingsProvider
{
    ToolSchema DisplaySettingsSchema { get; }
    InputValues CreateDisplaySettings();
}

public interface IToolResultDisplayProvider : IToolDisplaySettingsProvider
{
    /// <summary>
    /// 行式显示合同。为空表示该工具没有行显示（原厂该工具没有 datalist/落点几何），
    /// 其结果仍可通过外观槽位与 <see cref="IToolResultGeometryOutput"/> 的几何组绘制。
    /// </summary>
    ResultDisplayDescriptor? ResultDisplay { get; }
    ResultDisplayAppearance CaptureResultDisplay(FieldSettings displayFields);
}

public sealed record ResultDisplayColor(byte Red,byte Green,byte Blue,byte Alpha=255);
public sealed record ResultGraphicAppearance(bool Visible,ResultDisplayColor Ok,ResultDisplayColor Ng,double Opacity,double Width,
    ResultDisplayColor? Fill=null,bool? FixedJudgment=null,bool ShowMeasurements=false,string? PointLabel=null,
    // 原件 Display.xml 的 <c>highLightEnable</c>：为假的对象不参与结果行选中高亮。
    bool HighLightEnabled=true);
/// <summary>
/// 轮廓点外观。对应原件 Display.xml 的 <c>&lt;Object Type="outlinepoint"&gt;</c>：
/// okcolor / ngcolor / opacity / linewidth（如 ContourMatch 的 #66ff00 / #ff0000 / 1 / 2）。
/// </summary>
public sealed record ResultOutlineAppearance(bool Visible,ResultDisplayColor Ok,ResultDisplayColor Ng,
    double Opacity=1,double Width=2);
public sealed record ResultTextAppearance(bool Visible,string Content,ResultDisplayColor Ok,ResultDisplayColor Ng,
    double FontSize,double Opacity,double X,double Y,DisplayExpressionSetting? Expression=null,ParameterSetting? PositionX=null,ParameterSetting? PositionY=null);
/// <summary>Pure immutable appearance. Its host revision is independent of invocation/run identity.</summary>
public sealed record ResultDisplayAppearance(ResultGraphicAppearance Graphic,ResultTextAppearance Text,
    ResultGraphicAppearance? Inspection=null,ResultGraphicAppearance? Mask=null,ResultGraphicAppearance? Annulus=null,ResultOutlineAppearance? Outline=null,
    ResultGraphicAppearance? InnerRectangle=null,ResultGraphicAppearance? ReferencePoint=null,ResultGraphicAppearance? RunPoint=null,
    ResultGraphicAppearance? Centroids=null,
    // 卡尺框与卡尺框检测区（原厂 CaliperBox / DetectCaliperBox）：圆查找与直线查找的
    // 结果显示各自一行，样式为 rect（ok #0000ff / ng #ff0000 / 线宽 2）。
    ResultGraphicAppearance? CaliperBox=null,ResultGraphicAppearance? DetectCaliperBox=null,
    // 贯穿线（原厂 Through Line，IMVSLineFindModuDisplay.xml:34）：与「线结果」平级的独立显示项，
    // 端点复用同一对 LineStartPoint/LineEndPoint，靠 IsThroughLine（:48）延长到图像边界，
    // 默认 IsDisplay=false（闭眼）。颜色/线宽/显隐各自独立，因此必须单独占一个槽位。
    ResultGraphicAppearance? ThroughLine=null);

/// <summary>Only declared same-row output paths. Does not own values, resources, callbacks or a renderer.</summary>
public sealed class ResultDisplayDescriptor
{
    public ResultDisplayDescriptor(ResultFieldPath rows,ResultFieldPath identity,ResultFieldPath rectangle,
        ResultFieldPath geometrySource,ResultFieldPath textValue,ResultFieldPath passed,
        ResultFieldPath? innerRectangle=null,ResultDisplayColor? selectedRectangleColor=null,ResultFieldPath? centroid=null,
        // 主图形（原厂 ResultShow 第一行）不总是矩形：圆查找是 circle（IMVSCircleFindModuDisplay.xml:18）、
        // 直线查找是 line。声明了对应几何成员时按该形状绘制，否则仍按 rectangle 四件套。
        ResultFieldPath? circle=null,ResultFieldPath? line=null)
    {Rows=rows;Identity=identity;Rectangle=rectangle;GeometrySource=geometrySource;TextValue=textValue;Passed=passed;InnerRectangle=innerRectangle;SelectedRectangleColor=selectedRectangleColor;Centroid=centroid;Circle=circle;Line=line;}
    public ResultFieldPath Rows {get;}
    public ResultFieldPath Identity {get;}
    public ResultFieldPath Rectangle {get;}
    public ResultFieldPath GeometrySource {get;}
    public ResultFieldPath TextValue {get;}
    public ResultFieldPath Passed {get;}
    public ResultFieldPath? InnerRectangle {get;}
    public ResultDisplayColor? SelectedRectangleColor {get;}
    public ResultFieldPath? Centroid {get;}
    public ResultFieldPath? Circle {get;}
    public ResultFieldPath? Line {get;}
    public void Validate(ToolSchema schema)
    {
        var rows=Rows.Resolve(schema);
        if(rows.Shape!=ValueShape.Sequence||rows.Element?.Shape!=ValueShape.Record)throw new ArgumentException("Display rows require declared record results.");
        foreach(var path in new[]{Identity,Rectangle,GeometrySource,TextValue,Passed})
            if(!SameRow(path))
                throw new ArgumentException("Display paths must address members of the same declared rows.");
        bool SameRow(ResultFieldPath path) => path.PortId==Rows.PortId && path.MemberFieldPath.Count==Rows.MemberFieldPath.Count+1
            && path.MemberFieldPath.Take(Rows.MemberFieldPath.Count).SequenceEqual(Rows.MemberFieldPath);
        TypeRef Element(ResultFieldPath path)
        {var type=path.Resolve(schema);if(type.Shape!=ValueShape.Sequence)throw new ArgumentException("Display member lost its row cardinality.");return type.Element!;}
        if(Element(Identity)!=DataType.Integer||Element(Passed)!=DataType.Boolean||Element(TextValue)!=DataType.Number
            ||Element(GeometrySource)!=TypeRef.ResourceOf(ResourceKind.Region))throw new ArgumentException("Display identity, status, value or physical geometry source differs from its declaration.");
        var bounds=Element(Rectangle);
        if(bounds.Shape!=ValueShape.Record
            ||bounds.Fields.SingleOrDefault(port=>port.Id=="center")?.Type!=FixtureDeclarations.Point
            ||new[]{"width","height","angle-degrees"}.Any(id=>bounds.Fields.SingleOrDefault(port=>port.Id==id)?.Type!=DataType.Number))
            throw new ArgumentException("Display rectangles require a declared center, width, height and angle in degrees.");
        if(InnerRectangle is {} rectangle && (!SameRow(rectangle) || Element(rectangle).Geometry != GeometryKind.OrientedRectangle))
            throw new ArgumentException("An inner rectangle requires rectangle geometry in the same declared row.");
        if(Centroid is {} centroid && (!SameRow(centroid) || Element(centroid).Geometry != GeometryKind.Point))
            throw new ArgumentException("A centroid requires point geometry in the same declared row.");
        if(Circle is {} circle && (!SameRow(circle) || Element(circle).Geometry != GeometryKind.Circle))
            throw new ArgumentException("A circle graphic requires circle geometry in the same declared row.");
        if(Line is {} line && (!SameRow(line) || Element(line).Geometry != GeometryKind.Line))
            throw new ArgumentException("A line graphic requires line geometry in the same declared row.");
        if(Circle is not null && Line is not null)
            throw new ArgumentException("A result row declares one graphic shape, not both circle and line.");
    }
}

/// <summary>Shared declaration composition only. Does not create defaults while loading or editing.</summary>
public static class ResultDisplayFields
{
    public static bool SameReferenceIdentity(OutputReference a,OutputReference b)=>new DisplayExpressionSetting("",new[]{new DisplayExpressionSlot("source",a)}).SameExpression(new("",new[]{new DisplayExpressionSlot("source",b)}));
    public static ToolSchema Schema(IToolDefinition definition)
        =>(definition as IToolDisplaySettingsProvider)?.DisplaySettingsSchema??new ToolSchema(Array.Empty<Port>(),Array.Empty<Port>());
    public static ToolSchema EditorSchema(IToolDefinition definition)
    {
        var algorithm=((IToolSettingsFields)definition).SettingsSchema;var display=Schema(definition);
        if(algorithm.Inputs.Concat(definition.Describe().Inputs).Any(port=>(port.EditModes&FieldEditModes.DisplayExpression)!=0))
            throw new ArgumentException("Display expressions cannot be declared as invocation inputs or algorithm settings.");
        if(display.Inputs.Any(port=>port.EditModes==FieldEditModes.None||(port.EditModes&~(FieldEditModes.Constant|FieldEditModes.Reference|FieldEditModes.DisplayExpression))!=0
            ||(port.EditModes&FieldEditModes.DisplayExpression)!=0&&port.Type!=DataType.Text)||display.Outputs.Count!=0
            ||display.Inputs.Select(port=>port.Id).Intersect(algorithm.Inputs.Concat(definition.Describe().Inputs).Select(port=>port.Id),StringComparer.Ordinal).Any())
            throw new ArgumentException("Display fields must have unique presentation-only identities.");
        // 合并契约时带上设置契约的外部端口：呈现行可能引用执行契约的端口（原厂 AlgorithmTab 引用 Algorithm 端口）。
        // ROI/位置修正分组声明同样要透传：它们是参数页的合法分组键（原厂 Category 与参数行同源），
        // 此前合并时丢弃，导致 DeclaredSettingsView 读 draft.Schema.RoiGroups 恒为空，
        // 工具按声明归组时抛「Unknown declared presentation group.」。
        // 显示行必须排在参数字段之后：DisplaySchema 自己的 Order 从 0 起，
        // 直接拼接会让「图像显示」抢到「结果判断」前面（原厂 ResultShow 是
        // 结果判断 → 图像显示 → 文本显示）。这里把显示行整体平移到参数最大序号之后。
        var algorithmFields=algorithm.Presentation?.Fields??Array.Empty<FieldPresentation>();
        var firstDisplayOrder=algorithmFields.Count==0?0:algorithmFields.Max(item=>item.Order)+1;
        var displayFields=(display.Presentation?.Fields??Array.Empty<FieldPresentation>())
            .Select((field,index)=>new FieldPresentation(field.FieldId,field.DisplayName,field.Group,firstDisplayOrder+index,field.Editor,
                field.ChoiceKeys,field.ChoiceLabels,field.DisplayType){Layout=field.Layout})
            .ToArray();
        return display.Inputs.Count==0?algorithm:new ToolSchema(algorithm.Inputs.Concat(display.Inputs),Array.Empty<Port>(),
            new ToolPresentation(algorithmFields.Concat(displayFields)),
            roiGroups: algorithm.RoiGroups, assistGroups: algorithm.AssistGroups,
            externalInputs: algorithm.ExternalInputs);
    }
    public static ResultDisplayAppearance? Capture(IToolDefinition definition,FieldSettings fields)
        =>definition is IToolResultDisplayProvider provider?provider.CaptureResultDisplay(fields.Select(provider.DisplaySettingsSchema.Inputs)):null;
}
