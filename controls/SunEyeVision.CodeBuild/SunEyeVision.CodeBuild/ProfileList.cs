using System;
using System.IO;

namespace SunEyeVision.CodeBuild;

public class ProfileList
{
	internal static string GetPortableLibraryPath()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Reference Assemblies\\Microsoft\\Framework\\.NETPortable");
	}
}
