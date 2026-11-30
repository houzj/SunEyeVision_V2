using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class CommonTool
{
	private static string NamePattern = "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$";

	private static int NameMaxLength = 32;

	public static byte[] HexStrToByte(string hexString)
	{
		hexString = hexString.Replace(" ", "");
		if (hexString.Length % 2 != 0)
		{
			hexString = hexString.Substring(0, hexString.Length - 1);
		}
		byte[] array = new byte[hexString.Length / 2];
		try
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
			}
		}
		catch
		{
			array = new byte[0];
		}
		return array;
	}

	public static string ByteToHexStr(byte[] bytes, string spiltStr)
	{
		string text = "";
		if (bytes != null)
		{
			for (int i = 0; i < bytes.Length; i++)
			{
				text = text + bytes[i].ToString("X2") + spiltStr;
			}
		}
		return text;
	}

	public static string ByteToHexStr(byte[] bytes, int len, string spiltStr, bool addBrackets = true)
	{
		string text = "";
		if (bytes != null)
		{
			for (int i = 0; i < len; i++)
			{
				text = (addBrackets ? (text + "[" + bytes[i].ToString("X2") + "]" + spiltStr) : (text + bytes[i].ToString("X2") + spiltStr));
			}
		}
		return text;
	}

	public static string ByteToStr(byte[] bytes, int len)
	{
		string text = "";
		if (bytes != null)
		{
			string empty = string.Empty;
			byte[] array = new byte[len];
			int num = 0;
			for (int i = 0; i < len; i++)
			{
				if (bytes[i] >= 32 && bytes[i] <= 126)
				{
					array[num++] = bytes[i];
					continue;
				}
				empty = Encoding.Default.GetString(array, 0, num);
				text += empty;
				num = 0;
				text = text + "[" + bytes[i].ToString("X2") + "]";
			}
			if (num <= len)
			{
				empty = Encoding.Default.GetString(array, 0, num);
				text += empty;
			}
		}
		return text;
	}

	public static string ByteToCanReadStr(byte[] bytes, int len)
	{
		string text = "";
		if (bytes != null)
		{
			string empty = string.Empty;
			byte[] array = new byte[len];
			int num = 0;
			bool flag = true;
			for (int i = 0; i < len; i++)
			{
				if (bytes[i] >= 32 && bytes[i] <= 126)
				{
					array[num++] = bytes[i];
					continue;
				}
				flag = false;
				break;
			}
			if (!flag)
			{
				return ByteToHexStr(bytes, len, " ");
			}
			if (num <= len)
			{
				empty = Encoding.Default.GetString(array, 0, num);
				text += empty;
			}
		}
		return text;
	}

	public static string StrToHexStr(string strText)
	{
		strText = strText.Replace(" ", "");
		byte[] bytes = Encoding.UTF8.GetBytes(strText);
		int len = bytes.Length;
		return ByteToHexStr(bytes, len, " ", addBrackets: false);
	}

	public static string GeStringByByte(byte[] byteArray)
	{
		int num = byteArray.ToList().IndexOf(0);
		if (num > -1)
		{
			return Encoding.UTF8.GetString(byteArray, 0, num);
		}
		return Encoding.UTF8.GetString(byteArray);
	}

	public static string HexStrToStr(string strText)
	{
		byte[] array = HexStrToByte(strText);
		int count = array.Length;
		return Encoding.UTF8.GetString(array, 0, count);
	}

	public static uint HexStrToUInt32(string strText)
	{
		if (string.IsNullOrWhiteSpace(strText))
		{
			return 0u;
		}
		strText = strText.Replace(" ", "");
		if (strText.Length > 8)
		{
			return uint.MaxValue;
		}
		uint num = 0u;
		try
		{
			return Convert.ToUInt32(strText, 16);
		}
		catch (Exception)
		{
			return 0u;
		}
	}

	public static bool CheckHexStr(string hexStr)
	{
		hexStr = hexStr.Replace(" ", "");
		bool result = true;
		for (int i = 0; i < hexStr.Length; i++)
		{
			if (('0' > hexStr[i] || hexStr[i] > '9') && ('A' > hexStr[i] || hexStr[i] > 'F') && ('a' > hexStr[i] || hexStr[i] > 'f'))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public static byte[] GetBytes_UTF8(uint bytesLen, string strValue)
	{
		byte[] array = new byte[bytesLen];
		try
		{
			byte[] bytes = Encoding.UTF8.GetBytes(strValue);
			Array.Copy(bytes, 0, array, 0, bytes.Length);
		}
		catch
		{
		}
		return array;
	}

	public static bool NameCharCheck(string name)
	{
		if (!Regex.IsMatch(name, NamePattern))
		{
			return false;
		}
		return true;
	}

	public static bool NameLengthCheck(string name)
	{
		if (name.Length > NameMaxLength)
		{
			return false;
		}
		return true;
	}
}
