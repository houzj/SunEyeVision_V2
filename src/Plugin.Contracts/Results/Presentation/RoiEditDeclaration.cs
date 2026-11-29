namespace SunEyeVision.Plugin.Contracts;

/// <summary>ROI 编辑组声明：组身份、标题、是否屏蔽组、容量与空集合覆盖语义。</summary>
public sealed class RoiEditGroupDeclaration
{
    public RoiEditGroupDeclaration(string Group,string Title,bool IsMask,int MaximumCount,string EmptyCoverage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Group);
        ArgumentException.ThrowIfNullOrWhiteSpace(Title);
        ArgumentException.ThrowIfNullOrWhiteSpace(EmptyCoverage);
        if(MaximumCount<=0)throw new ArgumentOutOfRangeException(nameof(MaximumCount));
        this.Group=Group;this.Title=Title;this.IsMask=IsMask;this.MaximumCount=MaximumCount;this.EmptyCoverage=EmptyCoverage;
    }
    public string Group {get;}
    public string Title {get;}
    public bool IsMask {get;}
    public int MaximumCount {get;}
    public string EmptyCoverage {get;}
}

/// <summary>掩膜继承声明：模式字段、来源字段与继承上限。</summary>
public sealed class RoiMaskInheritanceDeclaration
{
    public RoiMaskInheritanceDeclaration(string ModeFieldId,string SourceFieldId,int MaximumInherited)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ModeFieldId);
        ArgumentException.ThrowIfNullOrWhiteSpace(SourceFieldId);
        if(MaximumInherited<=0)throw new ArgumentOutOfRangeException(nameof(MaximumInherited));
        this.ModeFieldId=ModeFieldId;this.SourceFieldId=SourceFieldId;this.MaximumInherited=MaximumInherited;
    }
    public string ModeFieldId {get;}
    public string SourceFieldId {get;}
    public int MaximumInherited {get;}
}

/// <summary>
/// 参数页继承方式的一档：<c>Slot</c> 是原厂四档的固定序号
/// （0 按矩形区域、1 按矩形参数、2 按圆形区域、3 按圆形参数），
/// <c>LabelKey</c> 是该档在原厂语言资源里的键。
/// </summary>
public sealed class RoiInheritOptionDeclaration
{
    public RoiInheritOptionDeclaration(int Slot, string LabelKey)
    {
        if (Slot is < 0 or > 3) throw new ArgumentOutOfRangeException(nameof(Slot));
        ArgumentException.ThrowIfNullOrWhiteSpace(LabelKey);
        this.Slot = Slot;
        this.LabelKey = LabelKey;
    }
    public int Slot { get; }
    public string LabelKey { get; }
}

