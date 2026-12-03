using System;

namespace SunEyeVision.Controls.Interface.CustomAttribute;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class SevExternPathAttribute : Attribute
{
	public string KeyName { get; set; }

	public SevExternPathAttribute(string keyName)
	{
		KeyName = keyName;
	}
}
