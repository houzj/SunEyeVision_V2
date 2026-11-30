namespace SunEyeVision.SourceCommon.Shell.Shell;

public class ShellSavedSearchCollection : ShellSearchCollection
{
	internal static readonly string FileExtension = ".search-ms";

	internal ShellSavedSearchCollection(ShellItem shellItem)
		: base(shellItem)
	{
	}
}
