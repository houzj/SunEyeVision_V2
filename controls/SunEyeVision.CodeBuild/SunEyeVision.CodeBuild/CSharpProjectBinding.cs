namespace SunEyeVision.CodeBuild;

public class CSharpProjectBinding : IProjectBinding
{
	public const string LanguageName = "C#";

	public IProject CreateProject(ProjectCreateInformation info)
	{
		return new CSharpProject(info);
	}
}
