using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;

/// <summary>
/// 方案文件的保存、加载与关闭。
/// </summary>
/// <remarks>
/// 原厂方案文件由服务端整体序列化（<c>SolutionManager.SyncSaveSolution</c> /
/// <c>SyncLoadSolution</c> 只调导出并等回调，<c>SolutionManager.cs:274-325</c>），
/// 客户端不逐节点拼文件；模块的 <c>GetModel/ImportModel</c> 只服务撤销与模型导入。
/// 托管内核因此自己承担整体序列化：文件格式为本方 JSON（扩展名 <c>.Sev</c>），
/// 但入口、时序与完成回调（<c>nInfoType=17/20/832</c>）与原厂一致
/// （<c>CVmObjectBase.cs:699/726/1081</c>）。
/// 运行期数据（输入端口值、执行结果、IO 声明）不入文件：它们是本轮执行派生值。
/// </remarks>
public static partial class PlatformKernel
{
	/// <summary>平台回调类型：方案保存结束（<c>CVmObjectBase.delegateOutputCallBackFunc</c> case 17）。</summary>
	private const uint PlatformInfoSolutionSaveEnd = 17u;

	/// <summary>平台回调类型：方案加载结束（同文件 case 20）。</summary>
	private const uint PlatformInfoSolutionLoadEnd = 20u;

	/// <summary>平台回调类型：方案关闭（同文件 case 832）。</summary>
	private const uint PlatformInfoSolutionClosed = 832u;

	/// <summary>方案文件结构版本（变动即递增，不兼容旧版）。</summary>
	private const int SolutionSchemaVersion = 1;

	/// <summary>当前已加载/已保存的方案路径（<c>IMVS_GetSolutionPath</c> 数据源）。</summary>
	private static string currentSolutionPath = string.Empty;

