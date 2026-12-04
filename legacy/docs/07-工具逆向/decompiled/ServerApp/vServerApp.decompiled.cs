using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using ServerBackgroundApp.Server;
using TaskScheduler;
using VisionMasterServerApp.Dump;

[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: AssemblyProduct("vServerApp")]
[assembly: TargetFramework(".NETFramework,Version=v4.5", FrameworkDisplayName = ".NET Framework 4.5")]
[assembly: AssemblyTitle("vServerApp")]
[assembly: AssemblyDescription("vServerApp")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("HikVision")]
[assembly: ComVisible(false)]
[assembly: AssemblyCopyright("Copyright ©  HikVision 2018")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: CompilationRelaxations(8)]
[assembly: Guid("f9ead4a9-5d47-44e5-9bc6-8ff42e3ca6d8")]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations | DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints | DebuggableAttribute.DebuggingModes.EnableEditAndContinue)]
[assembly: AssemblyVersion("1.0.0.0")]
namespace VisionMasterServerApp.Dump
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public delegate void EventCallBack(IntPtr eventInfo);
	public struct DumpHelperEvent
	{
		public uint nEventCode;

		public uint nErrorCode;

		public IntPtr chProcessName;

		public IntPtr chErrorInfo;

		public IntPtr chDumpFilePath;
	}
	public enum EventCode
	{
		AddProcess,
		RemoveProcess,
		Crash,
		ProcessNumChanged
	}
	public class DbgInterface
	{
		private const string dllPath = "..\\PublicFile\\x64\\DbgHelper.dll";

		[DllImport("..\\PublicFile\\x64\\DbgHelper.dll", EntryPoint = "DBGHelper_Init")]
		public static extern int Init();

		[DllImport("..\\PublicFile\\x64\\DbgHelper.dll", EntryPoint = "DBGHelper_DeInit")]
		public static extern int DeInit();

		[DllImport("..\\PublicFile\\x64\\DbgHelper.dll", EntryPoint = "DBGHelper_AddWatchedProcessName")]
		public static extern int AddWatchedProcessName(IntPtr pName, int nLen);

		[DllImport("..\\PublicFile\\x64\\DbgHelper.dll", EntryPoint = "DBGHelper_AddWatchedProcessPID")]
		public static extern int AddWatchedProcessPID(int nPid);

		[DllImport("..\\PublicFile\\x64\\DbgHelper.dll", EntryPoint = "DBGHelper_SetDumpType")]
		public static extern int SetDumpType(int nType);

		[DllImport("..\\PublicFile\\x64\\DbgHelper.dll", EntryPoint = "DBGHelper_SetEventCallBack")]
		public static extern int SetCallBack(EventCallBack fnCrash);
	}
	public class DumpHelper
	{
		private static DumpHelper instance = null;

		public bool IsInit = false;

		private EventCallBack EventInfoCallBack;

		private static object lockobj = new object();

		public bool IsMonitorDevelopment { get; private set; }

		public static Action BeforeEnvironmentExitFunc { get; set; }

		public static DumpHelper Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new DumpHelper();
				}
				return instance;
			}
		}

		private DumpHelper()
		{
			IsMonitorDevelopment = false;
		}

		public void Init()
		{
			try
			{
				BeforeEnvironmentExitFunc = null;
				bool result = false;
				if (!bool.TryParse(ConfigurationManager.AppSettings["DumpEnable"], out result))
				{
					result = false;
				}
				if (!result)
				{
					IsInit = false;
					return;
				}
				DbgInterface.Init();
				IsInit = true;
				int result2 = 0;
				if (!int.TryParse(ConfigurationManager.AppSettings["DumpType"], out result2))
				{
					result2 = 0;
				}
				DbgInterface.SetDumpType(result2);
				EventInfoCallBack = GetInfo;
				DbgInterface.SetCallBack(EventInfoCallBack);
				string text = ConfigurationManager.AppSettings["DumpProcesses"];
				string[] array = text.Split(';');
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					if (!string.IsNullOrWhiteSpace(text2))
					{
						IntPtr intPtr = Marshal.StringToCoTaskMemAuto(text2);
						DbgInterface.AddWatchedProcessName(intPtr, text2.Length);
						Marshal.FreeCoTaskMem(intPtr);
					}
				}
				bool result3 = false;
				bool.TryParse(ConfigurationManager.AppSettings["MonitorDevelopment"], out result3);
				IsMonitorDevelopment = result3;
			}
			catch
			{
				IsInit = false;
			}
		}

		public void AddWatchedProcessPID(int pid)
		{
			if (IsInit)
			{
				DbgInterface.AddWatchedProcessPID(pid);
			}
		}

		public static void GetInfo(IntPtr eventInfoPtr)
		{
			if (!(eventInfoPtr != IntPtr.Zero))
			{
				return;
			}
			DumpHelperEvent dumpHelperEvent = (DumpHelperEvent)Marshal.PtrToStructure(eventInfoPtr, typeof(DumpHelperEvent));
			if (dumpHelperEvent.nEventCode == 3)
			{
				string text = Marshal.PtrToStringUni(dumpHelperEvent.chProcessName);
				if (text.Length == 0)
				{
					ExitThread();
				}
			}
		}

		public static void ExitThread()
		{
			if (BeforeEnvironmentExitFunc != null)
			{
				BeforeEnvironmentExitFunc();
			}
			Task.Run(() =>
			{
				Thread.Sleep(100);
				DbgInterface.DeInit();
				Environment.Exit(0);
			});
		}
	}
}
namespace ServerBackgroundApp
{
	public class VisionMasterServerForm : Form
	{
		public delegate void delegateCheckVM();

