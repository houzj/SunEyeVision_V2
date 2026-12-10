using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

public interface IProject : ISolutionItem
{
	object SyncRoot { get; }

	IMutableModelCollection<ProjectItem> Items { get; }

	FileName FileName { get; set; }

	string Name { get; set; }

	SolutionFormatVersion MinimumSolutionVersion { get; }

	DirectoryName Directory { get; }

	bool IsReadOnly { get; }

	FileName OutputAssemblyFullPath { get; }

	string Language { get; }

	IMutableModelCollection<SolutionSection> ProjectSections { get; }

	ConfigurationMapping ConfigurationMapping { get; }

	IEnumerable<ProjectItem> GetItemsOfType(ItemType type);

	ItemType GetDefaultItemType(string fileName);

	void Save();

	bool IsFileInProject(FileName fileName);

	FileProjectItem FindFile(FileName fileName);

	void ProjectCreationComplete();
}
