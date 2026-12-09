using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SunEyeVision.CodeBuild;

public class ReadOnlyChrootFileSystem : IReadOnlyFileSystem
{
	private readonly IReadOnlyFileSystem fileSystem;

	private readonly DirectoryName basePath;

	public ReadOnlyChrootFileSystem(IReadOnlyFileSystem fileSystem, DirectoryName basePath)
	{
		if (fileSystem == null)
		{
			throw new ArgumentNullException("fileSystem");
		}
		if (basePath == null)
		{
			throw new ArgumentNullException("basePath");
		}
		this.fileSystem = fileSystem;
		this.basePath = basePath;
	}

	public bool FileExists(FileName path)
	{
		return fileSystem.FileExists(basePath.Combine(path));
	}

	public bool DirectoryExists(DirectoryName path)
	{
		return fileSystem.DirectoryExists(basePath.Combine(path));
	}

	public Stream OpenRead(FileName fileName)
	{
		return fileSystem.OpenRead(basePath.Combine(fileName));
	}

	public TextReader OpenText(FileName fileName)
	{
		return fileSystem.OpenText(basePath.Combine(fileName));
	}

	public IEnumerable<FileName> GetFiles(DirectoryName directory, string searchPattern, DirectorySearchOptions searchOptions)
	{
		return from file in fileSystem.GetFiles(basePath.Combine(directory), searchPattern, searchOptions)
			select basePath.GetRelativePath(file);
	}
}
