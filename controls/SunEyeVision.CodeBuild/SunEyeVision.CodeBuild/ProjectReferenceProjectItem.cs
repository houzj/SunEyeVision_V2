namespace SunEyeVision.CodeBuild;

public class ProjectReferenceProjectItem : ReferenceProjectItem
{
	internal ProjectReferenceProjectItem(IProject project, IProjectItemBackendStore buildItem)
		: base(project, buildItem)
	{
		DefaultCopyLocalValue = true;
	}
}
