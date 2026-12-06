namespace ICSharpCode.WpfDesign;

/// <summary>
/// Behavior interface for root elements (elements where item.Parent is null).
/// Is used instead of <see cref="T:ICSharpCode.WpfDesign.IPlacementBehavior" /> to support resizing the root element.
/// </summary>
public interface IRootPlacementBehavior : IPlacementBehavior
{
}
