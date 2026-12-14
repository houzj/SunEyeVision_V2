using System.Collections.ObjectModel;
using System.Xml;
using SunEyeVision.Xml;
using SunEyeVision.Utility.SingleInstance;

namespace SunEyeVision.DynamicObjectConfigControl.GraphicsSetModuleControl;

public class RelateRoot : BaseNode
{
	public ObservableCollection<object> Items = new ObservableCollection<object>();

	private static object syncObj = new object();

	public static RelateRoot instance = null;

	public static RelateRoot GetInstance()
	{
		lock (syncObj)
		{
			instance = new RelateRoot();
			instance.loadXml(CurrentPathHelper.Instance.GetCurrentPath() + "\\Module(sp)\\x64\\Logic\\GraphicsSetModule\\Relate.xml");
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
