using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using System.Xml;
using System.Xml.Linq;
using SunEyeVision.Util;
using SunEyeVision.Util.Compress;
using SunEyeVision.Util.Security;

namespace SunEyeVision.Xml;

public class BaseNode : IParentNode, ICloneable
{
	public static string defaultNameSpace = "";

	public static readonly string xmlPath = System.Windows.Forms.Application.StartupPath + "\\config\\";

	protected string nodeName;

	protected IXmlEncrypt xmlEncrypt = AesCryptHelper.GetInstance();

	protected string defaultFileName;

	private static string blank;

	public NameList PraPropertys = new NameList();

	protected object parentNode;

	private static ThicknessConverter _thicknessConverter = new ThicknessConverter();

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

	protected BaseNode(string nodeName)
	{
		this.nodeName = nodeName;
	}

	public virtual BaseNode Init(XmlNode node)
	{
		if (node == null)
		{
			return this;
		}
		nodeName = node.Name;
		if (string.IsNullOrEmpty(defaultNameSpace))
		{
			defaultNameSpace = GetType().Namespace;
		}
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
		if (xn is XmlElement || xn is XmlAttribute)
		{
			FieldInfo fieldInfo = null;
			fieldInfo = GetType().GetField(name);
			SetValueByTypeCode(fieldInfo, xn);
		}
	}

	public static object DeepCloneObjectAsBase(BaseNode instance, Type parentType, bool isCloneExclude = false)
	{
		BaseNode baseNode = null;
		try
		{
			baseNode = ActivatorWrap.CreateInstance(parentType) as BaseNode;
			baseNode.ApplyCloneValues(instance, isCloneExclude);
		}
		catch (Exception ex)
		{
			throw new Exception(string.Concat("克隆对象出错:", instance, ":", ex.Message));
		}
		return baseNode;
	}

	public static object DeepCloneObject(BaseNode instance, bool isCloneExclude = false)
	{
		return DeepCloneObjectAsBase(instance, instance.GetType(), isCloneExclude);
	}

