using System;
using System.Text;

namespace VM.PlatformSDKCS;

public class StringUtil
{
	public static byte[] UTF8GetBytes(string str)
	{
		return Encoding.UTF8.GetBytes(str);
	}

	public static byte[] UTF8GetBytesPadZero(string str)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(str);
		byte[] array = new byte[bytes.Length + 1];
		Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
		array[array.Length - 1] = 0;
		return array;
	}

	public static byte[] UTF8GetBytesPadZero(byte[] tmpbytes)
	{
		if (tmpbytes.Length != 0)
		{
			byte[] array = new byte[tmpbytes.Length + 1];
			Buffer.BlockCopy(tmpbytes, 0, array, 0, tmpbytes.Length);
			array[array.Length - 1] = 0;
			return array;
		}
		return tmpbytes;
	}

	public static byte[] UTF8GetFixLenBytes(string str, int len)
	{
		byte[] array = new byte[len];
		byte[] bytes = Encoding.UTF8.GetBytes(str);
		Buffer.BlockCopy(bytes, 0, array, 0, Math.Min(bytes.Length, len));
		return array;
	}

	public static string UTF8GetString(byte[] bt)
	{
		return Encoding.UTF8.GetString(bt).TrimEnd(default(char));
	}
}
