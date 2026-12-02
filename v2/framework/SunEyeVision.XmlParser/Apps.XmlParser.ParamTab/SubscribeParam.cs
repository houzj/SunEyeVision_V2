using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class SubscribeParam : ISubParam
{
	public string Type { get; set; }

	public string CurValue { get; set; }

	public string ParamName { get; set; }
}
