using System;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.CalibBoardCalib;

/// <summary>
/// 标定板标定模块（原厂 Calibration/IMVSCalibBoardCalibModu）。 参数对象；原厂 <c>IMVSCalibBoardCalibModu</c> 参数类逐字照搬。
/// 参数键名、类型与默认值来自原厂声明包 <c>IMVSCalibBoardCalibModuAlgorithm.xml</c>（逐字照搬，不另写一套默认值）；
/// 取值范围来自原厂算法头 <c>IVmCalibBoardCalib.h:35/105/123/403/440</c>（C++→C# 属四类豁免之一）。
/// 数值解依赖原厂原生引擎 + 真机标定板，见 CalibBoardCalibAlgorithm.Solve 的「待实机验」说明。
/// </summary>
public sealed class CalibBoardCalibParam
{
	/// <summary>标定文件路径（原厂参数键 CalibPathName，默认 ）。</summary>
	public string CalibPathName { get; set; }

	/// <summary>更新文件（原厂参数键 RefreshFileEnable，默认 False）。</summary>
	public bool RefreshFileEnable { get; set; }

	/// <summary>原点X，范围[-1000,1000]（原厂参数键 OriginX，默认 0）。</summary>
	public double OriginX { get; set; }

	/// <summary>原点Y，范围[-1000,1000]（原厂参数键 OriginY，默认 0）。</summary>
	public double OriginY { get; set; }

	/// <summary>旋转角度，范围[-180,180]（原厂参数键 RotationAngle，默认 0）。</summary>
	public double RotationAngle { get; set; }

	/// <summary>坐标系模式 1左/2右（原厂参数键 CoordinateMode，默认 1）。</summary>
	public int CoordinateMode { get; set; }

	/// <summary>物理尺寸，范围[0.01,1000]（原厂参数键 PhysicalSize，默认 1）。</summary>
	public double PhysicalSize { get; set; }

	/// <summary>标定板类型（原厂参数键 CalibBoardType，默认 1）。</summary>
	public int CalibBoardType { get; set; }

	/// <summary>自由度 1透视/2仿射/3相似（原厂参数键 HomoFreedom，默认 1）。</summary>
	public int HomoFreedom { get; set; }

	/// <summary>权重函数 1最小二乘/2Huber/3Tukey（原厂参数键 CalibBoardWeightFun，默认 2）。</summary>
	public int CalibBoardWeightFun { get; set; }

	/// <summary>权重系数，范围[1,200]（原厂参数键 WeightFactor，默认 20）。</summary>
	public int WeightFactor { get; set; }

	/// <summary>距离阈值，范围[1,100]（原厂参数键 DistThreshold，默认 30）。</summary>
	public int DistThreshold { get; set; }

	/// <summary>采样率，范围[1,100]（原厂参数键 SampleRatio，默认 60）。</summary>
	public int SampleRatio { get; set; }

	/// <summary>点圆度，范围[20,100]（原厂参数键 Circularity，默认 50）。</summary>
	public int Circularity { get; set; }

	/// <summary>边缘阈值低，范围[0,255]（原厂参数键 EdgeThreshLow，默认 20）。</summary>
	public int EdgeThreshLow { get; set; }

	/// <summary>边缘阈值高，范围[0,255]（原厂参数键 EdgeThreshHigh，默认 40）。</summary>
	public int EdgeThreshHigh { get; set; }

	/// <summary>圆点类型 1黑/2白（原厂参数键 CircleBoardCircleMode，默认 1）。</summary>
	public int CircleBoardCircleMode { get; set; }

	/// <summary>从原厂参数字典读取；键缺失时返回原厂 Algorithm.xml 默认值。</summary>
	public static CalibBoardCalibParam Load(ModuleParam p)
	{
		var v = new CalibBoardCalibParam();
		v.CalibPathName = ParseString(p, "CalibPathName", "");
		v.RefreshFileEnable = ParseBool(p, "RefreshFileEnable", false);
		v.OriginX = ParseDouble(p, "OriginX", 0);
		v.OriginY = ParseDouble(p, "OriginY", 0);
		v.RotationAngle = ParseDouble(p, "RotationAngle", 0);
		v.CoordinateMode = ParseInt(p, "CoordinateMode", 1);
		v.PhysicalSize = ParseDouble(p, "PhysicalSize", 1);
		v.CalibBoardType = ParseInt(p, "CalibBoardType", 1);
		v.HomoFreedom = ParseInt(p, "HomoFreedom", 1);
		v.CalibBoardWeightFun = ParseInt(p, "CalibBoardWeightFun", 2);
		v.WeightFactor = ParseInt(p, "WeightFactor", 20);
		v.DistThreshold = ParseInt(p, "DistThreshold", 30);
		v.SampleRatio = ParseInt(p, "SampleRatio", 60);
		v.Circularity = ParseInt(p, "Circularity", 50);
		v.EdgeThreshLow = ParseInt(p, "EdgeThreshLow", 20);
		v.EdgeThreshHigh = ParseInt(p, "EdgeThreshHigh", 40);
		v.CircleBoardCircleMode = ParseInt(p, "CircleBoardCircleMode", 1);
		return v;
	}

	private static string ParseString(ModuleParam p, string key, string def)
	{
		string s = p == null ? null : p[key];
		return string.IsNullOrEmpty(s) ? def : s;
	}

	private static int ParseInt(ModuleParam p, string key, int def)
	{
		string s = p == null ? null : p[key];
		return int.TryParse(s, System.Globalization.NumberStyles.Integer,
			System.Globalization.CultureInfo.InvariantCulture, out int v) ? v : def;
	}

	private static double ParseDouble(ModuleParam p, string key, double def)
	{
		string s = p == null ? null : p[key];
		return double.TryParse(s, System.Globalization.NumberStyles.Float,
			System.Globalization.CultureInfo.InvariantCulture, out double v) ? v : def;
	}

	private static bool ParseBool(ModuleParam p, string key, bool def)
	{
		string s = p == null ? null : p[key];
		return bool.TryParse(s, out bool v) ? v : def;
	}
}
