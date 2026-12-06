using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.Tools.ValidateRule;
using SunEyeVision.PropertyGrid.CustomAttribute;

namespace SunEyeVision.PropertyGrid.Controls;

public class PropertyResolver
{
	public enum EditorTypeCode
	{
		PlainText,
		SByteNumber,
		ByteNumber,
		Int16Number,
		UInt16Number,
		Int32Number,
		UInt32Number,
		Int64Number,
		UInt64Number,
		SingleNumber,
		DoubleNumber,
		Switch,
		HorizontalAlignment,
		VerticalAlignment,
		ImageSource,
		Size,
		Thickness,
		Brush,
		Font
	}

	private static readonly Dictionary<Type, EditorTypeCode> TypeCodeDic = new Dictionary<Type, EditorTypeCode>
	{
		[typeof(string)] = EditorTypeCode.PlainText,
		[typeof(sbyte)] = EditorTypeCode.SByteNumber,
		[typeof(byte)] = EditorTypeCode.ByteNumber,
		[typeof(short)] = EditorTypeCode.Int16Number,
		[typeof(ushort)] = EditorTypeCode.UInt16Number,
		[typeof(int)] = EditorTypeCode.Int32Number,
		[typeof(uint)] = EditorTypeCode.UInt32Number,
		[typeof(long)] = EditorTypeCode.Int64Number,
		[typeof(ulong)] = EditorTypeCode.UInt64Number,
		[typeof(float)] = EditorTypeCode.SingleNumber,
		[typeof(double)] = EditorTypeCode.DoubleNumber,
		[typeof(bool)] = EditorTypeCode.Switch,
		[typeof(HorizontalAlignment)] = EditorTypeCode.HorizontalAlignment,
		[typeof(VerticalAlignment)] = EditorTypeCode.VerticalAlignment,
		[typeof(ImageSource)] = EditorTypeCode.ImageSource,
		[typeof(System.Windows.Size)] = EditorTypeCode.Size,
		[typeof(Thickness)] = EditorTypeCode.Thickness,
		[typeof(System.Windows.Media.Brush)] = EditorTypeCode.Brush,
		[typeof(Font)] = EditorTypeCode.Font
	};

	public void AddFrameAttributeOfPropertyDescriptors(object obj, object[] attributes, ref List<PropertyDescriptor> propertyDescriptors)
	{
		List<ShowInPropertyGridAttribute> frameShowInPropertyGridAttributes = attributes.OfType<ShowInPropertyGridAttribute>().ToList();
		if (Enumerable.Count(frameShowInPropertyGridAttributes) > 0)
		{
			IEnumerable<ShowInPropertyGridAttribute> customAttributes = obj.GetType().GetCustomAttributes<ShowInPropertyGridAttribute>(inherit: false);
			if (customAttributes != null && customAttributes.Count() > 0)
			{
				foreach (ShowInPropertyGridAttribute subFrameShowInPropertyGridAttribute in customAttributes)
				{
					List<ShowInPropertyGridAttribute> list = frameShowInPropertyGridAttributes.Where((ShowInPropertyGridAttribute f) => f.PropertyNameA == subFrameShowInPropertyGridAttribute.PropertyNameA).ToList();
					if (list != null && Enumerable.Count(list) > 0)
					{
						list.ForEach((ShowInPropertyGridAttribute attribute) =>
						{
							frameShowInPropertyGridAttributes.Remove(attribute);
						});
						frameShowInPropertyGridAttributes.Add(subFrameShowInPropertyGridAttribute);
					}
				}
			}
			foreach (ShowInPropertyGridAttribute frameShowInPropertyGridAttribute in frameShowInPropertyGridAttributes)
			{
				PropertyDescriptor propertyDescriptor = propertyDescriptors.FirstOrDefault((PropertyDescriptor p) => p.Name == frameShowInPropertyGridAttribute.PropertyNameA);
				if (propertyDescriptor != null)
				{
					PropertyDescriptor item = TypeDescriptor.CreateProperty(obj.GetType(), propertyDescriptor, frameShowInPropertyGridAttribute);
					propertyDescriptors.Remove(propertyDescriptor);
					propertyDescriptors.Add(item);
				}
			}
		}
		List<CustomValidationRuleAttribute> frameCustomValidationRuleAttributes = attributes.OfType<CustomValidationRuleAttribute>().ToList();
		if (Enumerable.Count(frameCustomValidationRuleAttributes) <= 0)
		{
			return;
		}
		IEnumerable<CustomValidationRuleAttribute> customAttributes2 = obj.GetType().GetCustomAttributes<CustomValidationRuleAttribute>(inherit: false);
		if (customAttributes2 != null && customAttributes2.Count() > 0)
		{
			foreach (CustomValidationRuleAttribute subCustomValidationRuleAttribute in customAttributes2)
			{
				List<CustomValidationRuleAttribute> list2 = customAttributes2.Where((CustomValidationRuleAttribute f) => f.PropertyName == subCustomValidationRuleAttribute.PropertyName).ToList();
				if (list2 != null && Enumerable.Count(list2) > 0)
				{
					list2.ForEach((CustomValidationRuleAttribute attribute) =>
					{
						frameCustomValidationRuleAttributes.Remove(attribute);
					});
					frameCustomValidationRuleAttributes.Add(subCustomValidationRuleAttribute);
				}
			}
		}
		foreach (CustomValidationRuleAttribute frameCustomValidationRuleAttribute in frameCustomValidationRuleAttributes)
		{
			PropertyDescriptor propertyDescriptor2 = propertyDescriptors.FirstOrDefault((PropertyDescriptor p) => p.Name == frameCustomValidationRuleAttribute.PropertyName);
			if (propertyDescriptor2 != null)
			{
				PropertyDescriptor item2 = TypeDescriptor.CreateProperty(obj.GetType(), propertyDescriptor2, frameCustomValidationRuleAttribute);
				propertyDescriptors.Remove(propertyDescriptor2);
				propertyDescriptors.Add(item2);
			}
		}
	}

