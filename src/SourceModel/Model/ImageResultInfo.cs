using System;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 图像类型结果数据信息结构 | EN: Image type data structure (Read share memory data)
/// </summary>
[Serializable]
public struct ImageResultInfo
{
	/// <param name="nValueStatus">CH: 单个输出参数的状态 1成功，其他值失败 | EN: Status of a single module, 1-succeeded, other values-error codes</param>
	public int nValueStatus;

	/// <param name="nValueNum">CH: 模块值个数 | EN: Number of module values</param>
	public int nValueNum;

	/// <param name="pstImageValue">CH: 图像数据 | EN: Image data</param>
	public BaseDataInfo[] pstImageValue;
}
