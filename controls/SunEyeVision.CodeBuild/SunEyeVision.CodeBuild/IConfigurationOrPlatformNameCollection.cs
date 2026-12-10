using System.Collections;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

public interface IConfigurationOrPlatformNameCollection : IModelCollection<string>, IReadOnlyCollection<string>, IEnumerable<string>, IEnumerable
{
	string ValidateName(string name);

	void Add(string newName, string copyFrom = null);

	void Remove(string name);

	void Rename(string oldName, string newName);
}
