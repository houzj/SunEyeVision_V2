using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceParameter.ParamTab;

public class SubscribeParam : ISubParam
{
	public string Type { get; set; }

	public string CurValue { get; set; }

	public string ParamName { get; set; }
}
