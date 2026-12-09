namespace SunEyeVision.CodeBuild;

public sealed class ImportProjectItem : ProjectItem
{
	public ImportProjectItem(IProject project, string include)
		: base(project, ItemType.Import, include)
	{
	}

	internal ImportProjectItem(IProject project, IProjectItemBackendStore buildItem)
		: base(project, buildItem)
	{
	}
}