		public delegateCheckVM checkVM;

		public bool isIconshow = true;

		private static string dyExeName = "VisionMaster";

		private static string dyServerName = "";

		public string exeName = "..\\VisionMaster.exe";

		public string processName = "VisionMaster";

		public List<int> KeepAliveTargetPid = new List<int>();

		private IContainer components = null;

		private string icopath = "\\Resources\\Server.ico";

		private NotifyIcon VisionMasterServer;

		private ContextMenuStrip contextMenuStrip1;

		private ToolStripMenuItem 接管ToolStripMenuItem;

		private ToolStripMenuItem 退出ToolStripMenuItem;

		public string ExeName
		{
			get
			{
				dyExeName = CheckVMName();
				return dyExeName;
			}
		}

		public string ServerName
		{
			get
			{
				if (string.IsNullOrEmpty(dyServerName))
				{
					dyServerName = GetServerName();
				}
				return dyServerName;
			}
		}

		[DllImport("user32.dll")]
		public static extern int ShowWindow(IntPtr hwnd, int nCmdShow);

		[DllImport("User32.dll")]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("User32.dll")]
		private static extern int SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

		public VisionMasterServerForm()
		{
			InitializeComponent();
		}

		private void OnBeforeEnvironmentExit()
		{
			VisionMasterServer.Visible = false;
		}

		private void Init()
		{
			SetAutoRun();
			DumpHelper.Instance.Init();
			DumpHelper.BeforeEnvironmentExitFunc = OnBeforeEnvironmentExit;
			checkVM = CheckVM;
			Task.Run(() =>
			{
				while (true)
				{
					Invoke(checkVM);
					CheckTargetPid();
					Thread.Sleep(500);
				}
			});
		}

		public uint LoadCfgCurValue(string valueName)
		{
			uint result = 0u;
			try
			{
				string text = "..\\" + ExeName + ".cfg";
				if (!File.Exists(text))
				{
					text = "..\\VisionMaster.cfg";
				}
				XDocument xDoc = XDocument.Load(text);
				XElement element = GetElement(xDoc, valueName, "CurValue");
				if (element != null)
				{
					result = Convert.ToUInt32(element.Value);
				}
			}
			catch (Exception)
			{
				result = 0u;
			}
			return result;
		}

		private XElement GetElement(XDocument xDoc, string nodeName, string propertyName)
		{
			if (xDoc.Root == null)
			{
				return null;
			}
			return xDoc.Root.Elements().SingleOrDefault((XElement p) => p.Name == nodeName)?.Elements().SingleOrDefault((XElement p) => p.Name == propertyName);
		}

		private void SetAutoRun()
		{
			TaskSchedulerClass taskSchedulerClass = new TaskSchedulerClass();
			taskSchedulerClass.Connect();
			ITaskFolder folder = taskSchedulerClass.GetFolder("\\");
			try
			{
				folder.DeleteTask(ExeName + "ServerAppAutoStart", 0);
			}
			catch
			{
			}
		}

		private void CheckVM()
		{
			CheckVMExe();
			CheckVMName();
		}

		private void CheckVMExe()
		{
			try
			{
				Process[] processesByName = Process.GetProcessesByName(processName);
				if (processesByName.Length > 0)
				{
					contextMenuStrip1.Items[0].Enabled = false;
					VisionMasterServer.Visible = true;
				}
				else
				{
					contextMenuStrip1.Items[0].Enabled = true;
					VisionMasterServer.Visible = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, ExeName + "检测错误");
			}
		}

