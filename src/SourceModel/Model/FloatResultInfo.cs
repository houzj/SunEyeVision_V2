using System;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 浮点型结果数据信息结构 | EN: Float type data structure
/// </summary>
[Serializable]
public struct FloatResultInfo
{
	/// <param name="nValueStatus">CH: 单个输出参数的状态 1成功，其他值失败 | EN: Status of a single module, 1-succeeded, other values-error codes</param>
	public int nValueStatus;

	/// <param name="nValueNum">CH: 模块值个数 | EN: Number of module values</param>
	public int nValueNum;

	/// <param name="pFloatValue">CH: 浮点型数据 | EN: Float data</param>
	public float[] pFloatValue;
}
