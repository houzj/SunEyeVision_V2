using System;

namespace SunEyeVision.SourceContracts.CustomAttribute;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class VmExternPathAttribute : Attribute
{
	public string KeyName { get; set; }

	public VmExternPathAttribute(string keyName)
	{
		KeyName = keyName;
	}
}
