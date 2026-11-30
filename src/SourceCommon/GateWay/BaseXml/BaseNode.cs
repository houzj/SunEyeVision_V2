using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using System.Xml;
using System.Xml.Linq;
using SunEyeVision.SourceCommon.GateWay.Util;
using SunEyeVision.SourceCommon.GateWay.Util.Reflection;
using SunEyeVision.SourceCommon.GateWay.Util.Security;
using SunEyeVision.SourceCommon.GateWay.Util.Compress;

namespace SunEyeVision.SourceCommon.GateWay.BaseXml;

public class BaseNode : IParentNode, ICloneable
{
	public static string defaultNameSpace = "";

	public static readonly string xmlPath = System.Windows.Forms.Application.StartupPath + "\\config\\";

	protected string nodeName;

	protected IXmlEncrypt xmlEncrypt = AesCryptHelper.GetInstance();

	protected string defaultFileName;

	public NameList PraPropertys = new NameList();

	protected object parentNode;

	private static ThicknessConverter _thicknessConverter = new ThicknessConverter();

	private Type memberType;

	private Type[] types;

	private string themanagerName = null;

	private string thenameSapce;

	private static object syncObj = new object();

	protected object tag;

	public object Tag
	{
		get
		{
			return tag;
		}
		set
		{
			tag = value;
		}
	}

	public bool IsFixedSize => false;

	public bool IsReadOnly => false;

	public object this[int index]
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public int Count => 0;

	public bool IsSynchronized => false;

	public object SyncRoot => null;

	protected BaseNode()
	{
		nodeName = GetType().FullName;
	}

	public virtual BaseNode Init(XmlNode node)
	{
		if (node == null)
		{
			return this;
		}
		nodeName = node.Name;
		if (node.Attributes != null)
		{
			foreach (XmlAttribute attribute in node.Attributes)
			{
				ParseXmlNode(attribute.Name, attribute);
			}
		}
		foreach (XmlNode childNode in node.ChildNodes)
		{
			ParseXmlNode(childNode.Name, childNode);
		}
		return this;
	}

	public virtual void AfterAddedToArray(IList list)
	{
	}

	protected void ParseXmlNode(string name, XmlNode xn)
	{
		if ((xn is XmlElement || xn is XmlAttribute) && (xn is XmlElement || xn is XmlAttribute))
		{
			FieldInfo fieldInfo = null;
			fieldInfo = GetType().GetField(name);
			SetValueByTypeCode(fieldInfo, xn);
		}
	}

	public static object DeepCloneObject(BaseNode instance)
	{
		BaseNode baseNode = null;
		try
		{
			string fullName = instance.GetType().FullName;
			baseNode = ActivatorWrap.CreateInstance(fullName) as BaseNode;
			baseNode.ApplyCloneValues(instance);
		}
		catch (Exception ex)
		{
			throw new Exception("克隆对象出错:" + instance?.ToString() + ":" + ex.Message);
		}
		return baseNode;
	}

