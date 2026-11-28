using SunEyeVision.Plugin.Contracts.Results.Presentation;

namespace SunEyeVision.Plugin.Contracts.Manifest;

/// <summary>结果形态：行表（一条记录多行）或属性列（若干标量/图像端口各占一行）。</summary>
public enum ToolResultShape
{
    /// <summary>行表：单个行序列输出，列引用行内成员。</summary>
    Rows,
    /// <summary>属性列：每个字段是独立输出端口，列直接引用端口（原厂 PropertyList）。</summary>
    PropertyList
}

/// <summary>结果行上的一个成员（对应原件结果行 record 的端口）。</summary>
public sealed record ToolResultField
{
    public ToolResultField(string id, string label, TypeRef type, bool required = true,
        bool nullable = false, NumericStorage? storage = null, bool showInResultPanel = true,
        IReadOnlyList<ToolResultField>? children = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        ArgumentNullException.ThrowIfNull(type);
        var childList = (children ?? Array.Empty<ToolResultField>()).ToArray();
        if (childList.Any(child => child is null))
            throw new ArgumentException($"结果字段 {id} 的子节点不能包含空项。", nameof(children));
        if (childList.Select(child => child.Id).Distinct(StringComparer.Ordinal).Count() != childList.Length)
            throw new ArgumentException($"结果字段 {id} 的子节点身份重复。", nameof(children));
        Id = id;
        Label = label;
        Type = type;
        Required = required;
        Nullable = nullable;
        Storage = storage;
        ShowInResultPanel = showInResultPanel;
        Children = Array.AsReadOnly(childList);
    }

    public string Id { get; }
    public string Label { get; }
    public TypeRef Type { get; }
    public bool Required { get; }
    /// <summary>端口可空（原厂结果端口 Nullable）。</summary>
    public bool Nullable { get; }
    /// <summary>数值存储精度（原厂 Int32/Float32）。</summary>
    public NumericStorage? Storage { get; }
    /// <summary>是否出现在结果树（原厂 OutputDisplayNode.DisplayInResultPanel）。</summary>
    public bool ShowInResultPanel { get; }
    /// <summary>记录型字段在结果树里的子节点标签；为空时按成员 Id 生成。</summary>
    public IReadOnlyList<ToolResultField> Children { get; }
}

/// <summary>结果表的一列；<see cref="FieldId"/> 必须指向同一份声明里的 <see cref="ToolResultField"/>。</summary>
public sealed record ToolResultColumn
{
    public ToolResultColumn(string fieldId, string label, int? decimalPlaces = null, string unit = "", string? key = null,
        // 原厂属性列表列可自带叠加几何与几何来源（都指向行内成员）。
        string? geometryMember = null, string? geometrySourceMember = null,
        // 嵌套成员路径（如 oriented-bounds.angle-degrees）；给定时优先于 fieldId 单段路径。
        IReadOnlyList<string>? memberPath = null,
        // 原厂显示对象属性 highLightEnable：为 false 时该列的几何不参与行选中高亮
        // （ModuleResultView.xaml.cs:1786-1796 只对可信的 rect 对象染色，ROI 等常声明 false）。
        bool highlight = true,
        // 原厂 ArrayMatch：列值不取行记录成员，而取**顶层数组端口**的第 i 项
        // （Display.xml 的 Colume 配 ArrayMatch="true"，行装配时按 DataList.Colume[j] 取，
        // 见 decompiled/.../ModuleDisplayDecorator.cs:1000）。
        string? arrayPortId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fieldId);
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        if (decimalPlaces is < 0 or > 15) throw new ArgumentOutOfRangeException(nameof(decimalPlaces));
        FieldId = fieldId;
        Label = label;
        DecimalPlaces = decimalPlaces;
        Unit = unit ?? string.Empty;
        // 列标识可与字段身份不同（原厂显示列 Key 与字段名分离）。
        Key = string.IsNullOrWhiteSpace(key) ? fieldId : key;
        GeometryMember = string.IsNullOrWhiteSpace(geometryMember) ? null : geometryMember;
        GeometrySourceMember = string.IsNullOrWhiteSpace(geometrySourceMember) ? null : geometrySourceMember;
        MemberPath = memberPath is { Count: > 0 } ? memberPath : null;
        Highlight = highlight;
        ArrayPortId = string.IsNullOrWhiteSpace(arrayPortId) ? null : arrayPortId;
    }

    public string FieldId { get; }
    public string Label { get; }
    public int? DecimalPlaces { get; }
    public string Unit { get; }
    public string Key { get; }
    /// <summary>原厂显示对象 highLightEnable：false 时该列几何不参与行选中高亮。</summary>
    public bool Highlight { get; }
    /// <summary>列自带叠加几何的行内成员名（原厂属性列表的 Geometry）。</summary>
    public string? GeometryMember { get; }
    /// <summary>列叠加几何的来源区域成员名（原厂属性列表的 GeometrySource）。</summary>
    public string? GeometrySourceMember { get; }
    /// <summary>列的嵌套成员路径；为 null 时按 fieldId 单段取值。</summary>
    public IReadOnlyList<string>? MemberPath { get; }
    /// <summary>列值取自该顶层数组端口的第 i 项（原厂 ArrayMatch）；为 null 时取行记录成员。</summary>
    public string? ArrayPortId { get; }
}

