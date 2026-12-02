using System;

namespace SunEyeVision.Framework.Container.Resolution;

public struct NamedType
{
	public Type Type;

	public string Name;

	public override int GetHashCode()
	{
		return GetHashCode(Type, Name);
	}

	public static int GetHashCode(Type type, string name)
	{
		return ((type?.GetHashCode() ?? 0) + 37) ^ ((name?.GetHashCode() ?? 0) + 17);
	}

	public static int GetHashCode(int typeHash, int nameHash)
	{
		return (typeHash + 37) ^ (nameHash + 17);
	}

	public override bool Equals(object obj)
	{
		if (obj is NamedType namedType && Type == namedType.Type && Name == namedType.Name)
		{
			return true;
		}
		return false;
	}

	public static bool operator ==(NamedType obj1, NamedType obj2)
	{
		if (obj1.Type == obj2.Type)
		{
			return obj1.Name == obj2.Name;
		}
		return false;
	}

	public static bool operator !=(NamedType obj1, NamedType obj2)
	{
		if (!(obj1.Type != obj2.Type))
		{
			return obj1.Name != obj2.Name;
		}
		return true;
	}

	public override string ToString()
	{
		return $"Type: {Type?.Name},  Name: {Name}";
	}
}
