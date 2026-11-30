using System.Collections;
using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.Shell.Shell.Internal;

internal class ShellItems : IEnumerable<ShellObject>, IEnumerable
{
	private readonly ShellFolderEnumerator folderEnumerator;

	public ShellFolder Parent => folderEnumerator.Parent;

	public ShellItems(ShellFolderEnumerator folderEnumerator)
	{
		this.folderEnumerator = folderEnumerator;
	}

	public IEnumerator<ShellObject> GetEnumerator()
	{
		return folderEnumerator;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
