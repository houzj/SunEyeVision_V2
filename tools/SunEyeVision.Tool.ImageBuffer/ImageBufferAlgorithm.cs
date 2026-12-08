using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ImageBuffer;

/// <summary>
/// 原厂取值域与缺省值：逐条取自 <c>ImageBufferModule.dll</c>
/// （SHA256 ab8850d7a747df693152ef7e095a5e0ef87eff9410c2424e9b7c84e435717869）
/// 的 <c>?Process@CImageBufferModule@@UEAAHPEAX0@Z</c> @0x18000de30。
/// </summary>
internal static class ImageBufferLimits
{
	/// <summary>0x18000de30：<c>if (0xf &lt; local_438)</c> 判为越界 → 返回 <c>-0x1ffffce4</c>。</summary>
	public const int MaxBufferCount = 15;

	/// <summary>0x18000de30：<c>local_438</c> 初值 <c>0xf</c>，<c>VM_M_GetInt(param,"BufferCount",…)</c> 成功后覆盖。</summary>
	public const int DefaultBufferCount = 15;

	/// <summary>0x18000de30：<c>local_434[0]</c> 初值 <c>1</c>，<c>VM_M_GetInt(param,"RefreshFlag",…)</c> 成功后覆盖。</summary>
	public const int DefaultRefreshFlag = 1;

	/// <summary>0x18000de30：<c>if (local_434[0] == 1)</c> 才读输入并入队。</summary>
	public const int RefreshFlagEnable = 1;

	/// <summary>0x18000de30：越界与无输入失败共用的返回码 <c>-0x1ffffce4</c>（日志串 <c>0xe000031c</c>）。</summary>
	public const uint FailureCode = 0xE000031Cu;
}

/// <summary>
/// 图像缓存队列（原厂 <c>CImageBufferModule</c> 的成员链表 <c>this+0xd0</c> / 计数 <c>this+0xd8</c>）。
///
/// 语义逐条取自 0x18000de30：
/// ① <c>RefreshFlag == 1</c> 时读输入图，<c>CopyImage</c>（0x18000e6a0）深拷贝后追加到链表尾部，计数 +1；
/// ② 追加后 <c>while (size &gt; BufferCount)</c> 从头部弹出（对应 <c>PopFrontImage</c> 0x18000e970）；
/// ③ 输出阶段从头遍历链表，按位置 i 发布 <c>OutImage{i}</c>（<c>SetOutImage</c> 0x18000e760），
///    i=0 为最早一帧，i=count-1 为最新一帧；
/// ④ <c>RefreshFlag != 1</c> 时不读输入、不裁剪，直接按现有链表发布。
///
/// 本类是纯状态机，不依赖平台对象，供执行链与自测共用。
/// </summary>
internal sealed class ImageBufferState
{
	private readonly List<ImageData> _frames = new List<ImageData>();

	public int Count => _frames.Count;

	/// <summary>入队一帧并裁剪到 <paramref name="capacity"/>（原厂追加后立即裁剪）。</summary>
	public void Push(ImageData image, int capacity)
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		_frames.Add(Clone(image));
		while (_frames.Count > capacity)
		{
			_frames.RemoveAt(0);
		}
	}

	/// <summary>清空（原厂 <c>ResetMember</c> 0x18000dcd0 的链表复位路径；Init 时调用）。</summary>
	public void Clear()
	{
		_frames.Clear();
	}

	/// <summary>按原厂遍历顺序返回快照：索引 0 = 最早保留帧，末位 = 最新帧。</summary>
	public IReadOnlyList<ImageData> Snapshot()
	{
		return _frames.ToArray();
	}

	/// <summary>
	/// 深拷贝。原厂在追加前调用 <c>CopyImage</c>（0x18000e6a0），因此缓存的帧不随后续图像复用被改写。
	/// </summary>
	public static ImageData Clone(ImageData source)
	{
		return new ImageData
		{
			Width = source.Width,
			Height = source.Height,
			ImageBuffer = source.ImageBuffer == null ? null : (byte[])source.ImageBuffer.Clone(),
			Size = source.Size,
			PixelFormat = source.PixelFormat,
			DetailedPixelFormat = source.DetailedPixelFormat
		};
	}
}

/// <summary>
/// 图像缓存的参数判定与入队规则（原厂 Collection/ImageBufferModule，纯逻辑部分）。
/// </summary>
internal static class ImageBufferAlgorithm
{
	/// <summary>
	/// 0x18000de30：<c>BufferCount &lt; 0</c> 或 <c>0xf &lt; BufferCount</c> 即失败，原厂返回 <c>-0x1ffffce4</c>。
	/// 本方按平台口径抛 <see cref="InvalidOperationException"/> 并保留原厂返回码。
	/// </summary>
	public static void ValidateBufferCount(int bufferCount)
	{
		if (bufferCount < 0 || bufferCount > ImageBufferLimits.MaxBufferCount)
		{
			throw new InvalidOperationException(
				$"图像缓存参数 BufferCount={bufferCount} 超出原厂允许范围 0..{ImageBufferLimits.MaxBufferCount}（原厂返回码 0x{ImageBufferLimits.FailureCode:X8}）");
		}
	}

	/// <summary>0x18000de30：仅当 <c>RefreshFlag == 1</c> 时读取输入并入队。</summary>
	public static bool ShouldAppend(int refreshFlag)
	{
		return refreshFlag == ImageBufferLimits.RefreshFlagEnable;
	}

	/// <summary>参数缺失时按原厂初值取缺省（0x18000de30 的 <c>local_438</c> / <c>local_434[0]</c> 初值）。</summary>
	public static int ParseIntOrDefault(string text, int defaultValue)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return defaultValue;
		}
		string trimmed = text.Trim();
		if (trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			if (int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int hex))
			{
				return hex;
			}
		}
		else if (int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			return value;
		}
		throw new InvalidOperationException($"图像缓存参数取值无法解析：{text}");
	}

	/// <summary>执行一次入队：<paramref name="refreshFlag"/> 为 1 时把 <paramref name="image"/> 追加并按容量裁剪。</summary>
	public static void Run(ImageBufferState state, ImageData image, int bufferCount, int refreshFlag)
	{
		if (state == null)
		{
			throw new ArgumentNullException(nameof(state));
		}
		ValidateBufferCount(bufferCount);
		if (!ShouldAppend(refreshFlag))
		{
			return;
		}
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image), "图像缓存 RefreshFlag=1 时必须提供输入图像（0x18000de30 GetInImage 失败即返回错误码）");
		}
		state.Push(image, bufferCount);
	}
}
