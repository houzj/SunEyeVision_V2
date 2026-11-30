using System.Collections.Generic;
using System.IO;
using SunEyeVision.SourceCommon.Shell.Shell.Internal;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell;

public class ShellFolder : ShellObject
{
	private ShellFolder parent;

	internal ShellFolderItem ShellFolderItem { get; private set; }

	public virtual string Path => ParsingName;

	public virtual bool PathExists
	{
		get
		{
			if (IsFileSystem)
			{
				return Directory.Exists(Path);
			}
			return false;
		}
	}

	public ShellFolder Parent
	{
		get
		{
			if (parent == null)
			{
				parent = GetFolder();
			}
			return parent;
		}
	}

	public ShellFolder(ShellItem shellItem)
		: base(shellItem)
	{
		ShellFolderItem = ShellFolderItem.FromShellItem(shellItem);
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing)
			{
				ShellFolderItem.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	public virtual IEnumerable<ShellObject> EnumerateObjects()
	{
		return new ShellItems(new ShellFolderEnumerator(this));
	}

	public virtual IEnumerable<ShellObject> EnumerateFiles()
	{
		return new ShellItems(new ShellFolderEnumerator(this, SHCONTF.SHCONTF_NONFOLDERS));
	}

	public virtual IEnumerable<ShellFolder> EnumerateFolders()
	{
		return new ShellFolders(new ShellFolderEnumerator(this, SHCONTF.SHCONTF_FOLDERS));
	}
}
