using System.ComponentModel;
using starshipxac.Shell;

namespace starshipxac.Windows.Shell.Dialogs;

public class FileDialogFolderChangeEventArgs : CancelEventArgs
{
	public ShellFolder ShellFolder { get; private set; }

	public FileDialogFolderChangeEventArgs(ShellFolder folder)
	{
		ShellFolder = folder;
	}
}
