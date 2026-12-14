using System;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.NPointCalib;

/// <summary>
/// N点标定模块（原厂 Calibration/IMVSNPointCalibModu）。 参数对象；原厂 <c>IMVSNPointCalibModu</c> 参数类逐字照搬。
/// 参数键名、类型与默认值来自原厂声明包 <c>IMVSNPointCalibModuAlgorithm.xml</c>（逐字照搬，不另写一套默认值）；
/// 取值范围来自原厂算法头 <c>IVmNPointCalib.h:24/95/306/387/419</c>（C++→C# 属四类豁免之一）。
/// 数值解依赖原厂原生引擎 + 真机标定板，见 NPointCalibAlgorithm.Solve 的「待实机验」说明。
/// </summary>
public sealed class NPointCalibParam
{
	/// <summary>标定点获取 0触发采集/1手工输入（原厂参数键 CalibPointGet，默认 0）。</summary>
	public int CalibPointGet { get; set; }

	/// <summary>标定点总数（原厂参数键 CalibPointTotalNum，默认 1）。</summary>
	public int CalibPointTotalNum { get; set; }

	/// <summary>旋转点总数（原厂参数键 RotPointTotalNum，默认 0）。</summary>
	public int RotPointTotalNum { get; set; }

	/// <summary>示教使能（原厂参数键 TeachEnable，默认 False）。</summary>
	public bool TeachEnable { get; set; }

	/// <summary>示教标志（原厂参数键 TeachFlag，默认 ）。</summary>
	public string TeachFlag { get; set; }

	/// <summary>原点X（原厂参数键 BasePointX，默认 0）。</summary>
	public double BasePointX { get; set; }

	/// <summary>原点Y（原厂参数键 BasePointY，默认 0）。</summary>
	public double BasePointY { get; set; }

	/// <summary>偏移X（原厂参数键 MoveAlignX，默认 0）。</summary>
	public double MoveAlignX { get; set; }

	/// <summary>偏移Y（原厂参数键 MoveAlignY，默认 0）。</summary>
	public double MoveAlignY { get; set; }

	/// <summary>相对坐标（原厂参数键 UseRelativeCoordinates，默认 False）。</summary>
	public bool UseRelativeCoordinates { get; set; }

	/// <summary>标定原点（原厂参数键 CalibOrigin，默认 0）。</summary>
	public int CalibOrigin { get; set; }

	/// <summary>相机模式 1静态上/2静态下/3移动（原厂参数键 CameraMode，默认 1）。</summary>
	public int CameraMode { get; set; }

	/// <summary>自由度（原厂参数键 HomoFreedom，默认 2）。</summary>
	public int HomoFreedom { get; set; }

	/// <summary>权重函数（原厂参数键 WeightFun，默认 3）。</summary>
	public int WeightFun { get; set; }

	/// <summary>权重系数（原厂参数键 WeightFactor，默认 20）。</summary>
	public int WeightFactor { get; set; }

	/// <summary>距离阈值（原厂参数键 DistThreshold，默认 30）。</summary>
	public int DistThreshold { get; set; }

	/// <summary>采样率（原厂参数键 SampleRatio，默认 60）。</summary>
	public int SampleRatio { get; set; }

	/// <summary>标定文件保存路径（原厂参数键 SaveCalibPath，默认 ）。</summary>
	public string SaveCalibPath { get; set; }

	/// <summary>从原厂参数字典读取；键缺失时返回原厂 Algorithm.xml 默认值。</summary>
	public static NPointCalibParam Load(ModuleParam p)
	{
		var v = new NPointCalibParam();
		v.CalibPointGet = ParseInt(p, "CalibPointGet", 0);
		v.CalibPointTotalNum = ParseInt(p, "CalibPointTotalNum", 1);
		v.RotPointTotalNum = ParseInt(p, "RotPointTotalNum", 0);
		v.TeachEnable = ParseBool(p, "TeachEnable", false);
		v.TeachFlag = ParseString(p, "TeachFlag", "");
		v.BasePointX = ParseDouble(p, "BasePointX", 0);
		v.BasePointY = ParseDouble(p, "BasePointY", 0);
		v.MoveAlignX = ParseDouble(p, "MoveAlignX", 0);
		v.MoveAlignY = ParseDouble(p, "MoveAlignY", 0);
		v.UseRelativeCoordinates = ParseBool(p, "UseRelativeCoordinates", false);
		v.CalibOrigin = ParseInt(p, "CalibOrigin", 0);
		v.CameraMode = ParseInt(p, "CameraMode", 1);
		v.HomoFreedom = ParseInt(p, "HomoFreedom", 2);
		v.WeightFun = ParseInt(p, "WeightFun", 3);
		v.WeightFactor = ParseInt(p, "WeightFactor", 20);
		v.DistThreshold = ParseInt(p, "DistThreshold", 30);
		v.SampleRatio = ParseInt(p, "SampleRatio", 60);
		v.SaveCalibPath = ParseString(p, "SaveCalibPath", "");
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
