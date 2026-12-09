using System;
using System.Collections.Generic;
using System.Diagnostics;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ReadDatas;

/// <summary>
/// 读通信数据模块（原厂 Communication/ReadDatasModule）。
///
/// 证据：
///   · 端口：modules/Communication/ReadDatasModule/ReadDatasModule.xml:32-51
///     （InputImage 可选图像；ModuRunTime/ModuStatus/ResultHex）；
///   · 参数：ReadDatasModuleAlgorithm.xml:3-30（OutputType/DataCenter/RowNum/
///     CommunicationModuleID/HexReceive/GlobalVarId/LocalVarId）；
///   · 参数页：ReadDatasModuleAlgorithmTab.xml:4-255；
///   · 原生读键：ReadDatasModule.dll 字符串表 <c>ReadData-%d#</c>、<c>ReadData-%d</c>、
///     <c>DataQueue-</c>、<c>OutputFilter</c>、<c>ResultHex</c>；
///   · 平台读接缝：SevCommManagerModule.GetReadData → ModuleManager.GetBinaryDataForDataqueue
///     （framework/SunEyeVision.XmlParser/.../SevCommManagerModule.cs:121-129、
///     framework/SunEyeVision.PlatformSDKCS/.../ModuleManager.cs:1489-1513）；
///     原厂原生等价入口 IMVS_PF_GetBinaryData + "ReadData-%d#%d"
///     （.testdata/rea/bodies-reference/Functions/Chunk0091.cs:514）。
///
/// 实现范围：
///   1) OutputType=1（Communication Device）走真实接收队列读取；
///   2) OutputType=0（DataQueue）按参数页逐行 OutputFilter 解析队列模块/索引，读 DataQueue- 键；
///   3) OutputType=2（GlobalVariable）需要变量模块值通道，本仓未迁移 ReadDatasModuleDynamicIO 的
///      GlobalVar 桥，显式抛 NotSupportedException；
///   4) 读失败/队列为空/HexReceive 解析失败：ReportedResultOk=false，ResultHex 发空字节，不假成功。
/// </summary>
public class ReadDatasModule : SevModule
{
	public ReadDatasModule(object param)
		: base(param, "ReadDatasModule")
	{
	}

	protected override void OnModuleCreated()
	{
		// 原厂 ReadDatasParam 构造时建立 RowNum 参数项（decompiled.cs:139-143）。
		_ = new ReadDatasParam(ID);
	}

	public override bool IsDynamicModu => true;

	public override void ExecuteModule()
	{
		SevIO runTimePort = Outputs["ModuRunTime"] ?? throw new InvalidOperationException(
			"接收数据缺少输出端口 ModuRunTime（检查 ReadDatasModule.xml 声明）");
		SevIO resultPort = Outputs["ResultHex"] ?? throw new InvalidOperationException(
			"接收数据缺少输出端口 ResultHex（检查 ReadDatasModule.xml 声明）");
		// 可选图像输入只做声明完整性检查；本工具不产生图像输出，读取队列/设备数据不需要该图像。
		_ = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"接收数据缺少输入端口 InputImage（检查 ReadDatasModule.xml 声明）");
		Stopwatch watch = Stopwatch.StartNew();
		ReadDatasRequest request;
		try
		{
			request = ReadDatasLogic.ParseRequest(key => Params[key]);
		}
		catch (Exception)
		{
			// 参数缺失/越界是配置错误，按失败态返回；具体原因由参数页与日志可见。
			watch.Stop();
			PublishOutputValue(runTimePort, new object[] { (float)watch.Elapsed.TotalMilliseconds });
			PublishOutputValue(resultPort, new object[] { Array.Empty<byte>() });
			ReportedResultOk = false;
			throw;
		}

		watch.Stop();
		PublishOutputValue(runTimePort, new object[] { (float)watch.Elapsed.TotalMilliseconds });

		if (request.Source == ReadDataSource.GlobalVariable)
		{
			PublishOutputValue(resultPort, new object[] { Array.Empty<byte>() });
			ReportedResultOk = false;
			throw new NotSupportedException(
				"接收数据来源 OutputType=GlobalVariable 未实现：全局/局部变量读取需要变量模块值通道，" +
				"本仓尚未迁移 ReadDatasModuleDynamicIO 的 GlobalVar 桥；原厂证据见 ReadDatasModule.dll 字符串 " +
				"GlobalVar/LocalVar/GlobalVarId/LocalVarId、ReadDatasModuleAlgorithmTab.xml:212-222。");
		}

		ReadFilterInfo filter = ReadDatasLogic.ParseOutputFilter(request.OutputFilter, request.DataCenter);
		int moduleId;
		IReadOnlyList<string> keys;
		if (request.Source == ReadDataSource.Communication)
		{
			int deviceId = filter != null && filter.Source == ReadDataSource.Communication && filter.DeviceId > 0
				? filter.DeviceId
				: request.DeviceId;
			moduleId = (int)SevSolution.CommManagerModuleId;
			keys = ReadDatasLogic.BuildCommunicationKeys(deviceId);
		}
		else
		{
			if (filter == null || filter.Source != ReadDataSource.DataQueue || filter.QueueIndex < 1 || filter.QueueModuleId <= 0)
			{
				PublishOutputValue(resultPort, new object[] { Array.Empty<byte>() });
				ReportedResultOk = false;
				throw new NotSupportedException(
					"接收数据来源 OutputType=DataQueue 需要参数页逐行写入 OutputFilter（队列模块与队列索引）；" +
					"当前行未配置，无法确定读取队列。原厂证据：ReadDatasModuleControl.decompiled.cs:1234-1293。");
			}
			moduleId = filter.QueueModuleId;
			keys = new[] { ReadDatasLogic.BuildDataQueueKey(filter.QueueIndex) };
		}

		byte[] payload = null;
		int lastCode = 0;
		foreach (string key in keys)
		{
			byte[] buffer = null;
			try
			{
				lastCode = ServerSDKManager.serverSDKManager.mModuleManager.GetBinaryDataForDataqueue(
					(uint)moduleId,
					ReadDatasLogic.BuildReceiveSize(request.RowNum),
					key,
					ref buffer,
					3000u);
			}
			catch (SevCoreException ex)
			{
				lastCode = ex.errorCode;
				buffer = null;
			}
			if (lastCode == 0 && buffer != null && ReadDatasLogic.TrimPayload(buffer).Length > 0)
			{
				payload = buffer;
				break;
			}
		}
		if (payload == null)
		{
			PublishOutputValue(resultPort, new object[] { Array.Empty<byte>() });
			ReportedResultOk = false;
			return;
		}

		byte[] result;
		try
		{
			result = ReadDatasLogic.NormalizePayload(payload, request.HexReceive);
		}
		catch (InvalidOperationException)
		{
			PublishOutputValue(resultPort, new object[] { Array.Empty<byte>() });
			ReportedResultOk = false;
			throw;
		}
		if (result.Length == 0)
		{
			// 读成功但队列为空：明确失败，不发假成功。
			PublishOutputValue(resultPort, new object[] { Array.Empty<byte>() });
			ReportedResultOk = false;
			return;
		}
		PublishOutputValue(resultPort, new object[] { result });
		ReportedResultOk = true;
	}

}
