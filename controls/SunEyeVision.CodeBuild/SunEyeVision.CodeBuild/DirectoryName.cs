using System;
using System.IO;

namespace SunEyeVision.CodeBuild;

public sealed class DirectoryName : PathName
{
	public DirectoryName(string path)
		: base(path)
	{
	}

	public static DirectoryName Create(string DirectoryName)
	{
		if (string.IsNullOrEmpty(DirectoryName))
		{
			return null;
		}
		return new DirectoryName(DirectoryName);
	}

	public DirectoryName Combine(DirectoryName relativePath)
	{
		if (relativePath == null)
		{
			return null;
		}
		return Create(Path.Combine(normalizedPath, relativePath));
	}

	public FileName Combine(FileName relativePath)
	{
		if (relativePath == null)
		{
			return null;
		}
		return FileName.Create(Path.Combine(normalizedPath, relativePath));
	}

	public FileName CombineFile(string relativeFileName)
	{
		if (relativeFileName == null)
		{
			return null;
		}
		return FileName.Create(Path.Combine(normalizedPath, relativeFileName));
	}

	public DirectoryName CombineDirectory(string relativeDirectoryName)
	{
		if (relativeDirectoryName == null)
		{
			return null;
		}
		return Create(Path.Combine(normalizedPath, relativeDirectoryName));
	}

	public FileName GetRelativePath(FileName path)
	{
		if (path == null)
		{
			return null;
		}
		return FileName.Create(FileUtility.GetRelativePath(normalizedPath, path));
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as DirectoryName);
	}

	public bool Equals(DirectoryName other)
	{
		if (other != null)
		{
			return string.Equals(normalizedPath, other.normalizedPath, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return StringComparer.OrdinalIgnoreCase.GetHashCode(normalizedPath);
	}

	public static bool operator ==(DirectoryName left, DirectoryName right)
	{
		if ((object)left == right)
		{
			return true;
		}
		if ((object)left == null || (object)right == null)
		{
			return false;
		}
		return left.Equals(right);
	}

	public static bool operator !=(DirectoryName left, DirectoryName right)
	{
		return !(left == right);
	}
}
