using System;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.MapCalib;

/// <summary>
/// 映射标定模块（原厂 Calibration/IMVSMapCalibModu）。 参数对象；原厂 <c>IMVSMapCalibModu</c> 参数类逐字照搬。
/// 参数键名、类型与默认值来自原厂声明包 <c>IMVSMapCalibModuAlgorithm.xml</c>（逐字照搬，不另写一套默认值）；
/// 取值范围来自原厂算法头 <c>IVmMapCalib.h:27/128/194/371/412</c>（C++→C# 属四类豁免之一）。
/// 数值解依赖原厂原生引擎 + 真机标定板，见 MapCalibAlgorithm.Solve 的「待实机验」说明。
/// </summary>
public sealed class MapCalibParam
{
	/// <summary>输入类型 1图像/2文件（原厂参数键 InputType，默认 1）。</summary>
	public int InputType { get; set; }

	/// <summary>标定板类型（原厂参数键 CalibBoardType，默认 7）。</summary>
	public int CalibBoardType { get; set; }

	/// <summary>自由度（原厂参数键 HomoFreedom，默认 1）。</summary>
	public int HomoFreedom { get; set; }

	/// <summary>权重函数（原厂参数键 WeightFun，默认 3）。</summary>
	public int WeightFun { get; set; }

	/// <summary>权重系数（原厂参数键 WeightFactor，默认 20）。</summary>
	public int WeightFactor { get; set; }

	/// <summary>示教使能（原厂参数键 TeachEnable，默认 False）。</summary>
	public bool TeachEnable { get; set; }

	/// <summary>示教标志（原厂参数键 TeachFlag，默认 ）。</summary>
	public string TeachFlag { get; set; }

	/// <summary>标定文件路径0（原厂参数键 CalibPath0，默认 ）。</summary>
	public string CalibPath0 { get; set; }

	/// <summary>标定文件路径1（原厂参数键 CalibPath1，默认 ）。</summary>
	public string CalibPath1 { get; set; }

	/// <summary>标定文件路径（原厂参数键 CalibPathName，默认 ）。</summary>
	public string CalibPathName { get; set; }

	/// <summary>更新文件（原厂参数键 RefreshFileEnable，默认 False）。</summary>
	public bool RefreshFileEnable { get; set; }

	/// <summary>从原厂参数字典读取；键缺失时返回原厂 Algorithm.xml 默认值。</summary>
	public static MapCalibParam Load(ModuleParam p)
	{
		var v = new MapCalibParam();
		v.InputType = ParseInt(p, "InputType", 1);
		v.CalibBoardType = ParseInt(p, "CalibBoardType", 7);
		v.HomoFreedom = ParseInt(p, "HomoFreedom", 1);
		v.WeightFun = ParseInt(p, "WeightFun", 3);
		v.WeightFactor = ParseInt(p, "WeightFactor", 20);
		v.TeachEnable = ParseBool(p, "TeachEnable", false);
		v.TeachFlag = ParseString(p, "TeachFlag", "");
		v.CalibPath0 = ParseString(p, "CalibPath0", "");
		v.CalibPath1 = ParseString(p, "CalibPath1", "");
		v.CalibPathName = ParseString(p, "CalibPathName", "");
		v.RefreshFileEnable = ParseBool(p, "RefreshFileEnable", false);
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
