using SunEyeVision.Core;

namespace SunEyeVision.Tool.ImageSource;

/// <summary>
/// 图像源模块（原厂 Collection/ImageSourceModule）。
///
/// 职责：向流程提供图像输入。参数与显示声明沿用原厂
/// （包内 ImageSourceAlgorithmTab.xml / ImageSourceDisplay.xml），
/// 模块本身只负责按参数取图并输出到下游端口。
///
/// 说明：本类当前只承载「可按工具箱创建、可显示节点与参数页」的最小面；
/// 取图与执行编排在批次 D（执行链）接入，未实现前由基类保持未就绪状态，
/// 不做静默兜底。
/// </summary>
public class ImageSourceModule : SevModule
{
	public ImageSourceModule(object param, string typeName = null)
		: base(param, typeName ?? "ImageSource")
	{
	}
}
