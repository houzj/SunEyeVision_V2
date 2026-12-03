namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 输出项模板
/// </summary>
public class OutputItem<T> where T : new()
{
	/// <summary>
	/// 输出数据
	/// </summary>
	private T value;

	/// <summary>
	/// 是否已赋值数据 避免重复解析
	/// </summary>
	private bool isValueAssigned;

	/// <summary>
	/// 所属模块结果
	/// </summary>
	public CModuleResultBase RefModuResults { get; set; }

	/// <summary>
	/// 输出名称
	/// </summary>
	public string[] Names { get; set; }

	/// <summary>
	/// 构造函数
	/// </summary>
	public OutputItem()
	{
		value = new T();
		isValueAssigned = false;
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	public OutputItem(CModuleResultBase moduResults, string[] outputNames)
	{
		RefModuResults = moduResults;
		Names = outputNames;
		value = new T();
		isValueAssigned = false;
	}

	/// <summary>
	/// 获取输出
	/// </summary>
	public T GetOutputValue()
	{
		if (value is ImageBaseData)
		{
		}
		return value;
	}
}
