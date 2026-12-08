namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 图像合成工具处理列表的参数页数据节点。
///
/// 原厂：<c>Apps.XmlParser.ParamTab.ImageCombineProcessData</c>
/// （artifacts/decomp/combine/ctrl/Apps.XmlParser.ParamTab/ImageCombineProcessData.cs:3-6），
/// 除自身之外不承载参数值，<c>Data</c> 只是把节点交给模板
/// <c>ImageCombineProcessData</c>（原厂 datatemplate/paramusercontroldatatemplate.xaml:3-5），
/// 由 <c>ImageProcessPanel</c> 通过 <c>IUserBytesData["ImageProcessInfo"]</c> 读写整块处理链。
/// </summary>
public class ImageCombineProcessData : NameValueItem
{
	public object Data => this;
}
