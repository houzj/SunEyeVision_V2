using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 所有输入输出参数信息结构列表
/// </summary>
public class AllInOutParamList
{
	/// <param name="strParamName">CH: 参数名称 | EN: Parameter name</param>
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string strParamName;

	/// <param name="eDataType">CH: 数据类型 | EN: Data type</param>
	public DataType eDataType;

	/// <param name="listParam">CH: 所有参数列表 | EN: All parameter list</param>
	public List<InOutParamInfo> listAllParam;

	/// <summary>
	/// 构造函数
	/// </summary>
	public AllInOutParamList()
	{
		listAllParam = new List<InOutParamInfo>();
		eDataType = DataType.DATA_TYPE_INVALID;
		strParamName = "";
	}
}
