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

	/// <summary>保存当前方案（原厂 SaveSolution 的服务端动作）。</summary>
	public static void Save(string path)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null)
		{
			throw new InvalidOperationException("方案对象图不可用");
		}
		SevSolutionFileStore.Save(solution, path);
		// 回填当前方案路径，供 GetSolutionInfo / GetSolutionPath 读取。
		solution.ModuleFilePath = path;
	}

	/// <summary>加载方案（原厂 LoadSolution 的服务端动作）。返回 false 表示容器不可读。</summary>
	public static bool Load(string path)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null)
		{
			throw new InvalidOperationException("方案对象图不可用");
		}
		bool loaded = SevSolutionFileStore.Load(solution, path);
		if (loaded)
		{
			solution.ModuleFilePath = path;
		}
		return loaded;
	}

	/// <summary>方案概要：当前路径、流程数、模块数。</summary>
	public static void GetInfo(out string path, out int procedureCount, out int moduleCount)
	{
		SevSolution solution = SevSolution.Instance;
		path = solution?.SolutionPath ?? string.Empty;
		procedureCount = 0;
		moduleCount = 0;
		if (solution?.AllModules == null)
		{
			return;
		}
		foreach (SevModule module in solution.AllModules.Values)
		{
			if (module is SevProcedure)
			{
				procedureCount++;
			}
			else
			{
				moduleCount++;
			}
		}
	}
}
