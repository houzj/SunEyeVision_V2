using SunEyeVision.Data;

namespace SunEyeVision.XmlParser.ParamTab;

public class BasePointF : PointF
{
	public string EditCommandName;

	public object EditCommand;

	public string EditCommandNameA => Name + ".ConfigCommandA";

	public object EditCommandA => Operation.GetPropertyValueByName(EditCommandNameA);

	public override int GetParamUnit()
	{
		OnPropertyChanged("EditCommandA");
		return base.GetParamUnit();
	}
}
