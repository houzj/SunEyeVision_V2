using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace SunEyeVision.Framework.Container.Interception.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "15.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (resourceMan == null)
			{
				resourceMan = new ResourceManager("SunEyeVision.Framework.Container.Interception.Properties.Resources", typeof(Resources).Assembly);
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static string ExceptionAbstractMethodNotImplemented => ResourceManager.GetString("ExceptionAbstractMethodNotImplemented", resourceCulture);

	internal static string ExceptionAdditionalInterfaceNotImplemented => ResourceManager.GetString("ExceptionAdditionalInterfaceNotImplemented", resourceCulture);

	internal static string ExceptionAdditionalInterfacesInvalid => ResourceManager.GetString("ExceptionAdditionalInterfacesInvalid", resourceCulture);

	internal static string ExceptionAttributeNoSubclassOfAttribute => ResourceManager.GetString("ExceptionAttributeNoSubclassOfAttribute", resourceCulture);

	internal static string ExceptionCannotCreateInstance => ResourceManager.GetString("ExceptionCannotCreateInstance", resourceCulture);

	internal static string ExceptionCannotMapGenericTypeDefinition => ResourceManager.GetString("ExceptionCannotMapGenericTypeDefinition", resourceCulture);

	internal static string ExceptionContainsNullElement => ResourceManager.GetString("ExceptionContainsNullElement", resourceCulture);

	internal static string ExceptionMappedParametersDoNotMatch => ResourceManager.GetString("ExceptionMappedParametersDoNotMatch", resourceCulture);

	internal static string ExceptionNullInterfacesCollection => ResourceManager.GetString("ExceptionNullInterfacesCollection", resourceCulture);

	internal static string ExceptionRequiredInterfacesInvalid => ResourceManager.GetString("ExceptionRequiredInterfacesInvalid", resourceCulture);

	internal static string ExceptionTypeIsNotInterface => ResourceManager.GetString("ExceptionTypeIsNotInterface", resourceCulture);

	internal static string ExceptionTypeIsNull => ResourceManager.GetString("ExceptionTypeIsNull", resourceCulture);

	internal static string ExceptionTypeIsOpenGeneric => ResourceManager.GetString("ExceptionTypeIsOpenGeneric", resourceCulture);

	internal static string InterceptionNotSupported => ResourceManager.GetString("InterceptionNotSupported", resourceCulture);

	internal static string InterfaceMethodNotImplemented => ResourceManager.GetString("InterfaceMethodNotImplemented", resourceCulture);

	internal static string NullBehavior => ResourceManager.GetString("NullBehavior", resourceCulture);

	internal Resources()
	{
	}
}
