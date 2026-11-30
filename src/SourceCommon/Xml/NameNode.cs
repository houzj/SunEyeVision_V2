namespace SunEyeVision.SourceCommon.Xml;

public class NameNode : BaseNode, IName
{
	public string name;

	string IName.Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}
}
