using System;
using System.Xml.Serialization;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

[Serializable]
public class DeviceItemData
{
	[XmlElement]
	public string Name { get; set; }

	[XmlElement]
	public int Type { get; set; }
}
