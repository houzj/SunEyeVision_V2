using System;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 字符串型结果数据信息结构 | EN: Float type data structure
/// </summary>
[Serializable]
public struct StringResultInfo
{
	/// <param name="nValueStatus">CH: 单个输出参数的状态 1成功，其他值失败 | EN: Status of a single module, 1-succeeded, other values-error codes</param>
	public int nValueStatus;

	/// <param name="nValueNum">CH: 模块值个数 | EN: Number of module values</param>
	public int nValueNum;

	/// <param name="pstStringValue">CH: 字符串型数据 | EN: String data</param>
	public StringValueInfo[] astStringValue;
}
