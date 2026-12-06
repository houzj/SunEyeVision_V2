using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using System.Threading;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.PlatformRoundtripHarness;

/// <summary>
/// 平台两进程往返验证台（T6）：单 exe 双角色。
///
/// 服务端：配置驱动引擎与服务端启动（同宿主路径：StartServerByExe=1 + ServerSetting），
///   触发 CSevObjectBase 静态构造即完成 IMVS_CreateHandle(mode=1)，随后预建流程。
/// 客户端：显式 IMVS_CreateHandle(mode=2) 连接（RemoteBusiness=1 时业务命令投到对端），
///   依次执行模式 2 命令序列，每步打印返回码；非 0 记失败（ExitCode=1）。
///
/// 运行目录必须是 artifacts\Release\SunEyeVision\（引擎按 AppContext.BaseDirectory 扫描 Module(sp)）。
/// 配置（SunEyeVision.PlatformRoundtripHarness.dll.config）：
///   RemoteBusiness=1、StartServerByExe=1、ServerSetting=127.0.0.1:5556。
/// </summary>
internal static class Program
{
	private static int _failures;

	private static int Main(string[] args)
	{
		string role = GetArg(args, "--role") ?? "client";
		int port = int.TryParse(GetArg(args, "--port"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedPort) ? parsedPort : 5556;
		Log($"role={role} port={port}");
		try
		{
			if (role == "server")
			{
				return RunServer(port);
			}
			return RunClient(port, args);
		}
		catch (Exception ex)
		{
			Log("FATAL " + ex);
			return 2;
		}
	}

	/// <summary>服务端：配置驱动引擎初始化，再显式起模式 1 监听，预建流程，等待客户端跑完退出。</summary>
	private static int RunServer(int port)
	{
		// 触发 CSevObjectBase 静态构造（StartServerByExe=0 → 本地句柄，不起监听——
		// 双角色共用一份配置，监听由本角色显式建，避免客户端进程抢端口）。
		RuntimeHelpers.RunClassConstructor(typeof(CSevObjectBase).TypeHandle);

		// 显式起模式 1 监听（SevPlatformServer 独立于本地句柄，可后建）。
		ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO info = new ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO
		{
			nServerType = 0u,
			nHandleType = 1u,
			nPort = (ushort)port,
			nIp = IPAddrConvert.StringToInt("127.0.0.1"),
			nReserved = new uint[16]
		};
		IntPtr serverHandle = IntPtr.Zero;
		int startCode = ServerSDKAPI.IMVS_CreateHandle(ref serverHandle, ref info);
		Check("server IMVS_CreateHandle(mode=1)", startCode);
		if (startCode != 0)
		{
			return 2;
		}
		Log($"server listening on {port}");
		// 流程由客户端 1020 建（服务端对象图同步登记），这里不再预建空流程：
		// 空流程会让「执行方案内全部流程」在 CheckBeforeRun 处直接失败，掩盖真正的对象图问题。

		// 自适应等待：等客户端写出完成标记（harness-client.log 含 roundtrip done）再打印服务端对象图。
		// 只认本次启动之后写入的日志，避免上一轮遗留的标记让服务端提前退出。
		string clientLog = System.IO.Path.Combine(
			AppContext.BaseDirectory, "harness-client.log");
		DateTime waitStart = DateTime.Now;
		Log("server waiting for client roundtrip...");
		for (int waited = 0; waited < 120_000; waited += 2000)
		{
			if (System.IO.File.Exists(clientLog)
				&& System.IO.File.GetLastWriteTime(clientLog) >= waitStart
				&& ReadShared(clientLog).Contains("roundtrip done"))
			{
				break;
			}
			Thread.Sleep(2000);
		}
		DumpServerGraph(serverHandle);
		Log("server done");
		return _failures == 0 ? 0 : 1;
	}

	/// <summary>打印服务端对象图（IMVS_GetAllModuleList），验证客户端命令确实落在服务端。</summary>
	private static void DumpServerGraph(IntPtr serverHandle)
	{
		try
		{
			int size = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_INFO_LIST));
			IntPtr ptr = Marshal.AllocHGlobal(size);
			try
			{
				int code = ServerSDKAPI.IMVS_GetAllModuleList(serverHandle, ptr);
				Log($"server GetAllModuleList -> 0x{code:X8}");
				if (code == 0)
				{
					ImvsSdkDefine.IMVS_MODULE_INFO_LIST result =
						Marshal.PtrToStructure<ImvsSdkDefine.IMVS_MODULE_INFO_LIST>(ptr);
					Log($"server modules: nNum={result.nNum}");
					for (uint i = 0; i < result.nNum && i < result.astModuleInfo.Length; i++)
					{
						ImvsSdkDefine.IMVS_MODULE_INFO info = result.astModuleInfo[i];
						Log($"  module[{i}] id={info.nNodeID} proc={info.nProcessID} type={info.nModuleType} " +
							$"name={ReadFixed(info.strModuleName)} display={ReadFixed(info.strDisplayName)}");
					}
				}
			}
			finally
			{
				Marshal.FreeHGlobal(ptr);
			}
		}
		catch (Exception ex)
		{
			Log("server dump failed: " + ex.Message);
		}
	}

	/// <summary>客户端：模式 2 连接后按模式 2 命令序列往返。</summary>
	private static int RunClient(int port, string[] args)
	{
		Log($"config: RemoteBusiness={SunEyeVision.Utility.ConfigurationHelper.GetConfig("RemoteBusiness")} " +
			$"ServerSetting={SunEyeVision.Utility.ConfigurationHelper.GetConfig("ServerSetting")} " +
			$"StartServerByExe={SunEyeVision.Utility.ConfigurationHelper.GetConfig("StartServerByExe")}");
		ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO info = new ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO
		{
			nServerType = 0u,
			nClientType = 2u,
			nHandleType = 2u,
			nPort = (ushort)port,
			nIp = IPAddrConvert.StringToInt("127.0.0.1"),
			nReserved = new uint[16]
		};
		IntPtr handle = IntPtr.Zero;
		int code = ServerSDKAPI.IMVS_CreateHandle(ref handle, ref info);
		Check("client IMVS_CreateHandle(mode=2)", code);
		if (code != 0 || handle == IntPtr.Zero)
		{
			return 2;
		}

		// 1010 模块数量上限。
		Check("1010 IMVS_SetMaxModuleNum(100)", ServerSDKAPI.IMVS_SetMaxModuleNum(handle, 100));

		// 1020 在根下建流程（parentNodeType=1、parentNodeID=10999，同原厂 SyncAddOneModule 口径）。
		ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO addInput = DefaultAddInput(10999u, 1u, "流程1");
		ImvsSdkDefine.IMVS_MODULE_INFO moduleInfo = DefaultModuleInfo();
		code = ServerSDKAPI.IMVS_AddOneModule(handle, ref addInput, ref moduleInfo);
		Check("1020 IMVS_AddOneModule(流程1)", code);
		if (code != 0)
		{
			return Finish(handle);
		}
		uint processId = moduleInfo.nNodeID;
		Log($"client created process id={processId}");

		// 1020 在流程下建两个模块（声明包在 Release 目录：图像源 + 二值化）。
		ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO imgInput = DefaultAddInput(processId, 1u, "ImageSource");
		ImvsSdkDefine.IMVS_MODULE_INFO imgInfo = DefaultModuleInfo();
		Check("1020 IMVS_AddOneModule(ImageSource)", ServerSDKAPI.IMVS_AddOneModule(handle, ref imgInput, ref imgInfo));
		uint imageModuleId = imgInfo.nNodeID;

		ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO binInput = DefaultAddInput(processId, 1u, "ImageBinarization");
		ImvsSdkDefine.IMVS_MODULE_INFO binInfo = DefaultModuleInfo();
		Check("1020 IMVS_AddOneModule(ImageBinarization)", ServerSDKAPI.IMVS_AddOneModule(handle, ref binInput, ref binInfo));
		uint binModuleId = binInfo.nNodeID;

		if (imageModuleId == binModuleId)
		{
			Log($"FAIL module ids collide: image={imageModuleId} bin={binModuleId}");
			_failures++;
			return Finish(handle);
		}
		// 原厂模块 id 从 0 起（方案级单池，SevEngineWorld.NextModuleId），0 是合法 id，不判无效。
		Log($"client modules: image={imageModuleId} bin={binModuleId}");

		// 1018 模块改名。
		Check("1018 IMVS_SetModuDisplayName", ServerSDKAPI.IMVS_SetModuDisplayName(handle, binModuleId, "二值化1"));

		// 1005 连线。
		Check("1005 IMVS_ConnectOneModule", ServerSDKAPI.IMVS_ConnectOneModule(handle, imageModuleId, binModuleId));

		// 1011 订阅（图像源输出 → 二值化输入）。订阅在服务端同时建立端口数据流，
		// 因此保持到 1003 执行之后才撤销（原厂连接与订阅共同决定输入可用性）。
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO subscribe = DefaultSubscribe(imageModuleId, binModuleId);
		IntPtr subscribePtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_SUBSCRIBE_INFO)));
		// 图像源给一张测试图，否则 1003 会在取图处失败、掩盖对象图问题。
		Check("图像源参数 AddImage", ServerSDKAPI.IMVS_SetParamValueForImageSource(
			handle, imageModuleId, "AddImage", GetTestImage(args)));
		try
		{
			Marshal.StructureToPtr(subscribe, subscribePtr, false);
			Check("1011 IMVS_SubscribeResultEx", ServerSDKAPI.IMVS_SubscribeResultEx(handle, subscribePtr));
		}
		finally
		{
			Marshal.FreeHGlobal(subscribePtr);
		}

		// 1038 启用 + 1039 查状态。
		Check("1038 IMVS_EnableModule", ServerSDKAPI.IMVS_EnableModule(handle, binModuleId, 1u));
		uint moduleState = 0u;
		code = ServerSDKAPI.IMVS_GetModuleState(handle, binModuleId, ref moduleState);
		Check("1039 IMVS_GetModuleState", code);
		if (code == 0)
		{
			Log($"  moduleState(enable)={moduleState}");
		}

		// 1003 执行一次（服务端执行全部流程；完成后的工作状态经服务端 2003 推送回客户端，
		// 1054 无公共入口（原件 ServerSDKAPI 同样没有），由推送间接验证）。
		Check("1003 IMVS_ExecuteOnce", ServerSDKAPI.IMVS_ExecuteOnce(handle));

		// 1012 执行后撤销订阅（撤销后端口关联清空，同原厂）。
		IntPtr unsubPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_SUBSCRIBE_INFO)));
		try
		{
			Marshal.StructureToPtr(subscribe, unsubPtr, false);
			Check("1012 IMVS_UnSubscribeResultEx", ServerSDKAPI.IMVS_UnSubscribeResultEx(handle, unsubPtr));
		}
		finally
		{
			Marshal.FreeHGlobal(unsubPtr);
		}

		// 1034 屏蔽/解除。
		Check("1034 IMVS_ShieldProcess(0)", ServerSDKAPI.IMVS_ShieldProcess(handle, processId, 0u));

		// 1004 删模块 + 镜像删除验证 + 1026 删流程 + 1084 关方案。
		Check("1004 IMVS_CloseOneModule", ServerSDKAPI.IMVS_CloseOneModule(handle, binModuleId));
		// 镜像删除验证（T10d）：服务端对象图必须与引擎侧对称删除（SevCorePlatformBackend.DeleteNode
		// 同步 SevSolution.DeleteModule）。若对象图残留，重建同名模块会命中旧节点。
		ImvsSdkDefine.IMVS_MODULE_INFO rebuiltInfo = DefaultModuleInfo();
		int rebuildCode = ServerSDKAPI.IMVS_AddOneModule(handle, ref binInput, ref rebuiltInfo);
		Check("1020 IMVS_AddOneModule(ImageBinarization 重建·镜像删除验证)", rebuildCode);
		if (rebuildCode == 0)
		{
			uint rebuiltId = rebuiltInfo.nNodeID;
			Log($"client rebuilt bin module id={rebuiltId} (原 id={binModuleId})");
			Check("1004 IMVS_CloseOneModule(重建后删除)", ServerSDKAPI.IMVS_CloseOneModule(handle, rebuiltId));
		}
		Check("1026 IMVS_DeleteOneProcess", ServerSDKAPI.IMVS_DeleteOneProcess(handle, processId));
		Check("1084 IMVS_CloseSolution", ServerSDKAPI.IMVS_CloseSolution(handle));

		Log($"client roundtrip done，failures={_failures}");
		return Finish(handle);
	}

	private static int Finish(IntPtr handle)
	{
		ServerSDKAPI.IMVS_DestroyHandle(handle);
		Log($"failures={_failures}");
		return _failures == 0 ? 0 : 1;
	}

	private static void Check(string step, int code)
	{
		Log($"{(code == 0 ? "OK  " : "FAIL")} {step} -> 0x{code:X8}");
		if (code != 0)
		{
			_failures++;
		}
	}

	private static ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO DefaultAddInput(uint parentNodeId, uint parentNodeType, string name)
	{
		return new ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO
		{
			nParentNodeID = parentNodeId,
			nParentNodeType = parentNodeType,
			strModuleDllName = Fill(name, 64),
			strDisplayName = Fill(name, 256),
			nWaitTime = 5000u,
			nReserved = new uint[4]
		};
	}

	private static ImvsSdkDefine.IMVS_MODULE_INFO DefaultModuleInfo()
	{
		return new ImvsSdkDefine.IMVS_MODULE_INFO
		{
			strDisplayName = new byte[256],
			strModuleName = new byte[64],
			strModuleGUID = new byte[256],
			nReserved = new uint[4]
		};
	}

	private static ImvsSdkDefine.IMVS_PROCESS_INFO DefaultProcessInfo()
	{
		return new ImvsSdkDefine.IMVS_PROCESS_INFO
		{
			strProcName = new byte[64],
			strProcGUID = new byte[256],
			nReserved = new uint[4]
		};
	}

	/// <summary>
	/// 订阅画像：输入端口与输出端口都按原厂口径填「叶子端口名」（<c>VmIO.cs:1138-1149</c>
	/// 用 <c>GetLeafIO(strPubOutput)</c> 直接按叶子名定位，不写组合端口路径）。
	/// </summary>
	private static ImvsSdkDefine.IMVS_SUBSCRIBE_INFO DefaultSubscribe(uint pubId, uint subId)
	{
		return new ImvsSdkDefine.IMVS_SUBSCRIBE_INFO
		{
			nSubModuleID = subId,
			strSubInput = Fill("InImage", 256),
			nPubModuleID = pubId,
			strPubOutput = Fill("Image", 256),
			nIsPubConstant = 0u,
			nIndexModuleID = 0u,
			strIndex = new byte[256],
			nIsIndexConstant = 0u,
			nReserved = new uint[4]
		};
	}

	/// <summary>
	/// 测试图：优先用 --image 指定的文件；否则在临时目录生成 640×480 24 位 BMP（白底 + 中央黑矩形），
	/// 供图像源取图、二值化阈值分割使用。
	/// </summary>
	private static string GetTestImage(string[] args)
	{
		string given = GetArg(args, "--image");
		if (!string.IsNullOrEmpty(given))
		{
			return given;
		}
		const int width = 640;
		const int height = 480;
		string path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "SunEyeVision.RoundtripHarness.bmp");
		if (System.IO.File.Exists(path))
		{
			return path;
		}
		int rowBytes = width * 3;
		int imageSize = rowBytes * height;
		byte[] buffer = new byte[54 + imageSize];
		buffer[0] = (byte)'B';
		buffer[1] = (byte)'M';
		WriteInt32(buffer, 2, buffer.Length);
		WriteInt32(buffer, 10, 54);
		WriteInt32(buffer, 14, 40);
		WriteInt32(buffer, 18, width);
		WriteInt32(buffer, 22, height);
		WriteInt16(buffer, 26, 1);
		WriteInt16(buffer, 28, 24);
		WriteInt32(buffer, 34, imageSize);
		WriteInt32(buffer, 38, 2835);
		WriteInt32(buffer, 42, 2835);
		for (int y = 0; y < height; y++)
		{
			// BMP 像素数据自下而上存储。
			int offset = 54 + (height - 1 - y) * rowBytes;
			for (int x = 0; x < width; x++)
			{
				byte value = x >= 160 && x < 480 && y >= 120 && y < 360 ? (byte)0 : (byte)255;
				buffer[offset + x * 3] = value;
				buffer[offset + x * 3 + 1] = value;
				buffer[offset + x * 3 + 2] = value;
			}
		}
		System.IO.File.WriteAllBytes(path, buffer);
		return path;
	}

	private static void WriteInt32(byte[] buffer, int offset, int value)
	{
		buffer[offset] = (byte)value;
		buffer[offset + 1] = (byte)(value >> 8);
		buffer[offset + 2] = (byte)(value >> 16);
		buffer[offset + 3] = (byte)(value >> 24);
	}

	private static void WriteInt16(byte[] buffer, int offset, int value)
	{
		buffer[offset] = (byte)value;
		buffer[offset + 1] = (byte)(value >> 8);
	}

	private static byte[] Fill(string value, int size)
	{
		byte[] buffer = new byte[size];
		if (string.IsNullOrEmpty(value))
		{
			return buffer;
		}
		byte[] bytes = System.Text.Encoding.UTF8.GetBytes(value);
		Array.Copy(bytes, buffer, Math.Min(bytes.Length, size));
		return buffer;
	}

	private static string ReadFixed(byte[] buffer)
	{
		int length = Array.IndexOf(buffer ?? Array.Empty<byte>(), (byte)0);
		if (length < 0)
		{
			length = buffer?.Length ?? 0;
		}
		return System.Text.Encoding.UTF8.GetString(buffer, 0, length);
	}

	private static string GetArg(string[] args, string name)
	{
		for (int i = 0; i < args.Length - 1; i++)
		{
			if (string.Equals(args[i], name, StringComparison.Ordinal))
			{
				return args[i + 1];
			}
		}
		return null;
	}

	/// <summary>读被其它进程以写方式持有的日志文件（共享读写打开）。</summary>
	private static string ReadShared(string path)
	{
		try
		{
			using var stream = new System.IO.FileStream(path, System.IO.FileMode.Open,
				System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite);
			using var reader = new System.IO.StreamReader(stream);
			return reader.ReadToEnd();
		}
		catch (Exception ex)
		{
			Log("read shared log failed: " + ex.Message);
			return string.Empty;
		}
	}

	private static void Log(string message)
	{
		Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] {message}");
	}
}
