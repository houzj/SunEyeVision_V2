using System;
using System.IO;

namespace SunEyeVision.CodeBuild;

public sealed class FileName : PathName, IEquatable<FileName>
{
	public bool IsRelative => !Path.IsPathRooted(normalizedPath);

	public FileName(string path)
		: base(path)
	{
	}

	public static FileName Create(string fileName)
	{
		if (string.IsNullOrEmpty(fileName))
		{
			return null;
		}
		return new FileName(fileName);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as FileName);
	}

	public bool Equals(FileName other)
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

	public static bool operator ==(FileName left, FileName right)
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

	public static bool operator !=(FileName left, FileName right)
	{
		return !(left == right);
	}

	public string GetFileNameWithoutExtension()
	{
		return Path.GetFileNameWithoutExtension(normalizedPath);
	}
}
