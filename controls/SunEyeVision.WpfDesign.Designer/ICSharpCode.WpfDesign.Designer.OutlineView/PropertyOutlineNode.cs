namespace ICSharpCode.WpfDesign.Designer.OutlineView;

public class PropertyOutlineNode : OutlineNode
{
	protected PropertyOutlineNode(string name)
		: base(name)
	{
	}

	static PropertyOutlineNode()
	{
		OutlineNodeBase.DummyPlacementType = PlacementType.Register("DummyPlacement");
	}

	public static IOutlineNode Create(string propertyName)
	{
		return new PropertyOutlineNode(propertyName);
	}
}