/// <summary>
/// 工具 ROI 编辑声明。对应原厂参数树 ROISelecter 的常驻声明：结果视图与参数页
/// 使用同一份声明构造 ROI 文档读写与会话，工具只给字段身份与组元数据。
/// </summary>
public sealed class RoiEditDeclaration
{
    public RoiEditDeclaration(string DocumentFieldId,string ImageFieldId,IReadOnlyList<RoiEditGroupDeclaration> Groups,
        RoiInheritanceSpec? Inheritance=null,RoiMaskInheritanceDeclaration? MaskInheritance=null,IReadOnlyList<string>? ItemNames=null,
        // 原厂 ROISelecter 组内的区域类型单选、掩膜图像与输出掩膜开关：
        // 框架按这些身份在参数页建行，工具不再自己拼控件规格。
        string? AreaTypeFieldId=null,string? MaskImageFieldId=null,string? OutputMaskFieldId=null,
        // 组内挂接位置：原厂 ROI 控件排在 AssistGroup（位置修正）之前。
        // 平台据此把组装结果放进参数页，工具不再写挂接回调。
        string? AttachAnchorFieldId=null,bool AttachBefore=true,
        // 区域类型行的原厂标题键：平台按语言资源解析，工具不再写文案。
        string? AreaTypeLabelKey=null,
        // 与 ROI 声明重复、不应再由参数页呈现的行。
        IReadOnlyList<string>? SuppressedFieldIds=null,
        // ROISelecter 节点身份、AssistGroup 开关、原厂 ROISelection 与 ROIAreaType 选项。
        string? RoiTypeFieldId=null,string? PositionCorrectionFieldId=null,
        IReadOnlyList<string>? RoiShapes=null,
        IReadOnlyList<ParameterDeclarations.DeclaredIntegerChoice>? AreaTypeChoices=null,
        bool ShowAreaType=true,bool ShowMaskImage=true,bool ShowOutputMask=true,
        bool ShowMaskGroup=true,bool ShowAnnulusSource=true,
        RoiAssistDeclaration? Assist=null,
        // 参数页呈现的继承档位（原厂 InheritWayGroup / InheritWayGroup2 / InheritWayGroup3
        // 各是同一个四档模型的不同子集）；为空表示四档全出。
        IReadOnlyList<RoiInheritOptionDeclaration>? InheritOptions=null,
        // 原厂 ROISelecter 的 FullScreenEnable：是否在形状行提供「整图」按钮
        // （圆查找 True、直线查找 False，取证文档 13.2/13.3）。
        bool FullScreenEnable=true,
        // 原厂参数行的 ROIBindingPath=CaliperNum：卡尺数量只有几何一份真值，
        // 该字段只是它的双向编辑口（Integer_CircleFind.cs:14-27、ROISelecter.cs:248-262）。
        string? CaliperCountFieldId=null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(DocumentFieldId);
        ArgumentException.ThrowIfNullOrWhiteSpace(ImageFieldId);
        ArgumentNullException.ThrowIfNull(Groups);
        if(Groups.Count==0)throw new ArgumentException("ROI 编辑至少需要一个组。",nameof(Groups));
        if(Groups.Select(group=>group.Group).Distinct(StringComparer.Ordinal).Count()!=Groups.Count)
            throw new ArgumentException("ROI 编辑组身份重复。",nameof(Groups));
        this.DocumentFieldId=DocumentFieldId;
        this.ImageFieldId=ImageFieldId;
        this.Groups=Array.AsReadOnly(Groups.ToArray());
        this.Inheritance=Inheritance;
        this.MaskInheritance=MaskInheritance;
        this.ItemNames=Array.AsReadOnly((ItemNames??this.Groups.Select(group=>group.Title)).ToArray());
        this.AreaTypeFieldId=Optional(AreaTypeFieldId,nameof(AreaTypeFieldId));
        this.MaskImageFieldId=Optional(MaskImageFieldId,nameof(MaskImageFieldId));
        this.OutputMaskFieldId=Optional(OutputMaskFieldId,nameof(OutputMaskFieldId));
        this.AttachAnchorFieldId=Optional(AttachAnchorFieldId,nameof(AttachAnchorFieldId));
        this.AreaTypeLabelKey=Optional(AreaTypeLabelKey,nameof(AreaTypeLabelKey));
        this.AttachBefore=AttachBefore;
        this.SuppressedFieldIds=Array.AsReadOnly((SuppressedFieldIds??Array.Empty<string>()).ToArray());
        this.RoiTypeFieldId=Optional(RoiTypeFieldId,nameof(RoiTypeFieldId));
        this.PositionCorrectionFieldId=Optional(PositionCorrectionFieldId,nameof(PositionCorrectionFieldId));
        this.RoiShapes=Array.AsReadOnly((RoiShapes??Array.Empty<string>()).ToArray());
        this.AreaTypeChoices=Array.AsReadOnly((AreaTypeChoices??Array.Empty<ParameterDeclarations.DeclaredIntegerChoice>()).ToArray());
        this.ShowAreaType=ShowAreaType;this.ShowMaskImage=ShowMaskImage;this.ShowOutputMask=ShowOutputMask;
        this.ShowMaskGroup=ShowMaskGroup;this.ShowAnnulusSource=ShowAnnulusSource;
        this.Assist=Assist;
        var options=(InheritOptions??Array.Empty<RoiInheritOptionDeclaration>()).ToArray();
        if(options.Length!=0)
        {
            if(options.Select(option=>option.Slot).Distinct().Count()!=options.Length)
                throw new ArgumentException("ROI 继承档位重复。",nameof(InheritOptions));
            if(options.Length==1)
                throw new ArgumentException("ROI 继承档位至少要两档，否则页面上没有可选方式。",nameof(InheritOptions));
        }
        this.InheritOptions=Array.AsReadOnly(options);
        this.FullScreenEnable=FullScreenEnable;
        this.CaliperCountFieldId=Optional(CaliperCountFieldId,nameof(CaliperCountFieldId));
    }
    private static string? Optional(string? fieldId,string name)
        =>string.IsNullOrWhiteSpace(fieldId)?null
            :fieldId.Trim().Length==fieldId.Length?fieldId
            :throw new ArgumentException("ROI 字段身份不能带首尾空白。",name);

