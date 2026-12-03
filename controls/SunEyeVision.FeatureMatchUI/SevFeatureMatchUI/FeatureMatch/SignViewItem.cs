using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.ModuleControl.Controls.FeatureMatch;

public class SignViewItem
{
	public enum MaskType
	{
		Match,
		EnhanceMatch,
		Blind
	}

	public MaskType Mask { get; set; }

	public string DisplayValue { get; set; }

	public IROI DisplayObject { get; set; }

	public bool IsCheck { get; set; }

	public bool IsBackgroundImage { get; set; }

	public string ComboxImgNormal { get; set; }

	public string ComboxImgDisable { get; set; }

	public string ComboxImgSelect { get; set; }

	public string ComboxItemImgNormal { get; set; }

	public string ComboxItemImgDisable { get; set; }

	public string ComboxItemImgSelect { get; set; }
}
