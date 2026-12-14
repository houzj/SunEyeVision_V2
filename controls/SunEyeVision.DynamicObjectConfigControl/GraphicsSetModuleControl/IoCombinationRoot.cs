using System.Collections.Generic;
using System.Xml;
using SunEyeVision.Xml;
using SunEyeVision.Utility.SingleInstance;

namespace SunEyeVision.DynamicObjectConfigControl.GraphicsSetModuleControl;

public class IoCombinationRoot : BaseNode
{
	public List<object> Items;

	private static IoCombinationRoot instance = null;

	public static IoCombinationRoot GetInstance()
	{
		if (instance == null)
		{
			instance = new IoCombinationRoot();
			instance.loadXml(CurrentPathHelper.Instance.GetCurrentPath() + "\\Module(sp)\\x64\\Logic\\GraphicsSetModule\\IoCombination.xml");
		}
		return instance;
	}

	public override BaseNode Init(XmlNode node)
	{
		string text = BaseNode.defaultNameSpace;
		BaseNode.defaultNameSpace = "SunEyeVision.XmlParser";
		base.Init(node);
		BaseNode.defaultNameSpace = text;
		return this;
	}
}
