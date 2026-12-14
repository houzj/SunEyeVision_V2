using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.CalibTransform;

/// <summary>
/// 标定转换模块（原厂 Calculation/IMVSCalibTransformModu）。
///
/// 端口与参数逐字沿用 modules/Calculation/IMVSCalibTransformModu/ 下的原厂声明：
///   输入 ImageSourceGroup/InputImage、Input Point(ImagePointX/Y)、ImagePointA、RefreshSignal、CalibMatrix；
///   输出 TransPoint(WorldPointX/Y 数组)、WorldPointA(数组)、PixelScale、TranslateX/Y、Rotate/Scale/Skew/Aspect、
///        CoordinatePoint(CoordinatePointX/Y，隐藏)；
///   参数 LoadCalibPath、CoordType（Algorithm.xml）。
/// 矩阵来源二选一：CalibMatrix 端口（9 float）优先；端口无值时读 LoadCalibPath。
///   仅支持 .iwcal（36 字节 = 9×float32 LE，无头无尾，实机取证 vm-evidence/calib-matrix-findings.md §3）；
///   .xml/.txt/.iccal 的字段布局未取证，显式拒绝，不猜。
/// 变换方向：CoordType=0 图像→物理（M）；CoordType=1 物理→图像（M⁻¹）。
/// </summary>
public class CalibTransformModule : SevModule
{
	public CalibTransformModule(object param)
		: base(param, "IMVSCalibTransformModu")
	{
	}

	public override void ExecuteModule()
	{
		double[] matrix = ResolveMatrix();
		int coordType = ParseEnum("CoordType");
		double[] applied = coordType == CalibTransformAlgorithm.CoordPhysical
			? CalibTransformAlgorithm.Invert(matrix)
			: matrix;
		double appliedRotation = CalibTransformAlgorithm.RotationDegrees(applied);

		IReadOnlyList<float> xs = ReadArray("Input Point", "ImagePointX", "输入点 X");
		IReadOnlyList<float> ys = ReadArray("Input Point", "ImagePointY", "输入点 Y");
		if (xs.Count != ys.Count)
		{
			throw new InvalidOperationException(
				$"标定转换输入点数量不一致：ImagePointX={xs.Count}、ImagePointY={ys.Count}");
		}
		if (xs.Count == 0)
		{
			throw new InvalidOperationException("标定转换输入点为空：Input Point 至少需要 1 个点");
		}

		IReadOnlyList<float> angles = ReadArray(null, "ImagePointA", "输入角度");
		int angleCount = angles.Count;
		if (angleCount != 0 && angleCount != xs.Count && angleCount != 1)
		{
			throw new InvalidOperationException(
				$"标定转换输入角度数量 {angleCount} 与点数 {xs.Count} 不匹配（只允许 1 个或与点同数）");
		}

		long started = Stopwatch.GetTimestamp();
		double[] worldXs = new double[xs.Count];
		double[] worldYs = new double[xs.Count];
		double[] worldAngles = new double[xs.Count];
		for (int i = 0; i < xs.Count; i++)
		{
			CalibTransformAlgorithm.TransformPoint(applied, xs[i], ys[i], out worldXs[i], out worldYs[i]);
			float inputAngle = angleCount == 0 ? 0f : angles[angleCount == 1 ? 0 : i];
			worldAngles[i] = inputAngle + appliedRotation;
		}

		CalibTransformAlgorithm.Decompose(matrix, out double translateX, out double translateY,
			out double rotate, out double scale, out double skew, out double aspect);
		double pixelScale = CalibTransformAlgorithm.PixelScale(matrix);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		ReportedResultOk = true;

		SevIO transPoint = RequireOutput("TransPoint");
		PublishOutputValue(transPoint.Children["WorldPointX"], ToObjects(worldXs));
		PublishOutputValue(transPoint.Children["WorldPointY"], ToObjects(worldYs));
		PublishOutputValue(RequireOutput("WorldPointA"), ToObjects(worldAngles));
		PublishOutputValue(RequireOutput("PixelScale"), new object[] { (float)pixelScale });
		PublishOutputValue(RequireOutput("TranslateX"), new object[] { (float)translateX });
		PublishOutputValue(RequireOutput("TranslateY"), new object[] { (float)translateY });
		PublishOutputValue(RequireOutput("Rotate"), new object[] { (float)rotate });
		PublishOutputValue(RequireOutput("Scale"), new object[] { (float)scale });
		PublishOutputValue(RequireOutput("Skew"), new object[] { (float)skew });
		PublishOutputValue(RequireOutput("Aspect"), new object[] { (float)aspect });

		// 隐藏端口 CoordinatePoint：与 TransPoint 互逆的坐标点（原厂 ProcessOutput 从独立数组写出）。
		double[] coordXs = new double[worldXs.Length];
		double[] coordYs = new double[worldYs.Length];
		for (int i = 0; i < worldXs.Length; i++)
		{
			CalibTransformAlgorithm.TransformPoint(
				CalibTransformAlgorithm.Invert(applied), worldXs[i], worldYs[i], out coordXs[i], out coordYs[i]);
		}
		SevIO coordinatePoint = RequireOutput("CoordinatePoint");
		PublishOutputValue(coordinatePoint.Children["CoordinatePointX"], ToObjects(coordXs));
		PublishOutputValue(coordinatePoint.Children["CoordinatePointY"], ToObjects(coordYs));
	}

