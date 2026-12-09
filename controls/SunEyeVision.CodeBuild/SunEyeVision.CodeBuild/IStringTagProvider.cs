namespace SunEyeVision.CodeBuild;

public interface IStringTagProvider
{
	string ProvideString(string tag, StringTagPair[] customTags);
}
