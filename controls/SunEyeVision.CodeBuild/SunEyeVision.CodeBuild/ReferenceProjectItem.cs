using System.ComponentModel;

namespace SunEyeVision.CodeBuild;

public class ReferenceProjectItem : ProjectItem
{
	internal const string CopyLocalMetadataName = "Private";

	private bool? defaultCopyLocalValue;

	private FileName fullPath;

	[Browsable(false)]
	public bool? DefaultCopyLocalValue
	{
		get
		{
			return defaultCopyLocalValue;
		}
		set
		{
			defaultCopyLocalValue = value;
		}
	}

	[ReadOnly(true)]
	[Browsable(true)]
	public override FileName FileName
	{
		get
		{
			if (fullPath != null)
			{
				return fullPath;
			}
			return null;
		}
		set
		{
			fullPath = value;
		}
	}

	public ReferenceProjectItem(IProject project, string include)
		: base(project, ItemType.Reference, include)
	{
	}

	internal ReferenceProjectItem(IProject project, IProjectItemBackendStore buildItem)
		: base(project, buildItem)
	{
	}
}
