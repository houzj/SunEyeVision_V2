using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace SunEyeVision.SourceCommon.UtilSpace;

public class ByteUtil
{
	public static Encoding DefaultEncode = Encoding.UTF8;

	public static byte[] GetBytes(string source)
	{
		if (source != null && source.Length > 0)
		{
			return DefaultEncode.GetBytes(source.ToCharArray());
		}
		return null;
	}

	public static byte[] GetBytesWithLen(string source)
	{
		byte[] array;
		if (source != null && source.Length > 0)
		{
			byte[] bytes = DefaultEncode.GetBytes(source.ToCharArray());
			byte b = Convert.ToByte(bytes.Length);
			array = new byte[bytes.Length + 1];
			array[0] = b;
			Array.Copy(bytes, 0, array, 1, bytes.Length);
		}
		else
		{
			array = null;
		}
		return array;
	}

	public static byte[] Nums2bytes(params object[] obj)
	{
		Stream stream = new MemoryStream();
		try
		{
			foreach (object obj2 in obj)
			{
				switch (Marshal.SizeOf(obj2.GetType()))
				{
				case 1:
					stream.WriteByte((byte)obj2);
					break;
				case 2:
					stream.Write(BitConverter.GetBytes((ushort)obj2), 0, Marshal.SizeOf(obj2.GetType()));
					break;
				case 4:
					stream.Write(BitConverter.GetBytes((uint)obj2), 0, Marshal.SizeOf(obj2.GetType()));
					break;
				case 8:
					stream.Write(BitConverter.GetBytes((ulong)obj2), 0, Marshal.SizeOf(obj2.GetType()));
					break;
				default:
					throw new Exception("the size is illegal!");
				}
			}
		}
		catch
		{
		}
		stream.Position = 0L;
		byte[] array = new byte[stream.Length];
		stream.Read(array, 0, (int)stream.Length);
		return array;
	}

	public static string GetStringFromByte(byte[] b)
	{
		string text = "";
		return DefaultEncode.GetString(b);
	}

	public static string GetStringFromUTF8Byte(byte[] b)
	{
		string text = "";
		return Encoding.UTF8.GetString(b);
	}

	public static string GetStringFromByte(byte[] b, int offset, int len)
	{
		string text = "";
		byte[] array = new byte[len];
		Array.Copy(b, offset, array, 0, len);
		return DefaultEncode.GetString(array);
	}

	public static string GetStringFromByte(byte[] b, int offset, byte bLen)
	{
		string text = "";
		int num = Convert.ToInt32(bLen);
		byte[] array = new byte[num];
		Array.Copy(b, offset, array, 0, num);
		return DefaultEncode.GetString(array);
	}
}
