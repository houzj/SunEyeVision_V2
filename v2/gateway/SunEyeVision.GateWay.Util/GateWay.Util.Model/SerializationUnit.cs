using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace SunEyeVision.GateWay.Util.Model;

public class SerializationUnit
{
	public static byte[] SerializeObject(object obj)
	{
		if (obj == null)
		{
			return null;
		}
		MemoryStream memoryStream = new MemoryStream();
		new BinaryFormatter().Serialize(memoryStream, obj);
		memoryStream.Position = 0L;
		byte[] buffer = memoryStream.GetBuffer();
		memoryStream.Read(buffer, 0, buffer.Length);
		memoryStream.Close();
		return buffer;
	}

	public static object DeserializeObject(byte[] bytes)
	{
		object result = null;
		if (bytes == null)
		{
			return result;
		}
		MemoryStream memoryStream = new MemoryStream(bytes);
		memoryStream.Position = 0L;
		result = new BinaryFormatter().Deserialize(memoryStream);
		memoryStream.Close();
		return result;
	}

	public static byte[] SerializeDic(Dictionary<string, object> dic)
	{
		if (dic.Count == 0)
		{
			return null;
		}
		MemoryStream memoryStream = new MemoryStream();
		new BinaryFormatter().Serialize(memoryStream, dic);
		byte[] array = new byte[memoryStream.Length];
		memoryStream.Read(array, 0, array.Length);
		return array;
	}

	public static Dictionary<string, object> DeserializeDic(byte[] bytes)
	{
		Dictionary<string, object> result = null;
		if (bytes == null)
		{
			return result;
		}
		MemoryStream memoryStream = new MemoryStream(bytes);
		memoryStream.Position = 0L;
		return (Dictionary<string, object>)new BinaryFormatter().Deserialize(memoryStream);
	}
}
