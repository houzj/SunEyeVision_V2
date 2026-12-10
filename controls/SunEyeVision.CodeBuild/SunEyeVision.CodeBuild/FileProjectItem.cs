using System.ComponentModel;

namespace SunEyeVision.CodeBuild;

public class FileProjectItem : ProjectItem
{
	[Browsable(false)]
	public bool IsLink
	{
		get
		{
			if (!HasMetadata("Link"))
			{
				return !FileUtility.IsBaseDirectory(Project.Directory, FileName);
			}
			return true;
		}
	}

	public FileProjectItem(IProject project, ItemType itemType, string include)
		: base(project, itemType, include)
	{
	}

	public FileProjectItem(IProject project, ItemType itemType)
		: base(project, itemType)
	{
	}

	internal FileProjectItem(IProject project, IProjectItemBackendStore buildItem)
		: base(project, buildItem)
	{
	}
}
