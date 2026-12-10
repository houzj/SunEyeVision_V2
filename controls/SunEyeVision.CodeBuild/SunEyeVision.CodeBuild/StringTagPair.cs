using System;

namespace SunEyeVision.CodeBuild;

public struct StringTagPair
{
	private readonly string tag;

	private readonly string value;

	public string Tag => tag;

	public string Value => value;

	public StringTagPair(string tag, string value)
	{
		if (tag == null)
		{
			throw new ArgumentNullException("tag");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		this.tag = tag;
		this.value = value;
	}
}
