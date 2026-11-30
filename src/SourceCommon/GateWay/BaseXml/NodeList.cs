using System;
using System.Collections;
using System.Text;
using System.Xml;
using SunEyeVision.SourceCommon.GateWay.Util;
using SunEyeVision.SourceCommon.GateWay.Util.Reflection;

namespace SunEyeVision.SourceCommon.GateWay.BaseXml;

public class NodeList : IEnumerable, IParentNode, ITable, ICloneable
{
	public static string defaultNameSpace = "Hik.Communication.Commands";

	private string nameSapce;

	protected static object syncObj = new object();

	protected string managerName = null;

	private ArrayList list = new ArrayList();

	protected object parentNode;

	private Type memberType;

	private Type[] types;

	public string NameSapce
	{
		get
		{
			return nameSapce;
		}
		set
		{
			nameSapce = value;
		}
	}

	public string ManagerName
	{
		get
		{
			return managerName;
		}
		set
		{
			managerName = value;
		}
	}

	public ArrayList List
	{
		get
		{
			return list;
		}
		set
		{
			list = value;
		}
	}

	public IdNameNode this[int index]
	{
		get
		{
			if (index < 0 || index >= list.Count)
			{
				return null;
			}
			return (IdNameNode)list[index];
		}
		set
		{
			if (index >= 0 && index < list.Count)
			{
				list[index] = value;
			}
		}
	}

