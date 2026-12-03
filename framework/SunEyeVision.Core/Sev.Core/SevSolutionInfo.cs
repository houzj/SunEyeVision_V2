using System;

namespace SunEyeVision.Core;

/// <summary>
/// 方案文件信息（对外只读入口）。进程内服务宿主需要按路径读取方案文件记录的产品版本，
/// 又不能直接依赖内部存储类型，故在此收敛一个公开方法。
/// </summary>
public static class SevSolutionInfo
{
	/// <summary>
	/// 读方案文件记录的产品版本与当前产品版本（原厂 <c>IMVS_GetSolutionVersion</c> 的数据来源）。
	/// 返回 false 表示文件不存在或不是本产品方案容器。
	/// </summary>
	public static bool TryReadProductVersion(string path, out string targetVersion, out string currentVersion)
	{
		return SevSolutionFileStore.TryReadProductVersion(path, out targetVersion, out currentVersion);
	}
}