	private BaseNode ApplyCloneValues(BaseNode oldObj)
	{
		string empty = string.Empty;
		FieldInfo[] fields = oldObj.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (!fieldInfo.IsStatic && !fieldInfo.IsNotSerialized && !fieldInfo.IsLiteral)
			{
				SetValueByTypeCode(fieldInfo, null, oldObj);
			}
		}
		Init(null);
		return this;
	}

	private void SetObjectValue(FieldInfo field, XmlNode xn, BaseNode oldObj = null, string value_Str = null)
	{
		bool flag = xn == null;
		if (!flag)
		{
			value_Str = xn.InnerText;
		}
		object value;
		if (field.FieldType == typeof(byte[]))
		{
			value = Convert.FromBase64String(value_Str);
			field.SetValue(this, value);
			return;
		}
		try
		{
			value = ActivatorWrap.CreateInstance(field.FieldType);
		}
		catch (Exception ex)
		{
			string message = "解析xml节点异常！字段类型:" + field.FieldType?.ToString() + ":" + ex.Message;
			throw new XmlException(message);
		}
		if (value is BaseNode)
		{
			(value as IParentNode).SetParentNode(this);
			if (flag)
			{
				BaseNode oldObj2 = field.GetValue(oldObj) as BaseNode;
				(value as BaseNode).ApplyCloneValues(oldObj2);
			}
			else
			{
				(value as BaseNode).Init(xn);
			}
			field.SetValue(this, value);
		}
		else if (value is NameList)
		{
			if (flag)
			{
				NameList oldList = field.GetValue(oldObj) as NameList;
				LoadNodeListE(field.Name, oldList, value as IEnumerable);
			}
			else
			{
				LoadNodeListE(xn.Name, xn.ChildNodes, value as IEnumerable);
			}
			field.SetValue(this, value);
		}
		else if (value is ArrayList)
		{
			IEnumerable enumerable = null;
			enumerable = ((!flag) ? xn.ChildNodes : (field.GetValue(oldObj) as IEnumerable));
			if (enumerable == null)
			{
				return;
			}
			string name = field.Name;
			foreach (object item in enumerable)
			{
				string text = (flag ? item.GetType().FullName : (item as XmlNode).Name);
				string text2 = (flag ? item.ToString() : (item as XmlNode).InnerText);
				if (text == name.Substring(0, name.Length - 1))
				{
					(value as ArrayList).Add(text2.Trim());
					continue;
				}
				try
				{
					object obj = ReflectionHelper.CreateInstance(text);
					if (obj is BaseNode)
					{
						if (text2.Length > 0)
						{
							(obj as IParentNode).SetParentNode(this);
							if (flag)
							{
								(obj as BaseNode).ApplyCloneValues(item as BaseNode);
							}
							else
							{
								(obj as BaseNode).Init(item as XmlNode);
							}
							(value as ArrayList).Add(obj);
							if (!flag)
							{
								(obj as BaseNode).AfterAddedToArray(value as ArrayList);
							}
						}
					}
					else
					{
						(value as ArrayList).Add(text2.Trim());
					}
				}
				catch
				{
					(value as ArrayList).Add(text2.Trim());
				}
			}
			field.SetValue(this, value);
		}
		else if (value is IList)
		{
			if (flag)
			{
				IList oldList2 = field.GetValue(oldObj) as IList;
				LoadNodeListE(field.Name, oldList2, value as IList);
			}
			else
			{
				LoadNodeListE(xn.Name, xn.ChildNodes, value as IList);
			}
			field.SetValue(this, value);
		}
		else if (value is Point)
		{
			value = Point.Parse(value_Str);
			field.SetValue(this, value);
		}
		else if (value is PixelFormat)
		{
			string text3 = value_Str;
			string text4 = text3;
			if (!(text4 == "Gray8"))
			{
				if (text4 == "Rgb24")
				{
					value = PixelFormats.Rgb24;
				}
			}
			else
			{
				value = PixelFormats.Gray8;
			}
			field.SetValue(this, value);
		}
		else
		{
			if (!(value is Thickness))
			{
				throw new XmlException("not supported object: " + field.Name);
			}
			field.SetValue(this, _thicknessConverter.ConvertFromString(value_Str));
		}
	}

	public void LoadNodeListE(string nodeName, IEnumerable oldList, IEnumerable theobj)
	{
		themanagerName = nodeName;
		bool flag = !(oldList is XmlNodeList);
		if (oldList == null)
		{
			return;
		}
		foreach (object old in oldList)
		{
			if (!flag && !(old is XmlElement))
			{
				continue;
			}
			string className = (flag ? old.GetType().FullName : (old as XmlNode).Name);
			if (flag)
			{
				CloneSpecialClass(ref className);
			}
			if (className.ToLower().Equals("property"))
			{
				className = "GateWay.Base.Xml.Property";
			}
			else if (!IsSpecialClassName(className))
			{
				if (!className.Contains("."))
				{
					className = defaultNameSpace + "." + className.ToUpper().Substring(0, 1) + className.Substring(1);
				}
				Type type = null;
				try
				{
					type = ReflectionHelper.FindType(className);
				}
				catch (Exception ex)
				{
					System.Windows.Forms.MessageBox.Show(ex.Message);
				}
				if (type == null)
				{
					type = GetInstanceTypeE(className);
					if (type != null)
					{
						className = type.FullName;
					}
				}
			}
			object obj = null;
			if (IsSpecialClassName(className))
			{
				if (flag)
				{
					obj = old;
				}
				else
				{
					string value_Str = (old as XmlElement)?.InnerText;
					ParserSpecialClassByName(className, value_Str, ref obj);
				}
			}
			else
			{
				if (!ActivatorWrap.TypeTable.Contains(className))
				{
					if (!ActivatorWrap.IgnoreUnknown)
					{
						System.Windows.Forms.MessageBox.Show(className + " not exits. ");
					}
					continue;
				}
				obj = ActivatorWrap.CreateInstance(className);
				(obj as IParentNode).SetParentNode(this);
			}
			try
			{
				if (theobj is IList)
				{
					IList list = theobj as IList;
					if (obj is BaseNode)
					{
						if (flag)
						{
							list.Add((obj as BaseNode).ApplyCloneValues(old as BaseNode));
							continue;
						}
						list.Add((obj as BaseNode).Init(old as XmlNode));
						(obj as BaseNode).AfterAddedToArray(list);
					}
					else
					{
						list.Add(obj);
					}
				}
				else
				{
					if (!(theobj is NameList))
					{
						continue;
					}
					NameList nameList = theobj as NameList;
					if (obj is IName)
					{
						if (flag)
						{
							nameList.Add((IName)(obj as BaseNode).ApplyCloneValues(old as BaseNode));
						}
						else
						{
							nameList.Add((IName)(obj as BaseNode).Init(old as XmlNode));
						}
					}
					continue;
				}
			}
			catch (NullReferenceException ex2)
			{
				throw new XmlException(className + " should be IdNameNode class or Init error. " + ex2.Message);
			}
		}
	}

	private void CloneSpecialClass(ref string className)
	{
		switch (className)
		{
		case "System.String":
			className = "s";
			break;
		case "System.Double":
			className = "d";
			break;
		case "System.Int32":
			className = "i";
			break;
		case "System.Single":
			className = "f";
			break;
		}
	}

	private void SaveSpecialClass(StringBuilder sb, object item, int depth, bool IsShort, string blank)
	{
		if (item is string source)
		{
			sb.Append(XmlUtil.GetTab(depth + 1, IsShort)).Append("<s>");
			sb.Append(ReplaceString(source));
			sb.Append("</s>").Append(blank);
		}
		else if (item is double num)
		{
			sb.Append(XmlUtil.GetTab(depth + 1, IsShort)).Append("<d>");
			sb.Append(num.ToString("f6"));
			sb.Append("</d>").Append(blank);
		}
		else if (item is float num2)
		{
			sb.Append(XmlUtil.GetTab(depth + 1, IsShort)).Append("<f>");
			sb.Append(num2.ToString("f6"));
			sb.Append("</f>").Append(blank);
		}
		else if (item is int value)
		{
			sb.Append(XmlUtil.GetTab(depth + 1, IsShort)).Append("<i>");
			sb.Append(value);
			sb.Append("</i>").Append(blank);
		}
	}

	private void ParserSpecialClassByName(string className, string value_Str, ref object obj)
	{
		switch (className)
		{
		case "s":
			obj = value_Str;
			break;
		case "d":
			obj = double.Parse(value_Str);
			break;
		case "f":
			obj = float.Parse(value_Str);
			break;
		case "i":
			obj = int.Parse(value_Str);
			break;
		}
	}

	private bool IsSpecialClassName(string className)
	{
		int result;
		switch (className)
		{
		default:
			result = ((className == "i") ? 1 : 0);
			break;
		case "s":
		case "d":
		case "f":
			result = 1;
			break;
		}
		return (byte)result != 0;
	}

	public void SetValueByTypeCode(FieldInfo field, XmlNode xn, BaseNode oldObj = null)
	{
		string text = null;
		bool flag = xn == null;
		if (flag)
		{
			object obj = null;
			if ((obj = field.GetValue(oldObj)) != null)
			{
				text = obj.ToString();
			}
		}
		else
		{
			text = xn.InnerText;
		}
		if (field == null || field.IsLiteral)
		{
			return;
		}
		TypeCode typeCode = Type.GetTypeCode(field.FieldType);
		if (typeCode == TypeCode.String)
		{
			if (text == null)
			{
				field.SetValue(this, null);
			}
			else
			{
				field.SetValue(this, text.Replace("&nbsp;", " "));
			}
		}
		else
		{
			if (text == null || (text.Length <= 0 && typeCode != TypeCode.Object))
			{
				return;
			}
			switch (typeCode)
			{
			case TypeCode.String:
				field.SetValue(this, text.Replace("&nbsp;", " "));
				break;
			case TypeCode.DateTime:
				try
				{
					string format = "yyyyMMddHHmmss";
					IFormatProvider currentCulture = CultureInfo.CurrentCulture;
					field.SetValue(this, DateTime.ParseExact(text, format, currentCulture));
					break;
				}
				catch
				{
					field.SetValue(this, DateTime.MinValue);
					break;
				}
			case TypeCode.Int32:
				try
				{
					field.SetValue(this, StringUtil.ParseInt(text));
					break;
				}
				catch
				{
					field.SetValue(this, int.MinValue);
					break;
				}
			case TypeCode.Single:
				try
				{
					field.SetValue(this, float.Parse(text));
					break;
				}
				catch
				{
					try
					{
						field.SetValue(this, StringUtil.ParseUInt(text));
						break;
					}
					catch
					{
						field.SetValue(this, float.NaN);
						break;
					}
				}
			case TypeCode.Boolean:
				field.SetValue(this, bool.Parse(text));
				break;
			case TypeCode.Byte:
				field.SetValue(this, StringUtil.ParseByte(text));
				break;
			case TypeCode.Int16:
				try
				{
					field.SetValue(this, StringUtil.ParseShort(text));
					break;
				}
				catch
				{
					field.SetValue(this, short.MinValue);
					break;
				}
			case TypeCode.UInt16:
				try
				{
					field.SetValue(this, StringUtil.ParseUShort(text));
					break;
				}
				catch
				{
					field.SetValue(this, (ushort)0);
					break;
				}
			case TypeCode.UInt32:
				try
				{
					field.SetValue(this, StringUtil.ParseUInt(text));
					break;
				}
				catch
				{
					field.SetValue(this, 0u);
					break;
				}
			case TypeCode.Int64:
				try
				{
					field.SetValue(this, StringUtil.ParseLong(text));
					break;
				}
				catch
				{
					field.SetValue(this, long.MinValue);
					break;
				}
			case TypeCode.UInt64:
				try
				{
					field.SetValue(this, StringUtil.ParseULong(text));
					break;
				}
				catch
				{
					field.SetValue(this, 0uL);
					break;
				}
			case TypeCode.Double:
				try
				{
					field.SetValue(this, double.Parse(text));
					break;
				}
				catch
				{
					try
					{
						field.SetValue(this, StringUtil.ParseUInt(text));
						break;
					}
					catch
					{
						field.SetValue(this, double.NaN);
						break;
					}
				}
			default:
				if (flag)
				{
					SetObjectValue(field, null, oldObj, text);
				}
				else
				{
					SetObjectValue(field, xn);
				}
				break;
			}
		}
	}

	public virtual void SetParentNode(object parentNode)
	{
		this.parentNode = parentNode;
	}

	public object GetParentNode()
	{
		return parentNode;
	}

	public T GetParentNode<T>() where T : BaseNode
	{
		BaseNode baseNode = GetParentNode() as BaseNode;
		while (baseNode != null)
		{
			if (!(baseNode is T result))
			{
				baseNode = baseNode.GetParentNode() as BaseNode;
				continue;
			}
			return result;
		}
		return null;
	}

	public object GetParentNode(uint level)
	{
		if (level < 1)
		{
			throw new ArgumentException("输入参数须大于0");
		}
		IParentNode parentNode = this;
		for (int i = 0; i < level; i++)
		{
			object obj = parentNode.GetParentNode();
			if (obj == null)
			{
				return null;
			}
			parentNode = obj as IParentNode;
		}
		return parentNode;
	}

	private Type GetInstanceTypeE(string className)
	{
		if (types == null)
		{
			types = GetTypes();
		}
		Type[] array = types;
		foreach (Type type in array)
		{
			if (type.Name.ToLower().EndsWith(className.ToLower()))
			{
				return type;
			}
		}
		return null;
	}

	private Type[] GetTypes()
	{
		if (memberType == null)
		{
			memberType = GetMemberType();
		}
		return ReflectionHelper.GetChildTypes(memberType);
	}

	private Type GetMemberType()
	{
		string text = themanagerName[0].ToString().ToUpper() + themanagerName.Substring(1, themanagerName.Length - 2);
		string typeName = thenameSapce + "." + text;
		return ReflectionHelper.FindType(typeName);
	}

	protected void AddOneField(StringBuilder sb, FieldInfo field, int depth, bool IsShort)
	{
		string value = (IsShort ? "" : "\r\n");
		object value2 = field.GetValue(this);
		if (value2 is BaseNode)
		{
			sb.Append((value2 as BaseNode).ToXmlString(depth, field.Name, IsShort));
		}
		else if (value2 is NameList)
		{
			if (value2 != null)
			{
				string name = field.Name;
				sb.Append(ToXmlStringE(depth, value2 as ICollection, name, IsShort));
			}
		}
		else if (value2 is ArrayList)
		{
			if (value2 == null)
			{
				return;
			}
			string name2 = field.Name;
			string name3 = name2.Substring(0, name2.Length - 1);
			sb.Append(XmlUtil.GetTab(depth, IsShort)).Append("<").Append(name2)
				.Append(">")
				.Append(value);
			for (int i = 0; i < ((ArrayList)value2).Count; i++)
			{
				if (((ArrayList)value2)[i] is BaseNode)
				{
					sb.Append((((ArrayList)value2)[i] as BaseNode).ToXmlString(depth + 1, IsShort));
				}
				else
				{
					sb.Append(GetCellXmlText(name3, ((ArrayList)value2)[i], depth + 1, IsShort));
				}
			}
			sb.Append(XmlUtil.GetTab(depth, IsShort)).Append("</").Append(name2)
				.Append(">")
				.Append(value);
		}
		else if (value2 is IList)
		{
			if (value2 != null)
			{
				string name4 = field.Name;
				sb.Append(ToXmlStringE(depth, value2 as IList, name4, IsShort));
			}
		}
		else if (value2 != null)
		{
			sb.Append(GetCellXmlText(field.Name, value2, depth, IsShort));
		}
	}

	public string ToXmlStringE(int depth, ICollection theobj, string themanagerName, bool IsShort)
	{
		string text = (IsShort ? "" : "\r\n");
		StringBuilder stringBuilder = new StringBuilder();
		if (theobj.Count <= 0)
		{
			return "";
		}
		if (theobj.GetType() == typeof(byte[]))
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(XmlUtil.GetTab(depth, IsShort)).Append("<").Append(themanagerName)
				.Append(">")
				.Append(text);
			string value = Convert.ToBase64String((byte[])theobj);
			stringBuilder2.Append(value).Append(XmlUtil.GetTab(depth, IsShort)).Append("</")
				.Append(themanagerName)
				.Append(">")
				.Append(text);
			stringBuilder.Append(stringBuilder2).Append(text);
		}
		else
		{
			stringBuilder.Append(XmlUtil.GetTab(depth, IsShort)).Append("<").Append(themanagerName)
				.Append(">")
				.Append(text);
			foreach (object item in theobj)
			{
				if (item is BaseNode baseNode)
				{
					stringBuilder.Append(baseNode.ToXmlString(depth + 1, IsShort));
				}
				else
				{
					SaveSpecialClass(stringBuilder, item, depth, IsShort, text);
				}
			}
			stringBuilder.Append(XmlUtil.GetTab(depth, IsShort)).Append("</").Append(themanagerName)
				.Append(">")
				.Append(text);
		}
		return stringBuilder.ToString();
	}

	protected virtual void BeforSaveBaseNode()
	{
	}

	protected virtual void AfterSaveBaseNode()
	{
	}

	public XDocument ToXDocument()
	{
		string text = ToXmlStringWithHead();
		return string.IsNullOrEmpty(text) ? null : XDocument.Parse(text);
	}

	protected virtual string GetXmlText(int depth, bool IsShort)
	{
		StringBuilder stringBuilder = new StringBuilder();
		FieldInfo[] fields = GetType().GetFields();
		BeforSaveBaseNode();
		for (int i = 0; i < fields.Length; i++)
		{
			if (!fields[i].IsStatic && !fields[i].IsNotSerialized && !fields[i].IsLiteral)
			{
				object[] customAttributes = fields[i].GetCustomAttributes(typeof(XmlLoadOnlyAttribute), inherit: false);
				object[] customAttributes2 = fields[i].GetCustomAttributes(typeof(XmlMarkAttribute), inherit: false);
				if ((customAttributes == null || customAttributes.Length < 1) && (customAttributes2 == null || customAttributes2.Length < 1))
				{
					AddOneField(stringBuilder, fields[i], depth, IsShort);
				}
			}
		}
		AfterSaveBaseNode();
		return stringBuilder.ToString();
	}

	protected virtual string GetArributesText(bool IsShort)
	{
		StringBuilder stringBuilder = new StringBuilder();
		FieldInfo[] fields = GetType().GetFields();
		for (int i = 0; i < fields.Length; i++)
		{
			if (!fields[i].IsStatic && !fields[i].IsNotSerialized && !fields[i].IsLiteral)
			{
				object[] customAttributes = fields[i].GetCustomAttributes(typeof(XmlMarkAttribute), inherit: false);
				if (customAttributes != null && customAttributes.Length != 0 && (customAttributes[0] as XmlMarkAttribute).IsXmlAttribute)
				{
					object value = fields[i].GetValue(this);
					stringBuilder.Append(GetAttributesXmlText(fields[i].Name, value, IsShort));
				}
			}
		}
		return stringBuilder.ToString();
	}

	private string ReplaceString(string source)
	{
		return source?.Replace(" ", "&nbsp;").Replace("&", "&amp;").Replace("<", "&lt;")
			.Replace(">", "&gt;")
			.Replace("'", "&apos;")
			.Replace("\"", "&quot;");
	}

	protected string GetCellXmlText(string name, object value, int depth, bool IsShort)
	{
		string value2 = (IsShort ? "" : "\r\n");
		if (value == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(XmlUtil.GetTab(depth, IsShort)).Append("<").Append(name)
			.Append(">")
			.Append((value is string) ? ReplaceString(value as string) : value)
			.Append("</")
			.Append(name)
			.Append(">")
			.Append(value2);
		return stringBuilder.ToString();
	}

	protected string GetAttributesXmlText(string name, object value, bool IsShort)
	{
		string text = (IsShort ? "" : "\r\n");
		if (value == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(" ").Append(name).Append("=")
			.Append("\"")
			.Append((value is string) ? ReplaceString(value as string) : value)
			.Append("\"");
		return stringBuilder.ToString();
	}

	public string ToXmlString(bool IsShort)
	{
		return ToXmlString(0, IsShort);
	}

	public string ToXmlString(int depth, bool IsShort)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = (IsShort ? "" : "\r\n");
		stringBuilder.Append(XmlUtil.GetTab(depth, IsShort)).Append("<").Append(nodeName)
			.Append(GetArributesText(IsShort))
			.Append(">")
			.Append(value)
			.Append(GetXmlText(depth + 1, IsShort))
			.Append(XmlUtil.GetTab(depth, IsShort))
			.Append("</")
			.Append(nodeName)
			.Append(">")
			.Append(value);
		return stringBuilder.ToString();
	}

	public string ToXmlString(int depth, string name, bool IsShort)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = (IsShort ? "" : "\r\n");
		stringBuilder.Append(XmlUtil.GetTab(depth, IsShort)).Append("<").Append(name)
			.Append(GetArributesText(IsShort))
			.Append(">")
			.Append(value)
			.Append(GetXmlText(depth + 1, IsShort))
			.Append(XmlUtil.GetTab(depth, IsShort))
			.Append("</")
			.Append(name)
			.Append(">")
			.Append(value);
		return stringBuilder.ToString();
	}

	private string GetDefaultFileName()
	{
		return defaultFileName;
	}

	protected void loadXml()
	{
		string fileName = GetDefaultFileName();
		loadXml(fileName);
	}

	public void loadXml(string fileName, bool ignoreUnknown = false)
	{
		ActivatorWrap.IgnoreUnknown = ignoreUnknown;
		defaultFileName = fileName;
		lock (syncObj)
		{
			string path = fileName.Replace(".xml", ".zip");
			bool flag = false;
			if (!File.Exists(fileName))
			{
				flag = true;
			}
			if (!File.Exists(fileName) && !File.Exists(path))
			{
				throw new FileNotFoundException("文件" + fileName + "不存在。");
			}
			try
			{
				FileInfo fileInfo = new FileInfo(fileName);
				fileInfo.Attributes = FileAttributes.Normal;
				XmlDocument xmlDocument = new XmlDocument();
				if (!flag)
				{
					xmlDocument = CreateXmlDoc(fileName);
					if (xmlDocument.LastChild.Name == xmlEncrypt.NodeNameplate)
					{
						string xml = xmlEncrypt.Decrypt(xmlDocument.LastChild.InnerText.Trim());
						xmlDocument = new XmlDocument();
						xmlDocument.LoadXml(xml);
					}
				}
				Init(xmlDocument.LastChild);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			defaultFileName = fileName;
		}
		ActivatorWrap.IgnoreUnknown = false;
	}

	public void loadXmlByString(string result, bool ignoreUnknown = false)
	{
		TextReader txtReader = new StringReader(result);
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			ActivatorWrap.IgnoreUnknown = ignoreUnknown;
			xmlDocument.Load(txtReader);
			Init(xmlDocument.LastChild);
			ActivatorWrap.IgnoreUnknown = false;
		}
		catch (Exception ex)
		{
			throw new Exception(ex.Message);
		}
	}

	public void loadXml(byte[] Data, bool ignoreUnknown = false)
	{
		string stringFromByte = ByteUtil.GetStringFromByte(Data);
		loadXmlByString(stringFromByte, ignoreUnknown);
	}

	public virtual bool Save()
	{
		return Save(commit: true);
	}

	public bool Save(bool commit)
	{
		return Save(GetDefaultFileName());
	}

	public string ToXmlStringWithHead(bool IsShort = false)
	{
		string text = (IsShort ? "" : "\r\n");
		string value = ToXmlString(IsShort);
		StringBuilder stringBuilder = new StringBuilder("<?xml version=\"1.0\" encoding=\"utf-8\" ?>" + text);
		return stringBuilder.Append(value).ToString();
	}

	public string GetFileText()
	{
		string path = GetDefaultFileName();
		TextReader textReader = null;
		try
		{
			textReader = File.OpenText(path);
			return textReader.ReadToEnd();
		}
		catch (Exception)
		{
			return string.Empty;
		}
		finally
		{
			textReader?.Close();
		}
	}

	private XmlDocument CreateXmlDoc(string xmlFile)
	{
		string text = xmlFile.Replace(".xml", ".zip");
		bool flag = !File.Exists(xmlFile) && File.Exists(text);
		XmlDocument xmlDocument = new XmlDocument();
		if (flag)
		{
			Stream inStream = CompressUtil.DecompressToStream(text);
			xmlDocument.Load(inStream);
		}
		else
		{
			if (!File.Exists(xmlFile))
			{
				Save();
			}
			if (!File.Exists(xmlFile))
			{
				throw new FileNotFoundException($"{xmlFile} 文件不存在。");
			}
			using FileStream inStream2 = new FileStream(xmlFile, FileMode.Open, FileAccess.Read, FileShare.Read);
			xmlDocument.Load(inStream2);
		}
		return xmlDocument;
	}

	public bool Save(string fileName)
	{
		lock (syncObj)
		{
			try
			{
				string text = "temp.xml";
				using (TextWriter textWriter = File.CreateText(text))
				{
					textWriter.Write(ToXmlStringWithHead());
					textWriter.Flush();
				}
				if (File.Exists(fileName))
				{
					FileInfo fileInfo = new FileInfo(fileName);
					if (fileInfo.Attributes.ToString().IndexOf("ReadOnly") != -1)
					{
						fileInfo.Attributes = FileAttributes.Normal;
					}
					File.Delete(fileName);
				}
				string directoryName = Path.GetDirectoryName(fileName);
				if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.Copy(text, fileName, overwrite: true);
				File.Delete(text);
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}
	}

	public object GetTopBaseNode()
	{
		return _GetTopBaseNode(this);
	}

	private object _GetTopBaseNode(IParentNode node)
	{
		object obj = node.GetParentNode();
		if (obj == null)
		{
			return node;
		}
		return _GetTopBaseNode((IParentNode)obj);
	}

	public virtual string GetNodeDescription()
	{
		return GetType().Name;
	}

	public virtual T Clone<T>() where T : class
	{
		return DeepCloneObject(this) as T;
	}

	public virtual object Clone()
	{
		return DeepCloneObject(this);
	}

	public int Add(object value)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		throw new NotImplementedException();
	}

	public bool Contains(object value)
	{
		throw new NotImplementedException();
	}

	public int IndexOf(object value)
	{
		throw new NotImplementedException();
	}

	public void Insert(int index, object value)
	{
		throw new NotImplementedException();
	}

	public void Remove(object value)
	{
		throw new NotImplementedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotImplementedException();
	}

	public void CopyTo(Array array, int index)
	{
		throw new NotImplementedException();
	}

	public IEnumerator GetEnumerator()
	{
		throw new NotImplementedException();
	}
}
