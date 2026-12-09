namespace SunEyeVision.CodeBuild;

public sealed class DefaultProjectBehavior : ProjectBehavior
{
	public DefaultProjectBehavior(AbstractProject project)
		: base(project)
	{
	}

	public override ItemType GetDefaultItemType(string fileName)
	{
		return ItemType.None;
	}

	public override ProjectItem CreateProjectItem(IProjectItemBackendStore item)
	{
		return null;
	}
}
