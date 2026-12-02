namespace SunEyeVision.XmlParser.Expression;

internal interface IStackObject
{
	string Symbol { get; set; }

	StackObjectType Type { get; set; }
}
