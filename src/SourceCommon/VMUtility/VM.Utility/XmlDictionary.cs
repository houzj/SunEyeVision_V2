using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace SunEyeVision.SourceCommon.VMUtility;

[Serializable]
[XmlRoot("XmlDictionary")]
public class XmlDictionary<TKey, TValue> : Dictionary<TKey, TValue>, IXmlSerializable
{
	public XmlDictionary()
	{
	}

	public XmlDictionary(IDictionary<TKey, TValue> dictionary)
		: base(dictionary)
	{
	}

	public XmlDictionary(IEqualityComparer<TKey> comparer)
		: base(comparer)
	{
	}

	public XmlDictionary(int capacity)
		: base(capacity)
	{
	}

	public XmlDictionary(int capacity, IEqualityComparer<TKey> comparer)
		: base(capacity, comparer)
	{
	}

	protected XmlDictionary(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public XmlSchema GetSchema()
	{
		return null;
	}

	public void ReadXml(XmlReader xr)
	{
		if (!xr.IsEmptyElement)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(TKey));
			XmlSerializer xmlSerializer2 = new XmlSerializer(typeof(TValue));
			xr.Read();
			while (xr.NodeType != XmlNodeType.EndElement)
			{
				xr.ReadStartElement("Item");
				xr.ReadStartElement("Key");
				TKey key = (TKey)xmlSerializer.Deserialize(xr);
				xr.ReadEndElement();
				xr.ReadStartElement("Value");
				TValue value = (TValue)xmlSerializer2.Deserialize(xr);
				xr.ReadEndElement();
				Add(key, value);
				xr.ReadEndElement();
				xr.MoveToContent();
			}
			xr.ReadEndElement();
		}
	}

	public void WriteXml(XmlWriter xw)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(TKey));
		XmlSerializer xmlSerializer2 = new XmlSerializer(typeof(TValue));
		foreach (TKey key in Keys)
		{
			xw.WriteStartElement("Item");
			xw.WriteStartElement("Key");
			xmlSerializer.Serialize(xw, key);
			xw.WriteEndElement();
			xw.WriteStartElement("Value");
			xmlSerializer2.Serialize(xw, base[key]);
			xw.WriteEndElement();
			xw.WriteEndElement();
		}
	}
}
