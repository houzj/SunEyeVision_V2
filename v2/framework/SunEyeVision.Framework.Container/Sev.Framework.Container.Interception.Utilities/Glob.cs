using System.Text;
using System.Text.RegularExpressions;

namespace SunEyeVision.Framework.Container.Interception.Utilities;

public class Glob
{
	private readonly Regex pattern;

	public Glob(string pattern)
		: this(pattern, caseSensitive: true)
	{
	}

	public Glob(string pattern, bool caseSensitive)
	{
		this.pattern = GlobPatternToRegex(pattern, caseSensitive);
	}

	public bool IsMatch(string s)
	{
		return pattern.IsMatch(s);
	}

	private static Regex GlobPatternToRegex(string pattern, bool caseSensitive)
	{
		StringBuilder stringBuilder = new StringBuilder(pattern);
		string[] array = new string[9] { "\\", ".", "$", "^", "{", "(", "|", ")", "+" };
		foreach (string text in array)
		{
			stringBuilder.Replace(text, "\\" + text);
		}
		stringBuilder.Replace("*", ".*");
		stringBuilder.Replace("?", ".");
		stringBuilder.Insert(0, "^");
		stringBuilder.Append("$");
		RegexOptions options = ((!caseSensitive) ? RegexOptions.IgnoreCase : RegexOptions.None);
		return new Regex(stringBuilder.ToString(), options);
	}
}
