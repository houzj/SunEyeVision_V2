using System.Collections.Generic;
using System.Text.Json;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 服务端执行结果回传载荷（两进程形态）。
///
/// 原厂链路：服务端执行完把模块结果写进结果缓存（<c>CModuleRstCache::AddModuleRstCache</c>），
/// 由分发线程回调 <c>MModuleManager_OnModuleResultCallBack</c>；客户端拿到
/// <c>IMVS_MODULE_RESULT_INFO_LIST_EX</c> 后走同一条显示链。图像不在结果结构里，
/// 结果项只携带命名共享内存名（<c>IMVS_MODULE_CHUNK_VALUE_EX.strValue</c>，
/// <c>nUseRealData = 2</c>），客户端按名读取（<c>MemoryHelper.SevReadFromMemory</c>）。
///
/// 两进程下这条回灌在服务端进程内发生，客户端收不到，所以服务端把同一份结果记录
/// 按原厂字段逐项回传（<c>2065</c> 帧，对应原厂 <c>0x811</c> 方案运行结束的模块结果列表）。
/// 图像仍然只传共享内存名与长度，不复制像素，保持原厂「结果项只带名字」的口径。
/// </summary>
public sealed class SevPlatformResultPayload
{
	/// <summary>流程 ID。</summary>
	public uint ProcessId { get; set; }

	/// <summary>本轮执行号（原厂 <c>nExecuteCount</c>）。</summary>
	public uint ExecuteCount { get; set; }

	/// <summary>本轮执行是否正常（原厂 <c>nIsExecuteNormal</c>）。</summary>
	public bool Normal { get; set; }

	/// <summary>本轮各模块的结果记录。</summary>
	public List<SevPlatformModuleResultPayload> Modules { get; set; } = new List<SevPlatformModuleResultPayload>();

	private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions();

	/// <summary>序列化为推送帧载荷。</summary>
	public string Serialize()
	{
		return JsonSerializer.Serialize(this, SerializerOptions);
	}

	/// <summary>从推送帧载荷还原；格式非法直接抛异常，不静默返回空结果。</summary>
	public static SevPlatformResultPayload Deserialize(string text)
	{
		return JsonSerializer.Deserialize<SevPlatformResultPayload>(text, SerializerOptions);
	}
}

/// <summary>单个模块的一轮结果（原厂 <c>IMVS_MODULE_RESULT_INFO_LIST_EX</c> 一项）。</summary>
public sealed class SevPlatformModuleResultPayload
{
	/// <summary>模块 ID（原厂 <c>nModuleID</c>）。</summary>
	public uint ModuleId { get; set; }

	/// <summary>结果状态（原厂 <c>nStatus</c>，1 = 成功）。</summary>
	public uint Status { get; set; }

	/// <summary>错误码（原厂 <c>nErrorCode</c>）。</summary>
	public uint ErrorCode { get; set; }

	/// <summary>执行号（原厂 <c>nExecuteCount</c>）。</summary>
	public uint ExecuteCount { get; set; }

	/// <summary>是否自执行（原厂 <c>bIsSelfExecute</c>）。</summary>
	public uint IsSelfExecute { get; set; }

	/// <summary>模块耗时（原厂 <c>fModuleTime</c>）。</summary>
	public float ModuleTime { get; set; }

	/// <summary>算法耗时（原厂 <c>fAlgorithmTime</c>）。</summary>
	public float AlgorithmTime { get; set; }

	/// <summary>结果项（原厂 <c>pInfo</c> / <c>nResultNum</c>）。</summary>
	public List<SevPlatformResultItemPayload> Items { get; set; } = new List<SevPlatformResultItemPayload>();
}

/// <summary>单个结果项（原厂 <c>IMVS_MODULE_RESULT_INFO_EX</c> 一项）。</summary>
public sealed class SevPlatformResultItemPayload
{
	/// <summary>端口名（原厂 <c>strParamName</c>）。</summary>
	public string Name { get; set; }

	/// <summary>值类型（原厂 <c>nParamType</c>：1 int / 2 float / 3 string / 4 image / 5 pointset / 6 byte / 7 double）。</summary>
	public int Type { get; set; }

	/// <summary>值状态（原厂 <c>nValueStatus</c>）。</summary>
	public int ValueStatus { get; set; }

	/// <summary>值数量（原厂 <c>nValueNum</c>）。</summary>
	public int ValueNum { get; set; }

	/// <summary>整型值（<c>nParamType = 1</c>）。</summary>
	public int[] Ints { get; set; }

	/// <summary>浮点值（<c>nParamType = 2</c>）。</summary>
	public float[] Floats { get; set; }

	/// <summary>双精度值（<c>nParamType = 7</c>）。</summary>
	public double[] Doubles { get; set; }

	/// <summary>字符串值（<c>nParamType = 3</c>）。</summary>
	public string[] Strings { get; set; }

	/// <summary>字节值（<c>nParamType = 6</c>）。</summary>
	public byte[][] Bytes { get; set; }

	/// <summary>大对象槽位（<c>nParamType = 4/5</c>，只带共享内存名与长度，不带像素）。</summary>
	public List<SevPlatformChunkPayload> Chunks { get; set; }
}

/// <summary>大对象槽位（原厂 <c>IMVS_MODULE_CHUNK_VALUE_EX</c> 的跨进程可见部分）。</summary>
public sealed class SevPlatformChunkPayload
{
	/// <summary>共享内存名（原厂 <c>strValue</c>）。</summary>
	public string Name { get; set; }

	/// <summary>数据长度（原厂 <c>nLen</c>）。</summary>
	public uint Length { get; set; }

	/// <summary>数据形态（原厂 <c>nUseRealData</c>，2 = 名字 + 映射指针）。</summary>
	public uint UseRealData { get; set; }
}
