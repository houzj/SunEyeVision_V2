namespace VM.CodeBuild;

public interface IProjectBinding
{
	IProject CreateProject(ProjectCreateInformation info);
}
