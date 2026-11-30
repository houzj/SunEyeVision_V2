using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace SunEyeVision.SourceCommon.UtilSpace.Serialize;

public class BinSerializer
{
	private BinSerializer()
	{
	}

	public static void Serialize(string fileName, object instance)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		Stream stream = null;
		try
		{
			stream = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.None);
			binaryFormatter.Serialize(stream, instance);
		}
		catch (DirectoryNotFoundException ex)
		{
			throw ex;
		}
		catch (SerializationException ex2)
		{
			throw ex2;
		}
		catch (Exception ex3)
		{
			throw ex3;
		}
		finally
		{
			stream.Close();
		}
	}

	public static object Deserialize(string fileName)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		Stream stream = null;
		try
		{
			stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
			return binaryFormatter.Deserialize(stream);
		}
		catch (FileNotFoundException ex)
		{
			throw ex;
		}
		catch (SerializationException ex2)
		{
			throw ex2;
		}
		catch (Exception ex3)
		{
			throw ex3;
		}
		finally
		{
			stream.Close();
		}
	}
}
