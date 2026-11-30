namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 点云坐标系类型
/// </summary>
public enum PcdCoorType
{
	/// <summary>
	/// 最小类型数量
	/// </summary>
	MIN = 1,
	/// <summary>
	/// RGB相机坐标系
	/// </summary>
	RGB = MIN,
	/// <summary>
	/// 深度图相机坐标系
	/// </summary>
	DEPTH = 2,
	/// <summary>
	/// 机器人坐标系
	/// </summary>
	ROBOT = 3,
	/// <summary>
	/// 工作台坐标系
	/// </summary>
	WORK = 4,
	/// <summary>
	/// 物体自身坐标系
	/// </summary>
	OBJ = 5,
	/// <summary>
	/// 自定义坐标系
	/// </summary>
	DEFINE = 6,
	/// <summary>
	/// 默认值
	/// </summary>
	DEFAULT = DEFINE,
	/// <summary>
	/// 最大类型数量
	/// </summary>
	MAX = DEFINE
}
