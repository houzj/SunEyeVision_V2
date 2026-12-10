namespace SunEyeVision.CodeBuild;

public static class ProjectBehaviorService
{
	private const string AddInPath = "/SharpDevelop/Workbench/ProjectBehaviors";

	public static ProjectBehavior LoadBehaviorsForProject(IProject project, ProjectBehavior defaultBehavior)
	{
		ConvertToPortableLibraryProjectBehavior convertToPortableLibraryProjectBehavior = new ConvertToPortableLibraryProjectBehavior();
		XamlBehavior xamlBehavior = new XamlBehavior();
		CSharpProjectBehavior cSharpProjectBehavior = new CSharpProjectBehavior(project as CSharpProject);
		DotNetStartBehavior next = new DotNetStartBehavior(project as CSharpProject);
		cSharpProjectBehavior.SetNext(next);
		xamlBehavior.SetNext(cSharpProjectBehavior);
		convertToPortableLibraryProjectBehavior.SetNext(xamlBehavior);
		return convertToPortableLibraryProjectBehavior;
	}
}
