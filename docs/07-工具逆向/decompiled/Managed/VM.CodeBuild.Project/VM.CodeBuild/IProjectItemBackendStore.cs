using System.Collections.Generic;

namespace VM.CodeBuild;

public interface IProjectItemBackendStore
{
	string EvaluatedInclude { get; set; }

	ItemType ItemType { get; set; }

	IEnumerable<string> MetadataNames { get; }

	string GetMetadata(string name);

	bool HasMetadata(string name);

	void RemoveMetadata(string name);

	void SetEvaluatedMetadata(string name, string value);

	void SetMetadata(string name, string value);
}
