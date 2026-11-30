using System.Text;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class IPAddrConvert
{
	/// <summary>
	/// Int转Ip地址
	/// </summary>
	/// <param name="ipInt"></param>
	/// <returns></returns>
	public static string IntToString(long ipInt)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((ipInt >> 24) & 0xFF).Append(".");
		stringBuilder.Append((ipInt >> 16) & 0xFF).Append(".");
		stringBuilder.Append((ipInt >> 8) & 0xFF).Append(".");
		stringBuilder.Append(ipInt & 0xFF);
		return stringBuilder.ToString();
	}

	/// <summary>
	/// Ip转Int
	/// </summary>
	/// <param name="ip"></param>
	/// <returns></returns>
	public static uint StringToInt(string ip)
	{
		char[] separator = new char[1] { '.' };
		string[] array = ip.Split(separator);
		return (uint.Parse(array[0]) << 24) | (uint.Parse(array[1]) << 16) | (uint.Parse(array[2]) << 8) | uint.Parse(array[3]);
	}
}
