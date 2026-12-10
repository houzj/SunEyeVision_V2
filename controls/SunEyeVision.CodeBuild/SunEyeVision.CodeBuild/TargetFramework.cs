using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SunEyeVision.CodeBuild;

public abstract class TargetFramework
{
	public static readonly TargetFramework Net20 = new DotNet20();

	public static readonly TargetFramework Net30 = new DotNet30();

	public static readonly TargetFramework Net35 = new DotNet35();

	public static readonly TargetFramework Net35Client = new DotNet35Client();

	public static readonly TargetFramework Net40 = new DotNet4x(Versions.V4_0, RedistLists.Net40, DotnetDetection.IsDotnet40Installed);

	public static readonly TargetFramework Net40Client = new DotNet4xClient(Versions.V4_0, RedistLists.Net40Client, DotnetDetection.IsDotnet40Installed);

	public static readonly TargetFramework Net45 = new DotNet4x(Versions.V4_5, RedistLists.Net45, DotnetDetection.IsDotnet45Installed);

	public static readonly TargetFramework Net451 = new DotNet4x(Versions.V4_5_1, RedistLists.Net45, DotnetDetection.IsDotnet451Installed);

	public static readonly TargetFramework Net452 = new DotNet4x(Versions.V4_5_2, RedistLists.Net45, DotnetDetection.IsDotnet452Installed);

	public static readonly TargetFramework Net461 = new DotNet4x(Versions.V4_6_1, RedistLists.Net46, DotnetDetection.IsDotnet461Installed);

	internal const string DefaultTargetFrameworkVersion = "v4.0";

	internal const string DefaultTargetFrameworkProfile = "";

	public abstract string TargetFrameworkVersion { get; }

	public virtual string TargetFrameworkProfile => string.Empty;

	public abstract Version Version { get; }

	public virtual string DisplayName => TargetFrameworkVersion;

	public abstract Version MinimumMSBuildVersion { get; }

	public virtual bool IsDesktopFramework => false;

	public virtual bool Supports32BitPreferredOption => Version >= Versions.V4_5;

	public virtual string SupportedRuntimeVersion => null;

	public virtual string SupportedSku => null;

	public virtual bool RequiresAppConfigEntry => false;

	public virtual SolutionFormatVersion MinimumSolutionVersion
	{
		get
		{
			if (MinimumMSBuildVersion <= Versions.V2_0)
			{
				return SolutionFormatVersion.VS2005;
			}
			if (MinimumMSBuildVersion <= Versions.V3_5)
			{
				return SolutionFormatVersion.VS2008;
			}
			return SolutionFormatVersion.VS2010;
		}
	}

	public virtual IReadOnlyList<DomAssemblyName> ReferenceAssemblies => EmptyList<DomAssemblyName>.Instance;

	internal static TargetFramework GetByName(string name)
	{
		return null;
	}

	public virtual bool IsBasedOn(TargetFramework fx)
	{
		return fx == this;
	}

	public virtual bool IsAvailable()
	{
		return true;
	}

	public static IReadOnlyList<DomAssemblyName> ReadRedistList(string redistListFileName)
	{
		List<DomAssemblyName> list = new List<DomAssemblyName>();
		foreach (XElement item in XDocument.Load(redistListFileName).Root.Elements())
		{
			string shortName = (string)item.Attribute("AssemblyName");
			string input = (string)item.Attribute("Version");
			string publicKeyToken = (string)item.Attribute("PublicKeyToken");
			string culture = (string)item.Attribute("Culture");
			if (!((string)item.Attribute("InGAC") == "false") && !((string)item.Attribute("InGac") == "false"))
			{
				list.Add(new DomAssemblyName(shortName, Version.Parse(input), publicKeyToken, culture));
			}
		}
		return list;
	}

	public override string ToString()
	{
		return DisplayName;
	}
}
