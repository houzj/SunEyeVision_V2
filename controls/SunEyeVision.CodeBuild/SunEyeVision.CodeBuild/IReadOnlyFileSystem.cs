using System.Collections.Generic;
using System.IO;

namespace SunEyeVision.CodeBuild;

public interface IReadOnlyFileSystem
{
	bool FileExists(FileName path);

	bool DirectoryExists(DirectoryName path);

	Stream OpenRead(FileName fileName);

	TextReader OpenText(FileName fileName);

	IEnumerable<FileName> GetFiles(DirectoryName directory, string searchPattern = "*", DirectorySearchOptions searchOptions = DirectorySearchOptions.None);
}
