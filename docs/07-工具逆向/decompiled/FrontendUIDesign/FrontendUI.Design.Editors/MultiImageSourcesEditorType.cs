using FrontendUI.Design.Controls;
using FrontendUI.Design.Utility;

namespace FrontendUI.Design.Editors;

public class MultiImageSourcesEditorType
{
	public string Name { get; set; }

	public ExpandableCollection<DataMultiImageItem> MultiImageSources { get; set; }
}
