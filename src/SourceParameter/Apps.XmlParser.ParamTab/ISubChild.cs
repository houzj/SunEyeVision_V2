namespace SunEyeVision.SourceParameter.ParamTab;

public interface ISubChild : ISubInfoCollection
{
	NameValueItem GetChildByName(string name);
}
