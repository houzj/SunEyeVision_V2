using System.Xml.Serialization;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class LightChannel : NameValueItem
{
	public int ChannelPort;

	[XmlElement]
	public Integer ChannelBrightness;

	[XmlElement]
	public Enumeration ChannelStatus;

	[XmlElement]
	public Enumeration ChannelEdgeType;

	[XmlElement]
	public Integer ChannelDuration;

	public int ChannelPortA
	{
		get
		{
			return ChannelPort;
		}
		set
		{
			SetProperty(ref ChannelPort, value, "ChannelPortA");
		}
	}

	public Integer ChannelBrightnessA
	{
		get
		{
			return ChannelBrightness;
		}
		set
		{
			SetProperty(ref ChannelBrightness, value, "ChannelBrightnessA");
		}
	}

	public Enumeration ChannelStatusA
	{
		get
		{
			return ChannelStatus;
		}
		set
		{
			SetProperty(ref ChannelStatus, value, "ChannelStatusA");
		}
	}

	public Enumeration ChannelEdgeTypeA
	{
		get
		{
			return ChannelEdgeType;
		}
		set
		{
			SetProperty(ref ChannelEdgeType, value, "ChannelEdgeTypeA");
		}
	}

	public Integer ChannelDurationA
	{
		get
		{
			return ChannelDuration;
		}
		set
		{
			SetProperty(ref ChannelDuration, value, "ChannelDurationA");
		}
	}
}
