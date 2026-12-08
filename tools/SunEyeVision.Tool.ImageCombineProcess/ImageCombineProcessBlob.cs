using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.Tool.ImageCombineProcess;

/// <summary>
/// 原厂 <c>IMAGEPROCESS_COMBINATION_INFO</c> 的字节布局（二进制参数 <c>ImageProcessInfo</c>）。
///
/// 结构逐字段取自原厂 <c>IMVSImageCombineProcessModuControl.dll</c> 的
/// <c>IMAGEPROCESS_COMBINATION_INFO</c> / <c>IMAGEPROCESS_SINGLE_INFO</c> / <c>IMAGEPROCESS_PARAM_INFO</c>
/// 三个 <c>StructLayout</c> 声明，并与原生侧 <c>CMyAlgorithmManager::Process</c>（IMVSImageCombineProcessModu.dll，
/// SHA256 08603e8ee31212272d7bbe5705a202d65b3979b695f40275978c2a5f164fbe9e）@0x180022550 的读法一致：
///
/// <code>
/// 偏移 0x0000  int32  nProcessCount                      （Process 中 this+0x15e44）
/// 偏移 0x0004  SINGLE_INFO[32] stProcessInfo             （每项 0x49C，Process 中 this+0x15e48 + i*0x49C）
///   SINGLE_INFO:
///    +0x000  int32   nParamCount                          （Process 中 *(int*)param_2）
///    +0x004  int32   nTypeIndex  1 二值化 2 形态学 3 滤波 4 增强 5 阴影校正
///                                                         （Process 中 *(int*)(p_Var7+4) 分发）
///    +0x008  PARAM_INFO[32] stParamInfo                    （每项 0x24）
///      PARAM_INFO: +0x00 int32 nAlgorithmIndex（如 0x070501）
///                  +0x04 char[16] chszValue（ASCII 数字串）
///                  +0x14 int32[4] nReserved
///    +0x488  bool    bEnabled                             （Process 中 p_Var7[0x488] != 0 才执行）
///    +0x48C  int32[4] nReserved
/// 偏移 0x9384  int32[4] nReserved
/// </code>
///
/// 偏移由原厂控件程序集的封送布局实测确认（`Marshal.SizeOf` / `Marshal.OffsetOf`）：
/// `PARAM_INFO`=0x24、`SINGLE_INFO`=0x49C、`COMBINATION_INFO`=37780(0x9394)、
/// `stProcessInfo`=4、`stParamInfo`=8、`bEnabled`=0x488、`nReserved`=0x48C。
/// 与原生 Process 的 `this+0x15e44`/`this+0x15e48` 相差 4 一致。
///
/// 原厂控件按 <c>Marshal.StructureToPtr</c> 写整块结构，因此这里按固定偏移手写读写，
/// 不依赖托管 struct 的封送对齐，保证与原厂字节可互换。
/// </summary>
internal static class ImageCombineProcessBlob
{
	/// <summary>组合信息头长度（仅 nProcessCount；<c>stProcessInfo</c> 实测偏移 4）。</summary>
	public const int HeaderSize = 4;

	/// <summary>单个处理步骤的字节长度（原厂 <c>IMAGEPROCESS_SINGLE_INFO</c>）。</summary>
	public const int StepSize = 0x49C;

	/// <summary>单个步骤内参数项数上限（原厂 <c>stParamInfo[32]</c>）。</summary>
	public const int MaxParamsPerStep = 32;

	/// <summary>单个参数项字节长度（原厂 <c>IMAGEPROCESS_PARAM_INFO</c>：4 + 16 + 16）。</summary>
	public const int ParamSize = 0x24;

	/// <summary>步骤数上限（原厂 <c>stProcessInfo[32]</c>；控件「添加」按钮在 <c>Items.Count == 32</c> 时禁用）。</summary>
	public const int MaxSteps = 32;

	/// <summary>步骤内 bEnabled 偏移（Process 中 <c>p_Var7[0x488]</c>）。</summary>
	private const int EnabledOffset = 0x488;

	/// <summary>参数项内整型索引偏移。</summary>
	private const int ParamIndexOffset = 0;

	/// <summary>参数项内值字符串偏移（<c>char[16]</c>）。</summary>
	private const int ParamValueOffset = 4;

