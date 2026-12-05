namespace SunEyeVision.Tool.GlobalVariableModule;

public struct GlobalVarInfo
{
	/// <summary>
	/// 通信初始化 标志位
	/// </summary>
	public bool bCommEnable;

	/// <summary>
	/// 全局变量名称
	/// </summary>
	public string strValueName;

	/// <summary>
	/// 变量类型 string, int, float
	/// </summary>
	public string strValueType;

	/// <summary>
	/// 全局变量值
	/// </summary>
	public string strValue;

	/// <summary>
	/// 全局变量注释信息
	/// </summary>
	public string strRemark;
}
