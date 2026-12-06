using System;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.MedianLineFind;

/// <summary>
/// 中线查找参数对象（原厂 IMVSMedianLineFindModuCs 的 <c>MedianLineFindParam : CModuleParamBase</c>，
/// MedianLineFindParam.cs 全文 54 行）。
/// 无可调参数、无 ROI：输入为图像与两条直线（MedianLineFindParam.cs:50-52 的三组 InputItem），
/// 声明包 Algorithm.xml 仅 83 字节（空清单）。
/// </summary>
public class MedianLineFindParam : CModuleParamBase
{
	public MedianLineFindParam(uint moduleId)
		: base(moduleId)
	{
	}
}
