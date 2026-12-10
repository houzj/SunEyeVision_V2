using FrontendUI.WPF.Controls;
using FrontendUI.WPF.Utility;

namespace FrontendUI.WPF.Editors;

public class MultiImageSourcesEditorType
{
	public string Name { get; set; }

	public ExpandableCollection<DataMultiImageItem> MultiImageSources { get; set; }
}
