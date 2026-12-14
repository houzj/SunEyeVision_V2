using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.ScaleTransform;

/// <summary>
/// 尺度转换模块（原厂 Calculation/IMVSScaleTransformModu）。
///
/// 端口逐字沿用原厂声明：
///   输入 ImageSourceGroup/InputImage、ImageDist（必填）、RefreshSignal、PixelEquivalentCorrectInfo；
///   输出 PixelScale、PhyDist、PixDist、TranslateX/Y、Rotate/Scale/Skew/Aspect；
///   参数 LoadCalibPath。
/// 矩阵只能来自 LoadCalibPath（本实现只支持 .iwcal 36 字节 9×float32 LE；其它格式显式拒绝）。
/// PixelEquivalentCorrectInfo（界面名 PixelEquivalent_Correct Info）语义未取证：一旦有输入即显式拒绝，
///   避免把「像素当量校正信息」当成普通比例系数静默算错。
/// </summary>
public class ScaleTransformModule : SevModule
{
	public ScaleTransformModule(object param)
		: base(param, "IMVSScaleTransformModu")
	{
	}

	public override void ExecuteModule()
	{
		RejectPixelEquivalentCorrectInfo();

		double[] matrix = ResolveMatrix();
		double pixelScale = ScaleTransformAlgorithm.PixelScale(matrix);

		float imageDistance = ReadScalar("ImageDist", "图像距离");
		double pixDistance = imageDistance;
		double phyDistance = pixDistance * pixelScale;

		ScaleTransformAlgorithm.Decompose(matrix, out double translateX, out double translateY,
			out double rotate, out double scale, out double skew, out double aspect);

		long started = Stopwatch.GetTimestamp();
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		ReportedResultOk = true;
		PublishOutputValue(RequireOutput("PixelScale"), new object[] { (float)pixelScale });
		PublishOutputValue(RequireOutput("PhyDist"), new object[] { (float)phyDistance });
		PublishOutputValue(RequireOutput("PixDist"), new object[] { (float)pixDistance });
		PublishOutputValue(RequireOutput("TranslateX"), new object[] { (float)translateX });
		PublishOutputValue(RequireOutput("TranslateY"), new object[] { (float)translateY });
		PublishOutputValue(RequireOutput("Rotate"), new object[] { (float)rotate });
		PublishOutputValue(RequireOutput("Scale"), new object[] { (float)scale });
		PublishOutputValue(RequireOutput("Skew"), new object[] { (float)skew });
		PublishOutputValue(RequireOutput("Aspect"), new object[] { (float)aspect });
	}

	private void RejectPixelEquivalentCorrectInfo()
	{
		SevIO port = Inputs["PixelEquivalentCorrectInfo"];
		if (port == null)
		{
			return;
		}
		int count = port.GetValueCount();
		for (int i = 0; i < count; i++)
		{
			object value = port.GetValue(ExecuteCount, i);
			if (value == null)
			{
				continue;
			}
			float scale = Convert.ToSingle(value, CultureInfo.InvariantCulture);
			if (Math.Abs(scale) > float.Epsilon)
			{
				throw new InvalidOperationException(
					"尺度转换 PixelEquivalentCorrectInfo 已接入值：像素当量校正信息的语义未取证，本实现拒绝该分支（不猜）");
			}
		}
	}

	private double[] ResolveMatrix()
	{
		string path = Params["LoadCalibPath"];
		if (string.IsNullOrWhiteSpace(path))
		{
			throw new InvalidOperationException("尺度转换缺少参数 LoadCalibPath（原厂标定矩阵只从此参数读取）");
		}
		return LoadMatrixFile(path);
	}

	internal static double[] LoadMatrixFile(string path)
	{
		string extension = Path.GetExtension(path) ?? string.Empty;
		if (!string.Equals(extension, ".iwcal", StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException(
				$"尺度转换不支持标定文件格式 {extension}：本实现只支持 .iwcal（36 字节 9×float32），.xml/.iccal 等布局未取证");
		}
		if (!File.Exists(path))
		{
			throw new FileNotFoundException($"尺度转换标定文件不存在：{path}", path);
		}
		byte[] bytes = File.ReadAllBytes(path);
		if (bytes.Length != 36)
		{
			throw new InvalidOperationException(
				$"尺度转换 .iwcal 长度 {bytes.Length} 字节，原厂样本固定 36 字节（9×float32 LE）");
		}
		float[] values = new float[9];
		for (int i = 0; i < 9; i++)
		{
			values[i] = BitConverter.ToSingle(bytes, i * 4);
		}
		return ScaleTransformAlgorithm.ParseMatrix(values, Path.GetFileName(path));
	}

	private float ReadScalar(string portName, string displayName)
	{
		SevIO port = Inputs[portName] ?? throw new InvalidOperationException(
			$"尺度转换缺少输入端口 {portName}（检查 IMVSScaleTransformModu.xml 声明）");
		object value = port.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"尺度转换输入 {displayName} 本次执行无值（原厂 ImageDist 为必填端口）");
		}
		return Convert.ToSingle(value, CultureInfo.InvariantCulture);
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"尺度转换缺少输出端口 {portName}（检查 IMVSScaleTransformModu.xml 声明）");
	}
}
