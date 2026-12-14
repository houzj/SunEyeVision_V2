using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.SinglePointGrab;

/// <summary>
/// 单点抓取模块（原厂 Calculation/SinglePointGrabModu）。
///
/// 端口逐字沿用 modules/Calculation/SinglePointGrabModu/ 声明：
///   ImagePoint(ImagePointX/Y)、ImagePointA、TeachPoint(TeachPointX/Y)、TeachPointA、
///   TeachSnapPoint(TeachSnapPointX/Y)、TeachSnapPointA、CalibMatrix、RefreshSignal、SnapPointDeltaAngle；
///   输出 InitPoint(InitPointX/Y)、InitPointAngle、OffsetX/Y/R、AbssetX/Y/R；
///   参数 FilePath/InitFlag/CalibType/SnapPointRotateEnable（Algorithm.xml）。
/// 矩阵来源：CalibMatrix 端口优先；端口无值时读 FilePath（仅 .iwcal）。
/// InitFlag=1 = 原厂「create Reference（BasicInit）」：抓取当前图像点/角度作为参考点并持久化；
///   InitFlag≠1 且从未建立参考点时显式报错（原厂参考标志为 0 时不执行计算）。
/// </summary>
public class SinglePointGrabModule : SevModule
{
	private bool _hasReference;
	private double _referenceX;
	private double _referenceY;
	private double _referenceAngle;
	private double _accumulatedSnapAngle;

	public SinglePointGrabModule(object param)
		: base(param, "SinglePointGrabModu")
	{
	}

	public override void ExecuteModule()
	{
		double[] matrix = ResolveMatrix();
		int calibType = ParseInt("CalibType");
		bool snapRotate = ParseBool("SnapPointRotateEnable", false);
		double snapDelta = ReadScalar("SnapPointDeltaAngle", 0);
		if (Math.Abs(snapDelta + 999.0) < 1e-6)
		{
			// 原厂 0xC8 默认 -999 表示未设置，ProcessOutput 归一化为 1.0。
			snapDelta = 1.0;
		}

		double imageX = ReadLeaf("ImagePoint", "ImagePointX", "图像点 X");
		double imageY = ReadLeaf("ImagePoint", "ImagePointY", "图像点 Y");
		double imageAngle = ReadScalar("ImagePointA", 0);
		double teachX = ReadLeaf("TeachPoint", "TeachPointX", "示教抓取点 X");
		double teachY = ReadLeaf("TeachPoint", "TeachPointY", "示教抓取点 Y");
		double teachAngle = ReadScalar("TeachPointA", 0);
		double snapX = ReadLeaf("TeachSnapPoint", "TeachSnapPointX", "示教拍照点 X");
		double snapY = ReadLeaf("TeachSnapPoint", "TeachSnapPointY", "示教拍照点 Y");
		double snapAngle = ReadScalar("TeachSnapPointA", 0);

		bool initFlag = ParseBool("InitFlag", false);
		if (initFlag)
		{
			_referenceX = imageX;
			_referenceY = imageY;
			_referenceAngle = imageAngle;
			_hasReference = true;
		}
		else if (!_hasReference)
		{
			throw new InvalidOperationException(
				"单点抓取尚未建立参考点：原厂要求先执行 create Reference（BasicInit）再运行；本实现用 InitFlag=1 建立参考");
		}

		if (snapRotate && calibType != GrabAlgorithm.CalibTypeTrans)
		{
			GrabAlgorithm.ApplySnapRotation(ref imageX, ref imageY, ref imageAngle,
				snapDelta, ref _accumulatedSnapAngle);
		}

		long started = Stopwatch.GetTimestamp();
		GrabAlgorithm.Output outcome = GrabAlgorithm.Run(new GrabAlgorithm.Input(
			matrix, calibType, snapDelta,
			imageX, imageY, imageAngle,
			_referenceX, _referenceY, _referenceAngle,
			teachX, teachY, teachAngle,
			snapX, snapY, snapAngle));
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		ReportedResultOk = true;

		SevIO initPoint = RequireOutput("InitPoint");
		PublishOutputValue(initPoint.Children["InitPointX"], new object[] { (float)_referenceX });
		PublishOutputValue(initPoint.Children["InitPointY"], new object[] { (float)_referenceY });
		PublishOutputValue(RequireOutput("InitPointAngle"), new object[] { (float)_referenceAngle });
		PublishOutputValue(RequireOutput("OffsetX"), new object[] { (float)outcome.OffsetX });
		PublishOutputValue(RequireOutput("OffsetY"), new object[] { (float)outcome.OffsetY });
		PublishOutputValue(RequireOutput("OffsetR"), new object[] { (float)outcome.OffsetR });
		PublishOutputValue(RequireOutput("AbssetX"), new object[] { (float)outcome.AbssetX });
		PublishOutputValue(RequireOutput("AbssetY"), new object[] { (float)outcome.AbssetY });
		PublishOutputValue(RequireOutput("AbssetR"), new object[] { (float)outcome.AbssetR });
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
			return CalibMatrix.Parse(values, "端口 CalibMatrix");
		}
		string path = Params["FilePath"];
		if (string.IsNullOrWhiteSpace(path))
		{
			throw new InvalidOperationException(
				"单点抓取没有标定矩阵：CalibMatrix 端口无值且 FilePath 为空（原厂 CalibMatrix return error）");
		}
		return CalibMatrix.LoadIwcal(path);
	}

	private double ReadLeaf(string groupName, string leafName, string displayName)
	{
		SevIO group = Inputs[groupName] ?? throw new InvalidOperationException(
			$"单点抓取缺少输入端口 {groupName}（检查 SinglePointGrabModu.xml 声明）");
		SevIO leaf = group.Children[leafName] ?? throw new InvalidOperationException(
			$"单点抓取缺少输入端口 {groupName}/{leafName}（检查 SinglePointGrabModu.xml 声明）");
		object value = leaf.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"单点抓取输入 {displayName} 本次执行无值");
		}
		return Convert.ToSingle(value, CultureInfo.InvariantCulture);
	}

	private double ReadScalar(string portName, int index)
	{
		SevIO port = Inputs[portName] ?? throw new InvalidOperationException(
			$"单点抓取缺少输入端口 {portName}（检查 SinglePointGrabModu.xml 声明）");
		object value = port.GetValue(ExecuteCount, index);
		if (value == null)
		{
			throw new InvalidOperationException($"单点抓取输入 {portName} 本次执行无值");
		}
		return Convert.ToSingle(value, CultureInfo.InvariantCulture);
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"单点抓取缺少参数 {key}（检查 SinglePointGrabModuAlgorithm.xml 声明）");
		}
		return int.Parse(text.Trim(), CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key, bool defaultValue)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			return defaultValue;
		}
		return string.Equals(text.Trim(), "True", StringComparison.OrdinalIgnoreCase)
			|| string.Equals(text.Trim(), "1", StringComparison.Ordinal);
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"单点抓取缺少输出端口 {portName}（检查 SinglePointGrabModu.xml 声明）");
	}
}