/// <summary>
/// 结果显示槽位：Descriptor 需要的行内路径全部用字段身份表达，
/// 编译器据此生成 <c>ResultFieldPath</c>，工具不再手写 Descriptor。
/// </summary>
public sealed record ToolResultSlots
{
    public ToolResultSlots(string identity, string rectangle, string geometrySource, string textValue, string passed,
        string? innerRectangle = null, string? centroid = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(identity, nameof(identity));
        ArgumentException.ThrowIfNullOrWhiteSpace(rectangle, nameof(rectangle));
        ArgumentException.ThrowIfNullOrWhiteSpace(geometrySource, nameof(geometrySource));
        ArgumentException.ThrowIfNullOrWhiteSpace(textValue, nameof(textValue));
        ArgumentException.ThrowIfNullOrWhiteSpace(passed, nameof(passed));
        Identity = identity;
        Rectangle = rectangle;
        GeometrySource = geometrySource;
        TextValue = textValue;
        Passed = passed;
        InnerRectangle = innerRectangle;
        Centroid = centroid;
    }

    public string Identity { get; }
    public string Rectangle { get; }
    public string GeometrySource { get; }
    public string TextValue { get; }
    public string Passed { get; }
    public string? InnerRectangle { get; }
    public string? Centroid { get; }
}

