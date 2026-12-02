using System;
using System.Globalization;

namespace SunEyeVision.Framework.Container.Builder;

public class NamedTypeBuildKey
{
	private readonly int _hash;

	public Type Type { get; }

	public string Name { get; }

	public NamedTypeBuildKey(Type type, string name)
	{
		Type = type;
		Name = ((!string.IsNullOrEmpty(name)) ? name : null);
		_hash = (Type?.GetHashCode() ?? 37) ^ (Name?.GetHashCode() ?? 17);
	}

	public NamedTypeBuildKey(Type type)
		: this(type, null)
	{
	}

	public static NamedTypeBuildKey Make<T>()
	{
		return new NamedTypeBuildKey(typeof(T));
	}

	public static NamedTypeBuildKey Make<T>(string name)
	{
		return new NamedTypeBuildKey(typeof(T), name);
	}

	public override bool Equals(object obj)
	{
		if (obj is NamedTypeBuildKey namedTypeBuildKey && Type == namedTypeBuildKey.Type)
		{
			return Name == namedTypeBuildKey.Name;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _hash;
	}

	public static bool operator ==(NamedTypeBuildKey left, NamedTypeBuildKey right)
	{
		if (left?._hash == right?._hash)
		{
			return left?.Type == right?.Type;
		}
		return false;
	}

	public static bool operator !=(NamedTypeBuildKey left, NamedTypeBuildKey right)
	{
		return !(left == right);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Build Key[{0}, {1}]", new object[2]
		{
			Type,
			Name ?? "null"
		});
	}
}
public class NamedTypeBuildKey<T> : NamedTypeBuildKey
{
	public NamedTypeBuildKey()
		: base(typeof(T), null)
	{
	}

	public NamedTypeBuildKey(string name)
		: base(typeof(T), name)
	{
	}
}