	private static readonly JsonSerializerOptions SolutionJsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true,
		PropertyNameCaseInsensitive = true,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	/// <summary>保存方案（<c>SolutionManager.SaveSolution</c>，<c>SolutionManager.cs:295-325</c>）。</summary>
	public static int IMVS_SaveSolution(IntPtr handle, string strPath, string strPassWord, IntPtr pData, uint nDataLen)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (string.IsNullOrWhiteSpace(strPath))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		int code = SaveSolutionCore(strPath);
		// 原厂在保存结束时上报 IMVS_SOLUTION_SAVE_END_INFO（nStatus=0 表示成功）。
		NotifySolutionSaveEnd(strPath, code == IMVS_OK ? 0u : (uint)code);
		return code;
	}

	/// <summary>加载方案（<c>SolutionManager.LoadSolution/SyncLoadSolution</c>，<c>SolutionManager.cs:261-293</c>）。</summary>
	public static int IMVS_LoadSolution(IntPtr handle, string strPath, string strPassWord, bool bCheckSolFlag, bool bReportSilenceRunFlag)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (string.IsNullOrWhiteSpace(strPath))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		int code = LoadSolutionCore(strPath);
		NotifySolutionLoadEnd(strPath, code == IMVS_OK ? 0u : (uint)code);
		return code;
	}

	/// <summary>关闭方案（<c>SolutionManager.CloseSolution</c>，<c>SolutionManager.cs:488-497</c>）。</summary>
	public static int IMVS_CloseSolution(IntPtr handle)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			ClearSolutionCore();
		}
		NotifySolutionClosed();
		return IMVS_OK;
	}

	/// <summary>
	/// 取当前方案路径与密码（<c>SolutionManager.GetSolutionPath</c>，<c>SolutionManager.cs:733-777</c>）。
	/// 密码占位为空（无加密）。
	/// </summary>
	public static int IMVS_GetSolutionPath(IntPtr handle, uint nPathSize, IntPtr strSolPath, ref uint nRealPathSize, uint nPasswordSize, IntPtr strPassword, ref uint nRealPwdSize)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		string path;
		lock (Sync)
		{
			path = currentSolutionPath;
		}
		byte[] pathBytes = StringUtil.UTF8GetBytes(path);
		if (pathBytes.Length > nPathSize)
		{
			nRealPathSize = (uint)pathBytes.Length;
			return ImvsSdkDefine.IMVS_EC_PARAM_BUF_LEN;
		}
		if (pathBytes.Length > 0)
		{
			Marshal.Copy(pathBytes, 0, strSolPath, pathBytes.Length);
		}
		nRealPathSize = (uint)pathBytes.Length;
		_ = nPasswordSize;
		_ = strPassword;
		nRealPwdSize = 0u;
		return IMVS_OK;
	}

	private static int SaveSolutionCore(string path)
	{
		SolutionFileModel model = BuildSolutionModel();
		string fullPath;
		try
		{
			fullPath = Path.GetFullPath(path);
			string directory = Path.GetDirectoryName(fullPath);
			if (!string.IsNullOrEmpty(directory))
			{
				Directory.CreateDirectory(directory);
			}
			string json = JsonSerializer.Serialize(model, SolutionJsonOptions);
			string temporary = fullPath + ".tmp";
			File.WriteAllText(temporary, json, new UTF8Encoding(false));
			File.Move(temporary, fullPath, true);
		}
		catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
		{
			return ImvsSdkDefine.IMVS_EC_NOT_SUPPORT;
		}
		lock (Sync)
		{
			currentSolutionPath = fullPath;
		}
		return IMVS_OK;
	}

	private static int LoadSolutionCore(string path)
	{
		string fullPath;
		SolutionFileModel model;
		try
		{
			fullPath = Path.GetFullPath(path);
			if (!File.Exists(fullPath))
			{
				return ImvsSdkDefine.IMVS_EC_PARAM;
			}
			string json = File.ReadAllText(fullPath, Encoding.UTF8);
			model = JsonSerializer.Deserialize<SolutionFileModel>(json, SolutionJsonOptions);
		}
		catch (JsonException)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
		{
			return ImvsSdkDefine.IMVS_EC_NOT_SUPPORT;
		}
		if (model == null || model.SchemaVersion != SolutionSchemaVersion || model.Processes == null)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		lock (Sync)
		{
			ClearSolutionCore();
			uint maxNodeId = 999u;
			uint maxProcessId = 9999u;
			foreach (SolutionProcessModel process in model.Processes)
			{
				var kernelProcess = new KernelProcess
				{
					ProcessId = process.ProcessId,
					Name = process.Name ?? string.Empty,
					Guid = process.Guid ?? string.Empty,
					ModuleType = process.ModuleType,
					ExecuteCount = process.ExecuteCount,
					IntervalMs = process.IntervalMs == 0u ? 100u : process.IntervalMs
				};
				foreach (SolutionModuleModel module in process.Modules ?? new List<SolutionModuleModel>())
				{
					var kernelModule = new KernelModule
					{
						ParentNodeId = module.ParentNodeId,
						ProcessId = process.ProcessId,
						DisplayName = module.DisplayName ?? string.Empty,
						ModuleDllName = module.ModuleDllName ?? string.Empty,
						ModuleGuid = module.ModuleGuid ?? string.Empty,
						Enabled = module.Enabled,
						ExecuteCount = module.ExecuteCount,
						SelectedImagePath = module.SelectedImagePath ?? string.Empty
					};
					foreach (uint predecessor in module.PredecessorIds ?? new List<uint>())
					{
						kernelModule.PredecessorIds.Add(predecessor);
					}
					foreach (KeyValuePair<string, string> pair in module.StringParams ?? new Dictionary<string, string>())
					{
						kernelModule.StringParams[pair.Key] = pair.Value;
					}
					foreach (KeyValuePair<string, string> pair in module.BinaryParams ?? new Dictionary<string, string>())
					{
						kernelModule.BinaryParams[pair.Key] = Convert.FromBase64String(pair.Value);
					}
					foreach (string imagePath in module.ImageSourcePaths ?? new List<string>())
					{
						kernelModule.ImageSourcePaths.Add(imagePath);
					}
					// 模块 ID 即字典键（原厂 IMVS_MODULE_INFO.nNodeID），KernelModule 不另存一份。
					Modules[module.NodeId] = kernelModule;
					kernelProcess.ModuleIds.Add(module.NodeId);
					maxNodeId = Math.Max(maxNodeId, module.NodeId);
				}
				Processes[kernelProcess.ProcessId] = kernelProcess;
				maxProcessId = Math.Max(maxProcessId, kernelProcess.ProcessId);
			}
			nextNodeId = maxNodeId + 1u;
			nextProcessId = maxProcessId + 1u;
			currentSolutionPath = fullPath;
		}
		return IMVS_OK;
	}

	/// <summary>清空方案级模型：先停连续运行线程，再清流程、模块、订阅与路径。</summary>
	private static void ClearSolutionCore()
	{
		foreach (KernelProcess process in Processes.Values)
		{
			process.StopRequested = true;
			System.Threading.Thread worker = process.Worker;
			if (worker != null && worker.IsAlive && worker != System.Threading.Thread.CurrentThread)
			{
				worker.Join(1000);
			}
			process.Worker = null;
			process.IsRunning = false;
		}
		Processes.Clear();
		Modules.Clear();
		Subscriptions.Clear();
		ContainerRelates.Clear();
		currentSolutionPath = string.Empty;
	}

	private static SolutionFileModel BuildSolutionModel()
	{
		var model = new SolutionFileModel
		{
			SchemaVersion = SolutionSchemaVersion,
			SavedAt = DateTime.UtcNow.ToString("O"),
			Processes = new List<SolutionProcessModel>()
		};
		lock (Sync)
		{
			foreach (KernelProcess process in Processes.Values)
			{
				var processModel = new SolutionProcessModel
				{
					ProcessId = process.ProcessId,
					Name = process.Name,
					Guid = process.Guid,
					ModuleType = process.ModuleType,
					ExecuteCount = process.ExecuteCount,
					IntervalMs = process.IntervalMs,
					Modules = new List<SolutionModuleModel>()
				};
				foreach (uint moduleId in process.ModuleIds)
				{
					if (!Modules.TryGetValue(moduleId, out KernelModule module))
					{
						continue;
					}
					var moduleModel = new SolutionModuleModel
					{
						NodeId = moduleId,
						ParentNodeId = module.ParentNodeId,
						DisplayName = module.DisplayName,
						ModuleDllName = module.ModuleDllName,
						ModuleGuid = module.ModuleGuid,
						Enabled = module.Enabled,
						ExecuteCount = module.ExecuteCount,
						PredecessorIds = new List<uint>(module.PredecessorIds),
						StringParams = new Dictionary<string, string>(module.StringParams, StringComparer.OrdinalIgnoreCase),
						BinaryParams = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
						ImageSourcePaths = new List<string>(module.ImageSourcePaths),
						SelectedImagePath = module.SelectedImagePath
					};
					foreach (KeyValuePair<string, byte[]> pair in module.BinaryParams)
					{
						moduleModel.BinaryParams[pair.Key] = pair.Value == null ? string.Empty : Convert.ToBase64String(pair.Value);
					}
					processModel.Modules.Add(moduleModel);
				}
				model.Processes.Add(processModel);
			}
		}
		return model;
	}

	private static void NotifySolutionSaveEnd(string path, uint status)
	{
		int size = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_SOLUTION_SAVE_END_INFO));
		IntPtr block = Marshal.AllocHGlobal(size);
		try
		{
			var info = new ImvsSdkDefine.IMVS_SOLUTION_SAVE_END_INFO
			{
				nClientType = 0u,
				nStatus = status,
				strSolPath = StringUtil.UTF8GetFixLenBytes(path ?? string.Empty, 780),
				nReserved = new uint[4]
			};
			Marshal.StructureToPtr(info, block, false);
			CVmObjectBase.DispatchPlatformCallback(PlatformInfoSolutionSaveEnd, block, (uint)size);
		}
		finally
		{
			Marshal.FreeHGlobal(block);
		}
	}

	private static void NotifySolutionLoadEnd(string path, uint status)
	{
		int size = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_SOLUTION_LOAD_END_INFO));
		IntPtr block = Marshal.AllocHGlobal(size);
		try
		{
			var info = new ImvsSdkDefine.IMVS_SOLUTION_LOAD_END_INFO
			{
				nClientType = 0u,
				nStatus = status,
				strSolPath = StringUtil.UTF8GetFixLenBytes(path ?? string.Empty, 780),
				nReserved = new uint[4]
			};
			Marshal.StructureToPtr(info, block, false);
			CVmObjectBase.DispatchPlatformCallback(PlatformInfoSolutionLoadEnd, block, (uint)size);
		}
		finally
		{
			Marshal.FreeHGlobal(block);
		}
	}

	private static void NotifySolutionClosed()
	{
		int size = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_CLOSE_SOLUTION_STATUS_INFO));
		IntPtr block = Marshal.AllocHGlobal(size);
		try
		{
			var info = new ImvsSdkDefine.IMVS_CLOSE_SOLUTION_STATUS_INFO
			{
				nClientType = 0,
				nReserved = new uint[4]
			};
			Marshal.StructureToPtr(info, block, false);
			CVmObjectBase.DispatchPlatformCallback(PlatformInfoSolutionClosed, block, (uint)size);
		}
		finally
		{
			Marshal.FreeHGlobal(block);
		}
	}

	private sealed class SolutionFileModel
	{
		public int SchemaVersion { get; set; }

		public string SavedAt { get; set; } = string.Empty;

		public List<SolutionProcessModel> Processes { get; set; } = new List<SolutionProcessModel>();
	}

	private sealed class SolutionProcessModel
	{
		public uint ProcessId { get; set; }

		public string Name { get; set; } = string.Empty;

		public string Guid { get; set; } = string.Empty;

		public uint ModuleType { get; set; }

		public uint ExecuteCount { get; set; }

		public uint IntervalMs { get; set; } = 100u;

		public List<SolutionModuleModel> Modules { get; set; } = new List<SolutionModuleModel>();
	}

	private sealed class SolutionModuleModel
	{
		public uint NodeId { get; set; }

		public uint ParentNodeId { get; set; }

		public string DisplayName { get; set; } = string.Empty;

		public string ModuleDllName { get; set; } = string.Empty;

		public string ModuleGuid { get; set; } = string.Empty;

		public bool Enabled { get; set; } = true;

		public int ExecuteCount { get; set; }

		public List<uint> PredecessorIds { get; set; } = new List<uint>();

		public Dictionary<string, string> StringParams { get; set; } = new Dictionary<string, string>();

		/// <summary>二进制参数（含 UI 参数 <c>Position</c>/<c>SourceIndex*</c>/<c>TargetIndex*</c>），Base64 编码。</summary>
		public Dictionary<string, string> BinaryParams { get; set; } = new Dictionary<string, string>();

		public List<string> ImageSourcePaths { get; set; } = new List<string>();

		public string SelectedImagePath { get; set; } = string.Empty;
	}
}
