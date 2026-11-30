namespace SunEyeVision.SourceCommon.Shell.Shell;

public sealed class ShellSearchConnector : ShellSearchCollection
{
	internal static readonly string FileExtension = ".searchconnector-ms";

	internal ShellSearchConnector(ShellItem shellItem)
		: base(shellItem)
	{
	}
}
