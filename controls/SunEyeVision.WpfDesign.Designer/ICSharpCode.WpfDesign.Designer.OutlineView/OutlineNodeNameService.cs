namespace ICSharpCode.WpfDesign.Designer.OutlineView;

/// <summary>
/// Description of OulineNodeNameService.
/// </summary>
public class OutlineNodeNameService : IOutlineNodeNameService
{
	public string GetOutlineNodeName(DesignItem designItem)
	{
		if (string.IsNullOrEmpty(designItem.Name))
		{
			return designItem.ComponentType.Name;
		}
		return designItem.ComponentType.Name + " (" + designItem.Name + ")";
	}
}
