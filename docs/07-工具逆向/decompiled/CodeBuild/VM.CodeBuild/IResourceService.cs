using System;
using System.Resources;

namespace VM.CodeBuild;

public interface IResourceService
{
	string Language { get; set; }

	event EventHandler LanguageChanged;

	string GetString(string name);

	void RegisterNeutralStrings(ResourceManager stringManager);

	void RegisterNeutralImages(ResourceManager imageManager);
}
