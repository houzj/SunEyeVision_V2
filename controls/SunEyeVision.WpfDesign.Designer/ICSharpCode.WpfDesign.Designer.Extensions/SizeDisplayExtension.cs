using System.Windows;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Display Height/Width on the primary selection
/// </summary>
[ExtensionFor(typeof(UIElement))]
public class SizeDisplayExtension : PrimarySelectionAdornerProvider
{
	private HeightDisplay _heightDisplay;

	private WidthDisplay _widthDisplay;

	public HeightDisplay HeightDisplay => _heightDisplay;

	public WidthDisplay WidthDisplay => _widthDisplay;

	protected override void OnInitialized()
	{
		base.OnInitialized();
		if (ExtendedItem != null)
		{
			RelativePlacement placement = new RelativePlacement(HorizontalAlignment.Right, VerticalAlignment.Stretch)
			{
				XOffset = 10.0
			};
			_heightDisplay = new HeightDisplay
			{
				DataContext = ExtendedItem.Component
			};
			RelativePlacement placement2 = new RelativePlacement(HorizontalAlignment.Stretch, VerticalAlignment.Bottom)
			{
				YOffset = 10.0
			};
			_widthDisplay = new WidthDisplay
			{
				DataContext = ExtendedItem.Component
			};
			AddAdorners(placement, _heightDisplay);
			AddAdorners(placement2, _widthDisplay);
			_heightDisplay.Visibility = Visibility.Hidden;
			_widthDisplay.Visibility = Visibility.Hidden;
		}
	}
}
