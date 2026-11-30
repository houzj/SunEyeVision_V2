namespace SunEyeVision.SourceCommon.GateWay.BaseXml;

public class Property : IdNameNode
{
	public string value;

	public Property()
	{
	}

	public Property(string id)
		: base(id)
	{
	}

	public Property(string id, string name)
		: base(id, name)
	{
	}

	public Property(string id, string name, string value)
		: base(id, name)
	{
		this.value = value;
	}

	public override object Clone()
	{
		Property property = new Property();
		property.id = id;
		property.name = name;
		property.value = value;
		return property;
	}
}
