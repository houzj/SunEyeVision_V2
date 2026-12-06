using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SunEyeVision.Frontend.Controls;
using SunEyeVision.PropertyGrid.Tools.Helper;
using SunEyeVision.PropertyGrid.Tools.ValidateRule;

namespace SunEyeVision.PropertyGrid.Controls;

public class NumberPropertyEditor : PropertyEditorBase
{
	public double Minimum { get; set; }

	public double Maximum { get; set; }

	public NumberPropertyEditor()
	{
	}

	public NumberPropertyEditor(double minimum, double maximum)
	{
		Minimum = minimum;
		Maximum = maximum;
	}

	public override FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		NumericControl numericControl = new NumericControl
		{
			Height = 28.0,
			Minimum = Minimum,
			Maximum = Maximum,
			IsEnabled = !propertyItem.IsReadOnly
		};
		numericControl.SetBinding(NumericControl.TBackgroundProperty, new Binding("EditorBackground")
		{
			RelativeSource = new RelativeSource
			{
				Mode = RelativeSourceMode.FindAncestor,
				AncestorType = typeof(PropertyGrid)
			}
		});
		numericControl.SetBinding(NumericControl.TBorderBrushProperty, new Binding("EditorBorderBrush")
		{
			RelativeSource = new RelativeSource
			{
				Mode = RelativeSourceMode.FindAncestor,
				AncestorType = typeof(PropertyGrid)
			}
		});
		numericControl.SetBinding(NumericControl.CaretBrushProperty, new Binding("EditorForeground")
		{
			RelativeSource = new RelativeSource
			{
				Mode = RelativeSourceMode.FindAncestor,
				AncestorType = typeof(PropertyGrid)
			}
		});
		return numericControl;
	}

	public override UpdateSourceTrigger GetUpdateSourceTrigger(PropertyItem propertyItem)
	{
		return UpdateSourceTrigger.LostFocus;
	}

	public override DependencyProperty GetDependencyProperty()
	{
		return NumericControl.TextProperty;
	}

	protected override ValidationRule GetDefaultValidationRule(PropertyItem propertyItem)
	{
		return new NumValidateRule(ReflectionHelper.GetPropertyValue(propertyItem.DataSourceObj, propertyItem.PropertyName)?.GetType());
	}
}
