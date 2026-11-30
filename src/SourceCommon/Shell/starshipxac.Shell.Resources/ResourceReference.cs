using System;

namespace SunEyeVision.SourceCommon.Shell.Shell.Resources;

public abstract class ResourceReference : IEquatable<ResourceReference>
{
	public string LibraryPath { get; private set; }

	public int ResourceId { get; private set; }

	public string ReferencePath { get; private set; }

	protected ResourceReference(string libraryName, int resourceId)
	{
		LibraryPath = libraryName;
		ResourceId = resourceId;
		ReferencePath = GetReferencePathInternal();
	}

	protected ResourceReference(string referencePath)
	{
		ReferencePath = referencePath;
		ParseReferencePathInternal();
	}

	private string GetReferencePathInternal()
	{
		return GetReferencePath();
	}

	private void ParseReferencePathInternal()
	{
		ParseReferencePath(out var libraryPath, out var resourceId);
		LibraryPath = libraryPath;
		ResourceId = resourceId;
	}

	protected abstract string GetReferencePath();

	protected abstract void ParseReferencePath(out string libraryPath, out int resourceId);

	public static bool operator ==(ResourceReference left, ResourceReference right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(ResourceReference left, ResourceReference right)
	{
		return !object.Equals(left, right);
	}

	public bool Equals(ResourceReference other)
	{
		if ((object)other == null)
		{
			return false;
		}
		if ((object)this == other)
		{
			return true;
		}
		if (LibraryPath.Equals(other.LibraryPath, StringComparison.InvariantCultureIgnoreCase))
		{
			return ResourceId.Equals(other.ResourceId);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as ResourceReference);
	}

	public override int GetHashCode()
	{
		return ReferencePath.GetHashCode();
	}

	public override string ToString()
	{
		return $"{{ReferencePath: {ReferencePath}}}";
	}
}
