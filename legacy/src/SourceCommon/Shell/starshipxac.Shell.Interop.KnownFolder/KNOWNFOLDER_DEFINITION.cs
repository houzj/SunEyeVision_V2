using System;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop.KnownFolder;

public struct KNOWNFOLDER_DEFINITION
{
	public KF_CATEGORY category;

	public IntPtr pszName;

	public IntPtr pszDescription;

	public Guid fidParent;

	public IntPtr pszRelativePath;

	public IntPtr pszParsingName;

	public IntPtr pszTooltip;

	public IntPtr pszLocalizedName;

	public IntPtr pszIcon;

	public IntPtr pszSecurity;

	public uint dwAttributes;

	public KF_DEFINITION_FLAGS kfdFlags;

	public Guid ftidType;
}
