using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace SunEyeVision.SourceCommon.UtilSpace.Model;

public class SerializationUnit
{
	public static byte[] SerializeObject(object obj)
	{
		if (obj == null)
		{
			return null;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, obj);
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
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		result = binaryFormatter.Deserialize(memoryStream);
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
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, dic);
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
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		return (Dictionary<string, object>)binaryFormatter.Deserialize(memoryStream);
	}

	public static byte[] SerializeObject_V2(object obj)
	{
		if (obj == null)
		{
			return null;
		}
		using MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, obj);
		return memoryStream.ToArray();
	}

	public static object DeserializeObject_V2(byte[] bytes)
	{
		if (bytes == null || bytes.Length == 0)
		{
			return null;
		}
		using MemoryStream serializationStream = new MemoryStream(bytes);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		return binaryFormatter.Deserialize(serializationStream);
	}
}
