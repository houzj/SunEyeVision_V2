using SunEyeVision.FrontendUI.Wpf.Controls;
using SunEyeVision.FrontendUI.Wpf.Utility;

namespace SunEyeVision.FrontendUI.Wpf.Editors;

public class MultiImageSourcesEditorType
{
	public string Name { get; set; }

	public ExpandableCollection<DataMultiImageItem> MultiImageSources { get; set; }
}