	public ShowInGroupGridAttribute GetShowInGrounpGridAttribute(object obj, PropertyDescriptor propertyDescriptor, IEnumerable<ShowInGroupGridAttribute> grounps)
	{
		foreach (object attribute in propertyDescriptor.Attributes)
		{
			ShowInPropertyGridAttribute propertyAttributes;
			if ((propertyAttributes = attribute as ShowInPropertyGridAttribute) != null)
			{
				return grounps?.FirstOrDefault((ShowInGroupGridAttribute g) => g.GroupName == propertyAttributes.CategoryNameA);
			}
		}
		return null;
	}

	public string ResolveCategory(PropertyDescriptor propertyDescriptor, IShowPropertyFilter objSource)
	{
		if (objSource != null && objSource.ShowPropertyLstA != null)
		{
			IEnumerable<FilterProperty> source = objSource.ShowPropertyLstA.Where((FilterProperty t) => t.PropertyNameA == propertyDescriptor.Name);
			FilterProperty filterProperty = source.FirstOrDefault();
			if (filterProperty != null)
			{
				return filterProperty.CategoryA;
			}
		}
		ShowInPropertyGridAttribute showInPropertyGridAttribute = propertyDescriptor.Attributes.OfType<ShowInPropertyGridAttribute>().FirstOrDefault();
		return (showInPropertyGridAttribute == null || string.IsNullOrEmpty(showInPropertyGridAttribute.CategoryNameA)) ? "杂项" : showInPropertyGridAttribute.CategoryNameA;
	}

	internal string ResolveGroup(PropertyDescriptor propertyDescriptor, IShowPropertyFilter objSource)
	{
		if (objSource != null && objSource.ShowPropertyLstA != null)
		{
			IEnumerable<FilterProperty> source = objSource.ShowPropertyLstA.Where((FilterProperty t) => t.PropertyNameA == propertyDescriptor.Name);
			FilterProperty filterProperty = source.FirstOrDefault();
			if (filterProperty != null)
			{
				return filterProperty.GroupA;
			}
		}
		ShowInPropertyGridAttribute showInPropertyGridAttribute = propertyDescriptor.Attributes.OfType<ShowInPropertyGridAttribute>().FirstOrDefault();
		return (showInPropertyGridAttribute == null || string.IsNullOrEmpty(showInPropertyGridAttribute.GroupA)) ? null : showInPropertyGridAttribute.GroupA;
	}

	internal int ResolveCategorySortNumber(PropertyDescriptor propertyDescriptor, IShowPropertyFilter objSource, IEnumerable<PropertyDescriptor> propertyDescriptors)
	{
		if (objSource != null && objSource.ShowPropertyLstA != null)
		{
			IEnumerable<FilterProperty> source = objSource.ShowPropertyLstA.Where((FilterProperty t) => t.PropertyNameA == propertyDescriptor.Name);
			FilterProperty filterProperty = source.FirstOrDefault();
			if (filterProperty != null)
			{
				return filterProperty.CategorySortNumberA;
			}
		}
		ShowInPropertyGridAttribute categoryAttribute = propertyDescriptor.Attributes.OfType<ShowInPropertyGridAttribute>().FirstOrDefault();
		if (categoryAttribute != null)
		{
			foreach (PropertyDescriptor propertyDescriptor2 in propertyDescriptors)
			{
				List<int?> list = (propertyDescriptor2.Attributes.OfType<ShowInPropertyGridAttribute>()?.Where((ShowInPropertyGridAttribute att) => att?.CategoryNameA == categoryAttribute?.CategoryNameA)?.ToList())?.Select((ShowInPropertyGridAttribute att) => att?.CategorySortNumberA)?.ToList();
				if (list != null && Enumerable.Count(list) > 0)
				{
					return list.Min().Value;
				}
			}
		}
		return (categoryAttribute != null) ? categoryAttribute.CategorySortNumberA : 0;
	}