/// <summary>
/// 历史结果里的一条记录：对应原件 Display.xml 的 <c>&lt;Object Type="datarecord"&gt;</c>。
/// <para>
/// 原件在每次执行后按 <c>Content</c> 模板 + <c>Mapping</c> 通道列表生成文本
/// （<c>IMVSFrameMeanModuDisplay.xml:33-38</c>、<c>IMVSIntensityMeasureModuDisplay.xml:51-56</c>），
/// 由历史页签显示在“模块数据”列（<c>ModuleResultView.xaml:303-322</c>）；
/// 所有通道都取不到值时该行不出现（<c>Object.cs:1081-1087</c>、<c>ModuleDisplayDecorator.cs:793-800</c>）。
/// </para>
/// </summary>
public sealed record ToolResultRecord
{
    private static readonly System.Text.RegularExpressions.Regex Placeholder =
        new(@"\{([^{}]*)\}", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    public ToolResultRecord(string content, IEnumerable<string> mapping)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        var channels = (mapping ?? throw new ArgumentNullException(nameof(mapping))).ToArray();
        if (channels.Length == 0) throw new ArgumentException("历史记录至少需要一个映射通道。", nameof(mapping));
        if (channels.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("历史记录映射通道不能为空。", nameof(mapping));
        // 原件模板只用 {0}/{1} 序号占位；具名占位（原厂按数组展开时才用 {ID}）不在本批语义内，
        // 声明期直接拒绝，避免运行期静默输出未替换的原文。
        foreach (System.Text.RegularExpressions.Match match in Placeholder.Matches(content))
        {
            var index = match.Groups[1].Value;
            if (!int.TryParse(index, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var position)
                || position >= channels.Length)
                throw new ArgumentException($"历史记录模板占位 {{{index}}} 没有对应的映射通道。", nameof(content));
        }
        Content = content;
        Mapping = Array.AsReadOnly(channels);
    }

    /// <summary>原件 datarecord 的 <c>Content</c> 模板（<c>{0}</c> 按 <see cref="Mapping"/> 顺序取值）。</summary>
    public string Content { get; }
    /// <summary>原件 datarecord 的 <c>Mapping</c>：按顺序取值的已声明结果字段。</summary>
    public IReadOnlyList<string> Mapping { get; }
}

/// <summary>
/// 逐行历史记录：对应原件 datarecord 的 <c>ArrayMatch="true"</c>（每个实例一行）。
/// <para>
/// 原件每条记录按实例数组展开，模板里的 <c>{ID}</c> 是实例序号、<c>{i}</c> 按 <see cref="Members"/> 顺序取值
/// （<c>Object.cs:1051-1087</c>、<c>ModuleDisplayDecorator.cs:784-805</c>）。
/// 成员可以写记录内路径（<c>box/center/x</c>），因为原厂通道本身就是结果对象的成员。
/// </para>
/// </summary>
public sealed record ToolResultRowRecord
{
    private static readonly System.Text.RegularExpressions.Regex Placeholder =
        new(@"\{([^{}]*)\}", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    public ToolResultRowRecord(string content, string rowsPortId, IEnumerable<string> members)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(rowsPortId);
        var channels = (members ?? throw new ArgumentNullException(nameof(members))).ToArray();
        if (channels.Length == 0) throw new ArgumentException("逐行历史记录至少需要一个成员通道。", nameof(members));
        if (channels.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("逐行历史记录的成员通道不能为空。", nameof(members));
        foreach (System.Text.RegularExpressions.Match match in Placeholder.Matches(content))
        {
            var index = match.Groups[1].Value;
            if (index == "ID") continue;
            if (!int.TryParse(index, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var position)
                || position >= channels.Length)
                throw new ArgumentException($"逐行历史记录模板占位 {{{index}}} 没有对应的成员通道。", nameof(content));
        }
        Content = content;
        RowsPortId = rowsPortId;
        Members = Array.AsReadOnly(channels);
    }

    /// <summary>原件 datarecord 的 Content 模板；<c>{ID}</c> 为实例序号（从 1 起）。</summary>
    public string Content { get; }
    /// <summary>行序列输出端口。</summary>
    public string RowsPortId { get; }
    /// <summary>相对行记录的成员通道，按模板占位顺序取值；支持 <c>a/b</c> 形式的记录内路径。</summary>
    public IReadOnlyList<string> Members { get; }
}

/// <summary>
/// 图像对象：对应原件 Display.xml 的 <c>&lt;Object Type="image"&gt;</c> / <c>pixelinfoimage</c>。
/// <para>
/// 原件的结果工作区图像下拉由这些对象生成，条目名 = <c>模块名 + . + 本地化(对象名)</c>，
/// 且 <c>OutputMask</c> 排在末尾（<c>DisplayImageListDecorator.cs:240-283</c>、<c>:268</c>）。
/// 通道显示名（结果树用）与对象名是两份声明，不能互相顶替，故单独声明。
/// </para>
/// </summary>
public sealed record ToolResultImageObject
{
    public ToolResultImageObject(string portId, string objectName, bool isMask = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(portId);
        ArgumentException.ThrowIfNullOrWhiteSpace(objectName);
        PortId = portId;
        ObjectName = objectName;
        IsMask = isMask;
    }

    /// <summary>该图像对象映射的结果输出端口。</summary>
    public string PortId { get; }
    /// <summary>原件 Display.xml 的对象名（本地化后显示在下拉里）。</summary>
    public string ObjectName { get; }
    /// <summary>原件按对象名 <c>OutputMask</c> 识别掩膜并排到末尾。</summary>
    public bool IsMask { get; }
}

/// <summary>
/// 结果图表对象：对应原件 Display.xml 的 <c>&lt;Object Type="datachart"&gt;</c>。
/// <para>
/// 原件把图表与结果表分成两个显示对象（<c>IMVSIntensityMeasureModuDisplay.xml:57-67</c>：
/// <c>Result List</c> 是 datalist、<c>LumHistogram</c> 是 datachart），并由
/// <c>ModuleResultView.xaml.cs:1659-1685</c> 在两者同时存在时并排承载，
/// 只有 datachart 声明了 <c>Width</c> 特性才隐藏结果表。本声明保存同一份语义：
/// 图表源 = 某个已声明结果字段（原件 <c>VerticalAxis Mapping</c>），
/// <see cref="Width"/> = 原件 <c>Width</c> 特性，0 表示未声明。
/// </para>
/// </summary>
public sealed record ToolResultChart
{
    public ToolResultChart(string fieldId, string label, int width = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fieldId);
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        if (width < 0) throw new ArgumentOutOfRangeException(nameof(width));
        FieldId = fieldId;
        Label = label;
        Width = width;
    }

