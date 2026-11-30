using System;
using System.IO;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.Shell.Shell.Internal;
using SunEyeVision.SourceCommon.Shell.Shell.Interop.KnownFolder;
using SunEyeVision.SourceCommon.Shell.Shell.Resources;

namespace SunEyeVision.SourceCommon.Shell.Shell;

public sealed class ShellKnownFolder : ShellFolder
{
	internal IKnownFolder KnownFolderInterface { get; private set; }

	internal FolderProperties KnownFolderProperties { get; private set; }

	public override string Path => KnownFolderProperties.Path;

	public override bool PathExists => KnownFolderProperties.PathExists;

	public KnownFolderCategories Category => KnownFolderProperties.Category;

	public string CanonicalName => KnownFolderProperties.CanonicalName;

	public string Description => KnownFolderProperties.Description;

	public Guid ParentId => KnownFolderProperties.ParentId;

	public string RelativePath => KnownFolderProperties.RelativePath;

	public string ToolTip => KnownFolderProperties.ToolTip;

	public StringReference ToolTipReference => KnownFolderProperties.ToolTipResource;

	public string LocalizedName => KnownFolderProperties.LocalizedName;

	public string Security => KnownFolderProperties.Security;

	public FileAttributes Attributes => KnownFolderProperties.FileAttributes;

	public FolderDefinitionFlags FolderDefinitionFlag => KnownFolderProperties.FolderDefinitionFlags;

	internal Guid FolderTypeId => KnownFolderProperties.FolderTypeId;

	public string FolderType => KnownFolderProperties.FolderType;

	internal Guid FolderId => KnownFolderProperties.FolderId;

	public RedirectionCapability Redirection => KnownFolderProperties.Redirection;

	internal ShellKnownFolder(ShellItem shellItem, IKnownFolder knownFolderInterface)
		: base(shellItem)
	{
		KnownFolderInterface = knownFolderInterface;
		KnownFolderProperties = new FolderProperties(knownFolderInterface);
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			Marshal.ReleaseComObject(KnownFolderInterface);
		}
		finally
		{
			base.Dispose(disposing);
		}
	}
}
