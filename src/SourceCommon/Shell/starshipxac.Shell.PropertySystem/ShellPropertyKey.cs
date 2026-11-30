using System;
using SunEyeVision.SourceCommon.HikCostomDialog;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem;

public class ShellPropertyKey : IEquatable<ShellPropertyKey>
{
	private string canonicalName;

	internal PROPERTYKEY PropertyKeyNative;

	public string Name
	{
		get
		{
			if (canonicalName == null)
			{
				PropertySystemNativeMethods.PSGetNameFromPropertyKey(ref PropertyKeyNative, out canonicalName);
				if (canonicalName == null)
				{
					canonicalName = string.Empty;
				}
			}
			return canonicalName;
		}
	}

	public Guid FormatId => PropertyKeyNative.fmtid;

	public uint PropertyId => PropertyKeyNative.pid;

	public ShellPropertyKey(string formatId, uint propId)
		: this(new Guid(formatId), propId)
	{
	}

	public ShellPropertyKey(Guid formatId, uint propId)
	{
		PropertyKeyNative = new PROPERTYKEY(formatId, propId);
		canonicalName = null;
	}

	internal ShellPropertyKey(PROPERTYKEY propertyKey)
	{
		PropertyKeyNative = propertyKey;
		canonicalName = null;
	}

	internal ShellPropertyKey(PROPERTYKEY propertyKeyNative, string canonicalName)
	{
		PropertyKeyNative = propertyKeyNative;
		this.canonicalName = canonicalName;
	}

	public static ShellPropertyKey FromCanonicalName(string canonicalName)
	{
		HRESULT hRESULT = PropertySystemNativeMethods.PSGetPropertyKeyFromName(canonicalName, out var propkey);
		if (HRESULT.Failed(hRESULT))
		{
			throw new ArgumentException(ErrorMessages.ShellInvalidCanonicalName, ShellException.FromHRESULT(hRESULT));
		}
		return new ShellPropertyKey(propkey, canonicalName);
	}

	public static bool operator ==(ShellPropertyKey left, ShellPropertyKey right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(ShellPropertyKey left, ShellPropertyKey right)
	{
		return !object.Equals(left, right);
	}

	public bool Equals(ShellPropertyKey other)
	{
		if ((object)other == null)
		{
			return false;
		}
		if ((object)this == other)
		{
			return true;
		}
		return PropertyKeyNative == other.PropertyKeyNative;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (this == obj)
		{
			return true;
		}
		if (GetType() != obj.GetType())
		{
			return false;
		}
		return Equals((ShellPropertyKey)obj);
	}

	public override int GetHashCode()
	{
		return FormatId.GetHashCode() ^ PropertyId.GetHashCode();
	}

	public override string ToString()
	{
		return $"{{Name: {Name}, FormatId: {FormatId}, PropertyId: {PropertyId}}}";
	}
}
