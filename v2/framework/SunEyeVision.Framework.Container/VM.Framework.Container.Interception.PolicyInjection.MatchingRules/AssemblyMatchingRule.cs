using System;
using System.Globalization;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class AssemblyMatchingRule : IMatchingRule
{
	private readonly string _assemblyName;

	public AssemblyMatchingRule(string assemblyName)
	{
		_assemblyName = assemblyName;
	}

	public AssemblyMatchingRule(Assembly assembly)
		: this((assembly != null) ? assembly.FullName : null)
	{
		if (assembly == null)
		{
			throw new ArgumentNullException("assembly");
		}
	}

	public bool Matches(MethodBase member)
	{
		Guard.ArgumentNotNull(member, "member");
		if (member.DeclaringType == null)
		{
			return false;
		}
		AssemblyName assemblyName = member.DeclaringType.Assembly?.GetName();
		return DoesAssemblyNameMatchString(_assemblyName, assemblyName);
	}

	private static bool DoesAssemblyNameMatchString(string assemblyNameString, AssemblyName assemblyName)
	{
		AssemblyName assemblyName2 = null;
		try
		{
			assemblyName2 = new AssemblyName(assemblyNameString);
		}
		catch (ArgumentException)
		{
			return false;
		}
		if (string.Compare(assemblyName.Name, assemblyName2.Name, StringComparison.Ordinal) == 0)
		{
			if (assemblyName2.Version != null && assemblyName2.Version.CompareTo(assemblyName.Version) != 0)
			{
				return false;
			}
			byte[] publicKeyToken = assemblyName2.GetPublicKeyToken();
			if (publicKeyToken != null)
			{
				byte[] publicKeyToken2 = assemblyName.GetPublicKeyToken();
				if (Convert.ToBase64String(publicKeyToken) != Convert.ToBase64String(publicKeyToken2))
				{
					return false;
				}
			}
			CultureInfo cultureInfo = assemblyName2.CultureInfo;
			if (cultureInfo != null && !cultureInfo.IsInvariantCulture() && !assemblyName.CultureInfo.IsSameAs(cultureInfo))
			{
				return false;
			}
			return true;
		}
		return false;
	}
}
