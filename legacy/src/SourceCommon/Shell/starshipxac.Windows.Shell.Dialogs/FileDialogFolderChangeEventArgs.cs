using System.ComponentModel;
using SunEyeVision.SourceCommon.Shell.Shell;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs;

public class FileDialogFolderChangeEventArgs : CancelEventArgs
{
	public ShellFolder ShellFolder { get; private set; }

	public FileDialogFolderChangeEventArgs(ShellFolder folder)
	{
		ShellFolder = folder;
	}
}
