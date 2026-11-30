namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class Expand : NameValueItem
{
	public bool CurValue;

	public bool CurValueA
	{
		get
		{
			return CurValue;
		}
		set
		{
			CurValue = value;
			OnPropertyChanged("CurValueA");
		}
	}

	public override string Value
	{
		get
		{
			return CurValueA.ToString();
		}
		set
		{
			CurValueA = bool.Parse(value);
		}
	}
}
