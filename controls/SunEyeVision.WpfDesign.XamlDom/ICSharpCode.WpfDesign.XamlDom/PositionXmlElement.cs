using System;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// XML Element with line/column information.
/// </summary>
public class PositionXmlElement : XmlElement, IXmlLineInfo
{
	private PositionXmlDocument positionXmlDocument;

	private XamlElementLineInfo xamlElementLineInfo;

	/// <summary>
	/// Gets the line number.
	/// </summary>
	public int LineNumber => xamlElementLineInfo.LineNumber;

	/// <summary>
	/// Gets the line position (column).
	/// </summary>
	public int LinePosition => xamlElementLineInfo.LinePosition;

	/// <summary>
	/// Get the XamlElementLineInfo
	/// </summary>
	public XamlElementLineInfo XamlElementLineInfo => xamlElementLineInfo;

	internal PositionXmlElement(string prefix, string localName, string namespaceURI, PositionXmlDocument doc, IXmlLineInfo lineInfo)
		: base(prefix, localName, namespaceURI, doc)
	{
		if (lineInfo != null)
		{
			xamlElementLineInfo = new XamlElementLineInfo(lineInfo.LineNumber, lineInfo.LinePosition);
		}
		positionXmlDocument = doc;
	}

	/// <summary>
	/// Gets whether the element has line information.
	/// </summary>
	public bool HasLineInfo()
	{
		return xamlElementLineInfo != null;
	}

	public override void WriteTo(XmlWriter w)
	{
		if (positionXmlDocument.oldWriter != w)
		{
			try
			{
				positionXmlDocument.oldWriter = w;
				positionXmlDocument.lineCnt = 0;
				positionXmlDocument.linePositionPrevious = 0;
				FieldInfo field = w.GetType().GetField("xmlWriter", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null)
				{
					object value = field.GetValue(w);
					if (value != null)
					{
						PropertyInfo property = value.GetType().GetProperty("InnerWriter", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
						if (property != null)
						{
							object value2 = property.GetValue(value, null);
							FieldInfo field2 = value2.GetType().GetField("bufChars", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
							FieldInfo field3 = value2.GetType().GetField("contentPos", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
							FieldInfo field4 = value2.GetType().GetField("bufPos", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
							FieldInfo field5 = value2.GetType().GetField("writer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
							if (field5 != null)
							{
								object value3 = field5.GetValue(value2);
								FieldInfo fieldInfo = value3?.GetType().GetField("_sb", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
								if (fieldInfo != null)
								{
									positionXmlDocument.writerSb = fieldInfo.GetValue(value3) as StringBuilder;
								}
							}
							positionXmlDocument.bufGetter = Expression.Lambda<Func<char[]>>(Expression.Field(Expression.Constant(value2), field2), new ParameterExpression[0]).Compile();
							positionXmlDocument.contentPosFieldGetter = Expression.Lambda<Func<int>>(Expression.Field(Expression.Constant(value2), field3), new ParameterExpression[0]).Compile();
							positionXmlDocument.buffPosGetter = Expression.Lambda<Func<int>>(Expression.Field(Expression.Constant(value2), field4), new ParameterExpression[0]).Compile();
						}
					}
				}
			}
			catch (NullReferenceException)
			{
			}
			catch (Exception)
			{
			}
		}
		if (positionXmlDocument.bufGetter != null && positionXmlDocument.buffPosGetter != null && positionXmlDocument.writerSb != null)
		{
			try
			{
				char[] array = positionXmlDocument.bufGetter();
				int num = positionXmlDocument.buffPosGetter();
				for (int num2 = num; num2 >= positionXmlDocument.lastCharacterPos; num2--)
				{
					if (array[num2] == '\n')
					{
						positionXmlDocument.lineCnt++;
					}
				}
				xamlElementLineInfo = new XamlElementLineInfo(positionXmlDocument.lineCnt + 1, num + 1 + positionXmlDocument.writerSb.Length);
				if (array[num - 1] != '>')
				{
					xamlElementLineInfo.LinePosition++;
				}
				xamlElementLineInfo.Position = num + positionXmlDocument.writerSb.Length;
			}
			catch (Exception)
			{
			}
		}
		base.WriteTo(w);
		if (positionXmlDocument.bufGetter != null && positionXmlDocument.buffPosGetter != null && positionXmlDocument.writerSb != null)
		{
			try
			{
				int num3 = positionXmlDocument.buffPosGetter();
				xamlElementLineInfo.Length = num3 + positionXmlDocument.writerSb.Length - xamlElementLineInfo.Position;
			}
			catch (Exception)
			{
			}
		}
	}
}