    public string DocumentFieldId {get;}
    public string ImageFieldId {get;}
    public IReadOnlyList<RoiEditGroupDeclaration> Groups {get;}
    /// <summary>形状继承声明；工具使用自有继承实现时为空。</summary>
    public RoiInheritanceSpec? Inheritance {get;}
    public RoiMaskInheritanceDeclaration? MaskInheritance {get;}
    public IReadOnlyList<string> ItemNames {get;}
    /// <summary>组内区域类型单选字段（原厂 ROIAreaType）；为空表示该工具没有这一行。</summary>
    public string? AreaTypeFieldId {get;}
    /// <summary>组内掩膜图像字段（原厂 MaskImage）。</summary>
    public string? MaskImageFieldId {get;}
    /// <summary>组内输出掩膜开关（原厂 OutputMaskImage）。</summary>
    public string? OutputMaskFieldId {get;}
    /// <summary>区域类型行的标题键（原厂 ROIAreaType 的 DisplayName），由平台解析语言资源。</summary>
    public string? AreaTypeLabelKey {get;}
    /// <summary>组内挂接锚点字段（原厂 AssistGroup 的位置修正行）。</summary>
    public string? AttachAnchorFieldId {get;}
    /// <summary>true 表示 ROI 控件插在锚点之前，与原厂 ROI 组位于位置修正之上一致。</summary>
    public bool AttachBefore {get;}
    /// <summary>与 ROI 声明重复、参数页不再呈现的字段。</summary>
    public IReadOnlyList<string> SuppressedFieldIds {get;}
    public string? RoiTypeFieldId {get;}
    public string? PositionCorrectionFieldId {get;}
    public IReadOnlyList<string> RoiShapes {get;}
    public IReadOnlyList<ParameterDeclarations.DeclaredIntegerChoice> AreaTypeChoices {get;}
    public bool ShowAreaType {get;}
    public bool ShowMaskImage {get;}
    public bool ShowOutputMask {get;}
    public bool ShowMaskGroup {get;}
    public bool ShowAnnulusSource {get;}
    /// <summary>原厂 AssistGroup 字段身份；为空表示该工具没有位置修正行。</summary>
    public RoiAssistDeclaration? Assist {get;}
    /// <summary>参数页呈现的继承档位，按页面显示顺序；为空表示原厂四档全出。</summary>
    public IReadOnlyList<RoiInheritOptionDeclaration> InheritOptions {get;}
    /// <summary>原厂 ROISelecter 的 FullScreenEnable：false 时形状行不提供「整图」按钮。</summary>
    public bool FullScreenEnable {get;}
    /// <summary>卡尺数量的参数行字段身份（原厂 ROIBindingPath=CaliperNum）；为空表示该工具无卡尺数量行。</summary>
    public string? CaliperCountFieldId {get;}
    /// <summary>字段是否由该 ROI 声明独占写入（文档字段、模式与继承来源字段）。</summary>
    public bool IsRoiField(string fieldId)
    {
        if (string.IsNullOrWhiteSpace(fieldId)) return false;
        if (fieldId == DocumentFieldId || fieldId == Inheritance.ModeFieldId) return true;
        if (MaskInheritance is {} mask && (fieldId == mask.ModeFieldId || fieldId == mask.SourceFieldId)) return true;
        foreach (var family in Inheritance.Families)
        {
            if (fieldId == family.SourceFieldId) return true;
            foreach (var member in family.Members)
                if (fieldId == RoiInheritanceMaterializer.LeafId(family, member)) return true;
        }
        return false;
    }
}
