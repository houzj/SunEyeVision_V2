using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results;

namespace SunEyeVision.Plugin.Runtime;

public sealed record ResultHistoryRow(long RowIndex, string AddTime, string Content);

/// <summary>Bounded text records owned by one node or private debug scope.</summary>
public sealed class ResultHistoryBuffer
{
    private const int Capacity = 500;
    private readonly List<ResultHistoryRow> _rows = new();
    private long _index;

    /// <summary>
    /// 生成本次执行的历史文本。
    /// <para>
    /// 声明了原件 datarecord 的工具按 <c>Content</c> 模板 + <c>Mapping</c> 通道取值格式化
    /// （<c>Object.cs:1075-1087</c>：通道取不到值时不产生该行）；
    /// 尚未迁移到声明的工具沿用其自述文本（<see cref="IToolResultRecordOutput"/>），
    /// 同一工具只会走其中一条路径。
    /// </para>
    /// </summary>
    internal static IReadOnlyList<string> Freeze(DeclaredOutputSnapshot result, InputValues? values)
    {
        if (result.Status == ExecutionStatus.Failed)
        {
            // 原件 status 不是 1/5 时整行换成状态行，不给通道值（Object.cs:1054-1058）：
            //   状态:0 错误码:{0:X000} 错误信息:{ErrorCodeInfo.GetErrorInfo(code)}
            // 错误码取诊断带回的原生返回值（Diagnostic.NativeErrorCode，如 0xE0000502）；
            // 原件不存在"有错误却没有码"的情形，本方诊断可能只有文本，此时保留纯文本行。
            var diagnostic = result.Diagnostics.FirstOrDefault(item => item.NativeErrorCode is not null)
                ?? result.Diagnostics.FirstOrDefault();
            var message = diagnostic?.Message ?? result.ErrorMessage;
            if (diagnostic?.NativeErrorCode is { } native)
                return Array.AsReadOnly(new[]
                {
                    string.Format(System.Globalization.CultureInfo.InvariantCulture,
                        "{0}:0 {1}:{2:X000} {3}:{4}",
                        ResultTextLocalization.Resolve("Status"), ResultTextLocalization.Resolve("ErrorCode"),
                        native, ResultTextLocalization.Resolve("ErrorInfo"), message)
                });
            return Array.AsReadOnly(new[] { $"Status:0 {message}" });
        }
        if (!result.IsSuccess)
            return Array.Empty<string>();
        if (result.Schema.ResultRecords.Count != 0 || result.Schema.RowRecords.Count != 0)
        {
            var lines = new List<string>();
            foreach (var record in result.Schema.ResultRecords)
            {
                var cells = record.Mapping.Select(channel => ReadChannel(values, channel)).ToArray();
                if (cells.All(cell => cell is null)) continue;
                lines.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                    ResultTextLocalization.Resolve(record.Content), cells!));
                if (lines.Count >= Capacity) return lines.AsReadOnly();
            }
            // 原件 ArrayMatch：每个实例一行，{ID} 是实例序号，从 0 起
            // （Feature.cs:192 + FeatureBase.cs:696：{ID} 最终替换为 index.ToString()）。
            if (values is not null)
                foreach (var record in result.Schema.RowRecords)
                {
                    if (!values.Contains(record.RowsPortId)) continue;
                    if (values.Get<object?>(record.RowsPortId) is not SequenceValue rows) continue;
                    for (var index = 0; index < rows.Count; index++)
                    {
                        if (rows[index] is not RecordValue row)
                            throw new ArgumentException("逐行历史记录的来源必须是记录序列。" + record.RowsPortId);
                        var cells = record.Members.Select(member => ReadMember(row, member)).ToArray();
                        if (cells.All(cell => cell is null)) continue;
                        var template = ResultTextLocalization.Resolve(record.Content).Replace("{ID}",
                            index.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
                        lines.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture, template, cells!));
                        if (lines.Count >= Capacity) return lines.AsReadOnly();
                    }
                }
            return lines.AsReadOnly();
        }
        if (result.Output is not IToolResultRecordOutput output)
            return Array.Empty<string>();
        try
        {
            return Array.AsReadOnly(output.DescribeResultRecords()
                .Where(text => !string.IsNullOrEmpty(text)).Take(Capacity).ToArray());
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            return Array.AsReadOnly(new[] { $"历史记录生成失败：{error.Message}" });
        }
    }

    /// <summary>
    /// 读取 datarecord 的一个 <c>Mapping</c> 通道。原件按「结果项名字」在算法结果表里查
    /// （<c>Object.cs:1075-1078</c>：<c>result.pInfo.FirstOrDefault(p=>p.strParamName==MappingArray[i])</c>），
    /// 复合结果的子项在原件同样是独立结果项（如 <c>BlobImageWidth</c>），
    /// 因此通道允许 <c>端口/成员/...</c> 逐级下钻；任一级取不到即返回 null（原件同样不产生该行）。
    /// </summary>
    private static object? ReadChannel(InputValues? values, string channel)
    {
        if (values is null) return null;
        var segments = channel.Split('/');
        if (!values.Contains(segments[0])) return null;
        object? value = values.Get<object?>(segments[0]);
        for (var index = 1; index < segments.Length; index++)
        {
            if (value is not RecordValue record || !record.Contains(segments[index])) return null;
            value = record.Get<object?>(segments[index]);
        }
        return value;
    }

    /// <summary>按 <c>a/b</c> 路径读取行记录成员；任一级缺失返回 null（原件同样跳过取不到值的行）。</summary>
    private static object? ReadMember(RecordValue row, string member)
    {
        object? value = row;
        foreach (var segment in member.Split('/'))
        {
            if (value is not RecordValue record || !record.Contains(segment)) return null;
            value = record.Get<object?>(segment);
        }
        return value;
    }

    public void Append(IReadOnlyList<string> records, DateTimeOffset completed)
    {
        if (records.Count == 0) return;
        var index = ++_index;
        var timestamp = completed.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss:fff", System.Globalization.CultureInfo.InvariantCulture);
        _rows.InsertRange(0, records.Select(text => new ResultHistoryRow(index, timestamp, text)));
        if (_rows.Count > Capacity) _rows.RemoveRange(Capacity, _rows.Count - Capacity);
    }

    public IReadOnlyList<ResultHistoryRow> Read() => _rows.ToArray();

    public void Clear() => _rows.Clear();
}
