using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Designer.themes;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors;

/// <summary>
/// NumberEditor
/// </summary>
[TypeEditor(typeof(byte))]
[TypeEditor(typeof(sbyte))]
[TypeEditor(typeof(decimal))]
[TypeEditor(typeof(double))]
[TypeEditor(typeof(float))]
[TypeEditor(typeof(int))]
[TypeEditor(typeof(uint))]
[TypeEditor(typeof(long))]
[TypeEditor(typeof(ulong))]
[TypeEditor(typeof(short))]
[TypeEditor(typeof(ushort))]
[TypeEditor(typeof(byte?))]
[TypeEditor(typeof(sbyte?))]
[TypeEditor(typeof(decimal?))]
[TypeEditor(typeof(double?))]
[TypeEditor(typeof(float?))]
[TypeEditor(typeof(int?))]
[TypeEditor(typeof(uint?))]
[TypeEditor(typeof(long?))]
[TypeEditor(typeof(ulong?))]
[TypeEditor(typeof(short?))]
[TypeEditor(typeof(ushort?))]
public partial class NumberEditor : NumericUpDown, IComponentConnector
{
	private static Dictionary<Type, double> minimums;

	private static Dictionary<Type, double> maximums;

	private ChangeGroup group;

	public PropertyNode PropertyNode => DataContext as PropertyNode;

	static NumberEditor()
	{
		minimums = new Dictionary<Type, double>();
		maximums = new Dictionary<Type, double>();
		minimums[typeof(byte)] = 0.0;
		minimums[typeof(sbyte)] = -128.0;
		minimums[typeof(decimal)] = -7.922816251426434E+28;
		minimums[typeof(double)] = double.MinValue;
		minimums[typeof(float)] = -3.4028234663852886E+38;
		minimums[typeof(int)] = -2147483648.0;
		minimums[typeof(uint)] = 0.0;
		minimums[typeof(long)] = -9.223372036854776E+18;
		minimums[typeof(ulong)] = 0.0;
		minimums[typeof(short)] = -32768.0;
		minimums[typeof(ushort)] = 0.0;
		maximums[typeof(byte)] = 255.0;
		maximums[typeof(sbyte)] = 127.0;
		maximums[typeof(decimal)] = 7.922816251426434E+28;
		maximums[typeof(double)] = double.MaxValue;
		maximums[typeof(float)] = 3.4028234663852886E+38;
		maximums[typeof(int)] = 2147483647.0;
		maximums[typeof(uint)] = 4294967295.0;
		maximums[typeof(long)] = 9.223372036854776E+18;
		maximums[typeof(ulong)] = 1.8446744073709552E+19;
		maximums[typeof(short)] = 32767.0;
		maximums[typeof(ushort)] = 65535.0;
	}

	public NumberEditor()
	{
		SpecialInitializeComponent();
		DataContextChanged += NumberEditor_DataContextChanged;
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

	private void NumberEditor_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (PropertyNode != null)
		{
			Type returnType = PropertyNode.FirstProperty.ReturnType;
			NumberRange numberRange = Metadata.GetValueRange(PropertyNode.FirstProperty);
			if (numberRange == null)
			{
				numberRange = new NumberRange
				{
					Min = double.MinValue,
					Max = double.MaxValue
				};
			}
			Type key = returnType;
			if (Nullable.GetUnderlyingType(returnType) != null)
			{
				key = Nullable.GetUnderlyingType(returnType);
			}
			if (numberRange.Min == double.MinValue)
			{
				Minimum = minimums[key];
			}
			else
			{
				Minimum = numberRange.Min;
			}
			if (numberRange.Max == double.MaxValue)
			{
				Maximum = maximums[key];
			}
			else
			{
				Maximum = numberRange.Max;
			}
			if (returnType == typeof(double) || returnType == typeof(decimal))
			{
				DecimalPlaces = 2;
			}
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (Template.FindName("PART_TextBox", this) is TextBox textBox)
		{
			textBox.TextChanged += TextValueChanged;
		}
	}

	private void TextValueChanged(object sender, TextChangedEventArgs e)
	{
		TextBox textBox = sender as TextBox;
		if (PropertyNode == null || textBox == null)
		{
			return;
		}
		if (double.TryParse(textBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			if (IsValidTypeConverter(PropertyNode.FirstProperty.TypeConverter, textBox.Text))
			{
				if ((result >= Minimum && result <= Maximum) || double.IsNaN(result))
				{
					textBox.Foreground = Brushes.Black;
					textBox.ToolTip = textBox.Text;
					return;
				}
				textBox.Foreground = Brushes.DarkBlue;
				textBox.ToolTip = "Value should be in between " + Minimum + " and " + Maximum;
			}
			else
			{
				textBox.Foreground = Brushes.DarkRed;
				textBox.ToolTip = "Cannot convert to Type : " + PropertyNode.FirstProperty.ReturnType.Name;
			}
		}
		else
		{
			textBox.Foreground = Brushes.DarkRed;
			textBox.ToolTip = (string.IsNullOrWhiteSpace(textBox.Text) ? null : "Value does not belong to any numeric type");
		}
	}

	private static bool IsValidTypeConverter(TypeConverter typeConverter, object value)
	{
		bool result = true;
		try
		{
			if (typeConverter == null)
			{
				return false;
			}
			if (value == null || typeConverter.CanConvertFrom(value.GetType()))
			{
				typeConverter.ConvertFrom(null, CultureInfo.InvariantCulture, value);
			}
			else
			{
				result = false;
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	protected override void OnDragStarted()
	{
		group = PropertyNode.Context.OpenGroup("drag number", PropertyNode.Properties.Select((DesignItemProperty p) => p.DesignItem).ToArray());
	}

	protected override void OnDragCompleted()
	{
		group.Commit();
	}
}
