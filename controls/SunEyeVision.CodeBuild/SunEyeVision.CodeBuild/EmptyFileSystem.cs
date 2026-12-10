using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SunEyeVision.CodeBuild;

internal sealed class EmptyFileSystem : IFileSystem, IReadOnlyFileSystem
{
	bool IReadOnlyFileSystem.FileExists(FileName path)
	{
		return false;
	}

	bool IReadOnlyFileSystem.DirectoryExists(DirectoryName path)
	{
		return false;
	}

	Stream IReadOnlyFileSystem.OpenRead(FileName fileName)
	{
		throw new FileNotFoundException();
	}

	TextReader IReadOnlyFileSystem.OpenText(FileName fileName)
	{
		throw new FileNotFoundException();
	}

	IEnumerable<FileName> IReadOnlyFileSystem.GetFiles(DirectoryName directory, string searchPattern, DirectorySearchOptions searchOptions)
	{
		return Enumerable.Empty<FileName>();
	}
}