		private void CheckVMServer()
		{
			try
			{
				if (ServerManager.ServiceIsRunning(ServerName) && isIconshow)
				{
					VisionMasterServer.Visible = true;
				}
				else
				{
					VisionMasterServer.Visible = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, ServerName + "检测错误");
			}
		}

		private void CheckTargetPid()
		{
			if (KeepAliveTargetPid.Count == 0)
			{
				return;
			}
			foreach (int item in KeepAliveTargetPid)
			{
				try
				{
					if (null != Process.GetProcessById(item))
					{
						return;
					}
				}
				catch (Exception)
				{
				}
			}
			Environment.Exit(0);
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			FormBorderStyle = FormBorderStyle.None;
			Visible = false;
			Init();
		}

		private void Form1_Resize(object sender, EventArgs e)
		{
			if (WindowState == FormWindowState.Minimized)
			{
				Visible = false;
				VisionMasterServer.Visible = true;
			}
		}

		private void notifyIcon1_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				Process[] processesByName = Process.GetProcessesByName(processName);
				if (processesByName != null && processesByName.FirstOrDefault() != null)
				{
					ShowWindow(processesByName.FirstOrDefault().MainWindowHandle, 1);
					SetForegroundWindow(processesByName.FirstOrDefault().MainWindowHandle);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "显示主界面错误");
			}
		}

		private void 退出ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				Process[] processesByName = Process.GetProcessesByName(processName);
				if (processesByName.Length > 0)
				{
					processesByName[0].Kill();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "退出错误");
			}
		}

		private void 接管ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				Process process = new Process();
				process.StartInfo.FileName = exeName;
				process.StartInfo.WorkingDirectory = AppDomain.CurrentDomain.SetupInformation.ApplicationBase.Replace(ServerName + "App", "");
				process.Start();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "显示主界面错误");
			}
		}

		private void VisionMasterServerForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			VisionMasterServer.Visible = false;
		}

		private void VisionMasterServerForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			VisionMasterServer.Visible = false;
		}

		private bool ServerAppLogoState()
		{
			string text = Application.StartupPath.Replace(ServerName + "App", ExeName + ".cfg");
			if (!File.Exists(text))
			{
				text = Application.StartupPath.Replace(ServerName + "App", "VisionMaster.cfg");
			}
			if (!File.Exists(text))
			{
				return isIconshow = true;
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(text);
			XmlNode xmlNode = xmlDocument.DocumentElement.SelectSingleNode("//IsHideServerAppLOGO");
			if (xmlNode == null)
			{
				return isIconshow = true;
			}
			isIconshow = ((xmlNode.InnerText == "true" || xmlNode.InnerText == "True") ? true : false);
			return isIconshow;
		}

		private string CheckVMName()
		{
			string text = "VisionMaster";
			string path = "..\\VisionMaster.exe";
			if (File.Exists("..\\myLibs\\Librarys.Config"))
			{
				string[] array = File.ReadAllLines("..\\myLibs\\Librarys.Config");
				text = array[array.Length - 1].Substring(0, array[array.Length - 1].Length - 4);
				path = "..\\" + text + ".exe";
			}
			if (!File.Exists(path))
			{
				DirectoryInfo directoryInfo = new DirectoryInfo("..\\");
				IEnumerable<FileInfo> enumerable = directoryInfo.EnumerateFiles();
				foreach (FileInfo item in enumerable)
				{
					if (item.Extension.ToLower() == ".config" && !item.Name.ToLower().EndsWith(".exe_temp.config") && CheckConfig(item.FullName))
					{
						text = ((item.Extension == ".config") ? item.Name.Replace(".exe.config", "") : item.Name.Replace(".exe.Config", ""));
						path = $"..\\{text}.exe";
						break;
					}
				}
			}
			processName = text;
			exeName = path;
			if (!VisionMasterServer.Text.Equals(processName))
			{
				VisionMasterServer.Text = processName;
			}
			return processName;
		}

		private string GetServerName()
		{
			string path = "..\\Server\\ServerConfiguration.ini";
			string result = "";
			List<string> list = new List<string>();
			StreamReader streamReader = new StreamReader(path, Encoding.Default);
			string text;
			while ((text = streamReader.ReadLine()) != null)
			{
				list.Add(text);
				if (text.Contains("ServiceName"))
				{
					string[] array = text.Trim().Split('=');
					if (array.Length > 1)
					{
						result = array[1].Trim();
					}
				}
			}
			streamReader.Close();
			return result;
		}

		private bool CheckConfig(string path)
		{
			bool result = false;
			StreamReader streamReader = new StreamReader(path, Encoding.Default);
			string text;
			while ((text = streamReader.ReadLine()) != null)
			{
				if (text.Contains("LangSet"))
				{
					result = true;
					break;
				}
			}
			streamReader.Close();
			return result;
		}

		protected override void WndProc(ref Message m)
		{
			base.WndProc(ref m);
			if (m.Msg == 2048)
			{
				int num = (int)m.LParam;
				if (DumpHelper.Instance.IsInit && DumpHelper.Instance.IsMonitorDevelopment)
				{
					DumpHelper.Instance.AddWatchedProcessPID(num);
				}
				else
				{
					KeepAliveTargetPid.Add(num);
				}
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ServerBackgroundApp.VisionMasterServerForm));
			this.VisionMasterServer = new System.Windows.Forms.NotifyIcon(this.components);
			this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.接管ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.退出ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			System.IO.DirectoryInfo directoryInfo = new System.IO.DirectoryInfo(System.Windows.Forms.Application.StartupPath);
			string fileName = directoryInfo.Parent.FullName + this.icopath;
			this.VisionMasterServer.ContextMenuStrip = this.contextMenuStrip1;
			this.VisionMasterServer.Icon = new System.Drawing.Icon(fileName);
			this.VisionMasterServer.Text = this.ServerName;
			this.VisionMasterServer.Visible = this.ServerAppLogoState();
			this.VisionMasterServer.DoubleClick += new System.EventHandler(this.notifyIcon1_DoubleClick);
			this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.接管ToolStripMenuItem, this.退出ToolStripMenuItem });
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new System.Drawing.Size(153, 70);
			this.接管ToolStripMenuItem.Name = "接管ToolStripMenuItem";
			this.接管ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
			this.接管ToolStripMenuItem.Text = "打开(Open)";
			this.接管ToolStripMenuItem.Click += new System.EventHandler(this.接管ToolStripMenuItem_Click);
			this.退出ToolStripMenuItem.Name = "退出ToolStripMenuItem";
			this.退出ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
			this.退出ToolStripMenuItem.Text = "退出(Exit)";
			this.退出ToolStripMenuItem.Click += new System.EventHandler(this.退出ToolStripMenuItem_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(116, 22);
			base.ControlBox = false;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "ServerForm";
			base.ShowInTaskbar = false;
			this.Text = "vServerApp";
			base.WindowState = System.Windows.Forms.FormWindowState.Minimized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.VisionMasterServerForm_FormClosing);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.VisionMasterServerForm_FormClosed);
			base.Load += new System.EventHandler(this.Form1_Load);
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
	internal static class Program
	{
		[STAThread]
		private static void Main()
		{
			try
			{
				Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
				Process process = RunningInstance();
				if (process == null)
				{
					Application.EnableVisualStyles();
					Application.SetCompatibleTextRenderingDefault(defaultValue: false);
					Application.Run(new VisionMasterServerForm());
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "程序启动错误");
			}
		}

		private static Process RunningInstance()
		{
			Process currentProcess = Process.GetCurrentProcess();
			Process[] processesByName = Process.GetProcessesByName(currentProcess.ProcessName);
			Process[] array = processesByName;
			foreach (Process process in array)
			{
				if (process.Id != currentProcess.Id && Assembly.GetExecutingAssembly().Location.Replace("/", "\\") == currentProcess.MainModule.FileName)
				{
					return process;
				}
			}
			return null;
		}
	}
}
namespace ServerBackgroundApp.Server
{
	public class ServerManager
	{
		public enum IMVS_OUTPUT_PlATFORM_INFO_TYPE
		{
			IMVS_ENUM_OUTPUT_PlATFORM_INFO_SERVER = 10
		}

