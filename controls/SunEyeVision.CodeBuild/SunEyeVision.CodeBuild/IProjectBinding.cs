namespace SunEyeVision.CodeBuild;

public interface IProjectBinding
{
	IProject CreateProject(ProjectCreateInformation info);
}