	/// <summary>参数项内值字符串容量（含结尾 0）。</summary>
	private const int ParamValueLength = 16;

	/// <summary>整个结构的字节长度（头部 + 32 步 + 4 个保留整型）。</summary>
	public const int BlobSize = HeaderSize + MaxSteps * StepSize + 16;

	/// <summary>
	/// 解析整块参数；<paramref name="blob"/> 为空表示「尚未添加任何处理步骤」，返回空链（原厂控件
	/// <c>GetData</c> 在 <c>array == null || array.Length == 0</c> 时同样直接返回）。
	/// 长度不足或步数越界直接报错，不静默截断。
	/// </summary>
	public static List<ImageProcessStep> Parse(byte[] blob)
	{
		List<ImageProcessStep> steps = new List<ImageProcessStep>();
		if (blob == null || blob.Length == 0)
		{
			return steps;
		}
		if (blob.Length < HeaderSize)
		{
			throw new InvalidOperationException(
				$"图像合成参数 ImageProcessInfo 长度 {blob.Length} 不足组合信息头 {HeaderSize} 字节（原厂 IMAGEPROCESS_COMBINATION_INFO）");
		}
		int count = BitConverter.ToInt32(blob, 0);
		if (count < 0 || count > MaxSteps)
		{
			throw new InvalidOperationException(
				$"图像合成参数 ImageProcessInfo 的处理步骤数 {count} 超出原厂允许范围 0..{MaxSteps}（stProcessInfo[32]）");
		}
		int required = HeaderSize + count * StepSize;
		if (blob.Length < required)
		{
			throw new InvalidOperationException(
				$"图像合成参数 ImageProcessInfo 长度 {blob.Length} 不足 {count} 个步骤所需的 {required} 字节");
		}
		for (int i = 0; i < count; i++)
		{
			steps.Add(ParseStep(blob, HeaderSize + i * StepSize));
		}
		return steps;
	}

	private static ImageProcessStep ParseStep(byte[] blob, int offset)
	{
		ImageProcessStep step = new ImageProcessStep
		{
			TypeIndex = BitConverter.ToInt32(blob, offset + 4),
			Enabled = blob[offset + EnabledOffset] != 0
		};
		int paramCount = BitConverter.ToInt32(blob, offset);
		if (paramCount < 0 || paramCount > MaxParamsPerStep)
		{
			throw new InvalidOperationException(
				$"图像合成步骤参数个数 {paramCount} 超出原厂允许范围 0..{MaxParamsPerStep}（stParamInfo[32]）");
		}
		for (int i = 0; i < paramCount; i++)
		{
			int paramOffset = offset + 8 + i * ParamSize;
			int algorithmIndex = BitConverter.ToInt32(blob, paramOffset + ParamIndexOffset);
			string value = ReadAnsi(blob, paramOffset + ParamValueOffset, ParamValueLength);
			step.Parameters[algorithmIndex] = value;
		}
		return step;
	}

	/// <summary>按原厂 <c>char[16]</c> 读取 ASCII 值串（到第一个 0 为止）。</summary>
	private static string ReadAnsi(byte[] blob, int offset, int length)
	{
		int end = offset;
		int limit = offset + length;
		while (end < limit && blob[end] != 0)
		{
			end++;
		}
		return Encoding.ASCII.GetString(blob, offset, end - offset);
	}

	/// <summary>
	/// 按原厂布局写整块参数（供自测与参数页写回共用）。
	/// 步骤数超出 32 直接报错，与原厂「添加」按钮禁用条件一致。
	/// </summary>
	public static byte[] Build(IReadOnlyList<ImageProcessStep> steps)
	{
		if (steps == null)
		{
			throw new ArgumentNullException(nameof(steps));
		}
		if (steps.Count > MaxSteps)
		{
			throw new InvalidOperationException($"图像合成处理步骤数 {steps.Count} 超出原厂上限 {MaxSteps}");
		}
		byte[] blob = new byte[BlobSize];
		BitConverter.GetBytes(steps.Count).CopyTo(blob, 0);
		for (int i = 0; i < steps.Count; i++)
		{
			WriteStep(blob, HeaderSize + i * StepSize, steps[i]);
		}
		return blob;
	}