		public struct IMVS_OUTPUT_PLATFORM_INFO
		{
			public uint nInfoType;

			public IntPtr pData;

			public uint nDataSize;

			public uint nDataLen;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
			public uint[] nReserved;
		}

		public struct IMVS_SERVER_INFO
		{
			public uint nServerStatus;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
			public uint[] nReserved;
		}

		public struct IMVS_PLATFORM_BASIC_INFO
		{
			public uint nIp;

			public ushort nPort;

			public uint nNetAdapterIp;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
			public string strUserName;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
			public string strPassWord;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
			public string strVendorName;

			public uint nMacLow;

			public ushort nMacHigh;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
			public uint[] nReserved;
		}

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		public delegate void delegateOutputCallBack(IntPtr pstOutputPlatformInfo, IntPtr pUser);

		public delegate void ServerStatusCallBack(IMVS_SERVER_INFO moduleInfo);

		public const int IMVS_OK = 0;

		public const int IMVS_E_HANDLE = int.MinValue;

		public const int IMVS_E_PARAMETER = -2147483647;

		public const int IMVS_E_CALLORDER = -2147483646;

		public const int IMVS_E_RESOURCE = -2147483645;

		public const int IMVS_E_BUFOVER = -2147483644;

		public const int IMVS_E_UNSUPPORT = -2147483643;

