namespace SunEyeVision.CodeBuild;

public interface ISolutionFolder : ISolutionItem
{
	string Name { get; set; }

	IMutableModelCollection<ISolutionItem> Items { get; }

	ISolutionFolder CreateFolder(string name);
}
