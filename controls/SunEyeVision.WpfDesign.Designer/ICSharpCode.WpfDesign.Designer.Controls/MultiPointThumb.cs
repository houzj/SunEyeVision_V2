using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Description of MultiPointThumb.
/// </summary>
internal sealed class MultiPointThumb : DesignerThumb
{
	private int _index;

	private AdornerPlacement _adornerPlacement;

	public int Index
	{
		get
		{
			return _index;
		}
		set
		{
			_index = value;
			if (AdornerPlacement is PointTrackerPlacementSupport pointTrackerPlacementSupport)
			{
				pointTrackerPlacementSupport.Index = value;
			}
		}
	}

	public AdornerPlacement AdornerPlacement
	{
		get
		{
			return _adornerPlacement;
		}
		set
		{
			_adornerPlacement = value;
		}
	}
}
