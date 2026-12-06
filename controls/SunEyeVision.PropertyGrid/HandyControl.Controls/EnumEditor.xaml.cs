using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SunEyeVision.PropertyGrid.Controls;

public partial class EnumEditor : UserControl, IComponentConnector
{
	public static readonly DependencyProperty ItemSourceProperty = DependencyProperty.Register("ItemSource", typeof(IEnumerable), typeof(EnumEditor), new PropertyMetadata((object)null));

	public static readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register("SelectedItem", typeof(object), typeof(EnumEditor), new PropertyMetadata((object)null));

	public static readonly DependencyProperty IsDisplayAttributeProperty = DependencyProperty.Register("IsDisplayAttribute", typeof(bool), typeof(EnumEditor), new PropertyMetadata(false));

	public IEnumerable ItemSource
	{
		get
		{
			return (IEnumerable)GetValue(ItemSourceProperty);
		}
		set
		{
			SetValue(ItemSourceProperty, value);
		}
	}

	public object SelectedItem
	{
		get
		{
			return GetValue(SelectedItemProperty);
		}
		set
		{
			SetValue(SelectedItemProperty, value);
		}
	}

	public bool IsDisplayAttribute
	{
		get
		{
			return (bool)GetValue(IsDisplayAttributeProperty);
		}
		set
		{
			SetValue(IsDisplayAttributeProperty, value);
		}
	}

	public EnumEditor()
	{
		InitializeComponent();
	}
}
