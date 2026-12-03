using System;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 平台SDK管理
/// </summary>
public class ServerSDKManager
{
	/// <summary>
	/// 只读静态实例,保证唯一性
	/// </summary>
	private static readonly ServerSDKManager m_SdkManager;

	/// <summary>
	/// 操作句柄
	/// </summary>
	protected IntPtr _SDKHandle = IntPtr.Zero;

	/// <summary>
	/// 模块管理
	/// </summary>
	public ModuleManager mModuleManager;

	/// <summary>
	/// 流程管理
	/// </summary>
	public ProcessManager mProcessManager;

	/// <summary>
	/// 方案管理
	/// </summary>
	public SolutionManager mSolutionManager;

	/// <summary>
	/// 全局模块管理
	/// </summary>
	public GlobalModuleManager mGlobalModuleManager;

	/// <summary>
	/// 主界面管理
	/// </summary>
	public VmInterfaceManager mVmInterfaceManager;

	/// <summary>
	/// 集合类导入导出管理
	/// </summary>
	public CollectionManager mCollectionManager;

	/// <summary>
	/// 模块结果类管理
	/// </summary>
	public ModuleResultManager mModuleResultManager;

	/// <summary>
	/// 服务SDK管理单例
	/// </summary>
	public static ServerSDKManager serverSDKManager => m_SdkManager;

	/// <summary>
	/// 服务SDK构造器
	/// </summary>
	static ServerSDKManager()
	{
		m_SdkManager = new ServerSDKManager();
	}

	/// <summary>
	/// 默认构造
	/// </summary>
	private ServerSDKManager()
	{
		mModuleManager = new ModuleManager();
		mProcessManager = new ProcessManager();
		mSolutionManager = new SolutionManager();
		mGlobalModuleManager = new GlobalModuleManager();
		mVmInterfaceManager = new VmInterfaceManager();
		mCollectionManager = new CollectionManager();
		mModuleResultManager = new ModuleResultManager();
	}
}
