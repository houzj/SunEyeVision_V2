namespace SunEyeVision.CodeBuild;

public sealed class UnknownProjectItem : ProjectItem
{
	internal UnknownProjectItem(IProject project, string itemType, string include)
		: this(project, itemType, include, treatIncludeAsLiteral: false)
	{
	}

	internal UnknownProjectItem(IProject project, string itemType, string include, bool treatIncludeAsLiteral)
		: base(project, new ItemType(itemType), include, treatIncludeAsLiteral)
	{
	}
}
