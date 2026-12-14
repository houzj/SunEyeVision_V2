namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 图像拼接标定的「图像来源」列表：按拼接数目增减模块的动态图像输入端口。
///
/// 原厂：<c>Apps.XmlParser.ParamTab.ImageSourceList</c>
/// （artifacts/decomp/stitch/control/Apps.XmlParser.ParamTab/ImageSourceList.cs:5-102）。
/// 列表里的每行来源由 <see cref="ImgStitchDynamicIO"/> 承载，端口本体挂在
/// <see cref="IMVSImgStitchCalibModuDynamicIO"/>（经 <c>ImageSourceContainer</c> 的 BrigdgeSetter 取到）。
/// 拼接数目变化时：多来源模式（InputType=2）增减 InputImage1..N；单来源模式只保留 InputImage0。
/// 硬拼接还要同步 ROI 列表（ImageRoiList 每帧一项）。
/// </summary>
public class ImageSourceList : NameValueItem
{
	private const int MVBSTITCH_MIN_IMG_NUM = 2;

	private const int MVBSTITCH_MAX_IMG_NUM = 100;

	private const string IMAGE_TYPE_NAME = "IMAGE";

	public int ImageNumber;

	/// <summary>
	/// 字段名与声明 XML 的 &lt;ImageSourceContainer&gt; 子节点同名，
	/// BaseNode.ParseXmlNode 按字段名装载（参见 framework/SunEyeVision.Xml/Sev.Xml/BaseNode.cs:121-124），
	/// 不能改成属性或改名。
	/// </summary>
	public BridgeItemBase ImageSourceContainer;

	public bool IsHardStitch { get; set; }

	public int ImageNumberA
	{
		get
		{
			return ImageNumber;
		}
		set
		{
			if (ImageNumber != value)
			{
				ImageNumber = value;
				if (CustomVisibleA)
				{
					UpdateImageList();
				}
				if (IsHardStitch && GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot
					&& algorithmTabRoot.FindBaseNodeByName("ImageRoiList") is AddList_ImageStitch addList_ImageStitch)
				{
					addList_ImageStitch.UpdateRoiList(value);
				}
			}
		}
	}

	public BridgeItemBase ImageSourceContainerA
	{
		get
		{
			return ImageSourceContainer;
		}
		set
		{
			ImageSourceContainer = value;
		}
	}

	/// <summary>
	/// 按拼接数目增删动态图像端口（原厂 ImageSourceList.cs:54-102）。
	/// 拼接数目超出 [2,100] 时原厂直接返回、不改端口；这里保持同一判定。
	/// </summary>
	public void UpdateImageList()
	{
		if (ImageNumber < MVBSTITCH_MIN_IMG_NUM || ImageNumber > MVBSTITCH_MAX_IMG_NUM)
		{
			return;
		}
		if (ImageSourceContainerA?.BridgeObjA is IMVSImgStitchCalibModuDynamicIO dynamicIO)
		{
			if (!CustomVisibleA)
			{
				for (int i = dynamicIO.ItemsA.Count - 1; i >= 1; i--)
				{
					if (dynamicIO.ItemsA[i] is ImgStitchDynamicIO { IoDataSource: var ioDataSource }
						&& ioDataSource != null && ioDataSource.TypeName == IMAGE_TYPE_NAME)
					{
						dynamicIO.RemoveIO(dynamicIO.ItemsA[i]);
					}
				}
			}
			else if (dynamicIO.ItemsA.Count > ImageNumber)
			{
				for (int i = dynamicIO.ItemsA.Count - 1; i >= ImageNumber; i--)
				{
					if (dynamicIO.ItemsA[i] is ImgStitchDynamicIO { IoDataSource: var ioDataSource }
						&& ioDataSource != null && ioDataSource.TypeName == IMAGE_TYPE_NAME)
					{
						dynamicIO.RemoveIO(dynamicIO.ItemsA[i]);
					}
				}
			}
			else if (dynamicIO.ItemsA.Count < ImageNumber)
			{
				for (int i = dynamicIO.ItemsA.Count; i < ImageNumber; i++)
				{
					string name = "InputImage" + i;
					dynamicIO.AddIO(name, IMAGE_TYPE_NAME);
				}
			}
		}
		GetSevModule()?.ReFlashReadyState();
	}
}
