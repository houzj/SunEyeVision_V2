using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace SunEyeVision.Persistence;

/// <summary>Solution document format, separate from plugin contract and parameter-codec versions.</summary>
public static class SolutionFormatPolicy
{
    /// <summary>当前写出版本。6：删除引用绑定的 OriginId / RebindingReason（原厂无悬空绑定语义）。</summary>
    public const int Current = 6;

    /// <summary>能直接读入的最低版本；更早的格式不再兼容（rule-008 零兼容）。5 → 6 由 <see cref="UpgradeToCurrent"/> 迁移。</summary>
    public const int MinimumReadable = 5;

    public static int ReadVersion(JsonNode root)
    {
        ArgumentNullException.ThrowIfNull(root);
        using var document = JsonDocument.Parse(root.ToJsonString());
        ValidateReadable(document.RootElement);
        return DeclaredVersion(document.RootElement);
    }

    /// <summary>
    /// Reject obsolete identities before deserializing extension data or replacing a live document.
    /// 5 与 6 都可读：5 只是旧格式，读入时升级；版本号缺失、重复或越界直接拒绝。
    /// </summary>
    public static void ValidateReadable(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object ||
            root.EnumerateObject().Count(property => string.Equals(property.Name, "SchemaVersion", StringComparison.OrdinalIgnoreCase)) != 1 ||
            !root.TryGetProperty("SchemaVersion", out var version) ||
            version.ValueKind != JsonValueKind.Number || !version.TryGetInt32(out var number) ||
            number < MinimumReadable || number > Current)
            throw new JsonException($"不支持该方案格式；需要 SchemaVersion {MinimumReadable}–{Current}。", "$.SchemaVersion", null, null);
        var triggerProperties=root.EnumerateObject().Where(property => string.Equals(property.Name,"CommunicationTriggers",StringComparison.OrdinalIgnoreCase)).ToArray();
        if(triggerProperties.Length>1)throw new JsonException("通讯触发规则字段不唯一。","$.CommunicationTriggers",null,null);
        if(triggerProperties.Length==1 && triggerProperties[0].Value.ValueKind!=JsonValueKind.Null)
        {
            if(triggerProperties[0].Value.ValueKind!=JsonValueKind.Array)throw new JsonException("通讯触发规则必须是数组。","$.CommunicationTriggers",null,null);
            var triggerIndex=0;
            foreach(var trigger in triggerProperties[0].Value.EnumerateArray())
            {
                if(trigger.ValueKind!=JsonValueKind.Object)throw new JsonException("通讯触发规则必须是对象。",$"$.CommunicationTriggers[{triggerIndex}]",null,null);
                foreach(var property in trigger.EnumerateObject())
                    if(string.Equals(property.Name,"FieldId",StringComparison.OrdinalIgnoreCase) || string.Equals(property.Name,"ParameterComparisonEnabled",StringComparison.OrdinalIgnoreCase))
                        throw new JsonException("旧通信触发字段不属于当前方案格式。",$"$.CommunicationTriggers[{triggerIndex}].{property.Name}",null,null);
                triggerIndex++;
            }
        }
        var variableProperties = root.EnumerateObject().Where(property =>
            string.Equals(property.Name, "GlobalVariables", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (variableProperties.Length > 1)
            throw new JsonException("全局变量字段不唯一。", "$.GlobalVariables", null, null);
        if (variableProperties.Length == 0 || variableProperties[0].Value.ValueKind == JsonValueKind.Null)
            return;
        var variables = variableProperties[0].Value;
        if (variables.ValueKind != JsonValueKind.Array)
            throw new JsonException("全局变量必须是数组。", "$.GlobalVariables", null, null);
        var index = 0;
        foreach (var variable in variables.EnumerateArray())
        {
            if (variable.ValueKind != JsonValueKind.Object)
                throw new JsonException("全局变量必须是对象。", $"$.GlobalVariables[{index}]", null, null);
            if (variable.EnumerateObject().Any(property => string.Equals(property.Name, "ConsumerBindings", StringComparison.OrdinalIgnoreCase)))
                throw new JsonException("旧消费者索引不属于当前方案格式。", $"$.GlobalVariables[{index}].ConsumerBindings", null, null);
            index++;
        }
    }

    /// <summary>
    /// 把旧格式升级到当前格式（只做结构迁移，不解释字段语义）。
    /// 5 → 6：引用绑定（<c>Kind=Reference</c>）删除 <c>OriginId</c> 与 <c>RebindingReason</c>；
    /// 绑定真值改由连接图派生，旧方案保留字段值本身（其它成员不动）。
    /// 变量绑定（<c>Kind=Variable</c>）的 <c>RebindingReason</c> 是生产绑定校验，不属于本次迁移。
    /// </summary>
    public static string UpgradeToCurrent(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        using var inspected = JsonDocument.Parse(json);
        ValidateReadable(inspected.RootElement);
        var version = DeclaredVersion(inspected.RootElement);
        if (version == Current) return json;
        var root = JsonNode.Parse(json) as JsonObject ?? throw new JsonException("Solution root must be an object.");
        if (root["Workflows"] is JsonArray workflows)
            foreach (var workflow in workflows.OfType<JsonObject>())
                if (workflow["Nodes"] is JsonArray nodes)
                    foreach (var node in nodes.OfType<JsonObject>())
                        if (node["Configuration"] is JsonObject configuration && configuration["Fields"] is JsonObject fields)
                            foreach (var pair in fields)
                                if (pair.Value is JsonObject setting
                                    && setting["Kind"] is JsonValue kind && kind.TryGetValue<string>(out var name)
                                    && string.Equals(name, "Reference", StringComparison.Ordinal))
                                {
                                    setting.Remove("OriginId");
                                    setting.Remove("RebindingReason");
                                }
        root["SchemaVersion"] = Current;
        return root.ToJsonString();
    }

    private static int DeclaredVersion(JsonElement root)
        => root.TryGetProperty("SchemaVersion", out var version) && version.TryGetInt32(out var number) ? number : 0;

    /// <summary>供读取入口判断是否需要迁移，避免重复解析。</summary>
    public static bool NeedsUpgrade(string json)
    {
        using var document = JsonDocument.Parse(json);
        return DeclaredVersion(document.RootElement) < Current;
    }
}
