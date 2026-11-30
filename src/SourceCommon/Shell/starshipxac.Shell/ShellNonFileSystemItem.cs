namespace SunEyeVision.SourceCommon.Shell.Shell;

public class ShellNonFileSystemItem : ShellObject
{
	private ShellFolder folder;

	public ShellFolder Folder
	{
		get
		{
			if (folder == null)
			{
				folder = GetFolder();
			}
			return folder;
		}
	}

	internal ShellNonFileSystemItem(ShellItem shellItem)
		: base(shellItem)
	{
	}
}
