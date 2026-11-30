using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.HikCostomDialog;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.Interop.Library;
using SunEyeVision.SourceCommon.Shell.Shell.Resources;

namespace SunEyeVision.SourceCommon.Shell.Shell;

public sealed class ShellLibrary : ShellFolder
{
	internal IShellLibraryNative ShellLibraryInterface { get; set; }

	public override string Path => string.Empty;

	public override bool PathExists => false;

	public override string DisplayName { get; protected set; }

	public IconReference IconReference
	{
		get
		{
			ShellLibraryInterface.GetIcon(out var icon);
			return new IconReference(icon);
		}
		set
		{
			ShellLibraryInterface.SetIcon(value.ReferencePath);
			ShellLibraryInterface.Commit();
			RaisePropertyChanged("IconReference");
		}
	}

	public Guid LibraryType
	{
		get
		{
			ShellLibraryInterface.GetFolderType(out var ftid);
			return ftid;
		}
		set
		{
			Guid ftid = value;
			ShellLibraryInterface.SetFolderType(ref ftid);
			ShellLibraryInterface.Commit();
			RaisePropertyChanged("LibraryType");
		}
	}

	public ShellFolder DefaultSaveFolder
	{
		get
		{
			Guid riid = new Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe");
			ShellLibraryInterface.GetDefaultSaveFolder(DEFAULTSAVEFOLDERTYPE.DSFT_DETECT, ref riid, out var ppv);
			return ShellFactory.FromShellItem(new ShellItem((IShellItem2)ppv)) as ShellFolder;
		}
		set
		{
			if (!value.PathExists)
			{
				throw new DirectoryNotFoundException(ErrorMessages.ShellLibraryDefaultSaveFolderNotFound);
			}
			ShellLibraryInterface.SetDefaultSaveFolder(DEFAULTSAVEFOLDERTYPE.DSFT_DETECT, value.ShellItem.ShellItemInterface);
			ShellLibraryInterface.Commit();
			RaisePropertyChanged("DefaultSaveFolder");
		}
	}

	public bool IsPinnedToNavigationPane
	{
		get
		{
			ShellLibraryInterface.GetOptions(out var lofOptions);
			return (lofOptions & LIBRARYOPTIONFLAGS.LOF_PINNEDTONAVPANE) == LIBRARYOPTIONFLAGS.LOF_PINNEDTONAVPANE;
		}
		set
		{
			LIBRARYOPTIONFLAGS lIBRARYOPTIONFLAGS = LIBRARYOPTIONFLAGS.LOF_DEFAULT;
			lIBRARYOPTIONFLAGS = ((!value) ? (lIBRARYOPTIONFLAGS & ~LIBRARYOPTIONFLAGS.LOF_PINNEDTONAVPANE) : (lIBRARYOPTIONFLAGS | LIBRARYOPTIONFLAGS.LOF_PINNEDTONAVPANE));
			ShellLibraryInterface.SetOptions(LIBRARYOPTIONFLAGS.LOF_PINNEDTONAVPANE, lIBRARYOPTIONFLAGS);
			ShellLibraryInterface.Commit();
			RaisePropertyChanged("IsPinnedToNavigationPane");
		}
	}

	internal bool IsReadOnly => false;

	internal ShellLibrary(ShellItem shellItem, IShellLibraryNative shellLibraryInterface, string libraryName)
		: base(shellItem)
	{
		ShellLibraryInterface = shellLibraryInterface;
		DisplayName = libraryName;
	}

	public override IEnumerable<ShellFolder> EnumerateFolders()
	{
		List<ShellFolder> list = new List<ShellFolder>();
		IShellItemArray ppv = null;
		try
		{
			Guid riid = new Guid("b63ea76d-1f85-456f-a19c-48159efa858b");
			if (HRESULT.Failed(ShellLibraryInterface.GetFolders(LIBRARYFOLDERFILTER.LFF_ALLITEMS, ref riid, out ppv)))
			{
				return list;
			}
			ppv.GetCount(out var pdwNumItems);
			for (uint num = 0u; num < pdwNumItems; num++)
			{
				ppv.GetItemAt(num, out var ppsi);
				list.Add(new ShellFolder(new ShellItem((IShellItem2)ppsi)));
			}
			return list;
		}
		finally
		{
			if (ppv != null)
			{
				Marshal.ReleaseComObject(ppv);
			}
		}
	}
}
