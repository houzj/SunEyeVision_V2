using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace HikUtil.SunEyeVision.SourceCommon.UtilSpace;

public class XmlUtil3D
{
	public static string Serialize<T>(T obj)
	{
		using StringWriter stringWriter = new StringWriter();
		XmlWriterSettings settings = new XmlWriterSettings
		{
			Indent = true,
			OmitXmlDeclaration = false,
			Encoding = Encoding.UTF8
		};
		XmlWriter xmlWriter = XmlWriter.Create(stringWriter, settings);
		XmlSerializer xmlSerializer = new XmlSerializer(obj.GetType());
		xmlSerializer.Serialize(xmlWriter, obj, GetEmptyXmlSerializerNamespaces());
		xmlWriter.Close();
		return stringWriter.ToString();
	}

	public static T Deserialize<T>(string xml)
	{
		using StringReader textReader = new StringReader(xml);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
		return (T)xmlSerializer.Deserialize(textReader);
	}

	public static XmlSerializerNamespaces GetEmptyXmlSerializerNamespaces()
	{
		return new XmlSerializerNamespaces(new XmlQualifiedName[1]
		{
			new XmlQualifiedName(string.Empty, "a")
		});
	}
}
