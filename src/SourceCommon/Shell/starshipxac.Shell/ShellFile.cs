using System.IO;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem;

namespace SunEyeVision.SourceCommon.Shell.Shell;

public class ShellFile : ShellObject
{
	private string extension;

	private ShellProperty<ulong?> sizeProperty;

	private ShellFolder folder;

	public virtual string Path => ParsingName;

	public string Extension
	{
		get
		{
			if (extension == null)
			{
				extension = System.IO.Path.GetExtension(Path);
			}
			return extension;
		}
	}

	public bool IsStream => ShellItem.IsStream;

	public ulong Size
	{
		get
		{
			if (sizeProperty == null)
			{
				sizeProperty = new ShellProperty<ulong?>(this, "System.Size");
			}
			return sizeProperty.Value ?? 0;
		}
	}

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

	protected internal ShellFile(ShellItem shellItem)
		: base(shellItem)
	{
	}
}
