using System;
using System.Net;

namespace SunEyeVision.SourceCommon.BaseLog.Util.TypeConverters;

internal class IPAddressConverter : IConvertFrom
{
	private static readonly char[] validIpAddressChars = new char[27]
	{
		'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
		'a', 'b', 'c', 'd', 'e', 'f', 'A', 'B', 'C', 'D',
		'E', 'F', 'x', 'X', '.', ':', '%'
	};

	public bool CanConvertFrom(Type sourceType)
	{
		return sourceType == typeof(string);
	}

	public object ConvertFrom(object source)
	{
		if (source is string { Length: >0 } text)
		{
			try
			{
				if (IPAddress.TryParse(text, out var address))
				{
					return address;
				}
				IPHostEntry hostEntry = Dns.GetHostEntry(text);
				if (hostEntry != null && hostEntry.AddressList != null && hostEntry.AddressList.Length != 0 && hostEntry.AddressList[0] != null)
				{
					return hostEntry.AddressList[0];
				}
			}
			catch (Exception innerException)
			{
				throw ConversionNotSupportedException.Create(typeof(IPAddress), source, innerException);
			}
		}
		throw ConversionNotSupportedException.Create(typeof(IPAddress), source);
	}
}
