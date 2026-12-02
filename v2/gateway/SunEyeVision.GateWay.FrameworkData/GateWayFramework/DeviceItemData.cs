using System;
using System.Xml.Serialization;

namespace GateWayFramework;

[Serializable]
public class DeviceItemData
{
	[XmlElement]
	public string Name { get; set; }

	[XmlElement]
	public int Type { get; set; }
}
