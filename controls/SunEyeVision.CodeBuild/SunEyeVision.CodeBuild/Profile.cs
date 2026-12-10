using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Linq;

namespace SunEyeVision.CodeBuild;

public class Profile
{
	public string TargetFrameworkVersion { get; private set; }

	public string TargetFrameworkProfile { get; private set; }

	public string DisplayName { get; private set; }

	public IReadOnlyList<SupportedFramework> SupportedFrameworks { get; private set; }

	public IReadOnlyList<DomAssemblyName> ReferenceAssemblies { get; private set; }

	public static string PortableSubsetDisplayName => StringParser.Parse("${res:PortableLibrary.PortableSubset}");

	public static Profile LoadProfile(string targetFrameworkVersion, string targetFrameworkProfile)
	{
		string profileDir = Path.Combine(ProfileList.GetPortableLibraryPath(), targetFrameworkVersion, "Profile", targetFrameworkProfile);
		return LoadProfile(targetFrameworkVersion, targetFrameworkProfile, profileDir);
	}

	internal static Profile LoadProfile(string targetFrameworkVersion, string targetFrameworkProfile, string profileDir)
	{
		try
		{
			List<SupportedFramework> list = new List<SupportedFramework>();
			string[] files = Directory.GetFiles(Path.Combine(profileDir, "SupportedFrameworks"), "*.xml");
			for (int i = 0; i < files.Length; i++)
			{
				XDocument xDocument = XDocument.Load(files[i]);
				list.Add(new SupportedFramework(xDocument.Root));
			}
			if (list.Count == 0)
			{
				return null;
			}
			IReadOnlyList<DomAssemblyName> referenceAssemblies = TargetFramework.ReadRedistList(Path.Combine(profileDir, "RedistList", "FrameworkList.xml"));
			return new Profile(targetFrameworkVersion, targetFrameworkProfile, list, referenceAssemblies);
		}
		catch (XmlException)
		{
			return null;
		}
		catch (IOException)
		{
			return null;
		}
		catch (UnauthorizedAccessException)
		{
			return null;
		}
	}

	public Profile(string targetFrameworkVersion, string targetFrameworkProfile, IReadOnlyList<SupportedFramework> supportedFrameworks, IReadOnlyList<DomAssemblyName> referenceAssemblies)
	{
		TargetFrameworkVersion = targetFrameworkVersion;
		TargetFrameworkProfile = targetFrameworkProfile;
		SupportedFrameworks = supportedFrameworks;
		ReferenceAssemblies = referenceAssemblies;
		DisplayName = PortableSubsetDisplayName + " (" + string.Join(", ", supportedFrameworks) + ")";
	}
}
