namespace SunEyeVision.CodeBuild;

public class StringDoozer : IDoozer
{
	public bool HandleConditions => false;

	public object BuildItem(BuildItemArgs args)
	{
		return StringParser.Parse(args.Codon.Properties["text"]);
	}
}
