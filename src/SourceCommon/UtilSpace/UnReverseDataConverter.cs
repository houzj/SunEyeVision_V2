using System;

namespace SunEyeVision.SourceCommon.UtilSpace.Converter;

public class UnReverseDataConverter : IDataConvertable
{
	private IDataConvertable convert;

	private static object syncObj = new object();

	private static UnReverseDataConverter instance = null;

	private UnReverseDataConverter()
	{
		convert = DataConverter.GetInstance();
	}

	public static IDataConvertable GetInstance()
	{
		lock (syncObj)
		{
			if (instance == null)
			{
				instance = new UnReverseDataConverter();
			}
		}
		return instance;
	}

	public int GetTypeLength(string typeName)
	{
		return convert.GetTypeLength(typeName);
	}

	public int ToInt32(byte[] value, int startIndex)
	{
		return convert.ToInt32(value, startIndex);
	}

	public uint ToUInt32(byte[] value, int startIndex)
	{
		return convert.ToUInt32(value, startIndex);
	}

	public long ToInt64(byte[] value, int startIndex)
	{
		return convert.ToInt64(value, startIndex);
	}

	public ulong ToUInt64(byte[] value, int startIndex)
	{
		return convert.ToUInt64(value, startIndex);
	}

	public float ToSingle(byte[] value, int startIndex)
	{
		return BitConverter.ToSingle(value, startIndex);
	}

	public string ToString(byte[] value, int startIndex, int length)
	{
		return convert.ToString(value, startIndex, length);
	}

	public byte[] GetBytes(int value)
	{
		return convert.GetBytes(value);
	}

	public byte[] GetBytes(uint value)
	{
		return convert.GetBytes(value);
	}

	public byte[] GetBytes(long value)
	{
		return convert.GetBytes(value);
	}

	public byte[] GetBytes(ulong value)
	{
		return convert.GetBytes(value);
	}

	public byte[] GetBytes(float value)
	{
		return BitConverter.GetBytes(value);
	}

	public byte[] GetBytes(string value)
	{
		return convert.GetBytes(value);
	}
}
