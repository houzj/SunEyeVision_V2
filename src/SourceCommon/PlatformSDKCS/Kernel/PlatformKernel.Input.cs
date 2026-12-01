using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.ExternalCall.Common;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;

/// <summary>
/// 模块输入端口与端口级订阅（连线）。
/// </summary>
/// <remarks>
/// 原厂服务端在执行流程时按订阅关系把上游发布值送进下游输入端口；客户端在
/// <c>VmModule.Subscribe(VmIO source, VmIO target)</c> 里经
/// <c>ModuleManager.SubscribeResult</c> → <c>IMVS_SubscribeResultEx</c> 上报
/// “订阅方模块+输入名 / 发布方模块+输出名”（<c>VmModule.cs:1831-1842</c>，
/// 结构 <see cref="ImvsSdkDefine.IMVS_SUBSCRIBE_INFO"/> 的
/// <c>nSubModuleID/strSubInput/nPubModuleID/strPubOutput</c>）。
/// 输入值本身由 <c>IMVS_SetInputInt/Float/String/Bytes/Image</c> 按参数名写入
/// （<c>CModuleParamBase.cs:295-411</c>：先传 Width/Height/PixelFormat，再传像素）。
/// 结果值的类型编码见 <c>ModuleResultManager</c>：1=int、2=float、3=string、4=image。
/// </remarks>
public static partial class PlatformKernel
{
	/// <summary>一条端口级订阅：下游模块输入 ← 上游模块输出。</summary>
	private sealed class KernelSubscription
	{
		public uint SubModuleId;

		public string SubParam = string.Empty;

		public uint PubModuleId;

		public string PubParam = string.Empty;
	}

	private static readonly List<KernelSubscription> Subscriptions = new List<KernelSubscription>();

