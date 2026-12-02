using System;
using System.ComponentModel;
using SunEyeVision.Utility;

namespace SunEyeVision.Frontend.Base.Utility;

internal class CustomPropertyDescriptor : PropertyDescriptor
{
	private readonly PropertyDescriptor _baseDescriptor;

	public override AttributeCollection Attributes => _baseDescriptor.Attributes;

	public override Type ComponentType => _baseDescriptor.ComponentType;

	public override string DisplayName
	{
		get
		{
			string text = _baseDescriptor.DisplayName;
			if (text == "名称")
			{
				return ResourceHelper.FindResoure("名称");
			}
			if (text == "是否显示")
			{
				return ResourceHelper.FindResoure("可见性");
			}
			return _baseDescriptor.DisplayName;
		}
	}

	public override TypeConverter Converter => _baseDescriptor.Converter;

	public override string Category => _baseDescriptor.Category;

	public override string Description => _baseDescriptor.Description;

	public override bool IsReadOnly => _baseDescriptor.IsReadOnly;

	public override string Name => _baseDescriptor.Name;

	public override Type PropertyType => _baseDescriptor.PropertyType;

	public CustomPropertyDescriptor(PropertyDescriptor baseDescriptor)
		: base(baseDescriptor.Name, null)
	{
		_baseDescriptor = baseDescriptor;
	}

	public override bool CanResetValue(object component)
	{
		return _baseDescriptor.CanResetValue(component);
	}

	public override object GetValue(object component)
	{
		return _baseDescriptor.GetValue(component);
	}

	public override void ResetValue(object component)
	{
		_baseDescriptor.ResetValue(component);
	}

	public override bool ShouldSerializeValue(object component)
	{
		return _baseDescriptor.ShouldSerializeValue(component);
	}

	public override void SetValue(object component, object value)
	{
		_baseDescriptor.SetValue(component, value);
	}
}
