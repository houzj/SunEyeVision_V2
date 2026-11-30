using System.Runtime.InteropServices;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 输入输出基本参数信息结构
/// </summary>
public struct InOutParamInfo
{
	/// <param name="strParamName">CH: 参数名称 | EN: Parameter name</param>
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string strParamName;

	/// <param name="eDataType">CH: 数据类型 | EN: Data type</param>
	public DataType eDataType;
}
