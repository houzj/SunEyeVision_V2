using System;
using System.Collections.Generic;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public class ExtensionForAttribute : Attribute
{
	private Type _designedItemType;

	private List<Type> _overrideExtensions = new List<Type>();

	public Type DesignedItemType => _designedItemType;

	public Type[] OverrideExtensions
	{
		get
		{
			return _overrideExtensions.ToArray();
		}
		set
		{
			_overrideExtensions.AddRange(value);
		}
	}

	public ExtensionForAttribute(Type designedItemType)
	{
		if (designedItemType == null)
		{
			throw new ArgumentNullException("designedItemType");
		}
		if (!designedItemType.IsClass)
		{
			throw new ArgumentException("designedItemType must be a class");
		}
		_designedItemType = designedItemType;
	}
}
