using System;
using System.Collections.Concurrent;
using System.Text;
using SunEyeVision.Log;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 脚本渲染命令的服务端 → 客户端回灌通道。
///
/// 原厂证据：平台推送帧 <c>CServerManager::ParsePubBuf</c> 对宏 5000 走
/// <c>ParseDataLenInfo</c> 承载数据载荷（<c>.testdata/rea/imvs6000-pseudocode/06044_1806be0c0:87-107</c>）。
/// 本产品已有同一帧通道（长度前缀 UTF-8 文本 + <c>&lt;宏&gt;-&lt;载荷&gt;</c>，
/// <c>SevPlatformFrameCodec</c>），服务端广播、客户端接收均已接通 2002/2003/2065 等宏。
/// 这里只复用 5000 数据帧，不新增 socket/协议；大图像按原帧上限分片，客户端按编号重组。
/// </summary>
public static class SevScriptRenderTransport
{
	private const uint RenderPushMacro = 5000u;
	private const string FramePrefix = "SEVSCRIPTRENDER1|";
	private const int ChunkChars = 500000;

	private static readonly ConcurrentDictionary<string, AssemblyBuffer> Assemblies =
		new ConcurrentDictionary<string, AssemblyBuffer>();

	/// <summary>客户端收到一条完整渲染命令（JSON 文本）。</summary>
	public static event Action<string> Received;

	/// <summary>
	/// 服务端进程：经平台推送帧发给所有订阅客户端；进程内无监听时交给本地订阅者。
	/// </summary>
	public static bool Publish(string json)
	{
		if (string.IsNullOrEmpty(json))
		{
			return false;
		}
		string encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
		if (!SevPlatformHostBackend.HostsPlatformServer)
		{
			Received?.Invoke(json);
			return Received != null;
		}
		string id = Guid.NewGuid().ToString("N");
		int total = (encoded.Length + ChunkChars - 1) / ChunkChars;
		if (total == 0)
		{
			total = 1;
		}
		for (int index = 0; index < total; index++)
		{
			string chunk = index + 1 == total
				? encoded.Substring(index * ChunkChars)
				: encoded.Substring(index * ChunkChars, ChunkChars);
			string frame = FramePrefix + id + "|" + (index + 1) + "|" + total + "|" + chunk;
			if (!SevPlatformHost.BroadcastScriptRender(frame))
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>客户端平台推送入口收到宏 5000 后调用。</summary>
	internal static void OnPushReceived(string payload)
	{
		if (string.IsNullOrEmpty(payload) || !payload.StartsWith(FramePrefix, StringComparison.Ordinal))
		{
			return;
		}
		string[] fields = payload.Substring(FramePrefix.Length).Split('|');
		if (fields.Length != 4
			|| !int.TryParse(fields[1], out int index)
			|| !int.TryParse(fields[2], out int total)
			|| index < 1 || index > total || total < 1)
		{
			LogHelper.Error("脚本渲染推送帧字段非法：" + payload.Substring(0, Math.Min(80, payload.Length)));
			return;
		}
		AssemblyBuffer assembly = Assemblies.GetOrAdd(fields[0], key => new AssemblyBuffer(total));
		if (assembly.Total != total)
		{
			Assemblies.TryRemove(fields[0], out _);
			LogHelper.Error("脚本渲染推送帧分片总数不一致：" + fields[0]);
			return;
		}
		assembly.Chunks[index - 1] = fields[3];
		if (Interlocked_Increment(ref assembly.Count) != total)
		{
			return;
		}
		Assemblies.TryRemove(fields[0], out _);
		try
		{
			string json = Encoding.UTF8.GetString(Convert.FromBase64String(string.Concat(assembly.Chunks)));
			Received?.Invoke(json);
		}
		catch (Exception ex)
		{
			LogHelper.Error("脚本渲染推送帧重组失败：" + ex.Message);
		}
	}

	private static int Interlocked_Increment(ref int value)
	{
		return System.Threading.Interlocked.Increment(ref value);
	}

	private sealed class AssemblyBuffer
	{
		internal AssemblyBuffer(int total)
		{
			Total = total;
			Chunks = new string[total];
		}

		internal int Total { get; }

		internal string[] Chunks { get; }

		internal int Count;
	}
}
