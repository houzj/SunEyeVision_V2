using System;
using System.Text;

namespace SunEyeVision.SourceCommon.UtilSpace.Converter;

public class DataConverter : IDataConvertable
{
	private static object syncObj = new object();

	private static DataConverter instance = null;

	public static IDataConvertable GetInstance()
	{
		lock (syncObj)
		{
			if (instance == null)
			{
				instance = new DataConverter();
			}
		}
		return instance;
	}

	public int GetTypeLength(string typeName)
	{
		return typeName switch
		{
			"bit" => -1, 
			"string" => 1, 
			"byte" => 1, 
			"uint" => 2, 
			"int" => 2, 
			"ulong" => 4, 
			"long" => 4, 
			"float" => 4, 
			_ => throw new NotSupportedException(typeName + " not suported in bracket data converter。"), 
		};
	}

	public string ToString(byte[] value, int startIndex, int length)
	{
		for (int num = Math.Min(startIndex + length - 1, value.Length - 1); num >= startIndex; num--)
		{
			if (value[num] != 0)
			{
				length = num + 1 - startIndex;
				break;
			}
		}
		return Encoding.UTF8.GetString(value, startIndex, length);
	}

	private byte[] ReverseByte(byte[] value, int startIndex, int length)
	{
		byte[] array = new byte[length];
		for (int i = 0; i < array.Length; i++)
		{
			array[length - 1 - i] = value[startIndex + i];
		}
		return array;
	}

	public int ToInt32(byte[] value, int startIndex)
	{
		return BitConverter.ToInt16(ReverseByte(value, startIndex, 2), 0);
	}

	public uint ToUInt32(byte[] value, int startIndex)
	{
		return BitConverter.ToUInt16(ReverseByte(value, startIndex, 2), 0);
	}

	public long ToInt64(byte[] value, int startIndex)
	{
		return BitConverter.ToInt32(ReverseByte(value, startIndex, 4), 0);
	}

	public ulong ToUInt64(byte[] value, int startIndex)
	{
		return BitConverter.ToUInt32(ReverseByte(value, startIndex, 4), 0);
	}

	public float ToSingle(byte[] value, int startIndex)
	{
		return BitConverter.ToSingle(ReverseByte(value, startIndex, 4), 0);
	}

	public byte[] GetBytes(string value)
	{
		return Encoding.UTF8.GetBytes(value);
	}

	public byte[] GetBytes(int value)
	{
		return ReverseByte(BitConverter.GetBytes((short)value), 0, 2);
	}

	public byte[] GetBytes(uint value)
	{
		return ReverseByte(BitConverter.GetBytes((ushort)value), 0, 2);
	}

	public byte[] GetBytes(long value)
	{
		return ReverseByte(BitConverter.GetBytes((int)value), 0, 4);
	}

	public byte[] GetBytes(ulong value)
	{
		return ReverseByte(BitConverter.GetBytes((uint)value), 0, 4);
	}

	public byte[] GetBytes(float value)
	{
		return ReverseByte(BitConverter.GetBytes(value), 0, 4);
	}
}