		public const int IMVS_E_ZEROMQ = -2147483642;

		public const int IMVS_E_ALGORITHM = -2147483641;

		public const int IMVS_E_TINYXML = -2147483640;

		public const int IMVS_E_ASYNCLOG = -2147483639;

		public const int IMVS_E_DONGLE = -2147483638;

		public const int IMVS_E_UNKNOW = -2147483393;

		public const int IMVS_MAX_USERNAME_LENGTH = 16;

		public const int IMVS_MAX_PASSWORD_LENGTH = 16;

		public const int IMVS_MAX_VENDORNAME_LENGTH = 16;

		private static readonly ServerManager m_ServerManager;

		private bool _HaveInit = false;

		private IntPtr _imvsSdkServerHandle = IntPtr.Zero;

		private delegateOutputCallBack ServerInfoCallBack;

		public static ServerManager ImvsServerManager => m_ServerManager;

		public event ServerStatusCallBack OnServerStatusCallBack;

		static ServerManager()
		{
			m_ServerManager = new ServerManager();
		}

		private void ServerInfo_CallBack(IntPtr pStruct, IntPtr pUser)
		{
			IMVS_OUTPUT_PLATFORM_INFO iMVS_OUTPUT_PLATFORM_INFO = (IMVS_OUTPUT_PLATFORM_INFO)Marshal.PtrToStructure(pStruct, typeof(IMVS_OUTPUT_PLATFORM_INFO));
			uint nInfoType = iMVS_OUTPUT_PLATFORM_INFO.nInfoType;
			if (nInfoType == 10)
			{
				IMVS_SERVER_INFO moduleInfo = (IMVS_SERVER_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(IMVS_SERVER_INFO));
				if (null != OnServerStatusCallBack)
				{
					OnServerStatusCallBack(moduleInfo);
				}
			}
		}

		public static bool ServiceIsExisted(string serviceName)
		{
			ServiceController[] services = ServiceController.GetServices();
			ServiceController[] array = services;
			foreach (ServiceController serviceController in array)
			{
				if (serviceController.ServiceName == serviceName)
				{
					return true;
				}
			}
			return false;
		}

		public static bool ServiceIsRunning(string serviceName)
		{
			try
			{
				ServiceController serviceController = new ServiceController(serviceName);
				if (serviceController.Status != ServiceControllerStatus.Running && serviceController.Status != ServiceControllerStatus.StartPending)
				{
					return false;
				}
				return true;
			}
			catch
			{
				return false;
			}
		}

		public static bool StopService(string serviceName)
		{
			bool result = true;
			try
			{
				ServiceController serviceController = new ServiceController(serviceName);
				if (serviceController.Status == ServiceControllerStatus.Running || serviceController.Status == ServiceControllerStatus.StartPending)
				{
					serviceController.Stop();
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}
	}
	public class IPAddrConvert
	{
		public static string IntToString(long ipInt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append((ipInt >> 24) & 0xFF).Append(".");
			stringBuilder.Append((ipInt >> 16) & 0xFF).Append(".");
			stringBuilder.Append((ipInt >> 8) & 0xFF).Append(".");
			stringBuilder.Append(ipInt & 0xFF);
			return stringBuilder.ToString();
		}

		public static uint StringToInt(string ip)
		{
			char[] separator = new char[1] { '.' };
			string[] array = ip.Split(separator);
			return (uint.Parse(array[0]) << 24) | (uint.Parse(array[1]) << 16) | (uint.Parse(array[2]) << 8) | uint.Parse(array[3]);
		}
	}
}
namespace ServerApp.Properties
{
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[CompilerGenerated]
	[DebuggerNonUserCode]
	internal class Resources
	{
		private static ResourceManager resourceMan;

		private static CultureInfo resourceCulture;

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("ServerApp.Properties.Resources", typeof(Resources).Assembly);
					resourceMan = resourceManager;
				}
				return resourceMan;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return resourceCulture;
			}
			set
			{
				resourceCulture = value;
			}
		}

		internal Resources()
		{
		}
	}
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "12.0.0.0")]
	internal sealed class Settings : ApplicationSettingsBase
	{
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());

		public static Settings Default => defaultInstance;
	}
}
