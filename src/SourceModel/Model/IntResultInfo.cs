using System;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 整型结果数据信息结构 | EN: Int type data structure
/// </summary>
[Serializable]
public struct IntResultInfo
{
	/// <param name="nValueStatus">CH: 单个输出参数的状态 1成功，其他值失败 | EN: Status of a single module, 1-succeeded, other values-error codes</param>
	public int nValueStatus;

	/// <param name="nValueNum">CH: 模块值个数 | EN: Number of module values</param>
	public int nValueNum;

	/// <param name="pIntValue">CH: 整型数据 | EN: Integer data</param>
	public int[] pIntValue;
}
