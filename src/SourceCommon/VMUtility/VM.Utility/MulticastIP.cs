using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace SunEyeVision.SourceCommon.VMUtility;

public sealed class MulticastIP
{
	private static readonly MulticastIP instance;

	private List<string> _multicastIPList = new List<string>();

	private List<int> _multiPortsList = new List<int>();

	public static MulticastIP Instance => instance;

	public List<string> MulticastIPList
	{
		get
		{
			return _multicastIPList;
		}
		set
		{
			if (_multicastIPList != value)
			{
				_multicastIPList = value;
			}
		}
	}

	public List<int> MultiPortsList
	{
		get
		{
			return _multiPortsList;
		}
		set
		{
			if (_multiPortsList != value)
			{
				_multiPortsList = value;
			}
		}
	}

	static MulticastIP()
	{
		instance = new MulticastIP();
	}

	private MulticastIP()
	{
	}

	public int GetPort()
	{
		Random random = new Random();
		int minValue = 1024;
		int num = 49151;
		int randomValue = random.Next(minValue, num + 1);
		if (_multiPortsList.Any((int x) => x == randomValue))
		{
			return GetPort();
		}
		_multiPortsList.Add(randomValue);
		return randomValue;
	}

	public string IpSite()
	{
		Random random = new Random();
		string ipStr = "";
		for (int i = 0; i <= 3; i++)
		{
			string text = random.Next(0, 255).ToString();
			if (i == 0)
			{
				string text2 = "239";
				ipStr += (text2 + ".").ToString();
			}
			else if (i < 3)
			{
				ipStr += (text + ".").ToString();
			}
			else
			{
				ipStr += text.ToString();
			}
		}
		if (_multicastIPList.Any((string x) => x == ipStr))
		{
			return IpSite();
		}
		_multicastIPList.Add(ipStr);
		if (Regex.IsMatch(ipStr, "2(([2][4-9])|3[0-9])(.([0-9]|[0-9]{2}|1[0-9]{2}|2[0-5]{2})){2}(.(1[0-9]{2}|2[0-5]{2}|[0-9]{2}|[1-9]))"))
		{
			return ipStr;
		}
		return "";
	}
}
