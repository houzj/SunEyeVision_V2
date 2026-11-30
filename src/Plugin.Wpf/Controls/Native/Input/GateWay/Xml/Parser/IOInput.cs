namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class IOInput : NameValueItem
{
	private bool _curValue;

	private string _curname;

	public bool CurValue
	{
		get
		{
			return _curValue;
		}
		set
		{
			SetProperty(ref _curValue, value, "CurValue");
		}
	}

	public string CurName
	{
		get
		{
			return _curname;
		}
		set
		{
			SetProperty(ref _curname, value, "CurName");
		}
	}
}
