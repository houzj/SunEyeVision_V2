using System;
using System.ComponentModel;

namespace ICSharpCode.WpfDesign.XamlDom;

internal sealed class XamlEventPropertyInfo : XamlPropertyInfo
{
	private readonly EventDescriptor _eventDescriptor;

	public override Type ReturnType => _eventDescriptor.EventType;

	public override Type TargetType => _eventDescriptor.ComponentType;

	public override string Category => _eventDescriptor.Category;

	public override TypeConverter TypeConverter => XamlNormalPropertyInfo.StringTypeConverter;

	public override string FullyQualifiedName => _eventDescriptor.ComponentType.FullName + "." + _eventDescriptor.Name;

	public override string Name => _eventDescriptor.Name;

	public override bool IsEvent => true;

	public override bool IsAttached => false;

	public override bool IsCollection => false;

	public XamlEventPropertyInfo(EventDescriptor eventDescriptor)
	{
		_eventDescriptor = eventDescriptor;
	}

	public override object GetValue(object instance)
	{
		throw new NotSupportedException();
	}

	public override void SetValue(object instance, object value)
	{
	}

	public override void ResetValue(object instance)
	{
	}
}
