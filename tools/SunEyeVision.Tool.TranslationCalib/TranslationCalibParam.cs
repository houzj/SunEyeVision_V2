using System;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.TranslationCalib;

/// <summary>
/// 平移旋转标定模块（原厂 Calibration/TranslationCalibModu）。 参数对象；原厂 <c>TranslationCalibModu</c> 参数类逐字照搬。
/// 参数键名、类型与默认值来自原厂声明包 <c>TranslationCalibModuAlgorithm.xml</c>（逐字照搬，不另写一套默认值）；
/// 取值范围来自原厂算法头 <c>IVmTranslationCalib.h:20/31/71/180/329</c>（C++→C# 属四类豁免之一）。
/// 数值解依赖原厂原生引擎 + 真机标定板，见 TranslationCalibAlgorithm.Solve 的「待实机验」说明。
/// </summary>
public sealed class TranslationCalibParam
{
	/// <summary>标定类型 0平移/1平移+旋转（原厂参数键 CalibType，默认 0）。</summary>
	public int CalibType { get; set; }

	/// <summary>标定点获取 0触发/1手工（原厂参数键 CalibPointGet，默认 0）。</summary>
	public int CalibPointGet { get; set; }

	/// <summary>相机模式 1静态/3移动（原厂参数键 CameraMode，默认 1）。</summary>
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

	/// <summary>标定点总数（原厂参数键 CalibPointTotalNum，默认 1）。</summary>
	public int CalibPointTotalNum { get; set; }

	/// <summary>旋转点总数（原厂参数键 RotPointTotalNum，默认 0）。</summary>
	public int RotPointTotalNum { get; set; }

	/// <summary>联合标定使能（原厂参数键 UnionCalibEnable，默认 False）。</summary>
	public bool UnionCalibEnable { get; set; }

	/// <summary>示教使能（原厂参数键 TeachEnable，默认 False）。</summary>
	public bool TeachEnable { get; set; }

	/// <summary>更新文件（原厂参数键 RefreshFileEnable，默认 True）。</summary>
	public bool RefreshFileEnable { get; set; }

	/// <summary>标定文件路径（原厂参数键 CalibPathName，默认 ）。</summary>
	public string CalibPathName { get; set; }

	/// <summary>标定文件保存路径（原厂参数键 SaveCalibPath，默认 ）。</summary>
	public string SaveCalibPath { get; set; }

	/// <summary>从原厂参数字典读取；键缺失时返回原厂 Algorithm.xml 默认值。</summary>
	public static TranslationCalibParam Load(ModuleParam p)
	{
		var v = new TranslationCalibParam();
		v.CalibType = ParseInt(p, "CalibType", 0);
		v.CalibPointGet = ParseInt(p, "CalibPointGet", 0);
		v.CameraMode = ParseInt(p, "CameraMode", 1);
		v.HomoFreedom = ParseInt(p, "HomoFreedom", 2);
		v.WeightFun = ParseInt(p, "WeightFun", 3);
		v.WeightFactor = ParseInt(p, "WeightFactor", 20);
		v.DistThreshold = ParseInt(p, "DistThreshold", 30);
		v.SampleRatio = ParseInt(p, "SampleRatio", 60);
		v.CalibPointTotalNum = ParseInt(p, "CalibPointTotalNum", 1);
		v.RotPointTotalNum = ParseInt(p, "RotPointTotalNum", 0);
		v.UnionCalibEnable = ParseBool(p, "UnionCalibEnable", false);
		v.TeachEnable = ParseBool(p, "TeachEnable", false);
		v.RefreshFileEnable = ParseBool(p, "RefreshFileEnable", true);
		v.CalibPathName = ParseString(p, "CalibPathName", "");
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
