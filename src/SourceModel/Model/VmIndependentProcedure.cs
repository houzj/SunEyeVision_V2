namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 独立Group的容器类
/// </summary>
internal class VmIndependentProcedure : VmProcedure
{
	/// <summary>
	/// 用户数据，UserData[KeyName] = null时，删除该key
	/// </summary>
	public override UserData UserData { get; } = new VmIndependentUserData();

	/// <summary>
	/// 是否虚拟流程
	/// </summary>
	public override bool IsVirtual => true;

	/// <summary>
	/// 流程禁用/启用
	/// </summary>
	public override bool IsForbidden
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	/// <summary>
	/// 模块订阅是否已完成
	/// </summary>
	public override bool? IsReady
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	/// <summary>
	/// 用于独立group的父流程
	/// </summary>
	/// <param name="id"></param>
	/// <param name="str"></param>
	internal VmIndependentProcedure(uint id, string str)
		: base(id, str)
	{
	}
}
