namespace SunEyeVision.SourceCommon.GateWay.BaseXml;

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
