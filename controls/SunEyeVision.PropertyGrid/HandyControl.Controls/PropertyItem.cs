using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Localization;
using SunEyeVision.PropertyGrid.Data;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.Tools.Helper;
using SunEyeVision.PropertyGrid.Tools.ValidateRule;

namespace SunEyeVision.PropertyGrid.Controls;

public class PropertyItem : ListBoxItem, IComparable<PropertyItem>
{
	public static readonly DependencyProperty DataSourceObjProperty = DependencyProperty.Register("DataSourceObj", typeof(object), typeof(PropertyItem), new PropertyMetadata((object)null));

	public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register("DisplayName", typeof(string), typeof(PropertyItem), new PropertyMetadata((object)null));

	public static readonly DependencyProperty PropertyNameProperty = DependencyProperty.Register("PropertyName", typeof(string), typeof(PropertyItem), new PropertyMetadata((object)null));

	public static readonly DependencyProperty PropertyTypeProperty = DependencyProperty.Register("PropertyType", typeof(Type), typeof(PropertyItem), new PropertyMetadata((object)null));

	public static readonly DependencyProperty PropertyTypeNameProperty = DependencyProperty.Register("PropertyTypeName", typeof(string), typeof(PropertyItem), new PropertyMetadata((object)null));

	public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register("Description", typeof(string), typeof(PropertyItem), new PropertyMetadata((object)null));

	public static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(PropertyItem), new PropertyMetadata(ValueBoxes.FalseBox));

	public static readonly DependencyProperty IsShowPropertyNameProperty = DependencyProperty.Register("IsShowPropertyName", typeof(bool), typeof(PropertyItem), new PropertyMetadata(true));

	public static readonly DependencyProperty CategoryProperty = DependencyProperty.Register("Category", typeof(string), typeof(PropertyItem), new PropertyMetadata((object)null));

	public static readonly DependencyProperty EditorProperty = DependencyProperty.Register("Editor", typeof(PropertyEditorBase), typeof(PropertyItem), new PropertyMetadata((object)null));

	public static readonly DependencyProperty CategorySortNumberProperty = DependencyProperty.Register("CategorySortNumber", typeof(int), typeof(PropertyItem), new PropertyMetadata(99));

	public static readonly DependencyProperty SortNumberProperty = DependencyProperty.Register("SortNumber", typeof(int), typeof(PropertyItem), new PropertyMetadata(99));

	private PropertyDescriptor _propertyDescriptor;

	public static readonly DependencyProperty EditorElementProperty = DependencyProperty.Register("EditorElement", typeof(FrameworkElement), typeof(PropertyItem), new PropertyMetadata((object)null));

	public static readonly DependencyProperty IsExpandedEnabledProperty = DependencyProperty.Register("IsExpandedEnabled", typeof(bool), typeof(PropertyItem), new PropertyMetadata(ValueBoxes.FalseBox));

	private IPropertyValueChanged _propertyValueChanged;

	public object DataSourceObj
	{
		get
		{
			return GetValue(DataSourceObjProperty);
		}
		set
		{
			SetValue(DataSourceObjProperty, value);
		}
	}

	public object Value => ReflectionHelper.GetPropertyValue(DataSourceObj, PropertyName);

	public string DisplayName
	{
		get
		{
			return AppLocalizationService.GetLang((string)GetValue(DisplayNameProperty)) ?? ((string)GetValue(DisplayNameProperty));
		}
		set
		{
			SetValue(DisplayNameProperty, value);
		}
	}

	public string PropertyName
	{
		get
		{
			return (string)GetValue(PropertyNameProperty);
		}
		set
		{
			SetValue(PropertyNameProperty, value);
		}
	}

	public Type PropertyType
	{
		get
		{
			return (Type)GetValue(PropertyTypeProperty);
		}
		set
		{
			SetValue(PropertyTypeProperty, value);
		}
	}

	public string PropertyTypeName
	{
		get
		{
			return (string)GetValue(PropertyTypeNameProperty);
		}
		set
		{
			SetValue(PropertyTypeNameProperty, value);
		}
	}

	public string Description
	{
		get
		{
			return (string)GetValue(DescriptionProperty);
		}
		set
		{
			SetValue(DescriptionProperty, value);
		}
	}

	public bool IsReadOnly
	{
		get
		{
			return (bool)GetValue(IsReadOnlyProperty);
		}
		set
		{
			SetValue(IsReadOnlyProperty, ValueBoxes.BooleanBox(value));
		}
	}

	public bool IsShowPropertyName
	{
		get
		{
			return (bool)GetValue(IsShowPropertyNameProperty);
		}
		set
		{
			SetValue(IsShowPropertyNameProperty, value);
		}
	}

	public string Category
	{
		get
		{
			return (string)GetValue(CategoryProperty);
		}
		set
		{
			SetValue(CategoryProperty, value);
		}
	}

	public string Group { get; set; }

	public int CategorySortNumber
	{
		get
		{
			return (int)GetValue(CategorySortNumberProperty);
		}
		set
		{
			SetValue(CategorySortNumberProperty, value);
		}
	}

	public int SortNumber
	{
		get
		{
			return (int)GetValue(SortNumberProperty);
		}
		set
		{
			SetValue(SortNumberProperty, value);
		}
	}

	public PropertyDescriptor PropertyDescriptorA
	{
		get
		{
			return _propertyDescriptor;
		}
		set
		{
			_propertyDescriptor = value;
		}
	}

	public CustomValidationRuleBase CustomValidationRuleA { get; set; }

	public PropertyEditorBase Editor
	{
		get
		{
			return (PropertyEditorBase)GetValue(EditorProperty);
		}
		set
		{
			SetValue(EditorProperty, value);
		}
	}

	public FrameworkElement EditorElement
	{
		get
		{
			return (FrameworkElement)GetValue(EditorElementProperty);
		}
		set
		{
			SetValue(EditorElementProperty, value);
		}
	}

	public bool IsExpandedEnabled
	{
		get
		{
			return (bool)GetValue(IsExpandedEnabledProperty);
		}
		set
		{
			SetValue(IsExpandedEnabledProperty, ValueBoxes.BooleanBox(value));
		}
	}

	public IPropertyValueChanged PropertyValueChangedA
	{
		get
		{
			return _propertyValueChanged;
		}
		set
		{
			_propertyValueChanged = value;
		}
	}

	public PropertyDescriptor PropertyDescriptor { get; set; }

	public virtual void InitElement(IPropertyValueChanged propertyValueChanged)
	{
		if (Editor != null)
		{
			EditorElement = Editor.CreateElement(this);
			PropertyValueChangedA = propertyValueChanged;
			Editor.CreateBinding(this, EditorElement);
		}
	}

	public int CompareTo(PropertyItem other)
	{
		if (other == null)
		{
			return -1;
		}
		if (CategorySortNumber > other.CategorySortNumber)
		{
			return 1;
		}
		if (CategorySortNumber == other.CategorySortNumber)
		{
			int num = Category.CompareTo(other.Category);
			if (num == 0)
			{
				if (SortNumber > other.SortNumber)
				{
					return 1;
				}
				if (SortNumber == other.SortNumber && !string.IsNullOrWhiteSpace(DisplayName) && !string.IsNullOrWhiteSpace(other.DisplayName))
				{
					return DisplayName.CompareTo(other.DisplayName);
				}
				return -1;
			}
			return num;
		}
		return -1;
	}
}
