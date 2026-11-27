namespace SunEyeVision.Plugin.Contracts.ParameterDeclarations;

/// <summary>
/// 参数页触发器引擎（按原厂源码语义实现）。
/// 依据：<c>ParamTab/NameValueItem.cs:652-690</c> 的 <c>TriggerBusiness</c> 是两阶段结算——
/// 先对所有命中规则 <c>ReOnTrigger</c>（回滚），再对所有命中规则 <c>OnTrigger</c>（应用），
/// 轮内按声明顺序；<c>Trigger.cs:90</c> 的 <c>CheckProperty</c> 只比对属性名；
/// <c>MultiTrigger.cs:102-160</c> 的 <c>LogicCondition</c> 空/and 为短路与、or 为短路或。
/// </summary>
/// <remarks>
/// 本阶段只实现可见性动作（<c>VisibleOperation</c>/<c>HiddenOperation</c>）——
/// 原厂这两类动作直接改 <c>TargetObj.CustomVisibleA</c> 并自记原值供 <c>ReOperate</c> 还原。
/// 其余动作（清空取值、属性赋值、执行方法、显示对象属性等）列入 <see cref="UnsupportedOperations"/>，
/// 记录但不静默执行。
/// </remarks>
public sealed class ParameterTriggerEngine
{
    private const string VisibleOperation = "VisibleOperation";
    private const string HiddenOperation = "HiddenOperation";

    private readonly IReadOnlyList<Rule> _rules;
    private readonly Dictionary<string, bool> _visible = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string?> _values = new(StringComparer.Ordinal);

    private ParameterTriggerEngine(IReadOnlyList<Rule> rules)
    {
        _rules = rules;
    }

    /// <summary>当前可见状态（按字段名）。</summary>
    public bool IsVisible(string fieldId)
        => _visible.TryGetValue(fieldId, out var visible) && visible;

    /// <summary>尚未实现、已记录的动作名（去重，按出现顺序）。</summary>
    public IReadOnlyList<string> UnsupportedOperations { get; private set; } = Array.Empty<string>();

    /// <summary>从一份已展开组引用的声明构建引擎；初始可见性取每个元素的 <c>CustomVisible</c>。</summary>
    public static ParameterTriggerEngine Create(ParameterDeclarationFile file)
    {
        ArgumentNullException.ThrowIfNull(file);

        var rules = new List<Rule>();
        var unsupported = new List<string>();
        var engine = new ParameterTriggerEngine(rules);

        foreach (var element in file.Tabs
                     .SelectMany(tab => tab.Categories)
                     .SelectMany(category => ParameterGroupLibrary.Flatten(category.Elements))
                     .Concat(file.Bottom.Commands))
        {
            engine._visible[element.Name] = element.CustomVisible;

            foreach (var rule in element.Triggers.Rules)
            {
                if (rule.Conditions.Count == 0)
                    throw new InvalidOperationException($"字段 {element.Name} 的触发规则没有条件。");

                var conditions = new List<Condition>();
                foreach (var condition in rule.Conditions)
                {
                    var parts = condition.Property.Split('.', 2);
                    // 原厂支持「名字.属性」的跨节点条件（MultiTrigger.GetNameValueItemByPropertyName）。
                    // 声明编译阶段不解析跨节点，直接报错，避免静默忽略一条条件。
                    if (parts.Length == 2)
                        throw new NotSupportedException(
                            $"字段 {element.Name} 的触发条件引用了其他节点（{condition.Property}），当前未实现跨节点求值。");
                    conditions.Add(new Condition(element.Name, condition.Property, condition.Value));
                }

                var actions = new List<ActionState>();
                foreach (var setter in rule.Setters)
                {
                    var isVisibility = string.Equals(setter.OperationName, VisibleOperation, StringComparison.Ordinal)
                        || string.Equals(setter.OperationName, HiddenOperation, StringComparison.Ordinal);

                    if (string.IsNullOrWhiteSpace(setter.TargetName))
                    {
                        // 原厂允许无目标的动作（由动作自身解析 Executor 上的对象）。
                        // 可见性动作没有目标无法执行，直接报错；其余动作登记后跳过。
                        if (isVisibility)
                            throw new InvalidOperationException(
                                $"字段 {element.Name} 的可见性动作缺少目标。");
                        if (!unsupported.Contains(setter.OperationName, StringComparer.Ordinal))
                            unsupported.Add(setter.OperationName);
                        continue;
                    }

                    if (!string.Equals(setter.OperationName, VisibleOperation, StringComparison.Ordinal)
                        && !string.Equals(setter.OperationName, HiddenOperation, StringComparison.Ordinal))
                    {
                        if (!unsupported.Contains(setter.OperationName, StringComparer.Ordinal))
                            unsupported.Add(setter.OperationName);
                    }
                    actions.Add(new ActionState(setter.TargetName, setter.OperationName));
                }

                rules.Add(new Rule(conditions, rule.LogicCondition, actions));
            }
        }

        engine.UnsupportedOperations = unsupported.AsReadOnly();
        return engine;
    }

