using System;
using System.Globalization;
using System.Text;
using SunEyeVision.SourceCommon.HikCostomDialog;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.Resources;

public class StringReference : ResourceReference
{
	private static readonly char[] Separator = new char[1] { ',' };

	public StringReference(string libraryName, int resourceId)
		: base(libraryName, resourceId)
	{
	}

	public StringReference(string referencePath)
		: base(referencePath.Replace("shell32,dll", "shell32.dll"))
	{
	}

	protected override string GetReferencePath()
	{
		return string.Format(CultureInfo.InstalledUICulture, "{0},{1}", new object[2] { LibraryPath, ResourceId });
	}

	protected override void ParseReferencePath(out string libraryPath, out int resourceId)
	{
		string[] array = ReferencePath.Split(Separator);
		if (array.Length != 2 || string.IsNullOrWhiteSpace(array[0]) || string.IsNullOrWhiteSpace(array[1]))
		{
			throw new InvalidOperationException(ErrorMessages.InvalidReferencePath);
		}
		libraryPath = Environment.ExpandEnvironmentVariables(array[0].Replace("@", string.Empty));
		resourceId = int.Parse(array[1], CultureInfo.InstalledUICulture);
	}

	public string LoadString()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		ShellLightwaightNativeMethods.SHLoadIndirectString(ReferencePath, stringBuilder, stringBuilder.Capacity, IntPtr.Zero);
		return stringBuilder.ToString();
	}
}
