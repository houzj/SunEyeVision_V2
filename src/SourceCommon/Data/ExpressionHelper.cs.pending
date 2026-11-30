using System;
using System.Data;
using System.Text.RegularExpressions;

namespace SunEyeVision.SourceCommon.Data.Common;

public static class ExpressionHelper
{
	private static DataTable dataTable = new DataTable();

	public static string RpnExp(string exp)
	{
		if (exp.Contains("=="))
		{
			return exp.Replace("==", "=");
		}
		return exp;
	}

	public static object GetValueByRpn(string rpnExp)
	{
		if (rpnExp.Contains("\""))
		{
			MatchCollection matchCollection = Regex.Matches(rpnExp, "[\"'](.*?)[\"']");
			if (matchCollection.Count != 2)
			{
				if (matchCollection.Count == 1)
				{
					throw new Exception("字符串只能和字符串计算,请保证左右都是字符串");
				}
				throw new Exception("字符串只能比较两个");
			}
			bool flag = true;
			for (int i = 0; i < matchCollection.Count; i++)
			{
				flag &= double.TryParse(matchCollection[i].Value.Replace("\"", ""), out var _);
			}
			if (!flag)
			{
				string text = rpnExp.Replace(matchCollection[0].Value, "").Replace(matchCollection[1].Value, "");
				if (text != "=")
				{
					throw new Exception("非数字的字符串只能比较是否相等");
				}
				return matchCollection[0].Value == matchCollection[1].Value;
			}
			rpnExp = rpnExp.Replace("\"", "");
		}
		return dataTable.Compute(rpnExp, null);
	}
}
