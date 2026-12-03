using System;
using System.IO;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.PlatformService;

/// <summary>
/// 引擎宿主。对齐原厂：<c>VisionMasterServer</c> 加载 <c>PlatformManager.dll</c> 后由引擎承接全部命令，
/// 本产品对应的引擎是 <see cref="SevSolution"/> 对象图 + <c>SevCorePlatformBackend</c>。
/// </summary>
internal static class EngineHost
{
	private static readonly object Sync = new object();

	private static bool _initialized;

	/// <summary>
	/// 初始化引擎：创建原厂目录结构 → 触发 <see cref="SevSolution"/> 静态构造（其内部会注册
	/// <c>SevCorePlatformBackend</c>，见 SevSolution.cs:1282-1284）→ 校验后端可用。
	/// 失败直接抛异常（报错优先，不带着半初始化状态对外服务）。
	/// </summary>
	public static void Initialize()
	{
		lock (Sync)
		{
			if (_initialized)
			{
				return;
			}
			string baseDirectory = AppContext.BaseDirectory;
			Directory.CreateDirectory(Path.Combine(baseDirectory, "Module(sp)", "x64"));
			Directory.CreateDirectory(Path.Combine(baseDirectory, "Config"));
			string moduleIndex = Path.Combine(baseDirectory, "ModulePathGenerate.txt");
			if (!File.Exists(moduleIndex))
			{
				throw new FileNotFoundException("缺少模块路径索引 ModulePathGenerate.txt", moduleIndex);
			}
			SevSolution solution = SevSolution.Instance;
			if (solution == null)
			{
				throw new InvalidOperationException("引擎初始化失败：方案对象图不可用");
			}
			if (SevPlatformHostBackend.Current == null)
			{
				throw new InvalidOperationException("引擎初始化失败：平台后端未注册");
			}
			_initialized = true;
		}
	}

	/// <summary>分配模块 ID（与客户端新建节点同一来源，避免撞号）。</summary>
	public static uint NextModuleId()
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null || !backend.NextModuleId(out uint id))
		{
			throw new InvalidOperationException("模块 ID 分配失败：平台后端不可用");
		}
		return id;
	}
}