	private static void WriteStep(byte[] blob, int offset, ImageProcessStep step)
	{
		if (step == null)
		{
			throw new ArgumentNullException(nameof(step));
		}
		BitConverter.GetBytes(step.TypeIndex).CopyTo(blob, offset + 4);
		blob[offset + EnabledOffset] = step.Enabled ? (byte)1 : (byte)0;
		List<int> indices = new List<int>(step.Parameters.Keys);
		if (indices.Count > MaxParamsPerStep)
		{
			throw new InvalidOperationException(
				$"图像合成步骤参数个数 {indices.Count} 超出原厂上限 {MaxParamsPerStep}");
		}
		indices.Sort();
		BitConverter.GetBytes(indices.Count).CopyTo(blob, offset);
		for (int i = 0; i < indices.Count; i++)
		{
			int paramOffset = offset + 8 + i * ParamSize;
			BitConverter.GetBytes(indices[i]).CopyTo(blob, paramOffset + ParamIndexOffset);
			byte[] text = Encoding.ASCII.GetBytes(step.Parameters[indices[i]] ?? string.Empty);
			if (text.Length >= ParamValueLength)
			{
				throw new InvalidOperationException(
					$"图像合成参数值 \"{step.Parameters[indices[i]]}\" 超出原厂 char[16] 容量");
			}
			Array.Copy(text, 0, blob, paramOffset + ParamValueOffset, text.Length);
		}
	}
}

/// <summary>
/// 一个处理步骤（原厂 <c>IMAGEPROCESS_SINGLE_INFO</c> 的托管投影）：
/// <see cref="TypeIndex"/> 决定算法类别，<see cref="Parameters"/> 按 AlgorithmIndex 存放参数值串，
/// <see cref="Enabled"/> 对应 <c>bEnabled</c>。
/// </summary>
internal sealed class ImageProcessStep
{
	/// <summary>类别索引：1 二值化、2 形态学、3 滤波、4 增强、5 阴影校正（Process 0x180022550 的分发常数）。</summary>
	public int TypeIndex;

	/// <summary>该步骤是否启用（原厂 <c>bEnabled</c>；Process 中为 0 时整步跳过）。</summary>
	public bool Enabled = true;

	/// <summary>参数表：AlgorithmIndex（如 0x070501）→ 值串。</summary>
	public Dictionary<int, string> Parameters = new Dictionary<int, string>();
}

/// <summary>步骤类别常数（Process 0x180022550 中 <c>*(int *)(p_Var7 + 4)</c> 的取值）。</summary>
internal static class ImageProcessTypes
{
	public const int Binary = 1;

	public const int Morph = 2;

	public const int Filter = 3;

	public const int Enhance = 4;

	public const int ShadeCorrect = 5;
}

/// <summary>
/// 参数取值解析：原厂参数页把 NameValueItem 的值按 <c>char[16]</c> 原样写入，
/// 值可能写成 <c>0x1</c> 十六进制或 <c>1</c> 十进制（ImageProcessCategory XML 的 CurValue 用 0x 前缀）。
/// </summary>
internal static class ImageProcessValue
{
	public static int ToInt(IReadOnlyDictionary<int, string> parameters, int algorithmIndex, int defaultValue)
	{
		if (parameters == null || !parameters.TryGetValue(algorithmIndex, out string text) || string.IsNullOrWhiteSpace(text))
		{
			return defaultValue;
		}
		return (int)Math.Round(ToDouble(parameters, algorithmIndex, defaultValue));
	}

	public static double ToDouble(IReadOnlyDictionary<int, string> parameters, int algorithmIndex, double defaultValue)
	{
		if (parameters == null || !parameters.TryGetValue(algorithmIndex, out string text) || string.IsNullOrWhiteSpace(text))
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
			throw new InvalidOperationException($"图像合成参数 0x{algorithmIndex:X6} 的取值无法解析为整数：{text}");
		}
		if (int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out int integer))
		{
			return integer;
		}
		if (double.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out double real))
		{
			return real;
		}
		throw new InvalidOperationException($"图像合成参数 0x{algorithmIndex:X6} 的取值无法解析：{text}");
	}
}
