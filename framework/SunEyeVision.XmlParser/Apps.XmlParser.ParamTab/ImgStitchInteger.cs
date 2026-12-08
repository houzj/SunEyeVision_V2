namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 图像拼接标定的「拼接数目」整数控件（ImageNum / HardImageNum）。
///
/// 原厂：<c>Apps.XmlParser.ParamTab.ImgStitchInteger</c>
/// （artifacts/decomp/stitch/control/Apps.XmlParser.ParamTab/ImgStitchInteger.cs:8-87）。
/// 两个参数项共用本类型，靠 <c>Name</c> 区分来源：
/// HardImageNum 表示硬拼接目标帧数（IsHardStitch=true），ImageNum 表示模型拼接行列乘积。
/// 值变化后同步给 ImageSourceList（动态 InputImage1..N 端口）；硬拼接还会刷新 ImageRoiList（每帧一个 ROI 项）。
/// </summary>
public class ImgStitchInteger : Integer
{
	private const string MODEL_IMAGE_NUM_NAME = "ImageNum";

	private const string HARD_IMAGE_NUM_NAME = "HardImageNum";

	/// <summary>
	/// 参数页仍按普通整数控件渲染（原厂 ImgStitchInteger.cs:14-24 覆写 DisplayType 返回 "Integer"）。
	/// </summary>
	public override string DisplayType
	{
		get
		{
			return "Integer";
		}
		set
		{
			base.DisplayType = value;
		}
	}

	public override int SetParamUnit()
	{
		int result = base.SetParamUnit();
		if (CustomVisibleA)
		{
			UpdateImageList(isSetParam: true);
		}
		return result;
	}

	public override int GetParamUnit()
	{
		int paramUnit = base.GetParamUnit();
		if (CustomVisibleA)
		{
			UpdateImageList();
		}
		return paramUnit;
	}

	/// <summary>
	/// 把当前拼接数目同步给 ImageSourceList；模型拼接时若行列乘积与 ImageNum 不一致，
	/// 把 ImageMatrix 重置为 1X1（原厂 ImgStitchInteger.cs:46-87）。
	/// 原厂此处的 catch 会弹框吞掉异常；本方按报错优先原则直接上抛，不静默降级。
	/// </summary>
	private void UpdateImageList(bool isSetParam = false)
	{
		if (!(GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot))
		{
			return;
		}
		if (algorithmTabRoot.FindBaseNodeByName("ImageSourceList") is ImageSourceList imageSourceList)
		{
			imageSourceList.IsHardStitch = NameA.Equals(HARD_IMAGE_NUM_NAME);
			imageSourceList.ImageNumberA = CurValueA;
		}
		if (isSetParam && NameA.Equals(MODEL_IMAGE_NUM_NAME)
			&& algorithmTabRoot.FindBaseNodeByName("ImageMatrix") is NumberMultiply numberMultiply
			&& numberMultiply.Product != CurValueA)
		{
			numberMultiply.needUpdateImageNumber = false;
			numberMultiply.LeftValueA = 1;
			numberMultiply.RightValueA = 1;
			numberMultiply.needUpdateImageNumber = true;
		}
	}
}