	internal int ResolveSortNumber(PropertyDescriptor propertyDescriptor, IShowPropertyFilter objSource)
	{
		if (objSource != null && objSource.ShowPropertyLstA != null)
		{
			IEnumerable<FilterProperty> source = objSource.ShowPropertyLstA.Where((FilterProperty t) => t.PropertyNameA == propertyDescriptor.Name);
			FilterProperty filterProperty = source.FirstOrDefault();
			if (filterProperty != null)
			{
				return filterProperty.SortNumberA;
			}
		}
		return propertyDescriptor.Attributes.OfType<ShowInPropertyGridAttribute>().FirstOrDefault()?.SortNumberA ?? 0;
	}

	public bool ResolveShowPropertyName(PropertyDescriptor propertyDescriptor)
	{
		return propertyDescriptor.Attributes.OfType<ShowInPropertyGridAttribute>().FirstOrDefault()?.IsShowPropertyNameA ?? true;
	}

	public string ResolveDisplayName(PropertyDescriptor propertyDescriptor, IShowPropertyFilter objSource)
	{
		if (objSource != null && objSource.ShowPropertyLstA != null)
		{
			IEnumerable<FilterProperty> source = objSource.ShowPropertyLstA.Where((FilterProperty t) => t.PropertyNameA == propertyDescriptor.Name);
			FilterProperty filterProperty = source.FirstOrDefault();
			if (filterProperty != null)
			{
				return filterProperty.DisplayNameA;
			}
		}
		ShowInPropertyGridAttribute showInPropertyGridAttribute = propertyDescriptor.Attributes.OfType<ShowInPropertyGridAttribute>().FirstOrDefault();
		return (showInPropertyGridAttribute == null || string.IsNullOrEmpty(showInPropertyGridAttribute.DisplayNameA)) ? propertyDescriptor.DisplayName : showInPropertyGridAttribute.DisplayNameA;
	}

	public string ResolveDescription(PropertyDescriptor propertyDescriptor)
	{
		return propertyDescriptor.Description;
	}

	public bool ResolveIsBrowsable(PropertyDescriptor propertyDescriptor, IShowPropertyFilter objSource)
	{
		if (objSource != null && objSource.HidePropertyLstA != null && objSource.HidePropertyLstA.Count > 0)
		{
			IEnumerable<FilterProperty> source = objSource.HidePropertyLstA.Where((FilterProperty tt) => tt.PropertyNameA == propertyDescriptor.Name);
			if (source.FirstOrDefault() != null)
			{
				return false;
			}
		}
		if (objSource != null && objSource.ShowPropertyLstA != null)
		{
			IEnumerable<FilterProperty> source2 = objSource.ShowPropertyLstA.Where((FilterProperty t) => t.PropertyNameA == propertyDescriptor.Name);
			if (source2.FirstOrDefault() != null)
			{
				return true;
			}
		}
		return propertyDescriptor.Attributes.OfType<ShowInPropertyGridAttribute>().FirstOrDefault()?.IsShowProperty ?? false;
	}

	public bool ResolveIsDisplay(PropertyDescriptor propertyDescriptor)
	{
		return propertyDescriptor.IsLocalizable;
	}

	public bool ResolveIsReadOnly(PropertyDescriptor propertyDescriptor, PropertyItem pi)
	{
		ReadOnlyConditionAttribute readOnlyConditionAttribute = propertyDescriptor.Attributes.OfType<ReadOnlyConditionAttribute>().FirstOrDefault();
		if (readOnlyConditionAttribute != null && typeof(IReadOnlyCondition).IsAssignableFrom(readOnlyConditionAttribute.ReadOnlyCondition) && Activator.CreateInstance(readOnlyConditionAttribute.ReadOnlyCondition) is IReadOnlyCondition readOnlyCondition)
		{
			return readOnlyCondition.IsReadOnly(pi);
		}
		ShowInPropertyGridAttribute showInPropertyGridAttribute = propertyDescriptor.Attributes.OfType<ShowInPropertyGridAttribute>().FirstOrDefault();
		return (showInPropertyGridAttribute == null || string.IsNullOrEmpty(showInPropertyGridAttribute.DisplayNameA)) ? propertyDescriptor.IsReadOnly : showInPropertyGridAttribute.IsReadOnlyA;
	}

