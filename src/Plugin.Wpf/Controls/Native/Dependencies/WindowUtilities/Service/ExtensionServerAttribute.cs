using System;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public class ExtensionServerAttribute : Attribute
{
	private Type _extensionServerType;

	public Type ExtensionServerType => _extensionServerType;

	public ExtensionServerAttribute(Type extensionServerType)
	{
		if (extensionServerType == null)
		{
			throw new ArgumentNullException("extensionServerType");
		}
		if (!typeof(ExtensionServer).IsAssignableFrom(extensionServerType))
		{
			throw new ArgumentException("extensionServerType must derive from ExtensionServer");
		}
		if (extensionServerType.GetConstructor(new Type[0]) == null)
		{
			throw new ArgumentException("extensionServerType must have a parameter-less constructor");
		}
		_extensionServerType = extensionServerType;
	}
}