	private double[] ResolveMatrix()
	{
		List<float> values = new List<float>();
		SevIO port = Inputs["CalibMatrix"];
		if (port != null)
		{
			int count = port.GetValueCount();
			for (int i = 0; i < count; i++)
			{
				object value = port.GetValue(ExecuteCount, i);
				if (value == null)
				{
					break;
				}
				values.Add(Convert.ToSingle(value, CultureInfo.InvariantCulture));
			}
		}
		if (values.Count > 0)
		{
			return CalibTransformAlgorithm.ParseMatrix(values, "端口 CalibMatrix");
		}

		string path = Params["LoadCalibPath"];
		if (string.IsNullOrWhiteSpace(path))
		{
			throw new InvalidOperationException(
				"标定转换没有标定矩阵：CalibMatrix 端口无值且 LoadCalibPath 为空（原厂 CalibMatrix return error）");
		}
		return LoadMatrixFile(path);
	}

	/// <summary>读标定文件：只支持 .iwcal（36 字节 9×float32 小端）；其它格式显式拒绝。</summary>
	internal static double[] LoadMatrixFile(string path)
	{
		string extension = Path.GetExtension(path) ?? string.Empty;
		if (!string.Equals(extension, ".iwcal", StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException(
				$"标定转换不支持标定文件格式 {extension}：本实现只支持 .iwcal（36 字节 9×float32），.xml/.iccal 等布局未取证");
		}
		if (!File.Exists(path))
		{
			throw new FileNotFoundException($"标定转换标定文件不存在：{path}", path);
		}
		byte[] bytes = File.ReadAllBytes(path);
		if (bytes.Length != 36)
		{
			throw new InvalidOperationException(
				$"标定转换 .iwcal 长度 {bytes.Length} 字节，原厂样本固定 36 字节（9×float32 LE）");
		}
		float[] values = new float[9];
		for (int i = 0; i < 9; i++)
		{
			values[i] = BitConverter.ToSingle(bytes, i * 4);
		}
		return CalibTransformAlgorithm.ParseMatrix(values, Path.GetFileName(path));
	}

	private IReadOnlyList<float> ReadArray(string groupName, string leafName, string displayName)
	{
		SevIO port;
		if (groupName == null)
		{
			port = Inputs[leafName] ?? throw new InvalidOperationException(
				$"标定转换缺少输入端口 {leafName}（检查 IMVSCalibTransformModu.xml 声明）");
		}
		else
		{
			SevIO group = Inputs[groupName] ?? throw new InvalidOperationException(
				$"标定转换缺少输入端口 {groupName}（检查 IMVSCalibTransformModu.xml 声明）");
			port = group.Children[leafName] ?? throw new InvalidOperationException(
				$"标定转换缺少输入端口 {groupName}/{leafName}（检查 IMVSCalibTransformModu.xml 声明）");
		}
		int count = port.GetValueCount();
		List<float> values = new List<float>(count);
		for (int i = 0; i < count; i++)
		{
			object value = port.GetValue(ExecuteCount, i);
			if (value == null)
			{
				break;
			}
			values.Add(Convert.ToSingle(value, CultureInfo.InvariantCulture));
		}
		return values;
	}

	private int ParseEnum(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"标定转换缺少参数 {key}（检查 IMVSCalibTransformModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"标定转换参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"标定转换缺少输出端口 {portName}（检查 IMVSCalibTransformModu.xml 声明）");
	}

	private static object[] ToObjects(double[] values)
	{
		object[] result = new object[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			result[i] = (float)values[i];
		}
		return result;
	}
}