    /// <summary>图表源字段身份（原件 datachart 的 VerticalAxis 映射目标）。</summary>
    public string FieldId { get; }
    /// <summary>图表系列显示名（原件 datachart 的 Mapping 值，用于图例/类型下拉）。</summary>
    public string Label { get; }
    /// <summary>原件 datachart 的 Width 特性；大于 0 时图表占据结果区并隐藏结果表。</summary>
    public int Width { get; }
}

/// <summary>
/// 结果声明。对应原件结果行 + 结果表列 + 显示映射；不含算法与判定实现。
/// </summary>
public sealed record ToolResultDeclaration
{
    public ToolResultDeclaration(string? rowsPortId, IReadOnlyList<ToolResultField> fields,
        ToolResultSlots? slots = null, IReadOnlyList<ToolResultColumn>? columns = null,
        ResultProjectionKind kind = ResultProjectionKind.StandardTable, string? rendererKey = null,
        ResultDisplayColor? selectedRectangleColor = null, ToolResultShape shape = ToolResultShape.Rows,
        ToolResultChart? chart = null, IEnumerable<ToolResultRecord>? records = null,
        IEnumerable<ToolResultImageObject>? imageObjects = null, IEnumerable<ToolResultRowRecord>? rowRecords = null)
    {
        ArgumentNullException.ThrowIfNull(fields);
        if (fields.Count == 0) throw new ArgumentException("结果声明至少需要一个字段。", nameof(fields));
        if (fields.Any(field => field is null)) throw new ArgumentException("结果字段不能包含空项。", nameof(fields));
        var ids = fields.Select(field => field.Id).ToHashSet(StringComparer.Ordinal);
        if (ids.Count != fields.Count) throw new ArgumentException("结果字段身份重复。", nameof(fields));
        // 原厂 Output 段与 Display.xml 是两份独立声明：属性列结果同样可以带行显示合同
        // （端口 + 行槽位），用于 ImageViewConfig 引用某个行端口；二者必须成对出现。
        if (shape == ToolResultShape.Rows)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(rowsPortId);
            ArgumentNullException.ThrowIfNull(slots);
        }
        else if ((slots is null) != (rowsPortId is null))
            throw new ArgumentException("属性列的显示合同必须同时给出行端口与行槽位。", nameof(slots));
        // 属性列形态的行槽位指向**行端口**的成员，不在 Fields（=输出端口）里，
        // 其合法性由 ResultDisplayDescriptor.Validate 对 schema 解析后校验。
        if (shape == ToolResultShape.Rows && slots is not null)
            foreach (var slot in new[]
                     {
                         slots.Identity, slots.Rectangle, slots.GeometrySource, slots.TextValue, slots.Passed,
                         slots.InnerRectangle, slots.Centroid
                     })
                if (slot is not null && !ids.Contains(slot))
                    throw new ArgumentException($"结果槽位引用了未声明的字段：{slot}。", nameof(slots));
        var declaredColumns = (columns ?? Array.Empty<ToolResultColumn>()).ToArray();
        // 数组列（原厂 ArrayMatch）的 FieldId 只作列身份/几何来源，值来自顶层数组端口，
        // 因此不要求它是行字段；端口存在性与序列类型由 ToolSchema 按最终输出端口复核。
        if (declaredColumns.Any(column => column is null
            || column.ArrayPortId is null && !ids.Contains(column.FieldId)))
            throw new ArgumentException("结果列必须引用已声明的结果字段。", nameof(columns));
        // 列身份是 Key（默认等于字段名）：同一个记录字段可以按不同 memberPath 出多列
        // （原厂 Result List 的 MatchBoxCenterX / MatchBoxCenterY 都取自匹配框记录），
        // 因此唯一性判据不能用 FieldId。
        if (declaredColumns.Select(column => column.Key).Distinct(StringComparer.Ordinal).Count()
            != declaredColumns.Length)
            throw new ArgumentException("结果列身份重复。", nameof(columns));
        if (kind == ResultProjectionKind.Renderer && string.IsNullOrWhiteSpace(rendererKey))
            throw new ArgumentException("Renderer 投影必须声明渲染键。", nameof(rendererKey));
        if (chart is not null && !ids.Contains(chart.FieldId))
            throw new ArgumentException("结果图表必须引用已声明的结果字段。", nameof(chart));
        var declaredRecords = (records ?? Array.Empty<ToolResultRecord>()).ToArray();
        if (declaredRecords.Any(record => record is null))
            throw new ArgumentException("历史记录声明不能包含空项。", nameof(records));
        if (declaredRecords.Length != 0 && shape == ToolResultShape.PropertyList)
            foreach (var record in declaredRecords)
                foreach (var channel in record.Mapping)
                    if (!ids.Contains(channel))
                        throw new ArgumentException($"历史记录映射引用了未声明的结果字段：{channel}。", nameof(records));
        // 行表形态的通道取自附加输出端口（行内成员不是输出端口），由 ToolSchema 按最终输出端口复核。
        var declaredImages = (imageObjects ?? Array.Empty<ToolResultImageObject>()).ToArray();
        if (declaredImages.Any(item => item is null))
            throw new ArgumentException("图像对象声明不能包含空项。", nameof(imageObjects));
        if (declaredImages.Select(item => item.PortId).Distinct(StringComparer.Ordinal).Count() != declaredImages.Length)
            throw new ArgumentException("图像对象声明的端口身份重复。", nameof(imageObjects));
        if (declaredImages.Length != 0 && shape == ToolResultShape.PropertyList)
            foreach (var item in declaredImages)
                if (!ids.Contains(item.PortId))
                    throw new ArgumentException($"图像对象引用了未声明的结果字段：{item.PortId}。", nameof(imageObjects));
        var declaredRowRecords = (rowRecords ?? Array.Empty<ToolResultRowRecord>()).ToArray();
        if (declaredRowRecords.Any(item => item is null))
            throw new ArgumentException("逐行历史记录声明不能包含空项。", nameof(rowRecords));
        if (declaredRowRecords.Length != 0)
        {
            if (shape != ToolResultShape.Rows)
                throw new ArgumentException("逐行历史记录只适用于行表形态的结果。", nameof(rowRecords));
            foreach (var record in declaredRowRecords)
            {
                if (!string.Equals(record.RowsPortId, rowsPortId, StringComparison.Ordinal))
                    throw new ArgumentException($"逐行历史记录必须引用本声明的行端口：{rowsPortId}。", nameof(rowRecords));
                foreach (var member in record.Members)
                    if (!ids.Contains(member.Split('/')[0]))
                        throw new ArgumentException($"逐行历史记录引用了未声明的行成员：{member}。", nameof(rowRecords));
            }
        }
        RowsPortId = rowsPortId;
        Fields = Array.AsReadOnly(fields.ToArray());
        Slots = slots;
        Columns = Array.AsReadOnly(declaredColumns);
        Kind = kind;
        RendererKey = rendererKey;
        SelectedRectangleColor = selectedRectangleColor;
        Shape = shape;
        Chart = chart;
        Records = Array.AsReadOnly(declaredRecords);
        ImageObjects = Array.AsReadOnly(declaredImages);
        RowRecords = Array.AsReadOnly(declaredRowRecords);
    }

