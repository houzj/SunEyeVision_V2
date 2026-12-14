using System;

namespace SunEyeVision.Tool.ImageCorrectCalib;

/// <summary>
/// 畸变校正模式（原厂 IVmImageCorrectCalib.h:20-31 的 <c>CorrectModelEnum</c>，逐字照搬枚举值）。
/// 名值一一对应：透视 0x1 / 径向 0x2 / 径向透视 0x3。
/// </summary>
public enum CorrectModelEnum
{
	/// <summary>透视畸变校正（CorrectModel_CorrectModelLinear = 0x1）。</summary>
	CorrectModelLinear = 0x1,

	/// <summary>径向畸变校正（CorrectModel_CorrectModelRadial = 0x2）。</summary>
	CorrectModelRadial = 0x2,

	/// <summary>径向透视畸变校正（CorrectModel_CorrectModelPersRadial = 0x3）。</summary>
	CorrectModelPersRadial = 0x3
}

/// <summary>
/// 畸变校正 19 元 warp 矩阵载体（原厂 MVDAlgorithmSDK/Includes/Algorithms/ImageCorrectCalibCpp.h:31
/// <c>GetWarpMatrix(float fWarpMatrix[19])</c> / :39 <c>SetWarpMatrix</c>）。
/// 本仓把原厂 19 元浮点矩阵作为不透明数据承载：来源为 <c>.iccal</c> 标定文件导入
/// （<c>ImportCalibFile</c>，头文件 :151）或 SetWarpMatrix 直接写入；
/// 二进制字节布局未取证（CURRENT_TASK.md:249），代码层不解析/不自研系数，真机行为留用户验证。
/// </summary>
public sealed class ImageCorrectWarpMatrix
{
	/// <summary>原厂固定长度 19（ImageCorrectCalibCpp.h:31）。</summary>
	public const int ElementCount = 19;

	public float[] Values { get; }

	public ImageCorrectWarpMatrix()
	{
		Values = new float[ElementCount];
	}

	public ImageCorrectWarpMatrix(float[] values)
	{
		if (values == null || values.Length != ElementCount)
		{
			throw new ArgumentException($"warp 矩阵必须为 {ElementCount} 个 float（原厂 ImageCorrectCalibCpp.h:31）", nameof(values));
		}
		Values = (float[])values.Clone();
	}

	/// <summary>19 float → 76 字节小端二进制（本仓承载格式，非原厂 .iccal 格式）。</summary>
	public byte[] ToBytes()
	{
		byte[] buffer = new byte[ElementCount * 4];
		for (int i = 0; i < ElementCount; i++)
		{
			BitConverter.GetBytes(Values[i]).CopyTo(buffer, i * 4);
		}
		return buffer;
	}

	/// <summary>76 字节小端二进制 → 19 float。</summary>
	public static ImageCorrectWarpMatrix FromBytes(byte[] buffer)
	{
		if (buffer == null || buffer.Length < ElementCount * 4)
		{
			throw new ArgumentException($"warp 矩阵缓冲至少 {ElementCount * 4} 字节", nameof(buffer));
		}
		float[] values = new float[ElementCount];
		for (int i = 0; i < ElementCount; i++)
		{
			values[i] = BitConverter.ToSingle(buffer, i * 4);
		}
		return new ImageCorrectWarpMatrix(values);
	}

	/// <summary>矩阵是否全零（即尚未导入标定 / 未 SetWarpMatrix）。</summary>
	public bool IsEmpty
	{
		get
		{
			for (int i = 0; i < ElementCount; i++)
			{
				if (Values[i] != 0f)
				{
					return false;
				}
			}
			return true;
		}
	}
}

/// <summary>
/// 畸变校正执行结果载体（原厂 IVmImageCorrectCalib.h:73-90 的 <c>ImageCorrectCalibResults</c>：
/// <c>GetModuStatus</c> + <c>GetOutputImage</c>）。
/// </summary>
public sealed class ImageCorrectCalibResult
{
	public int ModuStatus { get; set; }

	/// <summary>校正后图像（MONO8 / 与输入同格式），字节缓冲。</summary>
	public byte[] OutputImage { get; set; }

	public int OutputWidth { get; set; }

	public int OutputHeight { get; set; }

	public uint OutputPixelFormat { get; set; }
}
