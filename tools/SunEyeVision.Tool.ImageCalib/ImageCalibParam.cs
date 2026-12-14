using System;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.ImageCalib;

/// <summary>
/// 透视畸变标定模块（原厂 Calibration/IMVSImageCalibModu）。 参数对象；原厂 <c>IMVSImageCalibModu</c> 参数类逐字照搬。
/// 参数键名、类型与默认值来自原厂声明包 <c>IMVSImageCalibModuAlgorithm.xml</c>（逐字照搬，不另写一套默认值）；
/// 取值范围来自原厂算法头 <c>IVmImageCalib.h:38/108/126/329/382</c>（C++→C# 属四类豁免之一）。
/// 数值解依赖原厂原生引擎 + 真机标定板，见 ImageCalibAlgorithm.Solve 的「待实机验」说明。
/// </summary>
public sealed class ImageCalibParam
{
	/// <summary>校正模型 1Linear/2Radial/3PersRadial（原厂参数键 CorrectModel，默认 1）。</summary>
	public int CorrectModel { get; set; }

	/// <summary>标定板类型（原厂参数键 CalibBoardType，默认 1）。</summary>
	public int CalibBoardType { get; set; }

	/// <summary>自由度（原厂参数键 HomoFreedom，默认 1）。</summary>
	public int HomoFreedom { get; set; }

	/// <summary>权重函数（原厂参数键 CalibBoardWeightFun，默认 2）。</summary>
	public int CalibBoardWeightFun { get; set; }

	/// <summary>权重系数（原厂参数键 WeightFactor，默认 20）。</summary>
	public int WeightFactor { get; set; }

	/// <summary>距离阈值（原厂参数键 DistThreshold，默认 30）。</summary>
	public int DistThreshold { get; set; }

	/// <summary>采样率（原厂参数键 SampleRatio，默认 60）。</summary>
	public int SampleRatio { get; set; }

	/// <summary>畸变评估使能（原厂参数键 DistortionEvaluationEnable，默认 False）。</summary>
	public bool DistortionEvaluationEnable { get; set; }

	/// <summary>输出校正后图使能（原厂参数键 OutputPostCorrectionEnable，默认 False）。</summary>
	public bool OutputPostCorrectionEnable { get; set; }

	/// <summary>评估误差阈值，范围[0,10]（原厂参数键 PointErrorThreshold，默认 1）。</summary>
	public double PointErrorThreshold { get; set; }

	/// <summary>点圆度（原厂参数键 Circularity，默认 50）。</summary>
	public int Circularity { get; set; }

	/// <summary>边缘阈值低（原厂参数键 EdgeThreshLow，默认 20）。</summary>
	public int EdgeThreshLow { get; set; }

	/// <summary>边缘阈值高（原厂参数键 EdgeThreshHigh，默认 40）。</summary>
	public int EdgeThreshHigh { get; set; }

	/// <summary>圆点类型（原厂参数键 CircleBoardCircleMode，默认 1）。</summary>
	public int CircleBoardCircleMode { get; set; }

	/// <summary>从原厂参数字典读取；键缺失时返回原厂 Algorithm.xml 默认值。</summary>
	public static ImageCalibParam Load(ModuleParam p)
	{
		var v = new ImageCalibParam();
		v.CorrectModel = ParseInt(p, "CorrectModel", 1);
		v.CalibBoardType = ParseInt(p, "CalibBoardType", 1);
		v.HomoFreedom = ParseInt(p, "HomoFreedom", 1);
		v.CalibBoardWeightFun = ParseInt(p, "CalibBoardWeightFun", 2);
		v.WeightFactor = ParseInt(p, "WeightFactor", 20);
		v.DistThreshold = ParseInt(p, "DistThreshold", 30);
		v.SampleRatio = ParseInt(p, "SampleRatio", 60);
		v.DistortionEvaluationEnable = ParseBool(p, "DistortionEvaluationEnable", false);
		v.OutputPostCorrectionEnable = ParseBool(p, "OutputPostCorrectionEnable", false);
		v.PointErrorThreshold = ParseDouble(p, "PointErrorThreshold", 1);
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
