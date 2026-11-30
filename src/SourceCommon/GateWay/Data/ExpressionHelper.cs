using System;

namespace SunEyeVision.SourceCommon.GateWay.Data.Common;

public static class ExpressionHelper
{
	public static string RpnExp(string exp)
	{
		string text = "";
		char[] array = new char[exp.Length];
		int num = -1;
		for (int i = 0; i < exp.Length; i++)
		{
			char c = exp[i];
			switch (c)
			{
			case '!':
			case '<':
			case '=':
			case '>':
				while (num >= 0)
				{
					char c3 = array[num--];
					if (c3 == '(')
					{
						array[++num] = c3;
						break;
					}
					text += c3;
				}
				array[++num] = c;
				if (i + 1 < exp.Length && exp[i + 1] == '=')
				{
					array[num] = '=';
					array[++num] = c;
					i++;
				}
				text += " ";
				break;
			case '&':
			case '|':
				while (num >= 0)
				{
					char c5 = array[num--];
					if (c5 == '(')
					{
						array[++num] = c5;
						break;
					}
					text += c5;
				}
				array[++num] = c;
				if (i + 1 < exp.Length && exp[i + 1] == c)
				{
					array[num] = c;
					array[++num] = c;
					i++;
				}
				text += " ";
				break;
			case '+':
			case '-':
				while (num >= 0)
				{
					char c6 = array[num--];
					if (c6 == '(')
					{
						array[++num] = c6;
						break;
					}
					if (c6 == '>' || c6 == '<' || ((c6 == '!' || c6 == '=') && num >= 0 && array[num] == '='))
					{
						array[++num] = c6;
						break;
					}
					text += c6;
				}
				array[++num] = c;
				text += " ";
				break;
			case '*':
			case '/':
				while (num >= 0)
				{
					char c4 = array[num--];
					if (c4 == '(')
					{
						array[++num] = c4;
						break;
					}
					if (c4 == '+' || c4 == '-')
					{
						array[++num] = c4;
						break;
					}
					text += c4;
				}
				array[++num] = c;
				text += " ";
				break;
			case '(':
				array[++num] = c;
				text += " ";
				break;
			case ')':
				while (num >= 0)
				{
					char c2 = array[num--];
					if (c2 == '(')
					{
						break;
					}
					text += c2;
				}
				text += " ";
				break;
			default:
				text += c;
				break;
			case ' ':
				break;
			}
		}
		while (num >= 0)
		{
			text += array[num--];
		}
		return text;
	}

	public static object GetValueByRpn(string rpnExp)
	{
		object[] array = new object[rpnExp.Length];
		object obj = null;
		bool flag = false;
		bool flag2 = false;
		int num = -1;
		string text = "";
		for (int i = 0; i < rpnExp.Length; i++)
		{
			char c = rpnExp[i];
			string text2 = ((i + 1 < rpnExp.Length) ? rpnExp.Substring(i, 2) : "");
			string text3 = ((i + 3 < rpnExp.Length) ? rpnExp.Substring(i, 4) : "");
			string text4 = ((i + 4 < rpnExp.Length) ? rpnExp.Substring(i, 5) : "");
			if (!flag2)
			{
				if ((c >= '0' && c <= '9') || c == '.')
				{
					flag = true;
					text += c;
				}
				if (text3.ToLower() == "true")
				{
					text = "true";
					i += 3;
					c = rpnExp[i];
				}
				if (text4.ToLower() == "false")
				{
					text = "false";
					i += 4;
					c = rpnExp[i];
				}
			}
			if (c == '"')
			{
				if (!flag)
				{
					flag2 = !flag2;
					if (!flag2 && text != "")
					{
						array[++num] = text;
						text = "";
					}
				}
				else
				{
					flag = false;
				}
			}
			else if (flag2)
			{
				text += c;
			}
			if (!flag2 && (c == ' ' || i == rpnExp.Length - 1) && text != "")
			{
				if (text == "true" || text == "false")
				{
					array[++num] = Convert.ToBoolean(text);
				}
				else
				{
					array[++num] = Convert.ToDouble(text);
					flag = false;
				}
				text = "";
			}
			if (text2 == "&&" || text2 == "||")
			{
				if (text != "")
				{
					array[++num] = Convert.ToBoolean(text);
					text = "";
				}
				object obj2 = array[num--];
				if (array[num--] is bool flag3 && obj2 is bool flag4)
				{
					string text5 = text2;
					string text6 = text5;
					if (!(text6 == "&&"))
					{
						if (text6 == "||")
						{
							obj = flag3 | flag4;
							i++;
						}
					}
					else
					{
						obj = flag3 & flag4;
						i++;
					}
					array[++num] = obj;
				}
			}
			if (c == '>' || c == '<' || c == '!' || c == '=')
			{
				if (text != "")
				{
					array[++num] = Convert.ToDouble(text);
					text = "";
				}
				object obj2 = array[num--];
				object obj3 = array[num--];
				if (obj3 is string strA && obj2 is string strB)
				{
					switch (c)
					{
					case '>':
						if (text2 == ">=")
						{
							obj = string.Compare(strA, strB) >= 0;
							i++;
						}
						else
						{
							obj = string.Compare(strA, strB) > 0;
						}
						break;
					case '<':
						if (text2 == "<=")
						{
							obj = string.Compare(strA, strB) <= 0;
							i++;
						}
						else
						{
							obj = string.Compare(strA, strB) < 0;
						}
						break;
					case '!':
						if (text2 == "!=")
						{
							obj = string.Compare(strA, strB) != 0;
							i++;
							break;
						}
						throw new Exception("! " + i);
					case '=':
						if (text2 == "==")
						{
							obj = string.Compare(strA, strB) == 0;
							i++;
							break;
						}
						throw new Exception("= " + i);
					}
					array[++num] = obj;
				}
				if (obj3 is double num2 && obj2 is double num3)
				{
					switch (c)
					{
					case '>':
						if (text2 == ">=")
						{
							obj = num2 >= num3;
							i++;
						}
						else
						{
							obj = num2 > num3;
						}
						break;
					case '<':
						if (text2 == "<=")
						{
							obj = num2 <= num3;
							i++;
						}
						else
						{
							obj = num2 < num3;
						}
						break;
					case '!':
						if (text2 == "!=")
						{
							obj = num2 != num3;
							i++;
							break;
						}
						throw new Exception("! " + i);
					case '=':
						if (text2 == "==")
						{
							obj = num2 == num3;
							i++;
							break;
						}
						throw new Exception("= " + i);
					}
					array[++num] = obj;
				}
			}
			if (c == '+' || c == '-' || c == '*' || c == '/')
			{
				if (text != "")
				{
					array[++num] = Convert.ToDouble(text);
					text = "";
				}
				object obj2 = array[num--];
				if (array[num--] is double num4 && obj2 is double num5)
				{
					obj = c switch
					{
						'+' => (object)(num4 + num5), 
						'-' => num4 - num5, 
						'*' => num4 * num5, 
						'/' => num4 / num5, 
						_ => 0, 
					};
				}
				array[++num] = obj;
			}
		}
		return array[num--];
	}
}
