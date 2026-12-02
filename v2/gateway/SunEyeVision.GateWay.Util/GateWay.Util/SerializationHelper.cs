using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace SunEyeVision.GateWay.Util;

public static class SerializationHelper
{
	private static readonly object Lock = new object();

	public static bool Serialization<T>(this T source, string path) where T : class
	{
		bool result = false;
		lock (Lock)
		{
			FileStream fileStream = null;
			Stream stream = null;
			try
			{
				stream = source.ToXmlStream(omitXmlDeclaration: false);
				if (stream != null)
				{
					using (fileStream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite))
					{
						fileStream.SetLength(0L);
						XDocument xDocument = XDocument.Load(stream);
						string s = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + Environment.NewLine + xDocument;
						byte[] bytes = Encoding.UTF8.GetBytes(s);
						fileStream.Write(bytes, 0, bytes.Length);
						stream.Dispose();
						stream = null;
						fileStream.Flush();
						fileStream.Seek(0L, SeekOrigin.Begin);
						result = true;
					}
					fileStream = null;
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				stream?.Dispose();
				fileStream?.Dispose();
			}
		}
		return result;
	}

	public static string ToXml<T>(this T source, bool omitXmlDeclaration)
	{
		string result = string.Empty;
		MemoryStream memoryStream = null;
		try
		{
			memoryStream = (MemoryStream)source.ToXmlStream(omitXmlDeclaration);
			if (memoryStream != null)
			{
				memoryStream.Seek(0L, SeekOrigin.Begin);
				result = Encoding.UTF8.GetString(memoryStream.ToArray());
				memoryStream.Dispose();
				memoryStream = null;
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			memoryStream?.Dispose();
		}
		return result;
	}

	public static XmlSerializerNamespaces GetEmptyXmlSerializerNamespaces()
	{
		return new XmlSerializerNamespaces(new XmlQualifiedName[1]
		{
			new XmlQualifiedName(string.Empty, "a")
		});
	}

	public static string Serialize<T>(this T obj)
	{
		using StringWriter stringWriter = new StringWriter();
		XmlWriterSettings settings = new XmlWriterSettings
		{
			Indent = true,
			OmitXmlDeclaration = false,
			Encoding = Encoding.UTF8
		};
		XmlWriter xmlWriter = XmlWriter.Create(stringWriter, settings);
		new XmlSerializer(obj.GetType()).Serialize(xmlWriter, obj, GetEmptyXmlSerializerNamespaces());
		xmlWriter.Close();
		return stringWriter.ToString();
	}

	public static T Deserialize<T>(string xml)
	{
		using StringReader textReader = new StringReader(xml);
		return (T)new XmlSerializer(typeof(T)).Deserialize(textReader);
	}

	public static Stream ToXmlStream<T>(this T source, bool omitXmlDeclaration)
	{
		MemoryStream memoryStream = null;
		XmlWriter xmlWriter = null;
		try
		{
			memoryStream = new MemoryStream();
			using (xmlWriter = XmlWriter.Create(memoryStream, new XmlWriterSettings
			{
				OmitXmlDeclaration = omitXmlDeclaration,
				Encoding = Encoding.UTF8
			}))
			{
				XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
				xmlSerializerNamespaces.Add(string.Empty, string.Empty);
				new XmlSerializer(source.GetType()).Serialize(xmlWriter, source, xmlSerializerNamespaces);
				memoryStream.Flush();
				memoryStream.Seek(0L, SeekOrigin.Begin);
			}
			xmlWriter = null;
		}
		catch (Exception)
		{
			xmlWriter?.Dispose();
			memoryStream?.Dispose();
			memoryStream = null;
		}
		return memoryStream;
	}

	public static T DeSerialization<T>(string path) where T : class
	{
		T result = null;
		lock (Lock)
		{
			FileStream fileStream = null;
			try
			{
				using (fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
				{
					result = XDocument.Load(fileStream).Root.DeSerialization<T>();
				}
				fileStream = null;
			}
			catch (Exception)
			{
			}
			finally
			{
				fileStream?.Dispose();
			}
		}
		return result;
	}

	public static object DeSerialization(this Type t, string path)
	{
		object result = null;
		lock (Lock)
		{
			FileStream fileStream = null;
			try
			{
				using (fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
				{
					XDocument xDocument = XDocument.Load(fileStream);
					result = t.DeSerialization(xDocument.Root);
				}
				fileStream = null;
			}
			catch (Exception)
			{
			}
			finally
			{
				fileStream?.Dispose();
			}
		}
		return result;
	}

	public static object DeSerialization(this Type t, XElement element)
	{
		object result = null;
		StringReader stringReader = null;
		try
		{
			XmlSerializer xmlSerializer = new XmlSerializer(t);
			using (stringReader = new StringReader(element.ToString()))
			{
				result = xmlSerializer.Deserialize(stringReader);
			}
			stringReader = null;
		}
		catch (Exception)
		{
		}
		finally
		{
			stringReader?.Dispose();
		}
		return result;
	}

	public static object DeSerialization(this Type t, XmlElement element)
	{
		object result = null;
		StringReader stringReader = null;
		try
		{
			XmlSerializer xmlSerializer = new XmlSerializer(t);
			using (stringReader = new StringReader(element.OuterXml))
			{
				result = xmlSerializer.Deserialize(stringReader);
			}
			stringReader = null;
		}
		catch (Exception)
		{
		}
		finally
		{
			stringReader?.Dispose();
		}
		return result;
	}

	public static XmlElement ToXmlElement(this XElement xElement)
	{
		if (xElement == null)
		{
			return null;
		}
		XmlElement result = null;
		XmlReader xmlReader = null;
		try
		{
			xmlReader = xElement.CreateReader();
			result = new XmlDocument().ReadNode(xElement.CreateReader()) as XmlElement;
		}
		catch
		{
		}
		finally
		{
			xmlReader?.Close();
		}
		return result;
	}

	public static XElement ToXElement(this XmlElement xmlElement)
	{
		if (xmlElement == null)
		{
			return null;
		}
		XElement result = null;
		try
		{
			result = XElement.Parse(xmlElement.OuterXml);
		}
		catch
		{
		}
		return result;
	}

	public static T DeSerialization<T>(this XElement element) where T : class
	{
		T result = null;
		StringReader stringReader = null;
		try
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			using (stringReader = new StringReader(element.ToString()))
			{
				result = xmlSerializer.Deserialize(stringReader) as T;
			}
			stringReader = null;
		}
		catch (Exception)
		{
		}
		finally
		{
			stringReader?.Dispose();
		}
		return result;
	}

	public static XElement ToXElement<T>(this T source, bool omitXmlDeclaration)
	{
		Stream stream = source.ToXmlStream(omitXmlDeclaration);
		if (stream == null)
		{
			return null;
		}
		try
		{
			return XElement.Load(stream);
		}
		finally
		{
			stream.Dispose();
		}
	}

	public static T DeSerialization<T>(this XmlElement element) where T : class
	{
		T result = null;
		StringReader stringReader = null;
		try
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			using (stringReader = new StringReader(element.OuterXml))
			{
				result = xmlSerializer.Deserialize(stringReader) as T;
			}
			stringReader = null;
		}
		catch (Exception)
		{
		}
		finally
		{
			stringReader?.Dispose();
		}
		return result;
	}

	public static string SerializationToJson<T>(this T source) where T : class
	{
		return JsonConvert.SerializeObject(source);
	}

	public static T DeSerializationFromJson<T>(this string jsonstring) where T : class, new()
	{
		T result = null;
		try
		{
			result = JsonConvert.DeserializeObject(jsonstring, typeof(T)) as T;
			return result;
		}
		catch (Exception)
		{
		}
		return result;
	}

	public static string ToJson(this object source)
	{
		return JsonConvert.SerializeObject(source);
	}
}
