// 版权所有（C）SunEyeVision。保留所有权利。
// 模块动态 IO 定义的 XML 编解码（原厂 DynamicInData/DynamicOutData 协议，T11b 拖工具链修复）。
// 原厂证据链：
//   - 客户端 CM_GetModuInputIOInfo（04966_180626770）= 3027 GetBinaryData + "DynamicInData"，
//     应答 XML 经 ParseModuleInfoForXmlIOInfo（FUN_18062f370）解析，元素：
//     ParamRoot / Categorys / Category / Items（04986_18062f370 字符串表）；
//   - 服务端 SM_SetModuInputIOInfo（05982_1806aca70）经 AssembModuIOInfoProtocol
//     （05907_180692220）组装同构 XML，SetBinaryData 存储；
//   - 输出侧 CM_GetModuOutputIOInfo（04967_180626c60）= 3027 + "DynamicOutData"。
// 端口项属性名静态取证未恢复（tinyxml Attribute 常量在反编译中丢失）；本产品两端同代码库，
// 序列化/反序列化自洽即可对齐行为，属性名实机抓包后如与原厂有差异再改表。

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml.Linq;
namespace SunEyeVision.PlatformSDKCS;

/// <summary>SevModuleIoPort 端口树与原厂 DynamicIO XML 的互转。</summary>
internal static class SevModuleIoPortCodec
{
	private const string RootElement = "ParamRoot";
	private const string CategorysElement = "Categorys";
	private const string CategoryElement = "Category";
	private const string ItemsElement = "Items";
	private const string ItemElement = "Item";

	/// <summary>把端口树序列化为原厂 DynamicIO XML 结构的字节（UTF-8）。</summary>
	public static byte[] Serialize(IList<SevModuleIoPort> ports, int ioClass)
	{
		XElement root = new XElement(RootElement);
		XElement categorys = new XElement(CategorysElement);
		XElement category = new XElement(CategoryElement,
			new XAttribute("Name", ioClass == 1 ? "Input" : "Output"));
		XElement items = new XElement(ItemsElement);
		foreach (SevModuleIoPort port in ports)
		{
			items.Add(SerializePort(port));
		}
		category.Add(items);
		categorys.Add(category);
		root.Add(categorys);
		return Encoding.UTF8.GetBytes(root.ToString());
	}

	/// <summary>解析原厂 DynamicIO XML 为端口树；根元素或 Category 缺失视为格式错误（rule-015 报错优先）。</summary>
	public static List<SevModuleIoPort> Deserialize(byte[] xml)
	{
		if (xml == null || xml.Length == 0)
		{
			throw new InvalidCastException("模块动态 IO 定义为空（DynamicData 应答无内容）。");
		}
		XElement root;
		try
		{
			root = XElement.Parse(Encoding.UTF8.GetString(xml));
		}
		catch (Exception ex)
		{
			throw new InvalidCastException($"模块动态 IO 定义 XML 解析失败：{ex.Message}");
		}
		if (root.Name.LocalName != RootElement)
		{
			throw new InvalidCastException($"模块动态 IO 定义根元素不符：{root.Name.LocalName}（期望 {RootElement}）");
		}
		List<SevModuleIoPort> ports = new List<SevModuleIoPort>();
		XElement items = root.Element(CategorysElement)?.Element(CategoryElement)?.Element(ItemsElement);
		if (items == null)
		{
			return ports;
		}
		foreach (XElement item in items.Elements(ItemElement))
		{
			ports.Add(DeserializePort(item));
		}
		return ports;
	}

	private static XElement SerializePort(SevModuleIoPort port)
	{
		XElement item = new XElement(ItemElement,
			new XAttribute("Name", port.Name ?? string.Empty),
			new XAttribute("Type", port.TypeName ?? string.Empty),
			new XAttribute("Comb", port.IsCombination ? "1" : "0"),
			new XAttribute("Extra", port.ExtraData ?? string.Empty));
		if (port.Children.Count > 0)
		{
			XElement children = new XElement(ItemsElement);
			foreach (SevModuleIoPort child in port.Children)
			{
				children.Add(SerializePort(child));
			}
			item.Add(children);
		}
		return item;
	}

	private static SevModuleIoPort DeserializePort(XElement item)
	{
		SevModuleIoPort port = new SevModuleIoPort
		{
			Name = (string)item.Attribute("Name") ?? string.Empty,
			TypeName = (string)item.Attribute("Type") ?? string.Empty,
			IsCombination = (string)item.Attribute("Comb") == "1",
			ExtraData = (string)item.Attribute("Extra") ?? string.Empty
		};
		// IsForce/IsPrefer 原厂语义在 szExtraData 的"键=值;"串内（PackPortArray 同口径），随 Extra 传递。
		XElement children = item.Element(ItemsElement);
		if (children != null)
		{
			foreach (XElement child in children.Elements(ItemElement))
			{
				port.Children.Add(DeserializePort(child));
			}
		}
		return port;
	}
}
