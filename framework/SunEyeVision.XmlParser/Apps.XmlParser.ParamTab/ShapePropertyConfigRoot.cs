using System.Collections.ObjectModel;
using System.Xml;
using SunEyeVision.Xml;
using SunEyeVision.Utility.SingleInstance;

namespace SunEyeVision.XmlParser.ParamTab;

public class ShapePropertyConfigRoot : BaseNode
{
	public ObservableCollection<object> Items = new ObservableCollection<object>();

	private static object syncObj = new object();

	public static ShapePropertyConfigRoot instance = null;

	public static ShapePropertyConfigRoot GetInstance()
	{
		lock (syncObj)
		{
			instance = new ShapePropertyConfigRoot();
			instance.loadXml(CurrentPathHelper.Instance.GetCurrentPath() + "\\Module(sp)\\x64\\ShapePropertyConfig.xml");
		}
		return instance;
	}

	public override BaseNode Init(XmlNode node)
	{
		string text = BaseNode.defaultNameSpace;
		BaseNode.defaultNameSpace = "SunEyeVision.XmlParser.ParamTab";
		base.Init(node);
		BaseNode.defaultNameSpace = text;
		return this;
	}
}
