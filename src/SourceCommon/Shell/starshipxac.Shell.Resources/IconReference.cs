using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.Media.Imaging;

namespace SunEyeVision.SourceCommon.Shell.Shell.Resources;

public class IconReference : ResourceReference
{
	public IconReference(string libraryName, int resourceId)
		: base(libraryName, resourceId)
	{
	}

	public IconReference(string referencePath)
		: base(referencePath)
	{
	}

	protected override string GetReferencePath()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2] { LibraryPath, ReferencePath });
	}

	protected override void ParseReferencePath(out string libraryPath, out int resourceId)
	{
		StringBuilder stringBuilder = new StringBuilder(ReferencePath, 256);
		resourceId = ShellLightwaightNativeMethods.PathParseIconLocation(stringBuilder);
		libraryPath = Environment.ExpandEnvironmentVariables(stringBuilder.ToString());
	}

	public ShellIcon LoadIcon(int size = 0)
	{
		IntPtr[] phiconSmall = new IntPtr[1] { IntPtr.Zero };
		IntPtr[] array = new IntPtr[1] { IntPtr.Zero };
		ShellNativeMethods.ExtractIconEx(LibraryPath, ResourceId, array, phiconSmall, 1u);
		IntPtr intPtr = array[0];
		if (intPtr == IntPtr.Zero)
		{
			throw new Win32Exception();
		}
		return new ShellIcon(intPtr);
	}
}
