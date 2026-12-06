using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.PropertyGrid.Data;

namespace SunEyeVision.PropertyGrid.Controls;

public class ToggleBlock : Control
{
	public static readonly DependencyProperty IsCheckedProperty = DependencyProperty.Register("IsChecked", typeof(bool?), typeof(ToggleBlock), new FrameworkPropertyMetadata(ValueBoxes.FalseBox, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal));

	public static readonly DependencyProperty CheckedContentProperty = DependencyProperty.Register("CheckedContent", typeof(object), typeof(ToggleBlock), new PropertyMetadata((object)null));

	public static readonly DependencyProperty UnCheckedContentProperty = DependencyProperty.Register("UnCheckedContent", typeof(object), typeof(ToggleBlock), new PropertyMetadata((object)null));

	public static readonly DependencyProperty IndeterminateContentProperty = DependencyProperty.Register("IndeterminateContent", typeof(object), typeof(ToggleBlock), new PropertyMetadata((object)null));

	[Category("Appearance")]
	[TypeConverter(typeof(NullableBoolConverter))]
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public bool? IsChecked
	{
		get
		{
			object value = GetValue(IsCheckedProperty);
			return (value == null) ? ((bool?)null) : new bool?((bool)value);
		}
		set
		{
			SetValue(IsCheckedProperty, value.HasValue ? ValueBoxes.BooleanBox(value.Value) : null);
		}
	}

	public object CheckedContent
	{
		get
		{
			return GetValue(CheckedContentProperty);
		}
		set
		{
			SetValue(CheckedContentProperty, value);
		}
	}

	public object UnCheckedContent
	{
		get
		{
			return GetValue(UnCheckedContentProperty);
		}
		set
		{
			SetValue(UnCheckedContentProperty, value);
		}
	}

	public object IndeterminateContent
	{
		get
		{
			return GetValue(IndeterminateContentProperty);
		}
		set
		{
			SetValue(IndeterminateContentProperty, value);
		}
	}
}
