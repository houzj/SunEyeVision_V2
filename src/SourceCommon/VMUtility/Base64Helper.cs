using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using SunEyeVision.SourceCommon.UtilSpace;

namespace SunEyeVision.SourceCommon.VMUtility;

public static class Base64Helper
{
	public static int ByteCount(this string input)
	{
		if (!string.IsNullOrEmpty(input))
		{
			return ByteUtil.DefaultEncode.GetByteCount(input) + 1;
		}
		return 0;
	}

	public static byte[] Base64ToBytes(this string base64)
	{
		if (string.IsNullOrEmpty(base64))
		{
			return null;
		}
		try
		{
			char[] array = base64.ToCharArray();
			return Convert.FromBase64CharArray(array, 0, array.Length);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static byte[] Base64ToBytesUTF8(this string base64)
	{
		string text = base64.Base64StringToString();
		if (!string.IsNullOrEmpty(text))
		{
			return Encoding.UTF8.GetBytes(text);
		}
		return null;
	}

	public static string GetMd5(this string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(1);
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		using (MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider())
		{
			byte[] array = mD5CryptoServiceProvider.ComputeHash(bytes);
			foreach (byte b in array)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
		}
		return stringBuilder.ToString();
	}

	public static string GetMd5(this MemoryStream input)
	{
		if (input == null || input.Length == 0L)
		{
			return string.Empty;
		}
		return input.GetBuffer().GetMd5();
	}

	public static string GetMd5(this byte[] buffer)
	{
		if (buffer == null || buffer.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(1);
		using (MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider())
		{
			byte[] array = mD5CryptoServiceProvider.ComputeHash(buffer, 0, buffer.Length);
			foreach (byte b in array)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
		}
		return stringBuilder.ToString();
	}

	public static string String2Base64(this string input)
	{
		if (!string.IsNullOrEmpty(input))
		{
			return ByteUtil.DefaultEncode.GetBytes(input).Bytes2Base64();
		}
		return string.Empty;
	}

	public static string DefaultString2Base64(this string input)
	{
		if (!string.IsNullOrEmpty(input))
		{
			return Encoding.Default.GetBytes(input).Bytes2Base64();
		}
		return string.Empty;
	}

	public static string Bytes2Base64(this byte[] buffer)
	{
		if (buffer == null)
		{
			return string.Empty;
		}
		return Convert.ToBase64String(buffer);
	}

	public static string Base64StringToString(this string base64)
	{
		if (string.IsNullOrEmpty(base64))
		{
			return string.Empty;
		}
		try
		{
			byte[] bytes = Convert.FromBase64String(base64);
			return ByteUtil.DefaultEncode.GetString(bytes);
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	public static string Base64DefaultStringToString(this string base64)
	{
		if (string.IsNullOrEmpty(base64))
		{
			return string.Empty;
		}
		try
		{
			byte[] bytes = Convert.FromBase64String(base64);
			return Encoding.Default.GetString(bytes);
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	public static string Base64UTF8StringToString(this string base64)
	{
		if (string.IsNullOrEmpty(base64))
		{
			return string.Empty;
		}
		try
		{
			byte[] bytes = Convert.FromBase64String(base64);
			return Encoding.UTF8.GetString(bytes);
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}
}
