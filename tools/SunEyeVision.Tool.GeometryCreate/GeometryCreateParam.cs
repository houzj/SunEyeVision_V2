using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.GeometryCreate;

/// <summary>
/// 几何创建参数对象（原厂 GeometryCreateCs 的 <c>GeometryCreateParam : CModuleParamBase</c>）。
///
/// 原件参数对象只声明图像与点/线/圆/矩形输入项，没有 RoiManager；
/// 参数页的「形状」<c>ROISelecter Name="GeometryType"</c> 读的是同名二进制参数
/// （GeometryCreateAlgorithmTab.xml：ROISelection="Point Line CircleMes Box"、RoiMaxNum=128、SelectType=Mul、
/// FullScreenEnable=False）。参数不存在时控件读取失败并显示黄框（ROISelecter.cs:1393-1414），
/// 因此创建模块时写入一个空条目头；重开方案不覆盖用户已画的值。
/// </summary>
public class GeometryCreateParam : CModuleParamBase
{
	/// <summary>绘制几何的二进制参数名（与 AlgorithmTab 控件同名）。</summary>
	public const string RoiName = "GeometryType";

	/// <summary>二进制头部长度：bRoiType + bVersion。</summary>
	private const int RoiHeaderLength = 2;

	public GeometryCreateParam(uint moduleId)
		: base(moduleId)
	{
	}

	/// <summary>
	/// 写「未绘制任何几何」的默认值：头部 <c>[0][0]</c>（0 = <c>ROIType.Avoid</c>）。
	/// 与颜色抽取屏蔽区参数的默认写法同源（EnsureEmptyExternRoi）。
	/// </summary>
	public void WriteEmptyRoi()
	{
		IntPtr buffer = Marshal.AllocHGlobal(RoiHeaderLength);
		try
		{
			Marshal.WriteByte(buffer, 0, 0);
			Marshal.WriteByte(buffer, 1, 0);
			SetBinaryData(RoiName, buffer, RoiHeaderLength);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}
}