	/// <summary>
	/// 上报一条端口级订阅（<c>ModuleManager.SubscribeResult</c> → 本导出，
	/// <c>ModuleManager.cs:204-217</c>）。重复订阅按覆盖处理。
	/// </summary>
	public static int IMVS_SubscribeResultEx(IntPtr handle, IntPtr pstSubscribeInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstSubscribeInfo == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		var info = (ImvsSdkDefine.IMVS_SUBSCRIBE_INFO)Marshal.PtrToStructure(pstSubscribeInfo, typeof(ImvsSdkDefine.IMVS_SUBSCRIBE_INFO));
		string subParam = ReadFixedString(info.strSubInput);
		string pubParam = ReadFixedString(info.strPubOutput);
		if (info.nSubModuleID == 0u || info.nPubModuleID == 0u || string.IsNullOrEmpty(subParam) || string.IsNullOrEmpty(pubParam))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		lock (Sync)
		{
			if (!Modules.ContainsKey(info.nSubModuleID) || !Modules.ContainsKey(info.nPubModuleID))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
			}
			KernelSubscription existing = Subscriptions.Find(s => s.SubModuleId == info.nSubModuleID
				&& string.Equals(s.SubParam, subParam, StringComparison.OrdinalIgnoreCase)
				&& s.PubModuleId == info.nPubModuleID
				&& string.Equals(s.PubParam, pubParam, StringComparison.OrdinalIgnoreCase));
			if (existing == null)
			{
				Subscriptions.Add(new KernelSubscription
				{
					SubModuleId = info.nSubModuleID,
					SubParam = subParam,
					PubModuleId = info.nPubModuleID,
					PubParam = pubParam
				});
			}
		}
		return IMVS_OK;
	}

	/// <summary>撤销订阅（<c>ModuleManager.UnSubscribeResult</c>）。</summary>
	public static int IMVS_UnSubscribeResultEx(IntPtr handle, IntPtr pstSubscribeInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstSubscribeInfo == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		var info = (ImvsSdkDefine.IMVS_SUBSCRIBE_INFO)Marshal.PtrToStructure(pstSubscribeInfo, typeof(ImvsSdkDefine.IMVS_SUBSCRIBE_INFO));
		string subParam = ReadFixedString(info.strSubInput);
		string pubParam = ReadFixedString(info.strPubOutput);
		lock (Sync)
		{
			Subscriptions.RemoveAll(s => s.SubModuleId == info.nSubModuleID
				&& string.Equals(s.SubParam, subParam, StringComparison.OrdinalIgnoreCase)
				&& s.PubModuleId == info.nPubModuleID
				&& string.Equals(s.PubParam, pubParam, StringComparison.OrdinalIgnoreCase));
		}
		return IMVS_OK;
	}

	/// <summary>设置整型输入端口（<c>CModuleParamBase.SetInputInt</c>）。</summary>
	public static int IMVS_SetInputInt(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstIntListInfo.nNum <= 0 || pstIntListInfo.pstIntValueList == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!TryGetModule(nModuleID, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		int itemSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_INT_INFO));
		for (int i = 0; i < pstIntListInfo.nNum; i++)
		{
			var item = (ImvsSdkDefine.IMVS_INPUT_INT_INFO)Marshal.PtrToStructure(
				(IntPtr)((long)pstIntListInfo.pstIntValueList + (long)i * itemSize),
				typeof(ImvsSdkDefine.IMVS_INPUT_INT_INFO));
			string name = ReadFixedString(item.strParamName);
			if (string.IsNullOrEmpty(name) || item.nValueNum <= 0 || item.pIntValue == IntPtr.Zero)
			{
				continue;
			}
			int[] values = new int[item.nValueNum];
			Marshal.Copy(item.pIntValue, values, 0, item.nValueNum);
			byte[] bytes = new byte[values.Length * sizeof(int)];
			Buffer.BlockCopy(values, 0, bytes, 0, bytes.Length);
			SetInputValue(module, name, bytes);
		}
		return IMVS_OK;
	}

	/// <summary>设置浮点输入端口（<c>CModuleParamBase.SetInputFloat</c>）。</summary>
	public static int IMVS_SetInputFloat(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstFloatListInfo.nNum <= 0 || pstFloatListInfo.pstFloatValueList == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!TryGetModule(nModuleID, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		int itemSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO));
		for (int i = 0; i < pstFloatListInfo.nNum; i++)
		{
			var item = (ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)Marshal.PtrToStructure(
				(IntPtr)((long)pstFloatListInfo.pstFloatValueList + (long)i * itemSize),
				typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO));
			string name = ReadFixedString(item.strParamName);
			if (string.IsNullOrEmpty(name) || item.nValueNum <= 0 || item.pFloatValue == IntPtr.Zero)
			{
				continue;
			}
			float[] values = new float[item.nValueNum];
			Marshal.Copy(item.pFloatValue, values, 0, item.nValueNum);
			byte[] bytes = new byte[values.Length * sizeof(float)];
			Buffer.BlockCopy(values, 0, bytes, 0, bytes.Length);
			SetInputValue(module, name, bytes);
		}
		return IMVS_OK;
	}

	/// <summary>设置字符串输入端口（<c>CModuleParamBase.SetInputString</c>）。</summary>
	public static int IMVS_SetInputString(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_INPUT_STRING_LIST_INFO pstStringListInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstStringListInfo.nNum <= 0 || pstStringListInfo.pstStringValueList == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!TryGetModule(nModuleID, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		int itemSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_STRING_INFO));
		for (int i = 0; i < pstStringListInfo.nNum; i++)
		{
			var item = (ImvsSdkDefine.IMVS_INPUT_STRING_INFO)Marshal.PtrToStructure(
				(IntPtr)((long)pstStringListInfo.pstStringValueList + (long)i * itemSize),
				typeof(ImvsSdkDefine.IMVS_INPUT_STRING_INFO));
			string name = ReadFixedString(item.strParamName);
			if (string.IsNullOrEmpty(name) || item.nValueNum <= 0 || item.pstStringValue == IntPtr.Zero)
			{
				continue;
			}
			var values = ExternalCallHelper.PtrToStructurs<ImvsSdkDefine.IMVS_MODULE_STRING_VALUE>(item.pstStringValue, item.nValueNum);
			var texts = new string[values.Length];
			for (int j = 0; j < values.Length; j++)
			{
				texts[j] = ReadFixedString(values[j].strValue);
			}
			SetInputValue(module, name, StringUtil.UTF8GetBytes(string.Join("\v", texts)));
		}
		return IMVS_OK;
	}

	/// <summary>设置图像输入端口（<c>CModuleParamBase.SetInputImage</c>，参数名带 <c>%</c> 前缀）。</summary>
	public static int IMVS_SetInputImage(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstImageInfo)
	{
		return SetInputBytesCore(handle, nModuleID, ref pstImageInfo);
	}

	/// <summary>设置二进制输入端口（<c>CModuleParamBase.SetInputBytes</c>）。</summary>
	public static int IMVS_SetInputBytes(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstBytesInfo)
	{
		return SetInputBytesCore(handle, nModuleID, ref pstBytesInfo);
	}

	private static int SetInputBytesCore(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO info)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		string name = ReadFixedString(info.strParamName);
		if (string.IsNullOrEmpty(name) || info.pData == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!TryGetModule(nModuleID, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		byte[] bytes = new byte[info.nDataLen];
		if (info.nDataLen > 0u)
		{
			Marshal.Copy(info.pData, bytes, 0, (int)info.nDataLen);
		}
		SetInputValue(module, name, bytes);
		return IMVS_OK;
	}

	/// <summary>
	/// 写入模块输入端口。原厂客户端对模块 ID 区间 10000-10999/21000-21999/101000-105999
	/// 的端口名加 <c>%</c> 前后缀（<c>CModuleParamBase.cs:277-280</c>），
	/// 内核按去掉 <c>%</c> 的名字统一保存，读写都不受前缀影响。
	/// </summary>
	private static void SetInputValue(KernelModule module, string name, byte[] data)
	{
		string key = NormalizePortName(name);
		lock (Sync)
		{
			module.InputValues[key] = data;
		}
	}

	/// <summary>端口名归一化：去掉客户端加的 <c>%</c> 前后缀。</summary>
	private static string NormalizePortName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return string.Empty;
		}
		string trimmed = name.Trim();
		if (trimmed.Length >= 2 && trimmed[0] == '%' && trimmed[trimmed.Length - 1] == '%')
		{
			trimmed = trimmed.Substring(1, trimmed.Length - 2);
		}
		return trimmed;
	}

	/// <summary>
	/// 图像源模块的图像路径命令。原厂客户端经
	/// <c>ImageSourceModuleTool.AddInputImageByPath/DeleteInputImageByPath/ClearAllInputImage</c>
	/// 分别下发 <c>AddImageCheck</c>/<c>DeleteImage</c>/<c>ClearImage</c>
	/// （<c>ImageSourceModuleTool.cs:225-251</c>）。
	/// 导出本身只是句柄校验后转发（反编译 <c>IMVS_SetParamValueForImageSource @1806469a0</c>
	/// 调 <c>FUN_180622a80</c>），副作用在服务端；托管内核在这里保存路径列表以替代该副作用。
	/// </summary>
	public static int IMVS_SetParamValueForImageSource(IntPtr handle, uint nModuleID, string strName, string strPath)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (string.IsNullOrEmpty(strName))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!TryGetModule(nModuleID, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		string path = strPath ?? string.Empty;
		lock (Sync)
		{
			module.StringParams[strName] = path;
			switch (strName)
			{
				case "AddImageCheck":
					if (!string.IsNullOrEmpty(path) && !module.ImageSourcePaths.Contains(path))
					{
						module.ImageSourcePaths.Add(path);
					}
					break;
				case "DeleteImage":
					module.ImageSourcePaths.Remove(path);
					break;
				case "ClearImage":
					module.ImageSourcePaths.Clear();
					module.SelectedImagePath = string.Empty;
					break;
				case "SelectExecutePic":
					module.SelectedImagePath = path;
					break;
			}
			if (string.IsNullOrEmpty(module.SelectedImagePath) && module.ImageSourcePaths.Count > 0)
			{
				module.SelectedImagePath = module.ImageSourcePaths[0];
			}
		}
		return IMVS_OK;
	}

	/// <summary>
	/// 取图像源模块当前应执行的图像路径（选中优先，否则取列表第一张）。
	/// </summary>
	public static bool TryGetImageSourcePath(uint moduleId, out string path)
	{
		path = null;
		if (!TryGetModule(moduleId, out KernelModule module))
		{
			return false;
		}
		lock (Sync)
		{
			path = string.IsNullOrEmpty(module.SelectedImagePath)
				? (module.ImageSourcePaths.Count > 0 ? module.ImageSourcePaths[0] : null)
				: module.SelectedImagePath;
			return !string.IsNullOrEmpty(path);
		}
	}

	/// <summary>
	/// 读取模块输入端口的原始字节（供托管模块执行体使用）。
	/// </summary>
	public static bool TryGetModuleInputBytes(uint moduleId, string portName, out byte[] data)
	{
		data = null;
		if (!TryGetModule(moduleId, out KernelModule module))
		{
			return false;
		}
		string key = NormalizePortName(portName);
		lock (Sync)
		{
			return module.InputValues.TryGetValue(key, out data);
		}
	}

	/// <summary>读取整型输入端口。</summary>
	public static bool TryGetModuleInputInt(uint moduleId, string portName, out int value)
	{
		value = 0;
		if (!TryGetModuleInputBytes(moduleId, portName, out byte[] data) || data == null || data.Length < sizeof(int))
		{
			return false;
		}
		value = BitConverter.ToInt32(data, 0);
		return true;
	}

	/// <summary>
	/// 读取图像输入端口：像素取 <paramref name="portName"/>，宽/高/格式取
	/// <c>&lt;portName&gt;Width / &lt;portName&gt;Height / &lt;portName&gt;PixelFormat</c>
	/// （原厂 <c>InputItem</c> 的图像端口命名，<c>BlobFindParam.cs:1958</c>）。
	/// </summary>
	public static bool TryGetModuleInputImage(uint moduleId, string portName, out byte[] pixels, out int width, out int height, out int pixelFormat)
	{
		pixels = null;
		width = 0;
		height = 0;
		pixelFormat = 0;
		if (!TryGetModuleInputBytes(moduleId, portName, out pixels) || pixels == null || pixels.Length == 0)
		{
			return false;
		}
		if (!TryGetModuleInputInt(moduleId, portName + "Width", out width))
		{
			return false;
		}
		if (!TryGetModuleInputInt(moduleId, portName + "Height", out height))
		{
			return false;
		}
		if (!TryGetModuleInputInt(moduleId, portName + "PixelFormat", out pixelFormat))
		{
			return false;
		}
		return width > 0 && height > 0;
	}

	/// <summary>
	/// 把刚执行完的模块的发布端口按订阅关系送进下游输入端口。原厂由服务端完成，
	/// 客户端执行体看不到这一步；托管内核在流程执行里对每个模块执行后调用。
	/// </summary>
	private static void PropagateSubscriptions(uint publisherModuleId)
	{
		KernelSubscription[] links;
		lock (Sync)
		{
			links = Subscriptions.FindAll(s => s.PubModuleId == publisherModuleId).ToArray();
		}
		foreach (KernelSubscription link in links)
		{
			if (!TryReadPublishedValue(link.PubModuleId, link.PubParam, out byte[] pixels, out int width, out int height, out int format))
			{
				continue;
			}
			if (!TryGetModule(link.SubModuleId, out KernelModule subscriber))
			{
				continue;
			}
			SetInputValue(subscriber, link.SubParam, pixels);
			SetInputValue(subscriber, link.SubParam + "Width", BitConverter.GetBytes(width));
			SetInputValue(subscriber, link.SubParam + "Height", BitConverter.GetBytes(height));
			SetInputValue(subscriber, link.SubParam + "PixelFormat", BitConverter.GetBytes(format));
		}
	}

	/// <summary>
	/// 从模块最近一代结果里读出某个图像发布端口的值。
	/// 载荷里的指针按“相对载荷起点的偏移”保存（<see cref="PublishModuleResult"/> 的约定），
	/// 这里 pin 住载荷后按偏移换算成绝对地址。
	/// </summary>
	private static bool TryReadPublishedValue(uint moduleId, string paramName, out byte[] pixels, out int width, out int height, out int format)
	{
		pixels = null;
		width = 0;
		height = 0;
		format = 0;
		byte[] payload;
		int count;
		lock (Sync)
		{
			if (!Modules.TryGetValue(moduleId, out KernelModule module) || module.Results.Count == 0)
			{
				return false;
			}
			KernelModuleResult last = module.Results[module.Results.Count - 1];
			payload = last.Payload;
			count = last.ResultCount;
		}
		if (payload == null || payload.Length == 0 || count <= 0)
		{
			return false;
		}
		GCHandle pinned = GCHandle.Alloc(payload, GCHandleType.Pinned);
		try
		{
			long baseAddress = pinned.AddrOfPinnedObject().ToInt64();
			int itemSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX));
			int valueCount = Math.Min(count, payload.Length / itemSize);
			string imagePort = NormalizePortName(paramName);
			bool hasImage = false;
			for (int i = 0; i < valueCount; i++)
			{
				var entry = (ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX)Marshal.PtrToStructure(
					(IntPtr)(baseAddress + (long)i * itemSize),
					typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX));
				string name = ReadFixedString(entry.strParamName);
				if (entry.nParamType == 1 && entry.nValueNum > 0 && entry.pIntValue != IntPtr.Zero)
				{
					if (string.Equals(name, "Width", StringComparison.OrdinalIgnoreCase))
					{
						width = Marshal.ReadInt32((IntPtr)(baseAddress + entry.pIntValue.ToInt64()));
					}
					else if (string.Equals(name, "Height", StringComparison.OrdinalIgnoreCase))
					{
						height = Marshal.ReadInt32((IntPtr)(baseAddress + entry.pIntValue.ToInt64()));
					}
					else if (string.Equals(name, "PixelFormat", StringComparison.OrdinalIgnoreCase))
					{
						format = Marshal.ReadInt32((IntPtr)(baseAddress + entry.pIntValue.ToInt64()));
					}
				}
				else if (entry.nParamType == 4 && entry.nValueNum > 0 && entry.pImageValue != IntPtr.Zero
					&& string.Equals(name, imagePort, StringComparison.OrdinalIgnoreCase))
				{
					int chunkSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX));
					var chunk = (ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX)Marshal.PtrToStructure(
						(IntPtr)(baseAddress + entry.pImageValue.ToInt64()),
						typeof(ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX));
					if (chunk.nLen > 0u && chunk.pData != IntPtr.Zero)
					{
						pixels = new byte[chunk.nLen];
						Marshal.Copy((IntPtr)(baseAddress + chunk.pData.ToInt64()), pixels, 0, (int)chunk.nLen);
					}
					_ = chunkSize;
					hasImage = pixels != null && pixels.Length > 0;
				}
			}
			return hasImage && width > 0 && height > 0;
		}
		finally
		{
			pinned.Free();
		}
	}
}
