using System;
using System.IO;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.Interop.KnownFolder;
using SunEyeVision.SourceCommon.Shell.Shell.Media.Imaging;
using SunEyeVision.SourceCommon.Shell.Shell.Resources;

namespace SunEyeVision.SourceCommon.Shell.Shell.Internal;

internal class FolderProperties
{
	public string ParsingName { get; private set; }

	public string CanonicalName { get; private set; }

	public KnownFolderCategories Category { get; private set; }

	public string Description { get; private set; }

	public Guid ParentId { get; private set; }

	public string RelativePath { get; private set; }

	public StringReference ToolTipResource { get; private set; }

	public string ToolTip { get; private set; }

	public StringReference LocalizedNameResource { get; private set; }

	public string LocalizedName { get; private set; }

	public IconReference IconResource { get; private set; }

	public ShellIcon Icon { get; private set; }

	public FolderDefinitionFlags FolderDefinitionFlags { get; private set; }

	public FileAttributes FileAttributes { get; private set; }

	public Guid FolderTypeId { get; private set; }

	public string FolderType { get; private set; }

	public Guid FolderId { get; private set; }

	public string Path { get; private set; }

	public bool PathExists { get; private set; }

	public RedirectionCapability Redirection { get; private set; }

	public string Security { get; private set; }

	internal FolderProperties(IKnownFolder knownFolderInterface)
	{
		Initialize(knownFolderInterface);
	}

	private void ObjectInvariant()
	{
	}

	private void Initialize(IKnownFolder knownFolderInterface)
	{
		knownFolderInterface.GetFolderDefinition(out var definition);
		try
		{
			ParsingName = PtrToString(definition.pszParsingName);
			CanonicalName = PtrToString(definition.pszName);
			Category = (KnownFolderCategories)definition.category;
			Description = PtrToString(definition.pszDescription);
			ParentId = definition.fidParent;
			RelativePath = PtrToString(definition.pszRelativePath);
			InitializeResourceProperties(definition);
			FolderDefinitionFlags = (FolderDefinitionFlags)definition.kfdFlags;
			FileAttributes = (FileAttributes)definition.dwAttributes;
			FolderTypeId = definition.ftidType;
			FolderType = string.Empty;
			FolderId = knownFolderInterface.GetId();
			InitializePath(knownFolderInterface);
			Redirection = (RedirectionCapability)knownFolderInterface.GetRedirectionCapabilities();
			Security = PtrToString(definition.pszSecurity);
		}
		finally
		{
			ShellNativeMethods.FreeKnownFolderDefinitionFields(ref definition);
		}
	}

	private void InitializeResourceProperties(KNOWNFOLDER_DEFINITION knownFolderDefinition)
	{
		if (knownFolderDefinition.pszTooltip != IntPtr.Zero)
		{
			ToolTipResource = new StringReference(PtrToString(knownFolderDefinition.pszTooltip));
			ToolTip = ToolTipResource.LoadString();
		}
		else
		{
			ToolTipResource = null;
			ToolTip = string.Empty;
		}
		if (knownFolderDefinition.pszLocalizedName != IntPtr.Zero)
		{
			LocalizedNameResource = new StringReference(PtrToString(knownFolderDefinition.pszLocalizedName));
			LocalizedName = LocalizedNameResource.LoadString();
		}
		else
		{
			LocalizedNameResource = null;
			LocalizedName = string.Empty;
		}
		if (knownFolderDefinition.pszIcon != IntPtr.Zero)
		{
			IconResource = new IconReference(PtrToString(knownFolderDefinition.pszIcon));
			Icon = IconResource.LoadIcon();
		}
		else
		{
			IconResource = null;
			Icon = null;
		}
	}

	private void InitializePath(IKnownFolder knownFolderInterface)
	{
		Path = string.Empty;
		if (Category == KnownFolderCategories.Virtual)
		{
			PathExists = false;
			return;
		}
		try
		{
			Path = knownFolderInterface.GetPath(0);
			PathExists = true;
		}
		catch (FileNotFoundException)
		{
			PathExists = false;
		}
		catch (DirectoryNotFoundException)
		{
			PathExists = false;
		}
	}

	private static string PtrToString(IntPtr ptr)
	{
		return Marshal.PtrToStringUni(ptr) ?? string.Empty;
	}
}
