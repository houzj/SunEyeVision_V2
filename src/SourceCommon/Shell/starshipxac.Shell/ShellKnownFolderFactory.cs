using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.HikCostomDialog;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.Interop.KnownFolder;

namespace SunEyeVision.SourceCommon.Shell.Shell;

public static class ShellKnownFolderFactory
{
	public static ShellKnownFolder FromCanonicalName(string canonicalName)
	{
		new KnownFolderManager().GetFolderByName(canonicalName, out var knownFolder);
		ShellKnownFolder shellKnownFolder = CreateKnownFolder(knownFolder);
		if (shellKnownFolder == null)
		{
			throw new ArgumentException(ErrorMessages.ShellInvalidCanonicalName, canonicalName.GetType().Name);
		}
		return shellKnownFolder;
	}

	public static ShellKnownFolder FromFolderPath(string path)
	{
		return FromParsingName(path);
	}

	public static ShellKnownFolder FromParsingName(string parsingName)
	{
		PIDL pidl = PIDL.Null;
		PIDL pidl2 = PIDL.Null;
		try
		{
			pidl = PIDL.FromParsingName(parsingName);
			if (pidl.IsNull)
			{
				throw new ArgumentException(ErrorMessages.KnownFolderParsingName, parsingName.GetType().Name);
			}
			IKnownFolder knownFolder = FromPIDL(pidl);
			if (knownFolder != null)
			{
				ShellKnownFolder shellKnownFolder = CreateKnownFolder(knownFolder);
				if (shellKnownFolder == null)
				{
					throw new ArgumentException(ErrorMessages.KnownFolderParsingName, parsingName.GetType().Name);
				}
				return shellKnownFolder;
			}
			pidl2 = PIDL.FromParsingName(parsingName.PadRight(1, '\0'));
			if (pidl2.IsNull)
			{
				throw new ArgumentException(ErrorMessages.KnownFolderParsingName, parsingName.GetType().Name);
			}
			IKnownFolder knownFolder2 = FromPIDL(pidl2);
			if (knownFolder2 != null)
			{
				ShellKnownFolder shellKnownFolder2 = CreateKnownFolder(knownFolder2);
				if (shellKnownFolder2 == null)
				{
					throw new ArgumentException(ErrorMessages.KnownFolderParsingName, parsingName.GetType().Name);
				}
				return shellKnownFolder2;
			}
			throw new ArgumentException(ErrorMessages.KnownFolderParsingName, parsingName.GetType().Name);
		}
		finally
		{
			pidl.Free();
			pidl2.Free();
		}
	}

	public static ShellKnownFolder FromKnownFolderId(Guid knownFolderId)
	{
		HRESULT folder = new KnownFolderManager().GetFolder(knownFolderId, out var knownFolder);
		if (HRESULT.Failed(folder))
		{
			throw ShellException.FromHRESULT(folder);
		}
		ShellKnownFolder shellKnownFolder = CreateKnownFolder(knownFolder);
		if (shellKnownFolder == null)
		{
			throw new ArgumentException(ErrorMessages.KnownFolderInvalidGuid, knownFolderId.GetType().Name);
		}
		return shellKnownFolder;
	}

	public static IReadOnlyList<ShellKnownFolder> GetAllFolders()
	{
		List<ShellKnownFolder> list = new List<ShellKnownFolder>();
		IntPtr folders = IntPtr.Zero;
		try
		{
			new KnownFolderManager().GetFolderIds(out folders, out var count);
			if (count != 0 && folders != IntPtr.Zero)
			{
				for (int i = 0; i < count; i++)
				{
					ShellKnownFolder shellKnownFolder = FromKnownFolderIdInternal((Guid)Marshal.PtrToStructure(new IntPtr(folders.ToInt64() + Marshal.SizeOf(typeof(Guid)) * i), typeof(Guid)));
					if (shellKnownFolder != null)
					{
						list.Add(shellKnownFolder);
					}
				}
			}
		}
		finally
		{
			if (folders != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(folders);
			}
		}
		return list;
	}

	internal static IKnownFolder FromPIDL(PIDL pidl)
	{
		if (HRESULT.Failed(((IKnownFolderManager)new KnownFolderManager()).FindFolderFromIDList((IntPtr)pidl, out IKnownFolder knownFolder)))
		{
			return null;
		}
		return knownFolder;
	}

	internal static ShellKnownFolder FromKnownFolderIdInternal(Guid knownFolderId)
	{
		if (HRESULT.Failed(((IKnownFolderManager)new KnownFolderManager()).GetFolder(knownFolderId, out IKnownFolder knownFolder)))
		{
			return null;
		}
		return CreateKnownFolder(knownFolder);
	}

	private static ShellKnownFolder CreateKnownFolder(IKnownFolder knownFolderInterface)
	{
		Guid interfaceGuid = new Guid("7E9FB0D3-919F-4307-AB2E-9B1860310C93");
		if (HRESULT.Failed(knownFolderInterface.GetShellItem(0, ref interfaceGuid, out var shellItem)))
		{
			return null;
		}
		return new ShellKnownFolder(new ShellItem(shellItem), knownFolderInterface);
	}
}
