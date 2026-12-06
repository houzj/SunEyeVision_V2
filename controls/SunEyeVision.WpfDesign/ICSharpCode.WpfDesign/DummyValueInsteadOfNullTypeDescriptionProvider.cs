using System;
using System.Collections;
using System.ComponentModel;
using System.Linq;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Description of DummyValueInsteadOfNullTypeDescriptionProvider.
/// </summary>
public sealed class DummyValueInsteadOfNullTypeDescriptionProvider : TypeDescriptionProvider
{
	private sealed class ShadowTypeDescriptor : CustomTypeDescriptor
	{
		private readonly DummyValueInsteadOfNullTypeDescriptionProvider _parent;

		public ShadowTypeDescriptor(DummyValueInsteadOfNullTypeDescriptionProvider parent, ICustomTypeDescriptor existingDescriptor)
			: base(existingDescriptor)
		{
			_parent = parent;
		}

		public override PropertyDescriptorCollection GetProperties()
		{
			return Filter(base.GetProperties());
		}

		public override PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			return Filter(base.GetProperties(attributes));
		}

		private PropertyDescriptorCollection Filter(PropertyDescriptorCollection properties)
		{
			PropertyDescriptor propertyDescriptor = properties[_parent._propertyName];
			if (propertyDescriptor != null)
			{
				if (((IDictionary)properties).IsReadOnly)
				{
					properties = new PropertyDescriptorCollection(properties.Cast<PropertyDescriptor>().ToArray());
				}
				properties.Remove(propertyDescriptor);
				properties.Add(new ShadowPropertyDescriptor(_parent, propertyDescriptor));
			}
			return properties;
		}
	}

	private sealed class ShadowPropertyDescriptor : PropertyDescriptor
	{
		private readonly DummyValueInsteadOfNullTypeDescriptionProvider _parent;

		private readonly PropertyDescriptor _baseDescriptor;

		public override Type ComponentType => _baseDescriptor.ComponentType;

		public override bool IsReadOnly => _baseDescriptor.IsReadOnly;

		public override Type PropertyType => _baseDescriptor.PropertyType;

		public ShadowPropertyDescriptor(DummyValueInsteadOfNullTypeDescriptionProvider parent, PropertyDescriptor existingDescriptor)
			: base(existingDescriptor)
		{
			_parent = parent;
			_baseDescriptor = existingDescriptor;
		}

		public override bool CanResetValue(object component)
		{
			return _baseDescriptor.CanResetValue(component);
		}

		public override object GetValue(object component)
		{
			object value = _baseDescriptor.GetValue(component);
			if (value == _parent._dummyValue)
			{
				return null;
			}
			return value;
		}

		public override void ResetValue(object component)
		{
			_baseDescriptor.SetValue(component, _parent._dummyValue);
		}

		public override void SetValue(object component, object value)
		{
			_baseDescriptor.SetValue(component, value ?? _parent._dummyValue);
		}

		public override bool ShouldSerializeValue(object component)
		{
			return _baseDescriptor.ShouldSerializeValue(component) && _baseDescriptor.GetValue(component) != _parent._dummyValue;
		}
	}

	private readonly string _propertyName;

	private readonly object _dummyValue;

	/// <summary>
	/// Initializes a new instance of <see cref="T:ICSharpCode.WpfDesign.DummyValueInsteadOfNullTypeDescriptionProvider" />.
	/// </summary>
	public DummyValueInsteadOfNullTypeDescriptionProvider(TypeDescriptionProvider existingProvider, string propertyName, object dummyValue)
		: base(existingProvider)
	{
		_propertyName = propertyName;
		_dummyValue = dummyValue;
	}

	/// <inheritdoc />
	public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
	{
		return new ShadowTypeDescriptor(this, base.GetTypeDescriptor(objectType, instance));
	}
}
