using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.PixelCountVA;

/// <summary>
/// 像素统计参数对象（原厂 IMVSPixelCountModuVACs 的 <c>PixelCountVAParam : CModuleParamBase</c>）。
///
/// 原件构造时建立 <c>new PixelCountVARoiManager(this, "RoiType", "Full Box SectorRing Sector")</c>
/// （PixelCountVAParam.cs:170）与图像输入项；数量/比率判据 6 项由包内 PixelCountVAAlgorithm.xml 提供默认值。
/// 阈值范围条目（min_Threshold_i / max_Threshold_i，i=0..Threshold_nums-1）由参数页
/// <see cref="SunEyeVision.XmlParser.ParamTab.PixelModuRangeConfigList"/> 经用户字符串参数写入，
/// 原厂 Algorithm.xml 不声明默认值。
/// 允许 "Full"：创建时由 <c>RoiManager.SetDefaultRoi()</c> 写全屏头 <c>[1][0]</c>
/// （参数页 <c>FullScreenEnable=True</c>、<c>ROISelection=Box SectorRing Sector</c>，IMVSPixelCountModuVAAlgorithmTab.xml:27-30）。
/// </summary>
public class PixelCountParam : CModuleParamBase
{
	/// <summary>各 ROI 参数的二进制格式：[ROIType(:byte)][条目数(:byte)] + 各条目数据。</summary>
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public PixelCountParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box SectorRing Sector");
	}

	/// <summary>
	/// 写「外部屏蔽区为空」的默认值：头部 <c>[0][0]</c>，其中 0 = <c>ROIType.Avoid</c>（无 ROI）。
	/// 不写这个 2 字节头，参数页屏蔽区控件会得到「参数不存在」并显示读取失败。
	/// </summary>
	public void EnsureEmptyExternRoi()
	{
		IntPtr buffer = Marshal.AllocHGlobal(RoiHeaderLength);
		try
		{
			Marshal.WriteByte(buffer, 0, 0);
			Marshal.WriteByte(buffer, 1, 0);
			SetBinaryData("ExternRoiType", buffer, RoiHeaderLength);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>
	/// 写原厂新建模块时由原生模块建立的阈值范围默认值：1 条 0..255 区间。
	/// 原厂 PixelModuRangeConfigList.cs:97-110 无条件读 userStringData["Threshold_nums"]；
	/// 原厂原生 IMVSPixelCountModuVA.dll 提供该参数（字符串表含 Threshold_nums / add_Threshold /
	/// del_Threshold_）。本产品不链接原厂原生库，模块参数表创建时没有该键，双击参数页会因
	/// ModuleParam.get_Item 抛 E0000001。条目默认值对齐原厂 PixelModuRangeConfigList.cs:122-155
	/// （MinValue=0 / MaxValue=255 / IncValue=1），最少 1 条对齐 :95（DelEnable = Count &gt; 1）。
	/// </summary>
	public void EnsureDefaultThresholdRanges()
	{
		WriteDefaultStringParam("Threshold_nums", "1");
		WriteDefaultStringParam("min_Threshold_0", "0");
		WriteDefaultStringParam("max_Threshold_0", "255");
	}

	private void WriteDefaultStringParam(string key, string value)
	{
		int code = SetParamValue(key, value);
		if (code != 0)
		{
			throw new SevCoreException(code);
		}
	}
}
