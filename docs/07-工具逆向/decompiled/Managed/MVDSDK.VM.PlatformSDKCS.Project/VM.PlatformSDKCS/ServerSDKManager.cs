using System;

namespace VM.PlatformSDKCS;

public class ServerSDKManager
{
	private static readonly ServerSDKManager m_SdkManager;

	protected IntPtr _SDKHandle = IntPtr.Zero;

	public ModuleManager mModuleManager;

	public ProcessManager mProcessManager;

	public SolutionManager mSolutionManager;

	public GlobalModuleManager mGlobalModuleManager;

	public VmInterfaceManager mVmInterfaceManager;

	public CollectionManager mCollectionManager;

	public ModuleResultManager mModuleResultManager;

	public static ServerSDKManager serverSDKManager => m_SdkManager;

	static ServerSDKManager()
	{
		m_SdkManager = new ServerSDKManager();
	}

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
