using SunEyeVision.FrontendUI.WPF.Controls;
using SunEyeVision.FrontendUI.WPF.Utility;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public class MultiImageSourcesEditorType
{
	public string Name { get; set; }

	public ExpandableCollection<DataMultiImageItem> MultiImageSources { get; set; }
}