	public object ResolveDefaultValue(PropertyDescriptor propertyDescriptor)
	{
		return propertyDescriptor.Attributes.OfType<DefaultValueAttribute>().FirstOrDefault()?.Value;
	}

	public PropertyEditorBase ResolveEditor(PropertyDescriptor propertyDescriptor)
	{
		CustomEditorAttribute customEditorAttribute = propertyDescriptor.Attributes.OfType<CustomEditorAttribute>().FirstOrDefault();
		return (customEditorAttribute == null || customEditorAttribute.CustomEditorTypeA == null) ? CreateDefaultEditor(propertyDescriptor.PropertyType) : CreateEditor(customEditorAttribute.CustomEditorTypeA);
	}

	public CustomValidationRuleBase ResolveValidationRule(PropertyDescriptor propertyDescriptor, PropertyItem propertyItem)
	{
		CustomValidationRuleBase customValidationRuleBase = null;
		CustomValidationRuleAttribute customValidationRuleAttribute = propertyDescriptor.Attributes.OfType<CustomValidationRuleAttribute>().FirstOrDefault();
		if (customValidationRuleAttribute == null || customValidationRuleAttribute.CustomValidationTypeA == null)
		{
			return null;
		}
		if (typeof(CustomValidationRuleBase).IsAssignableFrom(customValidationRuleAttribute.CustomValidationTypeA))
		{
			customValidationRuleBase = customValidationRuleAttribute.CreateValidationRuleInstance(propertyItem);
			if (customValidationRuleBase != null)
			{
				customValidationRuleBase.PropertyItemA = propertyItem;
			}
		}
		return customValidationRuleBase;
	}

	public virtual PropertyEditorBase CreateDefaultEditor(Type type)
	{
		if (type == null)
		{
			return new ReadOnlyTextPropertyEditor();
		}
		PropertyEditorBase result;
		if (TypeCodeDic.TryGetValue(type, out var value))
		{
			result = value switch
			{
				EditorTypeCode.PlainText => (PropertyEditorBase)new PlainTextPropertyEditor(), 
				EditorTypeCode.SByteNumber => new NumberPropertyEditor(-128.0, 127.0), 
				EditorTypeCode.ByteNumber => new NumberPropertyEditor(0.0, 255.0), 
				EditorTypeCode.Int16Number => new NumberPropertyEditor(-32768.0, 32767.0), 
				EditorTypeCode.Int32Number => new NumberPropertyEditor(-2147483648.0, 2147483647.0), 
				EditorTypeCode.UInt16Number => new NumberPropertyEditor(0.0, 65535.0), 
				EditorTypeCode.UInt32Number => new NumberPropertyEditor(0.0, 4294967295.0), 
				EditorTypeCode.UInt64Number => new NumberPropertyEditor(0.0, 1.8446744073709552E+19), 
				EditorTypeCode.SingleNumber => new NumberPropertyEditor(-3.4028234663852886E+38, 3.4028234663852886E+38), 
				EditorTypeCode.DoubleNumber => new NumberPropertyEditor(double.MinValue, double.MaxValue), 
				EditorTypeCode.Int64Number => new NumberPropertyEditor(-9.223372036854776E+18, 9.223372036854776E+18), 
				EditorTypeCode.Switch => new SwitchPropertyEditor(), 
				EditorTypeCode.ImageSource => new ImagePropertyEditor(), 
				EditorTypeCode.HorizontalAlignment => new HorizontalAlignmentPropertyEditor(), 
				EditorTypeCode.VerticalAlignment => new VerticalAlignmentPropertyEditor(), 
				EditorTypeCode.Size => new SizePropertyEditor(), 
				EditorTypeCode.Thickness => new MarginPropertyEditor(), 
				EditorTypeCode.Brush => new ColorPickerPropertyEditor(), 
				EditorTypeCode.Font => new FontPropertyEditor(), 
				_ => new ReadOnlyTextPropertyEditor(), 
			};
		}
		else
		{
			result = ((!type.IsSubclassOf(typeof(Enum))) ? ((PropertyEditorBase)new ReadOnlyTextPropertyEditor()) : ((PropertyEditorBase)new EnumPropertyEditor()));
		}
		return result;
	}

	public virtual PropertyEditorBase CreateEditor(Type type)
	{
		return (Activator.CreateInstance(type) as PropertyEditorBase) ?? new ReadOnlyTextPropertyEditor();
	}
}
