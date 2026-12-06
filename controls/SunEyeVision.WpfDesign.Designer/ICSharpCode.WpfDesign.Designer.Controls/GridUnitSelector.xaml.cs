using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Interaction logic for GridUnitSelector.xaml
/// </summary>
/// <summary>
/// GridUnitSelector
/// </summary>
public partial class GridUnitSelector : UserControl, IComponentConnector
{
	private GridRailAdorner rail;

	public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(GridUnitSelector), new FrameworkPropertyMetadata());

	public Orientation Orientation
	{
		get
		{
			return (Orientation)GetValue(OrientationProperty);
		}
		set
		{
			SetValue(OrientationProperty, value);
		}
	}

	public DesignItem SelectedItem { get; set; }

	public GridUnitType Unit
	{
		get
		{
			if (auto.IsChecked == true)
			{
				return GridUnitType.Auto;
			}
			if (star.IsChecked == true)
			{
				return GridUnitType.Star;
			}
			return GridUnitType.Pixel;
		}
		set
		{
			switch (value)
			{
			case GridUnitType.Auto:
				auto.IsChecked = true;
				break;
			case GridUnitType.Star:
				star.IsChecked = true;
				break;
			default:
				@fixed.IsChecked = true;
				break;
			}
		}
	}

	public GridUnitSelector(GridRailAdorner rail)
	{
		SpecialInitializeComponent();
		this.rail = rail;
	}

	/// <summary>
	/// Fixes InitializeComponent with multiple Versions of same Assembly loaded
	/// </summary>
	public void SpecialInitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri(VersionedAssemblyResourceDictionary.GetXamlNameForType(GetType()), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
		InitializeComponent();
	}

	private void FixedChecked(object sender, RoutedEventArgs e)
	{
		rail.SetGridLengthUnit(Unit);
	}

	private void StarChecked(object sender, RoutedEventArgs e)
	{
		rail.SetGridLengthUnit(Unit);
	}

	private void AutoChecked(object sender, RoutedEventArgs e)
	{
		rail.SetGridLengthUnit(Unit);
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		Visibility = Visibility.Hidden;
	}
}
