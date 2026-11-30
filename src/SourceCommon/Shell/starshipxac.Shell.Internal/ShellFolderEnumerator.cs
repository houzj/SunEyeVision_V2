using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.Internal;

internal class ShellFolderEnumerator : IEnumerator<ShellObject>, IDisposable, IEnumerator
{
	private IEnumIDList enumIdList;

	public ShellFolder Parent { get; private set; }

	public ShellObject Current { get; private set; }

	object IEnumerator.Current => Current;

	internal ShellFolderEnumerator(ShellFolder parentFolder, SHCONTF options)
	{
		Parent = parentFolder;
		enumIdList = Parent.ShellFolderItem.EnumObjects(options);
	}

	internal ShellFolderEnumerator(ShellFolder parentFolder)
		: this(parentFolder, SHCONTF.SHCONTF_FOLDERS | SHCONTF.SHCONTF_NONFOLDERS)
	{
	}

	public void Dispose()
	{
		if (enumIdList != null)
		{
			Marshal.ReleaseComObject(enumIdList);
			enumIdList = null;
		}
	}

	public bool MoveNext()
	{
		if (enumIdList == null)
		{
			return false;
		}
		if (HRESULT.Failed(enumIdList.Next(1u, out var rgelt, out var pceltFetched)) || pceltFetched < 1)
		{
			return false;
		}
		Current = ShellFactory.FromShellItem(ShellItem.FromIdList(rgelt, Parent.ShellFolderItem));
		return true;
	}

	public void Reset()
	{
		if (enumIdList != null)
		{
			enumIdList.Reset();
		}
	}
}
