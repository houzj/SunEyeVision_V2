using System.Collections;
using System.Reflection;
using System.Text;

namespace SunEyeVision.SourceCommon.GateWay.BaseXml;

public class IdNameNode : BaseNode, IComparer
{
	public const string DefaultID = "DefaultID";

	public const string DefaultName = "DefaultName";

	public string id;

	public string name;

	public IdNameNode()
	{
		id = "DefaultID";
		name = "DefaultName";
	}

	public IdNameNode(string id)
	{
		this.id = id;
	}

	public IdNameNode(string id, string name)
	{
		this.id = id;
		this.name = name;
	}

	protected override string GetXmlText(int depth, bool IsShort)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(GetCellXmlText("id", id, depth, IsShort));
		stringBuilder.Append(GetCellXmlText("name", name, depth, IsShort));
		FieldInfo[] fields = GetType().GetFields();
		for (int i = 0; i < fields.Length; i++)
		{
			if (!fields[i].Name.Equals("id") && !fields[i].Name.Equals("name"))
			{
				AddOneField(stringBuilder, fields[i], depth, IsShort);
			}
		}
		return stringBuilder.ToString();
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is string)
		{
			return id.Equals((string)obj);
		}
		if (obj is IdNameNode)
		{
			return id.Equals(((IdNameNode)obj).id);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return id.GetHashCode();
	}

	public override string ToString()
	{
		if (name == null)
		{
			return string.Empty;
		}
		return name;
	}

	public int Compare(object x, object y)
	{
		if (x is IdNameNode && y is IdNameNode)
		{
			IdNameNode idNameNode = (IdNameNode)x;
			IdNameNode idNameNode2 = (IdNameNode)y;
			return idNameNode.id.CompareTo(idNameNode2.id);
		}
		return 0;
	}
}
