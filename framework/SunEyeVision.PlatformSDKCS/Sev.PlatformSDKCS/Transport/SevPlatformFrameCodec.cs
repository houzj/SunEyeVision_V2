using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 服务端与客户端之间的报文帧。
///
/// 原厂报文是 ASCII 文本 <c>"&lt;十进制宏号&gt;-&lt;载荷&gt;"</c>
/// （<c>CServerManager::ParsePubBuf</c>，<c>.testdata/rea/imvs6000-pseudocode/06044_1806be0c0</c>：
/// <c>memchr(buf,'-')</c> → <c>atoi</c> 得宏号，<c>'-'</c> 之后为载荷）。
/// 原厂用 nanomsg 之类的消息库传输，消息边界由库保证；本产品不引用原厂 DLL，
/// 用长度前缀给出同样的「一条消息 = 一段文本」语义。
/// </summary>
internal static class SevPlatformFrameCodec
{
	/// <summary>帧头长度前缀（小端 int32）。</summary>
	internal const int HeaderSize = 4;

	/// <summary>单帧上限（原厂共享内存块另走独立通道，这里只承载控制报文）。</summary>
	internal const int MaxFrameSize = 8 * 1024 * 1024;

	/// <summary>把一条报文编码成帧：4 字节长度 + UTF-8 文本。</summary>
	internal static byte[] Encode(string text)
	{
		byte[] body = Encoding.UTF8.GetBytes(text ?? string.Empty);
		if (body.Length > MaxFrameSize)
		{
			throw new ArgumentOutOfRangeException(nameof(text), $"报文 {body.Length} 字节超过单帧上限 {MaxFrameSize}。");
		}
		byte[] frame = new byte[HeaderSize + body.Length];
		BitConverter.TryWriteBytes(frame.AsSpan(0, HeaderSize), body.Length);
		Buffer.BlockCopy(body, 0, frame, HeaderSize, body.Length);
		return frame;
	}

	/// <summary>异步读取一帧；连接正常关闭返回 null。</summary>
	internal static async Task<string> ReadAsync(Stream stream, CancellationToken cancellationToken)
	{
		byte[] header = new byte[HeaderSize];
		int filled = 0;
		while (filled < HeaderSize)
		{
			int read = await stream.ReadAsync(header.AsMemory(filled, HeaderSize - filled), cancellationToken).ConfigureAwait(false);
			if (read == 0)
			{
				return null;
			}
			filled += read;
		}
		int length = BitConverter.ToInt32(header, 0);
		if (length < 0 || length > MaxFrameSize)
		{
			throw new InvalidDataException($"帧长度 {length} 非法（上限 {MaxFrameSize}）。");
		}
		if (length == 0)
		{
			return string.Empty;
		}
		byte[] body = new byte[length];
		filled = 0;
		while (filled < length)
		{
			int read = await stream.ReadAsync(body.AsMemory(filled, length - filled), cancellationToken).ConfigureAwait(false);
			if (read == 0)
			{
				throw new EndOfStreamException($"帧体只读到 {filled}/{length} 字节。");
			}
			filled += read;
		}
		return Encoding.UTF8.GetString(body);
	}

	/// <summary>按原厂格式拆分报文：第一个 <c>'-'</c> 之前是宏号，之后是载荷。</summary>
	internal static bool TryParse(string text, out uint command, out string payload)
	{
		command = 0u;
		payload = string.Empty;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		int split = text.IndexOf('-');
		if (split < 0)
		{
			// 原厂对无分隔符的报文按 atoi 取整段，负数判协议错。
			if (!int.TryParse(text, out int whole) || whole < 0)
			{
				return false;
			}
			command = (uint)whole;
			return true;
		}
		if (!int.TryParse(text.Substring(0, split), out int parsed) || parsed < 0)
		{
			return false;
		}
		command = (uint)parsed;
		payload = text.Substring(split + 1);
		return true;
	}

	/// <summary>按原厂格式拼报文。</summary>
	internal static string Compose(uint command, string payload)
	{
		return payload == null ? command.ToString() : $"{command}-{payload}";
	}

	/// <summary>
	/// 按分隔符拆字段。原厂不同命令用不同分隔符：
	/// 命令码与推送字段用 <c>'-'</c>（<c>strtok_s(buf,"-")</c>），
	/// 错误应答用 <c>'*'</c>（<c>_snprintf(param_3, n, "Err*%d", 0xe0000109)</c>，
	/// 见 <c>PlatformManager/02140_18061bb30</c> 的 <c>UNK_1807d7c04</c>）。
	/// </summary>
	internal static string[] SplitFields(string text, char separator)
	{
		if (string.IsNullOrEmpty(text))
		{
			return Array.Empty<string>();
		}
		return text.Split(separator);
	}

	/// <summary>原厂错误应答文本：<c>"Err*&lt;错误码&gt;"</c>（<c>_snprintf(...,"Err*%d",code)</c>）。</summary>
	internal static string ComposeError(int code)
	{
		return $"Err*{code}";
	}

	/// <summary>解析错误应答；成功返回 true 并给出错误码。</summary>
	internal static bool TryParseError(string text, out int code)
	{
		code = 0;
		if (string.IsNullOrEmpty(text) || !text.StartsWith("Err*", StringComparison.Ordinal))
		{
			return false;
		}
		return int.TryParse(text.Substring(4), out code);
	}
}
