using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Utility;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class MultiImageSourcesEditorType
{
	public string Name { get; set; }

	public ExpandableCollection<DataMultiImageItem> MultiImageSources { get; set; }
}
