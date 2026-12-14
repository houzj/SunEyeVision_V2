namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>原厂 BooleanInt（反编译同目录，22 行）。逐行照搬。</summary>
public class BooleanInt : Boolean
{
	public override string DisplayType => "Boolean";

	public override string Value
	{
		get
		{
			if (!CurValueA)
			{
				return "0";
			}
			return "1";
		}
		set
		{
			CurValueA = !string.IsNullOrEmpty(value) && value == "1";
		}
	}
}
