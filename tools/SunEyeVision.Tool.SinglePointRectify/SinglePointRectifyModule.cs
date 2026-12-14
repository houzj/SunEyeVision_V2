using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.SinglePointRectify;

/// <summary>
/// 单点校正模块（原厂 Calculation/SinglePointRectifyModu）。
///
/// 端口逐字沿用 modules/Calculation/SinglePointRectifyModu/ 声明：
///   ImagePoint/ImagePointA、TeachPoint/TeachPointA、TeachSnapPoint/TeachSnapPointA（声明保留但算法不参与）、
///   CalibMatrix、RefreshSignal、SnapPointDeltaAngle；
///   输出 InitPoint/InitPointAngle、OffsetX/Y/R、AbssetX/Y/R；
///   参数 FilePath/InitFlag/CalibType/SnapPointRotateEnable（后者与 CalibType≠0 同时开启时显式拒绝）。
/// 与单点抓取的区别（原厂 0x18000D8C0 对比 0x18000DD20）：偏移取「参考 − 当前」，供纠偏回到示教位；
/// 且原厂校正模块不使用 TeachSnapPoint，只有抓取模块按拍照点做旋转补偿。
/// </summary>
public class SinglePointRectifyModule : SevModule
{
	private bool _hasReference;
	private double _referenceX;
	private double _referenceY;
	private double _referenceAngle;

	public SinglePointRectifyModule(object param)
		: base(param, "SinglePointRectifyModu")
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
			snapDelta = 1.0;
		}

		double imageX = ReadLeaf("ImagePoint", "ImagePointX", "图像点 X");
		double imageY = ReadLeaf("ImagePoint", "ImagePointY", "图像点 Y");
		double imageAngle = ReadScalar("ImagePointA", 0);
		double teachX = ReadLeaf("TeachPoint", "TeachPointX", "示教点 X");
		double teachY = ReadLeaf("TeachPoint", "TeachPointY", "示教点 Y");
		double teachAngle = ReadScalar("TeachPointA", 0);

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
				"单点校正尚未建立参考点：原厂要求先执行 create Reference（BasicInit）再运行；本实现用 InitFlag=1 建立参考");
		}

		if (snapRotate && calibType != RectifyAlgorithm.CalibTypeTrans)
		{
			throw new InvalidOperationException(
				"单点校正 SnapPointRotateEnable 分支未实现：原厂 0x18000D8C0 把 SnapPointDeltaAngle 字段取反后回写复用，累计角语义未取证，本实现拒绝该分支（不猜）");
		}

		long started = Stopwatch.GetTimestamp();
		RectifyAlgorithm.Output outcome = RectifyAlgorithm.Run(new RectifyAlgorithm.Input(
			matrix, calibType, snapDelta,
			imageX, imageY, imageAngle,
			_referenceX, _referenceY, _referenceAngle,
			teachX, teachY, teachAngle));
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
				"单点校正没有标定矩阵：CalibMatrix 端口无值且 FilePath 为空（原厂 CalibMatrix return error）");
		}
		return CalibMatrix.LoadIwcal(path);
	}

	private double ReadLeaf(string groupName, string leafName, string displayName)
	{
		SevIO group = Inputs[groupName] ?? throw new InvalidOperationException(
			$"单点校正缺少输入端口 {groupName}（检查 SinglePointRectifyModu.xml 声明）");
		SevIO leaf = group.Children[leafName] ?? throw new InvalidOperationException(
			$"单点校正缺少输入端口 {groupName}/{leafName}（检查 SinglePointRectifyModu.xml 声明）");
		object value = leaf.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"单点校正输入 {displayName} 本次执行无值");
		}
		return Convert.ToSingle(value, CultureInfo.InvariantCulture);
	}

	private double ReadScalar(string portName, int index)
	{
		SevIO port = Inputs[portName] ?? throw new InvalidOperationException(
			$"单点校正缺少输入端口 {portName}（检查 SinglePointRectifyModu.xml 声明）");
		object value = port.GetValue(ExecuteCount, index);
		if (value == null)
		{
			throw new InvalidOperationException($"单点校正输入 {portName} 本次执行无值");
		}
		return Convert.ToSingle(value, CultureInfo.InvariantCulture);
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"单点校正缺少参数 {key}（检查 SinglePointRectifyModuAlgorithm.xml 声明）");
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
			$"单点校正缺少输出端口 {portName}（检查 SinglePointRectifyModu.xml 声明）");
	}
}
