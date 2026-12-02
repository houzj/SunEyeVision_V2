using System.ComponentModel;
using System.Xml;
using SunEyeVision.Controls.Interface;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 本地图片列表（原厂 ImageSourceModuleControl/Apps.XmlParser.ParamTab/LocalImageList）。
///
/// 参数页 &lt;ExternParamsList&gt; 里的一个外部参数项，本身不带值，
/// 只作为宿主把 AlgorithmTabRoot 与模块交给图片列表视图（LocalImageListView）的挂点。
/// 原厂该类型由工具自带控件程序集（ImageSourceModuleControl.dll）提供，
/// 本产品统一放在参数页程序集里，避免每个工具再带一份控件程序集。
/// </summary>
public class LocalImageList : NameValueItem
{
	private AlgorithmTabRoot imageAlgorithmTabRoot;

	private bool isShowLocalImageList;

	/// <summary>参数页根节点，图片列表视图据此读取该工具的图片列表与参数。</summary>
	public AlgorithmTabRoot ImageAlgorithmTabRoot
	{
		get
		{
			if (imageAlgorithmTabRoot == null)
			{
				imageAlgorithmTabRoot = GetTopBaseNode() as AlgorithmTabRoot;
			}
			return imageAlgorithmTabRoot;
		}
	}

	/// <summary>所属模块（图片列表需要按模块读写参数与执行结果）。</summary>
	public ISevModule DecorateSource => (GetTopBaseNode() as AlgorithmTabRoot)?.Owner as ISevModule;

	public bool IsShowLocalImageList
	{
		get
		{
			return isShowLocalImageList;
		}
		set
		{
			if (isShowLocalImageList != value)
			{
				isShowLocalImageList = value;
				OnPropertyChanged("IsShowLocalImageList");
			}
		}
	}

	public override BaseNode Init(XmlNode node)
	{
		base.Init(node);
		// 原件：SDK 模式下强制显示本地图片列表（宿主需要从外部喂图）。
		if (CSevObjectBase.GetIsSDKMode())
		{
			CustomVisible = true;
		}
		return this;
	}
}
