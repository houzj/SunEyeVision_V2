using System;
using System.Collections.Generic;

namespace VM.CodeBuild;

public interface ISolution : ISolutionFolder, ISolutionItem, IConfigurable, IDisposable
{
	FileName FileName { get; }

	DirectoryName Directory { get; }

	IModelCollection<IProject> Projects { get; }

	IEnumerable<ISolutionItem> AllItems { get; }

	IMutableModelCollection<SolutionSection> GlobalSections { get; }

	void Save();
}
