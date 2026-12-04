using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Threading;
using SunEyeVision.ColorTheme;
using SunEyeVision.Data;
using SunEyeVision.ErrorCode;
using SunEyeVision.Identity;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.XmlUi;
using SunEyeVision.Frontend.Base;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.PlatformClient;
using SevPlatformClient = SunEyeVision.PlatformClient.PlatformClient;
using SunEyeVision.User;
using SunEyeVision.Utility;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.BaseControls;
using SunEyeVision.Controls.Data;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Host.AppMainWindow;
using SunEyeVision.Host.Project;
using SunEyeVision.HostShell.AppMainWindow;
using SunEyeVision.HostShell.Main;

namespace SunEyeVision.Host;

internal static class Program
{
	public static int SunEyeVisionServerProcessID;

	private static string serverAddress = "";

	public static EncryptDefine.AUTH_LOCALHOST_LICENSE_TIME _stLicenseTime;

	private static bool _isFirstGetTime = true;

	private static DateTime _startTime;

	private static App app = null;

	private static string[] Arguments;

	public static MainWindowData MainData;


	[STAThread]
	private static void Main(string[] args)
	{
		Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
		string foreignMarker = PlatformIdentity.DetectForeignInstallMarker();
		if (foreignMarker != null)
		{
			// 本产品的 Server 目录与配置文件名和原厂布局重叠，一旦落在原厂安装目录内运行，
			// 会覆盖原厂文件、致其无法启动，因此这里直接拒绝启动，不写任何配置。
			System.Windows.MessageBox.Show(
				$"当前目录位于原厂 VisionMaster 安装目录内，已拒绝启动。\r\n\r\n当前目录：{AppDomain.CurrentDomain.BaseDirectory}\r\n检测到原厂文件：{foreignMarker}\r\n\r\n请把 {PlatformIdentity.ProductName} 安装到独立目录后重新启动。",
				PlatformIdentity.ProductName + " 启动被拒绝",
				MessageBoxButton.OK,
				MessageBoxImage.Error);
			return;
		}
		StartApp(args);
	}

	/// <summary>
	/// 启动时按原厂 <c>StartServerByExe</c> 语义确保平台服务可用，并按 <c>UseRemoteEngine</c>
	/// 决定引擎归属：1（默认，原厂语义）= 界面端没有引擎，全部平台调用走远程服务；0 = 调试用进程内引擎。
	/// 请求远程但服务不可达时直接拒绝启动（报错优先，不静默退回进程内另跑一份引擎）。
	/// </summary>
	/// <returns>false 表示启动条件不满足，调用方应终止启动。</returns>
	private static bool EnsurePlatformService()
	{
		string host = "127.0.0.1";
		int port = 6556;
		bool ready = false;
		try
		{
			string mode = ConfigurationHelper.GetConfig("StartServerByExe");
			string address = ConfigurationHelper.GetConfig("ServerSetting");
			if (string.IsNullOrWhiteSpace(address))
			{
				address = "127.0.0.1:6556";
			}
			string[] parts = address.Split(':');
			host = parts.Length == 2 ? parts[0] : "127.0.0.1";
			port = parts.Length == 2 && int.TryParse(parts[1], out int parsedPort) ? parsedPort : 6556;
			string serviceExe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
				"..", "SunEyeVision.PlatformService", "SunEyeVision.PlatformService.exe");
			// 日志服务是与主程序同生共死的伴随进程（原厂 MvLogServer），走 UDP，按进程名确保。
			PlatformServiceLauncher.EnsureProcessRunning("SunEyeVision.LogService",
				Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "SunEyeVision.LogService", "SunEyeVision.LogService.exe"),
				"run", 8000, message => LogHelper.Info(message));

