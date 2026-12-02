using System.Globalization;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Interception.Interceptors;

public class MethodImplementationInfo
{
	public MethodInfo InterfaceMethodInfo { get; }

	public MethodInfo ImplementationMethodInfo { get; }

	public MethodImplementationInfo(MethodInfo interfaceMethodInfo, MethodInfo implementationMethodInfo)
	{
		InterfaceMethodInfo = interfaceMethodInfo;
		ImplementationMethodInfo = implementationMethodInfo;
	}

	public override bool Equals(object obj)
	{
		MethodImplementationInfo methodImplementationInfo = obj as MethodImplementationInfo;
		if (obj == null || methodImplementationInfo == null)
		{
			return false;
		}
		return this == methodImplementationInfo;
	}

	public override int GetHashCode()
	{
		int num = ((InterfaceMethodInfo != null) ? InterfaceMethodInfo.GetHashCode() : 0);
		int num2 = ((ImplementationMethodInfo != null) ? ImplementationMethodInfo.GetHashCode() : 0);
		return (num * 23) ^ (num2 * 7);
	}

	public static bool operator ==(MethodImplementationInfo left, MethodImplementationInfo right)
	{
		if ((object)left == null && (object)right == null)
		{
			return true;
		}
		if ((object)left == null || (object)right == null)
		{
			return false;
		}
		if (left.InterfaceMethodInfo == right.InterfaceMethodInfo)
		{
			return left.ImplementationMethodInfo == right.ImplementationMethodInfo;
		}
		return false;
	}

	public static bool operator !=(MethodImplementationInfo left, MethodImplementationInfo right)
	{
		return !(left == right);
	}

	public override string ToString()
	{
		if (InterfaceMethodInfo == null)
		{
			return string.Format(CultureInfo.CurrentCulture, "No interface, implementation {0}.{1}", new object[2]
			{
				ImplementationMethodInfo.DeclaringType.Name,
				ImplementationMethodInfo.Name
			});
		}
		return string.Format(CultureInfo.CurrentCulture, "Interface {0}.{1}, implementation {2}.{3}", InterfaceMethodInfo.DeclaringType.Name, InterfaceMethodInfo.Name, ImplementationMethodInfo.DeclaringType.Name, ImplementationMethodInfo.Name);
	}
}
