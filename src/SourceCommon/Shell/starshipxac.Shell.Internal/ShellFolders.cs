using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.SourceCommon.Shell.Shell.Internal;

internal class ShellFolders : IEnumerable<ShellFolder>, IEnumerable
{
	private readonly ShellFolderEnumerator enumerator;

	public ShellFolder Parent => enumerator.Parent;

	public ShellFolders(ShellFolderEnumerator enumerator)
	{
		this.enumerator = enumerator;
	}

	private void ObjectInvariant()
	{
	}

	public IEnumerator<ShellFolder> GetEnumerator()
	{
		return new ShellItems(enumerator).OfType<ShellFolder>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
