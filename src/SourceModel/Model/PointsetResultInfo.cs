using System;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 点集类型结果数据信息结构 | EN: Pointset type data structure (Read share memory data)
/// </summary>
[Serializable]
public struct PointsetResultInfo
{
	/// <param name="nValueStatus">CH: 单个输出参数的状态 1成功，其他值失败 | EN: Status of a single module, 1-succeeded, other values-error codes</param>
	public int nValueStatus;

	/// <param name="nValueNum">CH: 模块值个数 | EN: Number of module values</param>
	public int nValueNum;

	/// <param name="pstChunkValue">CH: 点集数据 | EN: Pointset data</param>
	public BaseDataInfo[] pstChunkValue;
}
