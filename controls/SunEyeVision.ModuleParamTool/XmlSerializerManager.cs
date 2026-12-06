using System;
using System.IO;
using System.Xml.Serialization;

namespace SunEyeVision.ModuleParamTool;

public class XmlSerializerManager
{
	private static void Serializer<T>(Stream stream, T obj)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
		xmlSerializer.Serialize(stream, obj);
	}

	public static bool Serializer<T>(string path, T obj)
	{
		try
		{
			using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 1048576, FileOptions.WriteThrough))
			{
				Serializer(stream, obj);
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static bool DeSerializer<T>(string path, out T obj) where T : class
	{
		obj = null;
		try
		{
			if (!File.Exists(path))
			{
				return false;
			}
			using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
				obj = xmlSerializer.Deserialize(stream) as T;
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
