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
            return Array.AsReadOnly(new[] { $"Status:0 {result.ErrorMessage}" });
        if (!result.IsSuccess)
            return Array.Empty<string>();
        if (result.Schema.ResultRecords.Count != 0 || result.Schema.RowRecords.Count != 0)
        {
            var lines = new List<string>();
            foreach (var record in result.Schema.ResultRecords)
            {
                var cells = record.Mapping.Select(channel =>
                    values is not null && values.Contains(channel) ? values.Get<object?>(channel) : null).ToArray();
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