			ready = PlatformServiceLauncher.EnsureRunning(host, port,
				mode == "1" ? PlatformServiceLauncher.ModeSpawnExe : PlatformServiceLauncher.ModeSystemService,
				"SunEyeVisionServer", serviceExe, 15000, message => LogHelper.Info(message));
			if (!ready)
			{
				// 系统服务未注册（开发机/免安装场景）：按原厂后台进程形态拉起，
				// 任务管理器「后台进程」里能看到它，与 vServerApp 对齐。
				ready = PlatformServiceLauncher.EnsureProcessRunning("SunEyeVision.PlatformService",
					serviceExe, "run", 15000, message => LogHelper.Info(message))
					&& PlatformServiceLauncher.WaitPort(host, port, 15000, message => LogHelper.Info(message));
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("确保平台服务可用时异常：" + ex.Message);
		}

		string remote = ConfigurationHelper.GetConfig("UseRemoteEngine");
		if (string.Equals(remote, "0", StringComparison.Ordinal))
		{
			LogHelper.Info(ready
				? "平台后端：进程内引擎（UseRemoteEngine=0，服务仍在运行：" + host + ":" + port + "）"
				: "平台后端：进程内引擎（UseRemoteEngine=0），平台服务不可用：" + host + ":" + port);
			return true;
		}
		if (!ready)
		{
			LogHelper.Error("平台服务不可达，且未允许进程内回退（UseRemoteEngine=" + (remote ?? "<空，按远程>") + "）：" + host + ":" + port);
			System.Windows.MessageBox.Show(
				"平台服务不可达：" + host + ":" + port + "\r\n\r\n"
				+ "本产品按原厂形态由服务端承载引擎，界面端不能单独运行。\r\n"
				+ "请确认 " + "SunEyeVisionServer" + " 服务已注册并运行，或把配置 UseRemoteEngine 改为 0（仅调试用进程内引擎）。",
				"平台服务不可达",
				MessageBoxButton.OK,
				MessageBoxImage.Error);
			return false;
		}
		try
		{
			SevPlatformClient client = new SevPlatformClient(host, port);
			// 服务端 → 客户端观察通道：上报按原厂消息类型交给既有回调链（界面订阅者无需改动）。
			client.Pushed += OnPlatformReport;
			SevPlatformHostBackend.Current = new RemotePlatformBackend(client);
			LogHelper.Info("平台后端：远程引擎 " + host + ":" + port);
			return true;
		}
		catch (Exception ex)
		{
			LogHelper.Error("连接平台服务失败：" + host + ":" + port + " " + ex.Message);
			System.Windows.MessageBox.Show(
				"连接平台服务失败：" + host + ":" + port + "\r\n" + ex.Message,
				"平台服务连接失败",
				MessageBoxButton.OK,
				MessageBoxImage.Error);
			return false;
		}
	}

	/// <summary>
	/// 处理服务端上报：只解码并入队，立刻返回读取线程。
	/// </summary>
	/// <remarks>
	/// 必须在这里断开：上报的处理链里有原厂写法的同步 marshal，例如
	/// <c>MainWindowData.SevSolution_LoadBegin → TitleMenueItemData.ResetResource → Dispatcher.Invoke</c>。
	/// 若在读取线程上直接跑处理链，读取线程会被卡在 UI 线程上；而 UI 线程此刻往往正同步等一条
	/// 平台命令的应答（<c>PlatformClient.Send</c>），应答又只能由这个读取线程读出来 → 环形死等，
	/// 表现为窗口「无响应」。因此读取线程只入队，业务处理交给专用分发线程串行执行。
	/// </remarks>
	private static void OnPlatformReport(SunEyeVision.PlatformProtocol.PlatformResponse message)
	{
		try
		{
			if (message?.Response != "ReportPlatformInfo" || !message.Body.HasValue)
			{
				return;
			}
			System.Text.Json.JsonElement body = message.Body.Value;
			uint infoType = body.TryGetProperty("infoType", out System.Text.Json.JsonElement type)
				&& type.TryGetUInt32(out uint parsed) ? parsed : 0u;
			byte[] payload = null;
			if (body.TryGetProperty("data", out System.Text.Json.JsonElement data)
				&& data.ValueKind == System.Text.Json.JsonValueKind.String)
			{
				payload = Convert.FromBase64String(data.GetString());
			}
			EnqueuePlatformReport(infoType, payload);
		}
		catch (Exception ex)
		{
			LogHelper.Error("处理平台上报失败：" + ex.Message);
		}
	}

	/// <summary>平台上报队列：读取线程只入队，业务处理在分发线程串行执行。</summary>
	private static readonly System.Collections.Concurrent.BlockingCollection<Action> _reportQueue =
		new System.Collections.Concurrent.BlockingCollection<Action>();

	private static readonly object _reportPumpLock = new object();

	private static bool _reportPumpStarted;

	/// <summary>
	/// 把一条上报放入分发队列，立即返回（读取线程不能被业务处理阻塞）。
	/// 分发线程再把整条处理链投到 UI 线程执行：上报会改对象图集合，而对象图已绑定到界面，
	/// WPF 只允许在 Dispatcher 线程改 SourceCollection（否则抛 CollectionView 跨线程异常，
	/// 整条上报分发失败，加载结束就送不到订阅者、遮罩不消失）。
	/// </summary>
	private static void EnqueuePlatformReport(uint infoType, byte[] payload)
	{
		EnsureReportPump();
		_reportQueue.Add(() =>
		{
			System.Windows.Threading.Dispatcher dispatcher = System.Windows.Application.Current?.Dispatcher;
			if (dispatcher == null || dispatcher.CheckAccess())
			{
				SevPlatformHostBackend.RaisePlatformInfo(infoType, payload);
				return;
			}
			dispatcher.Invoke(new Action(() => SevPlatformHostBackend.RaisePlatformInfo(infoType, payload)));
		});
	}

	private static void EnsureReportPump()
	{
		lock (_reportPumpLock)
		{
			if (_reportPumpStarted)
			{
				return;
			}
			Thread pump = new Thread(ReportPumpLoop)
			{
				IsBackground = true,
				Name = "SevPlatformReportPump"
			};
			pump.Start();
			_reportPumpStarted = true;
		}
	}

	/// <summary>
	/// 分发线程主循环：串行执行上报处理链。
	/// 处理链内部按原厂写法自行 marshal 到 UI 线程，因此这里阻塞是安全的——它不影响应答通道。
	/// </summary>
	private static void ReportPumpLoop()
	{
		foreach (Action work in _reportQueue.GetConsumingEnumerable())
		{
			try
			{
				work();
			}
			catch (Exception ex)
			{
				LogHelper.Error("平台上报处理失败：" + ex.Message);
			}
		}
	}

	private static void StartApp(string[] args)
	{
		if (!EnsurePlatformService())
		{
			return;
		}
		// 原件带参数启动时执行 RefreshRegistry，把 .solx 关联改写为原厂 ProgID vm310，
		// 打开一次方案文件就会篡改原厂的文件关联；本产品不接管该关联，故不写注册表。
		Arguments = args;
		app = new App(Arguments);
		app.Run();
	}

	public static void BeforeStartPart()
	{
		LogHelper.Info("---appBeforeStart--Beigin");
		SoftEncrypt();
		InitColor();
		LogHelper.Info("SoftEncrypt");
		CPUConfig();
		LogHelper.Info("CPUConfig");
		CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
		if (!AccessManagerHelper.LoadAccessInfo())
		{
			LogHelper.objLog.Error("权限配置文件异常");
			UILogManager.logCreate("错误", AppLocalizationService.GetLang("权限配置文件异常"), false, true);
			throw new Exception("权限配置异常");
		}
		LogHelper.Info("GetSolutionTakeState");
		if (!SevSolution.GetSolutionTakeState())
		{
			LogHelper.Info("StartNewInstance");
			SevSolution.StartNewInstance();
		}
		Ioc.Set<IApplicationOperation>(new ApplicationOperation());
	}

	public static void BeforeStartMian()
	{
		InitMainWindow();
		LogHelper.Info("InitMainWindow--end");
	}

	public static void AppBeforStart()
	{
		LogHelper.Info("appBeforeStart--Beigin");
		LogHelper.Info("Main Program Start");
		UILogManager.logCreate("信息", AppLocalizationService.GetLang("主界面程序启动"), false, true);
		LogHelper.Info("StartServerApp");
		LogHelper.Info("SoftEncrypt");
		SoftEncrypt();
		LogHelper.Info("InitMq");
		LogHelper.Info("CPUConfig");
		CPUConfig();
		LogHelper.Info("InitMainWindow");
		InitMainWindow();
		LogHelper.Info("appBeforeStart--end");
	}

	public static void InitMainWindow()
	{
		MainData = new MainWindowData();
		MainData.PreLoad();
		LogHelper.Info("InitServer");
		ServerManager.Instance.InitServer(TitleMenueItemData.GetToolFunctionSources);
		NameValueItem.logManager = (ILogManager)LogUIBridge.GetInstance();
	}

	public static void ReInitData()
	{
		ServerManager.Instance.InitServer(TitleMenueItemData.GetToolFunctionSources);
		LogHelper.Info("GetSolutionTakeState");
		if (!SevSolution.GetSolutionTakeState())
		{
			LogHelper.Info("StartNewInstance");
			SevSolution.StartNewInstance();
		}
	}

	internal static void AppAfterStart()
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Invalid comparison between Unknown and I4
		LogHelper.Info("AppAfterStart-------begin");
		bool flag = false;
		if (Arguments != null && Arguments.Length != 0)
		{
			string text = Arguments[0];
			Arguments = null;
			if (!string.IsNullOrEmpty(text) && File.Exists(text) && Path.GetExtension(text) == "." + AppFileExtension.Solution)
			{
				flag = true;
				if (!SystemConfigManager.IsAutoLoad() && !MainData.SoftWareData.IsAutoLoadLast)
				{
					ProjectManager.GetInstance().LoadSolution(text, isGuid: false, null, null, isRemoteMode: false, isFromAppStart: true);
				}
				else
				{
					SevMessageBox.Show(AppLocalizationService.GetLang("Auto_load_case"), MessageIcons.Warning, MessageButtons.NoButton, 500u);
				}
			}
		}
		LogHelper.Info("AppAfterStart-------mid");
		AccessUser loginUser = CodeManager.GetInstance().GetLoginUser();
		if (!flag && GuideHelper.IsGuideWindowShow() && !SystemConfigManager.IsAutoLoad() && !IsSdkMode() && !((ISevSolution)SevSolution.Instance).IsTakeOver && (int)loginUser != 3)
		{
			LogHelper.Info("AppAfterStart-------GuideWindow---begin");
			GuideWindow win = null;
			object obj = WecPage(out win);
			LogHelper.Info("AppAfterStart-------GuideWindow---end");
			if (Application.Current.Dispatcher != ((DispatcherObject)(object)win).Dispatcher)
			{
				((DispatcherObject)(object)win).Dispatcher.InvokeShutdown();
			}
			LogHelper.Debug("GuideWindowShow close return value " + obj);
		}
		ToolBoxData.ChangePriorityByInfo();
		SoftWareData.SetAutoLaunchAccess();
		MainData.IsNormalMode = int.Parse(ConfigurationHelper.GetConfig("RunningMode")) != 1;
		string config = ConfigurationHelper.GetConfig("IsIgnoreGlobalModule");
		((ISevSolution)SevSolution.Instance).IsIgnoreGlobalModule = config == null || config == "1";
		// 原件此处初始化 FrontendUI.Design.Helper.SolutionFileHelper（原厂 .sol 方案文件读写入口）。
		// v2 方案文件按自有 JSON 结构持久化，不接入 FrontendUI.Design，故不执行该初始化。
		((ISevSolution)SevSolution.Instance).IsClearLastExecuteResult = SystemConfigManager.Instance.IsClearLastExecuteResult;
		ImageViewBox.IsDirectDownSampling = SystemConfigManager.Instance.IsDirectDownSampling;
		SevSolution.IsCallBackCacheEnable = SystemConfigManager.Instance.IsCallBackCacheEnable;
		if (SevSolution.IsCallBackCacheEnable)
		{
			SevSolution.ExpandCallBackQueueLength(SystemConfigManager.Instance.CallBackQueueLength);
		}
		else
		{
			SevSolution.ShutDownCallBackQueue();
		}
		LogHelper.Info("AppAfterStart-------end");
	}

	internal static void ConfigZoomIndex()
	{
		MainData.ConfigZoomIndex = double.Parse(ConfigurationHelper.GetConfig("ZoomIndex"));
	}

	public static object WecPage()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		GuideWindow val = new GuideWindow();
		((FrameworkElement)(object)val).DataContext = ProjectManager.GetInstance();
		((FrameworkElement)(object)val).SetBinding(GuideWindow.RecentlySolutionsProperty, (BindingBase)new Binding("RecentlySolutions")
		{
			Mode = BindingMode.OneWay
		});
		((FrameworkElement)(object)val).SetBinding(GuideWindow.OpenSolutionCommandProperty, (BindingBase)new Binding("OpenSolutionCommand"));
		return ((BaseWindow)(object)val).ShowDialog();
	}

	public static object WecPage(out GuideWindow win)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		GuideWindow val = new GuideWindow();
		((FrameworkElement)(object)val).DataContext = ProjectManager.GetInstance();
		((FrameworkElement)(object)val).SetBinding(GuideWindow.RecentlySolutionsProperty, (BindingBase)new Binding("RecentlySolutions")
		{
			Mode = BindingMode.OneWay
		});
		((FrameworkElement)(object)val).SetBinding(GuideWindow.OpenSolutionCommandProperty, (BindingBase)new Binding("OpenSolutionCommand"));
		win = val;
		return ((BaseWindow)(object)val).ShowDialog();
	}

	internal static void InitLang()
	{
		string langParm = AppLocalizationService.GetLangParm();
		try
		{
			((ResourceDictionary)(object)LocalizationResourceDictionary.Instance).Source = new Uri("pack://SiteOfOrigin:,,,/Lang/" + langParm + ".xaml", UriKind.Absolute);
		}
		catch (Exception)
		{
		}
	}

	internal static void InitColor()
	{
		try
		{
			ColorThemesResourceDictionary.GetInstance();
		}
		catch (Exception)
		{
		}
	}

	public static bool IsCancelClose()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		if (IsSdkMode())
		{
			Application.Current.MainWindow.Visibility = Visibility.Collapsed;
			return true;
		}
		if ((int)CodeManager.GetInstance().GetLoginUser() == 3)
		{
			return false;
		}
		if (ConfigurationHelper.GetConfig("CloseSoftwarePasswordEnabled") == "1")
		{
			SoftWareData.LoadSoftwaraSet();
			AccesssCodeCheck val = new AccesssCodeCheck();
			((Window)(object)val).Title = AppLocalizationService.GetLang("验证关闭软件密码");
			bool bEnable = false;
			string code = "";
			SoftWareData.GetCloseSoftwareCode(out bEnable, out code);
			val.AccessAdministatorCode = code;
			if (((BaseWindow)(object)val).ShowDialog() == false)
			{
				return true;
			}
		}
		if (ConfigurationHelper.GetConfig("IsNotifyRunBackground") == "0")
		{
		}
		if (ConfigurationHelper.GetConfig("IsRunBackground") == "0" && SaveSolTip())
		{
			return true;
		}
		if (IsThirdSoftwareRun())
		{
			if (ConfigurationHelper.GetConfig("IsRunBackground") == "0")
			{
				SevMessageBox.Show("Lang_DevlopmentAndRunBackground", MessageIcons.None, isTranslate: true);
				return true;
			}
			SevMessageBox.Show("Lang_DevelopmentReloadSolution", MessageIcons.None, isTranslate: true);
		}
		return false;
	}

	public static void StartupSevFrontendWindowOnLinux()
	{
		MainData.IsShowProgressMask = false;
		if (!RemoteOperate.IsRemoteMode || ConfigurationHelper.GetConfig("IsRunBackground") == "1")
		{
			return;
		}
		string lang = AppLocalizationService.GetLang("ControlMessage");
		if (SevMessageBox.Show(lang, MessageButtons.YesOrNo, MessageIcons.Question) != DialogResult.Yes)
		{
			return;
		}
		string config = ConfigurationHelper.GetConfig("ServerSetting");
		if (config != null)
		{
			int num = ServerSDKAPI.StartupSevFrontendWindowOnLinux(config);
			LogHelper.Info("ServerSDKAPI.StartupVmFrontendWindowOnLinux返回值：" + $"0x{num:x2}");
			if (num != 0)
			{
				SevMessageBox.Show(ErrorCodeInfo.GetErrorInfo(num), MessageIcons.Error);
			}
		}
	}

	private static bool SaveSolTip()
	{
		bool flag = false;
		return ProjectManager.GetInstance().SolutionSaveCheck();
	}

	private static void CPUConfig()
	{
		try
		{
			string config = ConfigurationHelper.GetConfig("ProcessorAffinity");
			if (config != "0")
			{
				Process.GetCurrentProcess().ProcessorAffinity = (IntPtr)Convert.ToInt32(config, 2);
			}
		}
		catch (Exception ex)
		{
			SevMessageBox.Show("Lang_ProcessorAffinityFail", ex.Message, MessageIcons.Error);
		}
	}

	internal static void SoftEncrypt()
	{
		try
		{
			if (CodeManager.GetInstance().IsUseSoftEncrypt())
			{
				SystemConfigManager.Instance.IsSoftEncrypt = true;
				SystemConfigManager.Instance.StrEncryptType = AppLocalizationService.GetLang("软件期限");
				return;
			}
			SystemConfigManager.Instance.IsSoftEncrypt = false;
			if (RemoteOperate.IsRemoteMode)
			{
				SystemConfigManager.Instance.StrEncryptType = AppLocalizationService.GetLang("设备型号");
			}
			else
			{
				SystemConfigManager.Instance.StrEncryptType = AppLocalizationService.GetLang("加密狗");
			}
		}
		catch (Exception ex)
		{
			SevMessageBox.Show("Lang_StartErr", "Lang_CfgAbnormal", MessageIcons.Error, isTranslate: true);
			LogHelper.Info("启用软加密异常:" + ex.Message);
			Environment.Exit(0);
		}
	}

	public static bool IsNeedStartAuth(int ErrorCode)
	{
		if (ErrorCode == -536869115 || ErrorCode == -536869113)
		{
			return true;
		}
		return false;
	}

	public static bool IsNeedRemind()
	{
		// 授权到期提醒按既定决定不实现（加密狗/软授权未接入）。
		return false;
	}

	private static int GetAuthTime()
	{
		// 授权时间查询依赖原厂 EncryptAPI（加密狗），按既定决定不实现。
		return 0;
	}

	public static void StartAuthActivation()
	{
		throw new NotSupportedException("授权激活工具（SoftEncryptActive）按既定决定不实现。");
	}

	public static void SetAuthToolLanguage(bool isChinese)
	{
		string path = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "Tools\\AuthActiveTool\\cfg\\LocalConfig.ini";
		if (!File.Exists(path))
		{
			return;
		}
		string[] array = File.ReadAllLines(path);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Contains("Language"))
			{
				if (isChinese)
				{
					array[i] = "Language=1";
				}
				else
				{
					array[i] = "Language=0";
				}
				break;
			}
		}
		File.WriteAllLines(path, array);
	}

	private static void AwakeServerAsProcess()
	{
		try
		{
			string serverExecutable = PlatformIdentity.GetOwnPath(PlatformIdentity.ServerExecutableRelativePath);
			Process ownServer = PlatformIdentity.FindOwnProcess(PlatformIdentity.ServerProcessName);
			if (ownServer != null)
			{
				using (ownServer)
				{
					SunEyeVisionServerProcessID = ownServer.Id;
				}
				return;
			}
			ProcessStartInfo processStartInfo = new ProcessStartInfo(serverExecutable, "-d");
			processStartInfo.CreateNoWindow = true;
			processStartInfo.UseShellExecute = false;
			processStartInfo.RedirectStandardOutput = true;
			Process process = Process.Start(processStartInfo);
			SunEyeVisionServerProcessID = process.Id;
		}
		catch (Exception ex)
		{
			LogHelper.Debug("启动服务asexe失败:" + ex.Message);
			Environment.Exit(0);
		}
	}

	private static void AwakeServer()
	{
		try
		{
			string serviceName = PlatformIdentity.ServerWindowsServiceName;
			LogHelper.Debug("判断服务是否存在");
			if (!ServiceManager.ServiceIsExisted(serviceName))
			{
				LogHelper.Debug("判断服务不存在，安装服务");
				ServiceManager.InstallService();
			}
			else if (!ServiceManager.CheckServiceDirectory(serviceName))
			{
				LogHelper.Debug("路径不一致重装服务");
				ServiceManager.InstallService();
			}
			for (int i = 0; i < 20; i++)
			{
				Thread.Sleep(50);
				if (ServiceManager.ServiceIsExisted(serviceName))
				{
					LogHelper.Debug("服务安装完毕");
					break;
				}
			}
			LogHelper.Debug("开始启动服务");
			if (!ServiceManager.ServiceIsRunning(serviceName))
			{
				LogHelper.Debug("接口启动服务");
				ServiceManager.StartService(serviceName);
			}
			LogHelper.Debug("服务操作完毕");
		}
		catch (Exception ex)
		{
			LogHelper.Debug("启动服务失败");
			throw ex;
		}
	}

	internal static void StartServerApp()
	{
		Task.Run(() =>
		{
			try
			{
				string serverExecutable = PlatformIdentity.GetOwnPath(PlatformIdentity.ServerExecutableRelativePath);
				Process process = new Process();
				process.StartInfo.FileName = serverExecutable;
				process.StartInfo.WorkingDirectory = Path.GetDirectoryName(serverExecutable);
				process.Start();
			}
			catch (Exception ex)
			{
				LogHelper.Error("服务应用启动失败 :" + ex.Message);
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ServerAppStartFail"), ex.Message, MessageIcons.Error);
			}
		});
	}

	public static bool IsSdkMode()
	{
		if (Arguments != null && Arguments.Length != 0 && Arguments[0].Contains("tcp://"))
		{
			return true;
		}
		return false;
	}

	public static bool IsThirdSoftwareRun()
	{
		try
		{
			return ServerSDKManager.serverSDKManager.mSolutionManager.bIsThirdSoftwareRun();
		}
		catch
		{
			return false;
		}
	}

	internal static void CheckSecondaryDevelopmentProcessStarted()
	{
		if (IsThirdSoftwareRun())
		{
			Application.Current.Dispatcher.Invoke(() =>
			{
				SevMessageBox.Show("Lang_SecondaryDevelopmentProcessStarted", MessageIcons.Warning, isTranslate: true);
			});
		}
	}

	internal static void UpdateTitleBinding()
	{
		if (MainData.MenuToolSource is List<TitleMenueItemData> source)
		{
			IEnumerable<TitleMenueItemData> enumerable = source.Where((TitleMenueItemData x) => x.getCustomItemDataContextMethodName == "GetUnRedoStack");
			foreach (TitleMenueItemData item in enumerable)
			{
				object customItemData = item.CustomItemData;
			}
		}
		SoftWareData.StartSetParamModify();
		SoftWareData.StartSetParamAboutRender();
		SoftWareData.EnableWatchDog();
	}
}
