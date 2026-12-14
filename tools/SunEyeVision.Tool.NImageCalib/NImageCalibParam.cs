using System;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.NImageCalib;

/// <summary>
/// N图像标定模块（原厂 Calibration/IMVSNImageCalibModu）。 参数对象；原厂 <c>IMVSNImageCalibModu</c> 参数类逐字照搬。
/// 参数键名、类型与默认值来自原厂声明包 <c>IMVSNImageCalibModuAlgorithm.xml</c>（逐字照搬，不另写一套默认值）；
/// 取值范围来自原厂算法头 <c>IVmNImageCalib.h:78/103/290/320</c>（C++→C# 属四类豁免之一）。
/// 数值解依赖原厂原生引擎 + 真机标定板，见 NImageCalibAlgorithm.Solve 的「待实机验」说明。
/// </summary>
public sealed class NImageCalibParam
{
	/// <summary>标定点总数（原厂参数键 CalibPointTotalNum，默认 1）。</summary>
	public int CalibPointTotalNum { get; set; }

	/// <summary>旋转点总数（原厂参数键 RotPointTotalNum，默认 0）。</summary>
	public int RotPointTotalNum { get; set; }

	/// <summary>基准点X（原厂参数键 BasePointX，默认 0）。</summary>
	public double BasePointX { get; set; }

	/// <summary>基准点Y（原厂参数键 BasePointY，默认 0）。</summary>
	public double BasePointY { get; set; }

	/// <summary>移动对齐X（原厂参数键 MoveAlignX，默认 0）。</summary>
	public double MoveAlignX { get; set; }

	/// <summary>移动对齐Y（原厂参数键 MoveAlignY，默认 0）。</summary>
	public double MoveAlignY { get; set; }

	/// <summary>移动优先方向 1X/2Y（原厂参数键 MoveFirstType，默认 1）。</summary>
	public int MoveFirstType { get; set; }

	/// <summary>标定板类型（原厂参数键 CalibBoardType，默认 7）。</summary>
	public int CalibBoardType { get; set; }

	/// <summary>相机移动（原厂参数键 CareraMove，默认 False）。</summary>
	public bool CareraMove { get; set; }

	/// <summary>单应性固定使能（原厂参数键 HomoFixEnable，默认 False）。</summary>
	public bool HomoFixEnable { get; set; }

	/// <summary>更新文件（原厂参数键 RefreshFileEnable，默认 False）。</summary>
	public bool RefreshFileEnable { get; set; }

	/// <summary>标定文件路径（原厂参数键 CalibPathName，默认 ）。</summary>
	public string CalibPathName { get; set; }

	/// <summary>从原厂参数字典读取；键缺失时返回原厂 Algorithm.xml 默认值。</summary>
	public static NImageCalibParam Load(ModuleParam p)
	{
		var v = new NImageCalibParam();
		v.CalibPointTotalNum = ParseInt(p, "CalibPointTotalNum", 1);
		v.RotPointTotalNum = ParseInt(p, "RotPointTotalNum", 0);
		v.BasePointX = ParseDouble(p, "BasePointX", 0);
		v.BasePointY = ParseDouble(p, "BasePointY", 0);
		v.MoveAlignX = ParseDouble(p, "MoveAlignX", 0);
		v.MoveAlignY = ParseDouble(p, "MoveAlignY", 0);
		v.MoveFirstType = ParseInt(p, "MoveFirstType", 1);
		v.CalibBoardType = ParseInt(p, "CalibBoardType", 7);
		v.CareraMove = ParseBool(p, "CareraMove", false);
		v.HomoFixEnable = ParseBool(p, "HomoFixEnable", false);
		v.RefreshFileEnable = ParseBool(p, "RefreshFileEnable", false);
		v.CalibPathName = ParseString(p, "CalibPathName", "");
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
