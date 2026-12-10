using System;
using System.IO;

namespace SunEyeVision.CodeBuild;

public abstract class PathName
{
	protected readonly string normalizedPath;

	protected PathName(string path)
	{
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		if (path.Length == 0)
		{
			throw new ArgumentException("The empty string is not a valid path");
		}
		normalizedPath = FileUtility.NormalizePath(path);
	}

	public static implicit operator string(PathName path)
	{
		return path?.normalizedPath;
	}

	public override string ToString()
	{
		return normalizedPath;
	}

	public DirectoryName GetParentDirectory()
	{
		if (normalizedPath.Length < 2 || normalizedPath[1] != ':')
		{
			return DirectoryName.Create(Path.Combine(normalizedPath, ".."));
		}
		return DirectoryName.Create(Path.GetDirectoryName(normalizedPath));
	}
}
