using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace SunEyeVision.SourceCommon.UtilSpace;

public class StringUtil
{
	public static byte[] UTF8GetFixLenBytes(string str, int len)
	{
		byte[] array = new byte[len];
		if (!string.IsNullOrEmpty(str))
		{
			byte[] bytes = Encoding.UTF8.GetBytes(str);
			Buffer.BlockCopy(bytes, 0, array, 0, Math.Min(bytes.Length, len));
		}
		return array;
	}

	public static string UTF8GetString(byte[] bt)
	{
		return Encoding.UTF8.GetString(bt).TrimEnd(default(char));
	}

	public static string UTF8GetStringTrimZero(byte[] bt)
	{
		string text = Encoding.UTF8.GetString(bt).TrimEnd(default(char));
		int num = text.IndexOf('\0');
		if (num > -1)
		{
			text = text.Substring(0, num);
		}
		return text;
	}

	public static byte[] UTF8GetBytesPadZero(string str)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(str);
		if (bytes.Length != 0)
		{
			byte[] array = new byte[bytes.Length + 1];
			Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
			array[array.Length - 1] = 0;
			return array;
		}
		return bytes;
	}

	public static byte ParseByte(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0;
		}
		try
		{
			if (value.ToLower().StartsWith("0x"))
			{
				return byte.Parse(value.Substring(2), NumberStyles.HexNumber);
			}
			return byte.Parse(value);
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public static short ParseShort(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0;
		}
		try
		{
			if (value.ToLower().StartsWith("0x"))
			{
				return short.Parse(value.Substring(2), NumberStyles.HexNumber);
			}
			short result = 0;
			short.TryParse(value, out result);
			return result;
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public static bool IsNum(string value)
	{
		double result;
		return double.TryParse(value, out result);
	}

	public static ushort ParseUShort(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0;
		}
		try
		{
			if (value.ToLower().StartsWith("0x"))
			{
				return ushort.Parse(value.Substring(2), NumberStyles.HexNumber);
			}
			return ushort.Parse(value);
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public static int ParseInt(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0;
		}
		try
		{
			if (value.ToLower().StartsWith("0x"))
			{
				return int.Parse(value.Substring(2), NumberStyles.HexNumber);
			}
			return int.Parse(value);
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public static uint ParseUInt(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0u;
		}
		try
		{
			if (value.ToLower().StartsWith("0x"))
			{
				return uint.Parse(value.Substring(2), NumberStyles.HexNumber);
			}
			return uint.Parse(value);
		}
		catch (Exception)
		{
			return 0u;
		}
	}

	public static long ParseLong(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0L;
		}
		try
		{
			if (value.ToLower().StartsWith("0x"))
			{
				return long.Parse(value.Substring(2), NumberStyles.HexNumber);
			}
			return long.Parse(value);
		}
		catch (Exception)
		{
			return 0L;
		}
	}

	public static ulong ParseULong(string value)
	{
		try
		{
			if (string.IsNullOrEmpty(value))
			{
				return 0uL;
			}
			if (value.ToLower().StartsWith("0x"))
			{
				return ulong.Parse(value.Substring(2), NumberStyles.HexNumber);
			}
			return ulong.Parse(value);
		}
		catch (Exception)
		{
			return 0uL;
		}
	}

	public static string[] ParseStrings(string value)
	{
		if (value == null)
		{
			return new string[0];
		}
		value = value.Replace(";", ",");
		string[] array = value.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = array[i].Trim();
		}
		return array;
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
			stringBuilder.Append(value);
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

	public static byte ParseByteHex(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0;
		}
		try
		{
			if (value.ToLower().StartsWith("0x"))
			{
				return byte.Parse(value.Substring(2), NumberStyles.HexNumber);
			}
			return byte.Parse(value, NumberStyles.HexNumber);
		}
		catch (Exception)
		{
			return 0;
		}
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

	public static string RemoveStr(string originStr, string removeStr)
	{
		string result = "";
		try
		{
			int num = originStr.IndexOf(removeStr);
			int length = originStr.Length;
			int length2 = removeStr.Length;
			if (num >= 0)
			{
				result = originStr.Substring(0, num) + originStr.Substring(num + length2, length - num - length2);
			}
		}
		catch (Exception ex)
		{
			result = "Error : Aicaca.Com.String.RemoveStr " + ex.Message.ToString();
		}
		return result;
	}

	public static string ReplaceStr(string originStr, string feedStr, string returnStr)
	{
		string text = originStr;
		int num = -1;
		int length = feedStr.Length;
		try
		{
			while ((num = text.IndexOf(feedStr, num + 1)) != -1)
			{
				text = text.Substring(0, num) + returnStr + text.Substring(num + length);
			}
		}
		catch (Exception ex)
		{
			text = "Error : Aicaca.Com.String.ReplaceStr " + ex.Message.ToString();
		}
		return text;
	}

	public static string RemoveLast(string strSource, string strRemove)
	{
		try
		{
			if (strSource.IndexOf(strRemove) < 0)
			{
				throw new Exception("源字符串中不包含删除字符串！");
			}
			string result = strSource;
			int length = strSource.Length;
			int length2 = strRemove.Length;
			int startIndex = length - length2;
			string text = strSource.Substring(startIndex);
			if (text.ToUpper() == strRemove.ToUpper())
			{
				result = strSource.Remove(startIndex, length2);
			}
			return result;
		}
		catch
		{
			return strSource;
		}
	}

	public static string DeleteUnVisibleChar(string strSource)
	{
		StringBuilder stringBuilder = new StringBuilder(131);
		for (int i = 0; i < strSource.Length; i++)
		{
			int num = strSource[i];
			if (num >= 16)
			{
				stringBuilder.Append(strSource[i].ToString());
			}
		}
		return stringBuilder.ToString();
	}

	public static string GetArrayString(string[] stringArray)
	{
		string text = null;
		for (int i = 0; i < stringArray.Length; i++)
		{
			text += stringArray[i];
		}
		return text;
	}

	public static string Encode(string strSource)
	{
		string text = strSource;
		if (text.Length > 0)
		{
			text = text.Replace("&", "&amp;");
			text = text.Replace("'", "''");
			text = text.Replace("\"", "&quot;");
			text = text.Replace(" ", "&nbsp;");
			text = text.Replace("<", "&lt;");
			text = text.Replace(">", "&gt;");
			text = text.Replace("\n", "<br>");
		}
		return text;
	}

	public static string Decode(string strSource)
	{
		string text = strSource;
		if (text.Length > 0)
		{
			text = text.Replace("<br>", "\n");
			text = text.Replace("&gt;", ">");
			text = text.Replace("&lt;", "<");
			text = text.Replace("&nbsp;", " ");
			text = text.Replace("&quot;", "\"");
		}
		return text;
	}

	public static string DelHtml(string strSource)
	{
		Regex regex = new Regex("</{0,1}(.*)>");
		return regex.Replace(strSource, "");
	}

	public static string Encrypt(string strSource)
	{
		byte[] bytes = Encoding.Default.GetBytes(strSource);
		SHA1 sHA = SHA1.Create();
		byte[] bytes2 = sHA.ComputeHash(bytes);
		char[] chars = Encoding.Default.GetChars(bytes2);
		string text = "";
		char[] array = chars;
		foreach (char c in array)
		{
			text += c;
		}
		return text;
	}

	public static string GenerateRandom(int intLen)
	{
		char[] array = new char[62]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j',
			'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't',
			'u', 'v', 'w', 'x', 'y', 'z', 'A', 'B', 'C', 'D',
			'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N',
			'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X',
			'Y', 'Z'
		};
		StringBuilder stringBuilder = new StringBuilder(62);
		Random random = new Random();
		for (int i = 0; i < intLen; i++)
		{
			stringBuilder.Append(array[random.Next(62)]);
		}
		return stringBuilder.ToString();
	}

	public static int GetByteCount(string strTmp)
	{
		int num = 0;
		for (int i = 0; i < strTmp.Length; i++)
		{
			num = ((Encoding.UTF8.GetByteCount(strTmp.Substring(i, 1)) != 3) ? (num + 1) : (num + 2));
		}
		return num;
	}

	public static int GetByteIndex(int intIns, string strTmp)
	{
		int num = 0;
		if (strTmp.Trim() == "")
		{
			return intIns;
		}
		for (int i = 0; i < strTmp.Length; i++)
		{
			num = ((Encoding.UTF8.GetByteCount(strTmp.Substring(i, 1)) != 3) ? (num + 1) : (num + 2));
			if (num >= intIns)
			{
				num = i + 1;
				break;
			}
		}
		return num;
	}

	public static string ToRMB(string strSource)
	{
		string text = strSource;
		string text2 = "";
		text = text.Replace("-", "");
		if (text.IndexOf(".") > -1)
		{
			if (text.Length == text.IndexOf(".") + 2)
			{
				text += "0";
			}
			int num = int.Parse(text.Substring(0, text.IndexOf(".")));
			if (text.Substring(text.IndexOf(".") + 1, 2) == "00")
			{
				return ToInt(num.ToString()) + "元整";
			}
			return ToInt(num.ToString()) + "元" + ToDot(text.Substring(text.IndexOf(".") + 1, 2));
		}
		return ToInt(text) + "元整";
	}

	public static string GetChineseSpell(string strText)
	{
		int length = strText.Length;
		string text = "";
		for (int i = 0; i < length; i++)
		{
			text += getSpell(strText.Substring(i, 1));
		}
		return text;
	}

	public static string getSpell(string cnChar)
	{
		byte[] bytes = Encoding.Default.GetBytes(cnChar);
		if (bytes.Length > 1)
		{
			int num = bytes[0];
			int num2 = bytes[1];
			int num3 = (num << 8) + num2;
			int[] array = new int[26]
			{
				45217, 45253, 45761, 46318, 46826, 47010, 47297, 47614, 48119, 48119,
				49062, 49324, 49896, 50371, 50614, 50622, 50906, 51387, 51446, 52218,
				52698, 52698, 52698, 52980, 53689, 54481
			};
			for (int i = 0; i < 26; i++)
			{
				int num4 = 55290;
				if (i != 25)
				{
					num4 = array[i + 1];
				}
				if (array[i] <= num3 && num3 < num4)
				{
					byte[] array2 = new byte[1] { (byte)(65 + i) };
					return Encoding.Default.GetString(array2, 0, array2.Length);
				}
			}
			return "*";
		}
		return cnChar;
	}

	private static char ToNum(char x)
	{
		string text = "零壹贰叁肆伍陆柒捌玖";
		string text2 = "0123456789";
		return text[text2.IndexOf(x)];
	}

	private static string ChangeInt(string x)
	{
		string[] array = new string[4] { "", "拾", "佰", "仟" };
		string text = "";
		int num;
		for (num = x.Length - 1; num >= 0; num--)
		{
			text = ((x[num] != '0') ? (ToNum(x[num]) + array[x.Length - 1 - num] + text) : (ToNum(x[num]) + text));
		}
		while ((num = text.IndexOf("零零")) != -1)
		{
			text = text.Remove(num, 1);
		}
		if (text[text.Length - 1] == '零' && text.Length > 1)
		{
			text = text.Remove(text.Length - 1, 1);
		}
		if (text.Length >= 2 && text.Substring(0, 2) == "壹拾")
		{
			text = text.Remove(0, 1);
		}
		return text;
	}

	private static string ToInt(string x)
	{
		int length = x.Length;
		string text;
		if (length <= 4)
		{
			text = ChangeInt(x);
		}
		else if (length <= 8)
		{
			text = ChangeInt(x.Substring(0, length - 4)) + "万";
			string text2 = ChangeInt(x.Substring(length - 4, 4));
			text = ((text2.IndexOf("仟") != -1 || !(text2 != "")) ? (text + text2) : (text + "零" + text2));
		}
		else
		{
			text = ChangeInt(x.Substring(0, length - 8)) + "亿";
			string text2 = ChangeInt(x.Substring(length - 8, 4));
			text = ((text2.IndexOf("仟") != -1 || !(text2 != "")) ? (text + text2) : (text + "零" + text2));
			text += "万";
			text2 = ChangeInt(x.Substring(length - 4, 4));
			text = ((text2.IndexOf("仟") != -1 || !(text2 != "")) ? (text + text2) : (text + "零" + text2));
		}
		int num;
		if ((num = text.IndexOf("零万")) != -1)
		{
			text = text.Remove(num + 1, 1);
		}
		while ((num = text.IndexOf("零零")) != -1)
		{
			text = text.Remove(num, 1);
		}
		if (text[text.Length - 1] == '零' && text.Length > 1)
		{
			text = text.Remove(text.Length - 1, 1);
		}
		return text;
	}

	private static string ToDot(string x)
	{
		string text = "";
		string text2 = "角分";
		if (x.Length > 2)
		{
			x = x.Substring(0, 2);
		}
		for (int i = 0; i < x.Length; i++)
		{
			text = text + ToNum(x[i]) + text2.Substring(i, 1);
		}
		if (text.IndexOf("零角") > -1)
		{
			text = text.Substring(2, 2);
		}
		if (text.IndexOf("零分") > -1)
		{
			text = text.Substring(0, 2);
		}
		return text;
	}
}
