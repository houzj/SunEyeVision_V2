using System.Collections;

namespace SunEyeVision.SourceCommon.GateWay.BaseXml;

public class NodeListCompare : IComparer
{
	private static object syncObj = new object();

	private static NodeListCompare instance = null;

	public static NodeListCompare GetInstance()
	{
		lock (syncObj)
		{
			if (instance == null)
			{
				instance = new NodeListCompare();
			}
		}
		return instance;
	}

	private NodeListCompare()
	{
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
