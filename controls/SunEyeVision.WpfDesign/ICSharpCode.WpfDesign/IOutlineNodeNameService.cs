namespace ICSharpCode.WpfDesign;

/// <summary>
/// Used to get a description for the Outline Node.
/// </summary>
public interface IOutlineNodeNameService
{
	/// <summary>
	/// Gets a the Name for display in the Ouline Node.
	/// </summary>
	string GetOutlineNodeName(DesignItem designItem);
}
