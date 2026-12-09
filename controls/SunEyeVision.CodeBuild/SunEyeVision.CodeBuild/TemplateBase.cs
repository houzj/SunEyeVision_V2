namespace SunEyeVision.CodeBuild;

public abstract class TemplateBase
{
	public abstract string Name { get; }

	public abstract string DisplayName { get; }

	public abstract string Description { get; }

	public abstract IImage Icon { get; }
}
