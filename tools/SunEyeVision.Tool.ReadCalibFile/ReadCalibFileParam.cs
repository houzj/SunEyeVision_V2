using System;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.ReadCalibFile;

/// <summary>
/// 标定加载模块（原厂 Calibration/ReadCalibFileModu）。 参数对象；原厂 <c>ReadCalibFileModu</c> 参数类逐字照搬。
/// 参数键名、类型与默认值来自原厂声明包 <c>ReadCalibFileModuAlgorithm.xml</c>（逐字照搬，不另写一套默认值）；
/// 取值范围来自原厂算法头 <c>IVmReadCalibFile.h:24/64/76/92</c>（C++→C# 属四类豁免之一）。
/// 数值解依赖原厂原生引擎 + 真机标定板，见 ReadCalibFileAlgorithm.Solve 的「待实机验」说明。
/// </summary>
public sealed class ReadCalibFileParam
{
	/// <summary>标定文件路径（原厂参数键 FilePath，默认 ）。</summary>
	public string FilePath { get; set; }

	/// <summary>保存标定数据使能（原厂参数键 SaveCalibDataEnable，默认 True）。</summary>
	public bool SaveCalibDataEnable { get; set; }

	/// <summary>从原厂参数字典读取；键缺失时返回原厂 Algorithm.xml 默认值。</summary>
	public static ReadCalibFileParam Load(ModuleParam p)
	{
		var v = new ReadCalibFileParam();
		v.FilePath = ParseString(p, "FilePath", "");
		v.SaveCalibDataEnable = ParseBool(p, "SaveCalibDataEnable", true);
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
