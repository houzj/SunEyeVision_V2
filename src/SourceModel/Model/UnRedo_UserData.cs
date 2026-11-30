namespace SunEyeVision.SourceModel.Model;

public class UnRedo_UserData
{
	/// <summary>
	/// UserData所属模块全路径
	/// </summary>
	public string ModuleFullName;

	/// <summary>
	/// 动态IO界面数据标记，因为有动态数据，动态数据先于订阅数据处理
	/// </summary>
	public bool IsAllUserData;

	/// <summary>
	/// UserData KEY
	/// </summary>
	public string PropertyKey;

	/// <summary>
	/// UserData原值
	/// </summary>
	public object OldValue;

	/// <summary>
	/// UserData新值
	/// </summary>
	public object NewValue;

	/// <summary>
	/// 是否是最后一个撤销的ParamRoot
	/// </summary>
	public bool IsEnd;
}
