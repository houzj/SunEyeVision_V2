using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GateWayFramework;

[Serializable]
[XmlRoot]
public class DeviceItems
{
	[XmlElement]
	public List<DeviceItemData> Items { get; set; }
}