    /// <summary>写入一个字段的当前取值；随后按原厂 <c>TriggerBusiness</c> 两阶段结算该字段上的规则。</summary>
    public void SetValue(string fieldId, string? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fieldId);
        _values[fieldId] = value;

        var matched = _rules.Where(rule => rule.Conditions.Any(condition =>
            string.Equals(condition.OwnerFieldId, fieldId, StringComparison.Ordinal))).ToArray();

        // 第一阶段：原厂 ReOnTrigger —— 只回滚已经生效的动作。
        foreach (var action in matched.SelectMany(rule => rule.Actions))
            action.Revert(this);

        // 第二阶段：原厂 OnTrigger —— 条件成立才应用。
        foreach (var rule in matched)
        {
            if (!Matches(rule)) continue;
            foreach (var action in rule.Actions) action.Apply(this);
        }
    }

    private bool Matches(Rule rule)
    {
        var useOr = string.Equals(rule.LogicCondition, "or", StringComparison.OrdinalIgnoreCase);
        var any = false;
        foreach (var condition in rule.Conditions)
        {
            var current = _values.TryGetValue(condition.OwnerFieldId, out var value) ? value : null;
            if (!ValueMatches(condition.Expected, current)) return false;
            any = true;
            if (useOr) break;
        }
        return any;
    }

    /// <summary>原厂 <c>Value</c> 支持 <c>|</c> 分隔的多值；比较前统一归一取值字面量。</summary>
    private static bool ValueMatches(string? expected, string? current)
    {
        if (expected is null) return current is null;
        var normalizedCurrent = ParameterDeclarationCompiler.NormalizeCode(current);
        return expected.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Any(candidate => string.Equals(
                ParameterDeclarationCompiler.NormalizeCode(candidate), normalizedCurrent, StringComparison.Ordinal));
    }

    private sealed record Condition(string OwnerFieldId, string Property, string? Expected);

    private sealed record Rule(IReadOnlyList<Condition> Conditions, string? LogicCondition, IReadOnlyList<ActionState> Actions);

    /// <summary>单个动作的运行时状态：是否生效，以及生效前的可见性（供回滚还原）。</summary>
    private sealed class ActionState(string targetFieldId, string operationName)
    {
        private bool? _originalVisible;

        internal void Apply(ParameterTriggerEngine engine)
        {
            if (!engine._visible.TryGetValue(targetFieldId, out var current))
                throw new InvalidOperationException($"触发动作的目标字段 {targetFieldId} 未声明。");

            if (_originalVisible is null) _originalVisible = current;
            engine._visible[targetFieldId] = string.Equals(operationName, VisibleOperation, StringComparison.Ordinal);
        }

        internal void Revert(ParameterTriggerEngine engine)
        {
            if (_originalVisible is not { } original) return;
            engine._visible[targetFieldId] = original;
            _originalVisible = null;
        }
    }
}
