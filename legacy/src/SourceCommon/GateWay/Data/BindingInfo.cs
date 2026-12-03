namespace SunEyeVision.SourceCommon.GateWay.Data;

public class BindingInfo
{
	public object Tag;

	public object BingSourse { get; set; }

	public string PropertyName { get; set; }

	public BindingInfo(object bingSourse, string propertyName)
	{
		BingSourse = bingSourse;
		PropertyName = propertyName;
	}
}
