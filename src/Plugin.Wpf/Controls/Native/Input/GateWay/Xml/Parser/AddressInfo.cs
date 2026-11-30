using System.Collections.Generic;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class AddressInfo
{
	public string AddressName { get; set; }

	public string AddressToolTips { get; set; }

	public int AddressIndex { get; set; }

	public int AddressRow { get; set; }

	public int AddressNum { get; set; } = -1;

	public int AddressType { get; set; }

	public int AddressId { get; set; } = -1;

	public int AddressCurrentRow { get; set; }

	public int AddressRowSpan { get; set; }

	public int RegisterAddress { get; set; } = -1;

	public List<string> AddressRecMsg { get; set; } = new List<string>();
}
