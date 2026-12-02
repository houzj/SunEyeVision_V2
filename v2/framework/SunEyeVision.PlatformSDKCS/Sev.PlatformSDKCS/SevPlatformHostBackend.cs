using System;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 平台查询的托管后端。
///
/// <see cref="NativeMethods"/> 是平台 seam（原厂原生 SDK 的位置），它不认识上层的对象图；
/// 而对象图（SevSolution/SevProcedure/SevModule）在 Core 层，依赖方向不允许 Core 反向被引用。
/// 因此这里提供接口 + 注册点：Core 在启动时注册实现，seam 只做转发。
///
/// 约定：<c>Try*</c> 返回 false 表示后端无法给出真实数据，seam 必须显式报错，不得返回假数据。
/// </summary>
public interface ISevPlatformHostBackend
{
	/// <summary>填充流程下的模块列表（IMVS_MODULE_INFO_LIST）。</summary>
	bool TryFillModuleList(uint processId, IntPtr buffer);

	/// <summary>填充对象的第一层节点树（IMVS_NODE_TREE_INFO）。</summary>
	bool TryFillFirstLayerTree(uint objectId, uint objectType, IntPtr buffer);
}

/// <summary>后端注册点。由 Core 在类型初始化时设置。</summary>
public static class SevPlatformHostBackend
{
	private static ISevPlatformHostBackend _current;

	public static ISevPlatformHostBackend Current
	{
		get { return _current; }
		set { _current = value; }
	}
}