	private static IEnumerable GetFields(object obj, bool isCloneExclude = false)
	{
		IEnumerable<FieldInfo> enumerable = from p in obj.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public)
			where !p.IsStatic && !p.IsNotSerialized && !p.IsLiteral
			select p;
		if (isCloneExclude)
		{
			enumerable = enumerable.Where((FieldInfo p) => !p.IsDefined(typeof(CloneExcludeAttribute), inherit: false));
		}
		return enumerable;
	}

	private BaseNode ApplyCloneValues(BaseNode oldObj, bool isCloneExclude = false)
	{
		IEnumerable fields = GetFields(this, isCloneExclude);
		foreach (FieldInfo item in fields)
		{
			SetValueByTypeCode(item, null, oldObj);
		}
		Init(null);
		return this;
	}

	public bool CompareValues(BaseNode compareObj, bool isCloneExclude = false)
	{
		IEnumerable fields = GetFields(this, isCloneExclude);
		foreach (FieldInfo item in fields)
		{
			if (!CompareValueByTypeCode(item, compareObj, isCloneExclude))
			{
				return false;
			}
		}
		return true;
	}

	private bool CompareObjectValue(object obj, object cmpObj, bool isCloneExclude = false)
	{
		if (obj is byte[])
		{
			if (!MemcmpCompare(obj as byte[], cmpObj as byte[]))
			{
				return false;
			}
		}
		else if (obj is BaseNode baseNode)
		{
			if (!baseNode.CompareValues(cmpObj as BaseNode, isCloneExclude))
			{
				return false;
			}
		}
		else if (obj is IEnumerable)
		{
			if (!CompareNodeListE(cmpObj as IEnumerable, obj as IEnumerable, isCloneExclude))
			{
				return false;
			}
		}
		else if (obj is Point)
		{
			if ((Point)obj != (Point)cmpObj)
			{
				return false;
			}
		}
		else if (obj is Size)
		{
			if ((Size)obj != (Size)cmpObj)
			{
				return false;
			}
		}
		else if (obj is PixelFormat)
		{
			if ((PixelFormat)obj != (PixelFormat)cmpObj)
			{
				return false;
			}
		}
		else if (obj is Thickness && (Thickness)obj != (Thickness)cmpObj)
		{
			return false;
		}
		return true;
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
			if (value_Str != null)
			{
				value = Convert.FromBase64String(value_Str);
				field.SetValue(this, value);
			}
			return;
		}
		if (field.FieldType.IsGenericType && field.FieldType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
		{
			if (value_Str == null || value_Str.Length == 0)
			{
				field.SetValue(this, null);
				return;
			}
			NullableConverter nullableConverter = new NullableConverter(field.FieldType);
			value = Convert.ChangeType(value_Str, nullableConverter.UnderlyingType);
			field.SetValue(this, value);
			return;
		}
		try
		{
			value = ActivatorWrap.CreateInstance(field.FieldType);
		}
		catch (Exception ex)
		{
			string message = string.Concat("解析xml节点异常！字段类型:", field.FieldType, ":", ex.Message);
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
					object obj = ActivatorWrap.CreateInstance(text);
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
			value = ((!flag) ? ((object)Point.Parse(value_Str)) : ((object)(Point)field.GetValue(oldObj)));
			field.SetValue(this, value);
		}
		else if (value is Size)
		{
			value = ((!flag) ? ((object)Size.Parse(value_Str)) : ((object)(Size)field.GetValue(oldObj)));
			field.SetValue(this, value);
		}
		else if (value is PixelFormat)
		{
			if (flag)
			{
				value = (PixelFormat)field.GetValue(oldObj);
			}
			else
			{
				string text3 = value_Str;
				if (!(text3 == "Gray8"))
				{
					if (text3 == "Rgb24")
					{
						value = PixelFormats.Rgb24;
					}
				}
				else
				{
					value = PixelFormats.Gray8;
				}
			}
			field.SetValue(this, value);
		}
		else if (value is Thickness)
		{
			value = ((!flag) ? _thicknessConverter.ConvertFromString(null, new CultureInfo("en-US"), value_Str) : ((object)(Thickness)field.GetValue(oldObj)));
			field.SetValue(this, value);
		}
	}

	public static BaseNode LoadXml(string result)
	{
		TextReader txtReader = new StringReader(result);
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.Load(txtReader);
			BaseNode baseNode = ActivatorWrap.CreateInstance(xmlDocument.LastChild.Name) as BaseNode;
			baseNode.Init(xmlDocument.LastChild);
			return baseNode;
		}
		catch (Exception ex)
		{
			throw new Exception(ex.Message);
		}
	}

	public bool CompareNodeListE(IEnumerable oldList, IEnumerable theobj, bool isCloneExclude = false)
	{
		List<object> list = oldList.OfType<object>().ToList();
		List<object> list2 = theobj.OfType<object>().ToList();
		if (Enumerable.Count(list) != Enumerable.Count(list2))
		{
			return false;
		}
		for (int i = 0; i < Enumerable.Count(list); i++)
		{
			if (list[i] is BaseNode baseNode && !baseNode.CompareValues(list2[i] as BaseNode, isCloneExclude))
			{
				return false;
			}
			if (list[i] is NameList oldList2 && !CompareNodeListE(oldList2, list2[i] as IEnumerable, isCloneExclude))
			{
				return false;
			}
		}
		return true;
	}

	public void LoadNodeListE(string nodeName, IEnumerable oldList, IEnumerable theobj)
	{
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
				className = "SunEyeVision.Xml.Property";
			}
			else if (!IsSpecialClassName(className) && !className.Contains("."))
			{
				className = defaultNameSpace + "." + className.ToUpper().Substring(0, 1) + className.Substring(1);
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
					// 原件此分支为空：类型未登记时静默跳过。参数页/显示声明因此缺项时无从排查
					// （新迁入的面板程序集未登记到 myLibs/Librarys.Config 时，整个面板节点会被丢弃）。
					// 保留「跳过」语义，但把类型名写进日志。
					SunEyeVision.Log.LogHelper.Info("声明节点类型未登记，已跳过:" + className);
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
			catch (NullReferenceException ex)
			{
				throw new XmlException(className + " should be IdNameNode class or Init error. " + ex.Message);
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
		case "System.Windows.Point":
			className = "p";
			break;
		}
	}

	private void SaveSpecialClass(StringBuilder sb, object item, int depth, bool IsShort, string blank)
	{
		if (item is string str)
		{
			sb.Append(XmlUtil.GetTab(depth + 1, IsShort)).Append("<s>");
			sb.Append(str.ChangeStringToXml());
			sb.Append("</s>").Append(blank);
		}
		else if (item is double num)
		{
			sb.Append(XmlUtil.GetTab(depth + 1, IsShort)).Append("<d>");
			sb.Append(num.ToString());
			sb.Append("</d>").Append(blank);
		}
		else if (item is float num2)
		{
			sb.Append(XmlUtil.GetTab(depth + 1, IsShort)).Append("<f>");
			sb.Append(num2.ToString());
			sb.Append("</f>").Append(blank);
		}
		else if (item is int value)
		{
			sb.Append(XmlUtil.GetTab(depth + 1, IsShort)).Append("<i>");
			sb.Append(value);
			sb.Append("</i>").Append(blank);
		}
		else if (item is Point point)
		{
			sb.Append(XmlUtil.GetTab(depth + 1, IsShort)).Append("<p>");
			sb.Append(point);
			sb.Append("</p>").Append(blank);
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
		case "p":
			obj = Point.Parse(value_Str);
			break;
		}
	}

	private bool IsSpecialClassName(string className)
	{
		int result;
		switch (className)
		{
		default:
			result = ((className == "p") ? 1 : 0);
			break;
		case "s":
		case "d":
		case "f":
		case "i":
			result = 1;
			break;
		}
		return (byte)result != 0;
	}

	[DllImport("msvcrt.dll")]
	private unsafe static extern int memcmp(byte* b1, byte* b2, int count);

	public unsafe static bool MemcmpCompare(byte[] x, byte[] y)
	{
		if (x == y)
		{
			return true;
		}
		if (x == null || y == null)
		{
			return false;
		}
		if (x.Length != y.Length)
		{
			return false;
		}
		fixed (byte* b = x)
		{
			fixed (byte* b2 = y)
			{
				return memcmp(b, b2, x.Length) == 0;
			}
		}
	}

	private bool CompareValueByTypeCode(FieldInfo field, BaseNode compareObj, bool isCloneExclude = false)
	{
		if (field == null || field.IsLiteral)
		{
			return true;
		}
		Type reflectedType = field.ReflectedType;
		Type type = compareObj.GetType();
		if (!reflectedType.Equals(type))
		{
			return false;
		}
		object obj = field.GetValue(this);
		object value = field.GetValue(compareObj);
		if (obj == null)
		{
			return value == null;
		}
		if (value == null)
		{
			return false;
		}
		TypeCode typeCode = Type.GetTypeCode(field.FieldType);
		bool flag = field.FieldType.IsGenericType && field.FieldType.GetGenericTypeDefinition().Equals(typeof(Nullable<>));
		if (field.FieldType == typeof(byte[]))
		{
			if (!MemcmpCompare(obj as byte[], value as byte[]))
			{
				return false;
			}
		}
		else if (flag)
		{
			typeCode = Type.GetTypeCode(field.FieldType.GetGenericArguments()[0]);
			NullableConverter nullableConverter = new NullableConverter(field.FieldType);
			obj = Convert.ChangeType(obj, nullableConverter.UnderlyingType);
		}
		switch (typeCode)
		{
		case TypeCode.String:
			if (!string.Equals(obj as string, value as string))
			{
				return false;
			}
			break;
		case TypeCode.Boolean:
		case TypeCode.Byte:
		case TypeCode.Int16:
		case TypeCode.UInt16:
		case TypeCode.Int32:
		case TypeCode.UInt32:
		case TypeCode.Int64:
		case TypeCode.UInt64:
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.DateTime:
			if (!object.Equals(obj, value))
			{
				return false;
			}
			break;
		default:
			if (!CompareObjectValue(obj, value, isCloneExclude))
			{
				return false;
			}
			break;
		}
		return true;
	}

	private void SetValueByTypeCode(FieldInfo field, XmlNode xn, BaseNode oldObj = null)
	{
		string text = null;
		bool flag = xn == null;
		if (field == null || field.IsLiteral)
		{
			return;
		}
		if (flag)
		{
			object obj = null;
			if ((obj = field.GetValue(oldObj)) != null)
			{
				text = ((!(field.FieldType == typeof(byte[]))) ? obj.ToString() : Convert.ToBase64String(obj as byte[]));
			}
		}
		else
		{
			text = xn.InnerText;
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
					if (field.FieldType.IsEnum)
					{
						field.SetValue(this, Enum.Parse(field.FieldType, text));
					}
					else
					{
						field.SetValue(this, StringUtil.ParseInt(text));
					}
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
					if (flag)
					{
						field.SetValue(this, field.GetValue(oldObj));
					}
					else
					{
						field.SetValue(this, float.Parse(text));
					}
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
					if (flag)
					{
						field.SetValue(this, field.GetValue(oldObj));
					}
					else if (text.Contains("0x"))
					{
						field.SetValue(this, StringUtil.ParseUInt(text));
					}
					else
					{
						field.SetValue(this, double.Parse(text));
					}
					break;
				}
				catch
				{
					field.SetValue(this, double.NaN);
					break;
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

	protected void AddOneField(FieldInfo field, int depth, bool IsShort, StringBuilder sb)
	{
		object value = field.GetValue(this);
		if (value == null)
		{
			return;
		}
		if (value is BaseNode baseNode)
		{
			sb.Append(baseNode.ToXmlString(depth, field.Name, IsShort, sb));
		}
		else if (value is NameList theobj)
		{
			sb.Append(ToXmlStringE(depth, theobj, field.Name, IsShort, sb));
		}
		else if (value is ArrayList arrayList)
		{
			string name = field.Name;
			string name2 = name.Substring(0, name.Length - 1);
			sb.Append(LeftNode(depth, IsShort, name, sb));
			foreach (object item in arrayList)
			{
				if (item is BaseNode baseNode2)
				{
					sb.Append(baseNode2.ToXmlString(depth + 1, IsShort, sb));
				}
				else
				{
					sb.Append(GetCellXmlText(name2, item, depth + 1, IsShort, sb));
				}
			}
			sb.Append(RightNode(depth, IsShort, name, sb));
		}
		else if (value is IList theobj2)
		{
			sb.Append(ToXmlStringE(depth, theobj2, field.Name, IsShort, sb));
		}
		else
		{
			sb.Append(GetCellXmlText(field.Name, value, depth, IsShort, sb));
		}
	}

	public string ToXmlStringE(int depth, ICollection theobj, string themanagerName, bool IsShort, StringBuilder sb)
	{
		if (theobj.Count <= 0)
		{
			return "";
		}
		if (theobj.GetType() == typeof(byte[]))
		{
			sb.Append(LeftNode(depth, IsShort, themanagerName, sb));
			string value = Convert.ToBase64String((byte[])theobj);
			sb.Append(value);
			sb.Append(RightNode(depth, IsShort, themanagerName, sb));
		}
		else
		{
			sb.Append(LeftNode(depth, IsShort, themanagerName, sb));
			foreach (object item in theobj)
			{
				if (item is BaseNode baseNode)
				{
					sb.Append(baseNode.ToXmlString(depth + 1, IsShort, sb));
				}
				else
				{
					SaveSpecialClass(sb, item, depth, IsShort, blank);
				}
			}
			sb.Append(RightNode(depth, IsShort, themanagerName, sb));
		}
		return null;
	}

	private string LeftNode(int depth, bool IsShort, string name, StringBuilder sb)
	{
		if (IsShort)
		{
			sb.Append("<").Append(name).Append(">");
		}
		else
		{
			sb.Append(XmlUtil.GetTab(depth, IsShort)).Append("<").Append(name)
				.Append(">");
		}
		return null;
	}

	private string RightNode(int depth, bool IsShort, string name, StringBuilder sb)
	{
		if (IsShort)
		{
			sb.Append("</").Append(name).Append(">");
		}
		else
		{
			sb.Append("</").Append(name).Append(">")
				.Append(blank);
		}
		return null;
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

	protected virtual string GetXmlText(int depth, bool IsShort, StringBuilder sb)
	{
		IEnumerable<FieldInfo> enumerable = from p in GetType().GetFields()
			where !p.IsStatic && !p.IsNotSerialized && !p.IsLiteral && !p.IsDefined(typeof(XmlLoadOnlyAttribute), inherit: false) && !p.IsDefined(typeof(XmlMarkAttribute), inherit: false)
			select p;
		BeforSaveBaseNode();
		foreach (FieldInfo item in enumerable)
		{
			AddOneField(item, depth, IsShort, sb);
		}
		AfterSaveBaseNode();
		return null;
	}

	protected virtual string GetArributesText(bool IsShort, StringBuilder sb)
	{
		IEnumerable<FieldInfo> enumerable = from p in GetType().GetFields()
			where !p.IsStatic && !p.IsNotSerialized && !p.IsLiteral && p.IsDefined(typeof(XmlMarkAttribute), inherit: false)
			select p;
		foreach (FieldInfo item in enumerable)
		{
			sb.Append(GetAttributesXmlText(item.Name, item.GetValue(this), IsShort, sb));
		}
		return null;
	}

	protected string GetCellXmlText(string name, object value, int depth, bool IsShort, StringBuilder sb)
	{
		if (value == null)
		{
			return null;
		}
		sb.Append(XmlUtil.GetTab(depth, IsShort)).Append(LeftNode(depth, IsShort, name, sb)).Append((value is string str) ? str.ChangeStringToXml() : value)
			.Append(RightNode(depth, IsShort, name, sb));
		return null;
	}

	protected string GetAttributesXmlText(string name, object value, bool IsShort, StringBuilder sb)
	{
		if (value == null)
		{
			return null;
		}
		sb.Append(" ").Append(name).Append("=\"")
			.Append((value is string str) ? str.ChangeStringToXml() : value)
			.Append("\"");
		return null;
	}

	public string ToXmlString(bool IsShort)
	{
		StringBuilder stringBuilder = new StringBuilder();
		ToXmlString(0, IsShort, stringBuilder);
		return stringBuilder.ToString();
	}

	public string ToXmlString(int depth, bool IsShort, StringBuilder sb)
	{
		sb.Append(XmlUtil.GetTab(depth, IsShort)).Append("<").Append(nodeName)
			.Append(GetArributesText(IsShort, sb))
			.Append(">")
			.Append(GetXmlText(depth + 1, IsShort, sb))
			.Append(RightNode(depth, IsShort, nodeName, sb));
		return null;
	}

	public string ToXmlString(int depth, string name, bool IsShort, StringBuilder sb)
	{
		sb.Append(XmlUtil.GetTab(depth, IsShort)).Append("<").Append(name)
			.Append(GetArributesText(IsShort, sb))
			.Append(">")
			.Append(GetXmlText(depth + 1, IsShort, sb))
			.Append(RightNode(depth, IsShort, name, sb));
		return null;
	}

	public byte[] GetBytes()
	{
		return Encoding.UTF8.GetBytes(ToXmlStringWithHead(IsShort: true));
	}

	private string GetDefaultFileName()
	{
		return defaultFileName;
	}

	protected void loadXml()
	{
		string fileName = GetDefaultFileName();
		loadXml(fileName, ignoreUnknown: true);
	}

	public void loadXml(string fileName, bool ignoreUnknown = false)
	{
		ActivatorWrap.IgnoreUnknown = ignoreUnknown;
		defaultFileName = fileName;
		lock (syncObj)
		{
			string text = fileName.Replace(".xml", ".zip");
			bool flag = false;
			if (!File.Exists(fileName))
			{
				flag = true;
			}
			if (!File.Exists(fileName) && !File.Exists(text))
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
				else
				{
					xmlDocument.Load(CompressUtil.DecompressToStream(text));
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

	public void loadUTF8Xml(byte[] Data, bool ignoreUnknown = false)
	{
		string stringFromUTF8Byte = ByteUtil.GetStringFromUTF8Byte(Data);
		loadXmlByString(stringFromUTF8Byte, ignoreUnknown);
	}

	public virtual void Save()
	{
		Save(commit: true);
	}

	public void Save(bool commit)
	{
		Save(GetDefaultFileName());
	}

	public string ToXmlStringWithHead(bool IsShort = false)
	{
		blank = (IsShort ? null : Environment.NewLine);
		string value = ToXmlString(IsShort);
		StringBuilder stringBuilder = new StringBuilder("<?xml version=\"1.0\" encoding=\"utf-8\" ?>" + blank);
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

	public void Save(string fileName)
	{
		lock (syncObj)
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

	public virtual T Clone<T>(bool isCloneExclude) where T : class
	{
		return DeepCloneObject(this, isCloneExclude) as T;
	}

	public virtual object Clone()
	{
		return DeepCloneObject(this);
	}

	public virtual object CloneAsBase(Type type)
	{
		return DeepCloneObjectAsBase(this, type);
	}

	public bool ComparerTo(BaseNode Target)
	{
		return false;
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
