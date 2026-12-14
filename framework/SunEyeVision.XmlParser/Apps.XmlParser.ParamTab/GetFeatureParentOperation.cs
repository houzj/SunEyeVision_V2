// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GetFeatureParentOperation.cs（65 行）
//   原厂 ShapePropertyConfig.xml:166 声明本 Operation（FontSize 桥接，打开即执行）。
//   本仓 XML 已照搬声明但实现类漏迁；本文件为原厂实现逐行照搬（仅机械改名 namespace）。
using System;
using System.Linq;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetFeatureParentOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetFeatureParentOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (ExtraParams == null)
		{
			return;
		}
		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		int num = 0;
		if (parentNode is ButtonSelecter)
		{
			num = (parentNode as ButtonSelecter).Type;
		}
		string name = "";
		if (ExtraParams.Length != 0)
		{
			name = ExtraParams[0];
		}
		if (parentNode == null)
		{
			return;
		}
		Object parentNode2 = parentNode.GetParentNode<Object>();
		if (parentNode2 == null)
		{
			return;
		}
		FeatureBase value = parentNode2.FeaturesB.FirstOrDefault((FeatureBase p) => p.NameA == name);
		try
		{
			parentNode.SetPropertyValueByNameNotrigger(TargetName + "A", value);
		}
		catch (Exception ex)
		{
			throw new Exception(ex.Message);
		}
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
