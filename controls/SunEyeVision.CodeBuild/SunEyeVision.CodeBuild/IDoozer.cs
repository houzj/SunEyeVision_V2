namespace SunEyeVision.CodeBuild;

public interface IDoozer
{
	bool HandleConditions { get; }

	object BuildItem(BuildItemArgs args);
}
