using System;
using System.Runtime.InteropServices;
using System.Text;

namespace SunEyeVision.SourceCommon.UtilSpace;

public class StringParser
{
	private StringParser()
	{
	}

	public static byte ParseByte(string value)
	{
		return StringUtil.ParseByte(value);
	}

	public static int ParseInt(string value)
	{
		return StringUtil.ParseInt(value);
	}

	public static uint ParseUInt(string value)
	{
		return StringUtil.ParseUInt(value);
	}

	public static long ParseLong(string value)
	{
		return StringUtil.ParseLong(value);
	}

	public static ulong ParseULong(string value)
	{
		return StringUtil.ParseULong(value);
	}

	public static string[] ParseStrings(string value)
	{
		if (value == null)
		{
			return new string[0];
		}
		value = value.Replace(";", ",");
		string[] array = value.Split(',');
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].Trim();
			}
			return array;
		}
		return new string[0];
	}

	public static string ByteToString(byte value)
	{
		return value.ToString("X2");
	}

	public static string UIntToString(uint value)
	{
		return value.ToString();
	}

	public static string ULongToString(ulong value)
	{
		return value.ToString();
	}

	public static string IntToString(int value)
	{
		return value.ToString();
	}

	public static string LongToString(long value)
	{
		return value.ToString();
	}

	public static string FloatToString(float value)
	{
		return value.ToString("0.##");
	}

	public static string BytesToString(byte[] data)
	{
		return BytesToString(data, data.Length);
	}

	public static string BytesToString(byte[] data, int count)
	{
		if (data == null || data.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < count; i++)
		{
			string value = ByteToString(data[i]);
			stringBuilder.Append(value).Append(" ");
		}
		return stringBuilder.ToString();
	}

	public static string UIntsToString(uint[] data)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < data.Length; i++)
		{
			string value = UIntToString(data[i]);
			stringBuilder.Append(value).Append(" ");
		}
		return stringBuilder.ToString();
	}

	public static string ULongsToString(ulong[] data)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < data.Length; i++)
		{
			string value = ULongToString(data[i]);
			stringBuilder.Append(value).Append(" ");
		}
		return stringBuilder.ToString();
	}

	public static string IntsToString(int[] data)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < data.Length; i++)
		{
			string value = IntToString(data[i]);
			stringBuilder.Append(value).Append(" ");
		}
		return stringBuilder.ToString();
	}

	public static string LongsToString(long[] data)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < data.Length; i++)
		{
			string value = LongToString(data[i]);
			stringBuilder.Append(value).Append(" ");
		}
		return stringBuilder.ToString();
	}

	public static string FloatsToString(float[] data)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < data.Length; i++)
		{
			string value = FloatToString(data[i]);
			stringBuilder.Append(value).Append(" ");
		}
		return stringBuilder.ToString();
	}

	private static byte ParseByteHex(string value)
	{
		return StringUtil.ParseByteHex(value);
	}

	public static byte[] ParseBytes(string value)
	{
		if (value == null || value.Trim().Length <= 0)
		{
			return new byte[0];
		}
		string[] array = value.Split(' ');
		byte[] array2 = new byte[array.Length];
		int num = 0;
		for (int i = 0; i < array2.Length; i++)
		{
			try
			{
				array2[num] = ParseByteHex(array[i].Trim());
				num++;
			}
			catch (Exception)
			{
			}
		}
		byte[] array3 = new byte[num];
		Buffer.BlockCopy(array2, 0, array3, 0, num);
		return array3;
	}

	public static int[] ParseInts(string value)
	{
		if (value == null || value.Trim().Length <= 0)
		{
			return new int[0];
		}
		string[] array = value.Split(" ,".ToCharArray());
		int[] array2 = new int[array.Length];
		int num = 0;
		for (int i = 0; i < array2.Length; i++)
		{
			try
			{
				array2[num] = ParseInt(array[i].Trim());
				num++;
			}
			catch (Exception)
			{
			}
		}
		int[] array3 = new int[num];
		Buffer.BlockCopy(array2, 0, array3, 0, num * Marshal.SizeOf((object)int.MaxValue));
		return array3;
	}

	public static uint[] ParseUInts(string value)
	{
		if (value == null || value.Trim().Length <= 0)
		{
			return new uint[0];
		}
		string[] array = value.Split(" ,".ToCharArray());
		uint[] array2 = new uint[array.Length];
		int num = 0;
		for (int i = 0; i < array2.Length; i++)
		{
			try
			{
				array2[num] = ParseUInt(array[i].Trim());
				num++;
			}
			catch (Exception)
			{
			}
		}
		uint[] array3 = new uint[num];
		Buffer.BlockCopy(array2, 0, array3, 0, num * Marshal.SizeOf((object)uint.MaxValue));
		return array3;
	}

	public static long[] ParseLongs(string value)
	{
		if (value == null || value.Trim().Length <= 0)
		{
			return new long[0];
		}
		string[] array = value.Split(" ,".ToCharArray());
		long[] array2 = new long[array.Length];
		int num = 0;
		for (int i = 0; i < array2.Length; i++)
		{
			try
			{
				array2[num] = ParseLong(array[i].Trim());
				num++;
			}
			catch (Exception)
			{
			}
		}
		long[] array3 = new long[num];
		Buffer.BlockCopy(array2, 0, array3, 0, num * Marshal.SizeOf((object)long.MaxValue));
		return array3;
	}

	public static ulong[] ParseULongs(string value)
	{
		if (value == null || value.Trim().Length <= 0)
		{
			return new ulong[0];
		}
		string[] array = value.Split(" ,".ToCharArray());
		ulong[] array2 = new ulong[array.Length];
		int num = 0;
		for (int i = 0; i < array2.Length; i++)
		{
			try
			{
				array2[num] = ParseULong(array[i].Trim());
				num++;
			}
			catch (Exception)
			{
			}
		}
		ulong[] array3 = new ulong[num];
		Buffer.BlockCopy(array2, 0, array3, 0, num * Marshal.SizeOf((object)ulong.MaxValue));
		return array3;
	}

	public static float[] ParseFloats(string value)
	{
		if (value == null || value.Trim().Length <= 0)
		{
			return new float[0];
		}
		string[] array = value.Split(" ,".ToCharArray());
		float[] array2 = new float[array.Length];
		int num = 0;
		for (int i = 0; i < array2.Length; i++)
		{
			try
			{
				array2[num] = float.Parse(array[i].Trim());
				num++;
			}
			catch (Exception)
			{
			}
		}
		float[] array3 = new float[num];
		Buffer.BlockCopy(array2, 0, array3, 0, num * Marshal.SizeOf((object)float.MaxValue));
		return array3;
	}
}
