using System;
using System.Text;

namespace SunEyeVision.CodeBuild;

[Serializable]
public sealed class DomAssemblyName : IEquatable<DomAssemblyName>
{
	private readonly string fullAssemblyName;

	private readonly string shortName;

	private readonly string culture;

	private readonly string publicKeyToken;

	private readonly Version version;

	public string ShortName => shortName;

	public Version Version => version;

	public string Culture => culture;

	public string PublicKeyToken => publicKeyToken;

	public DomAssemblyName(string fullAssemblyName)
	{
		this.fullAssemblyName = fullAssemblyName;
		string[] array = fullAssemblyName.Split(',');
		shortName = array[0];
		for (int i = 1; i < array.Length; i++)
		{
			string text = array[i].Trim();
			int num = text.IndexOf('=');
			if (num > 0)
			{
				switch (text.Substring(0, num))
				{
				case "Version":
					Version.TryParse(text.Substring(num + 1), out version);
					break;
				case "Culture":
					culture = text.Substring(num + 1);
					break;
				case "PublicKeyToken":
					publicKeyToken = text.Substring(num + 1);
					break;
				}
			}
		}
	}

	public DomAssemblyName(string shortName, Version version, string publicKeyToken, string culture)
	{
		this.shortName = shortName;
		this.version = version;
		this.publicKeyToken = publicKeyToken;
		this.culture = culture;
		StringBuilder stringBuilder = new StringBuilder(shortName);
		if (version != null)
		{
			stringBuilder.Append(", Version=");
			stringBuilder.Append(version.ToString());
		}
		stringBuilder.Append(", Culture=");
		stringBuilder.Append(string.IsNullOrEmpty(culture) ? "neutral" : culture);
		stringBuilder.Append(", PublicKeyToken=");
		stringBuilder.Append(publicKeyToken ?? "null");
		fullAssemblyName = stringBuilder.ToString();
	}

	public override string ToString()
	{
		return fullAssemblyName;
	}

	public override int GetHashCode()
	{
		return fullAssemblyName.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as DomAssemblyName);
	}

	public bool Equals(DomAssemblyName other)
	{
		if (other != null)
		{
			return fullAssemblyName == other.fullAssemblyName;
		}
		return false;
	}
}
