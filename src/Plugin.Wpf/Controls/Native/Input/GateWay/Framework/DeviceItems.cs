using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

[Serializable]
[XmlRoot]
public class DeviceItems
{
	[XmlElement]
	public List<DeviceItemData> Items { get; set; }
}
