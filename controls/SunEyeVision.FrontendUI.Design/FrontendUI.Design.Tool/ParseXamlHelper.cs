using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace SunEyeVision.FrontendUI.Design.Tool;

internal class ParseXamlHelper
{
	private static readonly object synObject = new object();

	private static ParseXamlHelper _instance = null;

	public static ParseXamlHelper Instance
	{
		get
		{
			if (_instance == null)
			{
				lock (synObject)
				{
					if (_instance == null)
					{
						_instance = new ParseXamlHelper();
					}
				}
			}
			return _instance;
		}
	}

	private ParseXamlHelper()
	{
	}

	public XamlNode ParseXamlNode(string strSrc)
	{
		if (string.IsNullOrEmpty(strSrc))
		{
			return null;
		}
		XamlNode xamlNode = new XamlNode();
		strSrc = strSrc.TrimEnd(' ').TrimStart(' ');
		char value = '<';
		char value2 = '>';
		int num = strSrc.IndexOf(value);
		if (num != -1)
		{
			string nodeName = getNodeName(strSrc);
			int num2 = strSrc.IndexOf(value2);
			string xamlPropertyTextA = "";
			if (num2 != -1)
			{
				xamlPropertyTextA = strSrc.Substring(num, num2 - num + 1);
				if (isNodeHasNoContent(strSrc, num))
				{
					xamlNode.NodeNameA = nodeName;
					xamlNode.XamlPropertyTextA = xamlPropertyTextA;
					return xamlNode;
				}
				int nodeEndIndex = getNodeEndIndex(strSrc, nodeName);
				string text = getNodeChildContent(strSrc, num2, nodeEndIndex, nodeName);
				string nodeName2 = getNodeName(text);
				while (nodeName2 != "")
				{
					int nodeEndIndex2 = getNodeEndIndex(text, nodeName2);
					string text2 = text.Substring(0, nodeEndIndex2);
					xamlNode.ChildNodeA.Add(ParseXamlNode(text2));
					text = text.Substring(text2.Length);
					nodeName2 = getNodeName(text);
				}
			}
			xamlNode.NodeNameA = nodeName;
			xamlNode.XamlPropertyTextA = xamlPropertyTextA;
		}
		return xamlNode;
	}

	public string GetLayoutXaml(string strSrc)
	{
		XamlNode xamlNode = ParseXamlNode(strSrc);
		StringBuilder stringBuilder = new StringBuilder();
		if (xamlNode != null)
		{
			GetLayoutXaml(xamlNode, stringBuilder);
		}
		return stringBuilder.ToString();
	}

	private void GetLayoutXaml(XamlNode node, StringBuilder sb)
	{
		if (node == null)
		{
			return;
		}
		string[] source = new string[5] { "controls:Root", "controls:Root.ColumnDefinitions", "ColumnDefinition", "controls:Root.RowDefinitions", "RowDefinition" };
		if (source.Contains(node.NodeNameA))
		{
			sb.Append(node.XamlPropertyTextA);
		}
		foreach (XamlNode item in node.ChildNodeA)
		{
			if (source.Contains(item.NodeNameA))
			{
				if (item.ChildNodeA.Count > 0)
				{
					GetLayoutXaml(item, sb);
				}
				else
				{
					sb.Append(item.XamlPropertyTextA);
				}
			}
		}
		if (source.Contains(node.NodeNameA) && !isNodeHasNoContent(node.XamlPropertyTextA, 0))
		{
			string value = "</" + node.NodeNameA + ">";
			sb.Append(value);
		}
	}

	private string getNodeChildContent(string strSrc, int nNodeDefineEndIndex, int nNodeEndIndex, string strNodeName)
	{
		string text = "</" + strNodeName + ">";
		return strSrc.Substring(nNodeDefineEndIndex + 1, nNodeEndIndex - nNodeDefineEndIndex - 1 - text.Length);
	}

	private string getNodeName(string strSrc)
	{
		if (string.IsNullOrEmpty(strSrc))
		{
			return "";
		}
		char value = '<';
		int num = strSrc.IndexOf(value);
		if (num != -1)
		{
			Regex regex = new Regex("[ >]");
			Match match = regex.Match(strSrc);
			int index = match.Index;
			return strSrc.Substring(num + 1, index - num - 1);
		}
		return "";
	}

	private List<int> getMatchStringIndex(string strSrc, string strMatch, char[] varches = null)
	{
		string text = strMatch;
		if (varches != null)
		{
			text += "[";
			foreach (char c in varches)
			{
				text += c;
			}
			text += "]";
		}
		MatchCollection matchCollection = Regex.Matches(strSrc, text);
		List<int> list = new List<int>();
		foreach (Match item in matchCollection)
		{
			list.Add(item.Index);
		}
		return list;
	}

	private bool isNodeHasNoContent(string strSrc, int nNodeStart, out int nNodeDefineEndIndex)
	{
		char value = '>';
		nNodeDefineEndIndex = strSrc.IndexOf(value, nNodeStart);
		if (nNodeDefineEndIndex != -1 && strSrc[nNodeDefineEndIndex - 1] == '/')
		{
			return true;
		}
		return false;
	}

	private bool isNodeHasNoContent(string strSrc, int nNodeStart)
	{
		int nNodeDefineEndIndex;
		return isNodeHasNoContent(strSrc, nNodeStart, out nNodeDefineEndIndex);
	}

	private int getNodeEndIndex(string strSrc, string strNodeName)
	{
		string strMatch = "<" + strNodeName;
		List<int> matchStringIndex = getMatchStringIndex(strSrc, strMatch, new char[2] { ' ', '>' });
		if (matchStringIndex.Count > 0)
		{
			if (isNodeHasNoContent(strSrc, matchStringIndex[0], out var nNodeDefineEndIndex))
			{
				return nNodeDefineEndIndex + 1;
			}
			string text = "</" + strNodeName + ">";
			List<int> matchStringIndex2 = getMatchStringIndex(strSrc, text);
			List<int> list = matchStringIndex.Where((int t) => !isNodeHasNoContent(strSrc, t)).ToList();
			if (list.Count != matchStringIndex2.Count)
			{
				return -1;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (int item in matchStringIndex2)
			{
				int num = int.MaxValue;
				int num2 = -1;
				foreach (int item2 in list)
				{
					if (!dictionary.Values.Contains(item2) && item > item2)
					{
						int num3 = item - item2;
						if (num3 < num)
						{
							num = num3;
							num2 = item2;
						}
					}
				}
				dictionary[item] = num2;
				if (num2 == list[0])
				{
					return item + text.Length;
				}
			}
		}
		return -1;
	}
}