	public IdNameNode this[string id]
	{
		get
		{
			return FindNode(id);
		}
		set
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Equals(id))
				{
					list[i] = value;
					break;
				}
			}
		}
	}

	public NodeList()
	{
		nameSapce = defaultNameSpace;
	}

	public ArrayList GetNodeList()
	{
		return list;
	}

	public IdNameNode[] GetItems()
	{
		IdNameNode[] array = new IdNameNode[list.Count];
		list.CopyTo(array);
		return array;
	}

	public int IndexOf(object value)
	{
		return list.IndexOf(value);
	}

	public void AddNode(IdNameNode node)
	{
		list.Add(node);
	}

	public void Remove(string id)
	{
		list.Remove(this[id]);
	}

	public bool Contains(string id)
	{
		return FindNode(id) != null;
	}

	public int GetCount()
	{
		return list.Count;
	}

	public IdNameNode FindNode(string id)
	{
		foreach (IdNameNode item in list)
		{
			if (item.id.Equals(id))
			{
				return item;
			}
		}
		return null;
	}

	public IdNameNode FindNode(int id)
	{
		foreach (IdNameNode item in list)
		{
			try
			{
				int num = StringParser.ParseInt(item.id);
				if (id == num)
				{
					return item;
				}
			}
			catch (Exception)
			{
			}
		}
		return null;
	}

	public IdNameNode FindNodeByName(string name)
	{
		foreach (IdNameNode item in list)
		{
			if (name.Equals(item.name))
			{
				return item;
			}
		}
		return null;
	}

	public int GetIndex(string id)
	{
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Equals(id))
			{
				return i;
			}
		}
		return -1;
	}

	public void SetIndex(string id, int index)
	{
		if (index < 0 || index > list.Count - 1)
		{
			throw new Exception("index 越界！");
		}
		int index2 = GetIndex(id);
		object value = list[index];
		list[index] = list[index2];
		list[index2] = value;
	}

	public void SetParentNode(object parentNode)
	{
		this.parentNode = parentNode;
	}

	public object GetParentNode()
	{
		return parentNode;
	}

	public void LoadNodeList(XmlNode node)
	{
		managerName = node.Name;
		XmlNodeList childNodes = node.ChildNodes;
		foreach (XmlNode item in childNodes)
		{
			string text = item.Name;
			if (text.ToLower().Equals("property"))
			{
				text = "GateWay.Base.Xml.Property";
			}
			else
			{
				if (!text.Contains("."))
				{
					text = nameSapce + "." + text.ToUpper().Substring(0, 1) + text.Substring(1);
				}
				Type type = ReflectionHelper.FindType(text);
				if (type == null)
				{
					type = GetInstanceType(item.Name);
					if (type != null)
					{
						text = type.FullName;
					}
				}
			}
			object obj;
			try
			{
				obj = ActivatorWrap.CreateInstance(text);
				(obj as IParentNode).SetParentNode(this);
			}
			catch (NullReferenceException ex)
			{
				throw new XmlException(text + " not exits. " + ex.Message);
			}
			try
			{
				list.Add((obj as IdNameNode).Init(item));
			}
			catch (NullReferenceException ex2)
			{
				throw new XmlException(text + " should be IdNameNode class or Init error. " + ex2.Message);
			}
		}
	}

	public string ToXmlString(bool IsShort)
	{
		return ToXmlString(0, IsShort);
	}

	public string ToXmlString(int depth, bool IsShort)
	{
		string value = (IsShort ? "" : "\r\n");
		StringBuilder stringBuilder = new StringBuilder();
		if (list.Count <= 0)
		{
			return "";
		}
		if (managerName == null && list.Count > 0)
		{
			managerName = list[0].GetType().Name;
			if (managerName == "Param")
			{
				managerName = "parameters";
			}
			else
			{
				managerName = managerName.ToLower()[0] + managerName.Substring(1) + "s";
			}
		}
		stringBuilder.Append(XmlUtil.GetTab(depth, IsShort)).Append("<").Append(managerName)
			.Append(">")
			.Append(value);
		for (int i = 0; i < list.Count; i++)
		{
			stringBuilder.Append(((BaseNode)list[i]).ToXmlString(depth + 1, IsShort)).Append(value);
		}
		stringBuilder.Append(XmlUtil.GetTab(depth, IsShort)).Append("</").Append(managerName)
			.Append(">")
			.Append(value)
			.Append(value);
		return stringBuilder.ToString();
	}

	public IEnumerator GetEnumerator()
	{
		return list.GetEnumerator();
	}

	public bool Add(object newRecord)
	{
		IdNameNode idNameNode = (IdNameNode)newRecord;
		if (!Contains(idNameNode.id))
		{
			AddNode(idNameNode);
			return true;
		}
		return false;
	}

	public bool Remove(object existRecord)
	{
		if (existRecord == null)
		{
			return false;
		}
		IdNameNode idNameNode = (IdNameNode)existRecord;
		if (Contains(idNameNode.id))
		{
			Remove(idNameNode.id);
			return true;
		}
		return false;
	}

	public bool Update(object oldRecord, object newRecord)
	{
		IdNameNode idNameNode = (IdNameNode)oldRecord;
		if (Contains(idNameNode.id))
		{
			int index = GetIndex(idNameNode.id);
			list[index] = newRecord;
			return true;
		}
		return false;
	}

	public int GetIndex(object record)
	{
		IdNameNode idNameNode = (IdNameNode)record;
		if (Contains(idNameNode.id))
		{
			return GetIndex(idNameNode.id);
		}
		return -1;
	}

	public object GetRecord(int index)
	{
		if (list.Count > index && index > 0)
		{
			return list[index];
		}
		return null;
	}

	public void Sort()
	{
		list.Sort(NodeListCompare.GetInstance());
	}

	public void Reverse()
	{
		list.Reverse();
	}

	public void Clear()
	{
		list.Clear();
	}

	public void Dispose()
	{
		Clear();
		list = null;
	}

	private Type GetInstanceType(string className)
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
		string text = managerName[0].ToString().ToUpper() + managerName.Substring(1, managerName.Length - 2);
		string typeName = nameSapce + "." + text;
		return ReflectionHelper.FindType(typeName);
	}

	public object Clone()
	{
		NodeList nodeList = new NodeList();
		ArrayList arrayList = new ArrayList();
		foreach (IdNameNode item in list)
		{
			arrayList.Add(item.Clone());
		}
		nodeList.List = arrayList;
		return nodeList;
	}
}
