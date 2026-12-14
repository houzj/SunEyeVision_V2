// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GetObjectParentOperation.cs（63 行）
//   原厂 Group.xml:2716,2727,2741,2760（ColorConfig/FloatConfig 桥接）、ShapePropertyConfig.xml:33
//   用 <OperationName>GetObjectParentOperation</OperationName> 声明本 Operation。
//   本仓 XML 已照搬声明但实现类漏迁；参数页 BrigdgeSetter 加载即执行，找不到类抛 "is unKnown"。
//   本文件为原厂实现逐行照搬（仅机械改名 namespace Apps.XmlParser.ParamTab → SunEyeVision.XmlParser.ParamTab）。
using System;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetObjectParentOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetObjectParentOperation(string TName)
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
		string text = "";
		if (ExtraParams.Length != 0)
		{
			text = ExtraParams[0];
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
		try
		{
			parentNode.SetPropertyValueByNameNotrigger(TargetName + "A", parentNode2);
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
