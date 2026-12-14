using System;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.CoordinateModule;

/// <summary>
/// 坐标系模块（原厂 Calibration/CoordinateModule）。 参数对象；原厂 <c>CoordinateModule</c> 参数类逐字照搬。
/// 参数键名、类型与默认值来自原厂声明包 <c>CoordinateModuleAlgorithm.xml</c>（逐字照搬，不另写一套默认值）；
/// 取值范围来自原厂算法头 <c>IVmCoordinate.h:24/35/49/78/116</c>（C++→C# 属四类豁免之一）。
/// 数值解依赖原厂原生引擎 + 真机标定板，见 CoordinateModuleAlgorithm.Solve 的「待实机验」说明。
/// </summary>
public sealed class CoordinateModuleParam
{
	/// <summary>坐标系创建方式 0绘制/1订阅（原厂参数键 CordinateCreate，默认 0）。</summary>
	public int CordinateCreate { get; set; }

	/// <summary>输入方式 0按点/1按坐标/2按矩阵（原厂参数键 InputWay，默认 0）。</summary>
	public int InputWay { get; set; }

	/// <summary>从原厂参数字典读取；键缺失时返回原厂 Algorithm.xml 默认值。</summary>
	public static CoordinateModuleParam Load(ModuleParam p)
	{
		var v = new CoordinateModuleParam();
		v.CordinateCreate = ParseInt(p, "CordinateCreate", 0);
		v.InputWay = ParseInt(p, "InputWay", 0);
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
