namespace SunEyeVision.GateWay.Interface;

public interface INameValueRoot : IItemsRoot
{
	object GetValue(string name);

	bool SetValue(string name, object value);
}
