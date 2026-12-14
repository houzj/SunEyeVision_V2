using System;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.RotateCalib;

/// <summary>
/// 旋转标定模块（原厂 Calibration/RotateCalibModu）。 参数对象；原厂 <c>RotateCalibModu</c> 参数类逐字照搬。
/// 参数键名、类型与默认值来自原厂声明包 <c>RotateCalibModuAlgorithm.xml</c>（逐字照搬，不另写一套默认值）；
/// 取值范围来自原厂算法头 <c>IVmRotateCalib.h:24/68/84/112</c>（C++→C# 属四类豁免之一）。
/// 数值解依赖原厂原生引擎 + 真机标定板，见 RotateCalibAlgorithm.Solve 的「待实机验」说明。
/// </summary>
public sealed class RotateCalibParam
{
	/// <summary>文件路径（原厂参数键 FilePath，默认 ）。</summary>
	public string FilePath { get; set; }

	/// <summary>反向输出标志（原厂参数键 RevOutputFlag，默认 False）。</summary>
	public bool RevOutputFlag { get; set; }

	/// <summary>从原厂参数字典读取；键缺失时返回原厂 Algorithm.xml 默认值。</summary>
	public static RotateCalibParam Load(ModuleParam p)
	{
		var v = new RotateCalibParam();
		v.FilePath = ParseString(p, "FilePath", "");
		v.RevOutputFlag = ParseBool(p, "RevOutputFlag", false);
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
