using System;
using System.IO;

namespace SunEyeVision.Tool.CameraMap;

/// <summary>
/// .iwcal 标定文件读写（原厂 36 字节 = 9 个 float32 小端，无头无尾无校验）。
///
/// 证据：
///   实机样本 artifacts/vm-evidence/samples/case1_translate100.iwcal / case2_rot45_s2.828.iwcal
///   均为 36 B；case2 为 FFFFFF3F FFFFFFBF …（float32 1.9999999，说明原厂按 float 路径生成矩阵）。
///   IMVSCameraMapModu.dll WriteCalibFile @0x18000d450：GetResult→GetTargetMatrix(9 float) 后 fwrite(buf,1,0x24)。
///   读取端 MatrixToParamCpp 的 ImportHomoMatrixWithPath 支持 .iwcal（MVDMatrixToParam.Net.xml：
///   ImportHomoMatrixWithPath 备注「iwcal文件或xml文件」），即 9 个 float32 行优先。
/// </summary>
internal static class CameraMapCalibFile
{
	internal const int FileSize = 9 * sizeof(float);

	/// <summary>写入 36 字节 .iwcal；矩阵顺序为行优先 [m00 m01 m02 m10 m11 m12 m20 m21 m22]。</summary>
	public static void Write(string path, float[] matrix)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			throw new InvalidOperationException("相机映射保存标定文件需要非空路径（原厂 SaveCalibPath 为空时不落盘）。");
		}
		if (matrix == null || matrix.Length != 9)
		{
			throw new ArgumentException("相机映射标定矩阵必须是 9 个 float（行优先 3×3）。", nameof(matrix));
		}

		byte[] buffer = new byte[FileSize];
		for (int i = 0; i < 9; i++)
		{
			BitConverter.TryWriteBytes(new Span<byte>(buffer, i * sizeof(float), sizeof(float)), matrix[i]);
		}
		// .NET 在 Windows x64 上 BitConverter 为小端；x86/x64 是本产品唯一目标平台。
		if (!BitConverter.IsLittleEndian)
		{
			throw new PlatformNotSupportedException("相机映射 .iwcal 要求小端 float32，当前平台为大端。");
		}

		File.WriteAllBytes(path, buffer);
	}

	/// <summary>读取 36 字节 .iwcal（供自测/后续标定加载使用）。</summary>
	public static float[] Read(string path)
	{
		byte[] buffer = File.ReadAllBytes(path);
		if (buffer.Length != FileSize)
		{
			throw new InvalidOperationException(
				$"相机映射标定文件长度 {buffer.Length} B，不是原厂的 36 B（9×float32）：「{path}」。");
		}

		float[] matrix = new float[9];
		for (int i = 0; i < 9; i++)
		{
			matrix[i] = BitConverter.ToSingle(buffer, i * sizeof(float));
		}
		return matrix;
	}
}
