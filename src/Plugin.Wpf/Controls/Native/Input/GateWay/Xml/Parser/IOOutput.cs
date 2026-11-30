using System.Xml.Serialization;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class IOOutput : NameValueItem
{
	public int Port;

	[XmlElement]
	public Enumeration ActiveLevel;

	[XmlElement]
	public Integer Duration;

	public int PortA
	{
		get
		{
			return Port;
		}
		set
		{
			SetProperty(ref Port, value, "PortA");
		}
	}

	public Enumeration ActiveLevelA
	{
		get
		{
			return ActiveLevel;
		}
		set
		{
			SetProperty(ref ActiveLevel, value, "ActiveLevelA");
		}
	}

	public Integer DurationA
	{
		get
		{
			return Duration;
		}
		set
		{
			SetProperty(ref Duration, Duration, "DurationA");
		}
	}
}
