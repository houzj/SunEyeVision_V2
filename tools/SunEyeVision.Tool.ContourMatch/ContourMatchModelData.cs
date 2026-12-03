using System;
using System.Collections.Generic;
using System.Text.Json;

namespace SunEyeVision.Tool.ContourMatch;

/// <summary>
/// 轮廓匹配模型快照（本方格式，只用于 <c>GetModel</c> / <c>ImportModel</c> 的撤销重做与内部往返）。
///
/// 原厂模型序列化字段布局未取证（见 docs/collaboration/acceptance/轮廓匹配模块闭口-20261203.html），
/// 因此这里只保证本产品内部往返一致，<b>不与原厂模型文件互通</b>；该差异在差异清单中记为 unconfirmed。
/// </summary>
public sealed class ContourMatchModelData
{
	public List<ContourMatchModelItem> Models { get; set; } = new List<ContourMatchModelItem>();

	public byte[] Serialize()
	{
		return JsonSerializer.SerializeToUtf8Bytes(this);
	}

	public static ContourMatchModelData Deserialize(byte[] data)
	{
		if (data == null || data.Length == 0)
		{
			throw new ArgumentException("模型快照为空", nameof(data));
		}
		return JsonSerializer.Deserialize<ContourMatchModelData>(data)
			?? throw new InvalidOperationException("模型快照反序列化失败");
	}
}

/// <summary>单个模型槽位：名称 + HALCON 序列化后的模型字节 + 是否参与匹配 + 训练时的搜索范围记录。</summary>
public sealed class ContourMatchModelItem
{
	public string Name { get; set; } = string.Empty;

	public byte[] Data { get; set; }

	public bool IsSelected { get; set; }

	/// <summary>训练时的搜索范围（行/列缩放下限上限 + 极向），执行期用它校验运行页是否越界。</summary>
	public string Trained { get; set; } = string.Empty;
}