    /// <summary>行表形态的行端口身份；属性列形态为 null。</summary>
    public string? RowsPortId { get; }
    public IReadOnlyList<ToolResultField> Fields { get; }
    /// <summary>行槽位；属性列形态为 null。</summary>
    public ToolResultSlots? Slots { get; }
    public ToolResultShape Shape { get; }
    public IReadOnlyList<ToolResultColumn> Columns { get; }
    public ResultProjectionKind Kind { get; }
    public string? RendererKey { get; }
    /// <summary>原件 Display.xml 的 datachart 对象；为空表示该工具没有图表。</summary>
    public ToolResultChart? Chart { get; }
    /// <summary>原件 Display.xml 的 datarecord 对象：历史结果“模块数据”列的行文本。</summary>
    public IReadOnlyList<ToolResultRecord> Records { get; }
    /// <summary>原件 Display.xml 的 image/pixelinfoimage 对象：结果区图像下拉的条目名与顺序。</summary>
    public IReadOnlyList<ToolResultImageObject> ImageObjects { get; }
    /// <summary>原件 datarecord 的 ArrayMatch 对象：每个实例一行。</summary>
    public IReadOnlyList<ToolResultRowRecord> RowRecords { get; }
    /// <summary>选中匹配框颜色（原件 SelectedRectangleColor）；为空表示用系统默认。</summary>
    public ResultDisplayColor? SelectedRectangleColor { get; }
}
